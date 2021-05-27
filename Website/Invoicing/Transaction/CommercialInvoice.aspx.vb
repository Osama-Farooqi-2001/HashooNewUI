Imports Modules.Common
Imports Invoicing.InvoicingBOL
Imports Security.SecurityBOL
Imports System.Data
Imports System.Data.SqlClient
Imports System.Net.Mail
Imports System.Net.Mail.MailMessage
Imports System.Web.Services
Imports Security.SecurityDAL

Partial Class CommercialInvoice
    Inherits System.Web.UI.Page

#Region "Declarations"
    Private CommercialInvoiceFormID As Integer = 137
    Private CommercialInvoiceBO As CommercialInvoiceBusinessObject
    Private _cls As clsSetup
#End Region

#Region "Procedure"

    Private Sub SetControlsEnableStatus(ByVal status As Boolean)

        Me.txtTransactionID.ReadOnly = True
        Me.txtTransactionDate.ReadOnly = True
        Me.imgTransactionDate.Visible = status
        ceTransactionDate.Enabled = status
        Me.ddlCustomer.Enabled = status
        Me.ddlCurrency.Enabled = status
        Me.ddlStatus.Enabled = False
        Me.txtComment.ReadOnly = Not status
        Me.btnLoadItems.Enabled = status
        Me.btnCalculateTotalAmount.Enabled = status
        Me.txtPaymentDueDuration.ReadOnly = Not status

        Me.txtContactNo.ReadOnly = True
        Me.txtContactPerson.ReadOnly = True
        Me.txtAddress.ReadOnly = True

        ''Me.txtAdvanceAmount.ReadOnly = Not status

        Me.gvCommercialInvoiceSourceDetail.Columns(0).Visible = status
        Me.gvCommercialInvoiceSourceDetail.ShowFooter = status

        Me.gvCommercialInvoiceItemDetail.Columns(0).Visible = status
        Me.gvCommercialInvoiceItemDetail.ShowFooter = status
        Me.gvCommercialInvoiceItemDetail.Enabled = status

        Me.btnLoadItems.Enabled = status
        Me.btnCalculateTotalAmount.Enabled = status
        Me.btnDeleteCommercialInvoiceItemDetail.Enabled = status

    End Sub

    Private Sub SetSignatoriesEnableStatus(ByVal status As Boolean)

        Me.ddlPreparedBy.Enabled = status
        'Me.txtPreparedComment.ReadOnly = Not status
        Me.txtPreparedDate.ReadOnly = True

        Me.ddlModifiedBy.Enabled = status
        Me.txtModifiedDate.ReadOnly = True

        'Me.ddlStatusChangedBy.Enabled = status
        ''Me.txtStatusChangedDate.ReadOnly = True

        Me.ddlApproved1By.Enabled = status
        Me.txtApproved1Date.ReadOnly = True
        'Me.txtApproved1Comment.ReadOnly = Not status
        Me.chkApproved1.Enabled = status

        Me.ddlApproved2By.Enabled = status
        Me.txtApproved2Date.ReadOnly = True
        'Me.txtApproved2Comment.ReadOnly = Not status
        Me.chkApproved2.Enabled = status

        'Me.ddlReceivedBy.Enabled = status
        'Me.txtReceivedDate.ReadOnly = True
        ''Me.txtApproved2Comment.ReadOnly = Not status
        'Me.chkReceived.Enabled = status

        Me.txtReceivedByCustomer.ReadOnly = True
        Me.txtReceivedDateCustomer.ReadOnly = True

    End Sub

    Private Sub SetMasterValidatorsEnableStatus(ByVal status As Boolean)

        Me.rfvTransactionID.Enabled = status
        Me.rfvTransactionDate.Enabled = status
        Me.revTransactionDate.Enabled = status
        Me.rfvStatus.Enabled = status
        Me.rfvCurrency.Enabled = status
        Me.revReceivedDateCustomer.Enabled = status

        Me.rfvPreparedBy.Enabled = status
        Me.rfvPreparedDate.Enabled = status
        Me.rfvCustomer.Enabled = status
        ''Me.rfvSendTo.Enabled = status

    End Sub

    Public Sub LoadStartupData()
        Dim rst As Result = CommercialInvoiceBO.GetStartUpData()

        If rst.IsSuccessful Then

            Me.ddlStatus.DataSource = rst.ResultSet.Tables(0)
            Me.ddlStatus.DataValueField = "Status_ID"
            Me.ddlStatus.DataTextField = "Status_Name"
            Me.ddlStatus.DataBind()

            HttpContext.Current.Session("EmployeeList") = rst.ResultSet.Tables(1)
            'Me.ddlSendTo.DataSource = rst.ResultSet.Tables(1)
            'Me.ddlSendTo.DataValueField = "User_ID"
            'Me.ddlSendTo.DataTextField = "EMP_Name"
            'Me.ddlSendTo.DataBind()
            'Me.ddlSendTo.SelectedValue = User.Identity.Name
            'Me.lblerror.Text = ""

            Me.ddlCurrency.DataSource = rst.ResultSet.Tables(2)
            Me.ddlCurrency.DataValueField = "Currency_ID"
            Me.ddlCurrency.DataTextField = "Symbol"
            Me.ddlCurrency.DataBind()

            'Session("InvoiceSourceRefTypeTable") = rst.ResultSet.Tables(3)

            Me.ddlCustomer.DataSource = rst.ResultSet.Tables(3)
            Me.ddlCustomer.DataValueField = "CustomerID"
            Me.ddlCustomer.DataTextField = "CustomerName"
            Me.ddlCustomer.DataBind()
            Me.ddlCustomer.Items.Insert(0, New ListItem("-- Select --", ""))

            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return
        End If
    End Sub

    Public Function CreateCommercialInvoiceSourceDetailTable() As DataTable

        Dim dt As New DataTable
        dt.Columns.Add("Commercial_Invoice_Source_Detail_ID")
        'dt.Columns.Add("Invoice_Source_Ref_Type_ID")
        'dt.Columns.Add("Invoice_Source_Ref_Type_Name")
        dt.Columns.Add("Source_Ref_ID")

        Return dt
    End Function

    Public Sub LoadCommercialInvoiceSourceDetail(ByVal dtCommercialInvoiceSourceDetail As DataTable)

        Me.gvCommercialInvoiceSourceDetail.Visible = True

        If dtCommercialInvoiceSourceDetail.Rows.Count = 0 Then
            dtCommercialInvoiceSourceDetail.Rows.Add(dtCommercialInvoiceSourceDetail.NewRow()) '; // add empty row
            Me.gvCommercialInvoiceSourceDetail.DataSource = dtCommercialInvoiceSourceDetail
            Me.gvCommercialInvoiceSourceDetail.DataBind()
            Me.gvCommercialInvoiceSourceDetail.Rows(0).Visible = False
            Me.gvCommercialInvoiceSourceDetail.Rows(0).Controls.Clear()
            Me.gvCommercialInvoiceSourceDetail.Rows(0).Cells.Clear()
        Else
            Me.gvCommercialInvoiceSourceDetail.DataSource = dtCommercialInvoiceSourceDetail
            Me.gvCommercialInvoiceSourceDetail.DataBind()
        End If

        ViewState("CommercialInvoiceSourceDetailID") = dtCommercialInvoiceSourceDetail.Rows(dtCommercialInvoiceSourceDetail.Rows.Count - 1)("Commercial_Invoice_Source_Detail_ID")

        If ViewState("CommercialInvoiceSourceDetailID").ToString() = "" Then
            ViewState("CommercialInvoiceSourceDetailID") = 0
        End If

    End Sub

    Protected Function GetMDYDate(ByVal dt As String) As DateTime
        Dim sp() As String = dt.Split("/")
        Return DateTime.Parse(sp(1) + "/" + sp(0) + "/" + sp(2))
    End Function

    Protected Sub LoadCommercialInvoiceData(ByVal ds As DataSet)

        If ds.Tables(0).Rows.Count > 0 Then
            ViewState("CommercialInvoiceID") = ds.Tables(0).Rows(0)("Commercial_Invoice_ID")
            Me.txtTransactionID.Text = ds.Tables(0).Rows(0)("Transaction_ID")
            Me.txtTransactionDate.Text = Format(ds.Tables(0).Rows(0)("Transaction_Date"), "dd/MM/yyyy")
            Me.ddlCustomer.Items.Insert(0, New ListItem(ds.Tables(0).Rows(0)("Customer_Name"), ds.Tables(0).Rows(0)("Customer_ID")))
            Me.ddlCurrency.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("Currency_ID"), 1, ds.Tables(0).Rows(0)("Currency_ID"))
            Me.ddlStatus.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("Status_ID"), 1, ds.Tables(0).Rows(0)("Status_ID"))
            Me.txtContactNo.Text = ds.Tables(0).Rows(0)("Contact_No")
            Me.txtContactPerson.Text = ds.Tables(0).Rows(0)("Contact_Person")
            Me.txtAddress.Text = ds.Tables(0).Rows(0)("Address")

            Me.txtComment.Text = IIf(IsDBNull(ds.Tables(0).Rows(0)("Comment")), "", ds.Tables(0).Rows(0)("Comment"))
            Me.txtTotalAmount.Text = String.Format("{0:N}", ds.Tables(0).Rows(0)("Total_Amount"))
            
            Me.txtPaymentDueDuration.Text = ds.Tables(0).Rows(0)("Payment_Due_Duration")
            'Me.txtNetAmount.Text = String.Format("{0:N}", CType(Me.txtTotalAmount.Text, Double) - CType(Me.txtAdvanceAmount.Text, Double))

            ViewState("StatusID") = Me.ddlStatus.SelectedValue

            Me.txtReceivedByCustomer.Text = IIf(ds.Tables(0).Rows(0).IsNull("Received_By_Customer"), "", ds.Tables(0).Rows(0)("Received_By_Customer"))
            If Not IsDBNull(ds.Tables(0).Rows(0)("Received_Date_Customer")) And Not ds.Tables(0).Rows(0)("Received_Date_Customer") Is Nothing Then
                Me.txtReceivedDateCustomer.Text = Format(ds.Tables(0).Rows(0)("Received_Date_Customer"), "dd/MM/yyyy")
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Prepared_By_ID")) Then
                Me.ddlPreparedBy.Items.Clear()
                Me.ddlPreparedBy.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Prepared_EMP_Name"), ds.Tables(0).Rows(0)("Prepared_By_ID")))
                Me.txtPreparedDate.Text = Format(ds.Tables(0).Rows(0)("Prepared_Date"), "dd/MM/yyyy hh:mm tt")
                ''Me.txtPreparedComment.Text = IIf(dtMaster.Rows(0).IsNull("Prepared_Comment"), "", dtMaster.Rows(0)("Prepared_Comment")) ''change check all comments 
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Modified_By_ID")) Then
                Me.ddlModifiedBy.Items.Clear()
                Me.ddlModifiedBy.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Modified_Emp_Name"), ds.Tables(0).Rows(0)("Modified_By_ID")))
                Me.txtModifiedDate.Text = Format(ds.Tables(0).Rows(0)("Modified_Date"), "dd/MM/yyyy hh:mm tt")
            End If

            'If Not IsDBNull(ds.Tables(0).Rows(0)("Status_Changed_By_ID")) Then
            '    Me.ddlStatusChangedBy.Items.Clear()
            '    Me.ddlStatusChangedBy.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Status_Changed_Emp_Name"), ds.Tables(0).Rows(0)("Status_Changed_By_ID")))
            '    Me.txtStatusChangedDate.Text = Format(ds.Tables(0).Rows(0)("Status_Changed_Date"), "dd/MM/yyyy hh:mm tt")
            'End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved1_By_ID")) Then
                Me.ddlApproved1By.Items.Clear()
                Me.ddlApproved1By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved1_EMP_Name"), ds.Tables(0).Rows(0)("Approved1_By_ID")))
                Me.txtApproved1Date.Text = Format(ds.Tables(0).Rows(0)("Approved1_Date"), "dd/MM/yyyy hh:mm tt")
                Me.chkApproved1.Checked = True
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved2_By_ID")) Then
                Me.ddlApproved2By.Items.Clear()
                Me.ddlApproved2By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved2_EMP_Name"), ds.Tables(0).Rows(0)("Approved2_By_ID")))
                Me.txtApproved2Date.Text = Format(ds.Tables(0).Rows(0)("Approved2_Date"), "dd/MM/yyyy hh:mm tt")
                Me.chkApproved2.Checked = True
            End If

            'If Not IsDBNull(ds.Tables(0).Rows(0)("Received_By_ID")) Then
            '    Me.ddlReceivedBy.Items.Clear()
            '    Me.ddlReceivedBy.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Received_EMP_Name"), ds.Tables(0).Rows(0)("Received_By_ID")))
            '    Me.txtReceivedDate.Text = Format(ds.Tables(0).Rows(0)("Received_Date"), "dd/MM/yyyy hh:mm tt")
            '    Me.chkReceived.Checked = True
            'End If

            'it's required to show grid footer before grid bind
            If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), CommercialInvoiceFormID, "CanEdit") And Request.QueryString("SentTo") = User.Identity.Name Then
                If Me.ddlApproved1By.Items.Count = 0 Then
                    'if any user has edit right, can edit till final approval
                    Me.gvCommercialInvoiceSourceDetail.ShowFooter = True
                    Me.gvCommercialInvoiceItemDetail.ShowFooter = True

                Else
                    Me.gvCommercialInvoiceSourceDetail.ShowFooter = False
                    Me.gvCommercialInvoiceItemDetail.ShowFooter = False
                End If
            Else
                Me.gvCommercialInvoiceSourceDetail.ShowFooter = False
                Me.gvCommercialInvoiceItemDetail.ShowFooter = False
            End If

            Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceSourceDetailTable") = ds.Tables(1)
            Me.LoadCommercialInvoiceSourceDetail(ds.Tables(1))

            Me.gvCommercialInvoiceItemDetail.DataSource = ds.Tables(2)
            Me.gvCommercialInvoiceItemDetail.DataBind()

            Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail") = ds.Tables(2)

            Me.gvCommercialInvoiceServicesDetail.DataSource = ds.Tables(3)
            Me.gvCommercialInvoiceServicesDetail.DataBind()

            Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceServiceDetail") = ds.Tables(3)

            Me.gvForwardSummary.Visible = True
            Me.gvForwardSummary.DataSource = ds.Tables(4)
            Me.gvForwardSummary.DataBind()

            ''Me.LoadInvoiceDetail()
            'Me.CalculateNetAmount()
            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = "The record couldn't be fetched!"
            Exit Sub
        End If

    End Sub

    Public Sub LoadSignatories()

        If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), CommercialInvoiceFormID, "CanEdit") = True And Request.QueryString("SentTo") = User.Identity.Name Then
            If Me.ddlApproved1By.Items.Count = 0 Then
                'if an user has edit rightsm can edit till this approval
                Me.SetControlsEnableStatus(True)
            Else
                Me.SetControlsEnableStatus(False)
            End If

            Me.ddlModifiedBy.Items.Clear()
            Me.ddlModifiedBy.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
            Me.txtModifiedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
            Me.ddlModifiedBy.Enabled = True
        End If

        If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), CommercialInvoiceFormID, "CanChangeStatus") = True Then
            Me.ddlStatus.Enabled = True
        Else
            Me.ddlStatus.Enabled = False
        End If

        If Me.ddlApproved1By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), CommercialInvoiceFormID, "CanApprove1") Then
            Me.ddlApproved1By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
            Me.txtApproved1Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
            Me.ddlApproved1By.Enabled = True
            Me.chkApproved1.Enabled = True
            '   Me.txtApproved1Comment.ReadOnly = False

        ElseIf Me.ddlApproved2By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), CommercialInvoiceFormID, "CanApprove2") Then
            Me.ddlApproved2By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
            Me.txtApproved2Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
            Me.ddlApproved2By.Enabled = True
            Me.chkApproved2.Enabled = True
            '  Me.txtApproved3Comment.ReadOnly = False

        ElseIf UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), CommercialInvoiceFormID, "CanReceive") Then
            'If Me.ddlReceivedBy.Items.Count = 0 Then
            '    Me.ddlReceivedBy.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
            '    Me.txtReceivedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
            '    Me.ddlReceivedBy.Enabled = True
            '    Me.chkReceived.Enabled = True
            'End If

            Me.txtReceivedByCustomer.ReadOnly = False
            Me.txtReceivedDateCustomer.ReadOnly = False

        Else ' in case of view right
            If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), CommercialInvoiceFormID, "CanEdit") = False Then
                ViewState("isForwardOnly") = 1
            End If
        End If
    End Sub

    Private Sub PopulateBusinessObject(ByVal BusinessObject As CommercialInvoiceBusinessObject)

        CommercialInvoiceBO.TransactionDate = GetMDYDate(Me.txtTransactionDate.Text.Trim)
        CommercialInvoiceBO.CustomerID = Me.ddlCustomer.SelectedValue
        CommercialInvoiceBO.StatusID = Me.ddlStatus.SelectedValue
        CommercialInvoiceBO.CurrencyID = Me.ddlCurrency.SelectedValue
        CommercialInvoiceBO.Comment = Me.txtComment.Text.Trim
        CommercialInvoiceBO.TotalAmount = Me.txtTotalAmount.Text.Trim
        CommercialInvoiceBO.PaymentDueDuration = Me.txtPaymentDueDuration.Text.Trim

        If Request.QueryString("OperationMode") = "Add" Then
            CommercialInvoiceBO.PreparedByID = Me.ddlPreparedBy.SelectedValue
            CommercialInvoiceBO.PreparedComment = "" 'Me.txtPreparedComment.Text
            CommercialInvoiceBO.PreparedDate = GetMDYDate(Me.txtPreparedDate.Text)
        End If

        If Request.QueryString("OperationMode") = "Edit" Then
            CommercialInvoiceBO.CommercialInvoiceID = ViewState("CommercialInvoiceID")
            CommercialInvoiceBO.TransactionID = Me.txtTransactionID.Text.Trim

            If Me.ddlModifiedBy.Items.Count > 0 Then
                CommercialInvoiceBO.ModifiedByID = Me.ddlModifiedBy.SelectedValue
                CommercialInvoiceBO.ModifiedDate = GetMDYDate(Me.txtModifiedDate.Text)
            End If

            If Not ViewState("StatusID") = Me.ddlStatus.SelectedValue Then
                CommercialInvoiceBO.StatusChangedByID = User.Identity.Name
                CommercialInvoiceBO.StatusChangedDate = DateTime.Now

                'ElseIf Me.ddlStatusChangedBy.Items.Count > 0 Then
                '    CommercialInvoiceBO.StatusChangedByID = Me.ddlStatusChangedBy.SelectedValue
                '    CommercialInvoiceBO.StatusChangedDate = GetMDYDate(Me.txtStatusChangedDate.Text)
            End If

            If Me.ddlApproved1By.Items.Count > 0 Then
                CommercialInvoiceBO.Approved1ByID = Me.ddlApproved1By.SelectedValue
                CommercialInvoiceBO.Approved1Date = GetMDYDate(Me.txtApproved1Date.Text)
                CommercialInvoiceBO.Approved1Comment = ""
                CommercialInvoiceBO.IsApproved1Approved = Me.chkApproved1.Checked
            End If

            If Me.ddlApproved2By.Items.Count > 0 Then
                CommercialInvoiceBO.Approved2ByID = Me.ddlApproved2By.SelectedValue
                CommercialInvoiceBO.Approved2Date = GetMDYDate(Me.txtApproved2Date.Text)
                CommercialInvoiceBO.Approved2Comment = ""
                CommercialInvoiceBO.IsApproved2Approved = Me.chkApproved2.Checked
            End If

            'If Me.ddlReceivedBy.Items.Count > 0 Then
            '    CommercialInvoiceBO.ReceivedByID = Me.ddlReceivedBy.SelectedValue
            '    CommercialInvoiceBO.ReceivedDate = GetMDYDate(Me.txtReceivedDate.Text)
            '    CommercialInvoiceBO.ReceivedComment = ""
            '    CommercialInvoiceBO.IsReceivedApproved = Me.chkReceived.Checked
            'End If

            CommercialInvoiceBO.ReceivedByCustomer = Me.txtReceivedByCustomer.Text.Trim
            If Me.txtReceivedDateCustomer.Text.Trim <> "" Then
                CommercialInvoiceBO.ReceivedDateCustomer = GetMDYDate(Me.txtReceivedDateCustomer.Text.Trim)
            End If
        End If
    End Sub

    'Public Function fillddlInvoiceSourceRefType() As DataTable
    '    Return CType(Session("InvoiceSourceRefTypeTable"), DataTable)
    'End Function

    'Private Sub setDefault()
    '    'Me.txtTotalServiceAmount.Text = 0
    '    'Me.txtTotalServiceAmount.Visible = False
    '    Me.gvCommercialInvoiceItemDetail.DataSource = Nothing
    '    Me.gvCommercialInvoiceItemDetail.DataBind()

    'End Sub

    'Private Sub LoadInvoiceDetail()
    '    Dim dt As DataTable = Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceSourceDetailTable")
    '    Dim str, SourceRefID As String
    '    setDefault()

    '    SourceRefID = "a"

    '    For r As Integer = 0 To dt.Rows.Count - 1
    '        str = dt.Rows(r)("Source_Ref_ID")
    '        SourceRefID = SourceRefID & "," & str
    '    Next

    '    Dim rst As Result = CommercialInvoiceBO.GetCommercialSourceInvoicesDetailData(SourceRefID)

    '    If rst.IsSuccessful Then

    '        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
    '            Me.gvCommercialInvoiceItemDetail.Visible = True
    '            Me.gvCommercialInvoiceItemDetail.DataSource = rst.ResultSet.Tables(0)
    '            Me.gvCommercialInvoiceItemDetail.DataBind()
    '            ''Me.lblTotalAmount.Visible = True
    '            Me.txtTotalAmount.Visible = True
    '            Me.txtTotalAmount.Text = String.Format("{0:N}", rst.ResultSet.Tables(0).Compute("Sum(Total_Sale_Amount)", ""))
    '        End If

    '    Else
    '        Me.lblerror.Visible = True
    '        Me.lblerror.Text = rst.Message
    '    End If
    'End Sub

