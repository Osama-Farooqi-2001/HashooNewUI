Imports System.Data.SqlClient
Imports System.Data
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports System.Web.Services

Partial Class WebInventory_mrr
    Inherits System.Web.UI.Page

#Region "Declaration"
    Private _cls As clsSetup
    Private objMRR As MRR_Detail
    Private _myCnn As SqlConnection
    Private _myDs As DataSet
    Private _myTrans As SqlTransaction
    Private MRRFormID As Integer = 159
    Dim secondndlevelID As Integer
    Dim ApprovalActionTxt As String = "An Issue Request is pending in your bucket for necessary approval. Details are as follows:" ''sent To Approval 
    Dim Sentbackfromapprovalauthority As String = "Your Issue Request has been sent back by approval authority for necessary action. Details are as follows:" '' Sent Back From Approval Authority
    Dim Disapprovedfromapprovalauthorit As String = "Your Issue Request has been disapproved and cancelled by approval authority. Details are as follows:" '' DisApproved  From Approval Authority
    Dim StoreUserAction As String = "An Issue Request is pending in your bucket for Issue Note generation. Details are as follows:"
    Dim IRID As String = String.Empty
    Dim CompanyName As String
    Dim Routing As String = String.Empty
    Dim EmailRole As String = String.Empty
    Dim EmailSentToName As String = String.Empty
    Dim RoutingReason As Integer
    Dim Activity_Type_ID As Integer
    Dim _IsLastApproval As Boolean = False
    Dim Required_For_Email As String
#End Region

#Region "Procedure"
    Private Sub setDefaults()
        Me.ddlPreparedBy.Items.Clear()
        Me.ddlPreparedBy.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtPreparedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlPreparedBy.Enabled = True
        txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", DateTime.Now)
        txtMRRDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        txtMRDate.Text = String.Format("{0:dd/MM/yyyy }", Date.Today)
        txtTransactionID.ReadOnly = True
    End Sub
    Public Sub LoadStartupData()
        fillddlRequiredForType()
        Dim rst As Result = objMRR.GetStartUpData(User.Identity.Name)
        If rst.IsSuccessful Then
            If rst.ResultSet.Tables.Count > 0 Then
                lblProperty.Text = rst.ResultSet.Tables(0).Rows(0)(0).ToString()
                lblPropertyID.Text = rst.ResultSet.Tables(0).Rows(0)(1).ToString()
                lblDepartment.Text = rst.ResultSet.Tables(0).Rows(0)(2).ToString()
                lblDepartmentID.Text = rst.ResultSet.Tables(0).Rows(0)(3).ToString()
                Session("RequiredEmployees") = rst.ResultSet.Tables(1)
                'txtRequiredID.Text = AppUtility.GetEmployeeName
                'hdnRequired.Value = AppUtility.GetEmployeeID
                ''Changes by Owais 16-01-2019
                'txtRequiredID.Text = lblDepartment.Text
                'hdnRequired.Value = lblDepartmentID.Text
                ''End changes by Owais 16-01-2019
                Session("RequiredDepartments") = rst.ResultSet.Tables(2)
                Session("RequiredSuppliers") = rst.ResultSet.Tables(7)
                Session("RequiredProperty") = rst.ResultSet.Tables(8)

                If IRID = 0 Then
                    ddlStore.DataSource = rst.ResultSet.Tables(3)
                    ddlStore.DataValueField = "id"
                    ddlStore.DataTextField = "Name"
                    ddlStore.DataBind()
                    ddlStore.Items.Insert(0, New ListItem("--Select--", ""))
                Else
                    ddlStore.DataSource = rst.ResultSet.Tables(9)
                    ddlStore.DataValueField = "id"
                    ddlStore.DataTextField = "Name"
                    ddlStore.DataBind()
                    ddlStore.Items.Insert(0, New ListItem("--Select--", ""))
                End If

                ddlMealPeriod.DataSource = rst.ResultSet.Tables(4)
                ddlMealPeriod.DataValueField = "Meal_Period_ID"
                ddlMealPeriod.DataTextField = "Meal_Period"
                ddlMealPeriod.DataBind()
                ddlMealPeriod.Items.Insert(0, New ListItem("--Select--", "0"))

                ddlMealType.DataSource = rst.ResultSet.Tables(5)
                ddlMealType.DataValueField = "Meal_Type_ID"
                ddlMealType.DataTextField = "Meal_Type"
                ddlMealType.DataBind()
                ddlMealType.Items.Insert(0, New ListItem("--Select--", "0"))

            End If
        End If
    End Sub
    Private Sub fillDDL()
        Try
            fillddlRequiredForType()
            Dim _myDS As DataSet
            HttpContext.Current.Session("EmployeeList") = _myDS.Tables(0)
        Catch ex As Exception
            Me.lblerror.Text = ex.ToString
        End Try
    End Sub
    Private Sub VisibleApprovals(ByVal Visibility As Boolean)
        dvApprovals.Visible = Visibility
    End Sub
    Private Sub setInputEnabled(ByVal _value As Boolean)

        'Me.gvItemDetail.Columns(0).Visible = _value
        Me.gvItemDetail.ShowFooter = _value
        Me.gvItemDetail.Enabled = _value
        'Me.ddlRFTypeID.Enabled = _value
        txtRemarks.ReadOnly = Not _value
        txtMRRDate.ReadOnly = True
        txtMRDate.Enabled = _value
        imgMRDate.Visible = _value
        txtPreparedDate.ReadOnly = True
        ddlReceivedBy.Enabled = False
        txtReceivedDate.ReadOnly = True
        ddlCheckedBy.Enabled = False
        txtCheckedDate.ReadOnly = True
        ddlApprovedBy.Enabled = False
        txtApprovedDate.ReadOnly = True
        ddlMealPeriod.Enabled = _value
        ddlMealType.Enabled = _value
        txtRequiredID.Enabled = _value
        ddlStore.Enabled = _value
        revMRRDate.Enabled = False
        rfvMRRDate.Enabled = False
        revMRDate.Enabled = False
        rfvMRDate.Enabled = False
        rfvRFTypeID.Enabled = False
        rfvTransactionID.Enabled = False
        rfvPreparedBy.Enabled = False
        revPreparedDate.Enabled = False
        rfvPreparedDate.Enabled = False

    End Sub
    Private Sub fillddlRequiredForType()

        Dim _myTable As DataTable
        AppUtility.setConfig()
        _myTable = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Tables(0)

        For index = 1 To 1
            _myTable.Rows.RemoveAt(IIf(_myTable.Rows.Count = 5, 3, 1))
        Next

        _myTable.DefaultView.Sort = "Name ASC"
        _myTable = _myTable.DefaultView.ToTable()

        ddlRFTypeID.DataSource = _myTable
        ddlRFTypeID.DataTextField = "Name"
        ddlRFTypeID.DataValueField = "id"
        ddlRFTypeID.DataBind()
        'ddlRFTypeID.Items.Insert(0, New ListItem("--Select--", ""))
        ddlRFTypeID.SelectedIndex = ddlRFTypeID.Items.IndexOf(ddlRFTypeID.Items.FindByText(_myTable.Rows(0)("Name")))
        Session("EmployeeORDepart") = "D"

    End Sub
    Private Sub fillGVMRRItem(ByVal _dt As DataTable)

        Me.gvItemDetail.Visible = True

        If ViewState("RecFound") = "0" Or ViewState("SentTo") = ddlPreparedBy.SelectedValue Or ViewState("LastApproved") = True Or String.IsNullOrEmpty(ViewState("HODEdiable")) Then
            gvItemDetail.ShowFooter = True
        Else
            gvItemDetail.ShowFooter = False
        End If

        If _dt.Rows.Count = 0 Then
            _dt.Rows.Add(_dt.NewRow()) '; // add empty row
            Me.gvItemDetail.DataSource = _dt
            Me.gvItemDetail.DataBind()
            Me.gvItemDetail.Rows(0).Visible = False
            Me.gvItemDetail.Rows(0).Controls.Clear()
            Me.gvItemDetail.Rows(0).Cells.Clear()

        Else
            Me.gvItemDetail.DataSource = _dt
            Me.gvItemDetail.DataBind()

        End If
        Me.gvItemDetail.ShowFooter = True
        Session(Me.txtTransactionID.Text & "MRR") = _dt

    End Sub
    Protected Sub RemoveSession() '' Remove All Session Value into All Session Variable
        Session("RequiredEmployees") = Nothing
        Session("RequiredDepartments") = Nothing
        Session("EmployeeORDepart") = Nothing
        Session(Me.txtTransactionID.Text & "MRR") = Nothing
    End Sub
    Private Sub fillDGMRRDetail2()
        Dim _dt As DataTable

        _dt = _cls.QueryTable("select i.Transaction_ID, d.Description Document_Name from issue_master i,inventory_setup_form_master d where i.Document_ID = d.Form_ID and i.External_Ref_No1='" & txtTransactionID.Text & "'")

        If _dt.Rows.Count > 0 Then
            dgMRRDetail2.DataSource = _dt
            dgMRRDetail2.DataMember = _dt.TableName
            dgMRRDetail2.DataBind()

        End If

    End Sub
    Private Sub txtClear()
        txtTransactionID.Text = ""

        ddlRFTypeID.SelectedIndex = 0

        txtRemarks.Text = ""

        txtCheckedDate.Text = ""
        txtApprovedDate.Text = ""
        txtReceivedDate.Text = ""
        setDefaults()
    End Sub
    Private Function CalculateTotalPages(ByVal totalrows As Double) As Integer
        Return Convert.ToInt32(Math.Ceiling((totalrows / Convert.ToInt32(ViewState("Page")))))
    End Function
    Private Sub setPages()
        lbltotalPages.Text = ""
        lblCurrentPage.Text = ""
        Try
            lbltotalPages.Text = CalculateTotalPages(Convert.ToDouble(ViewState("TotalRows"))).ToString
            lblCurrentPage.Text = IIf(ViewState("currentPageNumber") = Nothing, "0", ViewState("currentPageNumber").ToString)
            ViewState("currentPageNumber").ToString()
            If ((Int32.Parse(lblCurrentPage.Text) = 0) _
                        Or (Int32.Parse(lbltotalPages.Text) = 0)) Then
                Me.btnPrevious.Enabled = False
                Me.btnFirst.Enabled = False
                Me.btnNext.Enabled = False
                Me.btnLast.Enabled = False
            Else
                If (Convert.ToInt32(ViewState("currentPageNumber")) = 1) Then
                    Me.btnPrevious.Enabled = False
                    Me.btnFirst.Enabled = False
                    If (Integer.Parse(lbltotalPages.Text) > 0) Then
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

                If (Convert.ToInt32(ViewState("currentPageNumber")) = Integer.Parse(lbltotalPages.Text)) Then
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
    Protected Function GetMDYDate(ByVal dt As String) As DateTime
        Dim sp() As String = dt.Split("/")
        Return DateTime.Parse(sp(1) + "/" + sp(0) + "/" + sp(2))
    End Function
    Private Function SaveItemRecord() As Boolean
        Dim _RetVal, _ReturnValue() As String
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try

            If Not Session(Me.txtTransactionID.Text & "MRR") Is Nothing Then

                For Each row As GridViewRow In Me.gvItemDetail.Rows
                    If Not IsRowValid(row) Then
                        Return False
                        Exit Function
                    End If
                Next

                param.Add("Transaction_ID")
                paramValues.Add(Me.txtTransactionID.Text)
                _RetVal = _cls.InsertSP(_myCnn, _myTrans, "SP_MRR_ITEM_DETAIL_DELETE", param, paramValues)

                _ReturnValue = _RetVal.Split(";")
                If _ReturnValue(0) = "0" Then
                    lblerror.Text = _ReturnValue(1)
                    _myTrans.Rollback()
                    Return False
                End If

                Dim dt As DataTable = Session(Me.txtTransactionID.Text & "MRR")

                If dt.Rows(0).IsNull(0) Then
                    Return True
                    Exit Function
                End If

                For Each row As DataRow In dt.Rows
                    param.Clear()
                    paramValues.Clear()
                    param.Add("Transaction_ID")
                    paramValues.Add(Me.txtTransactionID.Text)
                    param.Add("Item_ID")
                    paramValues.Add(row("Item_ID"))
                    param.Add("Quantity")
                    paramValues.Add(row("Quantity"))
                    param.Add("Description")
                    paramValues.Add(row("Description"))

                    _RetVal = _cls.InsertSP(_myCnn, _myTrans, "SP_MRR_ITEM_DETAIL_INSERT", param, paramValues)
                    _ReturnValue = _RetVal.Split(";")

                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                        _myTrans.Rollback()
                        Return False
                    End If
                Next
                Return True
            End If

        Catch ex As Exception
            Me.lblerror.Text = ex.ToString
        Finally
        End Try
    End Function
    Public Function CreateMRRItemDetailTable() As DataTable
        Dim dt As New DataTable
        dt.Columns.Add("SNO")
        dt.Columns.Add("Item_ID")
        dt.Columns.Add("Quantity")
        dt.Columns.Add("Unit_Price")
        dt.Columns.Add("Description")
        dt.Columns.Add("Total_Price")
        dt.Columns.Add("StockQty")
        dt.Columns.Add("Item_Name")
        dt.Columns.Add("Measurement_Type")
        dt.Columns.Add("StockNonStock")
        dt.Columns.Add("Serialized")
        dt.Columns.Add("Perishable")
        Return dt
    End Function
    Private Sub sendMail(ByVal TransactionID As String, ByVal txtProperty As String, ByVal txtDepartment As String, ByVal ApprovalAction As String, ByVal SentTo As Integer, ByVal LastApproval As Boolean, ByVal approvalsequence As Integer)
        Try

            Dim Prefix As String = TransactionID.Substring(0, 3)
            If (Prefix = "PSL") Then
                CompanyName = "Pakistan Services Limited"
            Else
                CompanyName = "Hashwani Hotels Limited"
            End If
            Dim IsSuccessfull As Integer
            Dim RoutedName As String
            Dim dt As DataTable = CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable)

            Dim EmailAddress, CcEmail, Subject As String
            CcEmail = ""

            Dim rst As Result = objMRR.GetEmailtable(SentTo, IIf(String.IsNullOrEmpty(ViewState("MakeEmpID")), AppUtility.GetEmployeeID, ViewState("MakeEmpID")), 0, "Required_For_Hod", Convert.ToInt32(hdnRequired.Value))
            If rst.ResultSet.Tables(0).Rows.Count = 0 Or rst.ResultSet.Tables(1).Rows.Count = 0 Then
                Me.lblerror.Visible = True
                Me.lblerror.Text = "Email Address is not exist."
                Exit Sub
            ElseIf (approvalsequence = "1") Then
                Dim rst1 As Result = objMRR.GetEmailtable(SentTo, IIf(String.IsNullOrEmpty(ViewState("MakeEmpID")), AppUtility.GetEmployeeID, ViewState("MakeEmpID")), 0, "Required_For_Hod", Convert.ToInt32(hdnRequired.Value))
                EmailAddress = rst1.ResultSet.Tables(0).Rows(0)(0).ToString() ''Get Email of Sendto
                RoutedName = rst1.ResultSet.Tables(0).Rows(0)(1).ToString() ''Get Email of Sendto
                CcEmail = rst1.ResultSet.Tables(1).Rows(0)("Email").ToString().Trim()

            Else
                Dim rst2 As Result = objMRR.GetEmailtable(SentTo, IIf(String.IsNullOrEmpty(ViewState("MakeEmpID")), AppUtility.GetEmployeeID, ViewState("MakeEmpID")), 0, "Approval_Email", Convert.ToInt32(hdnRequired.Value))
                EmailAddress = rst2.ResultSet.Tables(0).Rows(0)(0).ToString() ''Get Email of Sendto
                RoutedName = rst2.ResultSet.Tables(0).Rows(0)(1).ToString() ''Get Email of Sendto
                CcEmail = rst2.ResultSet.Tables(1).Rows(0)("Email").ToString().Trim()
            End If

            TransactionID = TransactionID
            Subject = Prefix & "-P2P-Issue Request ID:" & TransactionID 'Changes by Owais'
            Me.lblerror.Text = ""
            IsSuccessfull = SendEmailToAllApproval(EmailAddress, Subject, TransactionID, dt, txtProperty.Trim(), txtDepartment.Trim(), ApprovalAction, RoutedName, CcEmail)
            If IsSuccessfull = 1 Then
                objMRR.InsertEmailLogs(MRRFormID, TransactionID, AppUtility.GetEmployeeID, EmailAddress, "E", "E")
            End If


        Catch ex As Exception

            Me.lblerror.Text = "SMTP problem , email is not sent!"
        End Try

    End Sub
    Public Function SendEmailToAllApproval(ToEmail As String, subject As String, TransactionID As String, dt As DataTable, ByVal txtProperty As String, ByVal txtDepartment As String, ByVal ActionText As String, ByVal RoutedName As String, Optional ByVal CcEmail As String = Nothing) As Integer
        Try
            Dim MailBody(19) As String
            MailBody(0) = ActionText
            MailBody(1) = "Issue Request No.:"
            MailBody(2) = TransactionID

            MailBody(3) = "Corporate office/Property: "
            MailBody(4) = txtProperty.Trim()

            MailBody(5) = "Department: "
            MailBody(6) = txtDepartment.Trim()

            MailBody(7) = "Request Date: "
            MailBody(8) = txtMRRDate.Text.ToString()

            MailBody(9) = "Required Date: "
            MailBody(10) = txtMRDate.Text.ToString()


            MailBody(11) = "Required Type: "
            MailBody(12) = ddlRFTypeID.SelectedItem.ToString().Trim()


            MailBody(13) = "Required For: "
            MailBody(14) = txtRequiredID.Text.ToString().Trim()

            MailBody(15) = "Store: "
            MailBody(16) = ddlStore.SelectedItem.ToString().Trim()

            MailBody(17) = "Please click following link to view details of your Issue Request:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + " > " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "</a>"
            MailBody(18) = CompanyName
            Dim EmailFormating As EmailFormating = New EmailFormating
            EmailFormating.SendEmail(ToEmail, subject, MailBody, 7, CcEmail)
            Return 1
        Catch ex As Exception
            Return 0
        End Try
    End Function

