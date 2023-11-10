Imports System.Data.SqlClient
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports System.Data
Imports System.Web.Services
Imports System.Net.Mail
Imports System.Net.Mail.MailMessage


Partial Class WebInventory_issue
    Inherits System.Web.UI.Page

#Region "Declaration"

    Private _myDs As DataSet
    Private _myCnn As SqlConnection
    Private _myTrans As SqlTransaction
    Private _cls As clsSetup
    Private _objDataDetail As Issue_Detail
    Dim IssueFormID As Integer = 161
    Dim PurchaseReturnFormID As Integer = 386
    Dim _myIssueID As Integer ' used due to _myDs value changed
    Dim Receipt_master_ID As Integer
    Dim rstSupervisor, rst As Result
    Dim EmailSentToName As String = String.Empty
    Dim CompanyName As String
    Dim External_Ref_No1 As String

#End Region

#Region "Procedure"

    Private Sub setDefaults()

        txtPreparedBy.Text = Session("UserName")
        txtPreparedBy.ToolTip = Session("UserName")
        txtIssueDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)

        txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", DateAndTime.Now)

        Me.txtReceiptRef.Text = "0"
        Me.txtMRRRef.Text = ""

    End Sub
    Private Sub setInputEnabled(ByVal _value As Boolean)

        'Me.ddlDocumentID.Enabled = _value
        Me.txtReceiptRef.ReadOnly = Not _value


        Me.txtMRRRef.ReadOnly = Not _value 'True
        Me.dgIssueDetail.Columns(0).Visible = _value
        Me.dgIssueDetail.Columns(1).Visible = _value

        Me.ddlWarehouseID.Enabled = False
        Me.ddlMealType.Enabled = False
        Me.ddlMealPeriod.Enabled = False

        If Me.dgIssueDetail.Items.Count > 0 Then
            Me.ddlWarehouseID.Enabled = False
        End If

        Dim lv As ListView
        If Me.txtMRRRef.Text.Trim.Length > 0 And Me.txtMRRRef.Text.Trim <> "0" Then
            'dgIssueDetail.ShowFooter = False
            Me.tabMRRDetail.Enabled = True

            lv = CType(Me.tabMRRDetail.FindControl("lvIssueTemplate"), ListView)
            lv.Enabled = _value
        Else
            dgIssueDetail.ShowFooter = _value
            Me.tabMRRDetail.Enabled = False
        End If

        SetCostingEnabled(_value)


        'txtIssueDate.Enabled = _value
        'imgIssueDate.Visible = _value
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
        ' revPreparedDate.Enabled = False
        'rfvPreparedDate.Enabled = False
        rfvDocumentID.Enabled = False
        'rfvMRRRef.Enabled = False
        'rfvIssueID.Enabled = False
        'rfvIssueTypeID.Enabled = False
        rfvIssueDate.Enabled = False
        rfvTransactionID.Enabled = False
        '  rfvWarehouseID.Enabled = False
        'rfvPreparedBy.Enabled = False
        ddlExpenseType.Enabled = _value
    End Sub
    Sub SetCostingEnabled(ByVal _value As Boolean)
        Dim lv As ListView
        lv = CType(Me.tabPanelFinancialSummary.FindControl("lvFinancialSummary"), ListView)
        lv.Enabled = _value
    End Sub
    Sub SetCostingEditEnable(ByVal _value As Boolean)
        Dim lv As ListView
        lv = CType(Me.tabPanelFinancialSummary.FindControl("lvFinancialSummary"), ListView)
        lv.Enabled = _value
    End Sub
    Private Sub fillDDL()

        Dim _ds As DataSet = _objDataDetail.GetStartupData(User.Identity.Name)

        fillddlDocumentID(_ds.Tables(0))
        fillddlWarehouseID(_ds.Tables(1))

        If Session("DSNature") Is Nothing Then
            Session("DSNature") = _ds.Tables(3)
        End If

        fillddlIssueType()
        fillddlMealPeriod(_ds.Tables(4))
        fillddlMealType(_ds.Tables(5))

        Session("IssuanceSupplier") = _ds.Tables(8)
        Session("IssuanceProperty") = _ds.Tables(9)
        Session("IssuanceDepart") = _ds.Tables(11)
        HttpContext.Current.Session("EmployeeList") = _ds.Tables(2)
        Session("OriginDepart") = _ds.Tables(6)
        fillddlExpenseType(_ds.Tables(7))
        hdnProperty_ID.Value = _ds.Tables(10).Rows(0)("Branch_Id").ToString()
       
    End Sub
    Private Sub fillddlMealPeriod(ByVal _myTable As DataTable)

        ddlMealPeriod.DataSource = _myTable
        ddlMealPeriod.DataTextField = "Meal_Period"
        ddlMealPeriod.DataValueField = "Meal_Period_ID"
        ddlMealPeriod.DataBind()
        ddlMealPeriod.Items.Insert(0, New ListItem("-- Select --", "0"))
        ddlMealPeriod.SelectedIndex = 0

    End Sub
    Private Sub fillddlMealType(ByVal _myTable As DataTable)

        ddlMealType.DataSource = _myTable
        ddlMealType.DataTextField = "Meal_Type"
        ddlMealType.DataValueField = "Meal_Type_ID"
        ddlMealType.DataBind()
        ddlMealType.Items.Insert(0, New ListItem("-- Select --", "0"))
        ddlMealType.SelectedIndex = 0

    End Sub
    Private Sub fillddlIssueType()
        AppUtility.setConfig()
        Dim _myTable As DataTable = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Tables(0)
        ddlIssueTypeID.DataSource = _myTable
        ddlIssueTypeID.DataTextField = "Name"
        ddlIssueTypeID.DataValueField = "id"
        ddlIssueTypeID.DataBind()
        ddlIssueTypeID.Items.Insert(0, New ListItem("-- Select --", ""))
        ddlIssueTypeID.SelectedValue = 0



    End Sub

    'Private Sub fillddlIssueID(ByVal _IssueTypeID As String, ByVal _ID As String)

    '    Dim _ds As DataSet = _objDataDetail.GetProfileData(_IssueTypeID, _ID)
    '    ddlIssueID.DataSource = _ds.Tables(0)
    '    ddlIssueID.DataTextField = "Name"
    '    ddlIssueID.DataValueField = "ID"
    '    ddlIssueID.DataBind()
    '    Me.ddlIssueID.Items.Insert(0, New ListItem("-- Select --", ""))
    '    If String.IsNullOrEmpty(_ID) Then
    '        Me.ddlIssueID.SelectedIndex = 0
    '    Else
    '        Me.ddlIssueID.SelectedValue = _ID
    '    End If
    'End Sub
    Private Sub fillddlDocumentID(ByVal _dt As DataTable)
        ddlDocumentID.DataSource = _dt
        ddlDocumentID.DataTextField = "Name"
        ddlDocumentID.DataValueField = "Form_id"
        ddlDocumentID.DataBind()
        Me.ddlDocumentID.SelectedValue = 7
        'DocumentIDChanged()

    End Sub
    Private Sub fillddlWarehouseID(ByVal _dt As DataTable)
        ddlWarehouseID.DataSource = _dt
        ddlWarehouseID.DataTextField = "Name"
        ddlWarehouseID.DataValueField = "id"
        ddlWarehouseID.DataBind()
        Me.ddlWarehouseID.Items.Insert(0, New ListItem("-- Select --", ""))
        Me.ddlWarehouseID.SelectedIndex = 0

        

    End Sub
    Private Sub fillddlExpenseType(ByVal _dt As DataTable)
        ddlExpenseType.DataSource = _dt
        ddlExpenseType.DataTextField = "Expenditure_Type_Name"
        ddlExpenseType.DataValueField = "Expenditure_Type_ID"
        ddlExpenseType.DataBind()

    End Sub
    Function fillddlItemStatus() As DataTable

        If Session("ItemStatus") Is Nothing Then
            Dim _ds As New DataSet
            _ds.ReadXml(Request.PhysicalApplicationPath & "Inventory\xml\ItemStatus.xml")

            Session("ItemStatus") = _ds
        End If

        Return CType(Session("ItemStatus"), DataSet).Tables(0)

    End Function
    Function fillddlNatureID() As DataTable

        Return CType(Session("DSNature"), DataTable)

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

        _myTable = CType(_objDataDetail.GetIssueDetailData(Me.txtTransactionID.Text.Trim, Me.ddlWarehouseID.SelectedValue, Me.ddlDocumentID.SelectedValue, GetMDYDate(Me.txtIssueDate.Text) + " " + hdnIssueTime.Value, hdnProperty_ID.Value), DataSet).Tables(0)

        If _myTable.Rows.Count > 0 Then
            ''added

            'Me.ddlSite.Items.Insert(0, New ListItem(_myTable.Rows(0)("Site_Name").ToString(), _myTable.Rows(0)("Site_ID").ToString()))
            ViewState("IssueTotal") = _myTable.Compute("Sum(Total_Value)", "")
            Me.txtMRRRef.ReadOnly = True
            Me.ddlIssueTypeID.Enabled = False
            'Me.ddlIssueID.Enabled = False
            Me.dgIssueDetail.ShowFooter = True

            Me.ddlWarehouseID.Enabled = False
            btnAddItem.Visible = False
            Me.ddlDocumentID.Enabled = False
            txtIssuanceDepart.Enabled = False
            txtOriginDepart.Enabled = False
            txtItemSearch.Text = ""
            hdnItemSearch.Value = 0
            lblnQty.Text = ""
            txtStockQty.Text = ""
            lblnopqty.Text = ""
            lblUoM.Text = String.Empty
            txtOpeningStock.Text = ""
            txtTransfertqty.Text = ""
        ElseIf ddlDocumentID.SelectedItem.Text = "Department Transfer" And _myTable.Rows.Count = 0 Then
            txtOriginDepart.Enabled = True
            ddlWarehouseID.Enabled = False
            txtIssuanceDepart.Enabled = True
        Else

            ViewState("IssueTotal") = ""
            btnAddItem.Visible = True
            txtMRRRef.ReadOnly = False
            ddlWarehouseID.Enabled = False
            txtIssuanceDepart.Enabled = True
            txtOriginDepart.Enabled = False

            If txtMRRRef.Text.Trim = "0" Then
                Me.ddlIssueTypeID.Enabled = True
            End If
        End If

        dgIssueDetail.DataSource = _myTable
        dgIssueDetail.DataBind()

        'If Me.txtMRRRef.Text.Trim.Length > 0 And Me.txtMRRRef.Text <> "0" Then
        '    dgIssueDetail.ShowFooter = False
        'End If

    End Sub
    Private Sub txtClear()

        txtTransactionID.Text = ""
        ddlDocumentID.SelectedIndex = 0
        txtMRRRef.Text = ""
        txtReceiptRef.Text = ""

        'ddlIssueID.SelectedIndex = 0
        ddlIssueTypeID.SelectedIndex = 0
        ddlWarehouseID.SelectedIndex = 0

        txtSendingReason.Text = ""
        txtCheckedDate.Text = ""
        lblerror.Text = ""

        setDefaults()

        dgIssueDetail.ShowFooter = True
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
    Private Function getFinancialDate(ByVal IssueDate As Date) As Result
        Dim _myTable As Result
        Try
            _myTable = CType(_objDataDetail.getFinancialDate(IssueDate), Result)
            Return _myTable

        Catch ex As Exception
            Response.Write(ex.ToString)
            Return Nothing
        End Try
    End Function

#End Region