#End Region

#Region "Events"

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'Master.FindControl("MenuPlaceHolder").Visible = True
        CommercialInvoiceBO = New CommercialInvoiceBusinessObject
        If Not Page.IsPostBack Then
            Session("UserName") = User.Identity.Name
            If Session("InvoicingUserRights") Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.Invoicing)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("InvoicingUserRights") = rst.ResultSet.Tables(0)
                        Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                    Else
                        Alert.Show("You aren't allowed to access the page!")
                        Response.Redirect("../default.aspx", True)
                    End If
                End If
            End If

            aceAB.ContextKey = CommercialInvoiceFormID

            If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), CommercialInvoiceFormID, "CanView") = False Then
                Response.Write("<Script Language=JavaScript>alert('Your session has expired!')</Script>")
                'Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                'Alert.Show("You aren't allowed to access the page!")
                Response.Redirect("../default.aspx", True)
            End If

            Me.SetControlsEnableStatus(False)
            Me.SetSignatoriesEnableStatus(False)

            If Request.QueryString("OperationMode") = "Add" Then
                If Not Me.ddlPreparedBy.Items.Count > 0 Then
                    If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), CommercialInvoiceFormID, "CanPrepare") Then
                        Me.ddlPreparedBy.Items.Clear()
                        Me.ddlPreparedBy.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
                        Me.txtPreparedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
                        Me.ddlPreparedBy.Enabled = True
                        'Me.txtPreparedComment.ReadOnly = False
                        Me.txtTransactionDate.Text = Format(DateTime.Now, "dd/MM/yyyy")

                        Me.SetControlsEnableStatus(True)
                        Me.LoadStartupData()

                        Dim rnd As New Random()
                        Me.txtTransactionID.Text = "newCOI" + rnd.Next(1000, 99999999).ToString()

                        Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceSourceDetailTable") = CreateCommercialInvoiceSourceDetailTable()
                        Me.LoadCommercialInvoiceSourceDetail(Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceSourceDetailTable"))

                        ''Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceOtherItemDetailTable") = CreateCommercialInvoiceOtherItemDetailTable()
                        ''Me.LoadCommercialInvoiceOtherItemDetail(Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceOtherItemDetailTable"))

                        ''Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceAdjustmentDetailTable") = CreateCommercialInvoiceAdjustmentDetailTable()
                        ''Me.LoadCommercialInvoiceAdjustmentDetail(Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceAdjustmentDetailTable"))

                    Else
                        ' No Prepare right
                        Alert.Show("You aren't allowed to access the page!")
                        Response.Redirect("../default.aspx", True)
                    End If
                End If
            End If

            If Request.QueryString("OperationMode") = "Edit" Then
                Dim rst As Result

                'here load all data
                Dim _TransactionID As String = Request.QueryString("CITransactionID") 'if calling from other Forms

                If _TransactionID <> Nothing Then
                    rst = Me.CommercialInvoiceBO.GetCommercialInvoiceData(_TransactionID)
                Else
                    rst = Me.CommercialInvoiceBO.GetCommercialInvoiceData(CType(Request.QueryString("CommercialInvoiceID"), Long))
                End If

                If rst.IsSuccessful Then
                    Me.LoadStartupData()
                    Me.LoadCommercialInvoiceData(rst.ResultSet)

                    If Not Request.QueryString("SentTo") = User.Identity.Name Then
                        ViewState("isForwardOnly") = 1
                        Me.SetControlsEnableStatus(False)
                    End If

                    If Not ViewState("isForwardOnly") = 1 Then
                        LoadSignatories()
                    End If

                    Me.lblerror.Text = ""
                Else
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = rst.Message
                End If
            End If
        End If
    End Sub

    Protected Sub gvCommercialInvoiceSourceDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)

        If e.CommandName.Equals("Add") Then

            'Dim ddlCISourceRefTypeAdd As DropDownList = DirectCast(Me.gvCommercialInvoiceSourceDetail.FooterRow.FindControl("ddlCISourceRefTypeAdd"), DropDownList)
            'Dim rfvCISourceRefTypeAdd As RequiredFieldValidator = DirectCast(Me.gvCommercialInvoiceSourceDetail.FooterRow.FindControl("rfvCISourceRefTypeAdd"), RequiredFieldValidator)
            'rfvCISourceRefTypeAdd.Enabled = True

            Dim txtSourceRefIDAdd As TextBox = DirectCast(Me.gvCommercialInvoiceSourceDetail.FooterRow.FindControl("txtSourceRefIDAdd"), TextBox)

            'Page.Validate()
            'If Page.IsValid Then

            Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "CommercialInvoiceSourceDetailTable")

            If Me.gvCommercialInvoiceSourceDetail.Rows(0).Visible = False Then
                dt.Rows.Clear()
            End If

            'Dim literal As String = txtSourceRefIDAdd.Text.Trim.ToString
            'Dim Prefix As String = literal.Substring(0, 3)

            ''Dim rst As Result = CommercialInvoiceBO.VerifyInvoiceTypeAndCustomer(txtSourceRefIDAdd.Text.Trim, Prefix)

            Dim rst As Result
            ''= CommercialInvoiceBO.VerifySourceRefNo(txtSourceRefIDAdd.Text.Trim)
            If (txtSourceRefIDAdd.Text.Trim.Contains("ISS")) Then

                rst = CommercialInvoiceBO.VerifySourceCustomer(txtSourceRefIDAdd.Text.Trim)
                btnLoadItems.Visible = True
                btnDeleteCommercialInvoiceItemDetail.Visible = True
            End If

            If (txtSourceRefIDAdd.Text.Trim.Contains("SOF")) Then
                rst = CommercialInvoiceBO.VerifySourceCustomerSOF(txtSourceRefIDAdd.Text.Trim)
                btnLoadItems.Visible = False
                btnDeleteCommercialInvoiceItemDetail.Visible = False
            End If


            If rst.IsSuccessful Then

                If rst.ResultSet.Tables(0).Rows.Count = 0 Then

                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Error: The Issue ID is invalid or cancelled!"
                    Exit Sub

                Else
                    ddlCustomer.SelectedValue = rst.ResultSet.Tables(0).Rows(0)("Issue_ID").ToString()
                    ddlCustomer_SelectedIndexChanged(rst.ResultSet.Tables(0).Rows(0)("Issue_ID").ToString(), e)
                    Me.lblerror.Visible = False
                    Me.lblerror.Text = ""
                End If

            End If

            'If rst.IsSuccessful Then
            '    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
            '        If dt.Rows.Count = 0 Then
            '            Me.ddlCustomer.Items.Clear()
            '            Me.ddlCustomer.DataSource = rst.ResultSet.Tables(0)
            '            Me.ddlCustomer.DataValueField = "CustomerID"
            '            Me.ddlCustomer.DataTextField = "CustomerName"
            '            Me.ddlCustomer.DataBind()
            '            Me.lblerror.Text = ""
            '        Else
            '            If Me.ddlCustomer.SelectedValue <> rst.ResultSet.Tables(0).Rows(0)("CustomerID") Then
            '                Me.lblerror.Visible = True
            '                Me.lblerror.Text = "Error: The Transaction No. is invalid because the customer is not matched!"
            '                Exit Sub
            '            Else
            '                Me.lblerror.Text = ""
            '            End If
            '        End If
            '    Else
            '        Me.lblerror.Visible = True
            '        Me.lblerror.Text = "Error: The Transaction No. is invalid or inactive or not approved!"
            '        Exit Sub
            '    End If
            'Else
            '    Me.lblerror.Visible = True
            '    Me.lblerror.Text = rst.Message
            '    Exit Sub
            'End If

            Dim dr As DataRow = dt.NewRow()

            dr("Commercial_Invoice_Source_Detail_ID") = ViewState("CommercialInvoiceSourceDetailID") + 1
            'dr("Invoice_Source_Ref_Type_ID") = ddlCISourceRefTypeAdd.SelectedValue
            'dr("Invoice_Source_Ref_Type_Name") = ddlCISourceRefTypeAdd.SelectedItem.Text
            dr("Source_Ref_ID") = txtSourceRefIDAdd.Text.Trim.ToUpper

            dt.Rows.Add(dr)
            dt.AcceptChanges()

            ViewState("CommercialInvoiceSourceDetailID") = ViewState("CommercialInvoiceSourceDetailID") + 1
            Session(txtTransactionID.Text.Trim + "CommercialInvoiceSourceDetailTable") = dt

            Me.gvCommercialInvoiceSourceDetail.DataSource = dt
            Me.gvCommercialInvoiceSourceDetail.DataBind()

        End If
        'End If
    End Sub

    Protected Sub gvCommercialInvoiceSourceDetail_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs)
        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "CommercialInvoiceSourceDetailTable")

        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()

        Session(txtTransactionID.Text.Trim + "CommercialInvoiceSourceDetailTable") = dt
        Me.LoadCommercialInvoiceSourceDetail(dt)

    End Sub

    'Protected Sub btnLoadInvoiceDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs)
    '    LoadInvoiceDetail()
    'End Sub

    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim rst As Result
        Try
            If txtSendTo.Text.Trim = "" Then
                Me.lblerror.Text = "Please enter Send To Employee!"
                Exit Sub

            Else
                If IsSentToValid(txtSendTo.Text.Trim) Then
                    Me.lblerror.Text = ""
                Else
                    Me.lblerror.Text = "Send To Employee does not exist!"
                    Exit Sub
                End If
            End If

            If Request.QueryString("OperationMode") = "Add" Then
                Me.SetMasterValidatorsEnableStatus(True)
                Page.Validate("MasterSave")
                ''Page.Validate()

                If Page.IsValid = True Then
                    PopulateBusinessObject(Me.CommercialInvoiceBO)
                    rst = Me.CommercialInvoiceBO.InsertRecord(Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceSourceDetailTable"), Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail"), Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceServiceDetail"), User.Identity.Name, CommercialInvoiceFormID, Me.txtSendTo.Text.Trim, Me.txtSendingReason.Text)

                    If rst.IsSuccessful Then

                        _cls = New clsSetup
                        Dim ds As DataSet = _cls.Query("select Transaction_ID  from COMMERCIAL_INVOICE_MASTER where Commercial_Invoice_ID=" + rst.Identity.ToString())
                        sendMail(ds.Tables(0).Rows(0)(0).ToString())

                        Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceSourceDetailTable") = Nothing
                        Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail") = Nothing

                        Web.UI.ScriptManager.RegisterStartupScript(Me.UpdatePanel34, Me.GetType(), "click", "alert('The record has been saved successfully!')", True)
                        Response.Redirect("CommercialInvoiceList.aspx")
                    Else
                        Me.lblerror.Visible = True
                        Me.lblerror.Text = rst.Message
                        Return
                    End If
                End If
            End If

            If Request.QueryString("OperationMode") = "Edit" Then

                If ViewState("isForwardOnly") = 1 Then
                    If Request.QueryString("CommercialInvoiceID") Is Nothing Then
                        Response.Write("<Script Language=JavaScript>alert('Couldn't find Commercial Invoice ID in Query String!')</Script>")
                        Exit Sub
                    End If

                    rst = Me.CommercialInvoiceBO.InsertForwardRecord(User.Identity.Name, Request.QueryString("CommercialInvoiceID"), CommercialInvoiceFormID, Me.txtSendTo.Text.Trim, Me.txtSendingReason.Text)

                    If rst.IsSuccessful Then
                        sendMail(txtTransactionID.Text)
                        Response.Redirect("CommercialInvoiceList.aspx")
                        Return
                    Else
                        Me.lblerror.Visible = True
                        Me.lblerror.Text = rst.Message
                        Exit Sub
                    End If
                End If

                Me.SetMasterValidatorsEnableStatus(True)
                Page.Validate("MasterSave")
                ''Page.Validate()

                If Page.IsValid = True Then
                    PopulateBusinessObject(Me.CommercialInvoiceBO)
                    rst = Me.CommercialInvoiceBO.UpdateRecord(Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceSourceDetailTable"), Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail"), Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceServiceDetail"), User.Identity.Name, CommercialInvoiceFormID, Me.txtSendTo.Text.Trim, Me.txtSendingReason.Text)

                    If rst.IsSuccessful Then
                        Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceSourceDetailTable") = Nothing
                        Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail") = Nothing

                        Web.UI.ScriptManager.RegisterStartupScript(Me.UpdatePanel34, Me.GetType(), "click", "alert('The record has been saved successfully!')", True)
                        Response.Redirect("CommercialInvoiceList.aspx")
                    Else
                        Me.lblerror.Visible = True
                        Me.lblerror.Text = rst.Message
                        Return
                    End If
                End If
            End If

        Catch ex As Exception
            Me.lblerror.Text = ex.ToString
        End Try
    End Sub

    Protected Sub btnCalculateTotalSaleAmount_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        'Me.txtTotalAmount.Text = String.Format("{0:N}", CType(Me.txtTotalAmount.Text, Double))
        Me.txtTotalAmount.Text = String.Format("{0:N}", IIf(Me.CalculateItemSaleAmount() <> Nothing, Me.CalculateItemSaleAmount(), 0) + IIf(Me.CalculateServiceSaleAmount() <> Nothing, CalculateServiceSaleAmount(), 0))

        ''Me.CalculateNetAmount()
    End Sub

    'Protected Sub CalculateNetAmount()
    '    Dim dt As DataTable = Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceAdjustmentDetailTable")
    '    Me.txtTotalAdjustmentAmount.Text = String.Format("{0:N}", IIf(dt.Compute("Sum(Total_Amount)", "") Is DBNull.Value, 0, dt.Compute("Sum(Total_Amount)", "")))

    '    Me.txtNetAmount.Text = String.Format("{0:N}", CType(Me.txtTotalAmount.Text, Double) - CType(Me.txtAdvanceAmount.Text, Double) - CType(Me.txtCreditNoteAmount.Text, Double) - CType(Me.txtTotalAdjustmentAmount.Text, Double))
    'End Sub

    Protected Sub lbtnSourceRef_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lbtnSourceRef As LinkButton = CType(sender, LinkButton)
        ''Dim prefix As String = lbtnSourceRef.Text.Trim.Substring(0, 3)
        Dim rnd As New Random()

        If lbtnSourceRef.Text.Substring(3, 3) = "ISS" Then
            Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel8, Me.GetType(), rnd.Next(), "window.open('../../Inventory/Transactions/issue.aspx?TransactionID=" & lbtnSourceRef.Text.Trim & "&UserID=" & User.Identity.Name & "')", True)
        End If
        If lbtnSourceRef.Text.Substring(3, 3) = "SOF" Then
            Web.UI.ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString, "window.open('../../PMS/Transactions/SalesOrder.aspx?OperationMode=Edit&SOTransactionID=" & lbtnSourceRef.Text.Trim & "')", True)
        End If

        'If prefix = "STI" Then
        '    Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel8, Me.GetType(), rnd.Next(), "window.open('SalesTaxInvoice.aspx?OperationMode=Edit&SalesTaxInvoiceTransactionID=" & lbtnSourceRef.Text.Trim & "&UserID=" & User.Identity.Name & "')", True)

        'ElseIf prefix = "SRI" Then
        '    Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel8, Me.GetType(), rnd.Next(), "window.open('ServiceInvoice.aspx?OperationMode=Edit&ServiceInvoiceTransactionID=" & lbtnSourceRef.Text.Trim & "&UserID=" & User.Identity.Name & "')", True)

        'ElseIf prefix = "SIS" Then
        '    Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel8, Me.GetType(), rnd.Next(), "window.open('ServiceInvoiceSource.aspx?OperationMode=Edit&SISTransactionID=" & lbtnSourceRef.Text.Trim & "&UserID=" & User.Identity.Name & "')", True)

        'ElseIf prefix = "ADI" Then
        '    Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel8, Me.GetType(), rnd.Next(), "window.open('AdvanceInvoice.aspx?OperationMode=Edit&ADITransactionID=" & lbtnSourceRef.Text.Trim & "&UserID=" & User.Identity.Name & "')", True)

        'ElseIf prefix = "PHF" Then
        '    Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel8, Me.GetType(), rnd.Next(), "window.open('../../PMS/Transactions/ProjectHandover.aspx?OperationMode=Edit&PHTransactionID=" & lbtnSourceRef.Text.Trim & "&UserID=" & User.Identity.Name & "')", True)

        'ElseIf prefix = "CRN" Then
        '    Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel8, Me.GetType(), rnd.Next(), "window.open('CreditNote.aspx?OperationMode=Edit&CNTransactionID=" & lbtnSourceRef.Text.Trim & "&UserID=" & User.Identity.Name & "')", True)
        'End If
        'zubaid
        'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel8, Me.GetType(), rnd.Next(), "window.open('../../Inventory/Transactions/issue.aspx?TransactionID=" & lbtnSourceRef.Text.Trim & "&UserID=" & User.Identity.Name & "')", True)


    End Sub


    '    <System.Web.Script.Services.ScriptMethod()> _
    '<System.Web.Services.WebMethod()> _
    '    Public Shared Function GetEmployee(ByVal prefixText As String, ByVal count As Integer, ByVal contextKey As String) As String()
    '        Dim right As New GetEmployeeByRights2()
    '        Return right.GetEmployee(prefixText, count, contextKey)
    '    End Function


    <System.Web.Script.Services.ScriptMethod()> _
