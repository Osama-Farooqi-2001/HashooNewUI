Imports System.Data
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports System.Web.Services

Partial Class Inventory_Transactions_ReceiptList
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    'Private _myDs As DataSet
    Private _objDataDetail As Receipt_Detail
    Private TSBO As TransactionStatusBusinessObject
    Private Const pageSize As Integer = 50
    Dim ReceiptListID As Integer = 162
    Dim BranchID As Integer
    Dim ReceiptFormID As Integer = 163
#End Region

#Region "Procedure"

    Private Sub fillDDL()
        Try
            fillddlOriginType()
            fillddlOriginID("S")

            fillddlFormID()
            fillddlWarehouseID()
            fillddlPreparedByID()
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlPreparedByID()
        Dim _myTable As DataTable
        Try
            'lblForm.Visible = True
            ddlFormID.Visible = True

            _myTable = _cls.QueryTable("SELECT DISTINCT Make_ID, CASE WHEN EMP.Middle_Name IS NULL  THEN EMP.First_Name +  ' ' + EMP.Last_Name ELSE EMP.First_Name +  ' ' + EMP.Middle_Name + ' ' + EMP.Last_Name END AS NAME FROM RECEIPT_MASTER RM INNER JOIN SETUP_EMPLOYEE_PERSONAL_MASTER EMP ON RM.Make_ID = EMP.Employee_ID")

            ddlPreperedBy.DataSource = _myTable
            ddlPreperedBy.DataMember = _myTable.TableName
            ddlPreperedBy.DataTextField = "Name"
            ddlPreperedBy.DataValueField = "Make_ID"
            ddlPreperedBy.DataBind()
            'Me.ddlPreperedBy.Items.Insert(0, New ListItem("< All >", "0"))
            Me.ddlPreperedBy.Items.Insert(0, New ListItem("All", "0")) 'Changes by Owais'

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlFormID()
        Dim _myTable As DataTable
        Try
            'lblForm.Visible = True
            ddlFormID.Visible = True

            _myTable = _cls.QueryTable("select f.Form_id , f.name 'Name' from inventory_setup_Form_master f where f.Type=(Select Form_Type_ID from inventory_Setup_Form_Type_Master where Type_Name= 'Receipt') order by 2")

            ddlFormID.DataSource = _myTable
            ddlFormID.DataMember = _myTable.TableName
            ddlFormID.DataTextField = "Name"
            ddlFormID.DataValueField = "Form_ID"
            ddlFormID.DataBind()
            ddlFormID.SelectedValue = 1
            'Me.ddlFormID.Items.Insert(0, New ListItem("< All >", "0"))
            'Me.ddlFormID.Items.Insert(0, New ListItem("All", "0")) 'Changes by Owais'

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlOriginType()
        Dim _myTable As DataTable
        Try
            ' lblOrigin.Visible = True
            ddlOriginType.Visible = True
            AppUtility.setConfig()
            _myTable = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Tables(0)

            ddlOriginType.DataSource = _myTable
            ddlOriginType.DataMember = _myTable.TableName
            ddlOriginType.DataTextField = "Name"
            ddlOriginType.DataValueField = "id"
            ddlOriginType.DataBind()
            ddlOriginType.SelectedValue = "S"
            'Me.ddlOriginType.Items.Insert(0, New ListItem("< All >", "0"))
            'Me.ddlOriginType.Items.Insert(0, New ListItem("All", "0")) 'Changes by Owais'

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlOriginID(ByVal _OriginTypeID As String)
        Dim _dt As DataTable
        Try

            'Select Case _OriginTypeID 'Changes by Owais'
            '    Case "C"
            '        _dt = _cls.QueryTable("select CustomerID id,CustomerName Name from customerprofile ORDER BY 2")

            '    Case "S"
            '        _dt = _cls.QueryTable("select Supplier_ID id,supplier_Name name from setup_supplier_master WHERE IsActive = 1 ORDER BY 2")

            '    Case "D"
            '        _dt = _cls.QueryTable("select department_ID id,Name name from setup_department_master ORDER BY 2")

            '    Case "St"
            '        _dt = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master WHERE IsActive = 1 ORDER BY 2")
            'End Select

            _dt = TSBO.GetReciptListBranch(AppUtility.GetEmployeeID).ResultSet.Tables(0) 'Changes by Owais'
            BranchID = Convert.ToInt32(_dt.Rows(0)("Branch_ID"))
            '_cls.QueryTable("SELECT Branch_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID =" + AppUtility.GetEmployeeID)

            Dim _ds As Result = TSBO.GetOrginTypeID(_OriginTypeID, "", AppUtility.SelectedCompanyID, Convert.ToInt32(_dt.Rows(0)("Branch_ID")))

            If _OriginTypeID = "0" Then
                txtOriginID.Text = ""
                HttpContext.Current.Session("OriginData") = Nothing
            Else
                If _ds.ResultSet.Tables(0).Rows.Count > 0 Or Not IsNothing(_ds.ResultSet.Tables(0)) Then
                    HttpContext.Current.Session("OriginData") = _ds.ResultSet.Tables(0)
                End If
                '_dt.Rows(0)(0) = "0"
                '_dt.Rows(0)(1) = "< All >"
                'ddlOriginID.DataSource = _ds.ResultSet.Tables(0)
                'ddlOriginID.DataMember = _dt.TableName
                'ddlOriginID.DataTextField = "Name"
                'ddlOriginID.DataValueField = "ID"
                'ddlOriginID.DataBind()
                'Me.ddlOriginID.Items.Insert(0, New ListItem("< All >", "0"))

            End If
            'ddlSite.Items.Clear()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlStatus()
        Dim _dsTemp As New DataSet
        Try
            If Session("DSTransactionStatus") Is Nothing Then
                _dsTemp.ReadXml(Request.PhysicalApplicationPath & "Inventory\xml\TransactionStatus.xml")
                '_dsTemp = CreateDataSetRow(_dsTemp, 0, "< All >")
                Session("DSTransactionStatus") = _dsTemp
            End If

            _dsTemp = CType(Session("DSTransactionStatus"), DataSet)
            ddlStatus.DataSource = _dsTemp.Tables(0)
            ddlStatus.DataMember = _dsTemp.Tables(0).TableName
            ddlStatus.DataTextField = "Name"
            ddlStatus.DataValueField = "ID"
            ddlStatus.DataBind()
            Me.ddlStatus.SelectedValue = 1

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlWarehouseID()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select Warehouse_ID AS id,Warehouse_Name AS name from setup_warehouse_master WHERE 1=1 AND Branch_Id = " + BranchID.ToString() + " order by 2")

            ddlWarehouseID.DataSource = _myTable
            ddlWarehouseID.DataMember = _myTable.TableName
            ddlWarehouseID.DataTextField = "Name"
            ddlWarehouseID.DataValueField = "id"
            ddlWarehouseID.DataBind()
            'Me.ddlWarehouseID.Items.Insert(0, New ListItem("< All >", "0"))
            Me.ddlWarehouseID.Items.Insert(0, New ListItem("All", "0")) 'Changes by Owais'

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillGridView1(ByVal Status As String)
        Dim _myDs As DataSet
        Dim _SqlWhere, _checkColumn, _SqlTable As String
        _checkColumn = ""
        _SqlWhere = ""
        _SqlTable = ""
        Try
            lblerror.Text = String.Empty
            btnFirst.Visible = True
            btnPrevious.Visible = True
            btnNext.Visible = True
            btnLast.Visible = True
            lblCurrentPage.Visible = True
            lbltotalPages.Visible = True
            lblPageText1.Visible = True
            lblPageText2.Visible = True

            Session("startRowIndex") = ViewState("startRowIndex")
            Session("currentPageNumber") = ViewState("currentPageNumber")

            If Request.QueryString("Status") = "NextLevelAction" Then
                ddlStatus.SelectedItem.Selected = False
                ddlStatus.Items.FindByText("Pending Next Level Action").Selected = True
                ddlStatus.Enabled = False
                ddlStatus.SelectedValue = 2
                Status = 2
                If ddlStatus.Items.IndexOf(ddlStatus.Items.FindByValue(User.Identity.Name)) Then
                    'ddlPreparedBy.SelectedValue = User.Identity.Name
                End If
            End If

            Dim rst As Result
            Dim FromDate As String
            Dim ToDate As String
            Dim Document_ID As String
            Dim POID As String
            Dim OriginID As Integer, From_Site_ID As Integer, Warehouse_ID As Integer
            If hdnOriginID.Value <> "" And hdnOriginID.Value <> "0" Then
                OriginID = CType(hdnOriginID.Value, Int64)
            Else
                OriginID = 0
            End If

            From_Site_ID = 0

            If txtPOID.Text <> "" Then
                POID = txtPOID.Text.Trim
            Else
                POID = ""
            End If

            If ddlFormID.SelectedValue > 0 Then
                Document_ID = CType(ddlFormID.SelectedItem.Text, String)
            Else
                Document_ID = Nothing
            End If

            If Me.ddlWarehouseID.SelectedValue <> "0" And ddlWarehouseID.SelectedValue <> "" Then
                Warehouse_ID = CType(ddlWarehouseID.SelectedValue, Int64)
            Else
                Warehouse_ID = 0
            End If

            If (txtFromDate.Text <> "" And txtFromDate.Text.Length = 10) And (txtToDate.Text <> "" And txtToDate.Text.Length = 10) Then
                FromDate = DateTime.ParseExact(txtFromDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
                ToDate = DateTime.ParseExact(txtToDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)

            ElseIf txtFromDate.Text <> "" And txtFromDate.Text.Length = 10 Then
                FromDate = DateTime.ParseExact(txtFromDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("MM/dd/yyyy")
                ToDate = Nothing
            ElseIf txtToDate.Text <> "" And txtToDate.Text.Length = 10 Then
                FromDate = Nothing
                ToDate = DateTime.ParseExact(txtToDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
            Else
                FromDate = Nothing
                ToDate = Nothing
            End If

            If Me.txtItem.Text.Length > 0 Then
                hdnitemCode.Value = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
            Else
                hdnitemCode.Value = Nothing
            End If

            rst = Me.TSBO.GetReceiptTransactionData(Status, Me.txtTransactionID.Text.Trim, Me.ddlOriginType.SelectedValue, OriginID, From_Site_ID, "", ddlPreperedBy.SelectedValue, Document_ID, Warehouse_ID, "", User.Identity.Name, Me.hdnitemCode.Value, FromDate, ToDate, POID, ViewState("startRowIndex"), pageSize, "Receipt_Master")
            _myDs = rst.ResultSet

            'ViewState("TotalRows") = _myDs.Tables(1).Rows(0)(0)
            If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                ViewState("TotalRows") = _myDs.Tables(0).Rows(0)("SNO") 'Changes by Owais
            Else
                ViewState("TotalRows") = 0
            End If

            '_myDs.Tables(1).Rows.Clear()

            If ViewState("currentPageNumber") = 0 Then
                ViewState("currentPageNumber") = 1
            End If

            '_myDs.Tables(0).Columns.RemoveAt(3)  ' remove Origin Type column
            Session("GVTransaction") = _myDs

            If rst.ResultSet.Tables(0).Rows.Count > 0 Then 'Changes by Owais
                GridView1.DataSource = _myDs.Tables(0)
                GridView1.DataBind()

                GridView2.DataSource = _myDs.Tables(0)
                GridView2.DataBind()


            Else
                GridView1.DataSource = Nothing
                GridView1.DataBind()

                GridView2.DataSource = Nothing
                GridView2.DataBind()
            End If
            setPages()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

            _myDs = Nothing
        End Try
    End Sub


#End Region

#Region " Events "
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim i As Integer = 0
        _cls = New clsSetup
        TSBO = New TransactionStatusBusinessObject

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
                            blnLogin = True
                        Else
                            blnLogin = False
                        End If
                    End If
                Else
                    blnLogin = True
                End If

                If Not blnLogin Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default4.aspx'</Script>")
                    Exit Sub
                End If
                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), ReceiptListID, "CanView") = False Then
                    Response.Write("<Script Language=JavaScript>alert('You aren't allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default4.aspx'</Script>")
                    Exit Sub
                End If
                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), ReceiptFormID, "CanPrepare") Then
                    'Me.btnCreate.Enabled = True
                    Me.btnCreate.Visible = True 'Changes by Owais'
                Else
                    'Me.btnCreate.Enabled = False
                    Me.btnCreate.Visible = False 'Changes by Owais'
                End If

                fillddlStatus()
                fillDDL()
                ViewState("startRowIndex") = 0
                ViewState("currentPageNumber") = 0
                fillGridView1(ddlStatus.SelectedValue)
            End If

        Catch ex As Exception
            lblerror.Text = lblerror.Text & ex.ToString
        End Try
    End Sub
    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click
        Try

            ViewState("startRowIndex") = 0
            ViewState("currentPageNumber") = 0

            fillGridView1(ddlStatus.SelectedValue)

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    Private Sub ddlOriginType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlOriginType.SelectedIndexChanged
        fillddlOriginID(ddlOriginType.SelectedValue)
    End Sub
    Protected Sub ChangePage(ByVal sender As Object, ByVal e As CommandEventArgs)
        Dim _dtTemp As DataTable = CType(Session("GVTransaction"), DataSet).Tables(0)

        Select Case e.CommandName

            Case "First"
                ViewState("currentPageNumber") = 1
                ViewState("startRowIndex") = 0

            Case "Previous"
                ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) - 1
                ViewState("startRowIndex") = CType(ViewState("startRowIndex"), Integer) - pageSize

            Case "Next"
                ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) + 1
                ViewState("startRowIndex") = CType(ViewState("startRowIndex"), Integer) + pageSize

            Case "Last"
                ViewState("startRowIndex") = pageSize * (lbltotalPages.Text - 1)
                'ViewState("startRowIndex") = CType(ViewState("startRowIndex"), Integer) + (ViewState("TotalRows") - (pageSize * ViewState("currentPageNumber")))
                ViewState("currentPageNumber") = lbltotalPages.Text
        End Select

        fillGridView1(ddlStatus.SelectedValue)
    End Sub
    Private Function CalculateTotalPages(ByVal totalrows As Double) As Integer
        Return (Math.Ceiling(totalrows / pageSize))
    End Function
    Private Sub setPages()
        lbltotalPages.Text = ""
        lblCurrentPage.Text = ""
        Try
            lbltotalPages.Text = CalculateTotalPages(ViewState("TotalRows")).ToString()
            lblCurrentPage.Text = IIf(ViewState("currentPageNumber") Is Nothing, "0", ViewState("currentPageNumber").ToString())

            If lblCurrentPage.Text = 0 Or lbltotalPages.Text = 0 Then
                Me.btnPrevious.Enabled = False
                Me.btnFirst.Enabled = False
                Me.btnNext.Enabled = False
                Me.btnLast.Enabled = False
            Else
                If ViewState("currentPageNumber") = 1 Then
                    Me.btnPrevious.Enabled = False
                    Me.btnFirst.Enabled = False

                    If Integer.Parse(lbltotalPages.Text) > 0 Then
                        Me.btnNext.Enabled = True
                        Me.btnLast.Enabled = True
                    Else
                        Me.btnNext.Enabled = False
                        Me.btnLast.Enabled = False
                    End If
                Else
                    btnPrevious.Enabled = True
                    btnFirst.Enabled = True

                End If

                If ViewState("currentPageNumber") = Integer.Parse(lbltotalPages.Text) Then
                    btnNext.Enabled = False
                    btnLast.Enabled = False
                Else
                    btnNext.Enabled = True
                    btnLast.Enabled = True
                End If
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    Protected Sub btnCreate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCreate.Click
        Response.Redirect("receipt.aspx", True)
    End Sub
    Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibtnExport.Click
        GridViewExportUtil.Export("ReceiptListReport.xls", Me.GridView1)
    End Sub
    <WebMethod()> _
