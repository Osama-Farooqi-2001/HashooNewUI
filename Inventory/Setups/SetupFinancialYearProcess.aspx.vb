Imports System.Data.SqlClient
Imports System.Data
Imports Comstar.Modules.Common
'Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL
Imports Comstar.Security.SecurityDAL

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
                'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('Please complete " & _TabName & " transactions!')", True)
                Alert.Show("'Please complete " & _TabName & " transactions!'")
                'Response.Write("<Script Language=JavaScript>alert('Please complete " & _TabName & " transactions.')</Script>")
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
                    Dim rst As Result = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Inventory)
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
            '    'Dim _myTable As DataTable

            '    '_myCnn = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("SQLConnectionStringInventory").ConnectionString)
            _myCnn = New SqlConnection(Connections.INVENTORY)
            Try


                '_myTable = _objData.SelectSystemSetupRecord()

                'If _myTable.Rows.Count = 0 Then
                '    'Response.Write("<Script Language=JavaScript>alert('There is no record found in the System Setup table. Please contact your administrator!')</Script>")
                '    'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('Error: No record found of financial year date in the System Setup table, Please contact your administrator!')", True)
                '    Alert.Show("Error: No record found of financial year date in the System Setup table, Please contact your administrator!")
                '    Exit Sub
                'End If

                '_StartDate = Me.txtStartDate.Text.Split("/")
                '_StartDate(0) = _StartDate(2) & "-" & _StartDate(1) & "-" & _StartDate(0)
                '_BalanceDate = Me.txtOpeningBalanceDate.Text.Split("/")
                '_BalanceDate(0) = _BalanceDate(2) & "-" & _BalanceDate(1) & "-" & _BalanceDate(0)
                '_EndDate = Me.txtEndDate.Text.Split("/")
                '_EndDate(0) = _EndDate(2) & "-" & _EndDate(1) & "-" & _EndDate(0)


                'Dim startDate As Date = DateTime.ParseExact(Me.txtStartDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
                'Dim endDate As Date = DateTime.ParseExact(Me.txtEndDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)

                'If startDate >= endDate Then
                '    Me.lblerror.Text = "Error: End Date must be greater than Start date!"
                '    Exit Sub

                'ElseIf startDate > Now Then
                '    Me.lblerror.Text = "Error: Start Date must be less than or equal to current date!"
                '    Exit Sub

                'End If



                '''''If fillDGBalance("Select Transaction_Id, Source_Ref_No 'Receipt Ref.', External_Ref_No1 'MRR Ref.', External_Ref_No2 'PHF Ref.', Issue_Date From Issue_Master where Is_Active=1 and Checked_By = ''", "Issue") = 0 Then Exit Sub

                ' If fillDGBalance("Select Transaction_Id, Source_Ref_No 'Issue Ref.', External_Ref_No 'Transportation Ref.', Dispatch_Date From Material_Dispatch_Master where Received_By = ''", "Material Dispatch") = 0 Then Exit Sub
                ' If fillDGBalance("Select Transaction_Id, External_Ref_No1 'PHF Ref.', Material_Required_Date, MRR_Date From MRR_master where IsActive=1 And Received_By = ''", "MRR") = 0 Then Exit Sub


                '''''''' If fillDGBalance("Select Transaction_Id, Source_Ref_No 'PO/Issue Ref.', External_Ref_No1 'PHF Ref.', Receipt_Date From Receipt_Master where Is_Active=1 and Checked_By = ''", "Receipt") = 0 Then Exit Sub


                _myCnn.Open()
                _myTrans = _myCnn.BeginTransaction
                _RetVal = _cls.Insert(_myCnn, _myTrans, "insert into Financial_Year_Balance (Current_Balance_ID, Item_ID,Balance_Quantity,Balance_Date,Warehouse_ID,Status_ID,Nature_ID,Created_By_ID,Created_Date) Select Current_Balance_ID, Item_ID,Balance_Quantity,'" & CDate(e.CommandArgument).ToString("MM/dd/yyyy") & "', Warehouse_ID,Status_ID, Nature_ID,'" & User.Identity.Name & "' , getDate() from Current_Balance CB where CB.Current_Balance_ID in (select max(Current_Balance_ID) from Current_Balance where Created_Date < '" & CDate(e.CommandArgument).ToString("MM/dd/yyyy") & "' group by Item_ID,Warehouse_ID,Status_ID,Nature_ID)")


                _ReturnValue = _RetVal.Split(";")
                If _ReturnValue(0) = "0" Then
                    lblerror.Text = _ReturnValue(1)
                    _myTrans.Rollback()
                    Exit Sub
                Else
                    _RetVal = _cls.Insert(_myCnn, _myTrans, "insert into Financial_Year_Balance_Detail1 (Financial_Year_Balance_ID,Item_ID,Quantity,Serial_No) select FYB.Financial_Year_Balance_ID,FYB.Item_ID,1 as Quantity,CBD.Serial_No from Financial_Year_Balance FYB, Current_Balance_Detail1 CBD where FYB.Current_Balance_ID=CBD.Current_Balance_ID And FYB.Item_ID=CBD.Item_ID And FYB.Balance_Date='" & CDate(e.CommandArgument).ToString("MM/dd/yyyy") & "'")

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                        _myTrans.Rollback()
                        Exit Sub
                    Else
                        _myTrans.Commit()
                    End If
                End If
                ''Update Avg Price
                'Dim _sql As New StringBuilder("")
                '_sql.Append("WITH DATA AS (")
                '_sql.Append("select Item_ID,Sum(Balance_Quantity) as TotalQuantity,dbo.GET_AVG_UNIT_PRICE(Item_ID,'" & CDate(e.CommandArgument).ToString("MM/dd/yyyy") & "')AvgPrice from financial_year_balance ")
                '_sql.Append("where Balance_Date='" & CDate(e.CommandArgument).ToString("MM/dd/yyyy") & "'")
                '_sql.Append("Group BY Item_ID)")
                '_sql.Append("Update financial_year_balance Set Unit_Price=D.AvgPrice FROM Financial_Year_Balance FYB ")
                '_sql.Append("JOIN Data D on FYB.Item_ID=D.Item_ID and FYB.Balance_Date='" & CDate(e.CommandArgument).ToString("MM/dd/yyyy") & "'")
                '_RetVal = _cls.Insert(_myCnn, _myTrans, _sql.ToString)
                '_ReturnValue = _RetVal.Split(";")
                'If _ReturnValue(0) = "0" Then
                '    lblerror.Text = _ReturnValue(1)
                '    _myTrans.Rollback()
                '    Exit Sub
                'Else
                '    _myTrans.Commit()
                'End If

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
            FillItemPrice(e.CommandArgument)

        ElseIf e.CommandName.ToLower = "transferprice" Then
            Dim param As New ArrayList
            Dim paramValues As New ArrayList
            param.Add("Financial_Date")
            paramValues.Add(CDate(e.CommandArgument).ToString("MM/dd/yyyy"))
            _RetVal = _cls.ExecuteProcedure("SP_INVENTORY_TRANSFER_ITEMPRICE", param, paramValues)
            _ReturnValue = _RetVal.Split(";")

            If _ReturnValue(0) = "0" Then
                lblerror.Text = _ReturnValue(1)
                Exit Sub
            Else
                FillItemPrice(e.CommandArgument)
                Alert.Show("Unit Prices transfered successfully!")
            End If
        End If
    End Sub

    Sub FillItemPrice(ByVal Balance_Date As Date)
        Dim dt As DataTable
        dt = _objData.SelectFinancialYearBalancePriceRecord(Balance_Date)
        Me.hdnBalanceDate.Value = Balance_Date.ToString("yyyy/MM/dd")
        Me.gvAvgPrice.DataSource = dt
        Me.gvAvgPrice.DataBind()
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim _ReturnValue(), _RetVal As String
        Dim idx As Integer = 0
        _myCnn = New SqlConnection(Connections.INVENTORY)
        Try
            _myCnn.Open()
            _myTrans = _myCnn.BeginTransaction

            Dim chbSelect As CheckBox
            Dim txtUnitPrice As TextBox
            If Me.gvAvgPrice.Rows.Count > 0 Then
                For Each row As GridViewRow In Me.gvAvgPrice.Rows
                    chbSelect = CType(row.FindControl("chkselect"), CheckBox)
                    If chbSelect.Checked Then
                        idx += 1
                        txtUnitPrice = CType(row.FindControl("txtUnitPrice"), TextBox)
                        _RetVal = _cls.Insert(_myCnn, _myTrans, "Update Financial_Year_Balance Set Unit_Price='" & txtUnitPrice.Text & "' Where Item_ID='" & row.Cells(2).Text & "' and Balance_Date='" & Me.hdnBalanceDate.Value & "' ")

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

