Imports System.Data.SqlClient
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL
Imports System.Data
Imports System.Web.Services

Partial Class WebInventory_issue
    Inherits System.Web.UI.Page

#Region " Declaration "

    Private _myDs As DataSet
    Private _myCnn As SqlConnection
    Private _myTrans As SqlTransaction
    Private _cls As clsSetup
    Private _objDataDetail As Issue_Detail
    Dim IssueFormID As Integer = 161
#End Region

#Region " Procedure "

    Private Sub setDefaults()
        '   ddlMRRRef.Enabled = True
        txtPHFRef.Text = "0"
        txtPreparedBy.Text = Session("UserName")
        txtPreparedBy.ToolTip = Session("UserName")
        txtIssueDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        '  Me.txtBillingDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        'txtTransactionID.ReadOnly = True
        Me.txtReceiptRef.Text = "0"
        Me.txtMRRRef.Text = "0"
    End Sub

    Private Sub setInputEnabled(ByVal _value As Boolean)
        'btnSearch.Visible = False
        Me.ddlDocumentID.Enabled = _value
        Me.txtReceiptRef.ReadOnly = Not _value
        Me.txtBillingDate.Enabled = _value
        Me.imgBillingDate.Visible = _value
        Me.txtProjectionCode.ReadOnly = Not _value
        Me.txtJobCode.ReadOnly = Not _value
        Me.txtMRRRef.ReadOnly = Not _value 'True
        Me.ddlPurposeID.Enabled = _value
        Me.dgIssueDetail.Columns(0).Visible = _value
        Me.dgIssueDetail.Columns(1).Visible = _value
        Me.ddlWarehouseID.Enabled = _value

        If Me.dgIssueDetail.Items.Count > 0 Then
            Me.ddlWarehouseID.Enabled = False
        End If

        Dim lv As ListView
        If Me.txtMRRRef.Text.Trim.Length > 0 And Me.txtMRRRef.Text.Trim <> "0" Then
            dgIssueDetail.ShowFooter = False
            Me.tabMRRDetail.Enabled = True

            lv = CType(Me.tabMRRDetail.FindControl("lvIssueTemplate"), ListView)
            lv.Enabled = _value
        Else
            dgIssueDetail.ShowFooter = _value
            Me.tabMRRDetail.Enabled = False
        End If
        SetCostingEnabled(_value)

        txtIssueDate.Enabled = _value
        imgIssueDate.Visible = _value
        txtPreparedBy.ReadOnly = True
        txtPreparedDate.ReadOnly = True
        txtReceivedBy.ReadOnly = True
        txtReceivedDate.ReadOnly = True
        txtCheckedBy.ReadOnly = True
        txtCheckedDate.ReadOnly = True
        chkReceivedByApproved.Enabled = False
        chkCheckedByApproved.Enabled = False
        txtApprove2By.ReadOnly = True
        txtApprove2Date.ReadOnly = True
        chkApprove2ByApproved.Enabled = False
        lblerror.Text = ""

        '''''
        revIssueDate.Enabled = False
        revTransactionID.Enabled = False
        revPreparedDate.Enabled = False
        rfvPreparedDate.Enabled = False
        rfvSendTo.Enabled = False
        rfvDocumentID.Enabled = False
        rfvMRRRef.Enabled = False
        rfvIssueID.Enabled = False
        rfvIssueTypeID.Enabled = False
        rfvIssueDate.Enabled = False
        rfvPHFRef.Enabled = False
        rfvTransactionID.Enabled = False
        rfvWarehouseID.Enabled = False
        rfvPreparedBy.Enabled = False
        rfvSendTo.Enabled = False
        rfvPurposeID.Enabled = False
        rfvServiceID.Enabled = False
        rfvReceiptRef.Enabled = False
        Me.revBillingDate.Enabled = False
    End Sub

    Sub SetCostingEnabled(ByVal _value As Boolean)
        Me.dgIssueDetail.Columns(9).Visible = _value
        Me.dgIssueDetail.Columns(10).Visible = _value
        Me.tabPanelFinancialSummary.Visible = _value
        Dim lv As ListView
        'disable costing edit
        lv = CType(Me.tabPanelFinancialSummary.FindControl("lvFinancialSummary"), ListView)
        lv.Enabled = _value
    End Sub

    Sub SetCostingEditEnable(ByVal _value As Boolean)
        Dim lv As ListView
        'disable costing edit
        lv = CType(Me.tabPanelFinancialSummary.FindControl("lvFinancialSummary"), ListView)
        lv.Enabled = _value
    End Sub

    Private Sub fillDDL()
        '_myDs = _cls.Query("select Service_ID ID , Name from setup_Service_master order by 2 ; select purpose_id 'ID',Name from setup_Purpose_master order by 2 ; SELECT Form_ID, Name From setup_form_master WHERE (Type = 5) and Form_ID in (select Form_ID from setup_group_detail where Group_ID IN (Select Group_ID from setup_assign_user_group where User_ID='" & User.Identity.Name & "')) ; select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master order by 2 ; select (First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) User_Name, Lower(User_ID) 'User_ID' from MASTERSETUP.dbo.setup_employee_personal_master where User_ID in (Select distinct User_ID from [inventoryautomation].[dbo].[setup_assign_user_group] where Group_ID in (Select distinct Group_ID from [inventoryautomation].[dbo].[setup_group_detail] where Group_Type_ID in (2,3) And Form_ID In (Select Form_ID from setup_form_master where Type=5))) order by 1 ")

        Dim _ds As DataSet = _objDataDetail.GetStartupData(User.Identity.Name)

        'fillddlServiceID(_ds.Tables(0))
        Session("ServiceByCategory") = _ds.Tables(0)
        fillddlPurposeID(_ds.Tables(1))
        fillddlDocumentID(_ds.Tables(2))
        fillddlWarehouseID(_ds.Tables(3))
        fillddlSendTo(_ds.Tables(4))
        fillddlIssueType()
    End Sub

    Private Sub sendMail(ByVal _From As String, ByVal _To As String, ByVal _Subject As String, ByVal _Body As String)
        'Dim _Mail As New MailMessage
        'Try
        '    _Mail.From = _From 'Session("UserName") & " <" & User.Identity.Name & "@comstar.com.pk>"
        '    _Mail.To = _To 'ddlSendTo.SelectedValue & "@comstar.com.pk"
        '    _Mail.BodyFormat = MailFormat.Html
        '    _Mail.Priority = MailPriority.Normal
        '    _Mail.Subject = _Subject '"Issue No. " & txtTransactionID.Text & " Arrived"
        '    _Mail.Body = _Body '"Issue Form Transaction No." & txtTransactionID.Text & " arrived into your account for necessary action." & "<br> Web site: <a href=http://cdns.comstar.com.pk> cdns.comstar.com.pk</a> <br><br><i>Note: This is a system generated email.</i>"
        '    SmtpMail.SmtpServer = "10.16.102.12"

        '    'Ghazanfar needs an email alert when items store out for Infosat connect
        '    ' If (txtCheckedBy.Text <> "" And chkCheckedByApproved.Checked = True) And ddlServiceID.SelectedItem.ToString = "Infosat Connect" Then
        '    ' _Mail.Cc = "gqureshi@comstar.com.pk"
        '    'End If

        '    SmtpMail.Send(_Mail)
        '    '
        '    ' 		 FileWriter fw = new FileWriter("c:/FormAutomation/eformsemaillogs.txt",true);
        '    '		 for(int i=0;i<emailmsg.length();++i)
        '    '		    fw.write(emailmsg.charAt(i));
        '    '		 fw.close();
        'Catch ex As Exception
        '    lblerror.Text = ex.ToString
        'End Try
    End Sub

    Private Sub fillddlIssueType()
        AppUtility.setConfig()
        Dim _myTable As DataTable = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Tables(0)

        ddlIssueTypeID.DataSource = _myTable
        ddlIssueTypeID.DataTextField = "Name"
        ddlIssueTypeID.DataValueField = "id"
        ddlIssueTypeID.DataBind()

    End Sub

    Private Sub fillddlIssueID(ByVal _IssueTypeID As String, ByVal _ID As String)

        Dim _ds As DataSet = _objDataDetail.GetProfileData(_IssueTypeID, _ID)
        ddlIssueID.DataSource = _ds.Tables(0)
        ddlIssueID.DataTextField = "Name"
        ddlIssueID.DataValueField = "ID"
        ddlIssueID.DataBind()
        Me.ddlIssueID.Items.Insert(0, New ListItem("-- Select --", ""))
        If String.IsNullOrEmpty(_ID) Then
            Me.ddlIssueID.SelectedIndex = 0
        Else
            Me.ddlIssueID.SelectedValue = _ID
        End If
    End Sub

    'Private Sub fillddlServiceID(ByVal _dt As DataTable)

    '    ddlServiceID.DataSource = _dt
    '    ddlServiceID.DataTextField = "Name"
    '    ddlServiceID.DataValueField = "ID"
    '    ddlServiceID.DataBind()

    'End Sub

    Private Sub fillddlPurposeID(ByVal _dt As DataTable)
        ddlPurposeID.DataSource = _dt
        ddlPurposeID.DataTextField = "Name"
        ddlPurposeID.DataValueField = "Id"
        ddlPurposeID.DataBind()
        Me.ddlPurposeID.Items.Insert(0, New ListItem("-- Select --", ""))
        Me.ddlPurposeID.SelectedIndex = 0

    End Sub

    Private Sub fillddlDocumentID(ByVal _dt As DataTable)
        ddlDocumentID.DataSource = _dt
        ddlDocumentID.DataTextField = "Name"
        ddlDocumentID.DataValueField = "Form_id"
        ddlDocumentID.DataBind()
        Me.ddlDocumentID.SelectedValue = 3
        DocumentIDChanged()

    End Sub

    Private Sub fillddlWarehouseID(ByVal _dt As DataTable)
        ddlWarehouseID.DataSource = _dt
        ddlWarehouseID.DataTextField = "Name"
        ddlWarehouseID.DataValueField = "id"
        ddlWarehouseID.DataBind()
        Me.ddlWarehouseID.Items.Insert(0, New ListItem("-- Select --", ""))
        Me.ddlWarehouseID.SelectedIndex = 0

    End Sub

    Private Sub fillddlSendTo(ByVal _dt As DataTable)
        ddlSendTo.DataSource = _dt
        ddlSendTo.DataTextField = "User_Name"
        ddlSendTo.DataValueField = "User_ID"
        ddlSendTo.DataBind()

    End Sub

    Function fillddlItemStatus() As DataTable

        If Session("ItemStatus") Is Nothing Then
            Dim _ds As New DataSet
            _ds.ReadXml(Request.PhysicalApplicationPath & "Inventory\xml\ItemStatus.xml")

            Session("ItemStatus") = _ds
        End If

        Return CType(Session("ItemStatus"), DataSet).Tables(0)

    End Function

    'Function fillddlItemID() As DataTable
    '    ' calling in datagrid
    '    Dim _myTable As DataTable

    '    If txtMRRRef.Text.Trim = "0" Then
    '        '' show all items
    '        If Session("Items") Is Nothing Then
    '            '_myTable = _cls.QueryTable("select Item_ID ID,Name from setup_Item_master order by 2")

    '            _myTable = _objDataDetail.GetItemMasterData().Tables(0)
    '            Session("Items") = _myTable
    '        End If
    '    Else
    '        'show only MRR items
    '        If Session("Items") Is Nothing Then
    '            '_myTable = _cls.QueryTable("select distinct M.Item_ID 'ID',I.Name from MRR_Detail1 m,setup_item_master i where M.Item_ID=I.Item_ID And M.Transaction_ID='" & txtMRRRef.Text.Trim & "' Order by i.Name")

    '            _myTable = _objDataDetail.GetMRRItemData(txtMRRRef.Text.Trim).Tables(0)
    '            Session("Items") = _myTable
    '        End If

    '    End If

    '        Return CType(Session("Items"), DataTable)

    '   End Function

    Function fillddlSite(ByVal _SiteID As String) As DataTable
        Dim _myTable As DataTable


        '' Temporary block all the below lines
        ''If txtMRRRef.Text.Trim = "0" Then
        ''    '' show all sites

        ''    If Session(Me.txtTransactionID.Text & "DTSite") Is Nothing Then
        ''        '_myTable = _cls.QueryTable("Select s.Site_ID,s.Site_Name+' '+c.City_Name 'Site_Name' from setup_site_master s, setup_city_master c where s.City_ID=c.City_ID and s.Main_Type='" & ddlIssueTypeID.SelectedValue & "' and s.Main_ID='" & ddlIssueID.SelectedValue & "' order by 2")

        ''        _myTable = CType(_objDataDetail.GetSiteMasterData(Me.ddlIssueTypeID.SelectedValue, Me.ddlIssueID.SelectedValue), DataSet).Tables(0)
        ''        Session(Me.txtTransactionID.Text & "DTSite") = _myTable
        ''    End If

        ''    _myTable = Session(Me.txtTransactionID.Text & "DTSite")

        ''Else
        ''    'show only MRR's sites

        ''    If _SiteID = "From_Site_ID" Then
        ''        If Session(Me.txtTransactionID.Text & "DTFromSite") Is Nothing Then
        ''            '_myTable = _cls.QueryTable("select DISTINCT S.Site_ID,(S.Site_Name+' '+C.City_Name) 'Site_Name' from setup_Site_master S,setup_City_Master C where S.City_ID=C.City_ID And S.Site_ID IN (select " & _SiteID & " from MRR_Detail1 where Transaction_ID='" & Me.txtMRRRef.Text.Trim & "') order by 2")

        ''            _myTable = CType(_objDataDetail.GetMRRSiteData(Me.txtMRRRef.Text.Trim, _SiteID), DataSet).Tables(0)
        ''            Session(Me.txtTransactionID.Text & "DTFromSite") = _myTable
        ''        End If
        ''        _myTable = Session(Me.txtTransactionID.Text & "DTFromSite")

        ''    ElseIf _SiteID = "To_Site_ID" Then
        ''        If Session(Me.txtTransactionID.Text & "DTToSite") Is Nothing Then
        ''            '_myTable = _cls.QueryTable("select DISTINCT S.Site_ID,(S.Site_Name+' '+C.City_Name) 'Site_Name' from setup_Site_master S,setup_City_Master C where S.City_ID=C.City_ID And S.Site_ID IN (select " & _SiteID & " from MRR_Detail1 where Transaction_ID='" & Me.txtMRRRef.Text.Trim & "') order by 2")

        ''            _myTable = CType(_objDataDetail.GetMRRSiteData(Me.txtMRRRef.Text.Trim, _SiteID), DataSet).Tables(0)
        ''            Session(Me.txtTransactionID.Text & "DTToSite") = _myTable
        ''        End If
        ''        _myTable = Session(Me.txtTransactionID.Text & "DTToSite")

        ''    End If
        ''End If

        _myTable = _cls.QueryTable("select DISTINCT Site_ID,Site_Name from setup_Site_master order by 2")

        Return _myTable

    End Function

    Function fillddlNatureID() As DataTable
        ' calling in datagrid

        If Session("DSNature") Is Nothing Then


            Dim _myTable As New DataTable
            _myTable = _cls.QueryTable("select Nature_ID,Nature from setup_Nature_master order by 2")
            '' Temporary block the below line two lines
            ''Dim _ds As DataSet = _objDataDetail.GetItemNatureData(Me.ddlDocumentID.SelectedValue)
            ''Session("DSNature") = _ds.Tables(0)
            Session("DSNature") = _myTable

        End If

        Return CType(Session("DSNature"), DataTable)

    End Function

    Function fillddlItemNatureID() As DataTable
        ' calling in datagrid

        If Session("ItemNature") Is Nothing Then

            Dim _myTable As New DataTable
            _myTable = _cls.QueryTable("select Item_Nature_ID,Item_Nature from setup_Item_Nature_master order by 2")
            '' Temporary block the below line two lines
            ''Dim _ds As DataSet = _objDataDetail.GetItemNatureData(Me.ddlDocumentID.SelectedValue)
            ''Session("DSNature") = _ds.Tables(0)
            Session("ItemNature") = _myTable

        End If

        Return CType(Session("ItemNature"), DataTable)

    End Function


    Function fillddlAllNatureID() As DataTable
        ' calling in datagrid

        If Session("DSAllNature") Is Nothing Then
            '_myTable = _cls.QueryTable("select D.Nature_ID,N.Nature from setup_form_detail D,setup_Nature_master N where D.Nature_ID = N.Nature_ID and D.Form_ID='" & ddlDocumentID.SelectedValue & "' order by 2")
            Dim _dt As DataTable = _objDataDetail.GetAllNature()
            Session("DSAllNature") = _dt
        End If

        Return CType(Session("DSAllNature"), DataTable)

    End Function

    Function fillddlItemType() As DataTable

        If Session("ItemType") Is Nothing Then
            Dim _dt As New DataTable
            Dim _row As DataRow
            _dt.Columns.Add("Type_ID")
            _dt.Columns.Add("Type")

            _row = _dt.NewRow
            _row(0) = "I"
            _row(1) = "Imported"
            _dt.Rows.InsertAt(_row, 0)

            _row = _dt.NewRow
            _row(0) = "L"
            _row(1) = "Local"
            _dt.Rows.InsertAt(_row, 0)

            Session("ItemType") = _dt
        End If

        Return CType(Session("ItemType"), DataTable)

    End Function

    Private Sub fillDGIssueDetail()
        Dim _myTable As DataTable

        dgIssueDetail.Visible = True
        '_myTable = _cls.QueryTable("Select r.ID 'UniqueID' , r.Item_ID,i.Name 'Item Name' ,r.Serial_No,r.Quantity,i.Measurement_Type,r.Nature_ID,N.Nature 'Nature',r.Status 'Status',r.Status 'Status_ID',From_Site_ID,To_Site_ID,(s1.Site_Name+' '+c1.City_Name) 'From_Site',(s2.Site_Name+' '+c2.City_Name) 'To_Site' from issue_Detail r,setup_item_master i,setup_Nature_Master N,setup_site_master s1,setup_site_master s2, setup_City_Master C1,setup_City_Master C2 where s1.City_ID=c1.City_ID and s2.City_ID=c2.City_ID and (r.From_Site_ID=s1.Site_ID and r.To_Site_ID=s2.Site_ID) and r.Nature_ID=N.Nature_ID and r.Item_ID = i.Item_ID and r.Transaction_ID ='" & txtTransactionID.Text & "' order by i.Name,r.Serial_No")

        _myTable = CType(_objDataDetail.GetIssueDetailData(Me.txtTransactionID.Text.Trim, Me.ddlWarehouseID.SelectedValue, Me.ddlDocumentID.SelectedValue), DataSet).Tables(0)

        'ddlIssueTypeID.Enabled = False
        If _myTable.Rows.Count > 0 Then
            Me.txtMRRRef.ReadOnly = True
            Me.ddlIssueTypeID.Enabled = False
            Me.ddlIssueID.Enabled = False
            Me.txtPHFRef.ReadOnly = True
            Me.txtPHLinkDetailID.ReadOnly = True
            'Me.txtJobCode.ReadOnly = True
            'Me.txtProjectionCode.ReadOnly = True

            Me.ddlPurposeID.Enabled = False
            Me.txtServiceID.ReadOnly = True
            Me.ddlWarehouseID.Enabled = False
            btnAddItem.Visible = False
            Me.ddlDocumentID.Enabled = False
            'to generate Serial No to view in grid 
            '_myTable.Columns.Add("SNo")

            'For a As Integer = 0 To _myTable.Rows.Count - 1
            '    _myTable.Rows(a)("SNo") = a + 1
            'Next
        Else
            btnAddItem.Visible = True
            txtMRRRef.ReadOnly = False
            ddlWarehouseID.Enabled = True
            Me.ddlDocumentID.Enabled = True

            If txtMRRRef.Text.Trim = "0" Then
                Me.ddlIssueTypeID.Enabled = True
                Me.ddlIssueID.Enabled = True
                Me.txtPHFRef.ReadOnly = False
                Me.txtPHLinkDetailID.ReadOnly = False
                'Me.txtJobCode.ReadOnly = False
                'Me.txtProjectionCode.ReadOnly = False
                Me.ddlPurposeID.Enabled = True
                Me.txtServiceID.ReadOnly = False
            End If
        End If

        dgIssueDetail.DataSource = _myTable
        dgIssueDetail.DataBind()
        If Me.txtPHFRef.Text = "0" Then
            dgIssueDetail.Columns(15).Visible = False
        Else
            dgIssueDetail.Columns(15).Visible = True
        End If

        If Me.txtMRRRef.Text.Trim.Length > 0 And Me.txtMRRRef.Text <> "0" Then
            dgIssueDetail.ShowFooter = False
        End If

    End Sub

    Private Sub txtClear()
        ' txtTransactionID.ReadOnly = True
        txtTransactionID.Text = ""
        ddlDocumentID.SelectedIndex = 0
        txtMRRRef.Text = ""
        txtReceiptRef.Text = ""
        txtPHFRef.Text = ""
        ddlIssueID.SelectedIndex = 0
        ddlIssueTypeID.SelectedIndex = 0
        ddlWarehouseID.SelectedIndex = 0
        txtServiceID.Text = ""
        ddlPurposeID.SelectedIndex = 0
        ddlSendTo.SelectedIndex = 0
        txtSendingReason.Text = ""
        txtCheckedDate.Text = ""
        lblerror.Text = ""
        rfvReceiptRef.Enabled = False
        rfvMRRRef.Enabled = False
        txtJobCode.Text = ""
        txtProjectionCode.Text = ""
        Me.txtBillingDate.Text = ""
        Me.revBillingDate.Enabled = False
        setDefaults()

        'dgIssueDetail.ShowFooter = True
        dgIssueDetail.EditItemIndex = -1
        dgIssueDetail.DataSource = Nothing
        dgIssueDetail.DataBind()
    End Sub

    Private Sub FillMRR()
        Dim rst As Result = _objDataDetail.IssueTemplateMaster(Me.txtMRRRef.Text.Trim)
        If rst.IsSuccessful = False Then
            Me.lblerror.Text = rst.Message
            Exit Sub
        Else
            Me.lblerror.Text = ""
            Me.lvIssueTemplate.DataSource = rst.ResultSet.Tables(0)
            Me.lvIssueTemplate.DataBind()
        End If
    End Sub

    Protected Function GetMDYDate(ByVal dt As String) As DateTime
        Dim sp() As String = dt.Split("/")
        Return DateTime.Parse(sp(1) + "/" + sp(0) + "/" + sp(2))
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

        _objDataDetail = New Issue_Detail
        Dim _myTable As DataTable = Nothing
        'Me.btnBack.Attributes.Add("onClick", "NavigatePage()")
        Try
            ViewState("QueryString") = Convert.ToString(Request.QueryString("TransactionId"))




            If Not Page.IsPostBack Then
                ''  Session("Items") = Nothing
                Session("UserName") = User.Identity.Name
                ''Session("MRRID") = txtMRRRef.Text.Trim
                Dim blnLogin As Boolean = False
                If Session("InventoryUserRights") Is Nothing Then
                    'FROM MASTER SETUP
                    Dim userBO As New LoginBusinessObject()
                    Dim rst As Result = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Inventory)
                    If rst.IsSuccessful Then
                        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                            Session("InventoryUserRights") = rst.ResultSet.Tables(0)
                            _myTable = CType(Session("InventoryUserRights"), DataTable)
                            blnLogin = True
                        Else
                            blnLogin = False
                        End If
                    End If
                Else
                    _myTable = CType(Session("InventoryUserRights"), DataTable)
                    blnLogin = True
                End If
                If Not blnLogin Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If

                setInputEnabled(False)
                trPHF.Visible = False
                Me.btnAvgUnitPrice.Visible = False

                If ViewState("QueryString") = "" Then
                    Me.TabIssue.Visible = False
                    AppUtility.setConfig()
                    If HttpContext.Current.Session("DSFinancialDate") Is Nothing = False Then
                        Dim _dtTemp As DataTable = CType(HttpContext.Current.Session("DSFinancialDate"), DataTable)
                        If System.DateTime.Today.ToShortDateString() > CDate(_dtTemp.Rows(0)("End_Date")) Then
                            Response.Write("<Script Language=JavaScript>alert('New transaction is not allowed, because financial year has already end! Please start new financial year balance process.')</Script>")
                            Response.Write("<Script Language=JavaScript>window.location.href='../default.aspx'</Script>")
                            Exit Sub
                        End If
                    Else
                        Response.Write("<Script Language=JavaScript>window.location.href='../default.aspx'</Script>")
                        Exit Sub
                    End If

                    'btnReset.Visible = True
                    txtClear()
                    ViewState("RecFound") = "0"
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), IssueFormID, "CanPrepare") Then

                        setDefaults()
                        setInputEnabled(True)
                        Me.txtMRRRef.ReadOnly = False
                        fillDDL()
                        'ddlIssueTypeID.Enabled = False
                        'ddlIssueID.Enabled = False
                        Me.ddlSendTo.SelectedValue = User.Identity.Name

                        MRRRefChanged()
                    End If

                Else
                    txtTransactionID.Text = ViewState("QueryString")
                    ddlSendTo.Enabled = True
                    btnSave.Visible = True
                    'btnReset.Visible = False

                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), IssueFormID) Then
                        Dim rows() As DataRow
                        rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + IssueFormID.ToString())
                        fillDDL()
                        Me.TabIssue.ActiveTabIndex = 0
                        Me.ddlSendTo.SelectedValue = User.Identity.Name
                        fillData()
                        ''Input allowed only in Pending Transactions

                        If ViewState("SentTo") <> User.Identity.Name Then
                            setInputEnabled(False)

                            If UtilityMethods.IsRightAllowed(rows(0), "CanApprove2") Then '' 2=Approved By (Approve2By)
                                SetCostingEnabled(True)
                                SetCostingEditEnable(False)
                            End If

                            Exit Sub
                        End If

                        If (UtilityMethods.IsRightAllowed(rows(0), "CanPrepare") And txtPreparedBy.ToolTip = Session("UserName")) Or UtilityMethods.IsRightAllowed(rows(0), "CanEdit") Then
                            If txtCheckedBy.Text = "" Then   '' 1=Prepared By
                                setInputEnabled(True)
                                SetCostingEnabled(False)
                                'Else
                                '    ddlSendTo.Enabled = False
                                '    btnSave.Visible = False
                            End If
                        End If

                        If UtilityMethods.IsRightAllowed(rows(0), "CanCheck") Then                           '' 2=Checked By
                            If txtCheckedBy.Text = "" Then
                                txtCheckedBy.Text = Session("UserName")
                                txtCheckedBy.ToolTip = Session("UserName")
                                txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                                'If Me.txtReceivedBy.Text.Trim = "" Then
                                '    setInputEnabled(True)
                                'End If
                                chkCheckedByApproved.Enabled = True
                                SetCostingEnabled(False)
                                'Else
                                '    ddlSendTo.Enabled = False
                                '    btnSave.Visible = False
                            End If
                        End If
                        If UtilityMethods.IsRightAllowed(rows(0), "CanApprove1") Then '' 3=Approved By (Received By)
                            If txtReceivedBy.Text = "" Then
                                txtReceivedBy.Text = Session("UserName")
                                txtReceivedBy.ToolTip = Session("UserName")
                                txtReceivedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                                chkReceivedByApproved.Enabled = True
                            End If
                        End If
                        If UtilityMethods.IsRightAllowed(rows(0), "CanApprove2") Then '' 2=Approved By (Approve2By)
                            SetCostingEnabled(True)
                            If Me.chkCheckedByApproved.Checked = True And Me.chkCheckedByApproved.Enabled = False Then
                                If txtApprove2By.Text = "" Then
                                    txtApprove2By.Text = Session("UserName")
                                    txtApprove2By.ToolTip = Session("UserName")
                                    txtApprove2Date.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                                    chkApprove2ByApproved.Enabled = True

                                    Me.btnAvgUnitPrice.Visible = True
                                Else
                                    SetCostingEditEnable(False)
                                End If

                            End If
                        End If

                        'If UtilityMethods.IsRightAllowed(rows(0), "CanView") Then '' 5=View
                        '    'ddlSendTo.Enabled = True
                        '    'btnSave.Visible = True
                        '    'Exit For
                        'End If

                        ' fillDGIssueDetail()
                    End If
                    'For i = 0 To _myTable.Rows.Count - 1
                    '    If Convert.ToString(Request.QueryString("FormId")) = "0" Or _myTable.Rows(i)("Description") = Convert.ToString(Request.QueryString("FormId")) Then
                    '        'checking Form Description 
                    '        fillDDL()
                    '        Me.ddlSendTo.SelectedValue = User.Identity.Name
                    '        fillData()

                    '        ''Input allowed only in Pending Transactions
                    '        If Convert.ToString(Request.QueryString("FormId")) = "0" Or ViewState("SentTo") <> User.Identity.Name Then
                    '            'fillDGIssueDetail()
                    '            Exit For
                    '        End If

                    '        If _myTable.Rows(i)("Group_Type_ID") = "1" And txtPreparedBy.ToolTip = Session("UserName") Then
                    '            '
                    '            If txtCheckedBy.Text = "" Then   '' 1=Prepared By
                    '                setInputEnabled(True)
                    '                'Else
                    '                '    ddlSendTo.Enabled = False
                    '                '    btnSave.Visible = False
                    '            End If

                    '            'Exit For
                    '        ElseIf _myTable.Rows(i)("Group_Type_ID") = "2" Then                           '' 2=Checked By
                    '            If txtCheckedBy.Text = "" Then
                    '                txtCheckedBy.Text = Session("UserName")
                    '                txtCheckedBy.ToolTip = Session("UserName")
                    '                txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                    '                setInputEnabled(True)
                    '                chkCheckedByApproved.Enabled = True
                    '                'Else
                    '                '    ddlSendTo.Enabled = False
                    '                '    btnSave.Visible = False
                    '            End If

                    '            'Exit For

                    '        ElseIf _myTable.Rows(i)("Group_Type_ID") = "3" Then '' 3=Approved By (Received By)
                    '            If txtReceivedBy.Text = "" Then
                    '                txtReceivedBy.Text = Session("UserName")
                    '                txtReceivedBy.ToolTip = Session("UserName")
                    '                txtReceivedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                    '                chkReceivedByApproved.Enabled = True
                    '            End If

                    '            'Exit For
                    '        ElseIf _myTable.Rows(i)("Group_Type_ID") = "5" Then '' 5=View
                    '            'ddlSendTo.Enabled = True
                    '            'btnSave.Visible = True
                    '            'Exit For
                    '        End If
                    '    End If

                    'Next

                    'fillddlItemID()
                    'fillddlItemIDs()
                    ' Me.fillDGIssueDetail(_dt)

                End If


                'If i = _myTable.Rows.Count Then
                '    'ClientScript.RegisterStartupScript(Me.GetType, "href", "<Script Language=JavaScript>window.location.href='../default.aspx'</Script>", False)
                '    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "href", "<Script Language=JavaScript>window.location.href='../default.aspx'</Script>", False)
                '    'Response.Write("<Script Language=JavaScript>window.location.href='default.aspx'</Script>")
                'End If

            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try

    End Sub

    Private Sub btnAddItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddItem.Click
        Dim _ReturnValue(), _issDate(), _RetVal, _SendingReasons As String
        Dim _myDt As DataTable
        Try
            revTransactionID.Enabled = False
            rfvTransactionID.Enabled = False
            rfvDocumentID.Enabled = True
            rfvIssueDate.Enabled = True
            revIssueDate.Enabled = True
            rfvWarehouseID.Enabled = True
            rfvIssueTypeID.Enabled = True
            rfvIssueID.Enabled = True
            rfvPreparedBy.Enabled = True
            rfvPreparedDate.Enabled = True
            revPreparedDate.Enabled = True
            rfvPurposeID.Enabled = True
            rfvServiceID.Enabled = True
            rfvMRRRef.Enabled = True
            rfvPHFRef.Enabled = True
            rfvSendTo.Enabled = True
            rfvReceiptRef.Enabled = True
            Me.revPHLinkDetailID.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then
                _issDate = txtIssueDate.Text.Split("/")
                _issDate(0) = _issDate(2) & "-" & _issDate(1) & "-" & _issDate(0)

                Session("MRRID") = txtMRRRef.Text.Trim

                If ViewState("RecFound") = "0" Then
                    Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
                    Me.txtSendingReason.Text = Me.txtSendingReason.Text.Replace("'", "''")
                    _SendingReasons = Me.txtSendingReason.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)

                    ''''
                    '_myTable = _cls.QueryTable("Select (Max(Right(Year(Start_Date), 2))+ Right(Year(Max(End_Date)), 2)) Year From System_Setup")
                    'Dim strYear As String = _myTable.Rows(0)(0)

                    '_myTable = _cls.QueryTable("Select SUBSTRING(CONVERT(VARCHAR,100001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,8,5)) END)),2,5) Transaction_ID From Issue_Master where SUBSTRING(Transaction_ID, 4, 4) = '" & strYear & "'")

                    'If _myTable.Rows.Count > 0 Then
                    '    '   txtTransactionID.Text = strYear & _myTable.Rows(0)("Transaction_ID")
                    '    txtTransactionID.Text = "ISS" & strYear & _myTable.Rows(0)("Transaction_ID")
                    '    txtTransactionID.ReadOnly = True
                    'End If

                    '_RetVal = _cls.Insert("Insert Into Issue_master (Transaction_ID,Source_Ref_No,External_Ref_No1,External_Ref_No2,Issue_Date,Document_ID,Issue_Type,Issue_ID,Warehouse_ID,Purpose_ID,Service_ID, Make_ID, Make_Date,Sent_To,Sent_By,Sending_Reason,PH_Link_Detail_ID) Values ('" & txtTransactionID.Text.Trim.ToUpper & "', '" & txtReceiptRef.Text.Trim.ToUpper & "', '" & txtMRRRef.Text.Trim.ToUpper & "', '" & txtPHFRef.Text.Trim.ToUpper & "', '" & _issDate(0) & "', '" & ddlDocumentID.SelectedValue & "', '" & ddlIssueTypeID.SelectedValue & "', '" & ddlIssueID.SelectedValue & "', '" & ddlWarehouseID.SelectedValue & "', '" & ddlPurposeID.SelectedValue & "', '" & ddlServiceID.SelectedValue & "', '" & User.Identity.Name & "', getdate(), '" & ddlSendTo.SelectedValue & "','" & User.Identity.Name & "','" & _SendingReasons & "','" & Me.txtPHLinkDetailID.Text.Trim & "')")
                    ''''''''    

                    _objDataDetail.ReceiptRef = Me.txtReceiptRef.Text.Trim
                    _objDataDetail.MRRRef = Me.txtMRRRef.Text.Trim
                    _objDataDetail.PHFRef = Me.txtPHFRef.Text.Trim
                    _objDataDetail.DocumentID = Me.ddlDocumentID.SelectedValue
                    _objDataDetail.IssueType = Me.ddlIssueTypeID.SelectedValue
                    _objDataDetail.IssueID = Me.ddlIssueID.SelectedValue
                    _objDataDetail.IssueDate = _issDate(0)
                    _objDataDetail.WarehouseID = Me.ddlWarehouseID.SelectedValue
                    _objDataDetail.PurposeID = Me.ddlPurposeID.SelectedValue
                    _objDataDetail.ServiceID = Me.hdnServiceCode.Value
                    _objDataDetail.PHLinkDetailID = IIf(String.IsNullOrEmpty(Me.txtPHLinkDetailID.Text), 0, Me.txtPHLinkDetailID.Text.Trim)
                    _objDataDetail.MakeID = User.Identity.Name
                    _objDataDetail.MakeDate = DateTime.Now
                    _objDataDetail.SentBy = User.Identity.Name
                    _objDataDetail.SentTo = Me.ddlSendTo.SelectedValue
                    _objDataDetail.SendingReason = _SendingReasons
                    _objDataDetail.JobCode = Me.txtJobCode.Text.Trim
                    _objDataDetail.ProjectionCode = Me.txtProjectionCode.Text.Trim
                    If Me.txtBillingDate.Text.Trim <> "" Then
                        _objDataDetail.BillingDate = GetMDYDate(Me.txtBillingDate.Text.Trim)
                    End If

                    _RetVal = _objDataDetail.InsertMasterRecord()
                    hdnIssueDate.Value = String.Format("{0:dd/MM/yyyy}", CDate(_issDate(0)))
                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                        Exit Sub
                    Else
                        _myDt = _objDataDetail.GetTransactionID(User.Identity.Name).Tables(0)

                        If _myDt.Rows.Count > 0 Then
                            Me.txtTransactionID.Text = _myDt.Rows(0)(0)
                            ' Me.txtTransactionID.ReadOnly = True
                        End If

                        'saving User Activity Log
                        '_RetVal = _cls.Insert("Insert Into Setup_user_Activity_Detail (User_ID,Form_ID,Activity_Type,Activity_Date,Transaction_ID) values ('" & User.Identity.Name & "', '" & ddlDocumentID.SelectedValue & "','" & _ActivityType & "', getdate(), '" & txtTransactionID.Text.Trim.ToUpper & "')")

                        _RetVal = Me.PopulateBOUserActivity("Insert")

                        _ReturnValue = _RetVal.Split(";")
                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                        Else
                            lblerror.Text = ""
                        End If
                        ViewState("RecFound") = "1"
                    End If
                End If

                TabIssue.Visible = True
                fillDGIssueDetail()
                'In Case of Valid MRR, Fill MRR Template
                If Me.txtMRRRef.Text.Length > 0 And txtMRRRef.Text <> "0" Then
                    Me.tabMRRDetail.Enabled = True
                    FillMRR()
                    fillIssueFinancialSummary()
                Else
                    Me.tabMRRDetail.Enabled = False
                End If

            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _insert As Boolean = False
        'Dim _issQuantity As Double
        Dim _ReturnValue(), _issDate(), _RetVal, _ActivityType, _SendingReasons As String
        ' Dim _myTable, _myTableCheck As DataTable
        Dim strTransactions As String
        '_issQuantity = 0

        Dim LTDate As Nullable(Of Date)
        Dim IssueDate As Date = DateTime.ParseExact(Me.txtIssueDate.Text.Trim, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
        Dim Original_IssueDate As Date = DateTime.ParseExact(Me.hdnIssueDate.Value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
        If ViewState("RecFound") = 0 Then
            LTDate = _objDataDetail.GetLastTransactionDate(Me.txtTransactionID.Text.Trim, Me.ddlWarehouseID.SelectedValue)
            If LTDate.HasValue Then
                If Not (CDate(IssueDate) >= LTDate.Value And IssueDate <= Now) Then
                    Me.lblerror.Text = "Issue Date must be greater than or equal to the last Transaction Date of all listed items in the selected warehouse i.e (" & LTDate.Value.ToString("dd/MM/yyyy") & ") and less than or equal to current date!"
                    Exit Sub
                End If
            End If
        Else
            If Not (CDate(IssueDate) >= CDate(Original_IssueDate) And IssueDate <= Now) Then
                Me.lblerror.Text = "Issue Date must be greater than or equal to Transcation date last updated i.e (" & Original_IssueDate.ToString("dd/MM/yyyy") & ") and less than or equal to current date!"
                Exit Sub
            End If
        End If

        _myCnn = New SqlConnection(Connections.INVENTORY)
        Try
            ' 'revTransactionID.Enabled = True
            rfvTransactionID.Enabled = True
            rfvDocumentID.Enabled = True
            rfvIssueDate.Enabled = True
            revIssueDate.Enabled = True
            rfvWarehouseID.Enabled = True
            rfvIssueTypeID.Enabled = True
            rfvIssueID.Enabled = True
            rfvPreparedBy.Enabled = True
            rfvPreparedDate.Enabled = True
            revPreparedDate.Enabled = True
            rfvPurposeID.Enabled = True
            rfvServiceID.Enabled = True
            rfvMRRRef.Enabled = True
            rfvPHFRef.Enabled = True
            rfvSendTo.Enabled = True
            rfvReceiptRef.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then

                _issDate = txtIssueDate.Text.Split("/")
                _issDate(0) = _issDate(2) & "-" & _issDate(1) & "-" & _issDate(0)

                If ViewState("RecFound") = "1" Then
                    'Validate UNCheck Transactions and Checked date for fiscal year
                    If chkCheckedByApproved.Checked = True And txtCheckedBy.ToolTip = Session("UserName") Then

                        Dim dt As DataTable = _cls.QueryTable("Select Transaction_ID from Issue_master where Checked_Date Is Not NULL and Transaction_ID ='" & Me.txtTransactionID.Text.Trim & "'")
                        If dt.Rows.Count > 0 Then
                            lblerror.Text = "The transaction is already Checked By!"
                            Exit Sub
                        Else
                            Me.lblerror.Text = ""
                        End If

                        AppUtility.setConfig()
                        ''Dim dt As DataTable
                        dt = HttpContext.Current.Session("DSFinancialDate")
                        If dt.Rows.Count > 0 Then
                            'Allow checked in IF Issue Date is within same fiscal year 
                            If Not (IssueDate >= CDate(dt.Rows(0)("Start_Date")) _
                            And IssueDate <= CDate(dt.Rows(0)("End_Date"))) Then
                                Me.lblerror.Text = "Issue date is out of current financial year!"
                                Exit Sub
                            End If
                            'Allow checked in IF Current/Check-in Date is within same fiscal year 
                            If Not (Now >= CDate(dt.Rows(0)("Start_Date")) _
                            And CDate(Now.ToString("yyyy/MM/dd")) <= CDate(dt.Rows(0)("End_Date"))) Then
                                Me.lblerror.Text = "Checked-By date is out of current financial year!"
                                Exit Sub
                            End If
                        End If

                        'strTransactions = _objDataDetail.GetUnCheckedTransaction(Me.txtTransactionID.Text.Trim, Me.ddlWarehouseID.SelectedValue)
                        'If strTransactions <> String.Empty Then
                        '    Me.lblerror.Text = String.Concat("The earlier transaction(s) ", strTransactions, IIf(strTransactions.IndexOf(",") >= 0, " are ", " is "), "pending; please check-by it first!")
                        '    Exit Sub
                        'End If
                    End If

                    'Check for unApproved Transactions
                    If chkApprove2ByApproved.Checked = True And txtApprove2By.ToolTip = User.Identity.Name Then
                        strTransactions = _objDataDetail.GetUnApproved2Transaction(Me.txtTransactionID.Text.Trim, Me.ddlWarehouseID.SelectedValue)
                        If strTransactions <> String.Empty Then
                            Me.lblerror.Text = String.Concat("Please enter costing first and Approve the earlier transaction(s) ", strTransactions, " !")
                            Exit Sub
                        End If
                    End If

                    Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
                    Me.txtSendingReason.Text = Me.txtSendingReason.Text.Replace("'", "''")
                    _SendingReasons = Me.txtSendingReason.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)

                    Dim rows() As DataRow
                    rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + IssueFormID.ToString())

                    If txtPreparedBy.ToolTip = Session("UserName") Or UtilityMethods.IsRightAllowed(rows(0), "CanEdit") Then
                        '_RetVal = _cls.Insert(_myCnn, _myTrans, "update Issue_master set Source_Ref_No='" & txtReceiptRef.Text.Trim.ToUpper & "',External_Ref_No1='" & txtMRRRef.Text.Trim.ToUpper & "',External_Ref_No2='" & txtPHFRef.Text.Trim.ToUpper & "',Issue_Date='" & _issDate(0) & "',Document_ID='" & ddlDocumentID.SelectedValue & "',Issue_Type='" & ddlIssueTypeID.SelectedValue & "',Issue_ID='" & ddlIssueID.SelectedValue & "',Warehouse_ID='" & ddlWarehouseID.SelectedValue & "',Purpose_ID='" & ddlPurposeID.SelectedValue & "',Service_ID='" & ddlServiceID.SelectedValue & "', Edit_By='" & User.Identity.Name & "', Edit_Date= getdate(),Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "',PH_Link_Detail_ID=" & Me.txtPHLinkDetailID.Text.Trim & " where Transaction_ID='" & txtTransactionID.Text.Trim & "'")

                        _RetVal = Me.PopulateBOPrepared(_issDate(0), _SendingReasons)
                        _insert = True
                        _ActivityType = "Edit"
                    End If

                    If chkReceivedByApproved.Checked = True And txtReceivedBy.ToolTip = Session("UserName") Then
                        '_RetVal = _cls.Insert(_myCnn, _myTrans, "update issue_master set Received_By='" & User.Identity.Name & "',Received_Date= getdate(),Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")

                        _RetVal = Me.PopulateBOReceived(_issDate(0), _SendingReasons)
                        _insert = True
                        _ActivityType = "ReceivedBy"
                    End If

                    If chkApprove2ByApproved.Checked = True And txtApprove2By.ToolTip = Session("UserName") Then
                        _RetVal = _cls.Insert("update receipt_master set Approved2_By='" & User.Identity.Name & "',Approved2_Date= getdate(),Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                        _insert = True
                        _ActivityType = "Approve2By"
                    End If

                    If _insert = True Then ' for Prepared by and Received by
                        _ReturnValue = _RetVal.Split(";")
                        If _ReturnValue(0) = "0" Then
                            Me.lblerror.Text = _ReturnValue(1)
                            Exit Sub
                        Else
                            Me.lblerror.Text = ""
                        End If
                    End If

                    If chkCheckedByApproved.Checked = True And txtCheckedBy.ToolTip = Session("UserName") And Me.chkCheckedByApproved.Enabled = True Then
                        _myCnn.Open()
                        _myTrans = _myCnn.BeginTransaction

                        ''Fetch data of Issue Detail to save into Current Balance 
                        '_myTable = _objDataDetail.SelectIssueRecord(Me.txtTransactionID.Text.Trim.Trim)

                        'If _myTable.Rows.Count = 0 Then
                        '    'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('Error: No item available in this transaction!')", True)
                        '    Me.lblerror.Text = "Error: No item available in this transaction!"
                        '    _insert = False
                        '    Exit Sub
                        'End If

                        'For i = 0 To _myTable.Rows.Count - 1
                        '    ' Incase of Testing amd Purchase Return MRR not required
                        '    If (Me.ddlDocumentID.SelectedValue = 5 Or Me.ddlDocumentID.SelectedValue = 7) And txtMRRRef.Text.Trim = "0" Then
                        '        _insert = True
                        '        Exit For
                        '    End If
                        '    'if MRR and Previous Issue notes will be checked in all documents except 5=Testing, becuase MRR is not required in Testing case. If document is Testing and MRR No is entered then it will check otherwise not.
                        '    If (Me.ddlDocumentID.SelectedValue <> "5" And Me.ddlDocumentID.SelectedValue <> "7") Or ((Me.ddlDocumentID.SelectedValue = "5" Or Me.ddlDocumentID.SelectedValue = "7") And Me.txtMRRRef.Text.Trim <> "0") Then

                        '        ' to get Sum(Quantity) of the item in MRR
                        '        _myTableCheck = _objDataDetail.SelectMRRRecord(Me.txtMRRRef.Text.Trim, _myTable.Rows(i)("Item_ID"), _myTable.Rows(i)("Nature_ID"), _myTable.Rows(i)("From_Site_ID"), _myTable.Rows(i)("To_Site_ID"))

                        '        If _myTableCheck.Rows.Count = 0 Then
                        '            Me.lblerror.Text = "Error: The Item No." & i + 1 & " with selected Nature, Site and Link, is not found in the MRR!"
                        '            _insert = False
                        '            Exit For
                        '        ElseIf _myTableCheck.Rows.Count = 1 Then
                        '            If IsDBNull(_myTableCheck.Rows(0)(0)) Then
                        '                Me.lblerror.Text = "Error: The Item No." & i + 1 & " with selected Nature, Site and Link, is not found in the MRR!"
                        '                _insert = False
                        '                Exit For
                        '            Else
                        '                _MRRQuantity = CType(_myTableCheck.Rows(0)(0), Integer)
                        '            End If
                        '        End If

                        '        ' to get Sum(Quantity) of the item issued in previous Issue Notes of same MRR
                        '        _myTableCheck = _objDataDetail.SelectIssueHistoryRecord(Me.txtMRRRef.Text.Trim, _myTable.Rows(i)("Item_ID"), _myTable.Rows(i)("Nature_ID"), _myTable.Rows(i)("From_Site_ID"), _myTable.Rows(i)("To_Site_ID"), 0)

                        '        If _myTableCheck.Rows.Count > 0 Then
                        '            If IsDBNull(_myTableCheck.Rows(0)(0)) Then
                        '                Me.lblerror.Text = "Error: The Item No." & i + 1 & " not found in Issue Transaction!"
                        '                _insert = False
                        '                Exit For
                        '            Else
                        '                'it will have previous and current transaction quantity as well
                        '                _issQuantity = CType(_myTableCheck.Rows(0)(0), Integer)
                        '            End If
                        '        Else ' however the following error is not possible to occur
                        '            Me.lblerror.Text = "Error: The Item No." & i + 1 & " not found in Issue Transaction!"
                        '            _insert = False
                        '            Exit For
                        '        End If

                        '        If _issQuantity > _MRRQuantity Then
                        '            Me.lblerror.Text = "Error: The Item No. " & i + 1 & "'s quantity is already issued out in earlier transactions or exceeds the limit of the MRR's quantity!"
                        '            _insert = False
                        '            Exit For
                        '        Else
                        '            _insert = True
                        '        End If
                        '    End If
                        'Next

                        ''START OF INSERT
                        'If CType(_myTable.Rows(i)("Serial_No"), String).Trim.Length > 0 Then
                        '    'get existing data of serial No.
                        '    _myTableCheck = _cls.QueryTable(_myCnn, _myTrans, "Select CB1.Current_Balance_ID,CB1.Balance_Quantity,CB1.Warehouse_ID, CB1.Nature_ID,CB1.Status_ID from Current_Balance_Detail1 CBD,Current_Balance CB1 Where CB1.Current_Balance_ID=CBD.Current_Balance_ID And CBD.Serial_No='" & _myTable.Rows(i)("Serial_No") & "' And CBD.Current_Balance_ID IN (select Max(Current_Balance_ID) from Current_Balance CB Where CB.Item_ID='" & _myTable.Rows(i)("Item_ID") & "' Group By CB.Warehouse_ID, CB.Nature_ID, CB.Status_ID)")

                        '    If _myTableCheck.Rows.Count = 0 Then
                        '        Me.lblerror.Text = "Error: The Item No." & i + 1 & " is not available in current balance!"
                        '        _insert = False
                        '        Exit For
                        '    End If

                        '    'checking the item in current balance
                        '    If Me.ddlDocumentID.SelectedValue = 17 Or Me.ddlDocumentID.SelectedValue = 15 Or Me.ddlDocumentID.SelectedValue = 18 Or Me.ddlDocumentID.SelectedValue = 12 Or Me.ddlDocumentID.SelectedValue = 5 Or Me.ddlDocumentID.SelectedValue = 42 Then
                        '        'Customer Property, Supplier Property, Supplier Property Movement, Repairing, Testing and Warehouse movement
                        '        'match with nature
                        '        If _myTableCheck.Rows(0)("Warehouse_ID") <> Me.ddlWarehouseID.SelectedValue Or _myTableCheck.Rows(0)("Status_ID") <> _myTable.Rows(i)("Status") Or _myTableCheck.Rows(0)("Nature_ID") <> _myTable.Rows(i)("Nature_ID") Then
                        '            Me.lblerror.Text = "Error: The Item No." & i + 1 & " is not available in current balance or invalid Warehouse, Status or Nature selected!"
                        '            _insert = False
                        '            Exit For
                        '        Else
                        '            _insert = True
                        '        End If

                        '    Else
                        '        'in other case item must not be in Nature=5 & 6, Customer & Supplier Property Nature
                        '        If _myTableCheck.Rows(0)("Warehouse_ID") <> Me.ddlWarehouseID.SelectedValue Or _myTableCheck.Rows(0)("Status_ID") <> _myTable.Rows(i)("Status") Or (_myTableCheck.Rows(0)("Nature_ID") = 5 Or _myTableCheck.Rows(0)("Nature_ID") = 6) Then
                        '            Me.lblerror.Text = "Error: The Item No." & i + 1 & " is not available in current balance or invalid Warehouse, Status or Nature selected!"
                        '            _insert = False
                        '            Exit For
                        '        Else
                        '            _insert = True
                        '        End If
                        '    End If

                        'Else  ' Non Serial No.      
                        '    ' to check the item exists in Current Balance or not
                        '    _myTableCheck = _cls.QueryTable(_myCnn, _myTrans, "Select CB.Current_Balance_ID,CB.Balance_Quantity,CB.Nature_ID from Current_Balance CB Where CB.Balance_Quantity >='" & _myTable.Rows(i)("Quantity") & "' And CB.Current_Balance_ID IN (select Max(Current_Balance_ID) from Current_Balance Where Item_ID='" & _myTable.Rows(i)("Item_ID") & "' And Warehouse_ID=" & Me.ddlWarehouseID.SelectedValue & " and Nature_ID=" & _myTable.Rows(i)("Nature_ID") & " and Status_ID='" & _myTable.Rows(i)("Status") & "')")

                        '    If Me.ddlDocumentID.SelectedValue = 17 Or Me.ddlDocumentID.SelectedValue = 15 Or Me.ddlDocumentID.SelectedValue = 18 Or Me.ddlDocumentID.SelectedValue = 12 Or Me.ddlDocumentID.SelectedValue = 5 Or Me.ddlDocumentID.SelectedValue = 42 Then
                        '        'Customer Property, Supplier Property, Supplier Property Movement, Repairing, Testing and Warehouse movement
                        '        'match with nature

                        '        If _myTableCheck.Rows.Count = 0 Then
                        '            Me.lblerror.Text = "Error: The Item No." & i + 1 & " with the quantity is not available in current balance or invalid Warehouse, Status or Nature selected!"
                        '            _insert = False
                        '            Exit For
                        '        End If

                        '    Else
                        '        'in other case item must not be in Nature=5 & 6, Customer & Supplier Property Nature
                        '        If _myTableCheck.Rows.Count = 0 Then
                        '            ' to check the item exists in Current Balance except Nature 5,6 or not
                        '            _myTableCheck = _cls.QueryTable(_myCnn, _myTrans, "Select CB.Current_Balance_ID,CB.Balance_Quantity,CB.Nature_ID from Current_Balance CB Where CB.Balance_Quantity >='" & _myTable.Rows(i)("Quantity") & "' And CB.Current_Balance_ID IN (select Max(Current_Balance_ID) from Current_Balance Where Item_ID='" & _myTable.Rows(i)("Item_ID") & "' And Warehouse_ID=" & Me.ddlWarehouseID.SelectedValue & " and Nature_ID Not In (5,6) and Status_ID='" & _myTable.Rows(i)("Status") & "' Group by Nature_ID)")

                        '            If _myTableCheck.Rows.Count = 0 Then
                        '                Me.lblerror.Text = "Error: The Item No." & i + 1 & " with the quantity is not available in current balance or invalid Warehouse, Status or Nature selected!"
                        '                _insert = False
                        '                Exit For
                        '            End If
                        '        End If
                        '    End If

                        '    If _myTableCheck.Rows.Count > 0 Then
                        '        _insert = True
                        '    End If
                        'End If

                        'If _insert = True Then
                        '    _CurrentBalance = 0
                        '    If _myTableCheck.Rows.Count > 0 Then
                        '        _CurrentBalance = CType(_myTableCheck.Rows(0)("Balance_Quantity"), Integer)
                        '        _CurrentBalance = _CurrentBalance - CType(_myTable.Rows(i)("Quantity"), Integer)
                        '    Else
                        '        Me.lblerror.Text = "Error: Item No." & i + 1 & " with the quantity is not available in current balance or invalid Warehouse, Nature or Status selected!"
                        '        _insert = False
                        '        Exit For
                        '    End If

                        '    'Nature ID should be same as Current Balance Nature
                        '    _RetVal = _cls.Insert(_myCnn, _myTrans, "Insert Into current_balance (Item_ID,Balance_Quantity,Receive_Quantity,Issue_Quantity,Transaction_ID,Warehouse_ID,Nature_ID,Status_ID,Created_By_ID,Created_Date) Values ('" & _myTable.Rows(i)("Item_ID") & "','" & _CurrentBalance & "',0," & _myTable.Rows(i)("Quantity") & ",'" & Me.txtTransactionID.Text.Trim.ToUpper & "'," & Me.ddlWarehouseID.SelectedValue & "," & _myTableCheck.Rows(0)("Nature_ID") & ",'" & _myTable.Rows(i)("Status") & "','" & User.Identity.Name & "',getdate())")
                        '    _ReturnValue = _RetVal.Split(";")

                        '    If _ReturnValue(0) = "0" Then
                        '        Me.lblerror.Text = _ReturnValue(1)
                        '        _insert = False
                        '        Exit For

                        '    ElseIf _ReturnValue(0) = "1" Then
                        '        If CType(_myTable.Rows(i)("Serial_No"), String).Trim.Length > 0 Then

                        '            'getting new Max Current Balance ID to insert into CB Detail for Serial No
                        '            _myMaxCBIDTable = _cls.QueryTable(_myCnn, _myTrans, "Select Max(Current_Balance_ID) from Current_Balance where Item_ID='" & _myTable.Rows(i)("Item_ID") & "' and Warehouse_ID=" & Me.ddlWarehouseID.SelectedValue & " and Nature_ID=" & _myTableCheck.Rows(0)("Nature_ID") & " and Status_ID='" & _myTable.Rows(i)("Status") & "'")

                        '            If _myMaxCBIDTable.Rows.Count = 0 Then
                        '                Me.lblerror.Text = "Error: Current Balance maximum ID not found for Item No." & i + 1 & "!"
                        '                _insert = False
                        '                Exit For
                        '            End If

                        '            _RetVal = _cls.Insert(_myCnn, _myTrans, "Insert Into current_balance_detail1 (Current_Balance_ID,Item_ID,Quantity,Serial_No,External_Ref_No1) Select '" & _myMaxCBIDTable.Rows(0)(0) & "',Item_ID,Quantity,Serial_No,External_Ref_No1 from Current_Balance_Detail1 Where Current_Balance_ID='" & _myTableCheck.Rows(0)("Current_Balance_ID") & "' And Serial_No<>'" & _myTable.Rows(i)("Serial_No") & "'")

                        '            _ReturnValue = _RetVal.Split(";")
                        '            If _ReturnValue(0) = "0" Then
                        '                Me.lblerror.Text = _ReturnValue(1)
                        '                _insert = False
                        '                Exit For
                        '            End If
                        '        End If
                        '    End If




                        ''send email alerts for Minimum Inventory items
                        '_myTableCheck = _cls.QueryTable(_myCnn, _myTrans, "select i.Minimum_Level, Sum(cb.Balance_Quantity) 'Balance_Quantity' from Current_Balance cb, setup_item_master i where i.Item_ID=cb.Item_ID and i.Minimum_Level > 0 And cb.Current_Balance_ID in (select Max(Current_Balance_ID) from Current_Balance where Item_ID='" & _myTable.Rows(i)("Item_ID") & "' and Status_ID Not In ('F') and Nature_ID Not In (5,6) group by Warehouse_ID, Status_ID, Nature_ID) group by i.Minimum_Level")

                        'If _myTableCheck.Rows.Count > 0 Then
                        '    If _myTableCheck.Rows(0)("Minimum_Level") >= _myTableCheck.Rows(0)("Balance_Quantity") Then
                        '        sendMail("CDNS Admin <administrator@comstar.com.pk>", "ramemon@comstar.com.pk,gkumar@comstar.com.pk", "Reminder: Minimum Inventory Required!", "Please note current inventory balance " & _myTableCheck.Rows(0)("Balance_Quantity") & " for Item:" & _myTable.Rows(i)("Name") & " is now lower than its minimum level " & _myTableCheck.Rows(0)("Minimum_Level") & "! <br> Web site: <a href=http://cdns.comstar.com.pk> cdns.comstar.com.pk</a> <br><br><i>Note: This is a system generated email.</i>")
                        '    End If
                        'End If

                        'Else  ' insert =false
                        'Exit For
                        'End If

                        ''END OF INSERT
                        If _insert Then
                            Dim rst As Result = _objDataDetail.ProcessIssue(_myCnn, _myTrans, Me.txtTransactionID.Text.Trim, ddlWarehouseID.SelectedValue, _issDate(0))
                            If rst.IsSuccessful = False Then
                                Me.lblerror.Text = rst.Message
                                _myTrans.Rollback()
                                _insert = False
                                Exit Sub
                            End If
                        End If


                        If _insert = True Then
                            _RetVal = _cls.Insert(_myCnn, _myTrans, "update issue_master set Source_Ref_No='" & txtReceiptRef.Text.Trim.ToUpper & "',External_Ref_No1='" & txtMRRRef.Text.Trim.ToUpper & "',External_Ref_No2='" & txtPHFRef.Text.Trim.ToUpper & "',Issue_Date='" & _issDate(0) & "',Document_ID='" & ddlDocumentID.SelectedValue & "',Issue_Type='" & ddlIssueTypeID.SelectedValue & "',Issue_ID='" & ddlIssueID.SelectedValue & "',Warehouse_ID='" & ddlWarehouseID.SelectedValue & "',Purpose_ID='" & ddlPurposeID.SelectedValue & "',Service_ID='" & hdnServiceCode.Value & "', Edit_By='" & User.Identity.Name & "', Edit_Date= getdate(),Checked_By='" & User.Identity.Name & "',Checked_Date=getdate(),Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "',PH_Link_Detail_ID=" & Me.txtPHLinkDetailID.Text.Trim & ",Job_Code='" & txtJobCode.Text.Trim & "',Projection_Code='" & txtProjectionCode.Text.Trim & "' where Transaction_ID='" & txtTransactionID.Text.Trim.ToUpper & "'")
                            _ActivityType = "CheckedBy"

                            _ReturnValue = _RetVal.Split(";")
                            If _ReturnValue(0) = "0" Then
                                Me.lblerror.Text = _ReturnValue(1)
                                _myTrans.Rollback()
                                Exit Sub
                            Else
                                _myTrans.Commit()
                                Me.lblerror.Text = ""
                                Session("ItemStatus") = Nothing
                                Session("DSNature") = Nothing
                                Session("ItemNature") = Nothing
                                Session("Items") = Nothing
                                Session("ServiceByCategory") = Nothing
                                Session(Me.txtTransactionID.Text & "DTSite") = Nothing
                                Session(Me.txtTransactionID.Text & "DTFromSite") = Nothing
                                Session(Me.txtTransactionID.Text & "DTToSite") = Nothing
                            End If

                        ElseIf _insert = False Then
                            _myTrans.Rollback()
                            Exit Sub
                        End If
                    End If

                    'If _insert = True Then
                    '    _ReturnValue = _RetVal.Split(";")
                    '    If _ReturnValue(0) = "0" Then
                    '        lblerror.Text = _ReturnValue(1)
                    '        _myTrans.Rollback()
                    '        Exit Sub
                    '    Else
                    '        _myTrans.Commit()
                    '    End If
                    'End If

                    If _insert = False Then
                        'it will run if a user has viewonly rights 
                        '_RetVal = _cls.Insert("update Issue_master set Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")

                        _RetVal = Me.PopulateBOViewed(_SendingReasons)

                        _ReturnValue = _RetVal.Split(";")
                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                            Exit Sub
                        Else
                            Me.lblerror.Text = ""
                        End If
                    End If

                    'ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "alert77", "alert('" & _ReturnValue(1) & "')", True)
                    Alert.Show(_ReturnValue(1))

                    If _insert = True Then
                        'saving User Activity Log
                        '_RetVal = _cls.Insert("Insert Into Setup_user_Activity_Detail (User_ID,Form_ID,Activity_Type,Activity_Date,Transaction_ID) values ('" & User.Identity.Name & "', '" & ddlDocumentID.SelectedValue & "','" & _ActivityType & "', getdate(), '" & txtTransactionID.Text.Trim.ToUpper & "')")

                        _RetVal = Me.PopulateBOUserActivity(_ActivityType)

                        _ReturnValue = _RetVal.Split(";")
                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                        Else
                            lblerror.Text = ""
                        End If
                    End If

                    '' if prepared by then blank form otherwise go back to transaction status
                    If ViewState("QueryString") = "" Then
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href='issuelist.aspx'", True)
                        ' Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "click", "window.location.href='default.aspx'", True)
                        'sendMail(Session("UserName") & " <" & User.Identity.Name & "@comstar.com.pk>", ddlSendTo.SelectedValue & "@comstar.com.pk", "Issue No. " & txtTransactionID.Text & " Arrived", "Issue Form Transaction No." & txtTransactionID.Text & " arrived into your account for necessary action." & "<br> Web site: <a href=http://cdns.comstar.com.pk> cdns.comstar.com.pk</a> <br><br><i>Note: This is a system generated email.</i>")
                    Else
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href ='issuelist.aspx'", True)
                        'sendMail(Session("UserName") & " <" & Session("UserID") & "@comstar.com.pk>", ddlSendTo.SelectedValue & "@comstar.com.pk", "Issue No. " & txtTransactionID.Text & " Arrived", "Issue Form Transaction No." & txtTransactionID.Text & " arrived into your account for necessary action." & "<br> Web site: <a href=http://cdns.comstar.com.pk> cdns.comstar.com.pk</a> <br><br><i>Note: This is a system generated email.</i>")
                    End If
                End If
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally
            _myCnn.Close()
            _myCnn.Dispose()
        End Try
    End Sub

    Private Function PopulateBOUserActivity(ByVal _ActivityType As String) As String
        Dim _RetVal As String

        _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim
        _objDataDetail.ActivityType = _ActivityType
        _objDataDetail.ActivityDate = DateTime.Now
        _objDataDetail.UserID = User.Identity.Name
        _objDataDetail.DocumentID = Me.ddlDocumentID.SelectedValue

        _RetVal = _objDataDetail.InsertActivityRecord()

        Return _RetVal
    End Function

    Private Function PopulateBOPrepared(ByVal _IssueDate As String, ByVal _SendingReasons As String) As String
        Dim _RetVal As String

        _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim
        _objDataDetail.ReceiptRef = Me.txtReceiptRef.Text.Trim
        _objDataDetail.MRRRef = Me.txtMRRRef.Text.Trim
        _objDataDetail.PHFRef = Me.txtPHFRef.Text.Trim
        _objDataDetail.DocumentID = Me.ddlDocumentID.SelectedValue
        _objDataDetail.IssueType = Me.ddlIssueTypeID.SelectedValue
        _objDataDetail.IssueID = Me.ddlIssueID.SelectedValue
        _objDataDetail.IssueDate = _IssueDate
        _objDataDetail.WarehouseID = Me.ddlWarehouseID.SelectedValue
        _objDataDetail.PurposeID = Me.ddlPurposeID.SelectedValue
        _objDataDetail.ServiceID = Me.hdnServiceCode.Value
        _objDataDetail.PHLinkDetailID = IIf(Me.txtPHLinkDetailID.Text.Trim = String.Empty, 0, Me.txtPHLinkDetailID.Text.Trim)
        _objDataDetail.EditID = User.Identity.Name
        _objDataDetail.EditDate = DateTime.Now
        _objDataDetail.SentBy = User.Identity.Name
        _objDataDetail.SentTo = Me.ddlSendTo.SelectedValue
        _objDataDetail.SendingReason = _SendingReasons
        _objDataDetail.JobCode = Me.txtJobCode.Text.Trim
        _objDataDetail.ProjectionCode = Me.txtProjectionCode.Text.Trim
        If Me.txtBillingDate.Text.Trim <> "" Then
            _objDataDetail.BillingDate = GetMDYDate(Me.txtBillingDate.Text.Trim)
        End If

        _RetVal = _objDataDetail.UpdateMasterRecordPrepared()

        Return _RetVal
    End Function

    Private Function PopulateBOReceived(ByVal _IssueDate As String, ByVal _SendingReasons As String) As String
        Dim _RetVal As String

        _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim
        _objDataDetail.ReceivedID = User.Identity.Name
        _objDataDetail.ReceivedDate = DateTime.Now
        _objDataDetail.SentBy = User.Identity.Name
        _objDataDetail.SentTo = Me.ddlSendTo.SelectedValue
        _objDataDetail.SendingReason = _SendingReasons

        _RetVal = _objDataDetail.UpdateMasterRecordReceived()

        Return _RetVal
    End Function

    Private Function PopulateBOViewed(ByVal _SendingReasons As String) As String
        Dim _RetVal As String

        _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim
        _objDataDetail.SentBy = User.Identity.Name
        _objDataDetail.SentTo = Me.ddlSendTo.SelectedValue
        _objDataDetail.SendingReason = _SendingReasons


        _RetVal = _objDataDetail.UpdateMasterRecordViewed()

        Return _RetVal
    End Function

    'Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
    '    fillData()
    'End Sub

    Private Sub fillData()
        Dim _myTable As DataTable
        Try
            rfvTransactionID.Enabled = True
            Page.Validate()
            If Page.IsValid = True Then

                '_myTable = _cls.QueryTable("select r.Source_Ref_No,r.external_ref_No1,r.external_ref_No2 ,convert(varchar,r.Issue_Date,103) 'Issue_Date' ,r.Document_ID,r.Issue_Type,r.Issue_ID,r.Warehouse_ID,r.Service_ID,r.Purpose_ID,r.PH_Link_Detail_ID,(SEPM1.First_Name + ' ' + ISNULL(NULLIF(SEPM1.Middle_Name, '') + ' ', '') + '' + SEPM1.Last_Name) 'Make_Name',r.Make_ID,convert(varchar,r.Make_Date,103) Make_Date,r.Sending_Reason,(SEPM2.First_Name + ' ' + ISNULL(NULLIF(SEPM2.Middle_Name, '') + ' ', '') + '' + SEPM2.Last_Name) 'Received_Name',r.Received_By,convert(varchar,r.Received_Date,103) Received_Date,(SEPM3.First_Name + ' ' + ISNULL(NULLIF(SEPM3.Middle_Name, '') + ' ', '') + '' + SEPM3.Last_Name) 'Checked_Name',r.Checked_By,convert(varchar,r.Checked_Date,103) Checked_Date,r.Sent_To from Issue_master r Left Outer Join mastersetup.dbo.setup_employee_personal_master SEPM1 On SEPM1.User_ID=r.Make_ID Left Outer Join mastersetup.dbo.setup_employee_personal_master SEPM2 On SEPM2.User_ID=r.Received_By Left Outer Join mastersetup.dbo.setup_employee_personal_master SEPM3 On SEPM3.User_ID=r.Checked_By where r.Transaction_id='" & txtTransactionID.Text & "'")

                _myTable = CType(_objDataDetail.GetIssueMasterData(Me.txtTransactionID.Text.Trim), DataSet).Tables(0)

                If _myTable.Rows.Count > 0 Then

                    ddlDocumentID.SelectedValue = IIf(_myTable.Rows(0).IsNull("document_ID"), 1, _myTable.Rows(0)("document_ID"))
                    txtIssueDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Issue_Date"))
                    hdnIssueDate.Value = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Issue_Date"))
                    If Not IsDBNull(_myTable.Rows(0)("Billing_Date")) And Not _myTable.Rows(0)("Billing_Date") Is Nothing Then
                        Me.txtBillingDate.Text = Format(_myTable.Rows(0)("Billing_Date"), "dd/MM/yyyy")
                    End If

                    If _myTable.Rows(0)("Make_ID") <> "" Then
                        txtPreparedBy.Text = IIf(_myTable.Rows(0).IsNull("Make_Name"), _myTable.Rows(0)("Make_ID"), _myTable.Rows(0)("Make_Name"))
                        txtPreparedBy.ToolTip = _myTable.Rows(0)("Make_ID").ToString.ToLower()
                        txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Make_Date"))
                    End If

                    If _myTable.Rows(0)("Received_By") <> "" Then
                        txtReceivedBy.Text = IIf(_myTable.Rows(0).IsNull("Received_Name"), _myTable.Rows(0)("Received_By"), _myTable.Rows(0)("Received_Name"))
                        txtReceivedBy.ToolTip = _myTable.Rows(0)("Received_By").ToString.ToLower()
                        txtReceivedDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Received_Date"))
                        chkReceivedByApproved.Checked = True
                    End If

                    If _myTable.Rows(0)("Checked_By") <> "" Then
                        txtCheckedBy.Text = IIf(_myTable.Rows(0).IsNull("Checked_Name"), _myTable.Rows(0)("Checked_By"), _myTable.Rows(0)("Checked_Name"))
                        txtCheckedBy.ToolTip = _myTable.Rows(0)("Checked_By").ToString.ToLower()
                        txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Checked_Date"))
                        chkCheckedByApproved.Checked = True
                        dgIssueDetail.Columns(0).Visible = False
                        dgIssueDetail.Columns(1).Visible = False
                    End If

                    If _myTable.Rows(0)("Approved2_By") <> "" Then
                        txtApprove2By.Text = IIf(_myTable.Rows(0).IsNull("Approved2_Name"), _myTable.Rows(0)("Approved2_By"), _myTable.Rows(0)("Approved2_Name"))
                        txtApprove2By.ToolTip = _myTable.Rows(0)("Approved2_By").ToString.ToLower()
                        txtApprove2Date.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Approved2_Date"))
                        chkApprove2ByApproved.Checked = True
                    End If

                    txtSendingReason.Text = IIf(_myTable.Rows(0).IsNull("Sending_Reason"), "", _myTable.Rows(0)("Sending_Reason"))
                    ddlWarehouseID.SelectedValue = IIf(_myTable.Rows(0).IsNull("warehouse_id"), "", _myTable.Rows(0)("warehouse_id"))
                    txtReceiptRef.Text = IIf(_myTable.Rows(0).IsNull("Source_Ref_No"), "", _myTable.Rows(0)("Source_Ref_No"))
                    txtMRRRef.Text = IIf(_myTable.Rows(0).IsNull("External_Ref_No1"), 0, _myTable.Rows(0)("External_Ref_No1"))
                    txtPHFRef.Text = IIf(_myTable.Rows(0).IsNull("External_Ref_No2"), 0, _myTable.Rows(0)("External_Ref_No2"))
                    txtJobCode.Text = IIf(_myTable.Rows(0).IsNull("Job_Code"), "", _myTable.Rows(0)("Job_Code"))
                    txtProjectionCode.Text = IIf(_myTable.Rows(0).IsNull("Projection_Code"), "", _myTable.Rows(0)("Projection_Code"))
                    ddlIssueTypeID.SelectedValue = IIf(_myTable.Rows(0).IsNull("Issue_Type"), "C", _myTable.Rows(0)("Issue_Type"))
                    Me.txtServiceID.Text = IIf(_myTable.Rows(0).IsNull("Name"), 1, _myTable.Rows(0)("Name"))
                    Me.hdnServiceCode.Value = IIf(_myTable.Rows(0).IsNull("Service_ID"), 1, _myTable.Rows(0)("Service_ID"))

                    ddlPurposeID.SelectedValue = IIf(_myTable.Rows(0).IsNull("Purpose_ID"), 1, _myTable.Rows(0)("Purpose_ID"))
                    ViewState("SentTo") = IIf(_myTable.Rows(0).IsNull("Sent_To"), "", _myTable.Rows(0)("Sent_To"))
                    Me.txtPHLinkDetailID.Text = IIf(_myTable.Rows(0).IsNull("PH_Link_Detail_ID"), 0, _myTable.Rows(0)("PH_Link_Detail_ID"))
                    ddlSendTo.Items.Insert(0, New ListItem(txtPreparedBy.Text, _myTable.Rows(0)("Make_ID")))

                    'If ddlMRRRef.SelectedValue = "" Then
                    '    ' it's required when external ref no not exist in DDLMRRREF 
                    '    ddlMRRRef.Items.Add(_myDs.Tables(0).Rows(0)("External_Ref_No1"))
                    '    ddlMRRRef.SelectedValue = _myDs.Tables(0).Rows(0)("External_Ref_No1")
                    'End If

                    'If ddlPHFRef.SelectedValue = 0 Then
                    '    ' it's required when external ref no not exist in DDLphfREF 
                    '    ddlPHFRef.Items.Add(_myDs.Tables(0).Rows(0)("External_Ref_No2"))
                    '    ddlPHFRef.SelectedValue = _myDs.Tables(0).Rows(0)("External_Ref_No2")
                    'End If

                    'If ddlReceiptRef.SelectedValue = "" Then
                    '    ' it's required when SOURCE ref no not exist in ddlReceiptRef 
                    '    ddlReceiptRef.Items.Add(_myDs.Tables(0).Rows(0)("Source_Ref_No"))
                    '    ddlReceiptRef.SelectedValue = _myDs.Tables(0).Rows(0)("Source_Ref_No")
                    'End If

                    Dim _myIssueID As Integer ' used due to _myDs value changed
                    _myIssueID = IIf(_myTable.Rows(0).IsNull("Issue_ID"), "", _myTable.Rows(0)("Issue_ID"))

                    fillddlIssueID(ddlIssueTypeID.SelectedValue, _myIssueID)
                    ddlIssueID.SelectedValue = _myIssueID

                    If txtMRRRef.Text.Trim = "0" Then
                        Me.ddlIssueTypeID.Enabled = True
                        Me.ddlIssueID.Enabled = True
                        Me.txtPHFRef.ReadOnly = False
                        Me.txtPHLinkDetailID.ReadOnly = False
                        Me.txtServiceID.ReadOnly = False
                        ddlPurposeID.Enabled = True
                    Else
                        Me.ddlIssueTypeID.Enabled = False
                        Me.ddlIssueID.Enabled = False
                        Me.txtPHFRef.ReadOnly = True
                        Me.txtPHLinkDetailID.ReadOnly = True
                        Me.txtServiceID.ReadOnly = True
                        ddlPurposeID.Enabled = False
                    End If

                    DocumentIDChanged()
                    ViewState("RecFound") = "1"
                    If txtPHFRef.Text.Trim <> "0" And txtPHFRef.Text.Trim <> String.Empty Then
                        Me.trPHF.Visible = True
                    Else
                        Me.trPHF.Visible = False
                    End If

                    If Me.txtMRRRef.Text.Trim.Length > 0 And Me.txtMRRRef.Text <> "0" Then
                        FillMRR()
                    End If

                    fillDGIssueDetail()
                    fillIssueFinancialSummary()
                Else
                    'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('The record does not exist!')", True)
                    Alert.Show("The record does not exist!")
                    'Response.Write("<Script Language=JavaScript>alert('The record does not exist!')</Script>")
                End If
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    'Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
    '    txtClear()
    'End Sub

    Private Sub ddlIssueTypeID_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlIssueTypeID.SelectedIndexChanged
        fillddlIssueID(ddlIssueTypeID.SelectedValue, "")
        Session(Me.txtTransactionID.Text & "DTSite") = Nothing
        'IssueIDChanged()
    End Sub

    Private Sub dgIssueDetail_ItemCommand(ByVal source As System.Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgIssueDetail.ItemCommand
        Dim _RetVal, _ReturnValue() As String
        Dim ddlType, ddlNature, ddlItemNature, ddlStatus, ddlFromSite, ddlToSite As DropDownList
        Dim txtSerialNo, txtQuantity, txtItem, txtCost, txtDescription As TextBox
        Dim hdnItem As HiddenField
        Dim rfvItem, rfvQuantity, rfvFromSite As RequiredFieldValidator
        Dim _issQuantity, _MRRQuantity As Double
        Dim _insert As Boolean = False
        Dim _myTable As DataTable
        _issQuantity = 0

        Dim IssueDate As Date = DateTime.ParseExact(Me.txtIssueDate.Text.Trim, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
        '_myCnn = New SQLConnection(System.Configuration.ConfigurationManager.("SQLConnectionStringInventory"))
        'IsItemValid
        Try
            Select Case e.CommandName
                Case "Insert"
                    'Read in the values of the TextBoxes
                    txtItem = e.Item.FindControl("txtitem")
                    hdnItem = e.Item.FindControl("hdnItemCode")
                    ddlNature = e.Item.FindControl("Add_Nature")
                    ddlItemNature = e.Item.FindControl("Add_Item_Nature")
                    ddlStatus = e.Item.FindControl("Add_Status")
                    ddlFromSite = e.Item.FindControl("Add_FromSite")
                    ddlToSite = e.Item.FindControl("Add_ToSite")
                    txtCost = e.Item.FindControl("Add_UnitPrice")
                    txtSerialNo = e.Item.FindControl("Add_SerialNo")
                    txtQuantity = e.Item.FindControl("Add_Quantity")
                    ddlType = e.Item.FindControl("Add_Type")
                    txtDescription = e.Item.FindControl("Add_Description")

                    rfvItem = e.Item.FindControl("rfvItemAdd")
                    rfvItem.Enabled = True
                    rfvQuantity = e.Item.FindControl("rfvQuantity")
                    rfvQuantity.Enabled = True
                    rfvFromSite = e.Item.FindControl("rfvFromSite")
                    rfvFromSite.Enabled = True
                    'revQuantity = e.Item.FindControl("revQuantity")
                    'revQuantity.Enabled = True

                    Page.Validate()
                    If Page.IsValid = True Then

                        '' Temporary comment
                        ''If IsItemValid(hdnItem.Value) = False Then
                        ''    Me.lblerror.Text = "The item does not exist in the inventory!"
                        ''    Exit Sub
                        ''End If

                        ''If CInt(txtQuantity.Text.Trim) > 0 Then
                        ''    _issQuantity = txtQuantity.Text
                        ''    lblerror.Text = ""
                        ''Else
                        ''    lblerror.Text = "Quantity must be greater than 0!"
                        ''    Exit Sub
                        ''End If

                        ''If Me.ddlIssueID.SelectedValue = "" Then
                        ''    lblerror.Text = "Issue ID is required!"
                        ''    Exit Sub
                        ''End If
                        '' Temporary comment above

                        ''if MRR and Previous Issue notes will be checked in all documents except 5=Testing, becuase MRR is not required in Testing case. If document is Testing and MRR No is entered then it will check otherwise not.
                        'If (Me.ddlDocumentID.SelectedValue <> "5" And Me.ddlDocumentID.SelectedValue <> "7") Or ((Me.ddlDocumentID.SelectedValue = "5" Or Me.ddlDocumentID.SelectedValue = "7") And Me.txtMRRRef.Text.Trim <> "0") Then

                        If Me.txtMRRRef.Text.Trim <> "0" Then
                            ' to get Sum(Quantity) of the item in MRR
                            '_myTable = _objDataDetail.SelectMRRRecord(Me.txtMRRRef.Text.Trim, ddlItem.SelectedValue, ddlNature.SelectedValue, ddlFromSite.SelectedValue, ddlToSite.SelectedValue)
                            _myTable = _objDataDetail.SelectMRRRecord(Me.txtMRRRef.Text.Trim, hdnItem.Value, ddlNature.SelectedValue, ddlFromSite.SelectedValue, ddlToSite.SelectedValue)
                            If _myTable.Rows.Count = 0 Or (_myTable.Rows.Count > 0 And _myTable.Rows(0).IsNull(0)) Then
                                Me.lblerror.Text = "Error: The item with selected Nature, Site and Link, is not found in the MRR!"
                                Exit Sub
                            Else
                                _MRRQuantity = CType(_myTable.Rows(0)(0), Double)
                            End If
                            ' to get Sum(Quantity) of the item issued in previous Issue Notes of same MRR
                            _myTable = _objDataDetail.SelectIssueHistoryRecord(Me.txtMRRRef.Text.Trim, hdnItem.Value, ddlNature.SelectedValue, ddlFromSite.SelectedValue, ddlToSite.SelectedValue, 0)

                            If _myTable.Rows.Count > 0 Then
                                _issQuantity = _issQuantity + IIf(_myTable.Rows(0).IsNull(0), 0, _myTable.Rows(0)(0))
                            End If

                            If _issQuantity > _MRRQuantity Then
                                Me.lblerror.Text = "Error: The item's quantity is already issued out in earlier transactions or exceeds the limit of the MRR's quantity!"
                                Exit Sub
                            End If
                        End If

                        If txtCost.Text.Trim = "0" Or txtCost.Text.Trim = "0.00" Or txtCost.Text.Trim = String.Empty Then
                            txtCost.Text = Math.Round(_objDataDetail.SelectAvgPrice(GetMDYDate(Me.txtIssueDate.Text), hdnItem.Value, Me.ddlWarehouseID.SelectedValue, DateTime.Now), 2, MidpointRounding.AwayFromZero)
                        End If

                        Dim rst As Result = _objDataDetail.ValidateIssue(Me.txtTransactionID.Text.Trim, hdnItem.Value, txtSerialNo.Text.Trim, ddlItemNature.SelectedValue, ddlStatus.SelectedValue, CType(txtQuantity.Text.Trim, Double), ddlWarehouseID.SelectedValue, IssueDate)
                        If rst.IsSuccessful = False Then
                            Me.lblerror.Text = rst.Message
                            Exit Sub
                        End If

                        _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim.ToUpper
                        _objDataDetail.ItemID = hdnItem.Value
                        _objDataDetail.SerialNo = txtSerialNo.Text.Trim
                        _objDataDetail.Quantity = CDbl(txtQuantity.Text.Trim)
                        _objDataDetail.FromSiteID = ddlFromSite.SelectedValue
                        _objDataDetail.ToSiteID = ddlToSite.SelectedValue
                        _objDataDetail.NatureID = ddlNature.SelectedValue
                        _objDataDetail.ItemNatureID = ddlItemNature.SelectedValue
                        _objDataDetail.Status = ddlStatus.SelectedValue
                        _objDataDetail.ItemType = ddlType.SelectedValue
                        _objDataDetail.UnitPrice = CDbl(txtCost.Text.Trim)
                        _objDataDetail.Description = txtDescription.Text.Trim

                        _RetVal = _objDataDetail.InsertDetailRecord()

                        _ReturnValue = _RetVal.Split(";")
                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                            Exit Sub
                        Else
                            Me.lblerror.Text = ""
                            Me.dgIssueDetail.EditItemIndex = -1
                            fillDGIssueDetail() 'BindData()
                            fillIssueFinancialSummary()
                            Me.lvIssueTemplate.EditIndex = -1
                            FillMRR()
                        End If
                    End If

                Case "Cancel"
                    Me.lblerror.Text = ""
                    'dgIssueDetail.ShowFooter = True
                    dgIssueDetail.EditItemIndex = -1
                    fillDGIssueDetail()

                Case "Edit"
                    ViewState("ItemUniqueID") = CType(dgIssueDetail.DataKeys(e.Item.ItemIndex), String)
                    'dgIssueDetail.ShowFooter = False
                    dgIssueDetail.EditItemIndex = e.Item.ItemIndex
                    fillDGIssueDetail()

                Case "Update"
                    ddlNature = e.Item.FindControl("Edit_Nature")
                    ddlItemNature = e.Item.FindControl("Edit_Item_Nature")

                    ddlType = e.Item.FindControl("Edit_Type")
                    txtDescription = e.Item.FindControl("Edit_Description")

                    _objDataDetail.ID = CType(ViewState("ItemUniqueID"), Long)
                    _objDataDetail.NatureID = ddlNature.SelectedValue
                    _objDataDetail.ItemNatureID = ddlItemNature.SelectedValue
                    _objDataDetail.ItemType = ddlType.SelectedValue
                    _objDataDetail.Description = txtDescription.Text
                    _RetVal = _objDataDetail.UpdateDetailRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                        Exit Sub
                    Else
                        Me.lblerror.Text = ""
                        'dgIssueDetail.ShowFooter = True
                        dgIssueDetail.EditItemIndex = -1
                        fillDGIssueDetail()
                    End If

                Case "Delete"
                    ViewState("ItemUniqueID") = CType(dgIssueDetail.DataKeys(e.Item.ItemIndex), String)
                    _objDataDetail.ID = CType(ViewState("ItemUniqueID"), Long)
                    _RetVal = _objDataDetail.DeleteDetailRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                    Else
                        Me.lblerror.Text = ""

                        'ClientScript.RegisterStartupScript(Me.GetType, "alert6", "alert('The record has been deleted!')", True)
                        Alert.Show("The record has been deleted!")
                    End If

                    'Me.dgIssueDetail.ShowFooter = True
                    Me.dgIssueDetail.EditItemIndex = -1
                    Me.fillDGIssueDetail()
                    fillIssueFinancialSummary()
                    Me.lvIssueTemplate.EditIndex = -1
                    FillMRR()
            End Select

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally
            '_myCnn.Close()
            '_myCnn.Dispose()
        End Try
    End Sub

    Private Sub txtMRRRef_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMRRRef.TextChanged
        fillddlIssueType()
        MRRRefChanged()

    End Sub

    Private Sub MRRRefChanged()
        Dim _dt As DataTable

        lblerror.Text = ""
        ddlIssueID.Items.Clear()
        ddlIssueTypeID.Enabled = False
        ddlIssueID.Enabled = False

        txtPHFRef.Text = ""
        Me.txtPHFRef.ReadOnly = True
        Me.txtPHLinkDetailID.ReadOnly = True
        Me.ddlPurposeID.Enabled = False
        Me.txtServiceID.ReadOnly = True
        Session(Me.txtTransactionID.Text & "DTSite") = Nothing
        Session(Me.txtTransactionID.Text & "DTFromSite") = Nothing
        Session(Me.txtTransactionID.Text & "DTToSite") = Nothing

        Session("MRRID") = txtMRRRef.Text.Trim

        If txtMRRRef.Text.Trim = "0" Then ' Select or Not Applicable'
            'If Me.ddlDocumentID.SelectedValue <> 5 And Me.ddlDocumentID.SelectedValue <> 7 Then
            '    Me.lblerror.Text = "MRR Ref. is required in case of non Testing Issue and Purchase Return!"
            '    Exit Sub
            'End If

            'If ddlDocumentID.SelectedValue = 7 And txtMRRRef.Text.Trim = "0" Then
            '    'Me.ddlIssueTypeID.Items.RemoveAt(0)
            '    'Me.ddlIssueTypeID.Items.RemoveAt(2)
            '    ddlIssueTypeID.Enabled = True
            'End If
            ddlIssueTypeID.Enabled = True
            ddlIssueID.Enabled = True
            ddlIssueTypeID.SelectedValue = "D"

            fillddlIssueID(ddlIssueTypeID.SelectedValue, "")
            Me.ddlIssueID.Enabled = True
            Me.txtPHFRef.ReadOnly = False
            Me.txtPHLinkDetailID.ReadOnly = False
            Me.ddlPurposeID.Enabled = True
            Me.txtServiceID.ReadOnly = False

        ElseIf txtMRRRef.Text.Trim.Length > 0 Then
            _dt = _objDataDetail.GetMRRData(Me.txtMRRRef.Text.Trim).Tables(0)

            If _dt.Rows.Count > 0 Then
                Session("Items") = Nothing
                ViewState("From_Site_ID") = Nothing
                ViewState("To_Site_ID") = Nothing

                'If _dt.Rows(0)("Purpose_ID") <> 5 And _dt.Rows(0)("Purpose_ID") <> 3 And ((_dt.Rows(0).IsNull("Approved_by") Or _dt.Rows(0)("Approved_by") = "") Or (_dt.Rows(0).IsNull("Received_by") Or _dt.Rows(0)("Received_by") = "")) Then
                '    lblerror.Text = "The entered MRR ID must be active, Approved and Received by Inventory!"
                '    Exit Sub

                'ElseIf _dt.Rows(0)("Purpose_ID") = 3 And (_dt.Rows(0).IsNull("Verified_by") Or _dt.Rows(0)("Verified_by") = "") Then
                '    lblerror.Text = "The entered MRR ID must be active and Verified by Inventory in case of Trouble Shooting!"
                '    Exit Sub
                'End If

                If Not _dt.Rows(0).IsNull("External_Ref_No1") And _dt.Rows(0)("External_Ref_No1") <> "0" Then
                    'External_Ref_No1 is PHF ID
                    If (_dt.Rows(0).IsNull("Received_by") Or _dt.Rows(0)("Received_by") = "") Then
                        lblerror.Text = "The entered MRR ID must be active, and Received by Inventory!"
                        Exit Sub
                    End If

                ElseIf _dt.Rows(0)("External_Ref_No1") = "0" Then
                    If ((_dt.Rows(0).IsNull("Approved_by") Or _dt.Rows(0)("Approved_by") = "") Or (_dt.Rows(0).IsNull("Received_by") Or _dt.Rows(0)("Received_by") = "")) Then
                        lblerror.Text = "The entered MRR ID must be active, Approved and Received by Inventory!"
                        Exit Sub
                    End If
                End If

                ddlIssueTypeID.SelectedValue = _dt.Rows(0)("Required_For_Type")
                fillddlIssueID(ddlIssueTypeID.SelectedValue, _dt.Rows(0)("Required_For_ID"))
                IssueIDChanged()
                txtPHFRef.Text = IIf(_dt.Rows(0).IsNull("External_Ref_No1"), 0, _dt.Rows(0)("External_Ref_No1"))
                ddlPurposeID.SelectedValue = _dt.Rows(0)("Purpose_ID")
                Me.txtServiceID.Text = _dt.Rows(0)("Service_Name")
                Me.hdnServiceCode.Value = _dt.Rows(0)("Service_ID")

                Me.txtPHLinkDetailID.Text = IIf(_dt.Rows(0).IsNull("PH_Link_Detail_ID"), 0, _dt.Rows(0)("PH_Link_Detail_ID"))
                'Me.ddlIssueID.Items.Add(New ListItem("test", "1"))
                'Exit Sub
                Me.txtJobCode.Text = IIf(_dt.Rows(0).IsNull("Job_Code"), 0, _dt.Rows(0)("Job_Code"))
                Me.txtProjectionCode.Text = IIf(_dt.Rows(0).IsNull("Projection_Code"), 0, _dt.Rows(0)("Projection_Code"))

                If txtPHFRef.Text.Trim <> "0" And txtPHFRef.Text.Trim <> String.Empty Then
                    Me.trPHF.Visible = True
                Else
                    Me.trPHF.Visible = False
                End If
            Else
                lblerror.Text = "The MRR ID is invalid or cancelled!"
                Exit Sub
            End If
        End If
    End Sub

    Private Sub ddlDocumentID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDocumentID.SelectedIndexChanged
        fillddlIssueType()
        DocumentIDChanged()
    End Sub

    Private Sub DocumentIDChanged()
        Session("DSNature") = Nothing
        Session("ItemNature") = Nothing

    End Sub

    'Private Sub btnBack_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBack.Click
    '    ' Response.Write("<Script Language=JavaScript>window.location.href ='javascript:history.go(-1)' </Script>")
    '    '   Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "click", "window.location.href ='javascript:history.go(-1)'", True)
    'End Sub

    Private Sub ddlIssueID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlIssueID.SelectedIndexChanged
        IssueIDChanged()
    End Sub

    Private Sub IssueIDChanged()
        If ViewState("RecFound") = "1" Then
            Session(Me.txtTransactionID.Text & "DTSite") = Nothing
            fillDGIssueDetail()
        End If
    End Sub

    Private Sub lbtnPHFRef_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbtnPHFRef.Click

        If Me.txtPHFRef.Text.Trim.Length > 11 Then 'if new PHF
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString, "window.open('../../PMS/Transactions/ProjectHandover.aspx?OperationMode=Edit&PHTransactionID=" & Me.txtPHFRef.Text & "&UserID=" & User.Identity.Name & "')", True)
            'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel20, Me.GetType(), "click", "window.open('ProjectHandover.aspx?OperationMode=Edit&ProjectHandoverID=" & ViewState("PHID") & "')", True)
        Else ' if Old PHF
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString, "window.open('https://" & Request.Url.Host & "/phforminprocess.jsp?PHFRef=" & txtPHFRef.Text & "')", True)
        End If
    End Sub

    Private Sub lbtnPHLinkDetailID_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbtnPHLinkDetailID.Click

        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString, "window.open('../../PMS/Transactions/ProjectHandoverLinkDetail.aspx?OperationMode=Edit&PHLinkDetailID=" & Me.txtPHLinkDetailID.Text & "&PHTransactionID=" & Me.txtPHFRef.Text & "&UserID=" & User.Identity.Name & "')", True)
        'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel454, Me.GetType(), "click1", "window.open('ProjectHandoverLinkDetail.aspx?OperationMode=Edit&PHLinkDetailID=" & Me.ddlLinkDetailID.SelectedValue & "&PHTransactionID=" & Me.txtPHTransactionID.Text & "')", True)
    End Sub

    Private Sub lbtnReceiptRef_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbtnReceiptRef.Click

        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString, "window.open('receipt.aspx?TransactionID=" & txtReceiptRef.Text & "&FormID=0')", True)
    End Sub

    Private Sub lbtnMRRRef_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbtnMRRRef.Click

        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString, "window.open('mrr.aspx?TransactionID=" & txtMRRRef.Text.Trim & "')", True)
    End Sub

    Protected Sub lvIssueTemplate_ItemCanceling(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCancelEventArgs) Handles lvIssueTemplate.ItemCanceling
        Me.lvIssueTemplate.EditIndex = -1
        FillMRR()
    End Sub

    Protected Sub lvIssueTemplate_ItemCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCommandEventArgs) Handles lvIssueTemplate.ItemCommand
        Select Case e.CommandName
            Case "Update"
                UpdateIssueDetail(e.CommandArgument, e.Item)
                Exit Select
        End Select
    End Sub

    Sub UpdateIssueDetail(ByVal Item_ID As String, ByVal editItem As ListViewItem)
        Dim _RetVal, _ReturnValue() As String
        Dim hdnFromSiteID, hdnToSiteID As HiddenField
        Dim gvSerials As GridView
        Dim ddlStatus, ddlNature, ddlItemType As DropDownList
        Dim lblQuantityRequired, lblCurrentBalanceQuantity As Label
        Dim txtIssueQuantity, txtUnitPrice As TextBox
        ddlStatus = CType(editItem.FindControl("ddlStatus"), DropDownList)
        ddlItemType = CType(editItem.FindControl("ddlType"), DropDownList)
        ddlNature = CType(editItem.FindControl("ddlNature"), DropDownList)
        hdnFromSiteID = CType(editItem.FindControl("hdnFromSiteID"), HiddenField)
        hdnToSiteID = CType(editItem.FindControl("hdnToSiteID"), HiddenField)
        gvSerials = CType(editItem.FindControl("gvSerials"), GridView)
        txtIssueQuantity = CType(editItem.FindControl("txtIssueQuantity"), TextBox)
        txtUnitPrice = CType(editItem.FindControl("txtUnitPrice"), TextBox)
        lblQuantityRequired = CType(editItem.FindControl("lblQuantityRequired"), Label)
        lblCurrentBalanceQuantity = CType(editItem.FindControl("lblCurrentBalanceQuantity"), Label)
        Dim lblSerial As Label
        Dim chkSerial As CheckBox

        If gvSerials.Rows.Count > 0 Then
            'If gvSerials.Columns(0).Visible = False Then
            If gvSerials.Visible = False Then
                If CDbl(txtIssueQuantity.Text.Trim) > CDbl(lblQuantityRequired.Text.Trim) Then
                    lblerror.Text = "Issue quantity must be less than or equal to the required quantity!"
                    Exit Sub
                End If

                If CDbl(txtIssueQuantity.Text.Trim) > CDbl(lblCurrentBalanceQuantity.Text.Trim) Then
                    lblerror.Text = "Issue quantity must be less than or equal to the available quantity!"
                    Exit Sub
                End If
                'Item Without Serial
                'ddlItemType = CType(gvSerials.Rows(0).FindControl("ddlType"), DropDownList)
                _objDataDetail = New Issue_Detail
                _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim.ToUpper
                _objDataDetail.ItemID = Item_ID
                _objDataDetail.SerialNo = ""
                _objDataDetail.Quantity = CDbl(txtIssueQuantity.Text.Trim)
                _objDataDetail.FromSiteID = hdnFromSiteID.Value
                _objDataDetail.ToSiteID = hdnToSiteID.Value
                _objDataDetail.NatureID = ddlNature.SelectedValue
                _objDataDetail.Status = ddlStatus.SelectedValue
                _objDataDetail.ItemType = ddlItemType.SelectedValue
                _objDataDetail.UnitPrice = CDbl(txtUnitPrice.Text.Trim)
                _objDataDetail.Description = ""
                _RetVal = _objDataDetail.InsertDetailRecord()
                _ReturnValue = _RetVal.Split(";")

                If _ReturnValue(0) = "0" Then
                    lblerror.Text = _ReturnValue(1)
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                    Me.dgIssueDetail.EditItemIndex = -1
                    fillDGIssueDetail() 'BindData()
                    fillIssueFinancialSummary()
                End If
            Else
                Me.lblerror.Text = ""

                For Each gvr As GridViewRow In gvSerials.Rows
                    chkSerial = CType(gvr.Cells(0).FindControl("chkSerial"), CheckBox)
                    lblSerial = CType(gvr.Cells(1).FindControl("lblSerialNo"), Label)
                    If Not chkSerial Is Nothing Then
                        If chkSerial.Checked Then
                            'ddlItemType = CType(gvr.FindControl("ddlType"), DropDownList)
                            _objDataDetail = New Issue_Detail
                            _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim.ToUpper
                            _objDataDetail.ItemID = Item_ID
                            _objDataDetail.SerialNo = lblSerial.Text
                            _objDataDetail.Quantity = 1
                            _objDataDetail.FromSiteID = hdnFromSiteID.Value
                            _objDataDetail.ToSiteID = hdnToSiteID.Value
                            _objDataDetail.NatureID = ddlNature.SelectedValue
                            _objDataDetail.Status = ddlStatus.SelectedValue
                            _objDataDetail.ItemType = ddlItemType.SelectedValue
                            _objDataDetail.UnitPrice = CDbl(txtUnitPrice.Text.Trim)
                            _objDataDetail.Description = ""
                            _RetVal = _objDataDetail.InsertDetailRecord()
                            _ReturnValue = _RetVal.Split(";")
                            If _ReturnValue(0) = "0" Then
                                lblerror.Text = _ReturnValue(1)
                                Exit For
                            End If
                        End If
                    End If
                Next
                Me.dgIssueDetail.EditItemIndex = -1
                fillDGIssueDetail() 'BindData()
                fillIssueFinancialSummary()


            End If
        End If
        Me.lvIssueTemplate.EditIndex = -1
        FillMRR()
        TabIssue.ActiveTabIndex = tabIssueDetail.TabIndex

    End Sub

    Protected Sub lvIssueTemplate_ItemEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewEditEventArgs) Handles lvIssueTemplate.ItemEditing
        Me.lvIssueTemplate.EditIndex = e.NewEditIndex
        FillMRR()
    End Sub

    Protected Sub lvIssueTemplate_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewUpdateEventArgs) Handles lvIssueTemplate.ItemUpdating
        e.Cancel = True
    End Sub

    Protected Sub lvIssueTemplate_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles lvIssueTemplate.DataBound
        If Me.lvIssueTemplate.EditIndex > -1 Then
            Dim lvitem As ListViewItem = Me.lvIssueTemplate.EditItem
            Dim lblBalanceQuantity, lblItemID, lblQuantityRequired, lblMRRQuantity As Label
            Dim txtUnitPrice As TextBox
            Dim ddlStatus, ddlNature As DropDownList
            Dim ddlType As DropDownList
            Dim gvSerial As GridView
            Dim txtIssueQuantity As TextBox
            Dim btnUpdateButton As Button
            lblBalanceQuantity = CType(lvitem.FindControl("lblCurrentBalanceQuantity"), Label)
            lblQuantityRequired = CType(lvitem.FindControl("lblQuantityRequired"), Label)
            lblMRRQuantity = CType(lvitem.FindControl("lblMRRQuantity"), Label)
            lblItemID = CType(lvitem.FindControl("lblItemID"), Label)
            ddlStatus = CType(lvitem.FindControl("ddlStatus"), DropDownList)
            ddlNature = CType(lvitem.FindControl("ddlNature"), DropDownList)
            ddlType = CType(lvitem.FindControl("ddlType"), DropDownList)
            gvSerial = CType(lvitem.FindControl("gvSerials"), GridView)
            txtIssueQuantity = CType(lvitem.FindControl("txtIssueQuantity"), TextBox)
            txtUnitPrice = CType(lvitem.FindControl("txtUnitPrice"), TextBox)
            btnUpdateButton = CType(lvitem.FindControl("UpdateButton"), Button)
            ' Dim Original_IssueDate As Date = DateTime.ParseExact(Me.hdnIssueDate.Value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
            Dim dt, dtQuantity As DataTable

            Dim rst As Result = _objDataDetail.IssueTemplateDetail(CType(Me.ddlDocumentID.SelectedValue, Int64), CType(ddlNature.SelectedValue, Int64), Me.txtMRRRef.Text.Trim, ddlWarehouseID.SelectedValue, ddlStatus.SelectedValue, lblItemID.Text, Nothing, Me.txtTransactionID.Text.Trim)
            If rst.IsSuccessful = False Then
                Me.lblerror.Text = rst.Message
                Exit Sub
            Else
                Me.lblerror.Text = ""
                dt = rst.ResultSet.Tables(0)
                Dim dv As DataView

                If dt.Rows.Count > 0 Then
                    lblBalanceQuantity.Text = String.Format("{0:0.##}", IIf(dt.Rows(0).IsNull("Quantity_In_Stock"), "0", dt.Rows(0)("Quantity_In_Stock")))

                    dv = dt.DefaultView
                    dv.RowFilter = "(Serial_No<>'' and Current_Balance_ID IS NOT NULL) OR (Serial_No='' and Current_Balance_ID IS NULL)"
                    gvSerial.DataSource = dv
                    gvSerial.DataBind()
                    If dt.Rows.Count = 1 And dt.Rows(0)("Serial_No") = "" Then
                        txtIssueQuantity.ReadOnly = False
                        'gvSerial.Columns(0).Visible = False
                        'gvSerial.Columns(1).Visible = False
                        gvSerial.Visible = False
                    Else
                        gvSerial.Visible = True
                        txtIssueQuantity.ReadOnly = True
                        'gvSerial.Columns(0).Visible = True
                        'gvSerial.Columns(1).Visible = True
                    End If

                    dtQuantity = rst.ResultSet.Tables(1)
                    If dtQuantity.Rows(0)(0) > 0 Then
                        lblQuantityRequired.Text = String.Format("{0:0.##}", CDbl(lblMRRQuantity.Text.Trim) - CDbl(dtQuantity.Rows(0)(0)))
                    End If

                    txtUnitPrice.Enabled = True
                    txtUnitPrice.Text = String.Format("{0:F2}", Math.Round(_objDataDetail.SelectAvgPrice(GetMDYDate(Me.txtIssueDate.Text), lblItemID.Text.Trim, Me.ddlWarehouseID.SelectedValue, DateTime.Now), 2, MidpointRounding.AwayFromZero))
                Else
                    lblBalanceQuantity.Text = "0"
                    txtIssueQuantity.ReadOnly = True
                    gvSerial.DataBind()
                End If

                If CInt(lblBalanceQuantity.Text) = 0 Or CInt(lblQuantityRequired.Text) = 0 Then
                    txtIssueQuantity.ReadOnly = True
                    If CInt(lblBalanceQuantity.Text) = 0 Then
                        gvSerial.DataSource = Nothing
                        gvSerial.DataBind()
                    End If
                    btnUpdateButton.Visible = False
                    Exit Sub
                Else
                    btnUpdateButton.Visible = True
                End If

            End If
        End If
    End Sub

    Protected Sub ddlStatus_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim parent As Control = CType(sender, DropDownList).NamingContainer
        Dim lblBalanceQuantity, lblItemID, lblQuantityRequired, lblMRRQuantity As Label
        Dim ddlStatus, ddlNature As DropDownList
        Dim gvSerial As GridView
        Dim txtIssueQuantity As TextBox
        'Dim txtUnitPrice As TextBox
        Dim btnUpdateButton As Button
        lblBalanceQuantity = CType(parent.FindControl("lblCurrentBalanceQuantity"), Label)
        lblMRRQuantity = CType(parent.FindControl("lblMRRQuantity"), Label)
        lblQuantityRequired = CType(parent.FindControl("lblQuantityRequired"), Label)
        lblItemID = CType(parent.FindControl("lblItemID"), Label)
        ddlStatus = CType(parent.FindControl("ddlStatus"), DropDownList)
        ddlNature = CType(parent.FindControl("ddlNature"), DropDownList)

        gvSerial = CType(parent.FindControl("gvSerials"), GridView)
        txtIssueQuantity = CType(parent.FindControl("txtIssueQuantity"), TextBox)
        'txtUnitPrice = CType(parent.FindControl("txtUnitPrice"), TextBox)
        btnUpdateButton = CType(parent.FindControl("UpdateButton"), Button)
        txtIssueQuantity.Text = "0"
        'Dim Original_IssueDate As Date = DateTime.ParseExact(Me.hdnIssueDate.Value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
        Dim dt, dtQuantity As DataTable
        Dim rst As Result = _objDataDetail.IssueTemplateDetail(Me.ddlDocumentID.SelectedValue, ddlNature.SelectedValue, Me.txtMRRRef.Text.Trim, ddlWarehouseID.SelectedValue, ddlStatus.SelectedValue, lblItemID.Text, Nothing, Me.txtTransactionID.Text.Trim)

        If rst.IsSuccessful = False Then
            Me.lblerror.Text = rst.Message
            Exit Sub
        Else
            Me.lblerror.Text = ""
            dt = rst.ResultSet.Tables(0)
            Dim dv As DataView
            If dt.Rows.Count > 0 Then
                lblBalanceQuantity.Text = String.Format("{0:0.##}", IIf(dt.Rows(0).IsNull("Quantity_In_Stock"), "0", dt.Rows(0)("Quantity_In_Stock")))
                dv = dt.DefaultView
                dv.RowFilter = "(Serial_No<>'' and Current_Balance_ID IS NOT NULL) OR (Serial_No='' and Current_Balance_ID IS NULL)"
                gvSerial.DataSource = dv
                gvSerial.DataBind()
                'ITEM WITHOUT SERIAL OR ITEM WITH SERIAL BUT NO RECORD IN CURRENT_BALANCE_DETAIL
                If dt.Rows.Count = 1 And dt.Rows(0)("Serial_No") = "" Then
                    txtIssueQuantity.ReadOnly = False
                    gvSerial.Visible = False
                    'gvSerial.Columns(0).Visible = False
                    'gvSerial.Columns(1).Visible = False
                Else
                    txtIssueQuantity.ReadOnly = True
                    gvSerial.Visible = True
                    'gvSerial.Columns(0).Visible = True
                    'gvSerial.Columns(1).Visible = True
                End If
                dtQuantity = rst.ResultSet.Tables(1)
                If dtQuantity.Rows(0)(0) > 0 Then
                    lblQuantityRequired.Text = String.Format("{0:0.##}", CDbl(lblMRRQuantity.Text.Trim) - CDbl(dtQuantity.Rows(0)(0)))
                End If
            Else
                lblBalanceQuantity.Text = "0"
                txtIssueQuantity.ReadOnly = True
                gvSerial.DataBind()
            End If

            If CInt(lblBalanceQuantity.Text) = 0 Or CInt(lblQuantityRequired.Text) = 0 Then
                txtIssueQuantity.ReadOnly = True
                If CInt(lblBalanceQuantity.Text) = 0 Then
                    gvSerial.DataSource = Nothing
                    gvSerial.DataBind()
                End If
                btnUpdateButton.Visible = False
                Exit Sub
            Else
                btnUpdateButton.Visible = True
            End If
        End If
    End Sub

    Protected Sub chkSerial_CheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim checkbox As CheckBox = CType(sender, CheckBox)
        Dim row As GridViewRow = CType(checkbox.NamingContainer, GridViewRow)
        Dim txtIssueQuantity As TextBox
        Dim lblQuantityRequired As Label

        txtIssueQuantity = row.Parent.NamingContainer.NamingContainer.FindControl("txtIssueQuantity")
        lblQuantityRequired = row.Parent.NamingContainer.NamingContainer.FindControl("lblQuantityRequired")

        If checkbox.Checked Then
            If CDbl(txtIssueQuantity.Text) < CDbl(lblQuantityRequired.Text) Then
                txtIssueQuantity.Text = String.Format("{0:0.##}", CDbl(txtIssueQuantity.Text) + 1)
            Else
                checkbox.Checked = False
            End If
        Else
            txtIssueQuantity.Text = String.Format("{0:0.##}", CDbl(txtIssueQuantity.Text) - 1)
        End If
        'Response.Write(row.Cells[0].Text); 
    End Sub

    Private Sub fillIssueFinancialSummary()
        Dim Original_IssueDate As Date = DateTime.ParseExact(Me.hdnIssueDate.Value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
        Dim _myTable As DataTable = CType(_objDataDetail.IssueFinancialSummary(Original_IssueDate, Me.txtTransactionID.Text.Trim), DataTable)
        If Not _myTable Is Nothing Then
            Me.lvFinancialSummary.DataSource = _myTable
            Me.lvFinancialSummary.DataBind()
        End If
    End Sub

    Protected Sub lvFinancialSummary_ItemCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCommandEventArgs) Handles lvFinancialSummary.ItemCommand
        Dim _ReturnValue(), _RetVal As String
        Dim txtUnitPrice As TextBox
        Select Case e.CommandName
            Case "AddItem"

                txtUnitPrice = e.Item.FindControl("txtUnitPriceCosting")
                'If txtUnitPrice.Text.Trim <> 0 And IsNumeric(txtUnitPrice.Text.Trim) Then
                '    lblerror.Text = ""
                'Else
                '    lblerror.Text = "Please ent"
                '    Exit Sub
                'End If

                _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim.ToUpper
                _objDataDetail.ItemID = e.CommandArgument
                _objDataDetail.UnitPrice = IIf(String.IsNullOrEmpty(txtUnitPrice.Text) Or Not IsNumeric(txtUnitPrice.Text), 0, CDbl(txtUnitPrice.Text.Trim))
                _RetVal = _objDataDetail.UpdateIssueFinancialSummary(Me.txtTransactionID.Text.Trim, e.CommandArgument.ToString, txtUnitPrice.Text.Trim)

                _ReturnValue = _RetVal.Split(";")
                If _ReturnValue(0) = "0" Then
                    lblerror.Text = _ReturnValue(1)
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                    dgIssueDetail.EditItemIndex = -1
                    fillDGIssueDetail()
                    fillIssueFinancialSummary()
                    TabIssue.ActiveTabIndex = tabIssueDetail.TabIndex

                End If
                'Alert.Show("financial details for items are successfully Updated!")
                Exit Select
        End Select
    End Sub

    Protected Sub lvFinancialSummary_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewItemEventArgs) Handles lvFinancialSummary.ItemDataBound
        Dim txtUnitPrice As TextBox
        If e.Item.ItemType = ListViewItemType.DataItem Then
            txtUnitPrice = e.Item.FindControl("txtUnitPriceCosting")
            txtUnitPrice.Text = "0.00"
        End If
    End Sub

    'Protected Sub dgIssueDetail_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgIssueDetail.ItemDataBound
    '    If e.Item.ItemType = ListItemType.Header Then

    '    End If
    '    If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then

    '    End If
    '    If e.Item.ItemType = ListItemType.Footer Then

    '    End If
    'End Sub

    '   <WebMethod()> _
    '  <Script.Services.ScriptMethod()> Public Shared Function GetItemList( _
    'ByVal prefixText As String, _
    'ByVal count As Integer) As String()
    '       Dim dt As DataTable
    '       Dim dv As DataView

    '       Dim suggestions As List(Of String) = New List(Of String)
    '       dt = HttpContext.Current.Session("Items")

    '       If dt Is Nothing Then
    '           Dim _obj As New Issue_Detail()

    '           If HttpContext.Current.Session("MRRID") = "0" Then
    '               '' show all items
    '               dt = _obj.GetItemMasterData("").Tables(0)
    '           Else
    '               'show only MRR items
    '               dt = _obj.GetMRRItemData(HttpContext.Current.Session("MRRID")).Tables(0)
    '           End If

    '           HttpContext.Current.Session("Items") = dt
    '       End If

    '       If Not dt Is Nothing Then
    '           dv = dt.Copy.DefaultView
    '           dv.RowFilter = "Name like  '%" & prefixText & "%' OR Item_ID Like '%" & prefixText & "%'"
    '           dv.Sort = "Name Asc"

    '           Dim c As String = prefixText.First()
    '           Dim Num As Double
    '           Dim isNum As Boolean = Double.TryParse(c, Num)
    '           Dim indx As Integer = 0
    '           For Each dvr As DataRowView In dv

    '               If indx <= count Then
    '                   suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Name") + "  ---  " + dvr.Item("Item_ID"), dvr.Item("Item_ID")))
    '                   indx += 1
    '               End If

    '           Next
    '       End If
    '       Return suggestions.ToArray()
    '   End Function


    <WebMethod()> _