<Script.Services.ScriptMethod()> _
    Public Shared Function GetItemList( _
ByVal prefixText As String, _
ByVal count As Integer) As String()

        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("ItemsByCategory")

        If dt Is Nothing Then
            Dim _obj As New Receipt_Detail
            dt = _obj.GetItemMasterData("All").Tables(0)
            HttpContext.Current.Session("ItemsByCategory") = dt
        End If

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = "Name like  '%" & prefixText & "%' OR Item_ID Like '%" & prefixText & "%'"
            dv.Sort = "Name Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Name") + "    ---    " + dvr.Item("Item_ID"), dvr.Item("Item_ID")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function

#End Region

#Region "Web Methods"

    <WebMethod()> _
     <Script.Services.ScriptMethod()> _
    Public Shared Function GetOriginList( _
  ByVal prefixText As String, _
  ByVal count As Integer) As String()
        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        'dt = HttpContext.Current.Session("OriginData")
        Dim suggestions As List(Of String) = New List(Of String)()
        If Not IsNothing(CType(HttpContext.Current.Session("OriginData"), DataTable)) Then

            dt = CType(HttpContext.Current.Session("OriginData"), DataTable)
        End If
        If (dt IsNot Nothing) Then
            dv = dt.Copy().DefaultView
            dv.RowFilter = "Name Like  '%" & prefixText & "%' "
            dv.Sort = "Name Asc"
            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv
                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("ID").ToString() & " | " + dvr("Name").ToString(), dvr("Name").ToString()))
                    indx += 1
                End If
            Next
        End If

        Return suggestions.ToArray()
    End Function

#End Region

End Class