#Region "Events"

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            _myCnn = New SqlConnection(UserProfileInfo.GetProfile.ConnectionString)
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        _cls = New clsSetup

        _objDataDetail = New Issue_Detail
        Dim _myTable As DataTable = Nothing

        Try
            ViewState("QueryString") = Convert.ToString(Request.QueryString("TransactionId"))

            If Not Page.IsPostBack Then
                'Session("Items") = Nothing
                Session("UserName") = User.Identity.Name
                Session("ReceiptList") = Nothing
                Dim blnLogin As Boolean = False
                If Session("InventoryUserRights") Is Nothing Then
                    'FROM MASTER SETUP
                    Dim userBO As New LoginBusinessObject()
                    Dim rst As Result = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Common.Modules.Inventory)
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

                Me.btnAvgUnitPrice.Visible = False

                If ViewState("QueryString") = "" And Request.QueryString("OperationMode") <> "Auto" And Request.QueryString("OperationMode") <> "DIN" Then
                    Me.TabIssue.Visible = False
                    AppUtility.setConfig()
                    chkCheckedByApproved.Checked = True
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

                    txtClear()
                    chkReceivedByApproved.Checked = True
                    ViewState("RecFound") = "0"
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), PurchaseReturnFormID, "CanPrepare") Then

                        setDefaults()
                        setInputEnabled(True)
                        SetCostingEnabled(True)
                        fillDDL()
                        FilSourceValudationRequestDetail()
                        PurchaseReturn()

                    End If

                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), PurchaseReturnFormID, "CanApprove1") Then   '' 2=Checked By
                        If txtCheckedBy.Text = "" Then

                            txtCheckedBy.Text = Session("UserName")
                            txtCheckedBy.ToolTip = Session("UserName")
                            txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", DateAndTime.Now)

                            chkClosed.Visible = True
                            chkClosed.Enabled = True
                            chkCheckedByApproved.Enabled = True
                            'SetCostingEnabled(False)
                            PurchaseReturn()

                        End If
                    End If

                    lblTransactionId.Visible = False
                    txtTransactionID.Visible = False

                ElseIf Request.QueryString("OperationMode") = "Auto" And ViewState("Transaction_ID") = "" Then '' Working For Auto Generate Issue note

                    Dim IssueReqeustID As Integer = Request.QueryString("Issue_Request_ID")
                    chkCheckedByApproved.Enabled = True
                    AppUtility.setConfig()

                    chkClosed.Enabled = True
                    chkClosed.Visible = True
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
                    txtClear()
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), PurchaseReturnFormID, "CanApprove1") Then   '' 2=Checked By
                        If txtCheckedBy.Text = "" Then
                            txtCheckedBy.Text = Session("UserName")
                            txtCheckedBy.ToolTip = Session("UserName")
                            txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", DateAndTime.Now)
                        End If
                    End If

                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), PurchaseReturnFormID, "CanPrepare") Then

                        setDefaults()
                        setInputEnabled(True)
                        SetCostingEnabled(True)
                        fillDDL()
                        Dim rst As Result = _objDataDetail.GenerateIssuanceAuto(IssueReqeustID, User.Identity.Name)
                        If (rst.IsSuccessful = True) Then
                            txtTransactionID.Text = _objDataDetail.Transaction_ID
                            ViewState("Transaction_ID") = _objDataDetail.Transaction_ID
                            fillData()
                            TabIssue.Visible = True
                        End If

                    End If
                    Me.tabMRRDetail.Enabled = True
                    TabIssue.ActiveTabIndex = 0
                    chkCheckedByApproved.Enabled = True
                    chkCheckedByApproved.Checked = True
                ElseIf Request.QueryString("OperationMode") = "DIN" And ViewState("Transaction_ID") = "" Then

                    If txtCheckedBy.Text = "" Then
                        txtCheckedBy.Text = Session("UserName")
                        txtCheckedBy.ToolTip = Session("UserName")
                        txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", DateAndTime.Now)
                        chkClosed.Visible = True
                        chkClosed.Enabled = True
                        chkCheckedByApproved.Enabled = True
                    End If
                    Dim Receipt_transactionID As String = Request.QueryString("RID")
                    setDefaults()
                    setInputEnabled(True)
                    SetCostingEnabled(True)
                    fillDDL()

                    Dim rst As Result = _objDataDetail.GenerateIssuanceAutoDirectItem(Receipt_transactionID, User.Identity.Name)
                    If (rst.IsSuccessful = True) Then
                        txtTransactionID.Text = _objDataDetail.Transaction_ID
                        ViewState("Transaction_ID") = _objDataDetail.Transaction_ID
                        fillData()
                        TabIssue.Visible = True
                    Else

                        txtTransactionID.Text = _objDataDetail.Transaction_ID
                    End If

                    Me.tabMRRDetail.Enabled = True
                    TabIssue.ActiveTabIndex = 0
                    chkCheckedByApproved.Enabled = True
                    ddlIssueTypeID.Enabled = True
                    txtOriginDepart.Enabled = True
                    chkClosed.Visible = False
                    chkCheckedByApproved.Checked = True
                Else

                    txtTransactionID.Text = ViewState("QueryString")
                    lblTransactionId.Visible = True
                    txtTransactionID.Visible = True

                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), PurchaseReturnFormID) Then

                        Dim rows() As DataRow
                        rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + PurchaseReturnFormID.ToString())
                        fillDDL()
                        Me.TabIssue.ActiveTabIndex = 0
                        PurchaseReturn()
                        txtReceiptID.Enabled = False
                        lblAddPRItem.Visible = False
                        txtItemPRSearch.Visible = False
                        btnSearchPRItem.Visible = False
                        lblStockQty.Visible = False
                        lblMeasurementType.Visible = False
                        lbltranfQty.Visible = False
                        txtTransfertqty.Visible = False

                        fillData()
                        ddlMealPeriod.Visible = False
                        ddlMealType.Visible = False
                        lblMealPeriod.Visible = False

                        If ViewState("SentTo") <> User.Identity.Name Then
                            setInputEnabled(False)

                            If UtilityMethods.IsRightAllowed(rows(0), "CanApprove2") Then '' 2=Approved By (Approve2By)
                                SetCostingEnabled(True)
                                SetCostingEditEnable(False)
                            End If
                            Exit Sub
                        End If

                        If (UtilityMethods.IsRightAllowed(rows(0), "CanPrepare") And txtPreparedBy.ToolTip = Session("UserName")) Or UtilityMethods.IsRightAllowed(rows(0), "CanEdit") Then
                            If Me.txtReceivedBy.Text.Trim = "" And txtCheckedBy.Text = "" Then   '' 1=Prepared By
                                setInputEnabled(True)
                                SetCostingEnabled(True)

                            End If
                        End If

                        If UtilityMethods.IsRightAllowed(rows(0), "CanApprove1") Then                           '' 2=Checked By
                            If txtCheckedBy.Text = "" Then
                                txtCheckedBy.Text = Session("UserName")
                                txtCheckedBy.ToolTip = Session("UserName")
                                txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", Date.Today)

                                chkCheckedByApproved.Enabled = True
                                'SetCostingEnabled(False)
                                SetCostingEnabled(True)
                                If (ddlDocumentID.SelectedItem.Text <> "Department Transfer") Then
                                    Me.btnAvgUnitPrice.Visible = True
                                    chkClosed.Visible = True
                                    chkClosed.Enabled = True
                                End If

                            Else
                                dgIssueDetail.ShowFooter = True

                                chkClosed.Visible = True
                                chkClosed.Enabled = False
                            End If
                        End If

                        If External_Ref_No1.ToString() = String.Empty Or External_Ref_No1.ToString() = "0" Then
                            CollapsiblePanelExtender1.Collapsed = True
                            chkClosed.Visible = False
                            btnAvgUnitPrice.Visible = False
                            txtIssueDate.Enabled = False
                            imgIssueDate.Visible = False
                        End If

                    End If
                    ddlIssueTypeID.Enabled = False
                End If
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

            lblIssueType.Visible = True
            ddlIssueTypeID.Visible = True
            lblIssuanceDepart.Visible = False
            'ddlIssueID.Visible = True
            lblWarehouse.Visible = True
            lblMealPeriod.Visible = True
            ddlMealPeriod.Visible = True
            ddlMealType.Visible = True
            ddlWarehouseID.Visible = True
            ddlWarehouseID.SelectedValue = txtWarehouseID.Text
            ddlWarehouseID.Enabled = False
            ddlIssueTypeID.SelectedValue = txtIssue_Org_Type.Text
            ddlMealPeriod.SelectedValue = txtMealPeriod_ID.Text
            ddlMealType.SelectedValue = txtMealType_ID.Text
            lblOriginDepart.Visible = True
            lblOriginDepart.Text = "Issue To"
            txtOriginDepart.Visible = True
            txtOriginDepart.Enabled = False
            hdnOriginDepart.Value = txtRequired_For_ID.Text
            txtOriginDepart.Text = txtRequiredName.Text
            revTransactionID.Enabled = False
            rfvTransactionID.Enabled = False
            rfvDocumentID.Enabled = True
            rfvIssueDate.Enabled = True
            revIssueDate.Enabled = True
            ddlDocumentID.Enabled = False

            lblExpenseTupe.Visible = True
            ddlExpenseType.Visible = True
            Dim Expe As Result = _objDataDetail.GetExpenseType(hdnOriginDepart.Value, ddlIssueTypeID.SelectedValue)
            ddlExpenseType.DataSource = Expe.ResultSet.Tables(0)
            ddlExpenseType.DataTextField = "Expenditure_Type_Name"
            ddlExpenseType.DataValueField = "Expenditure_Type_ID"
            ddlExpenseType.DataBind()
            If (Expe.ResultSet.Tables(1).Rows(0)("Project") = True) Then
                ddlExpenseType.SelectedValue = 1
            Else
                ddlExpenseType.SelectedValue = 2
            End If
            Page.Validate()
            If Page.IsValid = True Then
                _issDate = txtIssueDate.Text.Split("/")
                _issDate(0) = _issDate(2) & "-" & _issDate(1) & "-" & _issDate(0)

                If CDate(_issDate(0)) > Now Then
                    Me.lblerror.Text = "Return Date must be less than or equal to current date."
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                End If

                Dim _dtTemp As Result = getFinancialDate(CDate(_issDate(0)))

                If Not (CDate(_issDate(0)) >= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("Start_Date")) And CDate(_issDate(0)) <= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("End_Date"))) Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Return Date must be within the financial year period."
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                End If

                ''get IR from selected grid
                Session("MRRID") = txtMRRRef.Text.Trim

                ''comment out on HG request to allow back dated transaction
                '_myDt = _objDataDetail.GetTransactionDateMax(ddlWarehouseID.SelectedValue, ddlDocumentID.SelectedValue)
                'If _myDt.Rows.Count > 0 Then
                '    If _myDt.Rows(0).IsNull(0) = False Then

                '        '' adding time with Issue Date
                '        If CDate(_issDate(0)) = CDate(DateTime.Now.Date) Or CDate(_issDate(0)) <> CDate(_myDt.Rows(0)(0)).Date Then
                '            _issDate(0) = _issDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())
                '        Else
                '            _issDate(0) = _issDate(0) + " " + String.Format("{0:HH:mm:ss}", CDate(_myDt.Rows(0)(0)).AddSeconds(40))
                '        End If

                '        If (CDate(_issDate(0)) >= CDate(_dtTemp.Rows(0)("Start_Date"))) Then

                '            If CDate(_issDate(0)).Date < CDate(_myDt.Rows(0)(0)).Date Then
                '                Me.lblerror.Text = "Issue Date must be greater than or equal to the last Issue Date i.e (" & CDate(_myDt.Rows(0)(0)).ToString("dd/MM/yyyy") & ")."
                '                Exit Sub
                '            Else
                '                Me.lblerror.Text = ""
                '            End If
                '        End If
                '    Else
                '        _issDate(0) = _issDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())
                '    End If
                'Else

                _issDate(0) = _issDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())
                'End If
                '_myDt = Nothing

                Dim rst1 As Result = _objDataDetail.MONTHCHECKBYUSERDETAIL(_issDate(0), hdnProperty_ID.Value)

                If rst1.ResultSet.Tables(0).Rows.Count > 0 Then
                    Me.lblerror.Text = "Please note month of the Return Date has been closed, please enter valid Receipt Date."
                    Return
                ElseIf rst1.ResultSet.Tables(1).Rows.Count > 0 And Convert.ToInt32(rst1.ResultSet.Tables(1).Rows(0)("StatusCheck")) <> 1 Then

                    Me.lblerror.Text = "Please note previous month of the Return Date is not yet closed, Please close previous month prior to making new month's issuance."
                    Return
                End If

                If ViewState("RecFound") = "0" Then

                    Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
                    Me.txtSendingReason.Text = Me.txtSendingReason.Text.Replace("'", "''")
                    _SendingReasons = Me.txtSendingReason.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)

                    _objDataDetail.ReceiptRef = Me.txtReceiptRef.Text.Trim
                    _objDataDetail.MRRRef = Me.txtMRRRef.Text.Trim

                    _objDataDetail.DocumentID = Me.ddlDocumentID.SelectedValue
                    _objDataDetail.IssueType = Me.ddlIssueTypeID.SelectedValue

                    _objDataDetail.IssueDate = _issDate(0)

                    _objDataDetail.MakeID = User.Identity.Name
                    _objDataDetail.MakeDate = DateTime.Now
                    _objDataDetail.SentBy = User.Identity.Name
                    _objDataDetail.SentTo = User.Identity.Name
                    _objDataDetail.SendingReason = _SendingReasons

                    If Not String.IsNullOrEmpty(hdnOriginDepart.Value) Then
                        _objDataDetail.IssueID = hdnOriginDepart.Value
                    Else
                        lblerror.Text = "Please select Issue request from grid"
                        ddlIssueTypeID.Visible = False
                        lblIssueType.Visible = False
                        lblIssuanceDepart.Visible = False
                        lblMealPeriod.Visible = False
                        ddlMealPeriod.Visible = False
                        ddlMealType.Visible = False
                        ddlWarehouseID.Visible = False
                        lblWarehouse.Visible = False
                        Return
                    End If
                    _objDataDetail.WarehouseID = ddlWarehouseID.SelectedValue
                    _objDataDetail.Expense_Type_ID = ddlExpenseType.SelectedValue
                    _RetVal = _objDataDetail.InsertMasterRecord()

                    hdnIssueDate.Value = String.Format("{0:dd/MM/yyyy}", CDate(_issDate(0)))
                    hdnIssueTime.Value = String.Format("{0:HH:mm:ss}", CDate(_issDate(0)))

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                        Exit Sub
                    Else

                        _myDt = _objDataDetail.GetTransactionID(User.Identity.Name, ddlDocumentID.SelectedValue).Tables(0)

                        If _myDt.Rows.Count > 0 Then

                            Me.txtTransactionID.Text = _myDt.Rows(0)(0)

                        End If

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
                TabIssue.ActiveTabIndex = 1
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
        Dim _ReturnValue(), _issDate(), _RetVal, _ActivityType, _SendingReasons As String
        Dim strTransactions As String
        Dim _myDt As DataTable
        Dim rows() As DataRow
        Me.lblerror.Visible = True
        Dim rst As Result
        rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + PurchaseReturnFormID.ToString())

        _myCnn = New SqlConnection(UserProfileInfo.GetProfile.ConnectionString)

        Try

            rfvTransactionID.Enabled = True
            rfvDocumentID.Enabled = True
            rfvIssueDate.Enabled = True
            revIssueDate.Enabled = True

            Page.Validate("Save")

            If Page.IsValid = True Then

                _issDate = txtIssueDate.Text.Split("/")
                _issDate(0) = _issDate(2) & "-" & _issDate(1) & "-" & _issDate(0) & " " & hdnIssueTime.Value

                If CDate(_issDate(0)) > Now Then
                    Me.lblerror.Text = "Return Date must be less than or equal to current date."
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                End If

                Dim _dtTemp As Result = getFinancialDate(CDate(_issDate(0)))

                If Not (CDate(_issDate(0)) >= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("Start_Date")) And CDate(_issDate(0)) <= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("End_Date"))) Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Transaction ID and Return Date must be within the financial year period."
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                End If

                ''comment out on HG request to allow back dated transaction
                '_myDt = _objDataDetail.GetTransactionDate(GetMDYDate(Me.hdnIssueDate.Value) + " " + Me.hdnIssueTime.Value, ddlWarehouseID.SelectedValue, ddlDocumentID.SelectedValue)

                'If _myDt.Rows.Count > 0 Then
                '    If _myDt.Rows(0).IsNull(0) = False Then
                '        If CDate(_issDate(0)).Date < CDate(_myDt.Rows(0)(0)).Date Then
                '            Me.lblerror.Text = "Issue Date must be greater than or equal to the last Issue Date i.e (" & CDate(_myDt.Rows(0)(0)).ToString("dd/MM/yyyy") & ")!"
                '            Exit Sub
                '        Else
                '            Me.lblerror.Text = ""
                '        End If
                '    End If
                '    If _myDt.Rows(0).IsNull(1) = False Then
                '        If CDate(_issDate(0)).Date > CDate(_myDt.Rows(0)(1)).Date Then
                '            Me.lblerror.Text = "Issue Date must be less than or equal to the next Issue Date i.e (" & CDate(_myDt.Rows(0)(1)).ToString("dd/MM/yyyy") & ")!"
                '            Exit Sub
                '        Else
                '            Me.lblerror.Text = ""
                '        End If
                '    End If
                'End If


                Dim rst3 As Result = _objDataDetail.MONTHCHECKBYUSERDETAIL(_issDate(0), hdnProperty_ID.Value)


                If rst3.ResultSet.Tables(0).Rows.Count > 0 Then
                    Me.lblerror.Text = "Please note month of the Return Date has been closed, please enter valid Receipt Date."
                    Return
                ElseIf rst3.ResultSet.Tables(1).Rows.Count > 0 And Convert.ToInt32(rst3.ResultSet.Tables(1).Rows(0)("StatusCheck")) <> 1 Then

                    Me.lblerror.Text = "Please note previous month of the Return Date is not yet closed, Please close previous month prior to making new month's issuance."
                    Return
                End If

                If ViewState("RecFound") = "1" Then

                    If chkCheckedByApproved.Checked = True And txtCheckedBy.ToolTip = Session("UserName") And Me.chkCheckedByApproved.Enabled = True Then
                        rst = _objDataDetail.GetIssueMasterDataTransaction(txtTransactionID.Text.Trim)
                        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                            lblerror.Text = "The transaction is already Checked By."
                            Exit Sub
                        Else
                            Me.lblerror.Text = ""
                        End If


                        '''' temp lock

                        strTransactions = _objDataDetail.GetUnCheckedTransaction(Me.txtTransactionID.Text.Trim, Me.ddlWarehouseID.SelectedValue, CDate(_issDate(0)), ddlDocumentID.SelectedValue)
                        If strTransactions <> String.Empty Then
                            Me.lblerror.Text = String.Concat("The earlier transaction(s) ", strTransactions, IIf(strTransactions.IndexOf(",") >= 0, " are ", " is "), "pending; please Check-by it first.")
                            Exit Sub
                        End If
                        '''' temp lock

                        ''comment out on HG request to allow back dated transaction
                        'Dim rst2 As Result = _objDataDetail.GetLastTransactionDate(Me.txtTransactionID.Text.Trim, Me.ddlWarehouseID.SelectedValue, ddlDocumentID.SelectedValue)
                        'If rst2.IsSuccessful Then

                        '    If rst2.ResultSet.Tables(0).Rows.Count > 0 Then
                        '        If CDate(_issDate(0)).Date < CDate(rst2.ResultSet.Tables(0).Rows(0)("Last_Date")).Date Then
                        '            Me.lblerror.Text = "Issue Date must be greater than or equal to the last posted Issue Date of item in selected store i.e (" & rst2.ResultSet.Tables(0).Rows(0)("Item_ID") & " ,  " & CDate(rst2.ResultSet.Tables(0).Rows(0)("Last_Date")).ToString("dd/MM/yyyy") & ")!"
                        '            Exit Sub
                        '        End If
                        '    End If
                        'ElseIf rst2.IsSuccessful = False Then
                        '    Me.lblerror.Text = rst2.Message
                        '    Exit Sub
                        'End If

                    End If

                    Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
                    Me.txtSendingReason.Text = Me.txtSendingReason.Text.Replace("'", "''")
                    _SendingReasons = Me.txtSendingReason.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)

                    If txtPreparedBy.ToolTip = Session("UserName") Or UtilityMethods.IsRightAllowed(rows(0), "CanEdit") Then
                        If chkCheckedByApproved.Checked = False Or (chkCheckedByApproved.Checked = True And Me.chkCheckedByApproved.Enabled = True) Then
                            Me.txtSendTo.Text = User.Identity.Name
                            _RetVal = Me.PopulateBOPrepared(_issDate(0), _SendingReasons)
                            _insert = True
                            _ActivityType = "Edit"
                        End If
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

                    If chkCheckedByApproved.Checked = True And txtCheckedBy.ToolTip = User.Identity.Name And Me.chkCheckedByApproved.Enabled = True Then
                        rst = _objDataDetail.GetReceiptMasterDate(_issDate(0))

                        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                            If rst.ResultSet.Tables(0).Rows(0).IsNull(0) = False Then
                                If Convert.ToDateTime(_issDate(0)).TimeOfDay < Convert.ToDateTime(rst.ResultSet.Tables(0).Rows(0)(0)).TimeOfDay Then
                                    If (Convert.ToDateTime(rst.ResultSet.Tables(0).Rows(0)(0)).TimeOfDay <= New TimeSpan(23, 58, 0)) Then
                                        _issDate = txtIssueDate.Text.Split("/")
                                        hdnIssueTime.Value = Convert.ToDateTime(rst.ResultSet.Tables(0).Rows(0)(0)).TimeOfDay.Add(New TimeSpan(0, 1, 0)).ToString()
                                        _issDate(0) = _issDate(2) & "-" & _issDate(1) & "-" & _issDate(0) & " " & hdnIssueTime.Value  ''Convert.ToDateTime(_myDt.Rows(0)(0)).TimeOfDay.Add(New TimeSpan(0, 1, 0)).ToString()
                                    Else
                                        _issDate = txtIssueDate.Text.Split("/")
                                        hdnIssueTime.Value = Convert.ToDateTime(rst.ResultSet.Tables(0).Rows(0)(0)).TimeOfDay.Add(New TimeSpan(0, 0, 30)).ToString()
                                        _issDate(0) = _issDate(2) & "-" & _issDate(1) & "-" & _issDate(0) & " " & hdnIssueTime.Value  ''Convert.ToDateTime(_myDt.Rows(0)(0)).TimeOfDay.Add(New TimeSpan(0, 0, 30)).ToString()
                                    End If
                                End If
                            End If
                        End If

                        If (ddlDocumentID.SelectedValue = "55") Then

                            If hdnOriginDepart.Value = hdnIssuanceDepart.Value Then
                                lblerror.Text = "From and To Department can not be same."
                                Return
                            End If

                            _ActivityType = "CheckedBy"

                            Dim rst1 As Result = _objDataDetail.GenerateIssueNoteAndReceipt(User.Identity.Name, txtTransactionID.Text)
                            If rst1.IsSuccessful = True Then
                                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href ='../../default4.aspx'", True)
                                rstSupervisor = _objDataDetail.GetSupervisor(User.Identity.Name)
                                If rstSupervisor.ResultSet.Tables(0).Rows.Count > 0 Then
                                    If rstSupervisor.ResultSet.Tables(0).Rows(0)(3).ToString() <> "" And rstSupervisor.ResultSet.Tables(0).Rows(0)(3).ToString() <> Nothing Then
                                        txtSendTo.Text = rstSupervisor.ResultSet.Tables(0).Rows(0)(3).ToString()
                                    End If
                                End If

                                sendMail(txtTransactionID.Text)
                            End If

                        Else
                            _myCnn.Open()
                            _myTrans = _myCnn.BeginTransaction
                            _insert = True
                            _ActivityType = "CheckedBy"

                            If _insert Then
                                Dim rst1 As Result = _objDataDetail.ProcessIssue(_myCnn, _myTrans, Me.txtTransactionID.Text.Trim, ddlWarehouseID.SelectedValue, _issDate(0), hdnProperty_ID.Value)
                                If rst1.IsSuccessful = False Then
                                    Me.lblerror.Text = rst1.Message
                                    _myTrans.Rollback()
                                    _insert = False
                                    Exit Sub
                                End If
                            End If
                            _objDataDetail.Is_Closed_IR = chkClosed.Checked
                            If _insert = True Then
                                Dim rst1 As Result = _objDataDetail.UpdateIssueMaster(_myCnn, _myTrans, Me.txtTransactionID.Text.Trim, txtReceiptRef.Text.Trim.ToUpper, txtMRRRef.Text.Trim.ToUpper, _issDate(0), ddlDocumentID.SelectedValue, ddlIssueTypeID.SelectedValue, hdnOriginDepart.Value, ddlWarehouseID.SelectedValue, User.Identity.Name, ddlExpenseType.SelectedValue)
                                Dim rstPOUnclosed As Result = _objDataDetail.POUnclosedPurchaseReturn(_myCnn, _myTrans, Me.txtTransactionID.Text.Trim, txtReceiptID.Text.Trim.ToUpper)
                                If rst1.IsSuccessful = False Then
                                    Me.lblerror.Text = rst1.Message
                                    _myTrans.Rollback()
                                    _insert = False
                                    Exit Sub
                                End If
                            End If
                        End If

                        If _insert = False Then

                            _RetVal = Me.PopulateBOViewed(_SendingReasons)

                            _ReturnValue = _RetVal.Split(";")
                            If _ReturnValue(0) = "0" Then
                                lblerror.Text = _ReturnValue(1)
                                Exit Sub
                            Else
                                Me.lblerror.Text = ""
                            End If
                        End If

                        Alert.Show(_ReturnValue(1))

                        If _insert = True Then

                            _RetVal = Me.PopulateBOUserActivity(_ActivityType)

                            _ReturnValue = _RetVal.Split(";")
                            If _ReturnValue(0) = "0" Then
                                lblerror.Text = _ReturnValue(1)
                            Else
                                _myTrans.Commit()
                                lblerror.Text = ""
                            End If
                        End If

                        '' if prepared by then blank form otherwise go back to transaction status
                        If ViewState("QueryString") = "" Then
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href='PurchaseReturn.aspx'", True)

                        Else
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href ='PurchaseReturn.aspx'", True)

                        End If
                    Else
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href ='PurchaseReturn.aspx'", True)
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

        _objDataDetail.DocumentID = Me.ddlDocumentID.SelectedValue
        _objDataDetail.IssueType = Me.ddlIssueTypeID.SelectedValue
        If ddlDocumentID.SelectedValue = 55 Then
            _objDataDetail.IssueID = Me.hdnIssuanceDepart.Value
            _objDataDetail.MRRRef = 0
        Else
            _objDataDetail.IssueID = Me.hdnOriginDepart.Value
            _objDataDetail.MRRRef = Me.txtMRRRef.Text.Trim
        End If
        _objDataDetail.IssueDate = _IssueDate
        _objDataDetail.WarehouseID = Me.ddlWarehouseID.SelectedValue

        _objDataDetail.EditID = User.Identity.Name
        _objDataDetail.EditDate = DateTime.Now
        _objDataDetail.SentBy = User.Identity.Name
        _objDataDetail.SentTo = Me.txtSendTo.Text.Trim
        _objDataDetail.SendingReason = _SendingReasons

        _RetVal = _objDataDetail.UpdateMasterRecordPrepared()

        Return _RetVal
    End Function
    Private Function PopulateBOReceived(ByVal _IssueDate As String, ByVal _SendingReasons As String) As String
        Dim _RetVal As String

        _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim
        _objDataDetail.ReceivedID = User.Identity.Name
        _objDataDetail.ReceivedDate = DateTime.Now
        _objDataDetail.SentBy = User.Identity.Name
        _objDataDetail.SentTo = Me.txtSendTo.Text.Trim
        _objDataDetail.SendingReason = _SendingReasons

        _RetVal = _objDataDetail.UpdateMasterRecordReceived()

        Return _RetVal
    End Function
    Private Function PopulateBOViewed(ByVal _SendingReasons As String) As String
        Dim _RetVal As String

        _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim
        _objDataDetail.SentBy = User.Identity.Name
        _objDataDetail.SentTo = Me.txtSendTo.Text.Trim
        _objDataDetail.SendingReason = _SendingReasons


        _RetVal = _objDataDetail.UpdateMasterRecordViewed()

        Return _RetVal
    End Function
    Private Sub fillData()
        Dim _myTable As DataTable
        Try
            rfvTransactionID.Enabled = True

            btnSave.Visible = True
            _myTable = CType(_objDataDetail.GetIssueMasterData(Me.txtTransactionID.Text.Trim), DataSet).Tables(0)

            If _myTable.Rows.Count > 0 Then

                lblIssueType.Visible = True
                ddlIssueTypeID.Visible = True
                lblIssuanceDepart.Visible = True
                lblMealPeriod.Visible = True
                ddlMealPeriod.Visible = True
                ddlMealType.Visible = True
                'ddlIssueID.Visible = True
                lblWarehouse.Visible = True
                ddlWarehouseID.Visible = True
                ddlWarehouseID.SelectedValue = txtWarehouseID.Text
                ddlIssueTypeID.SelectedValue = txtIssue_Org_Type.Text
                txtReceiptID.Text = IIf(_myTable.Rows(0).IsNull("Receipt_Transaction_ID"), "", _myTable.Rows(0)("Receipt_Transaction_ID"))
                ddlMealPeriod.SelectedValue = IIf(_myTable.Rows(0).IsNull("Meal_Period_ID"), "", _myTable.Rows(0)("Meal_Period_ID"))
                ddlMealType.SelectedValue = IIf(_myTable.Rows(0).IsNull("Meal_Type_ID"), "", _myTable.Rows(0)("Meal_Type_ID"))
                ddlExpenseType.Visible = True
                lblExpenseTupe.Visible = True

                ddlDocumentID.SelectedValue = IIf(_myTable.Rows(0).IsNull("document_ID"), 2, _myTable.Rows(0)("document_ID"))
                txtIssueDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Issue_Date"))
                hdnIssueDate.Value = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Issue_Date"))
                hdnIssueTime.Value = String.Format("{0:HH:mm:ss}", _myTable.Rows(0)("Issue_Date"))
                ddlExpenseType.SelectedValue = IIf(_myTable.Rows(0).IsNull("Expenditure_Type_ID"), 1, _myTable.Rows(0)("Expenditure_Type_ID"))
                txtMealPeriod_ID.Text = IIf(_myTable.Rows(0).IsNull("Meal_Period_ID"), "", _myTable.Rows(0)("Meal_Period_ID"))
                txtMealType_ID.Text = IIf(_myTable.Rows(0).IsNull("Meal_Type_ID"), "", _myTable.Rows(0)("Meal_Type_ID"))

                If _myTable.Rows(0)("Make_ID") <> "" Then
                    txtPreparedBy.Text = IIf(_myTable.Rows(0).IsNull("Make_Name"), _myTable.Rows(0)("Make_ID"), _myTable.Rows(0)("Make_Name"))
                    txtPreparedBy.ToolTip = _myTable.Rows(0)("Make_ID").ToString.ToLower()
                    txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", _myTable.Rows(0)("Make_Date"))
                End If

                If _myTable.Rows(0)("Received_By") <> "" Then
                    txtReceivedBy.Text = IIf(_myTable.Rows(0).IsNull("Received_Name"), _myTable.Rows(0)("Received_By"), _myTable.Rows(0)("Received_Name"))
                    txtReceivedBy.ToolTip = _myTable.Rows(0)("Received_By").ToString.ToLower()
                    txtReceivedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", _myTable.Rows(0)("Received_Date"))
                    chkReceivedByApproved.Checked = True
                End If

                If _myTable.Rows(0)("Checked_By") <> "" Then
                    txtCheckedBy.Text = IIf(_myTable.Rows(0).IsNull("Checked_Name"), _myTable.Rows(0)("Checked_By"), _myTable.Rows(0)("Checked_Name"))
                    txtCheckedBy.ToolTip = _myTable.Rows(0)("Checked_By").ToString.ToLower()
                    txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", _myTable.Rows(0)("Checked_Date"))
                    chkCheckedByApproved.Checked = True
                    dgIssueDetail.Columns(0).Visible = False
                    dgIssueDetail.Columns(1).Visible = False
                    btnSave.Visible = False
                End If

                If _myTable.Rows(0)("Approved2_By") <> "" Then
                    txtApprove2By.Text = IIf(_myTable.Rows(0).IsNull("Approved2_Name"), _myTable.Rows(0)("Approved2_By"), _myTable.Rows(0)("Approved2_Name"))
                    txtApprove2By.ToolTip = _myTable.Rows(0)("Approved2_By").ToString.ToLower()
                    txtApprove2Date.Text = String.Format("{0:dd/MM/yyyy hh:mm:ss tt}", _myTable.Rows(0)("Approved2_Date"))
                    chkApprove2ByApproved.Checked = True
                End If

                External_Ref_No1 = _myTable.Rows(0)("external_ref_No1").ToString()
                txtSendingReason.Text = IIf(_myTable.Rows(0).IsNull("Sending_Reason"), "", _myTable.Rows(0)("Sending_Reason"))
                ddlWarehouseID.SelectedValue = IIf(_myTable.Rows(0).IsNull("warehouse_id"), "", _myTable.Rows(0)("warehouse_id"))
                txtWarehouseID.Text = IIf(_myTable.Rows(0).IsNull("warehouse_id"), "", _myTable.Rows(0)("warehouse_id"))
                txtReceiptRef.Text = IIf(_myTable.Rows(0).IsNull("Source_Ref_No"), "", _myTable.Rows(0)("Source_Ref_No"))
                txtMRRRef.Text = IIf(_myTable.Rows(0).IsNull("External_Ref_No1"), "0", _myTable.Rows(0)("External_Ref_No1"))

                ddlIssueTypeID.SelectedValue = IIf(_myTable.Rows(0).IsNull("Issue_Type"), "C", _myTable.Rows(0)("Issue_Type"))
                txtIssue_Org_Type.Text = IIf(_myTable.Rows(0).IsNull("Issue_Type"), "C", _myTable.Rows(0)("Issue_Type"))
                ViewState("SentTo") = IIf(_myTable.Rows(0).IsNull("Sent_To"), "", _myTable.Rows(0)("Sent_To"))

                _myIssueID = IIf(_myTable.Rows(0).IsNull("Issue_ID"), "", _myTable.Rows(0)("Issue_ID"))

                If (ddlDocumentID.SelectedItem.Text = "Department Transfer") And _myTable.Rows(0)("Checked_By") = "" Then
                    txtIssuanceDepart.Text = IIf(_myTable.Rows(0).IsNull("Issue_Name"), "", _myTable.Rows(0)("Issue_Name"))
                    hdnIssuanceDepart.Value = IIf(_myTable.Rows(0).IsNull("Issue_ID"), "", _myTable.Rows(0)("Issue_ID"))
                    txtOriginDepart.Text = IIf(_myTable.Rows(0).IsNull("From_Department_name"), "", _myTable.Rows(0)("From_Department_name"))
                    hdnOriginDepart.Value = IIf(_myTable.Rows(0).IsNull("From_Department_ID"), "", _myTable.Rows(0)("From_Department_ID"))
                    ddlMealPeriod.Visible = False
                    ddlMealType.Visible = False
                    lblOriginDepart.Visible = True
                    txtOriginDepart.Visible = True
                    lblIssuanceDepart.Visible = True
                    txtIssuanceDepart.Visible = True
                    ddlDocumentID.Enabled = False
                    lblMealPeriod.Visible = False
                    lblIssuanceDepart.Text = "Issue To"
                    lblOriginDepart.Text = "From Department"
                    txtIssueDate.Enabled = False
                    tabMRRDetail.Visible = False
                    tabPanelFinancialSummary.Visible = False
                    imgIssueDate.Visible = False
                    chkClosed.Visible = False
                    txtItemSearch.Visible = True
                    btnSearchItem.Visible = True
                    btnAddItem.Visible = False
                    lblOpeningQty.Visible = True
                    lblMeasurementType.Visible = True
                    lblStockQty.Visible = True
                    txtTransfertqty.Visible = True
                    lbltranfQty.Visible = True
                    lblAddItem.Visible = True
                    btnAvgUnitPrice.Visible = False
                    pnlCollapsible_SourceDetail.Visible = False
                    gvIssueRequestSourceDetail.Visible = False
                    dgIssueDetail.Visible = True
                    pnlSourceDetail.Visible = False
                    Dim rst As Result = _objDataDetail.GetIssuanceDetailasperDeparment(ddlWarehouseID.SelectedValue, GetMDYDate(Me.txtIssueDate.Text), hdnOriginDepart.Value, AppUtility.GetEmployeeID)
                    HttpContext.Current.Session("Items") = rst.ResultSet.Tables(0)
                ElseIf (ddlDocumentID.SelectedItem.Text = "Department Transfer") And _myTable.Rows(0)("Checked_By") <> "" Then
                    txtIssuanceDepart.Text = IIf(_myTable.Rows(0).IsNull("Issue_Name"), "", _myTable.Rows(0)("Issue_Name"))
                    hdnIssuanceDepart.Value = IIf(_myTable.Rows(0).IsNull("Issue_ID"), "", _myTable.Rows(0)("Issue_ID"))
                    txtOriginDepart.Text = IIf(_myTable.Rows(0).IsNull("From_Department_name"), "", _myTable.Rows(0)("From_Department_name"))
                    hdnOriginDepart.Value = IIf(_myTable.Rows(0).IsNull("From_Department_ID"), "", _myTable.Rows(0)("From_Department_ID"))
                    pnlCollapsible_SourceDetail.Visible = False
                    gvIssueRequestSourceDetail.Visible = False
                    dgIssueDetail.Visible = True
                    pnlSourceDetail.Visible = False
                    lblIssuanceDepart.Text = "Issue To"
                    lblOriginDepart.Text = "From Department"
                    txtIssueDate.Enabled = False
                    tabMRRDetail.Visible = False
                    tabPanelFinancialSummary.Visible = False
                    imgIssueDate.Visible = False
                    txtIssuanceDepart.Visible = True
                    lblMealPeriod.Visible = False
                    ddlMealPeriod.Visible = False
                    ddlMealType.Visible = False
                    lblOriginDepart.Visible = True
                    txtOriginDepart.Visible = True
                    lblIssuanceDepart.Visible = True
                    txtIssuanceDepart.Visible = True

                ElseIf (ddlDocumentID.SelectedItem.Text = "Purchase Return") And (_myTable.Rows(0)("Checked_By") <> "" Or _myTable.Rows(0)("Checked_By") = "") Then
                    txtOriginDepart.Text = IIf(_myTable.Rows(0).IsNull("Issue_Name"), "", _myTable.Rows(0)("Issue_Name"))
                    hdnOriginDepart.Value = IIf(_myTable.Rows(0).IsNull("Issue_ID"), "", _myTable.Rows(0)("Issue_ID"))
                    txtOriginDepart.Visible = True
                    lblOriginDepart.Visible = True
                    txtOriginDepart.Enabled = False
                    lblOriginDepart.Text = "Issue To"
                    ddlDocumentID.Enabled = False
                    pnlSourceDetail.Visible = False
                    pnlCollapsible_SourceDetail.Visible = False
                    ddlExpenseType.Visible = False
                    lblExpenseTupe.Visible = False

                Else
                    txtOriginDepart.Text = IIf(_myTable.Rows(0).IsNull("Issue_Name"), "", _myTable.Rows(0)("Issue_Name"))
                    hdnOriginDepart.Value = IIf(_myTable.Rows(0).IsNull("Issue_ID"), "", _myTable.Rows(0)("Issue_ID"))
                    txtOriginDepart.Visible = True
                    lblOriginDepart.Visible = True
                    txtOriginDepart.Enabled = False
                    lblOriginDepart.Text = "Issue To"
                    ddlDocumentID.Enabled = False
                    tabMRRDetail.Visible = False

                End If

                ViewState("RecFound") = "1"

                If Me.txtMRRRef.Text.Trim.Length > 0 And Me.txtMRRRef.Text <> "0" Then
                    FillMRR()
                    FilSourceValudationRequestDetail() 'Changes by Owais'
                End If

                fillDGIssueDetail()
                fillIssueFinancialSummary()
            Else

                Alert.Show("The record does not exist.")

            End If
            'End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    Private Sub dgIssueDetail_ItemCommand(ByVal source As System.Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgIssueDetail.ItemCommand
        Dim _RetVal, _ReturnValue() As String
        Dim ddlType, ddlNature, ddlStatus As DropDownList
        Dim txtSerialNo, txtQuantity, txtItem, txtCost, txtDescription As TextBox
        Dim hdnItem As HiddenField
        Dim rfvItem, rfvQuantity As RequiredFieldValidator
        Dim _issQuantity, _MRRQuantity As Double
        Dim _insert As Boolean = False
        Dim _myTable As DataTable
        _issQuantity = 0


        Try
            Select Case e.CommandName
                Case "Insert"

                    txtItem = e.Item.FindControl("txtitem")
                    hdnItem = e.Item.FindControl("hdnItemCode")
                    ddlNature = e.Item.FindControl("Add_Nature")
                    ddlStatus = e.Item.FindControl("Add_Status")

                    txtCost = e.Item.FindControl("Add_UnitPrice")
                    txtSerialNo = e.Item.FindControl("Add_SerialNo")
                    txtQuantity = e.Item.FindControl("Add_Quantity")
                    ddlType = e.Item.FindControl("Add_Type")
                    txtDescription = e.Item.FindControl("Add_Description")

                    rfvItem = e.Item.FindControl("rfvItemAdd")
                    rfvItem.Enabled = True
                    rfvQuantity = e.Item.FindControl("rfvQuantity")
                    rfvQuantity.Enabled = True


                    Page.Validate()
                    If Page.IsValid = True Then
                        If IsItemValid(hdnItem.Value) = False Then
                            Me.lblerror.Text = "The item does not exist in the inventory."
                            Exit Sub
                        End If

                        If CDbl(txtQuantity.Text.Trim) > 0.0 Then
                            _issQuantity = txtQuantity.Text
                            lblerror.Text = ""
                        Else
                            lblerror.Text = "Quantity must be greater than 0."
                            Exit Sub
                        End If

                        'If Me.ddlIssueID.SelectedValue = "" Then
                        '    lblerror.Text = "Issue ID is required!"
                        '    Exit Sub
                        'End If

                        If Me.txtMRRRef.Text.Trim <> "0" Then

                            _myTable = _objDataDetail.SelectMRRRecord(Me.txtMRRRef.Text.Trim, hdnItem.Value)

                            If _myTable.Rows.Count = 0 Or (_myTable.Rows.Count > 0 And _myTable.Rows(0).IsNull(0)) Then
                                Me.lblerror.Text = "The item is not found in the MRR!"
                                Exit Sub
                            Else
                                _MRRQuantity = CType(_myTable.Rows(0)(0), Double)
                            End If

                            ' to get Sum(Quantity) of the item issued in previous Issue Notes of same MRR
                            _myTable = _objDataDetail.SelectIssueHistoryRecord(Me.txtMRRRef.Text.Trim, hdnItem.Value, 0)

                            If _myTable.Rows.Count > 0 Then
                                _issQuantity = _issQuantity + IIf(_myTable.Rows(0).IsNull(0), 0, _myTable.Rows(0)(0))
                            End If

                            If _issQuantity > _MRRQuantity Then
                                Me.lblerror.Text = "The item's quantity is already issued out in earlier transactions or exceeds the limit of the MRR's quantity!"
                                Exit Sub
                            End If
                        End If

                        If txtCost.Text.Trim = "0" Or txtCost.Text.Trim = "0.00" Or txtCost.Text.Trim = String.Empty Then
                            txtCost.Text = Math.Round(_objDataDetail.SelectAvgPrice(GetMDYDate(Me.txtIssueDate.Text) + " " + hdnIssueTime.Value, hdnItem.Value, Me.ddlWarehouseID.SelectedValue, DateTime.Now), 8, MidpointRounding.AwayFromZero)
                        End If

                        If txtSerialNo.Text.Trim.Length > 0 Then
                            txtQuantity.Text = 1 ' it's because Serial No. item must have 1 quantity
                        End If


                        '   Dim rst As Result = _objDataDetail.ValidateIssue(Me.txtTransactionID.Text.Trim, hdnItem.Value, txtSerialNo.Text.Trim, ddlNature.SelectedValue, ddlStatus.SelectedValue, CType(txtQuantity.Text.Trim, Double), ddlWarehouseID.SelectedValue, GetMDYDate(Me.txtIssueDate.Text) + " " + hdnIssueTime.Value)
                        Dim rst As Result = _objDataDetail.ValidateIssue(Me.txtTransactionID.Text.Trim, hdnItem.Value, txtSerialNo.Text.Trim, ddlNature.SelectedValue, ddlStatus.SelectedValue, CType(txtQuantity.Text.Trim, Double), ddlWarehouseID.SelectedValue, GetMDYDate(Me.txtIssueDate.Text) + " " + hdnIssueTime.Value)
                        If rst.IsSuccessful = False Then
                            Me.lblerror.Text = rst.Message
                            Exit Sub
                        End If

                        _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim.ToUpper
                        _objDataDetail.ItemID = hdnItem.Value
                        _objDataDetail.SerialNo = txtSerialNo.Text.Trim
                        _objDataDetail.Quantity = CDbl(txtQuantity.Text.Trim)
                        _objDataDetail.FromSiteID = Convert.ToInt64(ddlSite.SelectedValue)

                        _objDataDetail.NatureID = ddlNature.SelectedValue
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
                    dgIssueDetail.ShowFooter = True
                    dgIssueDetail.EditItemIndex = -1
                    fillDGIssueDetail()

                Case "Edit"
                    ViewState("ItemUniqueID") = CType(dgIssueDetail.DataKeys(e.Item.ItemIndex), String)
                    dgIssueDetail.ShowFooter = False
                    dgIssueDetail.EditItemIndex = e.Item.ItemIndex
                    fillDGIssueDetail()

                Case "Update"

                    ddlType = e.Item.FindControl("Edit_Type")
                    txtDescription = e.Item.FindControl("Edit_Description")

                    _objDataDetail.ID = CType(ViewState("ItemUniqueID"), Long)

                    _objDataDetail.ItemType = ddlType.SelectedValue
                    _objDataDetail.Description = txtDescription.Text

                    _RetVal = _objDataDetail.UpdateDetailRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                        Exit Sub
                    Else
                        Me.lblerror.Text = ""
                        dgIssueDetail.ShowFooter = True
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


                        Alert.Show("The record has been deleted.")
                    End If

                    Me.dgIssueDetail.ShowFooter = True
                    Me.dgIssueDetail.EditItemIndex = -1
                    Me.fillDGIssueDetail()
                    fillIssueFinancialSummary()
                    Me.lvIssueTemplate.EditIndex = -1
                    FillMRR()


            End Select

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub
    Private Sub FilSourceValudationRequestDetail()
        Dim _myTable As DataTable = CType(_objDataDetail.getIssueRequestSourceDetail(AppUtility.GetEmployeeID, txtTransactionID.Text), DataTable)
        If Not _myTable Is Nothing Then
            If Not String.IsNullOrEmpty(ViewState("QueryString")) Then ''Changes by Owais
                Dim dv = _myTable.AsEnumerable().Where(Function(r) DirectCast(r("Transaction_ID"), String) = Me.txtMRRRef.Text.ToString().Trim()).AsDataView
                gvIssueRequestSourceDetail.DataSource = dv
                gvIssueRequestSourceDetail.DataBind()
            Else
                gvIssueRequestSourceDetail.DataSource = _myTable
                gvIssueRequestSourceDetail.DataBind()
            End If
        End If
    End Sub
    Public Sub fillSites(ByVal _dt As DataTable)
        If (_dt.Rows.Count > 0) Then
            ddlSite.DataSource = _dt
            ddlSite.DataValueField = "Site_ID"
            ddlSite.DataTextField = "Site_Name"
            ddlSite.DataBind()
            ddlSite.Items.Insert(0, New ListItem("--Select--", ""))
        End If

    End Sub
    Protected Sub lvIssueTemplate_ItemCanceling(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCancelEventArgs) Handles lvIssueTemplate.ItemCanceling
        Me.lvIssueTemplate.EditIndex = -1
        FillMRR()
    End Sub
    Protected Sub lvIssueTemplate_ItemCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCommandEventArgs) Handles lvIssueTemplate.ItemCommand
        Page.Validate("lvIssueTemplate")
        If Page.IsValid = True Then
            Select Case e.CommandName
                Case "Update"
                    UpdateIssueDetail(e.CommandArgument, e.Item)
                    Exit Select
            End Select
        End If
    End Sub
    Sub UpdateIssueDetail(ByVal Item_ID As String, ByVal editItem As ListViewItem)
        Dim _RetVal, _ReturnValue() As String

        _objDataDetail = New Issue_Detail
        Dim gvSerials As GridView
        Dim ddlStatus, ddlNature, ddlItemType As DropDownList
        Dim lblQuantityRequired, lblCurrentBalanceQuantity, iblItem_ID, lblQuantityError As Label
        Dim txtIssueQuantity, txtUnitPrice As TextBox
        ddlStatus = CType(editItem.FindControl("ddlStatus"), DropDownList)
        ddlItemType = CType(editItem.FindControl("ddlType"), DropDownList)
        ddlNature = CType(editItem.FindControl("ddlItemNature"), DropDownList)
        gvSerials = CType(editItem.FindControl("gvSerials"), GridView)
        txtIssueQuantity = CType(editItem.FindControl("txtIssueQuantity"), TextBox)
        txtUnitPrice = CType(editItem.FindControl("txtUnitPrice"), TextBox)
        lblQuantityRequired = CType(editItem.FindControl("lblQuantityRequired"), Label)
        lblCurrentBalanceQuantity = CType(editItem.FindControl("lblCurrentBalanceQuantity"), Label)
        iblItem_ID = CType(editItem.FindControl("lblItemID"), Label)
        lblQuantityError = CType(editItem.FindControl("lblQuantityError"), Label)

        Dim _ds As Result = _objDataDetail.GetCheckDataDuplication(iblItem_ID.Text, txtTransactionID.Text.Trim)

        If (_ds.ResultSet.Tables(0).Rows.Count > 0) Then
            lblerror.Visible = True
            lblerror.Text = "Item Already exist in issue detail. please add another item."
            Exit Sub
        End If

        Dim lblSerial As Label
        Dim chkSerial As CheckBox

        If gvSerials.Visible = False Then
            If CDbl(txtIssueQuantity.Text.Trim) > CDbl(lblQuantityRequired.Text.Trim) Then
                'lblerror.Text = "Issue quantity must be less than or equal to the required quantity!"
                lblQuantityError.Text = "Issue quantity must be less than or equal to the required quantity!"
                Exit Sub
            End If

            If CDbl(txtIssueQuantity.Text.Trim) > CDbl(lblCurrentBalanceQuantity.Text.Trim) Then
                lblerror.Text = "Issue quantity must be less than or equal to the available quantity!"
                Exit Sub
            End If

            _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim.ToUpper
            _objDataDetail.ItemID = Item_ID
            _objDataDetail.SerialNo = ""
            _objDataDetail.Quantity = CDbl(txtIssueQuantity.Text.Trim)
            '_objDataDetail.FromSiteID = ddlSite.SelectedValue ' hdnFromSiteID.Value

            '_objDataDetail.NatureID = ddlNature.SelectedValue
            _objDataDetail.Status = ""
            _objDataDetail.ItemType = ""
            _objDataDetail.UnitPrice = CDbl(txtUnitPrice.Text.Trim)
            _objDataDetail.Description = ""

            _RetVal = _objDataDetail.InsertDetailRecord()
            _ReturnValue = _RetVal.Split(";")

            If _ReturnValue(0) = "0" Then
                lblerror.Text = _ReturnValue(1)
                Exit Sub
            Else

                Me.lblerror.Text = ""
                '' weighted avegrage method calling second time which is wrong
                '  _RetVal = _objDataDetail.UpdateAveragePrice(Me.txtTransactionID.Text, Me.GetMDYDate(Me.txtIssueDate.Text.Trim) + " " + hdnIssueTime.Value, Me.ddlWarehouseID.SelectedValue, Me.GetMDYDate(Me.txtCheckedDate.Text))
                Me.dgIssueDetail.EditItemIndex = -1
                fillDGIssueDetail() 'BindData()
                fillIssueFinancialSummary()
            End If
        Else '' for serialize 
            Me.lblerror.Text = ""

            For Each gvr As GridViewRow In gvSerials.Rows
                chkSerial = CType(gvr.Cells(0).FindControl("chkSerial"), CheckBox)
                lblSerial = CType(gvr.Cells(1).FindControl("lblSerialNo"), Label)
                If Not chkSerial Is Nothing Then
                    If chkSerial.Checked Then

                        _objDataDetail = New Issue_Detail
                        _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim.ToUpper
                        _objDataDetail.ItemID = Item_ID
                        _objDataDetail.SerialNo = lblSerial.Text
                        _objDataDetail.Quantity = 1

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
            '' weighted avegrage method calling second time which is wrong
            ' _RetVal = _objDataDetail.UpdateAveragePrice(Me.txtTransactionID.Text, Me.GetMDYDate(Me.txtIssueDate.Text.Trim) + " " + hdnIssueTime.Value, Me.ddlWarehouseID.SelectedValue, Me.GetMDYDate(Me.txtCheckedDate.Text))
            Me.dgIssueDetail.EditItemIndex = -1
            fillDGIssueDetail() 'BindData()
            fillIssueFinancialSummary()

        End If
        'End If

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
            ddlNature = CType(lvitem.FindControl("ddlItemNature"), DropDownList)
            ddlType = CType(lvitem.FindControl("ddlType"), DropDownList)
            gvSerial = CType(lvitem.FindControl("gvSerials"), GridView)
            txtIssueQuantity = CType(lvitem.FindControl("txtIssueQuantity"), TextBox)
            txtUnitPrice = CType(lvitem.FindControl("txtUnitPrice"), TextBox)
            btnUpdateButton = CType(lvitem.FindControl("UpdateButton"), Button)

            Dim IssueDate As Date = DateTime.ParseExact(Me.hdnIssueDate.Value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)

            Dim _BalanceDate() As String = Nothing

            _BalanceDate = txtIssueDate.Text.Trim.Split("/")
            _BalanceDate(0) = _BalanceDate(2) & "-" & _BalanceDate(1) & "-" & _BalanceDate(0) & " 23:59:59"
            'AvgPriceDate = _BalanceDate(0) 

            Dim dt, dtQuantity As DataTable

            Dim rst As Result = _objDataDetail.IssueTemplateDetail(CType(Me.ddlDocumentID.SelectedValue, Int64), 1, Me.txtMRRRef.Text.Trim, ddlWarehouseID.SelectedValue, "O", lblItemID.Text, _BalanceDate(0), Me.txtTransactionID.Text.Trim)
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

                    If rst.ResultSet.Tables.Count > 2 Then
                        gvSerial.DataSource = rst.ResultSet.Tables(2)
                        gvSerial.DataBind()

                    End If

                    '' If dt.Rows.Count = 1 And dt.Rows(0)("Serial_No") = "" And rst.ResultSet.Tables.Count > 2 Then
                    If rst.ResultSet.Tables.Count <= 2 Then
                        txtIssueQuantity.ReadOnly = False

                        gvSerial.Visible = False
                    Else
                        gvSerial.Visible = True
                        txtIssueQuantity.ReadOnly = True

                    End If
                    dtQuantity = rst.ResultSet.Tables(1)
                    If CDbl(dtQuantity.Rows(0)(0)) > 0.0 Then
                        lblQuantityRequired.Text = String.Format("{0:0.##}", CDbl(lblMRRQuantity.Text.Trim) - CDbl(dtQuantity.Rows(0)(0)))
                        'lblQuantityRequired.Text = String.Format("{0:0.##}", CDbl(lblMRRQuantity.Text.Trim))
                    End If

                    txtUnitPrice.Enabled = True
                    'txtUnitPrice.Text = String.Format("{0:F2}", Math.Round(_objDataDetail.SelectAvgPrice(GetMDYDate(Me.txtIssueDate.Text) + " " + hdnIssueTime.Value, lblItemID.Text.Trim, Me.ddlWarehouseID.SelectedValue, DateTime.Now), 2, MidpointRounding.AwayFromZero))
                    txtUnitPrice.Text = _objDataDetail.SelectAvgPrice(GetMDYDate(Me.txtIssueDate.Text) + " " + hdnIssueTime.Value, lblItemID.Text.Trim, Me.ddlWarehouseID.SelectedValue, DateTime.Now)
                Else
                    lblBalanceQuantity.Text = "0"
                    txtIssueQuantity.ReadOnly = True
                    gvSerial.DataBind()
                End If

                If CDbl(lblBalanceQuantity.Text) = 0.0 Or CDbl(lblQuantityRequired.Text) = 0.0 Then
                    txtIssueQuantity.ReadOnly = True

                    If CDbl(lblBalanceQuantity.Text) = 0.0 Then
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
        ddlNature = CType(parent.FindControl("ddlItemNature"), DropDownList)

        gvSerial = CType(parent.FindControl("gvSerials"), GridView)
        txtIssueQuantity = CType(parent.FindControl("txtIssueQuantity"), TextBox)
        'txtUnitPrice = CType(parent.FindControl("txtUnitPrice"), TextBox)
        btnUpdateButton = CType(parent.FindControl("UpdateButton"), Button)
        txtIssueQuantity.Text = "0"

        Dim _BalanceDate() As String = Nothing
        _BalanceDate = txtIssueDate.Text.Trim.Split("/")
        _BalanceDate(0) = _BalanceDate(2) & "-" & _BalanceDate(1) & "-" & _BalanceDate(0) & " 23:59:59"

        Dim dt, dtQuantity As DataTable
        Dim rst As Result = _objDataDetail.IssueTemplateDetail(Me.ddlDocumentID.SelectedValue, ddlNature.SelectedValue, Me.txtMRRRef.Text.Trim, ddlWarehouseID.SelectedValue, ddlStatus.SelectedValue, lblItemID.Text, _BalanceDate(0), Me.txtTransactionID.Text.Trim)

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

                If rst.ResultSet.Tables.Count > 2 Then
                    gvSerial.DataSource = rst.ResultSet.Tables(2)
                    gvSerial.DataBind()
                End If


                If rst.ResultSet.Tables.Count <= 2 Then
                    txtIssueQuantity.ReadOnly = False
                    gvSerial.Visible = False

                Else
                    txtIssueQuantity.ReadOnly = True
                    gvSerial.Visible = True

                End If

                dtQuantity = rst.ResultSet.Tables(1)
                If CDbl(dtQuantity.Rows(0)(0)) > 0.0 Then
                    lblQuantityRequired.Text = String.Format("{0:0.##}", CDbl(lblMRRQuantity.Text.Trim) - CDbl(dtQuantity.Rows(0)(0)))
                End If
            Else
                lblBalanceQuantity.Text = "0"
                txtIssueQuantity.ReadOnly = True
                gvSerial.DataBind()
            End If

            If CDbl(lblBalanceQuantity.Text) = 0.0 Or CDbl(lblQuantityRequired.Text) = 0.0 Then
                txtIssueQuantity.ReadOnly = True
                If CDbl(lblBalanceQuantity.Text) = 0.0 Then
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
    Protected Sub ddlItemNature_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim parent As Control = CType(sender, DropDownList).NamingContainer
        Dim lblBalanceQuantity, lblItemID, lblQuantityRequired, lblMRRQuantity As Label
        Dim ddlStatus, ddlNature As DropDownList
        Dim gvSerial As GridView
        Dim txtIssueQuantity As TextBox

        Dim btnUpdateButton As Button
        lblBalanceQuantity = CType(parent.FindControl("lblCurrentBalanceQuantity"), Label)
        lblMRRQuantity = CType(parent.FindControl("lblMRRQuantity"), Label)
        lblQuantityRequired = CType(parent.FindControl("lblQuantityRequired"), Label)
        lblItemID = CType(parent.FindControl("lblItemID"), Label)
        ddlStatus = CType(parent.FindControl("ddlStatus"), DropDownList)
        ddlNature = CType(parent.FindControl("ddlItemNature"), DropDownList)
        gvSerial = CType(parent.FindControl("gvSerials"), GridView)
        txtIssueQuantity = CType(parent.FindControl("txtIssueQuantity"), TextBox)
        btnUpdateButton = CType(parent.FindControl("UpdateButton"), Button)
        txtIssueQuantity.Text = "0"
        Dim dt, dtQuantity As DataTable
        Dim _BalanceDate() As String = Nothing

        _BalanceDate = txtIssueDate.Text.Trim.Split("/")
        _BalanceDate(0) = _BalanceDate(2) & "-" & _BalanceDate(1) & "-" & _BalanceDate(0) & " 23:59:59"

        Dim rst As Result = _objDataDetail.IssueTemplateDetail(Me.ddlDocumentID.SelectedValue, ddlNature.SelectedValue, Me.txtMRRRef.Text.Trim, ddlWarehouseID.SelectedValue, ddlStatus.SelectedValue, lblItemID.Text, _BalanceDate(0), Me.txtTransactionID.Text.Trim)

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

                If rst.ResultSet.Tables.Count > 2 Then
                    gvSerial.DataSource = rst.ResultSet.Tables(2)
                    gvSerial.DataBind()
                End If



                If rst.ResultSet.Tables.Count <= 2 Then
                    txtIssueQuantity.ReadOnly = False
                    gvSerial.Visible = False

                Else
                    txtIssueQuantity.ReadOnly = True
                    gvSerial.Visible = True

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

            If CDbl(lblBalanceQuantity.Text) = 0.0 Or CDbl(lblQuantityRequired.Text) = 0.0 Then
                txtIssueQuantity.ReadOnly = True
                If CDbl(lblBalanceQuantity.Text) = 0.0 Then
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

    End Sub
    Private Sub fillIssueFinancialSummary()
        Dim IssueDate As Date = DateTime.ParseExact(Me.txtIssueDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
        Dim _myTable As DataTable = CType(_objDataDetail.IssueFinancialSummary(IssueDate, Me.txtTransactionID.Text.Trim), DataTable)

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
                    'TabIssue.ActiveTabIndex = tabIssueDetail.TabIndex
                    TabIssue.ActiveTabIndex = tabMRRDetail.TabIndex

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

    <WebMethod()> _
   <Script.Services.ScriptMethod()> Public Shared Function GetItemList( _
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
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Name") + "  ---  " + dvr.Item("Item_ID"), dvr.Item("Item_ID")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function
    Public Sub txtitem_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim footerIndex As Integer = Me.dgIssueDetail.Controls(0).Controls.Count - 1
        Dim hdnItemCode As HiddenField


        Dim lblMeasurementUnit As Label = CType(Me.dgIssueDetail.Controls(0).Controls(footerIndex).FindControl("lblMeasurementUnit"), Label)

        hdnItemCode = CType(Me.dgIssueDetail.Controls(0).Controls(footerIndex).FindControl("hdnItemCode"), HiddenField)


        If CType(sender, TextBox).Text.Trim = String.Empty Then
            Exit Sub
        End If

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
        Dim _obj As New Issue_Detail()
        dt = HttpContext.Current.Session("Items")

        If dt Is Nothing Then
            If txtMRRRef.Text.Trim = "0" Then
                '' show all items
                dt = _obj.GetItemMasterData("").Tables(0)
            Else
                'show only MRR items
                dt = _obj.GetMRRItemData(txtMRRRef.Text.Trim).Tables(0)
            End If
            HttpContext.Current.Session("Items") = dt
        End If

        Dim foundRows As DataRow() = dt.Select("Item_ID='" & ItemID & "'", "", DataViewRowState.OriginalRows)

        If foundRows.Length <= 0 Then
            Return False
        Else
            Return True
        End If

    End Function
    Protected Sub btnAvgUnitPrice_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAvgUnitPrice.Click

        Dim _ReturnValue(), _RetVal As String

        _RetVal = _objDataDetail.UpdateAveragePrice(Me.txtTransactionID.Text, Me.GetMDYDate(Me.txtIssueDate.Text.Trim) + " " + hdnIssueTime.Value, Me.ddlWarehouseID.SelectedValue, Me.GetMDYDate(Me.txtCheckedDate.Text))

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
    Protected Sub dgIssueDetail_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.DataGridItemEventArgs) Handles dgIssueDetail.ItemDataBound
        'If e.Item.ItemType = ListItemType.Footer Then
        '    Dim Add_Status As DropDownList = e.Item.FindControl("Add_Status")
        '    Add_Status.SelectedValue = "O"
        'End If
    End Sub
    Public Function CreateIssueItemDetailTable() As DataTable
        Dim dt As New DataTable
        dt.Columns.Add("SNo")
        dt.Columns.Add("Item_ID")
        dt.Columns.Add("Item Name")
        dt.Columns.Add("Description")
        dt.Columns.Add("Serial_No")
        dt.Columns.Add("Available_Quantity")
        dt.Columns.Add("Quantity")
        dt.Columns.Add("Measurement_Type")
        dt.Columns.Add("UnitPrice")
        dt.Columns.Add("Type")

        dt.Columns.Add("Nature")
        dt.Columns.Add("Status")
        dt.Columns.Add("UniqueID")

        Return dt

    End Function

    <WebMethod()> _
        <Script.Services.ScriptMethod()> _
    Public Shared Function GetEmployeeList( _
    ByVal prefixText As String, _
    ByVal count As Integer) As String()
        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("EmployeeList")

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView

            dv.RowFilter = "EMP_Name like  '%" & prefixText & "%' OR USER_ID Like '%" & prefixText & "%'"


            dv.Sort = "EMP_Name Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("EMP_Name") + " | " + dvr.Item("USER_ID"), dvr.Item("USER_ID")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function
    Function IsSentToValid(ByVal SentTo As String) As Boolean
        Dim dt As DataTable
        dt = HttpContext.Current.Session("EmployeeList")

        Dim foundRows As DataRow() = dt.Select("USER_ID='" & SentTo & "'", "", DataViewRowState.OriginalRows)

        If foundRows.Length <= 0 Then
            Return False
        Else
            Return True
        End If
    End Function
    Private Sub SendEmailCode(emailTo As String, emailCC As String, transid As String, Action As String)
        Dim _Mail As New MailMessage("no-reply@" & ConfigurationManager.AppSettings("EmailDomain").ToString(), emailTo)
        Dim _Smtp As New SmtpClient()
        _Mail.Subject = ((Action & " - " & "Issue - ID " & transid & " - ") + AppUtility.GetEmployeeName)
        _Mail.IsBodyHtml = True
        _Mail.Body = "Issue - ID " & transid & " arrived into your account for necessary action.<br/><br/> <i> Note: This is a system generated email.</i> "
        _Mail.Priority = MailPriority.Normal
        If emailCC <> String.Empty Then
            _Mail.CC.Add(emailCC)
        End If
        _Smtp.Send(_Mail)
    End Sub
    Protected Sub ddlDocumentID_SelectedIndexChanged(sender As Object, e As EventArgs)
        ddlWarehouseID.SelectedValue = String.Empty
        txtIssuanceDepart.Text = String.Empty
        txtOriginDepart.Text = String.Empty
        hdnOriginDepart.Value = String.Empty
        hdnIssuanceDepart.Value = String.Empty
        txtItemSearch.Text = String.Empty
        hdnItemSearch.Value = String.Empty
        lblnopqty.Text = String.Empty
        lblnQty.Text = String.Empty
        txtTransfertqty.Text = String.Empty
        If (ddlDocumentID.SelectedItem.Text = "Department Transfer") Then
            DepartmentTransafer()

        ElseIf (ddlDocumentID.SelectedItem.Text = "Purchase Return") Then

            PurchaseReturn()
        Else
            Issueance()

        End If
    End Sub
    Protected Sub ddlWarehouseID_SelectedIndexChanged(sender As Object, e As EventArgs)

        If Not String.IsNullOrEmpty(ddlWarehouseID.SelectedValue) Then

            rfvIssuanceDepart.Enabled = False
            rfvItemSearch.Enabled = False
            Page.Validate("Search")
            If Page.IsValid Then

                If ddlDocumentID.SelectedItem.Text = "Department Transfer" Then
                    Dim rst As Result = _objDataDetail.GetIssuanceDetailasperDeparment(ddlWarehouseID.SelectedValue, GetMDYDate(Me.txtIssueDate.Text), hdnOriginDepart.Value, AppUtility.GetEmployeeID)
                    HttpContext.Current.Session("Items") = rst.ResultSet.Tables(0)
                    txtItemSearch.Text = String.Empty
                    hdnItemSearch.Value = String.Empty
                    lblnopqty.Text = String.Empty
                    lblnQty.Text = String.Empty
                    lblUoM.Text = String.Empty
                    lblTolRecQty.Text = String.Empty
                    txtTransfertqty.Text = String.Empty
                Else
                    HttpContext.Current.Session("Items") = Nothing
                End If

                If ddlDocumentID.SelectedItem.Text = "Purchase Return" Then

                    txtItemPRSearch.Text = String.Empty
                    hdnItemPRSearch.Value = String.Empty
                    lblnQty.Text = String.Empty
                    lblUoM.Text = String.Empty
                    txtTransfertqty.Text = String.Empty
                    lblTolRecQty.Text = String.Empty
                    lblRemainqty.Text = String.Empty
                    Dim _ds1 As DataSet = _objDataDetail.GetReceiptData(AppUtility.GetEmployeeID, hdnOriginDepart.Value, GetMDYDate(txtIssueDate.Text))
                    Session("ReceiptList") = _ds1.Tables(0)
                Else
                    HttpContext.Current.Session("PRItems") = Nothing
                End If

            Else
                rfvIssuanceDepart.Enabled = True
                rfvItemSearch.Enabled = True
                txtItemSearch.Text = String.Empty
                hdnItemSearch.Value = String.Empty
                txtItemPRSearch.Text = String.Empty
                hdnItemPRSearch.Value = String.Empty
                lblnopqty.Text = String.Empty
                lblnQty.Text = String.Empty
                lblUoM.Text = String.Empty
                txtTransfertqty.Text = String.Empty
                Me.ddlWarehouseID.SelectedIndex = 0
                HttpContext.Current.Session("Items") = Nothing
                HttpContext.Current.Session("PRItems") = Nothing
            End If
        End If

    End Sub
    Protected Sub btnSearchItem_Click(sender As Object, e As EventArgs)
        Dim _issDate() As String
        Dim _myDt As DataTable

        rfvIssuanceDepart.Enabled = True
        rfvItemSearch.Enabled = True
        rfvWarehouseID.Enabled = True
        rfvOriginDepart.Enabled = True

        Page.Validate("Search")

        If Page.IsValid Then

            Dim OpeningStock As Decimal = txtOpeningStock.Text
            Dim StockQty As Decimal = txtStockQty.Text
            If (txtTransfertqty.Text = "" Or txtTransfertqty.Text = "0.00") Then
                lblerror.Text = "Please enter Transfer Quantity and click Add Item."
                Return
                Exit Sub
            End If

            If (txtTransfertqty.Text > (OpeningStock + StockQty)) Then
                lblerror.Text = "Transfer Quantity cannot exceed Opening quantity + Issued quantity."
                Return
                Exit Sub
            End If

            If hdnOriginDepart.Value = hdnIssuanceDepart.Value Then
                lblerror.Text = "From and To Department can not be same."
                Return
                Exit Sub
            End If

            _issDate = txtIssueDate.Text.Split("/")
            _issDate(0) = _issDate(2) & "-" & _issDate(1) & "-" & _issDate(0)

            If CDate(_issDate(0)) > Now Then
                Me.lblerror.Text = "Return Date must be less than or equal to current date."
                Exit Sub
            Else
                Me.lblerror.Text = ""
            End If

            Dim _dtTemp As Result = getFinancialDate(CDate(_issDate(0)))

            If Not (CDate(_issDate(0)) >= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("Start_Date")) And CDate(_issDate(0)) <= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("End_Date"))) Then
                Me.lblerror.Visible = True
                Me.lblerror.Text = "Return Date must be within the financial year period."
                Exit Sub
            Else
                Me.lblerror.Text = ""
            End If

            Dim rst3 As Result = _objDataDetail.MONTHCHECKBYUSERDETAIL(_issDate(0), hdnProperty_ID.Value)


            If rst3.ResultSet.Tables(0).Rows.Count > 0 Then
                Me.lblerror.Text = "Please note month of the Receipt Date has been closed, please enter valid Receipt Date."
                Return
            ElseIf rst3.ResultSet.Tables(1).Rows.Count > 0 And Convert.ToInt32(rst3.ResultSet.Tables(1).Rows(0)("StatusCheck")) <> 1 Then

                Me.lblerror.Text = "Please note previous month of the Return Date is not yet closed, Please close previous month prior to making new month's issuance."
                Return
            End If
            ''comment out on HG request to allow back dated transaction

            '_myDt = _objDataDetail.GetTransactionDateMax(ddlWarehouseID.SelectedValue, ddlDocumentID.SelectedValue)

            'If _myDt.Rows.Count > 0 Then
            '    If _myDt.Rows(0).IsNull(0) = False Then
            '        If CDate(_issDate(0)) = CDate(DateTime.Now.Date) Or CDate(_issDate(0)) <> CDate(_myDt.Rows(0)(0)).Date Then
            '            _issDate(0) = _issDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())
            '        Else
            '            _issDate(0) = _issDate(0) + " " + String.Format("{0:HH:mm:ss}", CDate(_myDt.Rows(0)(0)).AddSeconds(40))
            '        End If

            '        If (CDate(_issDate(0)) >= CDate(_dtTemp.Rows(0)("Start_Date"))) Then

            '            If CDate(_issDate(0)).Date < CDate(_myDt.Rows(0)(0)).Date Then
            '                Me.lblerror.Text = "Issue Date must be greater than or equal to the last Issue Date i.e (" & CDate(_myDt.Rows(0)(0)).ToString("dd/MM/yyyy") & ")."
            '                Exit Sub
            '            Else
            '                Me.lblerror.Text = ""
            '            End If
            '        End If
            '    Else
            '        _issDate(0) = _issDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())
            '    End If
            'Else
            _issDate(0) = _issDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())
            'End If

            hdnIssueDate.Value = String.Format("{0:dd/MM/yyyy}", CDate(_issDate(0)))
            hdnIssueTime.Value = String.Format("{0:HH:mm:ss}", CDate(_issDate(0)))
            Dim rst As Result = _objDataDetail.GenerateIssuenoteforTranfer(_issDate(0), ddlDocumentID.SelectedValue, User.Identity.Name, hdnIssuanceDepart.Value, ddlWarehouseID.SelectedValue, hdnItemSearch.Value, txtTransfertqty.Text, 0, hdnOriginDepart.Value, txtTransactionID.Text, ddlExpenseType.SelectedValue)
            If (rst.IsSuccessful = True) Then
                txtTransactionID.Text = _objDataDetail.Transaction_ID

                TabIssue.Visible = True
                TabIssue.ActiveTabIndex = 0
            Else
                lblerror.Text = rst.Message
            End If
            ViewState("RecFound") = "1"
            fillDGIssueDetail()
            tabMRRDetail.Visible = False
            tabPanelFinancialSummary.Visible = False
            imgIssueDate.Visible = False
        End If
    End Sub
    Protected Sub txtItemSearch_TextChanged(sender As Object, e As EventArgs)
        If Not String.IsNullOrEmpty(txtItemSearch.Text) Then
            Dim rst As Result = _objDataDetail.GetIssuanceDetailasperDeparmentbyItemID(hdnItemSearch.Value, ddlWarehouseID.SelectedValue, GetMDYDate(Me.txtIssueDate.Text), hdnOriginDepart.Value, AppUtility.GetEmployeeID, hdnReceiptItemDetailID.Value)
            If (rst.ResultSet.Tables(0).Rows.Count() > 0) Then
                lblnopqty.Text = String.Format("{0:N2}", Double.Parse(rst.ResultSet.Tables(0).Rows(0)("Current_Month_Opening_Stock")))
                lblnQty.Text = String.Format("{0:N2}", Double.Parse(rst.ResultSet.Tables(0).Rows(0)("Issue_Quantity")))
                lblUoM.Text = rst.ResultSet.Tables(0).Rows(0)("Measurement_Type").ToString().Trim()
                txtOpeningStock.Text = rst.ResultSet.Tables(0).Rows(0)("Current_Month_Opening_Stock")
                txtStockQty.Text = rst.ResultSet.Tables(0).Rows(0)("Issue_Quantity")
            End If
        Else
            lblnopqty.Text = String.Empty
            lblnQty.Text = String.Empty
            lblUoM.Text = String.Empty
        End If
    End Sub
    Private Sub sendMail(ByVal TransactionID As String)
        Try

            Dim Prefix As String = TransactionID.Substring(0, 3)
            If (Prefix = "PSL") Then
                CompanyName = "Pakistan Services Limited"
            Else
                CompanyName = "Hashwani Hotels Limited"
            End If



            Dim EmailAddress, CcEmail, Subject As String
            CcEmail = ""
            Dim IsSuccessfull As Integer
            Dim rst As Result = _objDataDetail.GetEmailtable(Me.txtSendTo.Text, AppUtility.GetEmployeeID, 0, 0, "IN", txtTransactionID.Text.Trim)
            Dim rst1 As Result = _objDataDetail.GetItemDetail(txtTransactionID.Text.Trim)
            If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                Me.lblerror.Visible = True
                Me.lblerror.Text = "Email Address is not exist."
                Exit Sub


            Else
                If rst.ResultSet.Tables(1).Rows.Count = 0 Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Email Address is not exist."
                    Exit Sub
                End If
                EmailAddress = rst.ResultSet.Tables(0).Rows(0)(0).ToString()
                CcEmail = rst.ResultSet.Tables(1).Rows(0)(0).ToString()
            End If


            TransactionID = TransactionID
            Subject = Prefix & "-P2P-" & "Transfer" & "-" & TransactionID
            Me.lblerror.Text = ""

            IsSuccessfull = SendEmailToAllApproval(EmailAddress, Subject, TransactionID, 0, rst1.ResultSet.Tables(0).Rows(0)("Item_name"), CcEmail)
            If IsSuccessfull = 1 Then
                '  AMRBO.InsertEmailLogs(AMRFormID, TransactionID, AppUtility.GetEmployeeID, EmailAddress, "E", "E")
            End If

        Catch ex As Exception

            Me.lblerror.Text = "SMTP problem , email is not sent!"
        End Try

    End Sub
    Protected Sub txtOriginDepart_TextChanged(sender As Object, e As EventArgs)

        If Not String.IsNullOrEmpty(txtOriginDepart.Text) Then

            rfvIssuanceDepart.Enabled = False
            rfvItemSearch.Enabled = False
            rfvWarehouseID.Enabled = False
            Page.Validate("Search")

            If Page.IsValid Then

                If (ddlDocumentID.SelectedItem.Text = "Department Transfer" And ddlDocumentID.SelectedValue = "55") Then

                    Dim rst As Result = _objDataDetail.GetIssuanceDetailasperDeparment(ddlWarehouseID.SelectedValue, GetMDYDate(Me.txtIssueDate.Text), hdnOriginDepart.Value, AppUtility.GetEmployeeID)
                    HttpContext.Current.Session("Items") = rst.ResultSet.Tables(0)
                    txtItemSearch.Text = String.Empty
                    hdnItemSearch.Value = String.Empty
                    lblnopqty.Text = String.Empty
                    lblnQty.Text = String.Empty
                    lblUoM.Text = String.Empty
                    txtTransfertqty.Text = String.Empty
                    lblTolRecQty.Text = String.Empty

                ElseIf (ddlDocumentID.SelectedItem.Text = "Purchase Return" And ddlDocumentID.SelectedValue = "7") Then

                    Dim _ds1 As DataSet = _objDataDetail.GetReceiptData(AppUtility.GetEmployeeID, hdnOriginDepart.Value, GetMDYDate(txtIssueDate.Text))
                    Session("ReceiptList") = _ds1.Tables(0)
                    txtItemSearch.Text = String.Empty
                    hdnItemSearch.Value = String.Empty
                    lblnopqty.Text = String.Empty
                    lblnQty.Text = String.Empty
                    lblUoM.Text = String.Empty
                    txtReceiptID.Text = String.Empty
                    hdnReceiptID.Value = String.Empty
                    txtItemSearch.Text = String.Empty
                    hdnItemPRSearch.Value = String.Empty
                    txtTransfertqty.Text = String.Empty
                    lblTolRecQty.Text = String.Empty
                    dgIssueDetail.DataSource = Nothing
                    dgIssueDetail.DataBind()

                ElseIf (ddlDocumentID.SelectedItem.Text <> "Purchase Return") Then

                    lblExpenseTupe.Visible = True
                    ddlExpenseType.Visible = True
                    rfvWarehouseID.Enabled = True
                    Dim Expe As Result = _objDataDetail.GetExpenseType(hdnOriginDepart.Value, ddlIssueTypeID.SelectedValue)
                    ddlExpenseType.DataSource = Expe.ResultSet.Tables(0)
                    ddlExpenseType.DataTextField = "Expenditure_Type_Name"
                    ddlExpenseType.DataValueField = "Expenditure_Type_ID"
                    ddlExpenseType.DataBind()
                    If (Expe.ResultSet.Tables(1).Rows(0)("Project") = True) Then
                        ddlExpenseType.SelectedValue = 1
                    Else
                        ddlExpenseType.SelectedValue = 2
                    End If

                Else
                    HttpContext.Current.Session("Items") = Nothing
                    Session("ReceiptList") = Nothing
                End If
            Else
                rfvIssuanceDepart.Enabled = True
                rfvItemSearch.Enabled = True
                txtItemSearch.Text = String.Empty
                hdnItemSearch.Value = String.Empty
                hdnOriginDepart.Value = String.Empty
                lblnopqty.Text = String.Empty
                lblnQty.Text = String.Empty
                lblUoM.Text = String.Empty
                txtTransfertqty.Text = String.Empty
                HttpContext.Current.Session("Items") = Nothing
            End If

        End If
        'If (ddlDocumentID.SelectedItem.Text <> "Purchase Return") Then

        '    lblExpenseTupe.Visible = True
        '    ddlExpenseType.Visible = True
        '    Dim Expe As Result = _objDataDetail.GetExpenseType(hdnOriginDepart.Value, ddlIssueTypeID.SelectedValue)
        '    ddlExpenseType.DataSource = Expe.ResultSet.Tables(0)
        '    ddlExpenseType.DataTextField = "Expenditure_Type_Name"
        '    ddlExpenseType.DataValueField = "Expenditure_Type_ID"
        '    ddlExpenseType.DataBind()
        '    If (Expe.ResultSet.Tables(1).Rows(0)("Project") = True) Then
        '        ddlExpenseType.SelectedValue = 1
        '    Else
        '        ddlExpenseType.SelectedValue = 2
        '    End If

        'End If
    End Sub
    Protected Sub btnSearchPRItem_Click(sender As Object, e As EventArgs)

        Dim _issDate() As String
        Dim _myDt As DataTable

        rfvItemPRSearch.Enabled = True
        rfvWarehouseID.Enabled = True
        rfvOriginDepart.Enabled = True

        Page.Validate("Search")

        If Page.IsValid Then

            Dim StockQty As Decimal = lblnQty.Text

            Dim TolRecQty As Decimal = lblTolRecQty.Text
            If (txtTransfertqty.Text = "" Or txtTransfertqty.Text = "0.00") Then
                lblerror.Text = "Please enter Return Quantity and click Add Item."
                Return
                Exit Sub
            End If

            If (txtTransfertqty.Text > (StockQty)) Then
                lblerror.Text = "Return quantity cannot exceed Stock quantity."
                Return
                Exit Sub
            End If
            Dim TransferQty As Decimal = txtTransfertqty.Text
            Dim PreviousQty As Decimal = hdnPreviousQty.Value
            If (txtTransfertqty.Text > (TolRecQty) Or (TransferQty + PreviousQty) > (TolRecQty)) Then
                lblerror.Text = "Return quantity cannot exceed remaining quantity."
                Return
                Exit Sub
            End If

            _issDate = txtIssueDate.Text.Split("/")
            _issDate(0) = _issDate(2) & "-" & _issDate(1) & "-" & _issDate(0)

            If CDate(_issDate(0)) > Now Then
                Me.lblerror.Text = "Return Date must be less than or equal to current date."
                Exit Sub
            Else
                Me.lblerror.Text = ""
            End If

            Dim _dtTemp As Result = getFinancialDate(CDate(_issDate(0)))

            If Not (CDate(_issDate(0)) >= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("Start_Date")) And CDate(_issDate(0)) <= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("End_Date"))) Then
                Me.lblerror.Visible = True
                Me.lblerror.Text = "Return Date must be within the financial year period."
                Exit Sub
            Else
                Me.lblerror.Text = ""
            End If

            Dim rst3 As Result = _objDataDetail.MONTHCHECKBYUSERDETAIL(_issDate(0), hdnProperty_ID.Value)

            If rst3.ResultSet.Tables(0).Rows.Count > 0 Then
                Me.lblerror.Text = "Please note month of the Return Date has been closed, please enter valid Return Date."
                Return
            ElseIf rst3.ResultSet.Tables(1).Rows.Count > 0 And Convert.ToInt32(rst3.ResultSet.Tables(1).Rows(0)("StatusCheck")) <> 1 Then

                Me.lblerror.Text = "Please note previous month of the Return Date is not yet closed, Please close previous month prior to making new month's issuance."
                Return
            End If
            ''comment out on HG request to allow back dated transaction
            '_myDt = _objDataDetail.GetTransactionDateMax(ddlWarehouseID.SelectedValue, ddlDocumentID.SelectedValue)

            'If _myDt.Rows.Count > 0 Then
            '    If _myDt.Rows(0).IsNull(0) = False Then
            '        If CDate(_issDate(0)) = CDate(DateTime.Now.Date) Or CDate(_issDate(0)) <> CDate(_myDt.Rows(0)(0)).Date Then
            '            _issDate(0) = _issDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())
            '        Else
            '            _issDate(0) = _issDate(0) + " " + String.Format("{0:HH:mm:ss}", CDate(_myDt.Rows(0)(0)).AddSeconds(40))
            '        End If

            '        If (CDate(_issDate(0)) >= CDate(_dtTemp.Rows(0)("Start_Date"))) Then

            '            If CDate(_issDate(0)).Date < CDate(_myDt.Rows(0)(0)).Date Then
            '                Me.lblerror.Text = "Issue Date must be greater than or equal to the last Issue Date i.e (" & CDate(_myDt.Rows(0)(0)).ToString("dd/MM/yyyy") & ")."
            '                Exit Sub
            '            Else
            '                Me.lblerror.Text = ""
            '            End If
            '        End If
            '    Else
            '        _issDate(0) = _issDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())
            '    End If
            'Else

            _issDate(0) = _issDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())
            'End If

            hdnIssueDate.Value = String.Format("{0:dd/MM/yyyy}", CDate(_issDate(0)))
            hdnIssueTime.Value = String.Format("{0:HH:mm:ss}", CDate(_issDate(0)))
            Dim rst As Result = _objDataDetail.GenerateIssueNotePurchaseTransfer(GetMDYDate(Me.txtIssueDate.Text), ddlDocumentID.SelectedValue, User.Identity.Name, hdnOriginDepart.Value, ddlWarehouseID.SelectedValue, hdnItemPRSearch.Value, Convert.ToDecimal(txtTransfertqty.Text), 0, txtTransactionID.Text, ddlExpenseType.SelectedValue, hdnReceiptID.Value, hdnReceiptItemDetailID.Value)

            If (rst.IsSuccessful = True) Then
                txtTransactionID.Text = _objDataDetail.Transaction_ID

                TabIssue.Visible = True
                tabPanelFinancialSummary.Visible = True
                TabIssue.ActiveTabIndex = 0
            Else
                lblerror.Text = rst.Message
            End If
            ViewState("RecFound") = "1"

            fillDGIssueDetail()
            fillIssueFinancialSummary()

            lblnQty.Text = String.Empty
            lblUoM.Text = String.Empty
            txtTransfertqty.Text = String.Empty
            hdnItemPRSearch.Value = String.Empty
            txtItemPRSearch.Text = String.Empty
            lblTolRecQty.Text = "0.00"

            tabMRRDetail.Visible = False
            tabPanelFinancialSummary.Visible = False
            imgIssueDate.Visible = False
            txtReceiptID.Enabled = False

        End If
    End Sub
    Protected Sub txtItemPRSearch_TextChanged(sender As Object, e As EventArgs)
        If Not String.IsNullOrEmpty(txtItemPRSearch.Text) Then
            Dim rst As Result = _objDataDetail.GetIssuanceDetailPurchaseReturnbyItemID(hdnItemPRSearch.Value, ddlWarehouseID.SelectedValue, GetMDYDate(Me.txtIssueDate.Text), AppUtility.GetEmployeeID, hdnReceiptID.Value, hdnReceiptItemDetailID.Value)
            If (rst.ResultSet.Tables(0).Rows.Count() > 0) Then
                lblnQty.Text = String.Format("{0:N2}", Double.Parse(rst.ResultSet.Tables(0).Rows(0)("Stock_Quantity")))

                lblRecQty.Text = "Rec Qty"
                lblTolRecQty.Text = String.Format("{0:N2}", Double.Parse(rst.ResultSet.Tables(0).Rows(0)("ReceiptQty")))
                lblRemaining.Text = "Remaining Qty"
                lblRemainqty.Text = String.Format("{0:N2}", Double.Parse(rst.ResultSet.Tables(0).Rows(0)("ReceiptQty"))) - String.Format("{0:N2}", Double.Parse(rst.ResultSet.Tables(0).Rows(0)("PreviousQty")))
                lblRecQty.Visible = True
                lblTolRecQty.Visible = True
                lblRemaining.Visible = True
                lblRemainqty.Visible = True
                lblUoM.Text = rst.ResultSet.Tables(0).Rows(0)("Measurement_Type").ToString().Trim()
                txtTransfertqty.Text = rst.ResultSet.Tables(0).Rows(0)("Issued_Quantity")
                hdnPreviousQty.Value = String.Format("{0:N2}", Double.Parse(rst.ResultSet.Tables(0).Rows(0)("PreviousQty")))
            End If
        Else
            lblnQty.Text = String.Empty
            lblUoM.Text = String.Empty
            txtTransfertqty.Text = String.Empty
        End If
    End Sub
    Function SendEmailToAllApproval(ToEmail As String, subject As String, TransactionID As String, ByVal ActionText As String, ByVal ItemDetail As String, Optional ByVal CcEmail As String = Nothing) As Integer
        Try
            Dim MailBody(30) As String

            MailBody(0) = "A Transfer Issue Note has been generated. Details are as follows."
            MailBody(1) = "IN No."
            MailBody(2) = TransactionID

            MailBody(3) = "Transfer Date: "
            MailBody(4) = txtIssueDate.Text



            MailBody(5) = "From Department:"
            MailBody(6) = txtOriginDepart.Text

            MailBody(7) = "To Department: "
            MailBody(8) = txtIssuanceDepart.Text
            MailBody(9) = "Store: "
            MailBody(10) = ddlWarehouseID.SelectedItem.Text

            MailBody(11) = "Item Detail:"
            MailBody(12) = ItemDetail

            MailBody(17) = "Please click following link to view details of your Issue Note:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + " > " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "</a>"
            MailBody(18) = CompanyName
            Dim EmailFormating As EmailFormating = New EmailFormating
            EmailFormating.SendEmail(ToEmail, subject, MailBody, 10, CcEmail)
            Return 1
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Protected Sub txtReceiptID_TextChanged(sender As Object, e As EventArgs)

        If Not String.IsNullOrEmpty(hdnReceiptID.Value) Then

            Dim _issDate() As String

            _issDate = txtIssueDate.Text.Split("/")
            _issDate(0) = _issDate(2) & "-" & _issDate(1) & "-" & _issDate(0)

            If CDate(_issDate(0)) > Now Then
                Me.lblerror.Text = "Return Date must be less than or equal to current date."
                Exit Sub
            Else
                Me.lblerror.Text = ""
            End If

            Dim _dtTemp As Result = getFinancialDate(CDate(_issDate(0)))

            If Not (CDate(_issDate(0)) >= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("Start_Date")) And CDate(_issDate(0)) <= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("End_Date"))) Then
                Me.lblerror.Visible = True
                Me.lblerror.Text = "Return Date must be within the financial year period."
                Exit Sub
            Else
                Me.lblerror.Text = ""
            End If

            Dim rst3 As Result = _objDataDetail.MONTHCHECKBYUSERDETAIL(_issDate(0), hdnProperty_ID.Value)

            If rst3.ResultSet.Tables(0).Rows.Count > 0 Then
                Me.lblerror.Text = "Please note month of the Return Date has been closed, please enter valid Return Date."
                Return
            ElseIf rst3.ResultSet.Tables(1).Rows.Count > 0 And Convert.ToInt32(rst3.ResultSet.Tables(1).Rows(0)("StatusCheck")) <> 1 Then

                Me.lblerror.Text = "Please note previous month of the Return Date is not yet closed, Please close previous month prior to making new month's issuance."
                Return
            End If

            Dim rst As Result = _objDataDetail.GetIssuanceDetailPurchaseReturn(GetMDYDate(Me.txtIssueDate.Text), AppUtility.GetEmployeeID, hdnReceiptID.Value)
            HttpContext.Current.Session("PRItems") = rst.ResultSet.Tables(0)

            ddlWarehouseID.SelectedValue = rst.ResultSet.Tables(1).Rows(0)("Warehouse_ID").ToString()

            txtItemPRSearch.Text = String.Empty
            hdnItemPRSearch.Value = String.Empty
            lblnQty.Text = String.Empty
            lblUoM.Text = String.Empty
            txtTransfertqty.Text = String.Empty
            lblTolRecQty.Text = String.Empty
            lblerror.Text = String.Empty
            imgIssueDate.Visible = False
            lblRemainqty.Text = String.Empty

        Else
            lblerror.Text = "Please select Receipt ID from list."
            Return
        End If

    End Sub
    Protected Sub txtIssueDate_TextChanged(sender As Object, e As EventArgs)
        Dim _ds1 As DataSet = _objDataDetail.GetReceiptData(AppUtility.GetEmployeeID, IIf(hdnOriginDepart.Value = "", 0, hdnOriginDepart.Value), GetMDYDate(txtIssueDate.Text))
        Session("ReceiptList") = _ds1.Tables(0)
    End Sub