#End Region

#Region "Events"
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim _myTable As DataTable = Nothing
        Try

            ViewState("QueryString") = Convert.ToString(Request.QueryString("IRRID"))

            If String.IsNullOrWhiteSpace(Convert.ToString(Request.QueryString("IRRID"))) Then
                IRID = 0
            Else
                IRID = Convert.ToString(Request.QueryString("IRRID"))
            End If

            'ViewState("SentTo") = Convert.ToString(Request.QueryString("SentTo"))

            _cls = New clsSetup
            objMRR = New MRR_Detail
            _myCnn = New SqlConnection(Connections.INVENTORY)

            If Not Page.IsPostBack Then
                Session("UserName") = User.Identity.Name
                Dim blnLogin As Boolean = False

                If Session("InventoryUserRights") Is Nothing Then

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
                    blnLogin = True
                    _myTable = CType(Session("InventoryUserRights"), DataTable)
                End If
                If Not blnLogin Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If

                setInputEnabled(False)
                If ViewState("QueryString") = "" Then
                    txtClear()
                    ViewState("RecFound") = "0"
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), MRRFormID, "CanPrepare") Then
                        setDefaults()
                        LoadStartupData()
                        VisibleApprovals(False)
                        setInputEnabled(True)
                        Dim rnd As New Random()
                        Me.txtTransactionID.Text = "newMrr" + rnd.Next(1000, 99999999).ToString()
                        Session(Me.txtTransactionID.Text & "MRR") = CreateMRRItemDetailTable()
                        fillGVMRRItem(Session(Me.txtTransactionID.Text & "MRR"))
                        ViewState("ITEMID") = String.Empty
                        HttpContext.Current.Session("Items") = Nothing
                        txtItemSearch.Text = String.Empty
                        hdnItemSearch.Value = String.Empty
                    End If
                Else
                    Me.pnlCollapsible_Approvals.Visible = True
                    txtTransactionID.ReadOnly = True
                    txtTransactionID.Visible = True
                    lblIssueRequestID.Visible = True
                    gvItemDetail.ShowFooter = False
                    btnSave.Visible = True
                    btnPRTemplateClone.Visible = False
                    lblPerishable.Visible = False
                    chkbx_IsPerishable.Visible = False
                    btnClone.Visible = False
                    AddItems.Visible = False
                    txtItemSearch.Visible = False
                    btnSearchItem.Visible = False
                    btnPRTemplateClone.Visible = False
                    lblAddItem.Visible = False
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), MRRFormID) Then
                        Dim rows() As DataRow
                        rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + MRRFormID.ToString())
                        fillData()
                        Dim storeid As Long = ddlStore.SelectedValue
                        Dim rstValidateStore = objMRR.CheckStoreValidation(Me.txtTransactionID.Text)
                        If ddlPreparedBy.SelectedValue <> User.Identity.Name Then
                            VisibleApprovals(True)
                        ElseIf (ddlPreparedBy.SelectedValue = User.Identity.Name) And (ddlCheckedBy.Items.Count <> 0 Or ddlApprovedBy.Items.Count <> 0 Or ddlApprovedBy3.Items.Count <> 0) Then
                            VisibleApprovals(True)
                            mpIR.Hide()
                            Panl1.Visible = False
                            PanelPRClone.Visible = False
                            If ddlCheckedBy.Items.Count <> 0 Then
                                lblApprovedBy1.Visible = True
                                ddlCheckedBy.Visible = True
                                txtCheckedDate.Visible = True
                            End If
                            If ddlApprovedBy.Items.Count <> 0 Then
                                lblApprovedBy2.Visible = True
                                ddlApprovedBy.Visible = True
                                txtApprovedDate.Visible = True
                            End If
                            If ddlApprovedBy3.Items.Count <> 0 Then
                                lblApprovedBy3.Visible = True
                                ddlApprovedBy3.Visible = True
                                txtApprovedDate3.Visible = True
                            End If
                        Else
                            VisibleApprovals(False)
                        End If

                        If ddlCheckedBy.Items.Count = 0 And ddlApprovedBy.Items.Count = 0 And ddlApprovedBy3.Items.Count = 0 And User.Identity.Name = ViewState("SentTo") And ddlPreparedBy.SelectedValue = ViewState("SentTo") Then

                            setInputEnabled(True)

                            btnSave.Visible = True
                            btnApproved.Visible = False
                            btnDisApproved.Visible = False
                            btnSentBack.Visible = False

                            btnPRTemplateClone.Visible = True
                            lblPerishable.Visible = True
                            chkbx_IsPerishable.Visible = True
                            btnClone.Visible = True
                            AddItems.Visible = True
                            txtItemSearch.Visible = True
                            btnSearchItem.Visible = True
                            btnPRTemplateClone.Visible = True
                            lblAddItem.Visible = True

                            Dim Category As Result
                            Category = objMRR.GetItemSearchIssueRequest(ddlStore.SelectedValue)
                            HttpContext.Current.Session("Items") = Category.ResultSet.Tables(0)

                            For Each gvr As GridViewRow In gvItemDetail.Rows
                                Dim txtItemQuantityEdit As TextBox = DirectCast(gvr.FindControl("txtItemQuantityEdit"), TextBox)
                                txtItemQuantityEdit.Enabled = True
                                Dim lblItemID As Label = DirectCast(gvr.FindControl("lblItemID"), Label)
                                ViewState("ITEMID") += String.Concat(",", lblItemID.Text)
                            Next

                            Exit Sub

                        ElseIf User.Identity.Name = ViewState("SentTo") And rstValidateStore.ResultSet.Tables(0).Rows.Count = 0 And rstValidateStore.ResultSet.Tables(1).Rows.Count = 1 And rstValidateStore.ResultSet.Tables(4).Rows.Count = 0 And _IsLastApproval = True Then '' for purpose of store user editable
                            'ddlRFTypeID.Enabled = True
                            txtRequiredID.Enabled = True
                            ddlMealType.Enabled = True
                            ddlMealPeriod.Enabled = True
                            lblStore.Visible = True
                            chkClosed.Visible = True
                            gvItemDetail.Columns(0).Visible = True
                            gvItemDetail.ShowFooter = True
                            gvItemDetail.Enabled = True
                            gvItemDetail.DataBind()
                            btnPRTemplateClone.Visible = False
                            lblPerishable.Visible = True
                            chkbx_IsPerishable.Visible = True
                            btnClone.Visible = False
                            AddItems.Visible = True
                            txtItemSearch.Visible = True
                            btnSearchItem.Visible = True
                            PanelPRClone.Visible = False
                            btnPRTemplateClone.Visible = False
                            lblAddItem.Visible = True

                            Dim rst1 As Result = objMRR.MONTHCHECKBYUSERDETAIL((DateTime.Now()), lblPropertyID.Text.Trim())

                            If rst1.ResultSet.Tables(0).Rows.Count > 0 And rst1.ResultSet.Tables(1).Rows.Count > 0 And Convert.ToInt32(rst1.ResultSet.Tables(1).Rows(0)("StatusCheck")) <> 1 Then
                                btnGenerateIssueNote.Visible = False
                            Else
                                btnGenerateIssueNote.Visible = True
                            End If

                            Dim Category As Result
                            Category = objMRR.GetItemSearchIssueRequest(ddlStore.SelectedValue)
                            HttpContext.Current.Session("Items") = Category.ResultSet.Tables(0)

                            For Each gvr As GridViewRow In gvItemDetail.Rows
                                Dim txtItemQuantityEdit As TextBox = DirectCast(gvr.FindControl("txtItemQuantityEdit"), TextBox)
                                txtItemQuantityEdit.Enabled = True
                                Dim lblItemID As Label = DirectCast(gvr.FindControl("lblItemID"), Label)
                                ViewState("ITEMID") += String.Concat(",", lblItemID.Text)
                            Next

                        ElseIf Me.ddlCheckedBy.Items.Count = 0 And UtilityMethods.IsRightAllowed(rows(0), "CanApprove1") And User.Identity.Name = ViewState("SentTo") Then
                            EnableNDisableApproval_1()
                        ElseIf Me.ddlApprovedBy.Items.Count = 0 And UtilityMethods.IsRightAllowed(rows(0), "CanApprove2") And User.Identity.Name = ViewState("SentTo") Then
                            EnableNDisableApproval_2()
                        ElseIf Me.ddlApprovedBy3.Items.Count = 0 And UtilityMethods.IsRightAllowed(rows(0), "CanApprove3") And User.Identity.Name = ViewState("SentTo") Then
                            EnableNDisableApproval_3()
                        ElseIf UtilityMethods.IsRightAllowed(rows(0), "CanApprove4") And User.Identity.Name = ViewState("SentTo") And _IsLastApproval = True Then
                            EnableNDisableApproval_4(rstValidateStore)
                        Else
                            btnSave.Visible = False
                            lblPerishable.Visible = False
                            chkbx_IsPerishable.Visible = False
                            btnClone.Visible = False
                            AddItems.Visible = False
                            txtItemSearch.Visible = False
                            btnSearchItem.Visible = False
                            Panl1.Visible = False
                            PanelPRClone.Visible = False
                            btnPRTemplateClone.Visible = False
                            lblAddItem.Visible = False

                            Return
                        End If
                        If UtilityMethods.IsRightAllowed(rows(0), "CanPrepare") And ddlPreparedBy.SelectedValue = Session("UserName") Then '' 1=Prepared By

                            If ddlApprovedBy.SelectedValue = "" And ddlReceivedBy.SelectedValue = "" Then  '' 1=Prepared By
                                setInputEnabled(True)
                            End If
                        End If

                        If UtilityMethods.IsRightAllowed(rows(0), "CanCheck") Then                           '' 2=Checked By
                            If ddlCheckedBy.SelectedValue = "" Then
                                Me.ddlCheckedBy.Items.Clear()
                                Me.ddlCheckedBy.Items.Add(New ListItem(Session("UserName"), Session("UserName")))
                                txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)

                                If ddlReceivedBy.SelectedValue = "" Then
                                    setInputEnabled(True)
                                End If

                            End If
                        End If

                        If UtilityMethods.IsRightAllowed(rows(0), "CanApprove2") Then '' 3=Approved By (Approved By)

                            If ddlApprovedBy.SelectedValue = "" Then
                                Me.ddlCheckedBy.Items.Clear()
                                Me.ddlCheckedBy.Items.Add(New ListItem(Session("UserName"), Session("UserName")))
                                txtApprovedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)

                                If ddlReceivedBy.SelectedValue = "" Then
                                    setInputEnabled(True)
                                End If

                            End If
                        End If

                        If UtilityMethods.IsRightAllowed(rows(0), "CanReceive") Then '' 4=Received By MRR (Received By) 
                            If ddlReceivedBy.SelectedValue = "" Then
                                ddlReceivedBy.Items.Add(New ListItem(Session("UserName"), Session("UserName")))
                                txtReceivedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)

                            End If
                        End If
                    End If
                    If (Not String.IsNullOrEmpty(ViewState("QueryString"))) Then
                        ddlRFTypeID.Enabled = False
                    End If
                End If
                ViewState("startRowIndex") = 0
                ViewState("currentPageNumber") = 0
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    Protected Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _MRDate() As String
        Dim rstSupervisor, rst As Result
        Dim _insert As Boolean = False
        Try

            rfvMRRDate.Enabled = True
            rfvMRDate.Enabled = True
            revMRRDate.Enabled = True
            revMRDate.Enabled = True
            rfvRFTypeID.Enabled = True

            rfvPreparedBy.Enabled = True
            rfvPreparedDate.Enabled = True
            revPreparedDate.Enabled = True

            Page.Validate("Save")
            If Page.IsValid = True Then


                Session(Me.txtTransactionID.Text & "MRR") = CreateMRRItemDetailTable()

                For Each gvr As GridViewRow In gvItemDetail.Rows

                    Dim lblSNo As Label = DirectCast(gvr.FindControl("lblSNo"), Label)
                    Dim lblItemID As Label = DirectCast(gvr.FindControl("lblItemID"), Label)
                    Dim lblItemName As Label = DirectCast(gvr.FindControl("lblItemName"), Label)
                    Dim lblDescription As Label = DirectCast(gvr.FindControl("lblDescription"), Label)
                    Dim txtItemQuantityEdit As TextBox = DirectCast(gvr.FindControl("txtItemQuantityEdit"), TextBox)
                    Dim lblMeasurementType As Label = DirectCast(gvr.FindControl("lblMeasurementType"), Label)
                    Dim lblStock As Label = DirectCast(gvr.FindControl("lblStock"), Label)
                    Dim lblUnitPrice As TextBox = DirectCast(gvr.FindControl("lblUnitPrice"), TextBox)
                    Dim lblStockNonStock As Label = DirectCast(gvr.FindControl("lblStockNonStock"), Label)
                    Dim lblSerialized As Label = DirectCast(gvr.FindControl("lblSerialized"), Label)
                    Dim lblPerishable As Label = DirectCast(gvr.FindControl("lblPerishable"), Label)

                    ''If Convert.ToDouble(txtItemQuantityEdit.Text) <> 0 Then

                    Dim dt As DataTable = CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable)

                    Dim dr As DataRow = dt.NewRow()

                    If dt.Rows.Count = 0 Then
                        dr("SNO") = 1
                    Else
                        dr("SNO") = CType(dt.Rows(dt.Rows.Count - 1)("SNO"), Integer) + 1
                    End If

                    dr("Item_ID") = lblItemID.Text
                    dr("Item_Name") = lblItemName.Text

                    dr("Quantity") = CDbl(txtItemQuantityEdit.Text.Trim())
                    dr("Unit_Price") = IIf(lblUnitPrice.Text = "", "0", lblUnitPrice.Text)
                    dr("Description") = lblDescription.Text.Trim()
                    dr("StockQty") = lblStock.Text.ToString().Trim()
                    dr("Measurement_Type") = lblMeasurementType.Text.Trim()
                    dr("StockNonStock") = lblStockNonStock.Text.Trim()
                    dr("Serialized") = lblSerialized.Text.Trim()
                    dr("Perishable") = lblPerishable.Text.Trim()

                    dt.Rows.Add(dr)
                    dt.AcceptChanges()

                    Session(Me.txtTransactionID.Text & "MRR") = dt
                    ''End If
                Next

                Dim dtCheckItems As DataTable = CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable)
                If (((dtCheckItems).Rows(0)("Item_ID").ToString() = Nothing) Or String.IsNullOrEmpty((dtCheckItems).Rows(0)("Item_ID").ToString())) Then
                    lblerror.Text = "Please add an item to continue."
                    Return
                End If

                _MRDate = txtMRDate.Text.Split("/")
                _MRDate(0) = _MRDate(2) & "-" & _MRDate(1) & "-" & _MRDate(0)
                Dim button = DirectCast(sender, Button)

                If ViewState("RecFound") = "0" Then
                    Dim dtSOItems As DataTable = CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable)
                    If IsNothing(dtSOItems) Or dtSOItems.Rows(0).IsNull("Item_ID") Then
                        lblerror.Text = "Please add article(s)."
                        Exit Sub
                    End If
                    dtSOItems.Columns.Remove("StockQty")
                    dtSOItems.AcceptChanges()
                    Session(Me.txtTransactionID.Text & "MRR") = dtSOItems

                    rstSupervisor = objMRR.GetSupervisor(User.Identity.Name)
                    If rstSupervisor.ResultSet.Tables(0).Rows.Count > 0 Then
                        If rstSupervisor.ResultSet.Tables(0).Rows(0)(3).ToString() <> "" And rstSupervisor.ResultSet.Tables(0).Rows(0)(3).ToString() <> Nothing Then
                            EmailSentToName = rstSupervisor.ResultSet.Tables(0).Rows(0)(2).ToString()
                            EmailRole = "HOD Approval"
                            Routing = "for HOD Approval"
                            RoutingReason = 1
                            Activity_Type_ID = 1

                        Else

                            lblerror.Text = "P2P ID of next level supervisor is not available or may not be active, hence IR cannot be generated."
                            Exit Sub
                        End If
                    Else
                        lblerror.Text = "P2P Profile of next level supervisor is not available or may not be active, hence IR cannot be generated."
                        Exit Sub
                    End If

                    rst = objMRR.InsertMasterRecord(lblPropertyID.Text, _MRDate(0), lblDepartmentID.Text, hdnRequired.Value, ddlRFTypeID.SelectedValue, User.Identity.Name, ddlStore.SelectedValue, CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable), User.Identity.Name, MRRFormID, Activity_Type_ID, rstSupervisor.ResultSet.Tables(0).Rows(0)(3), txtSendingReasonEdit.Text.Trim(), RoutingReason, txtRemarks.Text, Convert.ToInt32(ddlMealPeriod.SelectedValue), Convert.ToInt32(ddlMealType.SelectedValue))
                    If rst.IsSuccessful Then
                        Dim rst2 As Result = objMRR.GetIRTransactionID(rst.Identity, "IR")
                        sendMail(rst2.ResultSet.Tables(0).Rows(0)("Transaction_ID"), lblProperty.Text.ToString().Trim(), lblDepartment.Text.ToString().Trim(), ApprovalActionTxt, rstSupervisor.ResultSet.Tables(0).Rows(0)(3), False, ApprovalSequence_1.Text)
                        RemoveSession()
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Issue Request ID: " + rst2.ResultSet.Tables(0).Rows(0)(0).ToString() + " has been saved successfully and sent to " + rstSupervisor.ResultSet.Tables(0).Rows(0)(2).ToString() + " (" + rstSupervisor.ResultSet.Tables(0).Rows(0)(4).ToString + ")" + " " + Routing + ".'); window.location.href='../../default4.aspx'", True)
                    End If
                End If

                If ViewState("RecFound") = "1" Then

                    If button.Text = "Approve" Then
                        Me.txtRemarks.Text = Me.txtRemarks.Text.Replace("'", "''")
                        Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")

                        Dim PrefixSubString = txtTransactionID.Text.Substring(0, 3)

                        Dim Sequence = ApprovalSequence_1.Text + 1
                        Dim DualApprovalCheck As Result

                        DualApprovalCheck = objMRR.DualApprovalCheck(txtTransactionID.Text, Sequence, lblPropertyID.Text, AppUtility.GetEmployeeID)

                        If DualApprovalCheck.ResultSet.Tables(0).Rows(0)("VAL").ToString() = "0" Then
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Issue Request ID: " + txtTransactionID.Text.Trim + " has already been approved.'); window.location.href='../../default4.aspx'", True)
                            btnSave.Visible = False
                            Return
                        End If

                        Dim rstApprovalUser As Result = objMRR.GetApprovalSequence(MRRFormID, lblPropertyID.Text, ddlStore.SelectedValue, Sequence, False)
                        If rstApprovalUser.IsSuccessful Then
                            If Not String.IsNullOrEmpty(rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_ID")) And Not String.IsNullOrEmpty(rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_Name")) Then
                                EmailSentToName = rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_Name")
                                EmailRole = IIf(Sequence <= 2, "Cost Controller", IIf(Sequence > 3, "Store User", "Director Finance"))
                                Routing = IIf(Sequence <= 2, "Cost Controller", IIf(Sequence > 3, "Store User", "Director Finance"))
                                RoutingReason = Sequence
                                Activity_Type_ID = Sequence
                                _IsLastApproval = rstApprovalUser.ResultSet.Tables(0).Rows(0)("Is_LastApproval")
                            Else
                                lblerror.Text = "P2P ID of next level supervisor is not available or may not be active, hence IR cannot be generated."
                            End If
                        Else
                            lblerror.Text = "P2P Profile of next level supervisor is not available or may not be active, hence IR cannot be generated."
                            Exit Sub
                        End If

                        If String.IsNullOrEmpty(ViewState("HODEdiable")) Then
                            rst = objMRR.UpdateMasterRecord(Request.QueryString("IRRID"), lblPropertyID.Text, _MRDate(0), lblDepartmentID.Text, hdnRequired.Value, ddlRFTypeID.SelectedValue, User.Identity.Name, ddlStore.SelectedValue, CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable), User.Identity.Name, MRRFormID, Activity_Type_ID, rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_ID"), txtSendingReasonEdit.Text.Trim(), RoutingReason, txtRemarks.Text, Convert.ToInt32(ddlMealPeriod.SelectedValue), Convert.ToInt32(ddlMealType.SelectedValue), User.Identity.Name)
                            'Else
                            '    rst = objMRR.MarkApprovals(Request.QueryString("IRRID"), ddlRFTypeID.SelectedValue, User.Identity.Name, MRRFormID, Activity_Type_ID, rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_ID"), txtSendingReasonEdit.Text, IIf(_IsLastApproval = True, 21, RoutingReason), ddlCheckedBy.SelectedValue, ddlApprovedBy.SelectedValue, ddlApprovedBy3.SelectedValue, _IsLastApproval)
                            'End If
                        Else
                            Dim dtapprove1, dtapprove2, dtapprove3 As String

                            If Not String.IsNullOrEmpty(txtCheckedDate.Text) Then
                                dtapprove1 = GetMDYDate(txtCheckedDate.Text)
                            Else
                                dtapprove1 = Nothing
                            End If

                            If Not String.IsNullOrEmpty(txtApprovedDate.Text) Then
                                dtapprove2 = GetMDYDate(txtApprovedDate.Text)
                            Else
                                dtapprove2 = Nothing
                            End If

                            If Not String.IsNullOrEmpty(txtApprovedDate3.Text) Then
                                dtapprove3 = GetMDYDate(txtApprovedDate3.Text)
                            Else
                                dtapprove3 = Nothing
                            End If

                            rst = objMRR.MarkApprovals(Request.QueryString("IRRID"), ddlRFTypeID.SelectedValue, User.Identity.Name, MRRFormID, Activity_Type_ID, rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_ID"), txtSendingReasonEdit.Text, IIf(_IsLastApproval = True, 21, RoutingReason), dtapprove1, dtapprove2, dtapprove3, ddlCheckedBy.SelectedValue, ddlApprovedBy.SelectedValue, ddlApprovedBy3.SelectedValue, _IsLastApproval)
                        End If

                        If rst.IsSuccessful Then
                            RemoveSession()
                            If _IsLastApproval Then
                                sendMail(txtTransactionID.Text.Trim(), lblProperty.Text.Trim(), lblDepartment.Text.Trim(), StoreUserAction, rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_ID"), _IsLastApproval, Sequence)
                                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Issue Request ID: " + txtTransactionID.Text.Trim() + " has been saved successfully and sent to " + rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_Name") + " (" + rstApprovalUser.ResultSet.Tables(0).Rows(0)(3).ToString + ")" + " " + "for Issue Note generation.'); window.location.href='../../default4.aspx'", True) ''+ " (Store User)'); window.location.href='../../default4.aspx'", True)
                            Else
                                sendMail(txtTransactionID.Text.Trim(), lblProperty.Text.Trim(), lblDepartment.Text.Trim(), ApprovalActionTxt, rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_ID"), _IsLastApproval, Sequence)
                                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Issue Request ID: " + txtTransactionID.Text.Trim() + " has been saved successfully and sent to " + rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_Name") + " (" + rstApprovalUser.ResultSet.Tables(0).Rows(0)(3).ToString + ")" + " " + "for Approval.'); window.location.href='../../default4.aspx'", True)
                            End If
                        End If

                    ElseIf button.Text = "Disapprove" Then
                        Routing = "For Disapproval"
                        rst = objMRR.UpdateStatusForCancel(Request.QueryString("IRRID"), User.Identity.Name, txtSendingReasonEdit.Text + " | " + "Disapproved", AppUtility.GetEmployeeID)
                        If rst.IsSuccessful Then
                            RemoveSession()
                            sendMail(txtTransactionID.Text.Trim(), lblProperty.Text.Trim(), lblDepartment.Text.Trim(), Disapprovedfromapprovalauthorit, ViewState("MakeEmpID"), _IsLastApproval, 1)
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Issue Request ID: " + txtTransactionID.Text.Trim() + " has been cancelled. '); window.location.href='../../default4.aspx'", True)
                        End If
                    ElseIf button.Text = "Send Back To Initiator" Then
                        rst = objMRR.SentBackToInitiator(Request.QueryString("IRRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReasonEdit.Text, ddlRFTypeID.SelectedValue)
                        RemoveSession()
                        sendMail(txtTransactionID.Text.Trim(), lblProperty.Text.Trim(), lblDepartment.Text.Trim(), Sentbackfromapprovalauthority, ViewState("MakeEmpID"), _IsLastApproval, 1)
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Issue Request ID: " + txtTransactionID.Text.Trim() + " has been sent back to initiator for modification.');window.location.href='../../default4.aspx'", True)

                    Else

                        Dim rstValidateStore = objMRR.CheckStoreValidation(Me.txtTransactionID.Text)

                        If rstValidateStore.IsSuccessful = True Then
                            _IsLastApproval = rstValidateStore.ResultSet.Tables(2).Rows(0)("Is_LastApproval")
                        End If

                        If ViewState("SentTo") = ddlPreparedBy.SelectedValue And ViewState("SentTo") = User.Identity.Name Then

                            rstSupervisor = objMRR.GetSupervisor(User.Identity.Name)
                            If rstSupervisor.ResultSet.Tables(0).Rows.Count > 0 Then
                                If rstSupervisor.ResultSet.Tables(0).Rows(0)(3).ToString() <> "" And rstSupervisor.ResultSet.Tables(0).Rows(0)(3).ToString() <> Nothing Then
                                    EmailSentToName = rstSupervisor.ResultSet.Tables(0).Rows(0)(2).ToString()
                                    EmailRole = "HOD Approval"
                                    Routing = "for HOD Approval"
                                    RoutingReason = 1
                                    Activity_Type_ID = 1

                                Else
                                    lblerror.Text = "P2P ID of next level supervisor is not available or may not be active, hence IR cannot be generated."
                                    Exit Sub
                                End If
                            Else
                                lblerror.Text = "P2P Profile of next level supervisor is not available or may not be active, hence IR cannot be generated."
                                Exit Sub
                            End If

                            If _IsLastApproval = True Then
                                rst = objMRR.UpdateMasterRecord(Request.QueryString("IRRID"), lblPropertyID.Text, _MRDate(0), lblDepartmentID.Text, hdnRequired.Value, ddlRFTypeID.SelectedValue, User.Identity.Name, ddlStore.SelectedValue, CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable), User.Identity.Name, MRRFormID, Activity_Type_ID, AppUtility.GetEmployeeID(), txtSendingReasonEdit.Text.Trim(), IIf(_IsLastApproval = True, 21, RoutingReason), txtRemarks.Text, Convert.ToInt32(ddlMealPeriod.SelectedValue), Convert.ToInt32(ddlMealType.SelectedValue), ddlCheckedBy.SelectedValue)
                            Else
                                rst = objMRR.UpdateMasterRecord(Request.QueryString("IRRID"), lblPropertyID.Text, _MRDate(0), lblDepartmentID.Text, hdnRequired.Value, ddlRFTypeID.SelectedValue, User.Identity.Name, ddlStore.SelectedValue, CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable), User.Identity.Name, MRRFormID, Activity_Type_ID, rstSupervisor.ResultSet.Tables(0).Rows(0)(3), txtSendingReasonEdit.Text.Trim(), IIf(_IsLastApproval = True, 21, RoutingReason), txtRemarks.Text, Convert.ToInt32(ddlMealPeriod.SelectedValue), Convert.ToInt32(ddlMealType.SelectedValue), ddlCheckedBy.SelectedValue)
                            End If

                            If rst.IsSuccessful Then
                                RemoveSession()
                                sendMail(txtTransactionID.Text, lblProperty.Text.ToString().Trim(), lblDepartment.Text.ToString().Trim(), ApprovalActionTxt, rstSupervisor.ResultSet.Tables(0).Rows(0)(3), False, ApprovalSequence_1.Text)
                                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Issue Request ID: " + txtTransactionID.Text + " has been saved successfully and sent to " + rstSupervisor.ResultSet.Tables(0).Rows(0)("EmployeeName") + " (" + rstSupervisor.ResultSet.Tables(0).Rows(0)(4).ToString + ")" + " " + "for HOD Approval.'); window.location.href='../../default4.aspx'", True)
                            End If
                        ElseIf User.Identity.Name = ViewState("SentTo") And rstValidateStore.ResultSet.Tables(1).Rows.Count = 1 And ViewState("LastApproved") = True Then

                            If chkClosed.Checked Then
                                rst = objMRR.UpdateClosedMRR(Request.QueryString("IRRID"), lblDepartmentID.Text, hdnRequired.Value, ddlRFTypeID.SelectedValue, User.Identity.Name, User.Identity.Name, MRRFormID, 3, AppUtility.GetEmployeeID, txtSendingReasonEdit.Text.Trim(), 21, txtRemarks.Text)
                            Else
                                rst = objMRR.UpdateMasterRecord(Request.QueryString("IRRID"), lblPropertyID.Text, _MRDate(0), lblDepartmentID.Text, hdnRequired.Value, ddlRFTypeID.SelectedValue, User.Identity.Name, ddlStore.SelectedValue, CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable), User.Identity.Name, MRRFormID, 2, AppUtility.GetEmployeeID, txtSendingReasonEdit.Text.Trim(), 21, txtRemarks.Text, Convert.ToInt32(ddlMealPeriod.SelectedValue), Convert.ToInt32(ddlMealType.SelectedValue), ddlCheckedBy.SelectedValue)
                            End If

                            If rst.IsSuccessful Then
                                RemoveSession()
                                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Issue Request ID: " + txtTransactionID.Text + " has been saved successfully'); window.location.reload()", True)
                            End If
                        Else
                            rst = objMRR.UpdateClosedMRR(Request.QueryString("IRRID"), lblDepartmentID.Text, hdnRequired.Value, ddlRFTypeID.SelectedValue, User.Identity.Name, User.Identity.Name, MRRFormID, 3, AppUtility.GetEmployeeID, txtSendingReasonEdit.Text.Trim(), 21, txtRemarks.Text)

                            If rst.IsSuccessful Then
                                RemoveSession()
                                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Issue Request ID: " + txtTransactionID.Text + " has been saved successfully'); window.location.href='../../default4.aspx'", True)
                            End If
                        End If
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
    Private Function IsRowValid(ByVal row As GridViewRow) As Boolean
        Dim dt As DataTable = Session(Me.txtTransactionID.Text & "MRR")
        Dim dr() As DataRow = dt.Select("SNO ='" + row.Cells(1).Text + "'")
        If dr.Length = 0 Then
            Return True
            Exit Function
        End If

        Dim txtItemQuantity As TextBox = CType(row.FindControl("txtItemQuantityEdit"), TextBox)
        Dim rfvItemQuantity As RequiredFieldValidator = CType(row.FindControl("rfvItemQuantityEdit"), RequiredFieldValidator)

        rfvItemQuantity.Enabled = True

        Page.Validate()
        If Page.IsValid = True Then


            dr(0)("SNO") = row.Cells(1).Text
            dr(0)("Quantity") = CDbl(txtItemQuantity.Text.Trim)

            Return True
        End If

        Return False
    End Function
    Private Sub fillData()

        Dim rst As New Result()

        Try
            Me.rfvTransactionID.Enabled = True

            rst = objMRR.GetIssueRequestData(ViewState("QueryString"))

            If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                txtTransactionID.Text = rst.ResultSet.Tables(0).Rows(0)("Transaction_ID").ToString()
                txtMRRDate.Text = String.Format("{0:dd/MM/yyyy}", rst.ResultSet.Tables(0).Rows(0)("MRR_Date"))
                txtMRDate.Text = String.Format("{0:dd/MM/yyyy}", rst.ResultSet.Tables(0).Rows(0)("MR_Date"))
                If rst.ResultSet.Tables(0).Rows(0)("Make_ID") <> "" Then
                    ViewState("PreparedName") = rst.ResultSet.Tables(0).Rows(0)("Make_Name")
                    ViewState("MakeEmpID") = rst.ResultSet.Tables(0).Rows(0)("Make_Emp_ID")

                    ddlPreparedBy.Items.Add(New ListItem(rst.ResultSet.Tables(0).Rows(0)("Make_Name"), rst.ResultSet.Tables(0).Rows(0)("Make_ID")))
                End If

                If Not rst.ResultSet.Tables(0).Rows(0).IsNull("Is_LastApproval") Then
                    _IsLastApproval = rst.ResultSet.Tables(0).Rows(0)("Is_LastApproval")
                    ViewState("LastApproved") = rst.ResultSet.Tables(0).Rows(0)("Is_LastApproval")
                End If

                txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables(0).Rows(0)("Make_Date"))

                Me.LoadStartupData()
                lblProperty.Text = rst.ResultSet.Tables(0).Rows(0)("Property_Name")
                lblPropertyID.Text = rst.ResultSet.Tables(0).Rows(0)("Property_ID")
                lblDepartment.Text = rst.ResultSet.Tables(0).Rows(0)("Requested_By_Department_Name")
                lblDepartmentID.Text = rst.ResultSet.Tables(0).Rows(0)("Requested_By_Department")
                txtRemarks.Text = IIf(rst.ResultSet.Tables(0).Rows(0).IsNull("Master_Comments"), "", rst.ResultSet.Tables(0).Rows(0)("Master_Comments").ToString.Trim()) 'rst.ResultSet.Tables(0).Rows(0)("Master_Comments")
                ddlRFTypeID.SelectedValue = IIf(rst.ResultSet.Tables(0).Rows(0).IsNull("Required_For_Type"), "E", rst.ResultSet.Tables(0).Rows(0)("Required_For_Type"))

                ViewState("SentTo") = rst.ResultSet.Tables(2).Rows(rst.ResultSet.Tables(2).Rows.Count - 1)("Sent_To")

                ' ''Changes by Owais 17-01-2019
                'If Not ddlPreparedBy.SelectedValue.Trim().Equals(ViewState("SentTo").ToString().Trim()) Then
                '    lblDepartmentName.Text = IIf(rst.ResultSet.Tables(0).Rows(0).IsNull("Req_Department_Name"), "", rst.ResultSet.Tables(0).Rows(0)("Req_Department_Name").ToString.Trim())
                'End If
                ' ''End changes by Owais 17-01-2019

                lblStatus.Visible = True
                txtStatus.Visible = True
                txtStatus.Text = rst.ResultSet.Tables(0).Rows(0)("Status_ID")
                txtRequiredID.Text = IIf(rst.ResultSet.Tables(0).Rows(0).IsNull("Required_For"), "", rst.ResultSet.Tables(0).Rows(0)("Required_For").ToString.Trim())
                hdnRequired.Value = IIf(rst.ResultSet.Tables(0).Rows(0).IsNull("Required_For_ID"), "", rst.ResultSet.Tables(0).Rows(0)("Required_For_ID"))
                ddlStore.SelectedValue = IIf(rst.ResultSet.Tables(0).Rows(0).IsNull("Store_ID"), "", rst.ResultSet.Tables(0).Rows(0)("Store_ID"))
                Session("StoreID") = IIf(rst.ResultSet.Tables(0).Rows(0).IsNull("Store_ID"), "", rst.ResultSet.Tables(0).Rows(0)("Store_ID"))
                ddlMealPeriod.SelectedValue = IIf(rst.ResultSet.Tables(0).Rows(0).IsNull("Meal_Period_ID"), "", rst.ResultSet.Tables(0).Rows(0)("Meal_Period_ID"))
                ddlMealType.SelectedValue = IIf(rst.ResultSet.Tables(0).Rows(0).IsNull("Meal_Type_ID"), "", rst.ResultSet.Tables(0).Rows(0)("Meal_Type_ID"))
                llblToal.Text = rst.ResultSet.Tables(1).Rows(0)("TotalQty")
                bltotalprice.Text = rst.ResultSet.Tables(1).Rows(0)("totalValue")
                If rst.ResultSet.Tables(0).Rows(0)("Checked_By").[GetType]() Is GetType(String) Then
                    If rst.ResultSet.Tables(0).Rows(0)("Checked_By") <> "" Then

                        ddlCheckedBy.Items.Add(New ListItem(rst.ResultSet.Tables(0).Rows(0)("Checked_Name"), rst.ResultSet.Tables(0).Rows(0)("Checked_By")))
                        ddlCheckedBy.SelectedValue = rst.ResultSet.Tables(0).Rows(0)("Checked_By")
                        txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables(0).Rows(0)("Checked_Date"))
                        lblApprovedBy1.Text = "Approval 1 By " + rst.ResultSet.Tables(0).Rows(0)("Designation_Approval_1")
                        Me.ddlCheckedBy.Visible = True
                        Me.txtCheckedDate.Visible = True
                        Me.lblApprovedBy1.Visible = True
                        'chkCheckedByApproved.Checked = True
                        Me.lblStatusApproved1.Text = "Approved"
                        ViewState("HODEdiable") = rst.ResultSet.Tables(0).Rows(0)("Checked_By")
                    Else
                        lblApprovedBy1.Text = "Approval 1 By " + AppUtility.GetEmployeeDesignation()
                        Me.lblStatusApproved1.Text = String.Empty
                        ViewState("HODEdiable") = String.Empty
                    End If
                Else
                    If Not IsDBNull(rst.ResultSet.Tables(0).Rows(0)("Checked_By")) Then
                        ddlCheckedBy.Items.Add(New ListItem(rst.ResultSet.Tables(0).Rows(0)("Checked_Name"), rst.ResultSet.Tables(0).Rows(0)("Checked_By")))
                        ddlCheckedBy.SelectedValue = rst.ResultSet.Tables(0).Rows(0)("Checked_By")
                        txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables(0).Rows(0)("Checked_Date"))
                        lblApprovedBy1.Text = "Approval 1 By " + rst.ResultSet.Tables(0).Rows(0)("Designation_Approval_1")
                        Me.ddlCheckedBy.Visible = True
                        Me.txtCheckedDate.Visible = True
                        Me.lblApprovedBy1.Visible = True
                        'chkCheckedByApproved.Checked = True
                        Me.lblStatusApproved1.Text = "Approved"
                        ViewState("HODEdiable") = rst.ResultSet.Tables(0).Rows(0)("Checked_By")
                    Else
                        lblApprovedBy1.Text = "Approval 1 By " + AppUtility.GetEmployeeDesignation()
                        Me.lblStatusApproved1.Text = String.Empty
                        ViewState("HODEdiable") = String.Empty
                    End If
                End If

                If rst.ResultSet.Tables(0).Rows(0)("Approved_By").[GetType]() Is GetType(String) Then
                    If rst.ResultSet.Tables(0).Rows(0)("Approved_By") <> "" Then

                        ddlApprovedBy.Items.Add(New ListItem(rst.ResultSet.Tables(0).Rows(0)("Approved_Name"), rst.ResultSet.Tables(0).Rows(0)("Approved_By")))
                        ddlApprovedBy.SelectedValue = rst.ResultSet.Tables(0).Rows(0)("Approved_By")
                        txtApprovedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables(0).Rows(0)("Approved_Date"))

                        lblApprovedBy2.Text = "Approval 2 By " + rst.ResultSet.Tables(0).Rows(0)("Designation_Approval_2")
                        Me.ddlApprovedBy.Visible = True
                        Me.txtApprovedDate.Visible = True
                        Me.lblApprovedBy2.Visible = True
                        Me.lblStatusApproved2.Text = "Approved"
                    Else
                        lblApprovedBy2.Text = "Approval 2 By " + AppUtility.GetEmployeeDesignation()
                        Me.lblStatusApproved2.Text = String.Empty
                    End If
                Else
                    If Not IsDBNull(rst.ResultSet.Tables(0).Rows(0)("Approved_By")) Then

                        ddlApprovedBy.Items.Add(New ListItem(rst.ResultSet.Tables(0).Rows(0)("Approved_Name"), rst.ResultSet.Tables(0).Rows(0)("Approved_By")))
                        ddlApprovedBy.SelectedValue = rst.ResultSet.Tables(0).Rows(0)("Approved_By")
                        txtApprovedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables(0).Rows(0)("Approved_Date"))

                        lblApprovedBy2.Text = "Approval 2 By " + rst.ResultSet.Tables(0).Rows(0)("Designation_Approval_2")
                        Me.ddlApprovedBy.Visible = True
                        Me.txtApprovedDate.Visible = True
                        Me.lblApprovedBy2.Visible = True
                        Me.lblStatusApproved2.Text = "Approved"
                    Else
                        lblApprovedBy2.Text = "Approval 2 By " + AppUtility.GetEmployeeDesignation()
                        Me.lblStatusApproved2.Text = String.Empty
                    End If
                End If

                If rst.ResultSet.Tables(0).Rows(0)("Approved2_By").[GetType]() Is GetType(String) Then
                    If Not String.IsNullOrEmpty(rst.ResultSet.Tables(0).Rows(0)("Approved2_By")) Then

                        ddlApprovedBy3.Items.Add(New ListItem(rst.ResultSet.Tables(0).Rows(0)("Approved2_Name"), rst.ResultSet.Tables(0).Rows(0)("Approved2_By")))
                        ddlApprovedBy3.SelectedValue = rst.ResultSet.Tables(0).Rows(0)("Approved2_By")
                        txtApprovedDate3.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables(0).Rows(0)("Approved2_Date"))
                        lblApprovedBy3.Text = "Approval 3 By " + rst.ResultSet.Tables(0).Rows(0)("Designation_Approval_3")
                        Me.ddlApprovedBy3.Visible = True
                        Me.txtApprovedDate3.Visible = True
                        Me.lblApprovedBy3.Visible = True
                        Me.lblStatusApproved3.Text = "Approved"
                    Else
                        lblApprovedBy3.Text = "Approval 3 By " + AppUtility.GetEmployeeDesignation()
                        Me.lblStatusApproved3.Text = String.Empty
                    End If
                Else
                    If Not IsDBNull(rst.ResultSet.Tables(0).Rows(0)("Approved2_By")) Then

                        ddlApprovedBy3.Items.Add(New ListItem(rst.ResultSet.Tables(0).Rows(0)("Approved2_Name"), rst.ResultSet.Tables(0).Rows(0)("Approved2_By")))
                        ddlApprovedBy3.SelectedValue = rst.ResultSet.Tables(0).Rows(0)("Approved2_By")
                        txtApprovedDate3.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables(0).Rows(0)("Approved2_Date"))
                        lblApprovedBy3.Text = "Approval 3 By " + rst.ResultSet.Tables(0).Rows(0)("Designation_Approval_3")
                        Me.ddlApprovedBy3.Visible = True
                        Me.txtApprovedDate3.Visible = True
                        Me.lblApprovedBy3.Visible = True
                        Me.lblStatusApproved3.Text = "Approved"
                    Else
                        lblApprovedBy3.Text = "Approval 3 By " + AppUtility.GetEmployeeDesignation()
                        Me.lblStatusApproved3.Text = String.Empty
                    End If
                End If

                If Not IsDBNull(rst.ResultSet.Tables(0).Rows(0)("Is_Closed")) Then
                    chkClosed.Checked = rst.ResultSet.Tables(0).Rows(0)("Is_Closed")
                ElseIf ViewState("SentTo") = User.Identity.Name And IsDBNull(rst.ResultSet.Tables(0).Rows(0)("Is_Closed")) And _IsLastApproval = True Then
                    chkClosed.Enabled = True
                End If

                Session("EmployeeORDepart") = rst.ResultSet.Tables(0).Rows(0)("Required_For_Type")

                ViewState("RecFound") = "1"
                txtTransactionID.ReadOnly = True

                Me.fillGVMRRItem(rst.ResultSet.Tables(1))

                For Each gvr As GridViewRow In gvItemDetail.Rows
                    Dim txtItemQuantityEdit As TextBox = DirectCast(gvr.FindControl("txtItemQuantityEdit"), TextBox)
                    txtItemQuantityEdit.Enabled = False
                Next

                Me.gvForwardSummary.DataSource = rst.ResultSet.Tables(2)
                Me.gvForwardSummary.DataBind()

            Else
                Alert.Show("The record does not exist!")

            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    Protected Sub ddlRFTypeID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlRFTypeID.SelectedIndexChanged
        If ddlRFTypeID.SelectedValue = "E" Then
            Session("EmployeeORDepart") = "E"
            ''Changes by Owais 16-01-2019
            txtRequiredID.Text = String.Empty
            hdnRequired.Value = String.Empty
        ElseIf ddlRFTypeID.SelectedValue = "D" Then
            Session("EmployeeORDepart") = "D"
            txtRequiredID.Text = String.Empty
            hdnRequired.Value = String.Empty
        ElseIf ddlRFTypeID.SelectedValue = "S" Then
            Session("EmployeeORDepart") = "S"
            txtRequiredID.Text = String.Empty
            hdnRequired.Value = String.Empty
        ElseIf ddlRFTypeID.SelectedValue = "B" Then
            Session("EmployeeORDepart") = "B"
            txtRequiredID.Text = String.Empty
            hdnRequired.Value = String.Empty
        Else
            Session("EmployeeORDepart") = "D"
            'txtRequiredID.Text = lblDepartment.Text
            'hdnRequired.Value = lblDepartmentID.Text
            ''End changes by Owais 16-01-2019
        End If
    End Sub
    Private Sub dgMRRDetail2_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgMRRDetail2.ItemCommand
        Dim _FormID As LinkButton
        Dim _IssueRef As String
        Try
            _IssueRef = CType(dgMRRDetail2.DataKeys(e.Item.ItemIndex), String)
            _FormID = e.Item.FindControl("btnDocument")
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.open('issue.aspx?TransactionID=" & _IssueRef & "&FormID=" & _FormID.Text & "')", True)

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    Protected Sub gvItemDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvItemDetail.RowCommand
        Dim dt As DataTable
        Dim index As Integer = 0

        If e.CommandName.Equals("Add") Then

            Dim lblSNo As Label = CType(Me.gvItemDetail.FooterRow.FindControl("lblSNo"), Label)
            Dim lblItemID As Label = CType(Me.gvItemDetail.FooterRow.FindControl("lblItemID"), Label)
            Dim lblStock As Label = CType(Me.gvItemDetail.FooterRow.FindControl("lblStock"), Label)
            Dim txtitem As TextBox = CType(Me.gvItemDetail.FooterRow.FindControl("txtitem"), TextBox)
            Dim rfvItem As RequiredFieldValidator = DirectCast(Me.gvItemDetail.FooterRow.FindControl("rfvItem"), RequiredFieldValidator)
            rfvItem.Enabled = True
            Dim lblDescription As Label = CType(Me.gvItemDetail.FooterRow.FindControl("lblDescription"), Label)
            Dim txtItemQuantityEdit As TextBox = CType(Me.gvItemDetail.FooterRow.FindControl("txtItemQuantityEdit"), TextBox)
            Dim rfvItemQuantityEdit As RequiredFieldValidator = DirectCast(Me.gvItemDetail.FooterRow.FindControl("rfvItemQuantityEdit"), RequiredFieldValidator)
            rfvItemQuantityEdit.Enabled = True

            Dim lblMeasurementType As Label = CType(Me.gvItemDetail.FooterRow.FindControl("lblMeasurementType"), Label)
            Dim splitChar As String() = New String(2) {}
            splitChar(0) = "|"
            Dim item As String() = txtitem.Text.Split(splitChar, System.StringSplitOptions.None)

            Page.Validate("gvItemDetail")
            If Page.IsValid = True Then

                'If lblStock.Text.Trim = "0.00" Or Convert.ToDecimal(txtItemQuantityEdit.Text) > Convert.ToDecimal(lblStock.Text.Trim) Then
                '    Me.lblerror.Text = "Request quantity cannot be greater than stock available."
                '    Return
                'End If

                If txtItemQuantityEdit.Text.Trim = 0 Then
                    Me.lblerror.Text = "Quantity must be greater than 0"
                    Return
                Else
                    lblerror.Text = String.Empty
                End If

                dt = CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable)

                If Me.gvItemDetail.Rows(0).Visible = False Then
                    dt.Rows(0).Delete()
                End If

                If dt.Rows.Count > 0 Then

                    For i As Integer = 0 To dt.Rows.Count - 1
                        Dim dtItems As String = dt.Rows(i)("ITEM_ID").ToString()

                        If dtItems = item(0).ToString().Trim() Then
                            lblerror.Text = "The same item is already available in this item detail grid."
                            lblerror.Focus()
                            Return
                        Else
                        End If
                    Next
                End If

                Dim dr As DataRow = dt.NewRow()

                If dt.Rows.Count = 0 Then
                    dr("SNO") = 1
                Else
                    dr("SNO") = CType(dt.Rows(dt.Rows.Count - 1)("SNO"), Integer) + 1
                End If

                'dr("Item_ID") = hdnitemCode.Value
                dr("Item_Name") = item(1)

                dr("Quantity") = CDbl(txtItemQuantityEdit.Text.Trim())
                dr("Description") = lblDescription.Text.Trim()
                dr("StockQty") = item(4).ToString().Trim()
                dr("Measurement_Type") = lblMeasurementType.Text.Trim()

                dt.Rows.Add(dr)
                dt.AcceptChanges()

                Session(Me.txtTransactionID.Text & "MRR") = dt
                Me.fillGVMRRItem(dt)

            End If
        End If

    End Sub
    Protected Sub gvItemDetail_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvItemDetail.RowDeleting
        Dim dt As DataTable

        dt = Session(Me.txtTransactionID.Text & "MRR")
        dt.Rows(e.RowIndex).Delete() 'Find(SNO).Delete()
        dt.AcceptChanges()


        fillGVMRRItem(dt)

    End Sub
    Public Sub txtitem_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try

            Dim dt As DataTable = CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable)
            Dim lblSNo As Label = CType(Me.gvItemDetail.FooterRow.FindControl("lblSNo"), Label)
            Dim lblItemID As Label = CType(Me.gvItemDetail.FooterRow.FindControl("lblItemID"), Label)
            Dim txtitem As TextBox = CType(Me.gvItemDetail.FooterRow.FindControl("txtitem"), TextBox)
            Dim lblDescription As Label = CType(Me.gvItemDetail.FooterRow.FindControl("lblDescription"), Label)
            Dim lblStock As Label = CType(Me.gvItemDetail.FooterRow.FindControl("lblStock"), Label)
            Dim txtItemQuantityEdit As TextBox = CType(Me.gvItemDetail.FooterRow.FindControl("txtItemQuantityEdit"), TextBox)
            Dim lblMeasurementType As Label = CType(Me.gvItemDetail.FooterRow.FindControl("lblMeasurementType"), Label)
            Dim splitChar As String() = New String(2) {}
            splitChar(0) = "|"
            Dim item As String() = txtitem.Text.Split(splitChar, System.StringSplitOptions.None)

            If item(0) <> "" And item.Count > 1 Then
                lblSNo.Text = dt.Rows.Count
                lblItemID.Text = item(0).ToString().Trim()
                lblDescription.Text = item(2).ToString().Trim()
                txtItemQuantityEdit.Text = item(3).ToString().Trim()
                lblStock.Text = item(4).ToString().Trim()
                lblMeasurementType.Text = item(5).ToString().Trim()
                lblerror.Text = String.Empty
            Else
                lblSNo.Text = String.Empty
                lblItemID.Text = String.Empty
                lblDescription.Text = String.Empty
                txtItemQuantityEdit.Text = String.Empty
                lblStock.Text = String.Empty
                lblMeasurementType.Text = String.Empty

                'hdnitemCode.Value = ""
                lblerror.Text = "Item is not valid."
                Exit Sub
            End If

            gvItemDetail.FooterRow.Visible = True
        Catch ex As Exception
            Me.lblerror.Text = ex.ToString
        End Try
    End Sub
    Function IsItemValid(ByVal ItemID As String) As Boolean
        Dim dt As DataTable
        dt = HttpContext.Current.Session("DTItem")

        Dim foundRows As DataRow() = dt.Select("Item_ID='" & ItemID & "'", "", DataViewRowState.OriginalRows)

        If foundRows.Length <= 0 Then
            Return False
        Else
            Return True
        End If

    End Function
    Function IsSentToValid(ByVal SentTo As String) As Boolean
        Dim dt As DataTable
        dt = HttpContext.Current.Session("EmployeeList")
        'If dt Is Nothing Then
        '    Dim _obj As New AdministrativeMaterialRequestBusinessObject
        '    dt = _obj.GetStartUpData.ResultSet.Tables(0)
        '    HttpContext.Current.Session("EmployeeList") = dt
        'End If
        Dim foundRows As DataRow() = dt.Select("USER_ID='" & SentTo & "'", "", DataViewRowState.OriginalRows)

        If foundRows.Length <= 0 Then
            Return False
        Else
            Return True
        End If
    End Function
    Protected Sub ddlStore_SelectedIndexChanged(sender As Object, e As EventArgs)
        If Not String.IsNullOrEmpty(ddlStore.SelectedValue) Then
            lblerror.Text = ""
            hdnItemID.Value = String.Empty

            Dim CategoryCode As Result
            CategoryCode = objMRR.GetItemSearchIssueRequestByStoreID(ddlStore.SelectedValue)

            chkbx_IsPerishable.Checked = False
            AddItems.Enabled = True

            HttpContext.Current.Session("Items") = CategoryCode.ResultSet.Tables(0)

            Session(Me.txtTransactionID.Text & "MRR") = CreateMRRItemDetailTable()
            fillGVMRRItem(Session(Me.txtTransactionID.Text & "MRR"))
            ViewState("ITEMID") = String.Empty
        Else
            lblerror.Text = "Please select a store."
            mpIR.Hide()
            HttpContext.Current.Session("Items") = Nothing
            txtItemSearch.Text = String.Empty
            hdnItemSearch.Value = String.Empty
        End If

    End Sub
    Protected Sub btnCreateIN_Click(sender As Object, e As EventArgs)
        Response.Redirect(String.Format("/Inventory/Transactions/Issue.aspx?IRID={0}", Convert.ToString(Request.QueryString("IRRID"))))
    End Sub
    Protected Sub chkClosed_CheckedChanged(sender As Object, e As EventArgs)
        If (chkClosed.Checked = True) Then
            btnSave.Visible = True
        Else
            Dim rstValidateStore = objMRR.CheckStoreValidation(Me.txtTransactionID.Text)
            If User.Identity.Name = ViewState("SentTo") And rstValidateStore.ResultSet.Tables(0).Rows.Count = 0 And rstValidateStore.ResultSet.Tables(1).Rows.Count = 1 And ViewState("LastApproved") = True Then
                btnSave.Visible = True
            Else
                btnSave.Visible = False
            End If
        End If
    End Sub
    Protected Sub btnGenerateIssueNote_Click(sender As Object, e As EventArgs)
        Dim mrrid As Integer = Request.QueryString("IRRID")
        ' ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href='Issue.aspx?OperationMode=Auto&Issue_Request_ID='" + mrrid.ToString(), True)
        ' ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href='Issue.aspx?OperationMode=Auto&Issue_Request_ID='" + Convert.ToString(2), True)
        Response.Redirect("Issue.aspx?OperationMode=Auto&Issue_Request_ID=" & mrrid.ToString())
    End Sub