<Script.Services.ScriptMethod()> _
    Public Shared Function GetItemList( _
ByVal prefixText As String, _
ByVal count As Integer) As String()
        Dim dt As DataTable
        Dim dv As DataView

        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("Items")

        If dt Is Nothing Then
            Dim _obj As New Issue_Detail()

            If HttpContext.Current.Session("MRRID") = Nothing Or HttpContext.Current.Session("MRRID") = "0" Then
                '' show all items
                dt = _obj.GetItemMasterData("").Tables(0)
            Else
                'show only MRR items
                dt = _obj.GetMRRItemData(HttpContext.Current.Session("MRRID")).Tables(0)
            End If

            HttpContext.Current.Session("Items") = dt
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
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Name") + " ---  " + dvr.Item("Item_ID"), dvr.Item("Item_ID")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function

    Public Sub txtitem_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        '' Dim footerIndex As Integer = Me.dgIssueDetail.Controls(0).Controls.Count - 1
        'Dim hdnServiceCode As HiddenField
        'Dim txtUnitPrice As TextBox
        'hdnServiceCode = CType(Me.dgIssueDetail.Controls(0).Controls(footerIndex).FindControl("hdnitemCode"), HiddenField)
        'txtUnitPrice = CType(Me.dgIssueDetail.Controls(0).Controls(footerIndex).FindControl("Add_UnitPrice"), TextBox)
        'Dim Original_IssueDate As Date = DateTime.ParseExact(Me.hdnIssueDate.Value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
        'Dim ItemID As String = CType(sender, TextBox).Text.Substring(CType(sender, TextBox).Text.IndexOf("- ") + 1).Trim
        '' Dim ItemID As String = ""

        'If IsItemValid(ItemID) Then
        '    hdnServiceCode.Value = ItemID.Trim.ToUpper
        '    txtUnitPrice.Text = String.Format("{0:F2}", Math.Round(_objDataDetail.SelectAvgPrice(Original_IssueDate, hdnServiceCode.Value), 2, MidpointRounding.AwayFromZero))
        '    Me.lblerror.Text = ""
        'Else
        '    Me.lblerror.Text = "The item does not exist in the inventory!"
        '    Exit Sub
        'End If

        'Dim footerIndex As Integer = Me.dgIssueDetail.Controls(0).Controls.Count - 1
        'Dim hdnItemCode As HiddenField
        ''Dim txtUnitPrice As TextBox
        'Dim lblMeasurementUnit As Label = CType(Me.dgIssueDetail.Controls(0).Controls(footerIndex).FindControl("lblMeasurementUnit"), Label)
        'hdnItemCode = CType(Me.dgIssueDetail.Controls(0).Controls(footerIndex).FindControl("hdnItemCode"), HiddenField)
        ''txtUnitPrice = CType(Me.dgIssueDetail.Controls(0).Controls(footerIndex).FindControl("Add_UnitPrice"), TextBox)
        'Dim Original_IssueDate As Date = DateTime.ParseExact(Me.hdnIssueDate.Value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
        'Dim Item As String = CType(sender, TextBox).Text.Substring(CType(sender, TextBox).Text.IndexOf("-- ") + 2).Trim

        'If Item <> "" Then
        '    If IsItemValid(Item) Then
        '        hdnItemCode.Value = Item.Trim.ToUpper
        '        Dim rst As Result = _objDataDetail.GetItemData(Item.Trim.ToUpper)
        '        If rst.IsSuccessful Then
        '            lblMeasurementUnit.Text = rst.ResultSet.Tables(0).Rows(0)("Measurement_Type")
        '        End If
        '        Me.lblerror.Text = ""
        '    Else
        '        Me.lblerror.Text = "The item does not exist in the inventory!"
        '        hdnItemCode.Value = "000"
        '        Exit Sub
        '    End If
        'End If

        Dim footerIndex As Integer = Me.dgIssueDetail.Controls(0).Controls.Count - 1
        Dim hdnItemCode As HiddenField
        'Dim txtUnitPrice As TextBox
        Dim lblMeasurementUnit As Label = CType(Me.dgIssueDetail.Controls(0).Controls(footerIndex).FindControl("lblMeasurementUnit"), Label)
        hdnItemCode = CType(Me.dgIssueDetail.Controls(0).Controls(footerIndex).FindControl("hdnItemCode"), HiddenField)
        'txtUnitPrice = CType(Me.dgIssueDetail.Controls(0).Controls(footerIndex).FindControl("Add_UnitPrice"), TextBox)
        Dim Original_IssueDate As Date = DateTime.ParseExact(Me.hdnIssueDate.Value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
        Dim Item As String = CType(sender, TextBox).Text.Substring(CType(sender, TextBox).Text.IndexOf("-- ") + 2).Trim

        If Item <> "" Then
            If IsItemValid(Item) Then
                hdnItemCode.Value = Item.Trim.ToUpper
                Dim rst As Result = _objDataDetail.GetItemData(Item.Trim.ToUpper)
                If rst.IsSuccessful Then
                    lblMeasurementUnit.Text = rst.ResultSet.Tables(0).Rows(0)("Measurement_Type")
                End If
                Me.lblerror.Text = ""
            Else
                Me.lblerror.Text = "The item does not exist in the inventory!"
                hdnItemCode.Value = "000"
                Exit Sub
            End If
        End If
    End Sub


    Function IsItemValid(ByVal ItemID As String) As Boolean
        Dim dt As DataTable
        dt = HttpContext.Current.Session("Items")

        Dim foundRows As DataRow() = dt.Select("Item_ID='" & ItemID & "'", "", DataViewRowState.OriginalRows)

        If foundRows.Length <= 0 Then
            Return False
        Else
            Return True
        End If
    End Function

    <WebMethod()> _
   <Script.Services.ScriptMethod()> _
    Public Shared Function GetServiceList( _
ByVal prefixText As String, _
ByVal count As Integer) As String()
        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("ServiceByCategory")

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView

            dv.RowFilter = "Name like  '%" & prefixText & "%' OR Cost_Centre_Code Like '%" & prefixText & "%'"
            dv.Sort = "Name Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv
                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Name") + "  ---  " + dvr.Item("Cost_Centre_Code"), dvr.Item("Service_ID")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function

    Protected Sub txtServiceID_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtServiceID.TextChanged
        Try
            Dim Service As String = CType(sender, TextBox).Text.Substring(0, CType(sender, TextBox).Text.IndexOf(" -")).Trim()

            If Service <> "" Then
                If IsServiceValid(Service) Then
                    Me.lblerror.Text = ""
                Else
                    Me.lblerror.Text = "The Service/Cost Centre does not exist in the inventory!"
                    Me.hdnServiceCode.Value = "000"
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            Me.lblerror.Text = ex.ToString
        End Try

    End Sub

    Function IsServiceValid(ByVal Service As String) As Boolean
        Dim dt As DataTable
        dt = HttpContext.Current.Session("ServiceByCategory")

        Dim foundRows As DataRow() = dt.Select("Name like '" & Service & "%'", "", DataViewRowState.OriginalRows)

        If foundRows.Length <= 0 Then
            Return False
        Else
            Me.hdnServiceCode.Value = foundRows(0)("Service_ID")
            Return True
        End If
    End Function

    Protected Sub btnAvgUnitPrice_Click(sender As Object, e As System.EventArgs) Handles btnAvgUnitPrice.Click
        ' If Me.ddlDocumentID.SelectedValue = 43 Then
        Dim _ReturnValue(), _RetVal As String

        _RetVal = _objDataDetail.UpdateAveragePrice(Me.txtTransactionID.Text, Me.GetMDYDate(Me.txtIssueDate.Text.Trim), Me.ddlWarehouseID.SelectedValue, Me.GetMDYDate(Me.txtCheckedDate.Text))

        _ReturnValue = _RetVal.Split(";")
        If _ReturnValue(0) = "0" Then
            lblerror.Text = _ReturnValue(1)
            Exit Sub
        Else
            Me.lblerror.Text = ""
            Me.fillDGIssueDetail()
        End If

        'End If
    End Sub

#End Region
End Class