#End Region

#Region "ContentHideNShow"

    Private Sub DepartmentTransafer()
        pnlCollapsible_SourceDetail.Visible = False
        gvIssueRequestSourceDetail.Visible = False
        lblIssuanceDepart.Visible = True
        lblIssueType.Visible = True
        ddlIssueTypeID.Visible = True
        lblWarehouse.Visible = True
        ddlWarehouseID.Visible = True
        ddlWarehouseID.Enabled = False
        Me.ddlIssueTypeID.SelectedIndex = 3
        btnLoadItems.Visible = False
        lblAddItem.Visible = True
        txtItemSearch.Visible = True
        btnSearchItem.Visible = True
        ddlIssueTypeID.Enabled = False
        pnlSourceDetail.Visible = False
        btnAddItem.Visible = False
        lblOpeningQty.Visible = True
        lblStockQty.Visible = True
        lblMeasurementType.Visible = True
        txtTransfertqty.Visible = True
        lbltranfQty.Visible = True
        lblOriginDepart.Visible = True
        txtOriginDepart.Visible = True
        lblOriginDepart.Text = "From Department"
        lblIssuanceDepart.Text = "Issue To"
        lbltranfQty.Text = "Transfer Qty"
        lblIssuanceDepart.Visible = True
        txtIssuanceDepart.Visible = True
        spnIssuanceDepart.Visible = True
        spnOriginDepart.Visible = True
        spnWarehouse.Visible = True
        rfvIssueDate.Enabled = True
        spnItemSearch.Visible = True
        rfvOriginDepart.Enabled = True
        rfvOriginDepart.ErrorMessage = "From Department is required."
        rfvWarehouseID.Enabled = True
        rfvIssuanceDepart.Enabled = True
        rfvItemSearch.Enabled = True
        txtIssueDate.Enabled = False
        chkClosed.Visible = False
        lblAddPRItem.Visible = False
        txtItemPRSearch.Visible = False
        btnSearchPRItem.Visible = False

        lblReceiptID.Visible = False
        spnReceiptID.Visible = False
        txtReceiptID.Visible = False
        txtReceiptID.Text = ""
        'Dim rst As Result = _objDataDetail.GetIssuanceDetailasperDeparment(ddlWarehouseID.SelectedValue, GetMDYDate(Me.txtIssueDate.Text), hdnOriginDepart.Value, Convert.ToInt32(AppUtility.GetEmployeeID))
        'HttpContext.Current.Session("Items") = rst.ResultSet.Tables(0)
        'txtItemSearch.Text = String.Empty
        'hdnItemSearch.Value = String.Empty
        'lblnopqty.Text = String.Empty
        'lblnQty.Text = String.Empty
        'lblUoM.Text = String.Empty
        'txtTransfertqty.Text = String.Empty

    End Sub
    Private Sub PurchaseReturn()
        Dim _ds As DataSet = _objDataDetail.GetSupplierData(hdnProperty_ID.Value)
        Session("OriginDepart") = _ds.Tables(0)
        pnlCollapsible_SourceDetail.Visible = False
        gvIssueRequestSourceDetail.Visible = False
        lblIssuanceDepart.Visible = True
        lblIssueType.Visible = True
        ddlIssueTypeID.Visible = True
        lblWarehouse.Visible = True
        ddlWarehouseID.Visible = True
        ddlWarehouseID.Enabled = False
        ddlIssueTypeID.SelectedIndex = 2

        btnLoadItems.Visible = False
        lblReceiptID.Visible = True
        spnReceiptID.Visible = True
        lblAddPRItem.Visible = True
        txtItemPRSearch.Visible = True
        btnSearchPRItem.Visible = True

        lblAddItem.Visible = False
        txtItemSearch.Visible = False
        btnSearchItem.Visible = False
        txtReceiptID.Visible = True
        lblStockQty.Text = "Stock Qty"
        lbltranfQty.Text = "Return Qty"
        lblStockQty.Visible = True
        lblnQty.Visible = True

        ddlMealPeriod.Visible = False
        ddlMealType.Visible = False

        lblMeasurementType.Visible = True
        lblUoM.Visible = True
        lbltranfQty.Visible = True
        txtTransfertqty.Visible = True

        'lblPRStockQty.Visible = True
        'lblPRQty.Visible = True
        'lblPRUOM.Visible = True
        'lblPRUOMName.Visible = True
        'lblIssuePRQty.Visible = True
        'txtIssuePRQuantity.Visible = True

        ddlIssueTypeID.Enabled = False
        pnlSourceDetail.Visible = False
        btnAddItem.Visible = False
        lblOpeningQty.Visible = False
        'lblStockQty.Visible = False
        'lblMeasurementType.Visible = False
        'txtTransfertqty.Visible = False
        'lbltranfQty.Visible = False
        lblOriginDepart.Visible = True
        txtOriginDepart.Visible = True
        lblOriginDepart.Text = "Issue To"
        rfvOriginDepart.ErrorMessage = "Supplier is required."
        lblIssuanceDepart.Visible = False
        txtIssuanceDepart.Visible = False
        spnIssuanceDepart.Visible = False
        spnOriginDepart.Visible = False
        spnWarehouse.Visible = False
        rfvIssueDate.Enabled = False
        spnItemSearch.Visible = False
        rfvOriginDepart.Enabled = True
        rfvWarehouseID.Enabled = True
        rfvIssuanceDepart.Enabled = False
        rfvItemSearch.Enabled = True
        txtIssueDate.Enabled = False
        chkClosed.Visible = False
    End Sub
    Private Sub Issueance()
        lblAddPRItem.Visible = False
        txtItemPRSearch.Visible = False
        btnSearchPRItem.Visible = False
        txtIssueDate.Enabled = True
        pnlCollapsible_SourceDetail.Visible = True
        gvIssueRequestSourceDetail.Visible = True
        lblIssuanceDepart.Visible = False
        lblIssueType.Visible = False
        ddlIssueTypeID.Visible = False
        lblWarehouse.Visible = False
        lblReceiptID.Visible = False
        spnReceiptID.Visible = False
        txtReceiptID.Visible = False
        txtReceiptID.Text = ""
        ddlWarehouseID.Visible = False
        ddlIssueTypeID.Enabled = False
        ddlWarehouseID.Enabled = False
        Me.ddlIssueTypeID.SelectedIndex = 3
        btnLoadItems.Visible = False
        lblAddItem.Visible = False
        txtItemSearch.Visible = False
        btnSearchItem.Visible = False
        chkClosed.Visible = True
        pnlSourceDetail.Visible = True
        btnAddItem.Visible = True
        lblOpeningQty.Visible = False
        lblStockQty.Visible = False
        lblMeasurementType.Visible = False
        txtTransfertqty.Visible = False
        lbltranfQty.Visible = False
        lblOriginDepart.Visible = False
        txtOriginDepart.Visible = False
        lblOriginDepart.Text = "Issue To"
        lblIssuanceDepart.Text = "Issue To"
        lblIssuanceDepart.Visible = False
        txtIssuanceDepart.Visible = False
        spnIssuanceDepart.Visible = False
        spnOriginDepart.Visible = False
        spnWarehouse.Visible = False
        spnItemSearch.Visible = False
        spnItemSearch.Visible = True
        rfvOriginDepart.Enabled = False
        rfvWarehouseID.Enabled = False
        rfvIssuanceDepart.Enabled = False
        rfvItemSearch.Enabled = False
    End Sub