<System.Web.Services.WebMethod()> _
    Public Shared Function GetEmployee( _
  ByVal prefixText As String, _
    ByVal count As Integer) As String()
        'Dim right As New GetEmployeeByRights2()
        'Return right.GetEmployee(prefixText, count, contextKey)

        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("EmployeeList")

        'If dt Is Nothing Then
        '    Dim _obj As New CashAdvanceRequestBusinessObject
        '    dt = _obj.GetStartUpData().ResultSet.Tables(1)
        '    HttpContext.Current.Session("EmployeeListA") = dt
        'End If

        '' If Not dt Is Nothing Then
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
        ''End If
        Return suggestions.ToArray()
    End Function


    Function IsSentToValid(ByVal SentTo As String) As Boolean
          Dim dt As DataTable
        dt = HttpContext.Current.Session("EmployeeList")
        ''If dt Is Nothing Then
        'Dim _obj As New CashAdvanceRequestBusinessObject
        'dt = _obj.GetStartUpData().ResultSet.Tables(1)
        ''HttpContext.Current.Session("EmployeeList") = dt
        ''End If
        Dim foundRows As DataRow() = dt.Select("USER_ID='" & SentTo & "'", "", DataViewRowState.OriginalRows)

        If foundRows.Length <= 0 Then
            Return False
        Else
            Return True
        End If
    End Function

    Protected Sub btnLoadItems_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLoadItems.Click

        Dim _dtTemp As New DataTable

        If Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail") Is Nothing Then
            Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail") = _dtTemp
        Else
            _dtTemp = Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail")
        End If

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "CommercialInvoiceSourceDetailTable")
        Dim str, SourceRefID As String

        SourceRefID = "a"

        For r As Integer = 0 To dt.Rows.Count - 1
            str = dt.Rows(r)("Source_Ref_ID")
            SourceRefID = SourceRefID & "," & str
        Next

        ''Dim rst As Result = SalesTaxInvoiceBO.GetSourceItemDetailData(SourceRefID, Me.ddlItemType.SelectedValue, Me.ddlLink.SelectedValue)
        Dim rst As Result = CommercialInvoiceBO.GetSourceItemDetailData(SourceRefID)

        If rst.IsSuccessful Then
            If rst.ResultSet.Tables(0).Rows.Count > 0 Then

                'For Each dr As DataRow In rst.ResultSet.Tables(0).Rows
                '    _dtTemp.ImportRow(dr)
                'Next

                'Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail") = _dtTemp

                'Me.gvCommercialInvoiceItemDetail.Visible = True
                'Me.gvCommercialInvoiceItemDetail.DataSource = _dtTemp
                'Me.gvCommercialInvoiceItemDetail.DataBind()

                ''Else

                Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail") = rst.ResultSet.Tables(0)

                Me.gvCommercialInvoiceItemDetail.Visible = True
                Me.gvCommercialInvoiceItemDetail.DataSource = rst.ResultSet.Tables(0)
                Me.gvCommercialInvoiceItemDetail.DataBind()

            End If

            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
        End If
        'End If

    End Sub

    Protected Sub gvCommercialInvoiceItemDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvCommercialInvoiceItemDetail.RowCommand

        If e.CommandName.Equals("Add") Then

            Page.Validate()
            If Page.IsValid Then
                Dim dt As DataTable = Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail")

                Dim txtItem As TextBox = DirectCast(Me.gvCommercialInvoiceItemDetail.FooterRow.FindControl("txtitem"), TextBox)
                Dim hdnItem As HiddenField = DirectCast(Me.gvCommercialInvoiceItemDetail.FooterRow.FindControl("hdnItemCode"), HiddenField)

                Dim txtDescriptionAdd As TextBox = DirectCast(Me.gvCommercialInvoiceItemDetail.FooterRow.FindControl("txtDescriptionAdd"), TextBox)
                Dim txtItemQuantityAdd As TextBox = DirectCast(Me.gvCommercialInvoiceItemDetail.FooterRow.FindControl("txtItemQuantityAdd"), TextBox)
                Dim txtUnitAmountAdd As TextBox = DirectCast(Me.gvCommercialInvoiceItemDetail.FooterRow.FindControl("txtUnitAmountAdd"), TextBox)

                'If IsItemValid(hdnItem.Value) = False Then
                '    Me.lblerror.Text = "The item does not exist in the inventory!"
                '    Exit Sub
                'End If

                If Me.gvCommercialInvoiceItemDetail.Rows(0).Visible = False Then
                    dt.Rows.Clear()
                End If

                Dim dr As DataRow = dt.NewRow()

                dr("SNO") = dt.Rows(dt.Rows.Count - 1)("SNO") + 1
                dr("Commercial_Invoice_Item_Detail_ID") = ViewState("CommercialInvoiceItemDetailID") + 1
                dr("Item_ID") = hdnItem.Value 'ddlItemAdd.SelectedValue
                dr("Item_Name") = txtItem.Text.Substring(hdnItem.Value.Length() + 6, txtItem.Text.Length() - (hdnItem.Value.Length() + 6))
                dr("Description") = txtDescriptionAdd.Text.Trim
                dr("Quantity") = txtItemQuantityAdd.Text
                dr("Unit_Amount") = txtUnitAmountAdd.Text
                dr("Total_Amount") = txtItemQuantityAdd.Text * txtUnitAmountAdd.Text

                dt.Rows.Add(dr)
                dt.AcceptChanges()

                ViewState("CommercialInvoiceItemDetailID") = ViewState("CommercialInvoiceItemDetailID") + 1
                Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail") = dt
                'Me.gvItemDetail.FooterRow.FindControl("txtAvailablequantit") = Convert.ToString(AMRBO.GetAvailablequantity())

                Me.gvCommercialInvoiceItemDetail.DataSource = dt
                Me.gvCommercialInvoiceItemDetail.DataBind()

            End If
        End If

    End Sub

    '<Script.Services.ScriptMethod()> _
    'Public Shared Function GetItemList( _
    '        ByVal prefixText As String, _
    '        ByVal count As Integer) As String()
    '    Dim dt As DataTable
    '    Dim dv As DataView
    '    Dim suggestions As List(Of String) = New List(Of String)
    '    dt = HttpContext.Current.Session("ItemsByCategory")

    '    If dt Is Nothing Then
    '        Dim _obj As New CommercialInvoiceBusinessObject
    '        dt = _obj.GetItemMasterData("").Tables(0)
    '        HttpContext.Current.Session("ItemsByCategory") = dt
    '    End If

    '    If Not dt Is Nothing Then
    '        dv = dt.Copy.DefaultView
    '        dv.RowFilter = "Name like  '%" & prefixText & "%' OR Item_ID Like '%" & prefixText & "%'"
    '        dv.Sort = "Name Asc"

    '        Dim c As String = prefixText.First()
    '        Dim Num As Double
    '        Dim isNum As Boolean = Double.TryParse(c, Num)
    '        Dim indx As Integer = 0
    '        For Each dvr As DataRowView In dv

    '            If indx <= count Then
    '                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Item_ID") + "  ---  " + dvr.Item("Name"), dvr.Item("Item_ID")))
    '                indx += 1
    '            End If

    '        Next
    '    End If
    '    Return suggestions.ToArray()
    'End Function

    '' <WebMethod()> _

    <System.Web.Script.Services.ScriptMethod()> _