#End Region

#Region "PopUp Work"

    Protected Sub chkbx_IsPerishable_CheckedChanged(sender As Object, e As EventArgs)
        If chkbx_IsPerishable.Checked = True Then
            AddItems.Enabled = False
            txtItemSearch.Enabled = True
            btnSearchItem.Enabled = True
            If ddlStore.SelectedValue = "" Then
                lblerror.Text = "Please select a store."
                lblerror.Focus()
                Return
            End If

            Session(Me.txtTransactionID.Text & "MRR") = CreateMRRItemDetailTable()
            Dim rst1 As Result = objMRR.GET_IS_PERECIABLE_ITEM(lblPropertyID.Text, ddlStore.SelectedValue, DateTime.Now.Date)
            Session(Me.txtTransactionID.Text & "MRR") = rst1.ResultSet.Tables(0)
            fillGVMRRItem(Session(Me.txtTransactionID.Text & "MRR"))
        Else
            AddItems.Enabled = True
            txtItemSearch.Enabled = True
            btnSearchItem.Enabled = True
            rfvStore.Enabled = False
            Session(Me.txtTransactionID.Text & "MRR") = Nothing
            Session(Me.txtTransactionID.Text & "MRR") = CreateMRRItemDetailTable()
            fillGVMRRItem(Session(Me.txtTransactionID.Text & "MRR"))
            ViewState("ITEMID") = String.Empty
        End If

    End Sub

    Protected Sub AddItems_Click(sender As Object, e As EventArgs)

        Page.Validate("AddItem")
        If (Page.IsValid = True) Then
            Dim dt As DataTable = CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable)
            'txtItemsID.Text = ViewState("ITEMID")
            lblerror2.Text = String.Empty
            ViewState("startRowIndex") = 0
            ViewState("currentPageNumber") = 0
            'secondndlevelID = SecondLevelCategory.SelectedValue
            Dim Res As Result = objMRR.GetCategory(ddlStore.SelectedValue)
            ListCategorynItem.DataSource = Res.ResultSet.Tables(0)
            ListCategorynItem.DataBind()

            'For Each gvr As GridViewRow In gvItemDetail.Rows

            '    Dim lblSNo As Label = DirectCast(gvr.FindControl("lblSNo"), Label)
            '    Dim lblItemID As Label = DirectCast(gvr.FindControl("lblItemID"), Label)
            '    Dim lblItemName As Label = DirectCast(gvr.FindControl("lblItemName"), Label)
            '    Dim lblDescription As Label = DirectCast(gvr.FindControl("lblDescription"), Label)
            '    Dim txtItemQuantityEdit As TextBox = DirectCast(gvr.FindControl("txtItemQuantityEdit"), TextBox)
            '    Dim lblMeasurementType As Label = DirectCast(gvr.FindControl("lblMeasurementType"), Label)
            '    Dim lblStock As Label = DirectCast(gvr.FindControl("lblStock"), Label)
            '    Dim lblUnitPrice As Label = DirectCast(gvr.FindControl("lblUnitPrice"), Label)
            '    If (lblItemID.Text <> "") Then


            '        Dim dr As DataRow = dt.NewRow()
            '        If dt.Rows.Count = 0 Then
            '            dr("SNO") = 1
            '        Else
            '            dr("SNO") = CType(dt.Rows(dt.Rows.Count - 1)("SNO"), Integer) + 1
            '        End If

            '        dr("Item_ID") = lblItemID.Text
            '        dr("Item_Name") = lblItemName.Text
            '        dr("Quantity") = String.Format("{0:#,##0.##}", txtItemQuantityEdit.Text.Trim())
            '        dr("Unit_Price") = String.Format("{0:#,##0.##}", CDbl(lblUnitPrice.Text.Trim()))
            '        dr("Description") = lblDescription.Text.Trim()
            '        dr("StockQty") = lblStock.Text.ToString().Trim()
            '        dr("Measurement_Type") = lblMeasurementType.Text.Trim()
            '        dr("Total_Price") = txtItemQuantityEdit.Text.Trim() * CDbl(lblUnitPrice.Text.Trim())
            '        dt.Rows.Add(dr)
            '        dt.AcceptChanges()
            '    End If
            'Next
            Dim rst1 As Result = objMRR.GetMostFrequentItemsIssueRequest(txtItemsID.Text, MRRFormID, Convert.ToInt32(ViewState("startRowIndex")), ddlStore.SelectedValue, DateTime.Now.Date)

            If rst1.IsSuccessful Then

                btnFirst.Visible = True
                btnPrevious.Visible = True
                btnNext.Visible = True
                btnLast.Visible = True
                lblCurrentPage.Visible = True
                lbltotalPages.Visible = True
                lblPageText1.Visible = True
                lblPageText2.Visible = True
                lblmdynamicChanges.Text = "Most frequently used item"
                chkbx_MostFrequent.Checked = True
                lblcdynamicChanges.Visible = False
                lblmdynamicChanges.Visible = False

                ViewState("TotalRows") = rst1.ResultSet.Tables(1).Rows(0)(0)
                ViewState("Page") = rst1.ResultSet.Tables(2).Rows(0)(0)
                If (Convert.ToInt32(ViewState("currentPageNumber")) = 0) Then
                    ViewState("currentPageNumber") = 1
                End If
                rst1.ResultSet.Tables(1).Rows.Clear()
                rst1.ResultSet.Tables(2).Rows.Clear()

                txtSearchGlobally.Text = ""
                setPages()
                Me.CatalogID.Visible = True
                Me.CatalogID.DataSource = rst1.ResultSet.Tables(0)
                Me.CatalogID.DataBind()
                Me.lblerror.Text = ""
                mpIR.Show()

                Dim rst2 As Result = objMRR.GetCatalogSearchItem("-1", Convert.ToInt32(ddlStore.SelectedValue), DateTime.Now.Date)
                HttpContext.Current.Session("Item_Detail") = rst2.ResultSet.Tables(0)
            End If
        End If

    End Sub

    Protected Sub btnSearchItem_Click(sender As Object, e As EventArgs)

        If Not String.IsNullOrWhiteSpace(txtItemSearch.Text) Then

            Dim Qty As Decimal
            Dim TotalValue As Decimal
            Dim Category As Result

            Category = objMRR.GetItemSearchIssueRequest(ddlStore.SelectedValue)
            HttpContext.Current.Session("Items") = Category.ResultSet.Tables(0)
            Session(Me.txtTransactionID.Text & "MRR") = CreateMRRItemDetailTable()
            Dim dt As DataTable = CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable)
            For Each gvr As GridViewRow In gvItemDetail.Rows

                Dim lblSNo As Label = DirectCast(gvr.FindControl("lblSNo"), Label)
                Dim lblItemID As Label = DirectCast(gvr.FindControl("lblItemID"), Label)
                Dim lblItemName As Label = DirectCast(gvr.FindControl("lblItemName"), Label)
                Dim lblDescription As Label = DirectCast(gvr.FindControl("lblDescription"), Label)
                Dim txtItemQuantityEdit As TextBox = DirectCast(gvr.FindControl("txtItemQuantityEdit"), TextBox)
                Dim lblMeasurementType As Label = DirectCast(gvr.FindControl("lblMeasurementType"), Label)
                Dim lblStock As Label = DirectCast(gvr.FindControl("lblStock"), Label)
                Dim lblUnitPrice As TextBox = DirectCast(gvr.FindControl("lblUnitPrice"), TextBox)
                Dim lblStockNonStock As Label = DirectCast(gvr.FindControl("lblStockNonStock"), Label)
                Dim lblSerialized As Label = DirectCast(gvr.FindControl("lblSerialized"), Label)
                Dim lblPerishable As Label = DirectCast(gvr.FindControl("lblPerishable"), Label)

                If Not String.IsNullOrWhiteSpace(lblItemID.Text) Then

                    Dim dr As DataRow = dt.NewRow()

                    If dt.Rows.Count = 0 Then
                        dr("SNO") = 1
                    Else
                        dr("SNO") = CType(dt.Rows(dt.Rows.Count - 1)("SNO"), Integer) + 1
                    End If

                    dr("Item_ID") = lblItemID.Text
                    dr("Item_Name") = lblItemName.Text

                    dr("Quantity") = String.Format("{0:#,##0.##}", txtItemQuantityEdit.Text.Trim())
                    dr("Unit_Price") = String.Format("{0:#,##0.##}", CDbl(lblUnitPrice.Text.Trim()))
                    dr("Description") = lblDescription.Text.Trim()
                    dr("StockQty") = lblStock.Text.ToString().Trim()
                    dr("Measurement_Type") = lblMeasurementType.Text.Trim()
                    dr("StockNonStock") = lblStockNonStock.Text.Trim()
                    dr("Serialized") = lblSerialized.Text.Trim()
                    dr("Perishable") = lblPerishable.Text.Trim()
                    dr("Total_Price") = txtItemQuantityEdit.Text.Trim() * CDbl(lblUnitPrice.Text.Trim())
                    Qty = Qty + String.Format("{0:#,##0.##}", txtItemQuantityEdit.Text.Trim())
                    TotalValue = TotalValue + txtItemQuantityEdit.Text.Trim() * CDbl(lblUnitPrice.Text.Trim())
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                    'ViewState("ITEMID") += String.Concat(",", hdnItemSearch.Value)

                    If (ViewState("ITEMID").ToString().Contains(hdnItemSearch.Value) And hdnItemSearch.Value <> "") Then
                        lblerror.Text = "Item already exists."
                        'ViewState("ITEMID") = Nothing
                        Return
                    Else
                        If (hdnItemSearch.Value <> "") Then
                            Dim rst1 As Result = objMRR.GET_SELECTED_ITEM_LIST(lblPropertyID.Text, IRID, hdnItemSearch.Value, ddlStore.SelectedValue, Date.Now)
                            txtItemSearch.Text = String.Empty
                            hdnItemSearch.Value = String.Empty
                            ViewState("ITEMID") += String.Concat(",", hdnItemSearch.Value)
                            Dim dr1 As DataRow = dt.NewRow()

                            If dt.Rows.Count = 0 Then
                                dr1("SNO") = 1
                            Else
                                dr1("SNO") = CType(dt.Rows(dt.Rows.Count - 1)("SNO"), Integer) + 1
                            End If

                            dr1("Item_ID") = rst1.ResultSet.Tables(0).Rows(0)("Item_ID")
                            dr1("Item_Name") = rst1.ResultSet.Tables(0).Rows(0)("Item_Name")

                            dr1("Quantity") = String.Format("{0:#,##0.##}", rst1.ResultSet.Tables(0).Rows(0)("Quantity"))
                            dr1("Unit_Price") = String.Format("{0:#,##0.##}", rst1.ResultSet.Tables(0).Rows(0)("Unit_Price"))  ''rst1.ResultSet.Tables(0).Rows(0)("Unit_Price")
                            dr1("Description") = rst1.ResultSet.Tables(0).Rows(0)("Description")
                            dr1("StockQty") = rst1.ResultSet.Tables(0).Rows(0)("StockQty")
                            dr1("Measurement_Type") = rst1.ResultSet.Tables(0).Rows(0)("Measurement_Type")
                            dr1("StockNonStock") = rst1.ResultSet.Tables(0).Rows(0)("StockNonStock")
                            dr1("Serialized") = rst1.ResultSet.Tables(0).Rows(0)("Serialized")
                            dr1("Perishable") = rst1.ResultSet.Tables(0).Rows(0)("Perishable")

                            dt.Rows.Add(dr1)

                            Dim dv11 As DataView
                            dv11 = dt.DefaultView
                            dv11.Sort = "SNO" + " " + "DESC"
                            dt = dv11.ToTable

                            dt.AcceptChanges()
                        End If
                        ViewState("ITEMID") += String.Concat(",", hdnItemSearch.Value)
                    End If

                Else

                    Dim rst1 As Result = objMRR.GET_SELECTED_ITEM_LIST(lblPropertyID.Text, IRID, hdnItemSearch.Value, ddlStore.SelectedValue, Date.Now)

                    'ViewState("ITEMID") += String.Concat(",", hdnItemSearch.Value)
                    Dim dr As DataRow = dt.NewRow()

                    If dt.Rows.Count = 0 Then
                        dr("SNO") = 1
                    Else
                        dr("SNO") = CType(dt.Rows(dt.Rows.Count - 1)("SNO"), Integer) + 1
                    End If

                    dr("Item_ID") = rst1.ResultSet.Tables(0).Rows(0)("Item_ID")
                    dr("Item_Name") = rst1.ResultSet.Tables(0).Rows(0)("Item_Name")

                    dr("Quantity") = String.Format("{0:#,##0.##}", rst1.ResultSet.Tables(0).Rows(0)("Quantity"))
                    dr("Unit_Price") = String.Format("{0:#,##0.##}", rst1.ResultSet.Tables(0).Rows(0)("Unit_Price"))
                    dr("Description") = rst1.ResultSet.Tables(0).Rows(0)("Description")
                    dr("StockQty") = rst1.ResultSet.Tables(0).Rows(0)("StockQty")
                    dr("Measurement_Type") = rst1.ResultSet.Tables(0).Rows(0)("Measurement_Type")
                    dr("StockNonStock") = rst1.ResultSet.Tables(0).Rows(0)("StockNonStock")
                    dr("Serialized") = rst1.ResultSet.Tables(0).Rows(0)("Serialized")
                    dr("Perishable") = rst1.ResultSet.Tables(0).Rows(0)("Perishable")

                    dt.Rows.Add(dr)
                    dt.AcceptChanges()
                    ViewState("ITEMID") += String.Concat(",", hdnItemSearch.Value)
                    txtItemSearch.Text = String.Empty
                    hdnItemSearch.Value = String.Empty

                End If
            Next
            llblToal.Text = Qty
            bltotalprice.Text = TotalValue
            fillGVMRRItem(dt)

        End If

    End Sub

    Protected Sub AddnClose_Click(sender As Object, e As EventArgs)
        Dim Qty As Decimal
        Dim TotalValue As Decimal
        If txtItemsID.Text.Trim = String.Empty Or txtItemsID.Text.Trim = "" Then
            lblerror2.Text = "Please select an item / article to continue."
            mpIR.Show()
        Else
            Session(Me.txtTransactionID.Text & "MRR") = CreateMRRItemDetailTable()
            Dim dt As DataTable = CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable)
            ViewState("ITEMID") = txtItemsID.Text
            Dim rst1 As Result = objMRR.GET_SELECTED_ITEM_LIST(lblPropertyID.Text, IRID, ViewState("ITEMID"), ddlStore.SelectedValue, DateTime.Now.Date)

            For Each gvr As GridViewRow In gvItemDetail.Rows

                Dim lblSNo As Label = DirectCast(gvr.FindControl("lblSNo"), Label)
                Dim lblItemID As Label = DirectCast(gvr.FindControl("lblItemID"), Label)
                Dim lblItemName As Label = DirectCast(gvr.FindControl("lblItemName"), Label)
                Dim lblDescription As Label = DirectCast(gvr.FindControl("lblDescription"), Label)
                Dim txtItemQuantityEdit As TextBox = DirectCast(gvr.FindControl("txtItemQuantityEdit"), TextBox)
                Dim lblMeasurementType As Label = DirectCast(gvr.FindControl("lblMeasurementType"), Label)
                Dim lblStock As Label = DirectCast(gvr.FindControl("lblStock"), Label)
                Dim lblUnitPrice As TextBox = DirectCast(gvr.FindControl("lblUnitPrice"), TextBox)
                If Not String.IsNullOrWhiteSpace(lblItemID.Text) Then

                    Dim dr As DataRow = dt.NewRow()

                    If dt.Rows.Count = 0 Then
                        dr("SNO") = 1
                    Else
                        dr("SNO") = CType(dt.Rows(dt.Rows.Count - 1)("SNO"), Integer) + 1
                    End If

                    dr("Item_ID") = lblItemID.Text
                    dr("Item_Name") = lblItemName.Text

                    dr("Quantity") = String.Format("{0:#,##0.##}", txtItemQuantityEdit.Text.Trim())
                    dr("Unit_Price") = String.Format("{0:#,##0.##}", CDbl(lblUnitPrice.Text.Trim()))
                    dr("Description") = lblDescription.Text.Trim()
                    dr("StockQty") = lblStock.Text.ToString().Trim()
                    dr("Measurement_Type") = lblMeasurementType.Text.Trim()
                    dr("Total_Price") = txtItemQuantityEdit.Text.Trim() * CDbl(lblUnitPrice.Text.Trim())
                    Qty = Qty + String.Format("{0:#,##0.##}", txtItemQuantityEdit.Text.Trim())
                    TotalValue = TotalValue + txtItemQuantityEdit.Text.Trim() * CDbl(lblUnitPrice.Text.Trim())
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()

                End If
            Next


            For counter As Integer = 1 To rst1.ResultSet.Tables(0).Rows.Count

                Dim lblSNo As String = rst1.ResultSet.Tables(0).Rows(counter - 1)("SNO").ToString 'DirectCast(gvr.Table.Rows.FindControl("lblSNo"), Label)
                Dim lblItemID As String = rst1.ResultSet.Tables(0).Rows(counter - 1)("Item_ID").ToString 'DirectCast(gvr.FindControl("lblItemID"), Label)
                Dim lblItemName As String = rst1.ResultSet.Tables(0).Rows(counter - 1)("Item_Name").ToString 'DirectCast(gvr.FindControl("lblItemName"), Label)
                Dim lblDescription As String = rst1.ResultSet.Tables(0).Rows(counter - 1)("Description").ToString 'DirectCast(gvr.FindControl("lblDescription"), Label)
                Dim txtItemQuantityEdit As String = rst1.ResultSet.Tables(0).Rows(counter - 1)("Quantity").ToString ''DirectCast(gvr.FindControl("txtItemQuantityEdit"), TextBox)
                Dim lblMeasurementType As String = rst1.ResultSet.Tables(0).Rows(counter - 1)("Measurement_type").ToString ''DirectCast(gvr.FindControl("lblMeasurementType"), Label)
                Dim lblStock As String = rst1.ResultSet.Tables(0).Rows(counter - 1)("StockQty").ToString ''DirectCast(gvr.FindControl("lblStock"), Label)
                Dim lblUnitPrice As String = rst1.ResultSet.Tables(0).Rows(counter - 1)("Unit_Price").ToString ''DirectCast(gvr.FindControl("lblUnitPrice"), Label)
                If Not String.IsNullOrWhiteSpace(lblItemID) Then

                    Dim dr As DataRow = dt.NewRow()

                    If dt.Rows.Count = 0 Then
                        dr("SNO") = 1
                    Else
                        dr("SNO") = CType(dt.Rows(dt.Rows.Count - 1)("SNO"), Integer) + 1
                    End If


                    dr("SNO") = lblSNo
                    dr("Item_ID") = lblItemID
                    dr("Item_Name") = lblItemName

                    dr("Quantity") = String.Format("{0:#,##0.##}", txtItemQuantityEdit.Trim())
                    dr("Unit_Price") = String.Format("{0:#,##0.##}", CDbl(lblUnitPrice))
                    dr("Description") = lblDescription
                    dr("StockQty") = lblStock
                    dr("Measurement_Type") = lblMeasurementType
                    dr("Total_Price") = txtItemQuantityEdit * CDbl(lblUnitPrice)
                    Qty = Qty + String.Format("{0:#,##0.##}", txtItemQuantityEdit)
                    TotalValue = TotalValue + txtItemQuantityEdit * CDbl(lblUnitPrice)
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()

                End If
            Next counter

            llblToal.Text = Qty
            bltotalprice.Text = TotalValue

            Session(Me.txtTransactionID.Text & "MRR") = dt
            fillGVMRRItem(dt)
            For Each gvr As GridViewRow In gvItemDetail.Rows
                Dim txtItemQuantityEdit As TextBox = DirectCast(gvr.FindControl("txtItemQuantityEdit"), TextBox)
                txtItemQuantityEdit.Enabled = True
            Next
        End If
    End Sub

    Protected Sub BtnSearch_Click(sender As Object, e As EventArgs)
        lblmdynamicChanges.Visible = False
        lblcdynamicChanges.Visible = False
        chkbx_MostFrequent.Checked = False
        If txtSearchGlobally.Text = "" Then
            hdnItemID.Value = "-1"
        End If
        lblerror2.Text = String.Empty
        Dim rst1 As Result = objMRR.GetCatalogSearchItem(hdnItemID.Value, ddlStore.SelectedValue, DateTime.Now.Date)
        CatalogID.DataSource = rst1.ResultSet.Tables(0)
        CatalogID.DataBind()
        mpIR.Show()
    End Sub

    Protected Sub chkbx_MostFrequent_CheckedChanged(sender As Object, e As EventArgs)

        If chkbx_MostFrequent.Checked = True Then
            lblmdynamicChanges.Visible = True
            lblmdynamicChanges.Text = "Most frequently used item"
            lblcdynamicChanges.Visible = False
            lblcdynamicChanges.Text = String.Empty
            'secondndlevelID = SecondLevelCategory.SelectedValue
            Dim Res As Result = objMRR.GetCategory(ddlStore.SelectedValue)
            ListCategorynItem.DataSource = Res.ResultSet.Tables(0)
            ListCategorynItem.DataBind()
            '    txtItemsID.Text = Nothing
            'lblsecondlevel_A.Text = Res.ResultSet.Tables(0).Rows(0)(3)
            'Cancel.Visible = False
            Dim rst1 As Result = objMRR.GetMostFrequentItemsIssueRequest(txtItemsID.Text, MRRFormID, Convert.ToInt32(ViewState("startRowIndex")), ddlStore.SelectedValue, DateTime.Now.Date)

            If rst1.IsSuccessful Then

                btnFirst.Visible = True
                btnPrevious.Visible = True
                btnNext.Visible = True
                btnLast.Visible = True
                lblCurrentPage.Visible = True
                lbltotalPages.Visible = True
                lblPageText1.Visible = True
                lblPageText2.Visible = True
                'lblmdynamicChanges.Text = "Most frequently used item"
                chkbx_MostFrequent.Checked = True
                lblcdynamicChanges.Visible = False
                lblmdynamicChanges.Visible = False
                'If (rst1.ResultSet.Tables(0).Rows.Count > 0) Then
                '    lblsecondlevel_A.Text = rst1.ResultSet.Tables(0).Rows(0)(7)
                'End If

                txtSearchGlobally.Text = ""

                ViewState("TotalRows") = rst1.ResultSet.Tables(1).Rows(0)(0)
                rst1.ResultSet.Tables(1).Rows.Clear()
                ViewState("Page") = rst1.ResultSet.Tables(2).Rows(0)(0)
                rst1.ResultSet.Tables(2).Rows.Clear()
                If (Convert.ToInt32(ViewState("currentPageNumber")) = 0) Then
                    ViewState("currentPageNumber") = 1
                End If

                setPages()
                Me.CatalogID.Visible = True
                Me.CatalogID.DataSource = rst1.ResultSet.Tables(0)
                Me.CatalogID.DataBind()
                Me.lblerror.Text = ""
                mpIR.Show()

                Dim rst2 As Result = objMRR.GetCatalogSearchItem(hdnItemID.Value, ddlStore.SelectedValue, DateTime.Now.Date)
                HttpContext.Current.Session("Item_Detail") = rst2.ResultSet.Tables(0)
            End If
        Else
            Me.CatalogID.DataSource = Nothing
            Me.CatalogID.DataBind()
            mpIR.Show()
        End If

    End Sub

    Protected Sub Category_btn_Click1(sender As Object, e As EventArgs)

        ViewState("startRowIndex") = 0
        ViewState("currentPageNumber") = 0
        lblerror2.Text = String.Empty
        Dim CategoryID As Integer = IIf(ClientTxt.Text = "", 0, ClientTxt.Text)
        Dim rst1 As Result = objMRR.GETITEMBYCATEGORY(CategoryID, txtItemsID.Text.Trim, MRRFormID, ViewState("startRowIndex"), ddlStore.SelectedValue, DateTime.Now.Date)
        CatalogID.Visible = True
        CatalogID.DataSource = rst1.ResultSet.Tables(0)
        CatalogID.DataBind()
        If (rst1.ResultSet.Tables(1).Rows.Count > 0) Then
            btnFirst.Visible = True
            btnPrevious.Visible = True
            btnNext.Visible = True
            btnLast.Visible = True
            lblCurrentPage.Visible = True
            lbltotalPages.Visible = True
            lblPageText1.Visible = True
            lblPageText2.Visible = True
            lblcdynamicChanges.Text = rst1.ResultSet.Tables(3).Rows(0)(0)
            lblcdynamicChanges.Visible = True
            lblmdynamicChanges.Visible = False
            chkbx_MostFrequent.Checked = False

            ViewState("TotalRows") = rst1.ResultSet.Tables(1).Rows(0)(0)
            rst1.ResultSet.Tables(1).Rows.Clear()
            ViewState("Page") = rst1.ResultSet.Tables(2).Rows(0)(0)
            rst1.ResultSet.Tables(2).Rows.Clear()
            If (Convert.ToInt32(ViewState("currentPageNumber")) = 0) Then
                ViewState("currentPageNumber") = 1
            End If

            setPages()

        End If

        mpIR.Show()

    End Sub

    Protected Sub ChangePage(ByVal sender As Object, ByVal e As CommandEventArgs)
        Select Case (e.CommandName)
            Case "First"
                ViewState("currentPageNumber") = 1
                ViewState("startRowIndex") = 0
            Case "Previous"
                ViewState("currentPageNumber") = (Int32.Parse(lblCurrentPage.Text) - 1)
                ViewState("startRowIndex") = (Convert.ToInt32(ViewState("startRowIndex")) - Convert.ToInt32(ViewState("Page")))
            Case "Next"
                ViewState("currentPageNumber") = (Int32.Parse(lblCurrentPage.Text) + 1)
                ViewState("startRowIndex") = (Convert.ToInt32(ViewState("startRowIndex")) + Convert.ToInt32(ViewState("Page")))
            Case "Last"
                ViewState("startRowIndex") = (Convert.ToInt32(ViewState("Page")) _
                            * (Int32.Parse(lbltotalPages.Text) - 1))
                ViewState("currentPageNumber") = lbltotalPages.Text
        End Select

        If chkbx_MostFrequent.Checked = True Then
            'Dim secondndlevelID As Integer = SecondLevelCategory.SelectedValue

            Dim rst1 As Result = objMRR.GetMostFrequentItemsIssueRequest(txtItemsID.Text, MRRFormID, Convert.ToInt32(ViewState("startRowIndex")), ddlStore.SelectedValue, DateTime.Now.Date)
            CatalogID.DataSource = rst1.ResultSet.Tables(0)
            CatalogID.DataBind()

            ViewState("TotalRows") = rst1.ResultSet.Tables(1).Rows(0)(0)
            rst1.ResultSet.Tables(1).Rows.Clear()
            ViewState("Page") = rst1.ResultSet.Tables(2).Rows(0)(0)
            rst1.ResultSet.Tables(2).Rows.Clear()
            If (Convert.ToInt32(ViewState("currentPageNumber")) = 0) Then
                ViewState("currentPageNumber") = 1
            End If
        Else
            Dim CategoryID As Integer = IIf(ClientTxt.Text = "", 0, ClientTxt.Text)
            Dim rst1 As Result = objMRR.GETITEMBYCATEGORY(CategoryID, txtItemsID.Text.Trim, MRRFormID, ViewState("startRowIndex"), ddlStore.SelectedValue, DateTime.Now.Date)
            CatalogID.DataSource = rst1.ResultSet.Tables(0)
            CatalogID.DataBind()
            ViewState("TotalRows") = rst1.ResultSet.Tables(1).Rows(0)(0)
            rst1.ResultSet.Tables(1).Rows.Clear()
            ViewState("Page") = rst1.ResultSet.Tables(2).Rows(0)(0)
            rst1.ResultSet.Tables(2).Rows.Clear()
            If (Convert.ToInt32(ViewState("currentPageNumber")) = 0) Then
                ViewState("currentPageNumber") = 1
            End If
        End If

        setPages()
        mpIR.Show()
    End Sub

    Protected Sub btnPRTemplateClone_Click(sender As Object, e As EventArgs)
        Page.Validate("Save")
        If (Page.IsValid = True) Then
            hdnItemID.Value = String.Empty
            txtPRItemSearch.Text = Nothing
            txtPRItemSearch.Text = String.Empty
            Dim rst2 As Result = objMRR.GetItemByPRClone(lblPropertyID.Text, lblDepartmentID.Text, ddlStore.SelectedValue)
            HttpContext.Current.Session("Item_Category_Detail") = rst2.ResultSet.Tables(0)

            PanelPRClone.Visible = True
            Dim rst1 As Result = objMRR.GetSearchItemPRClone(ddlStore.SelectedValue, lblPropertyID.Text, hdnRequired.Value, ddlRFTypeID.SelectedValue, txtPRItemSearch.Text.Trim, hdnItemID.Value)

            gvPrClone.DataSource = rst1.ResultSet.Tables(0)
            gvPrClone.DataBind()

            mpClone.Show()

        End If
    End Sub

    Protected Sub btnPrCloneSearch_Click(sender As Object, e As EventArgs) Handles btnPrCloneSearch.Click

        PanelPRClone.Visible = True
        Dim rst1 As Result = objMRR.GetSearchItemPRClone(ddlStore.SelectedValue, lblPropertyID.Text, hdnRequired.Value, ddlRFTypeID.SelectedValue, txtPRItemSearch.Text.Trim, hdnItemID.Value)
        gvPrClone.DataSource = rst1.ResultSet.Tables(0)
        gvPrClone.DataBind()
        mpClone.Show()

    End Sub

    Protected Sub btnClone_Click(sender As Object, e As EventArgs)
        If txthdnIRID.Text = "" Or txthdnIRID.Text = Nothing Then
            lblErrorClone.Text = "Select any IR to Clone."
            mpClone.Show()
        Else
            Dim rst As Result
            rst = objMRR.PRCloneByPRID(Convert.ToInt32(txthdnIRID.Text.Trim))

            If rst.ResultSet.Tables(0).Rows(0)("Required_For_Type") = "E" Then
                Session("EmployeeORDepart") = "E"
                hdnRequired.Value = rst.ResultSet.Tables(0).Rows(0)("Required_For_ID")
                txtRequiredID.Text = rst.ResultSet.Tables(0).Rows(0)("Required_For_Name")
            ElseIf rst.ResultSet.Tables(0).Rows(0)("Required_For_Type") = "D" Then
                Session("EmployeeORDepart") = "D"
                hdnRequired.Value = rst.ResultSet.Tables(0).Rows(0)("Required_For_ID")
                txtRequiredID.Text = rst.ResultSet.Tables(0).Rows(0)("Required_For_Name")
            End If

            ddlMealPeriod.SelectedValue = rst.ResultSet.Tables(0).Rows(0)("Meal_Period_ID")
            ddlMealType.SelectedValue = rst.ResultSet.Tables(0).Rows(0)("Meal_Type_ID")
            txtRemarks.Text = rst.ResultSet.Tables(0).Rows(0)("Comments")

            ViewState("ITEMID") = String.Empty
            Dim Category As Result
            Category = objMRR.GetItemSearchIssueRequest(ddlStore.SelectedValue)
            HttpContext.Current.Session("Items") = Category.ResultSet.Tables(0)

            Dim dt As DataTable = rst.ResultSet.Tables(1)
            'gvItemDetail.DataSource = rst.ResultSet.Tables(1)
            'gvItemDetail.DataBind()

            'For Each gvrItemID As GridViewRow In gvItemDetail.Rows

            '    Dim lblItemId As Label = DirectCast(gvrItemID.FindControl("lblItemId"), Label)
            '    ViewState("ITEMID") += String.Concat(",", lblItemId.Text)
            'Next

            For Each DataRow As DataRow In dt.Rows

                Dim IID As String = DataRow("Item_ID")
                ViewState("ITEMID") += String.Concat(",", IID)
            Next

            Dim rst1 As Result = objMRR.GET_SELECTED_ITEM_LIST(lblPropertyID.Text, IRID, ViewState("ITEMID"), ddlStore.SelectedValue, DateTime.Now)
            Session(Me.txtTransactionID.Text & "MRR") = rst1.ResultSet.Tables(0)
            fillGVMRRItem(Session(Me.txtTransactionID.Text & "MRR"))

            mpClone.Hide()
            txthdnIRID.Text = ""

            For Each gvr As GridViewRow In gvItemDetail.Rows
                Dim txtItemQuantityEdit As TextBox = DirectCast(gvr.FindControl("txtItemQuantityEdit"), TextBox)
                txtItemQuantityEdit.Enabled = True
            Next

        End If
    End Sub

    Protected Sub rbdIRIds_CheckedChanged(sender As Object, e As EventArgs)
        Dim selectButton As RadioButton = CType(sender, RadioButton)
        Dim row As GridViewRow = CType(selectButton.Parent.Parent, GridViewRow)
        Dim a As Integer = row.RowIndex
        For Each rw As GridViewRow In gvPrClone.Rows
            If selectButton.Checked Then
                If (rw.RowIndex <> a) Then
                    Dim rd As RadioButton = CType(rw.FindControl("rbdIRIds"), RadioButton)
                    rd.Checked = False
                End If

            End If

        Next
        mpClone.Show()
    End Sub