#End Region

#Region "WebMethods"

    <System.Web.Script.Services.ScriptMethod>
    <System.Web.Services.WebMethod>
    Public Shared Function GetIssuanceDepartList(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As List(Of String) = New List(Of String)()
        dt = CType(HttpContext.Current.Session("IssuanceDepart"), DataTable)

        If (dt IsNot Nothing) Then
            dv = dt.Copy().DefaultView
            dv.RowFilter = "Depart_Name LIKE  '%" & prefixText & "%' "
            dv.Sort = "Depart_Name ASC"
            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0

            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Depart_Name").ToString(), dvr("Depart_ID").ToString()))
                    indx += 1
                End If
            Next
        End If

        Return suggestions.ToArray()
    End Function

    <System.Web.Script.Services.ScriptMethod>
    <System.Web.Services.WebMethod>
    Public Shared Function GetOriginDepartList(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As List(Of String) = New List(Of String)()
        dt = CType(HttpContext.Current.Session("OriginDepart"), DataTable)

        If (dt IsNot Nothing) Then
            dv = dt.Copy().DefaultView
            dv.RowFilter = "Depart_Name LIKE  '%" & prefixText & "%' "
            dv.Sort = "Depart_Name ASC"
            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0

            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Depart_Name").ToString(), dvr("Depart_ID").ToString()))
                    indx += 1
                End If
            Next
        End If

        Return suggestions.ToArray()
    End Function

    <System.Web.Script.Services.ScriptMethod>
    <System.Web.Services.WebMethod>
    Public Shared Function GetItemName(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable
        dt = Nothing

        Dim dv As DataView
        dv = Nothing
        Dim suggestions As List(Of String) = New List(Of String)

        dt = CType(HttpContext.Current.Session("Items"), DataTable)

        If (Not (dt) Is Nothing) Then

            dv = dt.Copy().DefaultView
            dv.RowFilter = "Item_Name like '%" + prefixText + "%' "
            dv.Sort = "Item_Name Asc"

            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim index As Integer = 0

            For Each dvr As DataRowView In dv

                If (index <= count) Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Item_ID").ToString + " | " + dvr("Item_Detail").ToString, dvr("Item_ID").ToString()))
                    index = (index + 1)
                End If

            Next
        End If

        Return suggestions.ToArray

    End Function

    <System.Web.Script.Services.ScriptMethod>
    <System.Web.Services.WebMethod>
    Public Shared Function GetPRItemName(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable
        dt = Nothing

        Dim dv As DataView
        dv = Nothing
        Dim suggestions As List(Of String) = New List(Of String)

        dt = CType(HttpContext.Current.Session("PRItems"), DataTable)

        If (Not (dt) Is Nothing) Then

            dv = dt.Copy().DefaultView
            dv.RowFilter = "Item_Name like '%" + prefixText + "%' "
            dv.Sort = "Item_Name Asc"

            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim index As Integer = 0

            For Each dvr As DataRowView In dv

                If (index <= count) Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Item_ID").ToString + " | " + dvr("Item_Detail").ToString + " | " + dvr("Receipt_Item_Detail_ID").ToString(), dvr("Item_ID").ToString()))
                    index = (index + 1)
                End If

            Next
        End If

        Return suggestions.ToArray

    End Function

    <System.Web.Script.Services.ScriptMethod>
   <System.Web.Services.WebMethod>
    Public Shared Function GetReceiptList(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As List(Of String) = New List(Of String)()
        dt = CType(HttpContext.Current.Session("ReceiptList"), DataTable)

        If (dt IsNot Nothing) Then
            dv = dt.Copy().DefaultView
            dv.RowFilter = "Transaction_ID LIKE  '%" & prefixText & "%' "
            dv.Sort = "Transaction_ID ASC"
            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0

            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Transaction_ID").ToString(), dvr("Transaction_ID").ToString()))
                    indx += 1
                End If
            Next
        End If

        Return suggestions.ToArray()
    End Function
#End Region

End Class