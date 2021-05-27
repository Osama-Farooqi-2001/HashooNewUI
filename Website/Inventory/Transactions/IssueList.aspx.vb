Imports System.Data
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports System.Web.Services
Imports System.IO

Partial Class Inventory_Transactions_IssueList
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    'Private _myDs As DataSet
    Private TSBO As TransactionStatusBusinessObject
    Private Const pageSize As Integer = 50
    Dim IssueListID As Integer = 160
    Dim IssueFormID As Integer = 161
    Dim Branch_ID As String
#End Region

#Region " Procedure "

    Private Sub fillDDL()
        Try
            fillddlOriginType()
            fillddlOriginID("0")
            'fillddlTransactionID()
            GetUserBranchID()
            fillddlFormID()
            '_myDs = _cls.Query("Select '' Form_ID, '< All >' Description  union select Form_ID,Description from setup_Form_Master where Type=5")
            fillddlWarehouseID()

            fillddlPreparedByID()

            '     fillddlPHFRef()
            ' fillddlPurposeID()
            ' fillddlServiceID()
            'fillddlMRRRef()


        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlFormID()
        Dim _myTable As DataTable
        Try
            'lblForm.Visible = True
            ddlFormID.Visible = True

            _myTable = _cls.QueryTable("select f.Form_id , f.name 'Name' from inventory_setup_Form_master f where f.Type=(Select Form_Type_ID from inventory_Setup_Form_Type_Master where Type_Name= 'Issue') AND Form_ID <> 7 order by 2")

            ddlFormID.DataSource = _myTable
            ddlFormID.DataMember = _myTable.TableName
            ddlFormID.DataTextField = "Name"
            ddlFormID.DataValueField = "Form_ID"
            ddlFormID.DataBind()
            Me.ddlFormID.Items.Insert(0, New ListItem("All", "0"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlOriginType()
        Dim _myTable As DataTable
        Try
            'lblOrigin.Visible = True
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
            Me.ddlOriginType.Items.Insert(0, New ListItem("All", "0"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlOriginID(ByVal _OriginTypeID As String)
        Dim _dt As DataTable
        Try
            Select Case _OriginTypeID
                Case "E"
                    ' _dt = _cls.QueryTable("select CustomerID id,CustomerName Name from customerprofile  order by 2")
                    _dt = _cls.QueryTable(" SELECT EMP.Employee_ID id, CASE WHEN EMP.Middle_Name IS NULL  THEN EMP.First_Name +  ' ' + EMP.Last_Name ELSE EMP.First_Name +  ' ' + EMP.Middle_Name + ' ' + EMP.Last_Name END AS name from SETUP_EMPLOYEE_PERSONAL_MASTER AS EMP WHERE 1=1 AND IsActive = 1 order by 2")

                Case "S"
                    _dt = _cls.QueryTable("select Supplier_ID id,supplier_Name name from setup_supplier_master WHERE 1=1 AND IsActive = 1 AND Validity_Date > GETDATE() AND User_ID IS NOT NULL  order by 2")

                Case "D"
                    _dt = _cls.QueryTable("select department_ID id,Name name from setup_department_master WHERE 1=1 AND IsActive = 1  order by 2")

                Case "B"
                    _dt = _cls.QueryTable("SELECT Branch_ID AS ID, Branch_Name AS Name FROM [HHL].dbo.SETUP_BRANCH_MASTER WHERE 1 = 1 AND IsActive = 1 UNION SELECT Branch_ID AS ID, Branch_Name AS Name FROM [PSL].dbo.SETUP_BRANCH_MASTER WHERE 1=1 AND IsActive = 1 ORDER BY Branch_Name ASC")

                        Case "W"
                    _dt = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master WHERE 1=1 AND IsActive = 1 order by 2")
                    End Select

                    If _OriginTypeID = "0" Then
                        ddlOriginID.Items.Clear()
                    Else
                        ddlOriginID.DataSource = _dt
                        ddlOriginID.DataMember = _dt.TableName
                        ddlOriginID.DataTextField = "name"
                        ddlOriginID.DataValueField = "ID"
                        ddlOriginID.DataBind()
                        Me.ddlOriginID.Items.Insert(0, New ListItem("All", "0"))

                    End If
                    ' ddlSite.Items.Clear()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlStatus()
        Dim _dsTemp As New DataSet
        Try
            If Session("DSTransactionStatus") Is Nothing Then
                _dsTemp.ReadXml(Request.PhysicalApplicationPath & "Inventory\xml\TransactionStatus.xml")
                '_dsTemp = CreateDataSetRow(_dsTemp, 0, "All")
                Session("DSTransactionStatus") = _dsTemp
            End If

            _dsTemp = CType(Session("DSTransactionStatus"), DataSet)
            ddlStatus.DataSource = _dsTemp.Tables(0)
            ddlStatus.DataMember = _dsTemp.Tables(0).TableName
            ddlStatus.DataTextField = "Name"
            ddlStatus.DataValueField = "ID"
            ddlStatus.DataBind()
            Me.ddlStatus.Items.Insert(0, New ListItem("All", 0))
            Me.ddlStatus.SelectedValue = 1

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlWarehouseID()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select Warehouse_ID AS id,Warehouse_Name AS name from setup_warehouse_master WHERE 1=1 AND Branch_Id = " + Branch_ID.ToString() + " order by 2")

            ddlWarehouseID.DataSource = _myTable
            ddlWarehouseID.DataMember = _myTable.TableName
            ddlWarehouseID.DataTextField = "Name"
            ddlWarehouseID.DataValueField = "id"
            ddlWarehouseID.DataBind()
            Me.ddlWarehouseID.Items.Insert(0, New ListItem("All", "0"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlPreparedByID()
        Dim _myTable As DataTable

        Dim sql As New StringBuilder("")
        sql.Append("select distinct Make_ID , (Select First_Name + ' ' +Last_Name as EMP_NAME FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] SEPM WHERE SEPM.[USER_ID] = IM.[Make_ID]) AS EMP_Name FROM dbo.ISSUE_MASTER IM")
        '    _myTable = _cls.QueryTable(sql.ToString)

        Try
            _myTable = _cls.QueryTable(sql.ToString())

            HttpContext.Current.Session("PreparedBy") = _myTable
            'ddlPreparedBy.DataSource = _myTable
            ''ddlPreparedBy.DataMember = _myTable.TableName
            'ddlPreparedBy.DataTextField = "Make_Name"
            'ddlPreparedBy.DataValueField = "Make_ID"
            'ddlPreparedBy.DataBind()
            'ddlPreparedBy.Items.Insert(0, New ListItem("All", "0"))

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


            Dim rst As Result
            Dim FromDate As Nullable(Of Date)
            Dim ToDate As Nullable(Of Date)
            Dim OriginID As Nullable(Of Int64), From_Site_ID As Nullable(Of Int64), PH_Link_Detail_ID As Nullable(Of Int64), Service_ID As Nullable(Of Int64), Purpose_ID As Nullable(Of Int64), Document_ID As Nullable(Of Int64), Warehouse_ID As Nullable(Of Int64)
            If ddlOriginID.SelectedValue <> "0" And ddlOriginID.SelectedValue <> "" Then
                OriginID = CType(ddlOriginID.SelectedValue, Int64)
            Else
                OriginID = Nothing
            End If

            PH_Link_Detail_ID = Nothing


            If ddlFormID.SelectedValue > 0 Then
                Document_ID = CType(ddlFormID.SelectedValue, Int64)
            Else
                Document_ID = Nothing
            End If

            If Me.ddlWarehouseID.SelectedValue <> "0" And ddlWarehouseID.SelectedValue <> "" Then
                Warehouse_ID = CType(ddlWarehouseID.SelectedValue, Int64)
            Else
                Warehouse_ID = Nothing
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

            If Me.txtItem.Text.Length > 0 Then
                hdnitemCode.Value = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
            End If

            rst = Me.TSBO.GetISSUETransactionData(Status,
                                                  Me.txtTransactionID.Text.Trim,
                                                  Me.ddlOriginType.SelectedValue,
                                                  OriginID,
                                                  From_Site_ID,
                                                  "",
                                                  "",
                                                  Document_ID,
                                                  Warehouse_ID,
                                                  Service_ID,
                                                  Purpose_ID,
                                                  Me.txtPOID.Text.Trim,
                                                  User.Identity.Name,
                                                  FromDate,
                                                  ToDate,
                                                  hdnPreparedBy.Value,
                                                  Nothing,
                                                  Me.hdnitemCode.Value,
                                                  ViewState("startRowIndex"),
                                                  pageSize,
                                                  "Issue_Detail"
                                                  )

            _myDs = rst.ResultSet
            ViewState("TotalRows") = _myDs.Tables(1).Rows(0)(0)
            _myDs.Tables(1).Rows.Clear()

            If ViewState("currentPageNumber") = 0 Then
                ViewState("currentPageNumber") = 1
            End If

            '_myDs.Tables(0).Columns.RemoveAt(6)  ' remove Origin Type column
            Session("GVTransaction") = _myDs

            GridView1.DataSource = _myDs.Tables(0)
            GridView1.DataBind()

            setPages()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

            _myDs = Nothing
        End Try
    End Sub

    Private Sub GetUserBranchID()
        Dim _myTable As DataTable
        Try 
            _myTable = _cls.QueryTable("SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE Employee_ID =" + AppUtility.GetEmployeeID + "")
            Branch_ID = _myTable.Rows(0)(0)
        Catch ex As Exception
            lblerror.Text = ex.ToString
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
        'Dim _myTable As DataTable
        Try
            If Not Page.IsPostBack Then
                
                Session("UserName") = User.Identity.Name
                Dim blnLogin As Boolean = False
                If Session("InventoryUserRights") Is Nothing Then
                    'FROM MASTER SETUP
                    Dim userBO As New LoginBusinessObject()

                    Dim rst As Result = userBO.GetUserRightsNew(User.Identity.Name)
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

                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), IssueListID, "CanView") = False Then
                    Response.Write("<Script Language=JavaScript>alert('You aren't allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../Default.aspx'</Script>")
                    Exit Sub
                End If
                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), IssueFormID, "CanPrepare") Then
                    Me.btnCreate.Enabled = True
                Else
                    Me.btnCreate.Enabled = False
                End If

                fillddlStatus()
                fillDDL()

                ViewState("startRowIndex") = 0
                ViewState("currentPageNumber") = 0

                If (Request.QueryString("Status") = "Completed") Then '' Request.QueryString("PreparedBy") = 1 And 
                    ddlStatus.SelectedItem.Selected = False
                    ddlStatus.Items.FindByText("Delivered/Completed").Selected = True
                    ddlStatus.Enabled = False
                    If ddlStatus.Items.IndexOf(ddlStatus.Items.FindByValue(User.Identity.Name)) Then
                        hdnPreparedBy.Value = User.Identity.Name
                    End If

                ElseIf Request.QueryString("Status") = "NextLevelAction" Then
                    ddlStatus.SelectedItem.Selected = False
                    ddlStatus.Items.FindByText("Pending Next Level Action").Selected = True
                    ddlStatus.Enabled = False
                    If ddlStatus.Items.IndexOf(ddlStatus.Items.FindByValue(User.Identity.Name)) Then
                        hdnPreparedBy.Value = User.Identity.Name
                    End If
                End If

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

    Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibtnExport.Click
        'GridViewExportUtil.Export("IssueList.xls", Me.GridView1)
        Dim Status As String = ddlStatus.SelectedValue
        Dim _myDs As DataSet
        Dim _SqlWhere, _checkColumn, _SqlTable As String
        _checkColumn = ""
        _SqlWhere = ""
        _SqlTable = ""
        Try

            Dim rst As Result
            Dim FromDate As Nullable(Of Date)
            Dim ToDate As Nullable(Of Date)
            Dim OriginID As Nullable(Of Int64), From_Site_ID As Nullable(Of Int64), PH_Link_Detail_ID As Nullable(Of Int64), Service_ID As Nullable(Of Int64), Purpose_ID As Nullable(Of Int64), Document_ID As Nullable(Of Int64), Warehouse_ID As Nullable(Of Int64)
            If ddlOriginID.SelectedValue <> "0" And ddlOriginID.SelectedValue <> "" Then
                OriginID = CType(ddlOriginID.SelectedValue, Int64)
            Else
                OriginID = Nothing
            End If

       
            PH_Link_Detail_ID = Nothing
         
            If ddlFormID.SelectedValue > 0 Then
                Document_ID = CType(ddlFormID.SelectedValue, Int64)
            Else
                Document_ID = Nothing
            End If

            If Me.ddlWarehouseID.SelectedValue <> "0" And ddlWarehouseID.SelectedValue <> "" Then
                Warehouse_ID = CType(ddlWarehouseID.SelectedValue, Int64)
            Else
                Warehouse_ID = Nothing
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

            If Me.txtItem.Text.Length > 0 Then
                hdnitemCode.Value = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
            End If


            Dim dt As DataTable = New DataTable()
            rst = Me.TSBO.GetISSUETransactionDataExcel(Status,
                                                  Me.txtTransactionID.Text.Trim,
                                                  Me.ddlOriginType.SelectedValue,
                                                  OriginID,
                                                  From_Site_ID,
                                                  "",
                                                  "",
                                                  Document_ID,
                                                  Warehouse_ID,
                                                  Service_ID,
                                                  Purpose_ID,
                                                  Me.txtPOID.Text.Trim,
                                                  User.Identity.Name,
                                                  FromDate,
                                                  ToDate,
                                                  hdnPreparedBy.Value,
                                                  Nothing,
                                                  Me.hdnitemCode.Value,
                                                  "Issue_Detail"
                                                  )

            _myDs = rst.ResultSet
            If _myDs.Tables(0).Rows.Count > 0 Then
                If rst.ResultSet.Tables.Count = 0 Then
                    Return
                End If
                dt = rst.ResultSet.Tables(0)
                If dt.Rows.Count = 0 AndAlso dt IsNot Nothing Then
                    Return
                End If

                GridViewExportUtil.Export(dt, "IssueList.xls")

                Me.lblerror.Text = ""
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally
        End Try

    End Sub

    Protected Sub btnCreate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCreate.Click
        Response.Redirect("issue.aspx", True)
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
            Dim _obj As New Issue_Detail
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

    <WebMethod()> _
 <Script.Services.ScriptMethod()> _
    Public Shared Function GetPreparedBy( _
  ByVal prefixText As String, _
  ByVal count As Integer) As String()

        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("PreparedBy")

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = "EMP_Name like  '%" & prefixText & "%' "
            dv.Sort = "EMP_Name Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Make_ID").ToString() + " | " + dvr("EMP_Name").ToString(), dvr("Make_ID").ToString()))
                    indx += 1
                End If                
            Next
        End If
        Return suggestions.ToArray()
    End Function

    <WebMethod()> _
<Script.Services.ScriptMethod()> _
    Public Shared Function GetCRCCodeList( _
ByVal prefixText As String, _
ByVal count As Integer) As String()

        Dim dt2 As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt2 = HttpContext.Current.Session("CRCCodeList")

        ''If dt2 Is Nothing Then
        Dim _obj As New Issue_Detail
        dt2 = _obj.GetCRCCodeListData(System.Web.HttpContext.Current.User.Identity.Name).Tables(0)
        HttpContext.Current.Session("CRCCodeList") = dt2
        ''End If

        If Not dt2 Is Nothing Then
            dv = dt2.Copy.DefaultView
            dv.RowFilter = "CRC_No like  '%" & prefixText & "%' OR CRC_No Like '%" & prefixText & "%'"
            dv.Sort = "CRC_No Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("CRC_No"), dvr.Item("CRC_No")))

                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function

#End Region
End Class