#End Region

#Region "EnableNDisableApproval"

    Private Sub EnableNDisableApproval_1()
        Me.ddlCheckedBy.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtCheckedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        ''Change by Owais 09-01-2019
        Me.ddlCheckedBy.Visible = True
        Me.ddlCheckedBy.Enabled = False
        Me.txtCheckedDate.Visible = True
        Me.lblApprovedBy1.Visible = True
        'ddlRFTypeID.Enabled = True
        txtRequiredID.Enabled = True
        Me.ddlMealPeriod.Enabled = True
        Me.ddlMealType.Enabled = True
        gvItemDetail.Columns(0).Visible = True
        gvItemDetail.ShowFooter = True
        gvItemDetail.Enabled = True
        gvItemDetail.DataBind()

        If ViewState("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True

            'Popup'
            btnPRTemplateClone.Visible = False
            lblPerishable.Visible = True
            chkbx_IsPerishable.Visible = True
            'btnClone.Visible = False
            AddItems.Visible = True
            txtItemSearch.Visible = True
            btnSearchItem.Visible = True
            'Panl1.Visible = False
            PanelPRClone.Visible = False
            btnPRTemplateClone.Visible = False
            lblAddItem.Visible = True

            Dim Category As Result
            Category = objMRR.GetItemSearchIssueRequest(ddlStore.SelectedValue)
            HttpContext.Current.Session("Items") = Category.ResultSet.Tables(0)

            For Each gvr As GridViewRow In gvItemDetail.Rows
                Dim txtItemQuantityEdit As TextBox = DirectCast(gvr.FindControl("txtItemQuantityEdit"), TextBox)
                txtItemQuantityEdit.Enabled = True
                Dim lblItemID As Label = DirectCast(gvr.FindControl("lblItemID"), Label)
                ViewState("ITEMID") += String.Concat(",", lblItemID.Text)
            Next

        End If
        ''End change by Owais 09-01-2019
        Me.ApprovalSequence_1.Text = 1
    End Sub
    Private Sub EnableNDisableApproval_2()

        Me.ddlCheckedBy.Enabled = False
        Me.ddlCheckedBy.Visible = True
        Me.txtCheckedDate.Enabled = False
        Me.txtCheckedDate.Visible = True
        Me.lblApprovedBy1.Visible = True
        Me.ddlMealPeriod.Enabled = False
        Me.ddlMealType.Enabled = False

        If ViewState("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            ''Change by Owais 09-01-2019
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True

            Panl1.Visible = False
            PanelPRClone.Visible = False
            'Me.ddlApprovedBy.Visible = False
            'Me.txtApprovedDate.Visible = False
            'Me.lblApprovedBy2.Visible = False
        Else
            btnApproved.Visible = False
            btnDisApproved.Visible = False
            btnSentBack.Visible = False
        End If
        Me.ddlApprovedBy.Visible = True
        Me.txtApprovedDate.Visible = True
        Me.lblApprovedBy2.Visible = True
        Me.ddlApprovedBy.Enabled = False
        Me.txtApprovedDate.Enabled = False
        Me.ddlApprovedBy.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApprovedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ApprovalSequence_1.Text = 2
        ''End change by Owais 09-01-2019
    End Sub
    Private Sub EnableNDisableApproval_3()

        Me.ddlCheckedBy.Enabled = False
        Me.ddlCheckedBy.Visible = True
        Me.txtCheckedDate.Enabled = False
        Me.txtCheckedDate.Visible = True
        Me.lblApprovedBy1.Visible = True
        Me.ddlApprovedBy.Visible = True
        Me.txtApprovedDate.Visible = True
        Me.lblApprovedBy2.Visible = True
        Me.ddlMealType.Enabled = False
        Me.ddlMealPeriod.Enabled = False

        If ViewState("SentTo") = User.Identity.Name Then
            ''Change by Owais 09-01-2019
            If _IsLastApproval Then
                btnApproved.Visible = False
                btnDisApproved.Visible = False
                btnSentBack.Visible = False
                btnSave.Visible = True
                lblStore.Visible = True
                chkClosed.Visible = True
            Else
                btnApproved.Visible = True
                btnDisApproved.Visible = True
                btnSentBack.Visible = True
                btnSave.Visible = False
                lblStore.Visible = False
                chkClosed.Visible = False
            End If
            Panl1.Visible = False
            PanelPRClone.Visible = False
        End If
        Me.ddlApprovedBy3.Visible = True
        Me.txtApprovedDate3.Visible = True
        Me.lblApprovedBy3.Visible = True
        Me.ddlApprovedBy3.Enabled = False
        Me.txtApprovedDate3.Enabled = False
        Me.ddlApprovedBy3.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApprovedDate3.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.gvItemDetail.ShowFooter = False
        Me.gvItemDetail.DataBind()
        Me.ApprovalSequence_1.Text = 3
        ''End change by Owais 09-01-2019
    End Sub
    Private Sub EnableNDisableApproval_4(ValidateGenerateButton As Result)

        Me.ddlCheckedBy.Enabled = False
        Me.ddlCheckedBy.Visible = True
        Me.txtCheckedDate.Enabled = False
        Me.txtCheckedDate.Visible = True
        Me.lblApprovedBy1.Visible = True
        Me.ddlApprovedBy.Visible = True
        Me.ddlMealPeriod.Enabled = False
        Me.ddlMealType.Enabled = False
        Me.txtApprovedDate.Visible = True
        Me.lblApprovedBy2.Visible = True

        lblAddItem.Visible = False
        lblPerishable.Visible = False
        chkbx_IsPerishable.Visible = False
        btnClone.Visible = False
        AddItems.Visible = False
        txtItemSearch.Visible = False
        btnSearchItem.Visible = False
        Panl1.Visible = False
        PanelPRClone.Visible = False
        btnPRTemplateClone.Visible = False
        lblStore.Visible = True
        chkClosed.Visible = True
        'btnCreateIN.Visible = False
        btnSave.Visible = False
        btnApproved.Visible = False
        btnDisApproved.Visible = False
        btnSentBack.Visible = False
        Me.ddlApprovedBy3.Visible = True
        Me.txtApprovedDate3.Visible = True
        Me.lblApprovedBy3.Visible = True
        Me.ddlApprovedBy3.Enabled = False
        Me.txtApprovedDate3.Enabled = False
        Me.gvItemDetail.ShowFooter = False
        Me.gvItemDetail.DataBind()

        If ValidateGenerateButton.ResultSet.Tables(3).Rows.Count = 0 And ValidateGenerateButton.ResultSet.Tables(1).Rows.Count = 1 And ValidateGenerateButton.ResultSet.Tables(4).Rows.Count = 0 And _IsLastApproval = True Then

            Dim rst1 As Result = objMRR.MONTHCHECKBYUSERDETAIL((DateTime.Now()), lblPropertyID.Text.Trim())

            If rst1.ResultSet.Tables(0).Rows.Count > 0 And rst1.ResultSet.Tables(1).Rows.Count > 0 And Convert.ToInt32(rst1.ResultSet.Tables(1).Rows(0)("StatusCheck")) <> 1 Then
                btnGenerateIssueNote.Visible = False
            Else
                btnGenerateIssueNote.Visible = True
            End If

        End If
    End Sub

#End Region

#Region "Web Methods"

    <WebMethod()>
    <Script.Services.ScriptMethod()>
    Public Shared Function GetEmplyeeORDepartmentList(
  ByVal prefixText As String,
  ByVal count As Integer) As String()
        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim requesttype = HttpContext.Current.Session("EmployeeORDepart")
        Dim suggestions As List(Of String) = New List(Of String)()

        If Not String.IsNullOrEmpty(requesttype) Then
            If requesttype.ToString() = "E" Then
                dt = CType(HttpContext.Current.Session("RequiredEmployees"), DataTable)
            ElseIf requesttype.ToString() = "D" And requesttype IsNot Nothing Then
                dt = CType(HttpContext.Current.Session("RequiredDepartments"), DataTable)
            ElseIf requesttype.ToString() = "S" And requesttype IsNot Nothing Then
                dt = CType(HttpContext.Current.Session("RequiredSuppliers"), DataTable)
            ElseIf requesttype.ToString() = "B" And requesttype IsNot Nothing Then
                dt = CType(HttpContext.Current.Session("RequiredProperty"), DataTable)
            End If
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

    <WebMethod()>
    <Script.Services.ScriptMethod()>
    Public Shared Function GetItemList(
    ByVal prefixText As String,
    ByVal count As Integer) As String()

        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        Dim storeid As Long = HttpContext.Current.Session("StoreID")
        Dim objMRR As New MRR_Detail()
        dt = HttpContext.Current.Session("ItemList")

        If Not dt Is Nothing Or dt.Rows.Count = 0 Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = "Item_Name like  '%" & prefixText & "%' OR Item_ID Like '%" & prefixText & "%'"
            dv.Sort = "Item_Name Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Item"), dvr.Item("Item_ID")))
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
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Item_ID").ToString + " | " + dvr("Item_Name").ToString, dvr("Item_ID").ToString()))
                    index = (index + 1)
                End If

            Next
        End If

        Return suggestions.ToArray

    End Function

    <WebMethod()>
    <Script.Services.ScriptMethod()>
    Public Shared Function GetEmployeeList(
    ByVal prefixText As String,
    ByVal count As Integer) As String()
        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("EmployeeList")

        'If dt Is Nothing Then
        '    Dim _obj As New AdministrativeMaterialRequestBusinessObject
        '    dt = _obj.GetStartUpData.ResultSet.Tables(0)
        '    HttpContext.Current.Session("EmployeeList") = dt
        'End If

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView
            'dv.RowFilter = "Name like  '%" & prefixText & "%'"
            dv.RowFilter = "EMP_Name like  '%" & prefixText & "%' OR USER_ID Like '%" & prefixText & "%'"

            'dv.RowFilter = "Item_ID '" & prefixText & "%'"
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

    <System.Web.Script.Services.ScriptMethod>
    <System.Web.Services.WebMethod>
    Public Shared Function GetTransactionByItemName(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable
        dt = Nothing

        Dim dv As DataView
        dv = Nothing
        Dim suggestions As List(Of String) = New List(Of String)

        dt = CType(HttpContext.Current.Session("Item_Detail"), DataTable)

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
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Item_ID").ToString + " | " + dvr("Item_Name").ToString, dvr("Item_ID").ToString()))
                    index = (index + 1)
                End If

            Next
        End If

        Return suggestions.ToArray

    End Function

    <System.Web.Script.Services.ScriptMethod>
    <System.Web.Services.WebMethod>
    Public Shared Function GetItemsByCategoryId(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable
        dt = Nothing

        Dim dv As DataView
        dv = Nothing
        Dim suggestions As List(Of String) = New List(Of String)

        dt = CType(HttpContext.Current.Session("Item_Category_Detail"), DataTable)

        If (Not (dt) Is Nothing) Then

            dv = dt.Copy().DefaultView
            dv.RowFilter = "Item_Name LIKE '%" + prefixText + "%' "
            dv.Sort = "Item_Name ASC"

            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim index As Integer = 0

            For Each dvr As DataRowView In dv

                If (index <= count) Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Item_ID").ToString + " | " + dvr("Item_Name").ToString, dvr("Item_ID").ToString()))
                    index = (index + 1)
                End If

            Next
        End If

        Return suggestions.ToArray

    End Function

#End Region

End Class