<System.Web.Services.WebMethod()> _
    Public Shared Function GetItemList( _
 ByVal prefixText As String, _
 ByVal count As Integer) As String()
        Dim dt As DataTable
        Dim dv As DataView

        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("Items")
        ''dt = HttpContext.Current.Session("ItemsByCategory")

        If dt Is Nothing Then
            Dim _obj As New CommercialInvoiceBusinessObject
            dt = _obj.GetItemMasterData("").Tables(0)
            HttpContext.Current.Session("Items") = dt
            ''HttpContext.Current.Session("ItemsByCategory") = dt
        End If

        HttpContext.Current.Session("Items") = dt
        ''HttpContext.Current.Session("ItemsByCategory") = dt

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
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Item_ID") + "  ---  " + dvr.Item("Name"), dvr.Item("Item_ID")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function

    Public Sub txtitem_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        'Dim footerIndex As Integer = Me.gvCommercialInvoiceItemDetail.Controls(0).Controls.Count - 1
        'Dim hdnItemCode As HiddenField
        'Dim dt As DataTable

        'hdnItemCode = CType(Me.gvCommercialInvoiceItemDetail.Controls(0).Controls(footerIndex).FindControl("hdnItemCode"), HiddenField)

        'If CType(sender, TextBox).Text.Trim = String.Empty Then
        '    Exit Sub
        'End If

        'Dim Item As String = CType(sender, TextBox).Text.Substring(CType(sender, TextBox).Text.IndexOf("-- ") + 2).Trim

        'If Item <> "" Then
        '    If IsItemValid(Item) Then
        '        hdnItemCode.Value = Item.Trim.ToUpper
        '        ''Dim rst As Result = _objDataDetail.GetItemData(Item.Trim.ToUpper)

        '        Dim _obj As New CommercialInvoiceBusinessObject
        '        dt = _obj.GetItemMasterData("").Tables(0)
        '        HttpContext.Current.Session("Items") = dt

        '        'If rst.IsSuccessful Then
        '        '    ''lblMeasurementUnit.Text = rst.ResultSet.Tables(0).Rows(0)("Measurement_Type")
        '        '    ' ddlAddNature.SelectedValue = rst.ResultSet.Tables(0).Rows(0)("Nature_ID")
        '        'End If
        '        Me.lblerror.Text = ""
        '    Else
        '        Me.lblerror.Text = "The item does not exist in the inventory!"
        '        hdnItemCode.Value = "000"
        '        Exit Sub
        '    End If
        'End If

        Dim hdnItemCode As HiddenField
        hdnItemCode = CType(Me.gvCommercialInvoiceItemDetail.FooterRow.FindControl("hdnItemCode"), HiddenField)
        Dim lblMeasurementUnit As Label = CType(Me.gvCommercialInvoiceItemDetail.FooterRow.FindControl("lblMeasurementUnit"), Label)

        Dim ItemID As String = CType(sender, TextBox).Text.Substring(0, CType(sender, TextBox).Text.IndexOf(" ---")).Trim

        If ItemID <> "" Then
            If IsItemValid(ItemID) Then
                hdnItemCode.Value = ItemID.Trim.ToUpper
                'Dim rst As Result = CommercialInvoiceBO.GetItemData(ItemID.Trim.ToUpper)
                'If rst.IsSuccessful Then
                '    ''lblMeasurementUnit.Text = rst.ResultSet.Tables(0).Rows(0)("Measurement_Type")
                'End If
                Me.lblerror.Text = ""
            Else
                Me.lblerror.Text = "The item does not exist in the inventory!"
                lblMeasurementUnit.Text = ""
                Exit Sub
            End If
        End If
    End Sub

    Function IsItemValid(ByVal ItemID As String) As Boolean
        Dim dt As DataTable
        dt = HttpContext.Current.Session("Items")

        'If dt Is Nothing Then
        '    fillddlItemID()
        '    dt = CType(Session("ItemsByCategory"), DataTable)
        'End If

        Dim foundRows As DataRow() = dt.Select("Item_ID='" & ItemID & "'", "", DataViewRowState.OriginalRows)

        If foundRows.Length <= 0 Then
            Return False
        Else
            Return True
        End If
    End Function

    Protected Sub btnCalculateTotalAmount_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCalculateTotalAmount.Click

        'Me.txtTotalAmount.Text = String.Format("{0:N}", Me.CalculateItemSaleAmount())
        Me.txtTotalAmount.Text = String.Format("{0:N}", IIf(Me.CalculateItemSaleAmount() <> Nothing, Me.CalculateItemSaleAmount(), 0) + IIf(Me.CalculateServiceSaleAmount() <> Nothing, CalculateServiceSaleAmount(), 0))

    End Sub

    Private Function CalculateItemSaleAmount() As Double
        Dim dr As GridViewRow
        ''Dim txtSaleAmount, txtTaxRate, txtSerialNo, txtQuantity As TextBox

        Dim txtItem, txtDescriptionEdit, txtQuantityEdit, txtUnitAmountEdit As TextBox
        Dim hdnItem As HiddenField

        Dim unitamount, totalamount, gridTotal As Double

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Dim dtSaleItems As DataTable = Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail")

        If Not dtSaleItems Is Nothing Then
            For Each dr In Me.gvCommercialInvoiceItemDetail.Rows

                ''txtDescriptionEdit = DirectCast(dr.FindControl("txtDescriptionEdit"), TextBox)
                txtQuantityEdit = DirectCast(dr.FindControl("txtQuantityEdit"), TextBox)
                txtUnitAmountEdit = DirectCast(dr.FindControl("txtUnitAmountEdit"), TextBox)

                If Double.TryParse(txtUnitAmountEdit.Text.Trim(), unitamount) = False Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Unit Amount at S. No." & dr.Cells(0).Text & "  is invalid!"
                    Exit Function
                End If


                totalamount = (CType(txtQuantityEdit.Text.Trim, Double) * CType(txtUnitAmountEdit.Text.Trim, Double))   'first qty * unit sale amount
                'gstpercentage = totalamount * gstpercentage / 100
                'additionaltaxpercentage = gstpercentage * additionaltaxpercentage / 100
                'totalamountincludingtax = totalamount + additionaltaxpercentage

                gridTotal = gridTotal + totalamount

                Dim dr2() As DataRow
                ''Dim SerialNo As String = dr.Cells(3).Text.Trim()
                dr2 = dtSaleItems.Select("SNO='" + dr.Cells(1).Text.Trim() + "'")

                If dr2.Length > 0 Then
                    dr2(0)("Unit_Amount") = unitamount
                    dr2(0)("Total_Amount") = totalamount
                    dr2(0)("Quantity") = CType(txtQuantityEdit.Text.Trim, Double)
                    'dr2(0)("Additional_Tax_Amount") = additionaltaxpercentage
                    'dr2(0)("Total_Amount_Including_Tax") = totalamountincludingtax
                End If

            Next

            dtSaleItems.AcceptChanges()

            Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail") = dtSaleItems
            Me.gvCommercialInvoiceItemDetail.DataSource = dtSaleItems
            Me.gvCommercialInvoiceItemDetail.DataBind()

            If Me.gvCommercialInvoiceItemDetail.Rows.Count > 0 Then
                ''Me.txtTotalAmount = DirectCast(Me.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("lblItemGridTotal"), Label)
                Me.txtTotalAmount.Text = String.Format("{0:C}", gridTotal).Substring(1)
            End If
        End If
        Return gridTotal

    End Function

    Protected Sub ddlCustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlCustomer.SelectedIndexChanged

        Dim rst As Result = CommercialInvoiceBO.GetCommercialInvoiceCustomerData(ddlCustomer.SelectedValue)

        If rst.IsSuccessful Then

            Me.txtContactPerson.Text = rst.ResultSet.Tables(0).Rows(0)("ContactPerson")
            Me.txtAddress.Text = rst.ResultSet.Tables(0).Rows(0)("Address")
            Me.txtContactNo.Text = rst.ResultSet.Tables(0).Rows(0)("Phone")

        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Exit Sub
        End If


    End Sub

    Protected Sub btnDeleteCommercialInvoiceItemDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDeleteCommercialInvoiceItemDetail.Click

        Dim dt As DataTable = Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail")

        For Each row As GridViewRow In Me.gvCommercialInvoiceItemDetail.Rows
            Dim chkDelete As CheckBox = CType(row.FindControl("chkDeleteCommercialInvoiceItemDetail"), CheckBox)

            If chkDelete.Checked = True Then
                dt.Rows(row.RowIndex).Delete()
            End If
        Next

        dt.AcceptChanges()
        Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceItemDetail") = dt
        Me.gvCommercialInvoiceItemDetail.Visible = True
        Me.gvCommercialInvoiceItemDetail.DataSource = dt
        Me.gvCommercialInvoiceItemDetail.DataBind()

    End Sub

