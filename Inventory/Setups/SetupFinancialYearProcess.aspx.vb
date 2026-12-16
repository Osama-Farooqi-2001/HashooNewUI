Imports System.Data.SqlClient
Imports System.Data
Imports Modules.Common
'Imports .Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports Security.SecurityDAL

'it will run to Copy data of given balance_date from Current_Balance into FinancialYearBalance table

Partial Class WebInventory_SetupFinancialYearProcess
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _myCnn As SqlConnection
    Private _myTrans As SqlTransaction
    Private _cls As clsSetup
    Dim _objData As Financial_Year_Process
    Dim FormID As Integer = 173
#End Region

#Region " Procedure "

    Private Function fillDGBalance(ByVal _Query As String, ByVal _TabName As String) As Integer
        Dim _myTable As DataTable
        Try
            GridView1.Visible = True

            _myTable = _objData.SelectTransactionRecord(_Query)

            If _myTable.Rows.Count > 0 Then
                GridView1.DataSource = _myTable
                GridView1.DataBind()

                Alert.Show("'Please complete " & _TabName & " transactions!'")

                fillDGBalance = 0
            Else
                fillDGBalance = 1
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Function

#End Region

#Region " Events "

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        _cls = New clsSetup
        _objData = New Financial_Year_Process
        Dim i As Integer = 0
        ' Dim _myTable As DataTable
        Try
            If Not Page.IsPostBack Then
                Session("UserName") = User.Identity.Name
                Dim blnLogin As Boolean = False
                If Session("InventoryUserRights") Is Nothing Then
                    'FROM MASTER SETUP
                    Dim userBO As New LoginBusinessObject()
                    Dim rst As Result = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Common.Modules.Inventory)
                    If rst.IsSuccessful Then
                        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                            Session("InventoryUserRights") = rst.ResultSet.Tables(0)
                        Else
                            Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                            Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                            Exit Sub
                        End If
                    End If
                End If
                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), FormID, "CanPrepare") = False Then
                    'Me.btnSubmit.Enabled = False
                    Me.gvFinancialBalance.Enabled = False
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), FormID, "CanView") = False Then
                        Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                        Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                        Exit Sub
                    End If
                Else
                    'Me.btnSubmit.Enabled = True
                    Me.gvFinancialBalance.Enabled = True
                End If

                LoadFinancialDates()
                LoadFinancialYearBalanceStatus()

            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Sub LoadFinancialDates()
        Dim dt As DataTable
        dt = _objData.SelectFinancialYearRecord()
        If dt.Rows.Count > 0 Then
            Me.txtStartDate.Text = CDate(dt(0)("Start_Date")).ToString("dd/MM/yyyy")
            Me.txtEndDate.Text = CDate(dt(0)("End_Date")).ToString("dd/MM/yyyy")
        End If
    End Sub

    Sub LoadFinancialYearBalanceStatus()
        Dim dt As DataTable
        dt = _objData.SelectFinancialYearBalanceStatusRecord
        gvFinancialBalance.datasource = dt
        gvFinancialBalance.databind()
    End Sub

    Protected Sub gvFinancialBalance_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvFinancialBalance.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim startDate As Date
            Dim endDate As Date
            Dim btnTransfer, btnTransferPrice As Button
            Dim drv As DataRowView
            drv = CType(e.Row.DataItem, DataRowView)
            btnTransfer = CType(e.Row.FindControl("btnTransfer"), Button)
            btnTransferPrice = CType(e.Row.FindControl("btnTransferPrice"), Button)
            startDate = DateTime.ParseExact(e.Row.Cells(1).Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
            endDate = DateTime.ParseExact(e.Row.Cells(2).Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)

            If Not IsDBNull(drv("Balance_Date")) Then
                If e.Row.Cells(1).Text = Me.txtStartDate.Text Then
                    btnTransferPrice.Visible = True
                Else
                    btnTransferPrice.Visible = False
                End If
                btnTransfer.CssClass = ""
                btnTransfer.Enabled = False
                btnTransfer.Text = "Opening Balances Transfered"
            Else
                btnTransferPrice.Visible = False
                If Not (Now >= startDate And Now <= endDate) And endDate < Now Then
                    btnTransfer.Text = "Transfer old Opening Balance"
                ElseIf Not (Now >= startDate And Now <= endDate) And startDate > Now Then
                    btnTransfer.CssClass = ""
                    btnTransfer.Enabled = False
                    btnTransfer.Text = "Not Allowed"
                End If
            End If

            If e.Row.Cells(1).Text = Me.txtStartDate.Text Then
                e.Row.CssClass = "Selected-Row-Class"
                CType(e.Row.FindControl("btnView"), LinkButton).Visible = True
            Else
                CType(e.Row.FindControl("btnView"), LinkButton).Visible = False
            End If

        End If
    End Sub

    Protected Sub gvFinancialBalance_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvFinancialBalance.RowCommand
        Dim _ReturnValue(), _RetVal As String
        If e.CommandName = "transfer" Then

            _myCnn = New SqlConnection(Connections.INVENTORY)
            Try

                If fillDGBalance("Select Transaction_Id, Issue_Date From Issue_Master where Is_Active=1 and Checked_By = ''", "Issue") = 0 Then Exit Sub
                If fillDGBalance("Select Transaction_Id, Receipt_Date From Receipt_Master where Is_Active=1 and Checked_By = ''", "Receipt") = 0 Then Exit Sub

                Dim commandArgs() As String = e.CommandArgument.ToString.Split(New Char() {Microsoft.VisualBasic.ChrW(44)})
                Dim FirstArgument As Date = Convert.ToDateTime(commandArgs(0)).Date
                Dim SecondArgument As String = commandArgs(1)

                Dim _BalanceDate() As String = Nothing
                Dim balancedate As String
                ' balancedate = CDate(e.CommandArgument).ToString("MM/dd/yyyy")
                balancedate = CDate(txtStartDate.Text).ToString("MM/dd/yyyy")
                If balancedate.Length = 10 Then
                    _BalanceDate = balancedate.Split("/")
                    _BalanceDate(0) = _BalanceDate(2) & "-" & _BalanceDate(0) & "-" & _BalanceDate(1)
                End If

                Dim param As New ArrayList
                Dim paramValues As New ArrayList
                _myCnn.Open()

                param.Add("CreateById")
                paramValues.Add(User.Identity.Name)
                param.Add("Balance_Date")
                paramValues.Add(_BalanceDate(0))
                param.Add("Property_ID")
                paramValues.Add(SecondArgument)

                _RetVal = _cls.ExecuteProcedure("SP_INVENTORY_ITEM_BALANCE_TRANSFER", param, paramValues)
                _ReturnValue = _RetVal.Split(";")


                If _ReturnValue(0) = "0" Then
                    lblerror.Text = _ReturnValue(1)
                    Exit Sub
                Else
                    lblerror.Text = ""
                End If

                LoadFinancialDates()
                LoadFinancialYearBalanceStatus()
                Alert.Show("Opening balances and Transaction IDs for the new financial year have been setup!")

            Catch ex As Exception
                lblerror.Text = ex.ToString
            Finally
                _myCnn.Close()
                _myCnn.Dispose()
                _myTrans = Nothing
            End Try

        ElseIf e.CommandName.ToLower = "view" Then
            Dim commandArgs() As String = e.CommandArgument.ToString.Split(New Char() {Microsoft.VisualBasic.ChrW(44)})
            Dim FirstArgument As Date = Convert.ToDateTime(commandArgs(0)).Date
            Dim SecondArgument As String = commandArgs(1)
            FillItemPrice(FirstArgument, SecondArgument)

        ElseIf e.CommandName.ToLower = "transferprice" Then

            Dim commandArgs() As String = e.CommandArgument.ToString.Split(New Char() {Microsoft.VisualBasic.ChrW(44)})
            Dim FirstArgument As Date = Convert.ToDateTime(commandArgs(0)).Date
            Dim SecondArgument As String = commandArgs(1)

            Dim param As New ArrayList
            Dim paramValues As New ArrayList

            param.Add("Financial_Date")

            ' paramValues.Add(CDate(e.CommandArgument).ToString("MM/dd/yyyy"))
            paramValues.Add(CDate(txtStartDate.Text).ToString("MM/dd/yyyy"))

            param.Add("Property_ID")
            paramValues.Add(SecondArgument)

            _RetVal = _cls.ExecuteProcedure("SP_INVENTORY_ITEM_PRICE_TRANSFER", param, paramValues)
            _ReturnValue = _RetVal.Split(";")

            If _ReturnValue(0) = "0" Then
                lblerror.Text = _ReturnValue(1)
                Exit Sub
            Else
                FillItemPrice(txtStartDate.Text, SecondArgument)
                Alert.Show("Unit Prices transfered successfully!")
            End If
        End If
    End Sub

    Sub FillItemPrice(ByVal Balance_Date As Date, ByVal Property_ID As Integer)
        Dim dt As DataTable

        dt = _objData.SelectFinancialYearBalancePriceRecord(Balance_Date, Property_ID)
        Me.hdnBalanceDate.Value = Balance_Date.ToString("yyyy/MM/dd")
        Me.hdnProperty_ID.Value = Property_ID.ToString()
        Me.gvAvgPrice.DataSource = dt
        Me.gvAvgPrice.DataBind()
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim _ReturnValue(), _RetVal As String
        Dim idx As Integer = 0
        Dim chbSelect As CheckBox
        Dim txtUnitPrice As TextBox

        _myCnn = New SqlConnection(Connections.INVENTORY)
        Try
            _myCnn.Open()
            _myTrans = _myCnn.BeginTransaction

            If Me.gvAvgPrice.Rows.Count > 0 Then
                For Each row As GridViewRow In Me.gvAvgPrice.Rows
                    chbSelect = CType(row.FindControl("chkselect"), CheckBox)
                    If chbSelect.Checked Then
                        idx += 1
                        txtUnitPrice = CType(row.FindControl("txtUnitPrice"), TextBox)
                        _RetVal = _cls.Insert(_myCnn, _myTrans, "Update Financial_Year_Balance Set Unit_Price='" & txtUnitPrice.Text & "' Where Item_ID='" & row.Cells(2).Text & "' and Balance_Date='" & Me.hdnBalanceDate.Value & "' and Property_ID='" & Me.hdnProperty_ID.Value & "' ")

                        _ReturnValue = _RetVal.Split(";")
                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                            _myTrans.Rollback()
                            Exit Sub
                        End If
                    End If
                Next

                _myTrans.Commit()

                If idx > 0 Then
                    Alert.Show("Unit Prices updated successfully!")
                Else
                    Alert.Show("No Item selected!")
                End If

            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally
            _myCnn.Close()
            _myCnn.Dispose()
            _myTrans = Nothing
        End Try

    End Sub

    Protected Sub gvAvgPrice_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvAvgPrice.DataBound
        If Me.gvAvgPrice.Rows.Count = 0 Then
            Me.btnUpdate.Visible = False
        Else
            Me.btnUpdate.Visible = True
        End If
    End Sub

#End Region
End Class