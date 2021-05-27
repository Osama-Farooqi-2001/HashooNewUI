Imports System.Data
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports System.Web.Services

Partial Class Inventory_Transactions_mrrList
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Private pageSize As Integer
    Private TSBO As TransactionStatusBusinessObject
    Dim MRRListID As Integer = 158
    Dim MRRFormID As Integer = 159
#End Region

#Region "Procedure"

    Private Sub fillDDL()
        Try
            fillddlOriginType()
            fillddlOriginID("0", User.Identity.Name)
            fillddlPurposeID()
            'fillddlServiceID()
            fillddlItemIssueStatus()
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    Private Sub fillddlOriginType()
        Dim _myTable As DataTable
        Try
            '  lblOrigin.Visible = True
            ddlOriginType.Visible = True
            AppUtility.setConfig()
            _myTable = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Tables(0)
            _myTable.Rows.RemoveAt(3)

            _myTable.DefaultView.Sort = "Name ASC"
            _myTable = _myTable.DefaultView.ToTable()

            ddlOriginType.DataSource = _myTable
            ddlOriginType.DataMember = _myTable.TableName
            ddlOriginType.DataTextField = "Name"
            ddlOriginType.DataValueField = "id"
            ddlOriginType.DataBind()
            Me.ddlOriginType.Items.Insert(0, New ListItem("< All >", "-1"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
        'Dim _myTable As DataTable
        'AppUtility.setConfig()
        '_myTable = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Tables(0)
        '_myTable.Rows.RemoveAt(1)
        'ddlRFTypeID.DataSource = _myTable
        'ddlRFTypeID.DataTextField = "Name"
        'ddlRFTypeID.DataValueField = "id"
        ''ddlRFTypeID.SelectedValue = "C"
        'ddlRFTypeID.DataBind()
        'ddlRFTypeID.Items.Insert(0, New ListItem("--Select--", ""))
        'ddlRFTypeID.SelectedIndex = -1
    End Sub
    Private Sub fillddlOriginID(ByVal _OriginTypeID As String, ByVal User_ID As String)
        Dim _dt As DataTable

        Try
            Select Case _OriginTypeID
                Case "E"                    
                    _dt = _cls.QueryTable("SELECT EMP.Employee_ID ,	CASE WHEN EMP.Middle_Name IS NULL THEN EMP.First_Name +  ' ' + EMP.Last_Name ELSE EMP.First_Name +  ' ' + EMP.Middle_Name + ' ' + EMP.Last_Name END AS name FROM SETUP_EMPLOYEE_PERSONAL_MASTER AS EMP HERE Branch_Id = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = " + User_ID + ") ORDER BY 2")

                Case "S"
                    _dt = _cls.QueryTable("select Supplier_ID id,supplier_Name name from setup_supplier_master  order by 2")

                Case "D"
                    _dt = _cls.QueryTable("select department_ID id,Name name from setup_department_master WHERE Department_ID = (SELECT Department_Id FROM SETUP_EMPLOYEE_COMPANY_MASTER WHERE Employee_ID = (SELECT Employee_ID FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = " + User_ID + ")) order by 2")

                Case "B"
                    _dt = _cls.QueryTable("SELECT Branch_ID id,Branch_Name name from [PSL].dbo.setup_Branch_master UNION SELECT Branch_ID id,Branch_Name name from [HHL].dbo.setup_Branch_master WHERE 1=1 AND IsActive = 1 ORDER BY 2")

                Case "W"
                    _dt = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master order by 2")
            End Select

            If _OriginTypeID = "0" Then
                'ddlOriginID.Items.Clear()
            Else
                '_dt.Rows(0)(0) = "0"
                '_dt.Rows(0)(1) = "< All >"
                'ddlOriginID.DataSource = _dt
                'ddlOriginID.DataMember = _dt.TableName
                'ddlOriginID.DataTextField = "name"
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
            'Me.ddlStatus.Items.Insert(0, New ListItem("< All >", "-1"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    Private Sub fillddlItemIssueStatus()
        Dim _dsTemp As New DataSet
        Try
            If Session("DSItemIssueStatus") Is Nothing Then
                _dsTemp.ReadXml(Request.PhysicalApplicationPath & "Inventory\xml\ItemIssueStatus.xml")
                '_dsTemp = CreateDataSetRow(_dsTemp, "0", "< All >")
                Session("DSItemIssueStatus") = _dsTemp
            End If

            _dsTemp = CType(Session("DSItemIssueStatus"), DataSet)
            'ddlItemIssueStatus.DataSource = _dsTemp.Tables(0)
            'ddlItemIssueStatus.DataMember = _dsTemp.Tables(0).TableName
            'ddlItemIssueStatus.DataTextField = "Name"
            'ddlItemIssueStatus.DataValueField = "ID"
            'ddlItemIssueStatus.DataBind()
            'Me.ddlItemIssueStatus.Items.Insert(0, New ListItem("< All >", "0"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    Private Sub fillddlPurposeID()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select purpose_id 'ID',Name from setup_Purpose_master order by 2")

            ddlPurposeID.DataSource = _myTable
            ddlPurposeID.DataMember = _myTable.TableName
            ddlPurposeID.DataTextField = "Name"
            ddlPurposeID.DataValueField = "Id"
            ddlPurposeID.DataBind()
            Me.ddlPurposeID.Items.Insert(0, New ListItem("< All >", "0"))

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
            'btnFirst.Visible = True
            'btnPrevious.Visible = True
            'btnNext.Visible = True
            'btnLast.Visible = True
            'lblCurrentPage.Visible = True
            'lbltotalPages.Visible = True
            'lblPageText1.Visible = True
            'lblPageText2.Visible = True

            Session("startRowIndex") = ViewState("startRowIndex")
            Session("currentPageNumber") = ViewState("currentPageNumber")
            Dim rst As Result
            Dim FromDate As Nullable(Of Date)
            Dim ToDate As Nullable(Of Date)
            Dim OriginID As Nullable(Of Int64)
            Dim TransactionID As String
            Dim ItemID As String
            Dim PreparedBy As String

            If Not String.IsNullOrEmpty(txtTransactionID.Text) Then
                TransactionID = txtTransactionID.Text
            Else
                TransactionID = Nothing
            End If

            If txtOriginID.Text <> Nothing And hdnRequiredID.Value <> "" Then
                OriginID = CType(hdnRequiredID.Value, Int64)
            Else
                OriginID = Nothing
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
            End If

            'If Me.txtItem.Text.Length > 0 Then
            '    hdnitemCode.Value = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
            'End If

            If Not String.IsNullOrEmpty(Me.txtItem.Text) Then
                ItemID = hdnitemCode.Value
            Else
                ItemID = "-1"
            End If

            If Not String.IsNullOrEmpty(Me.txtPreparedByID.Text) Then
                PreparedBy = hdnPreparedByID.Value
            Else
                PreparedBy = "-1"
            End If

            'If Status = 1 Then     ' Working
            '    _SqlWhere = " = '' "
            'ElseIf Status = "2" Then     '' Pending & Working
            '    _SqlWhere = " = '' and Sent_To = '" & User.Identity.Name & "'"
            'ElseIf Status = "3" Then  '' Finished
            '    _SqlWhere = " <> '' "
            'End If

            'If Status > 0 And Status <= 3 Then _checkColumn = " And Received_By "
            '_SqlWhere = _checkColumn & _SqlWhere

            'If Status >= 0 And Status <= 3 Then
            '    _SqlWhere = _SqlWhere & " And r.IsActive=1"
            'ElseIf Status = 4 Then '  cancelled
            '    _SqlWhere = _SqlWhere & " And r.IsActive=0"
            'End If

            ''If ddlTransactionID.SelectedValue <> "< All >" Then _SqlWhere = _SqlWhere & " And r.Transaction_ID='" & ddlTransactionID.SelectedValue & "'"
            'If txtTransactionID.Text.Trim.Length > 0 Then _SqlWhere = _SqlWhere & " And r.Transaction_ID='" & txtTransactionID.Text & "'"
            'If ddlOriginType.SelectedValue <> "0" And ddlOriginType.SelectedValue <> "" Then _SqlWhere = _SqlWhere & " And Required_For_Type='" & ddlOriginType.SelectedValue & "'"
            'If ddlOriginID.SelectedValue <> "0" And ddlOriginID.SelectedValue <> "" Then _SqlWhere = _SqlWhere & " And Required_For_ID='" & ddlOriginID.SelectedValue & "'"

            'If ddlSite.SelectedValue <> "0" And ddlSite.SelectedValue <> "" Then
            '    _SqlTable = " , MRR_Detail1 sd "
            '    _SqlWhere = _SqlWhere & " And r.Transaction_ID=sd.Transaction_ID And From_Site_ID='" & ddlSite.SelectedValue & "'"
            'End If

            'If txtPHFRef.Text.Trim.Length > 0 Then _SqlWhere = _SqlWhere & " And External_Ref_No1='" & txtPHFRef.Text.Trim & "'"
            'If txtLinkID.Text.Trim.Length > 0 Then _SqlWhere = _SqlWhere & " And PH_Link_Detail_ID='" & txtLinkID.Text.Trim & "'"
            'If ddlServiceID.SelectedValue > "0" Then _SqlWhere = _SqlWhere & " And Cost_Centre_Code='" & ddlServiceID.SelectedValue & "'"
            'If ddlPurposeID.SelectedValue > "0" Then _SqlWhere = _SqlWhere & " And Purpose_ID='" & ddlPurposeID.SelectedValue & "'"
            'If ddlItemIssueStatus.SelectedValue <> "" And ddlItemIssueStatus.SelectedValue = "1" Then _SqlWhere = _SqlWhere & " And r.Transaction_ID IN (select External_Ref_No1 from Issue_Master)"
            'If ddlItemIssueStatus.SelectedValue <> "" And ddlItemIssueStatus.SelectedValue = "2" Then _SqlWhere = _SqlWhere & " And r.Transaction_ID NOT IN (select External_Ref_No1 from Issue_Master)"

            '_myDs = _cls.QueryPartial("select r.Transaction_ID 'Transaction ID',convert(varchar,r.MRR_Date,103) 'Date','MRR' Document,r.Required_For_Type,Cast(r.Required_For_ID as CHAR) ID,r.External_Ref_No1 'PHFRef',(u3.First_Name + ' ' + ISNULL(NULLIF(u3.Middle_Name, '') + ' ', '') + '' + u3.Last_Name) 'Prepared By',(u1.First_Name + ' ' + ISNULL(NULLIF(u1.Middle_Name, '') + ' ', '') + '' + u1.Last_Name) 'Sent By',(u2.First_Name + ' ' + ISNULL(NULLIF(u2.Middle_Name, '') + ' ', '') + '' + u2.Last_Name) 'Sent To' from MRR_master r ,setup_employee_personal_master u1,setup_employee_personal_master u2, setup_employee_personal_master u3 " & _SqlTable & " where (r.Make_ID=u3.User_ID) and (r.Sent_By=u1.User_ID) and (r.Sent_To=u2.User_ID) " & _SqlWhere & " order by r.Transaction_ID desc ; select count(*) from MRR_Master r " & _SqlTable & " where r.Transaction_ID is not null " & _SqlWhere & " order by 1", ViewState("startRowIndex"), pageSize, "MRR_Master")
            rst = Me.TSBO.GetMRRTransactionData(Status, TransactionID, Me.ddlOriginType.SelectedValue, OriginID, User.Identity.Name, 0, FromDate, ToDate, ItemID, PreparedBy, ViewState("startRowIndex"), MRRListID)
            If rst.ResultSet.Tables(0).Rows.Count = 0 Then

                GridView1.DataSource = rst.ResultSet.Tables(0)
                GridView1.DataBind()
                Exit Sub

            End If
            btnFirst.Visible = True
            btnPrevious.Visible = True
            btnNext.Visible = True
            btnLast.Visible = True
            lblCurrentPage.Visible = True
            lbltotalPages.Visible = True
            lblPageText1.Visible = True
            lblPageText2.Visible = True

            ViewState("TotalRows") = rst.ResultSet.Tables(0).Rows(0)("SNO")
            pageSize = rst.ResultSet.Tables(0).Rows(0)("PageSize")
            '_myDs.Tables(1).Rows.Clear()

            If ViewState("currentPageNumber") = 0 Then
                ViewState("currentPageNumber") = 1
            End If
            setPages()

            'For i As Integer = 0 To _myDs.Tables(0).Rows.Count - 1
            'If ViewState("currentPageNumber") = 0 Then
            '    ViewState("currentPageNumber") = 1
            'End If

            'Select Case _myDs.Tables(0).Rows(i)("Required_For_Type")
            '    Case "C"
            '        _myTable = _cls.QueryTable("select CustomerID id,CustomerName Name from customerprofile where CustomerID='" & _myDs.Tables(0).Rows(i)("ID") & "'")

            '    Case "S"
            '        _myTable = _cls.QueryTable("select Supplier_ID id,supplier_Name name from setup_supplier_master where Supplier_ID='" & _myDs.Tables(0).Rows(i)("ID") & "'")

            '    Case "D"
            '        _myTable = _cls.QueryTable("select department_ID id,Name name from setup_department_master where Department_ID='" & _myDs.Tables(0).Rows(i)("ID") & "'")

            '    Case "W"
            '        _myTable = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master where Warehouse_ID='" & _myDs.Tables(0).Rows(i)("ID") & "'")

            '    End Select

            '_myDs.Tables(0).Rows(i)("ID") = _myTable.Rows(0)(1) ' ID to Name

            'Next

            '_myDs.Tables(0).Columns.RemoveAt(3)  ' remove Origin Type column
            Session("GVTransaction") = rst.ResultSet.Tables(0)

            GridView1.DataSource = rst.ResultSet.Tables(0)
            GridView1.DataBind()
        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

            _myDs = Nothing
        End Try
    End Sub
    Private Sub setVisible()

        ddlOriginType.Visible = True
        'ddlOriginID.Visible = True
        'txtPHFRef.Visible = True
        ddlPurposeID.Visible = True

        'Me.txtserviceid.Visible = True

        'ddlItemIssueStatus.Visible = True

        'lblReceiptRef.Visible = False
        'txtReceiptRef.Visible = False
        'lblTransportationRef.Visible = False
        'ddlTransportationRef.Visible = False

    End Sub

#End Region

#Region "Events"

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
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If

                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), MRRListID, "CanView") = False Then
                    Response.Write("<Script Language=JavaScript>alert('You aren't allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../Default.aspx'</Script>")
                    Exit Sub
                End If

                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), MRRFormID, "CanPrepare") Then
                    Me.btnCreate.Enabled = True
                Else
                    Me.btnCreate.Enabled = False
                End If

                'fillddlTransaction()
                fillddlStatus()



                fillDDL()
                'setVisible()

                ViewState("startRowIndex") = 0
                ViewState("currentPageNumber") = 0

                If (Request.QueryString("Status") = "Completed") Then '' Request.QueryString("PreparedBy") = 1 And 
                    ddlStatus.SelectedItem.Selected = False
                    ddlStatus.Items.FindByText("Delivered/Completed").Selected = True
                    ddlStatus.Enabled = False
                    If ddlStatus.Items.IndexOf(ddlStatus.Items.FindByValue(User.Identity.Name)) Then
                        'ddlPreparedBy.SelectedValue = User.Identity.Name
                    End If

                ElseIf Request.QueryString("Status") = "NextLevelAction" Then
                    ddlStatus.SelectedItem.Selected = False
                    ddlStatus.Items.FindByText("Pending Next Level Action").Selected = True
                    ddlStatus.Enabled = False
                    If ddlStatus.Items.IndexOf(ddlStatus.Items.FindByValue(User.Identity.Name)) Then
                        'ddlPreparedBy.SelectedValue = User.Identity.Name
                    End If
                End If

                fillGridView1(ddlStatus.SelectedValue)

                'If Convert.ToString(Request.QueryString("Update")) = 1 Then
                '    ddlTransaction.SelectedValue = Session("SelectedTransaction")
                '    ddlStatus.SelectedValue = Session("SelectedStatus")
                '    ViewState("startRowIndex") = Session("startRowIndex")
                '    ViewState("currentPageNumber") = Session("currentPageNumber")

                '    fillGridView1(ddlTransaction.SelectedValue, ddlStatus.SelectedValue)
                'End If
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
        'fillddlOriginID(ddlOriginType.SelectedValue)
        If ddlOriginType.SelectedIndex <> 0 Then
            Session("EmployeeORDepart") = ddlOriginType.SelectedValue
            Session("USERID") = User.Identity.Name
            txtOriginID.Text = String.Empty
        Else
            Session("EmployeeORDepart") = Nothing
            Session("USERID") = Nothing
            txtOriginID.Text = String.Empty
        End If

    End Sub

    Protected Sub ChangePage(ByVal sender As Object, ByVal e As CommandEventArgs)
        Dim _dtTemp As DataTable = CType(Session("GVTransaction"), DataTable)
        pageSize = _dtTemp.Rows(0)("PageSize")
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
        Response.Redirect("mrr.aspx", True)
    End Sub

    Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibtnExport.Click
        GridViewExportUtil.Export("MRRReport.xls", Me.GridView1)
    End Sub

    '    <WebMethod()> _
    '  <Script.Services.ScriptMethod()> _
    'Public Shared Function GetServiceList( _
    'ByVal prefixText As String, _
    'ByVal count As Integer) As String()
    '        Dim dt As DataTable
    '        Dim dv As DataView

    '        Dim suggestions As List(Of String) = New List(Of String)
    '        dt = HttpContext.Current.Session("ServiceByCategory")

    '        If Not dt Is Nothing Then
    '            dv = dt.Copy.DefaultView
    '            dv.RowFilter = "Name like  '%" & prefixText & "%' OR Cost_Centre_Code Like '%" & prefixText & "%'"
    '            dv.Sort = "Name Asc"

    '            Dim c As String = prefixText.First()
    '            Dim Num As Double
    '            Dim isNum As Boolean = Double.TryParse(c, Num)
    '            Dim indx As Integer = 0
    '            For Each dvr As DataRowView In dv

    '                If indx <= count Then
    '                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Name") + "  ---  " + dvr.Item("Cost_Centre_Code"), dvr.Item("Service_ID")))
    '                    indx += 1
    '                End If
    '            Next
    '        End If
    '        Return suggestions.ToArray()
    '    End Function