#End Region

    Protected Sub gvCommercialInvoiceServicesDetail_RowCommand(sender As Object, e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvCommercialInvoiceServicesDetail.RowCommand
        If e.CommandName.Equals("Add") Then

            Page.Validate()
            ' If Page.IsValid Then

            Dim txtSourceRefID As TextBox = DirectCast(Me.gvCommercialInvoiceSourceDetail.FooterRow.FindControl("txtSourceRefIDAdd"), TextBox)
            Dim rst As Result = CommercialInvoiceBO.VerifySourceCustomer(txtSourceRefID.Text.Trim)
            ''Dim rst As Result = SalesTaxInvoiceBO.VerifySourceCustomer()
            If rst.IsSuccessful Then

                If rst.ResultSet.Tables(0).Rows.Count = 0 Then

                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Error: The Issue ID must be Checked By!"
                    Exit Sub

                Else
                    ddlCustomer.SelectedValue = rst.ResultSet.Tables(0).Rows(0)("Issue_ID").ToString()
                    Me.lblerror.Visible = False
                    Me.lblerror.Text = ""
                End If

            End If







            Dim dt As DataTable = Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceServiceDetail")

            'Dim ddlSite As DropDownList = DirectCast(Me.gvCommercialInvoiceServicesDetail.FooterRow.FindControl("ddlSite"), DropDownList)
            Dim ddlService As DropDownList = DirectCast(Me.gvCommercialInvoiceServicesDetail.FooterRow.FindControl("ddlService"), DropDownList)
            Dim txtQuantity As TextBox = DirectCast(Me.gvCommercialInvoiceServicesDetail.FooterRow.FindControl("txtItemQuantityAdd"), TextBox)
            Dim txtDescription As TextBox = DirectCast(Me.gvCommercialInvoiceServicesDetail.FooterRow.FindControl("txtDescriptionAdd"), TextBox)
            Dim txtStartDate As TextBox = DirectCast(Me.gvCommercialInvoiceServicesDetail.FooterRow.FindControl("txtStartDateAdd"), TextBox)
            Dim txtEndDate As TextBox = DirectCast(Me.gvCommercialInvoiceServicesDetail.FooterRow.FindControl("txtEndDateAdd"), TextBox)
            Dim txtUnitAmount As TextBox = DirectCast(Me.gvCommercialInvoiceServicesDetail.FooterRow.FindControl("txtUnitAmountAdd"), TextBox)

            If Me.gvCommercialInvoiceServicesDetail.Rows(0).Visible = False Then
                dt.Rows.Clear()
            End If

            Dim dr As DataRow = dt.NewRow()

            dr("SNO") = dt.Rows(dt.Rows.Count - 1)("SNO") + 1
            dr("Commercial_Invoice_Service_Detail_ID") = ViewState("CommercialInvoiceServiceDetailID") + 1
            'dr("Site_ID") = ddlSite.SelectedValue 'ddlItemAdd.SelectedValue
            'dr("Site_Name") = ddlSite.SelectedItem.Text
            dr("Service_ID") = ddlService.SelectedValue 'ddlItemAdd.SelectedValue
            dr("Service_Name") = ddlService.SelectedItem.Text
            dr("Quantity") = txtQuantity.Text
            dr("Description") = txtDescription.Text
            dr("Start_Date") = Convert.ToDateTime(txtStartDate.Text)
            dr("End_Date") = CType(txtEndDate.Text, DateTime)
            dr("Unit_Price") = txtUnitAmount.Text
            dr("Total_Amount") = txtQuantity.Text * txtUnitAmount.Text
            dt.Rows.Add(dr)
            dt.AcceptChanges()

            ViewState("CommercialInvoiceServiceDetailID") = ViewState("CommercialInvoiceServiceDetailID") + 1
            Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceServiceDetail") = dt

            Me.gvCommercialInvoiceServicesDetail.DataSource = dt
            Me.gvCommercialInvoiceServicesDetail.DataBind()


        End If

        'End If
    End Sub

    Protected Sub gvCommercialInvoiceServicesDetail_DataBound(sender As Object, e As System.EventArgs) Handles gvCommercialInvoiceServicesDetail.DataBound

        If gvCommercialInvoiceServicesDetail.Rows.Count > 0 Then
            'Dim ddlSite As DropDownList = DirectCast(Me.gvCommercialInvoiceServicesDetail.FooterRow.FindControl("ddlSite"), DropDownList)
            Dim ddlService As DropDownList = DirectCast(Me.gvCommercialInvoiceServicesDetail.FooterRow.FindControl("ddlService"), DropDownList)

            Dim rst1 As Result = CommercialInvoiceBO.GetSalesTaxSiteAndServiceByCustomer(ddlCustomer.SelectedValue)
            'ddlSite.DataSource = rst1.ResultSet.Tables(0)
            'ddlSite.DataTextField = "Site_Name"
            'ddlSite.DataValueField = "Site_ID"
            'ddlSite.DataBind()
            ddlService.DataSource = rst1.ResultSet.Tables(1)
            ddlService.DataTextField = "Name"
            ddlService.DataValueField = "Service_ID"
            ddlService.DataBind()
        End If

    End Sub

    Protected Sub btnDeleteCommercialInvoiceServiceDetail_Click(sender As Object, e As System.EventArgs) Handles btnDeleteCommercialInvoiceServiceDetail.Click
        Dim dt As DataTable = Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceServiceDetail")

        For Each row As GridViewRow In Me.gvCommercialInvoiceServicesDetail.Rows
            Dim chkDelete As CheckBox = CType(row.FindControl("chkDeleteCommercialInvoiceServiceDetail"), CheckBox)

            If chkDelete.Checked = True Then
                dt.Rows(row.RowIndex).Delete()
            End If
        Next

        dt.AcceptChanges()
        Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceServiceDetail") = dt
        Me.gvCommercialInvoiceServicesDetail.Visible = True
        Me.gvCommercialInvoiceServicesDetail.DataSource = dt
        Me.gvCommercialInvoiceServicesDetail.DataBind()
    End Sub

    Protected Sub BtnLoadService_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnLoadService.Click
        '' must also Load include other item detail 

        Dim _dtTemp As New DataTable

        If Session(Me.txtTransactionID.Text.Trim + "ComercialInvoiceServiceDetail") Is Nothing Then
            Session(Me.txtTransactionID.Text.Trim + "ComercialInvoiceServiceDetail") = _dtTemp
        Else
            _dtTemp = Session(Me.txtTransactionID.Text.Trim + "ComercialInvoiceServiceDetail")
        End If

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "CommercialInvoiceSourceDetailTable")
        Dim str, SourceRefID As String

        SourceRefID = "a"
        Dim chkFirstRecord As Boolean = False
        Dim chkservice As String
        Dim SOFcheck As Boolean = False

        For r As Integer = 0 To dt.Rows.Count - 1
            str = dt.Rows(r)("Source_Ref_ID")
            SourceRefID = SourceRefID & "," & str
            If (chkFirstRecord <> True And String.Format("{0}", str.Substring(3, 3)) = "SOF") Then
                chkservice = String.Format("{0}", str.Substring(3, 3))
                SOFcheck = True
                btnLoadItems.Visible = False
                btnDeleteCommercialInvoiceItemDetail.Visible = False
            Else
                btnLoadItems.Visible = True
                btnDeleteCommercialInvoiceItemDetail.Visible = True
            End If
            chkFirstRecord = True

        Next

        ''Dim rst As Result = SalesTaxInvoiceBO.GetSourceItemDetailData(SourceRefID, Me.ddlItemType.SelectedValue, Me.ddlLink.SelectedValue)
        Dim rst As Result
        '= CommercialInvoiceBO.GetSourceServicesDetailData(SourceRefID)



        If (SOFcheck = False) Then
            rst = CommercialInvoiceBO.GetSourceServicesDetailData(SourceRefID)
        Else
            rst = CommercialInvoiceBO.GetSourceServiceDetailDataSOF(SourceRefID)
        End If

        If rst.IsSuccessful Then
            'If _dtTemp.Rows.Count > 0 Then

            '    For Each dr As DataRow In rst.ResultSet.Tables(0).Rows
            '        _dtTemp.ImportRow(dr)
            '    Next

            '    Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") = _dtTemp

            '    Me.gvSalesTaxInvoiceItemDetail.Visible = True
            '    Me.gvSalesTaxInvoiceItemDetail.DataSource = _dtTemp
            '    Me.gvSalesTaxInvoiceItemDetail.DataBind()

            'Else

            '    Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") = rst.ResultSet.Tables(0)

            '    Me.gvSalesTaxInvoiceItemDetail.Visible = True
            '    Me.gvSalesTaxInvoiceItemDetail.DataSource = rst.ResultSet.Tables(0)
            '    Me.gvSalesTaxInvoiceItemDetail.DataBind()

            'End If

            If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                'ddlCustomer.SelectedValue = rst.ResultSet.Tables(0).Rows(0)("Issue_ID").ToString
                Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceServiceDetail") = rst.ResultSet.Tables(0)
                Me.gvCommercialInvoiceServicesDetail.Visible = True
                Me.gvCommercialInvoiceServicesDetail.DataSource = rst.ResultSet.Tables(0)
                Me.gvCommercialInvoiceServicesDetail.DataBind()
                Me.lblerror.Text = ""
            Else
                lblerror.Text = "Refered Sales Order No. Does Not have Services!"
            End If


        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
        End If
        'End If
    End Sub

    Private Function CalculateServiceSaleAmount() As Double
        Dim dr As GridViewRow
        ''Dim txtSaleAmount, txtTaxRate, txtSerialNo, txtQuantity As TextBox

        Dim txtItem, txtDescriptionEdit, txtItemQuantityEdit, txtUnitAmountEdit, txtGSTPercentageEdit, txtAdditionalTaxPercentageEdit As TextBox
        Dim hdnItem As HiddenField



        Dim unitamount, totalamount, gstpercentage, gstamount, additionaltaxpercentage, additionaltaxamount, totalamountincludingtax, gridTotal As Double

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Dim dtSaleService As DataTable = Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceServiceDetail")

        If Not dtSaleService Is Nothing Then
            For Each dr In Me.gvCommercialInvoiceServicesDetail.Rows

                txtDescriptionEdit = DirectCast(dr.FindControl("txtDescriptionEdit"), TextBox)
                txtItemQuantityEdit = DirectCast(dr.FindControl("txtQuantityEdit"), TextBox)
                txtUnitAmountEdit = DirectCast(dr.FindControl("txtUnitAmountEdit"), TextBox)

                If Double.TryParse(txtUnitAmountEdit.Text.Trim(), unitamount) = False Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Unit Amount at S. No." & dr.Cells(0).Text & "  is invalid!"
                    Exit Function
                End If

                totalamount = (CType(txtItemQuantityEdit.Text.Trim, Double) * CType(txtUnitAmountEdit.Text.Trim, Double))
                gridTotal = gridTotal + totalamount

                Dim dr2() As DataRow
                dr2 = dtSaleService.Select("SNO='" + dr.Cells(1).Text.Trim() + "'")

                If dr2.Length > 0 Then
                    dr2(0)("Unit_Price") = unitamount
                    dr2(0)("Total_Amount") = totalamount
                    dr2(0)("Quantity") = CType(txtItemQuantityEdit.Text.Trim, Double)
                End If

            Next

            dtSaleService.AcceptChanges()

            Session(Me.txtTransactionID.Text.Trim + "CommercialInvoiceServiceDetail") = dtSaleService
            Me.gvCommercialInvoiceServicesDetail.DataSource = dtSaleService
            Me.gvCommercialInvoiceServicesDetail.DataBind()

            If Me.gvCommercialInvoiceServicesDetail.Rows.Count > 0 Then
                Me.txtTotalAmount.Text = String.Format("{0:C}", gridTotal).Substring(1)
            End If
        End If
        Return gridTotal

    End Function

    Private Sub sendMail(TransId As String)
        Dim dt As New DataTable()
        Try
            Dim _emailDomain As String = AppUtility.GetEmailDomain
            Dim emailTo As String = String.Empty
            Dim emailCC As String = String.Empty

            Dim rst As New Result()
            rst = CommercialInvoiceBO.GetEmailIDByEmployeeID(txtSendTo.Text.Trim())
            emailTo = rst.ResultSet.Tables(0).Rows(0)(0).ToString()
            If txtReceivedDateCustomer.Text <> String.Empty Then
                SendEmailCode(emailTo, emailCC, TransId, "Completed")
            Else
                SendEmailCode(emailTo, emailCC, TransId, "Action")
            End If
        Catch ex As Exception
            lblerror.Text = ex.Message
            Return
        End Try
    End Sub

    Private Sub SendEmailCode(emailTo As String, emailCC As String, transid As String, Action As String)
        Dim _Mail As New MailMessage("no-reply@" & ConfigurationManager.AppSettings("EmailDomain").ToString(), emailTo)
        Dim _Smtp As New SmtpClient()
        _Mail.Subject = ((Action & " - " & "Commercial Invoice - ID " & transid & " - ") + AppUtility.GetEmployeeName & " - ") + ddlCustomer.SelectedItem.Text
        _Mail.IsBodyHtml = True
        _Mail.Body = "Commercial Invoice - ID " & transid & " arrived into your account for necessary action.<br/><br/> <i> Note: This is a system generated email.</i> "
        _Mail.Priority = MailPriority.Normal
        If emailCC <> String.Empty Then
            _Mail.CC.Add(emailCC)
        End If
        _Smtp.Send(_Mail)
    End Sub

End Class