#End Region

#Region "Web Methods"

    <System.Web.Script.Services.ScriptMethod>
    <System.Web.Services.WebMethod>
    Public Shared Function GetEmplyeeORDepartmentList(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim requesttype = HttpContext.Current.Session("EmployeeORDepart")
        Dim User_ID = HttpContext.Current.Session("USERID")
        Dim TSBO As New TransactionStatusBusinessObject()
        Dim suggestions As List(Of String) = New List(Of String)()
        If Not String.IsNullOrEmpty(requesttype) And Not String.IsNullOrEmpty(User_ID) Then
            dt = TSBO.GetIssueListWebMethodData(User_ID, requesttype).ResultSet.Tables(1)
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
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("ID").ToString() & " | " + dvr("Name").ToString(), dvr("ID").ToString()))
                    indx += 1
                End If
            Next
        End If

        Return suggestions.ToArray()
    End Function

    <WebMethod()> _
   <Script.Services.ScriptMethod()> _
    Public Shared Function GetItemList( _
  ByVal prefixText As String, _
  ByVal count As Integer) As String()

        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)

        Dim TSBO As New TransactionStatusBusinessObject()
        dt = TSBO.GetIssueListItemWebMethodData().ResultSet.Tables(0)

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = "Item_Name like  '%" & prefixText & "%' OR Item_ID Like '%" & prefixText & "%'"
            dv.Sort = "Item_Name Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Item_ID") + " | " + dvr.Item("Item_Name"), dvr.Item("Item_ID")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function

    <WebMethod()> _
   <Script.Services.ScriptMethod()> _
    Public Shared Function GetPreparedBys( _
  ByVal prefixText As String, _
  ByVal count As Integer) As String()

        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)

        Dim TSBO As New TransactionStatusBusinessObject()
        dt = TSBO.GetIssueListWebMethodData("E").ResultSet.Tables(3)

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = "User_ID like  '%" & prefixText & "%' OR Name Like '%" & prefixText & "%'"
            dv.Sort = "Name Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("User_ID") + " -- " + dvr.Item("Name"), dvr.Item("User_ID")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function

#End Region

End Class
