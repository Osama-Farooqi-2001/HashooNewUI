Imports Modules.Common
Imports Security.SecurityBOL
Imports Procurement.ProcurementBOL
Imports System.Data
Imports System.Data.SqlClient
Imports System.Net.Mail
Imports System.Net.Mail.MailMessage
Imports System.Web.Services
Imports Inventory.InventoryBOL
Imports ContractService
Imports System.Activities.Statements
Imports System.IO
Imports System.Xml.Serialization
Imports ServiceContractWorkFlow
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.Reporting
Imports CrystalDecisions.CrystalReports

Partial Class PurchaseOrder
    Inherits System.Web.UI.Page

#Region "Declarations"

    Dim POFormID As Integer = 82
    Private POBO As PurchaseOrderBusinessObject
    Private AMRBO As AdministrativeMaterialRequestBusinessObject
    Private _objReceiptDetail As Receipt_Detail
    Dim _TransactionID As String
    Dim _POID As String
    Dim rptDocument As New ReportDocument
    Dim FlagSupplierEnabled As Boolean
    Dim Routing As String = String.Empty
    Dim EmailRole As String = String.Empty
    Dim EmailSentToName As String = String.Empty
    Dim EmailPendingAction As String = String.Empty
    Dim EmailLastApproval As Boolean = False
    Dim RoutingReason As Integer
    Private _cls As clsSetup
    Private _objDataDetail As Issue_Detail
    Dim Activity_Type_ID As Integer
    Dim IsBudgeted As String = String.Empty
    Dim ApprovalActionTxt As String = "A Purchase Order is pending in your bucket for necessary approval. Details are as follows:" ''sent to approver
    Dim SentBackfromApprovalAuthority As String = "Your Purchase Order has been sent back by approval authority for necessary action. Details are as follows:"
    Dim SentBackfromSupplier As String = "Your Purchase Order has been sent back by supplier for modification. Details are as follows:"
    Dim Disapprovedfromapprovalauthorit As String = "Your Purchase Order has been disapproved and cancelled by approval authority. Details are as follows:"
    Dim SentToSupplier As String = "A Purchase Order of Hashoo Group of Hotels is pending in your bucket for necessary deliveries. Details are as follows:"
    Dim Is_Closed_Purchase_order As String = "Your Purchase Order has been closed by PO initiator. Details are as follows:"
    Dim Accepted_by_Supplier As String = "Your Purchase Order has been accepted by supplier. Details are as follows:"
    Dim Declined_by_Supplier As String = "Your Purchase Order has been declined and cancelled by supplier. Details are as follows:"
    Dim AutomatedAcceptance As String = "Purchase order of Hashoo Group of Hotels against Master catalogue has been issued to you. Details are as follows:"
    Dim CheckedCount As Integer
    Dim CompanyName As String

#End Region

#Region "Procedure"

    Private Sub SetControlsEnableStatus(ByVal status As Boolean)
        Me.txtTransactionID.ReadOnly = True

        Me.txtSupplier.Enabled = status
        Me.ddlCurrency.Enabled = status
        Me.txtTransactionDate.Enabled = status
        Me.imgTransactionDate.Visible = False '' status
        Me.txtTransactionDate.Enabled = False
        Me.txtDeliveryDate.Enabled = status
        Me.ddlStatus.Enabled = False
        Me.txtComment.ReadOnly = Not status ''commnent by zubaid for duplication of comment feild 
        Me.btnLoadItems.Enabled = status
        Me.imgRFQDate.Visible = status
        Me.ddlPaymentTerms.Enabled = status
        Me.txtPaymentTerms.Enabled = status
        Me.ddlCompetitiveBidding.Enabled = status
        Me.ddlDeliveryTerms.Enabled = status
        Me.ddlRFQType.Enabled = status
        Me.txtRFQDate.Enabled = status
        Me.btnCalculate.Enabled = status
        Me.txtComment.ReadOnly = Not status
        Me.gvPOSourceDetail.Columns(0).Visible = status
        Me.gvSpecialTerms.Columns(0).Visible = status
        ' Me.gvPOSourceDetail.Columns(1).Visible = status
        Me.gvAttachmentDetail.Columns(0).Visible = status
        Me.gvpaymentTerm.Columns(0).Visible = False
        Me.gvpaymentTerm.Columns(1).Visible = status
        Me.gvPOSourceDetail.ShowFooter = status
        Me.gvSpecialTerms.ShowFooter = status
        Me.gvPOItemDetail.Enabled = status
        Me.txtPOTime.Enabled = status
        Me.txtImportRefNo.Enabled = status
        If (Request.QueryString("OperationMode") = "Add") And (gvPOItemDetail.Rows.Count = 0) Then
            Me.txtSupplier.Enabled = True
        Else
            If (Request.QueryString("OperationMode") = "Edit") And (gvPOItemDetail.Rows.Count > 0) Then
                Me.txtSupplier.Enabled = False
            Else
                Me.txtSupplier.Enabled = False
                If Request.QueryString("SentTo") = User.Identity.Name Then ''Comments Enabled on Pending Your Action
                    Me.txtSendingReason.Visible = True
                    Me.lblComment.Visible = True
                Else
                    Me.txtSendingReason.Visible = False ''Comments Disabled on Pending Next Level Action
                    Me.lblComment.Visible = False
                End If
            End If
        End If

        Me.txtSendTo.Visible = False

    End Sub
    Private Sub SetSignatoriesEnableStatus(ByVal status As Boolean)

        Me.ddlPreparedBy.Enabled = status
        Me.txtPreparedDate.ReadOnly = True

        Me.ddlModifiedBy.Enabled = status
        Me.txtModifiedDate.ReadOnly = True

        Me.ddlStatusChangedBy.Enabled = status
        Me.txtStatusChangedDate.ReadOnly = True

    End Sub
    Private Sub SetMasterValidatorsEnableStatus(ByVal status As Boolean)
        Me.rfvTransactionDate.Enabled = status
        Me.revTransactionDate.Enabled = status
        Me.rfvStatus.Enabled = status
        Me.rfvCurrency.Enabled = status
        Me.rfvPreparedBy.Enabled = status
        Me.rfvPreparedDate.Enabled = status
    End Sub
    Public Sub LoadStartupData()
        Dim rst As Result = POBO.GetStartUpData(AppUtility.GetEmployeeID, IIf(Request.QueryString("POID") = "", _POID, Request.QueryString("POID")), Request.QueryString("OperationMode"), Session("UserType").ToString())
        If rst.IsSuccessful Then
            Me.ddlCurrency.DataSource = rst.ResultSet.Tables(0)
            Me.ddlCurrency.DataValueField = "Currency_ID"
            Me.ddlCurrency.DataTextField = "Symbol"
            Me.ddlCurrency.DataBind()

            Me.ddlStatus.DataSource = rst.ResultSet.Tables(1)
            Me.ddlStatus.DataValueField = "Status_ID"
            Me.ddlStatus.DataTextField = "Status_Name"
            Me.ddlStatus.DataBind()

            Session("POAttachmentTypeTable") = rst.ResultSet.Tables(3)
            Session("POSourceTransactionTypeTable") = rst.ResultSet.Tables(4)

            Dim rst2 As Result = AMRBO.GetPrType(rdbListedItems1.Checked)
            Me.ddlPRType.DataSource = rst2.ResultSet.Tables(0)
            Me.ddlPRType.DataValueField = "AMR_Type_ID"
            Me.ddlPRType.DataTextField = "AMR_Type_Name"

            Me.ddlPRType.DataBind()

            'HA code to generate cer type dd
            'PopulateCERTypeDD()

            lblOwn_Branch_ID.Text = rst.ResultSet.Tables(5).Rows(0)("Branch_Id")
            txtBranch_name.Text = rst.ResultSet.Tables(5).Rows(0)("Branch_Name")

            HttpContext.Current.Session("Supplier") = rst.ResultSet.Tables(6)

            ddlCompetitiveBidding.DataSource = rst.ResultSet.Tables(7)
            ddlCompetitiveBidding.DataValueField = "Competitive_Bidding_ID"
            ddlCompetitiveBidding.DataTextField = "Bidding_Process"
            ddlCompetitiveBidding.DataBind()
            ddlCompetitiveBidding.Items.Insert(0, New ListItem("--Select--", "0"))

            ddlDeliveryTerms.DataSource = rst.ResultSet.Tables(8)
            ddlDeliveryTerms.DataValueField = "Delivery_Terms_ID"
            ddlDeliveryTerms.DataTextField = "Delivery_Terms"
            ddlDeliveryTerms.DataBind()
            ddlDeliveryTerms.Items.Insert(0, New ListItem("--Select--", "0"))

            ddlPaymentTerms.DataSource = rst.ResultSet.Tables(9)
            ddlPaymentTerms.DataValueField = "Payment_Terms_ID"
            ddlPaymentTerms.DataTextField = "Payment_Terms"
            ddlPaymentTerms.DataBind()
            ddlPaymentTerms.Items.Insert(0, New ListItem("--Select--", "0"))

            ddlRFQType.DataSource = rst.ResultSet.Tables(10)
            ddlRFQType.DataValueField = "RFQType_ID"
            ddlRFQType.DataTextField = "RFQType_Name"
            ddlRFQType.DataBind()
            ddlRFQType.Items.Insert(0, New ListItem("--Select--", "0"))

        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return
        End If
    End Sub
    Public Sub PageValidator()
        ''Don't Check Validations on Previous Transactions.
        rfvDeliveryTerms.Enabled = False
        rfvPaymentTerms.Enabled = False
        rfvRFQDAte.Enabled = False
        rfvRFQType.Enabled = False
        rfvCompetitiveBidding.Enabled = False
    End Sub
    Public Function CreatePOSourceItemDetailTable() As DataTable

        Dim dt As New DataTable
        dt.Columns.Add("SNO")
        dt.Columns.Add("PO_Item_Detail_ID")
        dt.Columns.Add("Source_Transaction_ID")
        dt.Columns.Add("MPR_Item_Detail_ID")
        dt.Columns.Add("AMR_Item_Detail_ID")
        dt.Columns.Add("Category_Name")
        dt.Columns.Add("Item_ID")
        dt.Columns.Add("Item_Name")

        dt.Columns.Add("Item_Description")
        dt.Columns.Add("Requested_Quantity")
        dt.Columns.Add("Unordered_Quantity")
        dt.Columns.Add("Ordered_Quantity")

        dt.Columns.Add("Unit_Price")
        dt.Columns.Add("GstTax")
        dt.Columns.Add("TotalPer")
        dt.Columns.Add("TotalTaxValue")
        dt.Columns.Add("Total_Amount")
        dt.Columns.Add("Net_Amount")
        dt.Columns.Add("Branch_Name")

        Return dt
    End Function
    Public Function CreatePOSourceDetailTable() As DataTable

        Dim dt As New DataTable
        dt.Columns.Add("PO_Source_Detail_ID")
        dt.Columns.Add("PO_Source_Transaction_Type_ID")
        dt.Columns.Add("Source_Transaction_ID")
        dt.Columns.Add("PH_Transaction_ID")

        Return dt
    End Function
    Public Function CreatePOTermsandConditionsTable() As DataTable

        Dim dt As New DataTable
        dt.Columns.Add("Special_Terms_ID")
        dt.Columns.Add("Special_Terms")
        dt.Columns.Add("Checked")
        dt.Columns.Add("tEnabled")

        Return dt
    End Function
    Public Sub LoadPOSourceDetail(ByVal dtPOSourceDetail As DataTable)
        Me.gvPOSourceDetail.Visible = True

        If dtPOSourceDetail.Rows.Count = 0 Then

            dtPOSourceDetail.Rows.Add(dtPOSourceDetail.NewRow()) '; // add empty row

            Me.gvPOSourceDetail.DataSource = dtPOSourceDetail
            ''Added by Zubaid on 25-03-2015
            Me.gvPOSourceDetail.ShowFooter = True
            ''
            Me.gvPOSourceDetail.DataBind()
            Me.gvPOSourceDetail.Rows(0).Visible = False
            Me.gvPOSourceDetail.Rows(0).Controls.Clear()
            Me.gvPOSourceDetail.Rows(0).Cells.Clear()

        Else

            ViewState("POSourceDetailID") = dtPOSourceDetail.Rows(dtPOSourceDetail.Rows.Count - 1)("PO_Source_Detail_ID")

            If ViewState("POSourceDetailID").ToString() = "" Then
                ViewState("POSourceDetailID") = 0
            End If

            If ViewState("POSourceDetailID") > 0 Then
                Me.gvPOSourceDetail.ShowFooter = False
                Me.gvPOSourceDetail.DataSource = dtPOSourceDetail
                Me.gvPOSourceDetail.DataBind()
                txtOverGroupCategory.Text = dtPOSourceDetail.Rows(0)("Frist_Level_Category")
            Else
                Me.gvPOSourceDetail.DataSource = dtPOSourceDetail
                Me.gvPOSourceDetail.DataBind()
                txtOverGroupCategory.Text = dtPOSourceDetail.Rows(0)("Frist_Level_Category")
            End If
        End If
    End Sub
    Public Sub fillGVgvPOpaymentTerm(ByVal dtpaymentTerm As DataTable)
        Dim POID As Integer = 0

        If Request.QueryString("POID") = String.Empty Or Request.QueryString("POID") Is Nothing Then
            POID = 0
        Else
            POID = Convert.ToInt32(Request.QueryString("POID"))
        End If

        Dim rst As Result = POBO.GetPOSpecialPaymentTermDetailData(POID)

        If Convert.ToBoolean(rst.IsSuccessful) Then
            Me.gvSpecialTerms.Visible = True
            If (dtpaymentTerm.Rows.Count = 0) Then
                Dim dr As DataRow = dtpaymentTerm.NewRow
                dr("Special_Terms_ID") = 1
                dr("Special_Terms") = Nothing
                dr("Checked") = Convert.ToBoolean(0)
                dr("tEnabled") = Convert.ToBoolean(1)
                dtpaymentTerm.Rows.Add(dr)
                dtpaymentTerm.AcceptChanges()
                Me.gvSpecialTerms.DataSource = dtpaymentTerm
                Me.gvSpecialTerms.DataBind()
                Me.gvSpecialTerms.Rows(0).Visible = False
                Me.gvSpecialTerms.Rows(0).Controls.Clear()
                Me.gvSpecialTerms.Rows(0).Cells.Clear()
            Else
                Me.gvSpecialTerms.DataSource = rst.ResultSet.Tables(0)
                If ((ddlPreparedBy.SelectedValue = User.Identity.Name) And ((Request.QueryString("OperationMode") = "Add") Or (Request.QueryString("OperationMode") = "Edit"))) Then
                    Me.gvSpecialTerms.ShowFooter = False
                Else
                    Me.gvSpecialTerms.ShowFooter = False
                End If

                Session((txtTransactionID.Text.Trim + "POSpecialPaymentTermsDetail")) = rst.ResultSet.Tables(0)
                Me.gvSpecialTerms.DataBind()
                Dim index As Integer = 0

                While (index < rst.ResultSet.Tables(0).Rows.Count)

                    If (rst.ResultSet.Tables(0).Rows(index)("Checked").ToString = "1") Then
                        txtSpecialPaymentTerms.Text = (txtSpecialPaymentTerms.Text + (rst.ResultSet.Tables(0).Rows(index)("Special_Terms").ToString + ","))
                    End If

                    index = (index + 1)

                End While

            End If

            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message.ToString
        End If

    End Sub
    Private Sub GenerateEmailPDF(ByVal Transaction_ID As String)

        'Dim fPath = "D:\Abc.txt"
        'Dim afile As New IO.StreamWriter(fPath, True)
        Dim rst As Result
        Dim FooterText = "", Logo1 = "", Logo2 As String = ""
        Try
            Dim reportPath As String
            reportPath = Server.MapPath("~/Procurement/Reports/POReport.rpt")
            'End If
            rptDocument = New ReportDocument()
            rptDocument.Load(reportPath)

            Dim POBO As PurchaseOrderBusinessObject = New PurchaseOrderBusinessObject()
            rst = POBO.GetPOEmailPdfReport(Transaction_ID)

            If rst.IsSuccessful Then
                If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Error: The selected PO is invalid or cancelled!"
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                End If

                Dim TransactionID = rst.ResultSet.Tables(0).Rows(0)("Transaction_ID")
                rst.ResultSet.Tables(0).TableName = "SP_PURCHASE_ORDER_MASTER_GET_REPORT"
                rst.ResultSet.Tables(1).TableName = "SP_PURCHASE_ORDER_SOURCE_DETAIL_GET_REPORT"
                rst.ResultSet.Tables(2).TableName = "SP_PURCHASE_ORDER_ITEM_DETAIL_GET_REPORT"
                rst.ResultSet.Tables(3).TableName = "SP_PURCHASE_ORDER_OUTSOURCE_SERVICE_DETAIL_GET_REPORT"
                rst.ResultSet.Tables(4).TableName = "SP_PURCHASE_ORDER_PAYMENT_TERMS_DETAIL_GET_REPORT"
                rst.ResultSet.Tables(5).TableName = "SP_PURCHASE_ORDER_PAYMENT_TERMS_GET_REPORT"
                rst.ResultSet.Tables(6).TableName = "SP_PURCHASE_ORDER_SPECIAL_PAYMENT_TERMS_GET_REPORT"
                rptDocument.SetDataSource(rst.ResultSet)

                Dim CrExportOptions As ExportOptions
                Dim CrDiskFileDestinationOptions As New DiskFileDestinationOptions()
                Dim CrFormatTypeOptions As New PdfRtfWordFormatOptions()
                Dim FileName = "P2P_PO_"

                Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                'Dim path = Server.MapPath("~/Procurement/PurchaseOrderPdfReport/")

                Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                path += IIf(companyid = 1, "PSL/PurchaseOrderPdfReport/", "HHL/PurchaseOrderPdfReport/")

                'CrDiskFileDestinationOptions.DiskFileName = Server.MapPath("~/Procurement/PuchaseOrderPdfReport/" + FileName + TransactionID + ".pdf")
                If Directory.Exists(path) Then

                    CrDiskFileDestinationOptions.DiskFileName = (path + FileName + Transaction_ID + ".pdf")

                    CrExportOptions = rptDocument.ExportOptions

                    With CrExportOptions

                        .ExportDestinationType = ExportDestinationType.DiskFile

                        .ExportFormatType = ExportFormatType.PortableDocFormat

                        .DestinationOptions = CrDiskFileDestinationOptions

                        .FormatOptions = CrFormatTypeOptions

                    End With
                    'afile.WriteLine("Start Export")
                    rptDocument.Export()
                    'afile.WriteLine("END Export")
                End If

                Me.lblerror.Text = ""
                Me.rptDocument.Close()
                Me.rptDocument.Dispose()
            Else
                Me.lblerror.Text = rst.Message
                Me.lblerror.Visible = True
                Me.rptDocument.Close()
                Me.rptDocument.Dispose()
            End If

        Catch ex As Exception
            'afile.WriteLine(ex.InnerException)
            'afile.WriteLine(ex.Message)
            'afile.WriteLine(ex.ToString)
            'afile.Close()

            Me.lblerror.Text = ex.ToString
            Me.rptDocument.Close()
            Me.rptDocument.Dispose()
        End Try
    End Sub
    Public Sub fillGVClosureAttachmentDetail(ByVal dtPOClosureAttachment As DataTable)

        Dim rst As Result = POBO.GetAttachmentDetailData(ViewState("POID"))

        Me.gvClosureAttachment.Visible = True
        If dtPOClosureAttachment.Rows.Count = 0 Then

            dtPOClosureAttachment.Rows.Add(dtPOClosureAttachment.NewRow())
            Me.gvClosureAttachment.DataSource = dtPOClosureAttachment

            Me.gvClosureAttachment.DataBind()
            Me.gvClosureAttachment.Rows(0).Visible = False
            Me.gvClosureAttachment.Rows(0).Controls.Clear()
            Me.gvClosureAttachment.Rows(0).Cells.Clear()
        Else
            Me.gvClosureAttachment.DataSource = dtPOClosureAttachment
            Me.gvClosureAttachment.DataBind()
            gvClosureAttachment.ShowFooter = True
        End If

        ViewState("POAttachmentDetailID") = dtPOClosureAttachment.Rows(dtPOClosureAttachment.Rows.Count - 1)("PO_Attachment_Detail_ID")

        If ViewState("POAttachmentDetailID").ToString() = "" Then
            ViewState("POAttachmentDetailID") = 0
        End If

    End Sub
    Public Sub fillGVAttachmentDetail(ByVal dtPOAttachment As DataTable)

        Dim rst As Result = POBO.GetAttachmentDetailData(ViewState("POID"))

        Me.gvAttachmentDetail.Visible = True
        If dtPOAttachment.Rows.Count = 0 Then

            dtPOAttachment.Rows.Add(dtPOAttachment.NewRow())
            Me.gvAttachmentDetail.DataSource = dtPOAttachment

            Me.gvAttachmentDetail.DataBind()
            Me.gvAttachmentDetail.Rows(0).Visible = False
            Me.gvAttachmentDetail.Rows(0).Controls.Clear()
            Me.gvAttachmentDetail.Rows(0).Cells.Clear()
        Else
            Me.gvAttachmentDetail.DataSource = dtPOAttachment
            Me.gvAttachmentDetail.DataBind()
            gvAttachmentDetail.ShowFooter = True
        End If

        ViewState("POAttachmentDetailID") = dtPOAttachment.Rows(dtPOAttachment.Rows.Count - 1)("PO_Attachment_Detail_ID")

        If ViewState("POAttachmentDetailID").ToString() = "" Then
            ViewState("POAttachmentDetailID") = 0
        End If

    End Sub
    Public Sub fillGVgvpaymentTerm(ByVal dtpaymentTerm As DataTable)

        Dim rst As Result

        rst = POBO.GetPopaymentTermDetailData(ViewState("POID"), hdnSupplierId.Value, chkShowNonCataloguePR.Checked)

        If rst.IsSuccessful Then
            Me.gvpaymentTerm.Visible = True

            If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                Dim dr As DataRow = dtpaymentTerm.NewRow()

                dr("GeneralTermID") = +1
                dr("PO_Payment_Term_Description") = Nothing
                dr("Checked") = 0
                dr("tEnabled") = 1

                dtpaymentTerm.Rows.Add(dr)
                dtpaymentTerm.AcceptChanges()
                Me.gvpaymentTerm.DataSource = dtpaymentTerm
                Me.gvpaymentTerm.ShowFooter = True
                Me.gvpaymentTerm.DataBind()
                Me.gvpaymentTerm.Rows(0).Visible = False
                Me.gvpaymentTerm.Rows(0).Controls.Clear()
                Me.gvpaymentTerm.Rows(0).Cells.Clear()

            Else
                Me.gvpaymentTerm.DataSource = rst.ResultSet.Tables(0)
                gvpaymentTerm.ShowFooter = True

                Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail") = rst.ResultSet.Tables(0)
                Me.gvpaymentTerm.DataBind()

                Dim index As Integer = 0
                Do While (index < rst.ResultSet.Tables(0).Rows.Count)
                    If rst.ResultSet.Tables(0).Rows(index)("Checked") = "1" Then
                        txtPaymentTerm.Text = txtPaymentTerm.Text + rst.ResultSet.Tables(0).Rows(index)("PO_Payment_Term_Description").ToString + ","
                    End If
                    index = (index + 1)
                Loop

            End If

            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
        End If

    End Sub
    Public Sub fillGVgvpaymentTermOnCatalogue(ByVal dtpaymentTerm As DataTable)


        Me.gvpaymentTerm.Visible = True


        Me.gvpaymentTerm.DataSource = dtpaymentTerm
        gvpaymentTerm.ShowFooter = True

        Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail") = dtpaymentTerm
        Me.gvpaymentTerm.DataBind()

        Dim index As Integer = 0
        Do While (index < dtpaymentTerm.Rows.Count)
            If dtpaymentTerm.Rows(index)("Checked") = "1" Then
                txtPaymentTerm.Text = txtPaymentTerm.Text + dtpaymentTerm.Rows(index)("PO_Payment_Term_Description").ToString + ","
            End If
            index = (index + 1)
        Loop


        Me.lblerror.Text = ""

    End Sub
    Protected Function GetMDYDate(ByVal dt As String) As DateTime
        Dim sp() As String = dt.Split("/")
        Return DateTime.Parse(sp(1) + "/" + sp(0) + "/" + sp(2))
    End Function
    Protected Function GetYMDDate(ByVal dt As String) As String
        Dim sp() As String = dt.Split("/")
        Return sp(2) + "-" + sp(1) + "-" + sp(0)
    End Function
    Public Function fillddlPOAttachmentType() As DataTable
        Return CType(Session("POAttachmentTypeTable"), DataTable)
    End Function
    Public Function fillddlItems() As DataTable
        Return CType(Session(Me.txtTransactionID.Text + "ItemName"), DataTable)
    End Function
    Function fillddlGst() As DataTable

        Dim rst As Result = _objReceiptDetail.GetTaxValuesData(txtBranch_ID.Text)
        Dim _dt As DataTable = (rst.ResultSet.Tables(0))

        Session("Gst") = _dt

        Return CType(Session("Gst"), DataTable)

    End Function
    Private Sub showHidePaymentTermsText()

        If ddlPaymentTerms.SelectedValue = PaymentTerms.ADVPayment Or ddlPaymentTerms.SelectedValue = PaymentTerms.Other Then  ' if type is "Other" / "Advance"
            txtPaymentTerms.Visible = True
        Else
            txtPaymentTerms.Visible = False
            txtPaymentTerms.Text = ""
        End If

        ' Enable / Disable based on dd
        If ddlPaymentTerms.Enabled Then
            txtPaymentTerms.Enabled = True
        Else
            txtPaymentTerms.Enabled = False
        End If

    End Sub

#End Region

#Region "Events"

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        POBO = New PurchaseOrderBusinessObject
        AMRBO = New AdministrativeMaterialRequestBusinessObject
        _objReceiptDetail = New Receipt_Detail
        Master.FindControl("MenuPlaceHolder").Visible = True

        If Not Page.IsPostBack Then

            hdnPOSD.Value = False
            hdnPOPTD.Value = False

            Session("UserName") = User.Identity.Name
            If Session("UserRights") Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRightsNew(User.Identity.Name)

                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("UserRights") = rst.ResultSet.Tables(0)
                        Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                        Session("UserType") = rst.ResultSet.Tables(1).Rows(0)("UserType")

                    Else
                        Response.Redirect("../../default4.aspx", True)
                    End If
                End If
            Else
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRightsNew(User.Identity.Name)

                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("UserRights") = rst.ResultSet.Tables(0)
                        Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                        Session("UserType") = rst.ResultSet.Tables(1).Rows(0)("UserType")
                    Else
                        Response.Redirect("../../default4.aspx", True)
                    End If
                End If
            End If

            If UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanView") = False Then
                Response.Redirect("../../default4.aspx", True)
            End If

            Me.SetControlsEnableStatus(False)
            Me.SetSignatoriesEnableStatus(False)

            'Page.Form.Attributes.Add("enctype", "multipart/form-data")

            If Session("UserType") = "E" Then
                If Request.QueryString("OperationMode") = "Add" Then
                    gvAttachmentDetail.Columns(1).Visible = False
                    gvAttachmentDetail.Columns(2).Visible = False
                    ddlStatus.Visible = False
                    lblStatus.Visible = False
                    Me.rbIsApprovedBySupplier.Visible = False
                    If Not Me.ddlPreparedBy.Items.Count > 0 Then

                        If UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanPrepare") Then
                            Me.ddlPreparedBy.Items.Clear()
                            Me.ddlPreparedBy.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
                            Me.txtPreparedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
                            Me.ddlPreparedBy.Enabled = True
                            Me.txtTransactionDate.Text = Format(DateTime.Now, "dd/MM/yyyy")

                            SetControlsEnableStatus(True)
                            Dim rnd As New Random()
                            Me.txtTransactionID.Text = "newPO" + rnd.Next(1000, 99999999).ToString()
                            Session(txtTransactionID.Text.Trim + "POSourceDetailTable") = CreatePOSourceDetailTable()

                            Session(txtTransactionID.Text.Trim + "PoSpecialPaymentTermsDetail") = CreatePOTermsandConditionsTable()
                            Me.fillGVgvPOpaymentTerm(Session(txtTransactionID.Text.Trim + "PoSpecialPaymentTermsDetail"))

                            LoadStartupData()
                            Dim _dtTemp As New DataTable
                            Session(txtTransactionID.Text.Trim + "POItemDetailTable") = _dtTemp
                            Session(txtTransactionID.Text.Trim + "POServiceDetailTable") = _dtTemp
                            ViewState("AMRTransactionID") = Session("AMRTransactionID")

                            Dim rst As Result = POBO.GetSUpplierDetail()
                            If rst.IsSuccessful Then
                                If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                                    lblerror.Text = Session("AMRTransactionID").Substring(0, 12).Trim() & " is invalid or cancelled."
                                    Exit Sub
                                Else
                                    lblerror.Visible = False
                                    lblerror.Text = ""
                                    ViewState("Supplier_Code") = rst.ResultSet.Tables(0).Rows(0)("Supplier_Code")
                                End If
                            End If

                            Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = CreateAMRAttachmentDetailTable()
                            Me.fillGVAttachmentDetail(Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"))

                        Else
                            ' No Prepare right
                            Response.Write("<Script Language=JavaScript>alert('You aren't allowed to create a PO!')</Script>")
                            Response.Write("<Script Language=JavaScript>parent.location.href='../../default4.aspx'</Script>")
                        End If
                    End If
                End If
            End If

            If Request.QueryString("OperationMode") = "Edit" Then
                Dim rst As Result
                Dim _ID As String
                gvAttachmentDetail.Columns(1).Visible = False
                gvAttachmentDetail.Columns(2).Visible = False
                'lbtnRef.Visible = True
                ' HA added a button for supplier print
                hideFieldsForSupplier()

                _TransactionID = Request.QueryString("POTransactionID")

                If _TransactionID <> Nothing Then
                    rst = Me.POBO.GetPOData(Me._TransactionID, AppUtility.GetEmployeeName)
                    _POID = rst.ResultSet.Tables(0).Rows(0)("Purchase_Order_ID")
                ElseIf _TransactionID = Nothing Then
                    rst = Me.POBO.GetPOData(CType(Request.QueryString("POID"), Long), AppUtility.GetEmployeeName)
                    _ID = CType(Request.QueryString("POID"), String)
                End If

                If Session("UserType") = "S" And User.Identity.Name = Request.QueryString("SentTo") Then

                    Me.btnLoadItems.Visible = False
                    Me.chkSendToVendor.Visible = False
                    Me.rbIsApprovedBySupplier.Visible = True
                    Me.chkShowNonCataloguePR.Enabled = False
                    Me.gvAttachmentDetail.ShowFooter = False
                    Me.gvSpecialTerms.ShowFooter = False
                    Me.gvpaymentTerm.Enabled = False
                    Me.btnSubmit.Visible = True
                    pnlSourceDetail.Visible = False
                    '  mainPanel.Visible = False
                    pnlRouting.Visible = False
                    '  pnlgvAttachmentDetail.Visible = False
                    pnlCollapsible_SourceDetail.Visible = False
                    Me.lblSuppAck.Visible = True
                    Me.gvPOItemDetail.Columns(15).Visible = False
                    Me.btnSendBackSupplier.Visible = True
                    Me.lblAcceptanceDate.Visible = True
                    Me.lblAcceptanceDate.Text = "Date: " + String.Format("{0:dd/MM/yyyy hh:mm tt}", rst.ResultSet.Tables(0).Rows(0)("IsSupplierApprovedDate"))

                End If

                If rst.IsSuccessful Then
                    Me.LoadStartupData()
                    Me.LoadPOData(rst.ResultSet)
                    If (Not Request.QueryString("SentTo") = User.Identity.Name) Or Session("UserType") = "S" Then
                        Me.SetControlsEnableStatus(False)

                    ElseIf (ViewState("PreparedByID") = User.Identity.Name) And Session("UserType") = "E" And rst.ResultSet.Tables(0).Rows(0)("Status_ID") <> 3 Then

                        Me.SetControlsEnableStatus(True)
                        Me.btnLoadItems.Visible = True
                        Me.btnCalculate.Visible = True
                        If ddlPRType.SelectedValue = AMRTypeMaster.CER And ddlPreparedBy.SelectedValue = Request.QueryString("SentTo") And Session("UserType") = "E" And ddlPreparedBy.SelectedValue = User.Identity.Name Then
                            ddlCERType.Enabled = True
                        End If
                        'Me.txtSupplier.Enabled = True
                        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = rst.ResultSet.Tables(9)

                    ElseIf (ViewState("PreparedByID") <> User.Identity.Name) And Session("UserType") = "E" Then

                        Me.SetControlsEnableStatus(False)
                        Me.gvPOSourceDetail.Columns(0).Visible = False
                        Me.gvPOSourceDetail.Columns(1).Visible = True
                        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = CreateAMRAttachmentDetailTable()
                        'hussain code for cer type Aug-22
                        ddlCERType.Enabled = False 'disabled for edit
                    End If

                    If Not ViewState("isForwardOnly") = 1 Then
                        If Session("UserType") = "E" Then
                            LoadSignatories()
                        ElseIf Session("UserType") = "S" Then
                            If rbIsApprovedBySupplier.SelectedValue <> "" Then
                                If rbIsApprovedBySupplier.SelectedValue = True Or rbIsApprovedBySupplier.SelectedValue = False Then
                                    btnSubmit.Visible = False
                                    btnSendBackSupplier.Visible = False
                                End If
                            End If
                        End If
                    End If
                End If
                ddlPRType.Enabled = False

                Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = CreateAMRAttachmentDetailTable()
                Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = rst.ResultSet.Tables(9)
                Me.fillGVAttachmentDetail(Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"))

                If Request.QueryString("SentTo") <> User.Identity.Name Then
                    SetControlsEnableStatus(False)

                End If
            End If
        End If
    End Sub
    Public Function CreateAMRAttachmentDetailTable() As DataTable

        Dim dt As New DataTable
        dt.Columns.Add("PO_Attachment_Detail_ID")
        dt.Columns.Add("Purchase_Order_ID")
        dt.Columns.Add("PO_Attachment_Type_ID")
        dt.Columns.Add("PO_Attachment_Type_Name")
        dt.Columns.Add("Attachment")
        dt.Columns.Add("Attachment_Ref_No")
        dt.Columns.Add("Is_Supplier_Show")
        Return dt


    End Function
    Public Function CreatePOClosureAttachmentDetailTable() As DataTable

        Dim dt As New DataTable
        dt.Columns.Add("PO_Attachment_Detail_ID")
        dt.Columns.Add("Purchase_Order_ID")
        dt.Columns.Add("PO_Attachment_Type_ID")
        dt.Columns.Add("PO_Attachment_Type_Name")
        dt.Columns.Add("Attachment")
        dt.Columns.Add("Attachment_Ref_No")
        Return dt

    End Function
    Public Function CreatePoTermDetailTable() As DataTable

        Dim dt As New DataTable
        dt.Columns.Add("GeneralTermID")
        dt.Columns.Add("PO_Payment_Term_Description")
        dt.Columns.Add("Checked")
        dt.Columns.Add("tEnabled")
        Return dt


    End Function
    Protected Sub LoadPOData(ByVal ds As DataSet)
        If ds.Tables(0).Rows.Count > 0 Then
            ViewState("POID") = ds.Tables(0).Rows(0)("Purchase_Order_ID")
            Me.txtTransactionID.Text = ds.Tables(0).Rows(0)("Transaction_ID")
            Me.txtTransactionID.Visible = True
            Me.lblPOiD.Visible = True
            Me.txtImportRefNo.Text = ds.Tables(0).Rows(0)("Import_Ref_No")
            Me.txtVersion.Text = ds.Tables(0).Rows(0)("Version")
            If (txtVersion.Text > 1) Then
                lblVersion.Visible = True
                txtVersion.Visible = True
            End If
            Me.txtTransactionDate.Text = Format(ds.Tables(0).Rows(0)("Transaction_Date"), "dd/MM/yyyy")
            Me.txtSupplier.Text = ds.Tables(0).Rows(0)("Supplier_Name")
            Me.ddlCurrency.SelectedValue = ds.Tables(0).Rows(0)("Currency_ID")
            Me.txtDeliveryDate.Text = Format(ds.Tables(0).Rows(0)("Delivery_Date"), "dd/MM/yyyy")
            Me.txtPOTime.Text = "10:00"
            Me.txtComment.Text = ds.Tables(0).Rows(0)("Comment") ''commnent by zubaid for duplication of comment feild

            Me.txtContactPerson.Text = ds.Tables(0).Rows(0)("Contact_Person")
            Me.txtAddress.Text = ds.Tables(0).Rows(0)("Address1")
            Me.txtContactNo.Text = ds.Tables(0).Rows(0)("Phone_No")
            Me.txtEmail.Text = ds.Tables(0).Rows(0)("Email")
            Me.txtSalesTaxNo.Text = ds.Tables(0).Rows(0)("Sales_Tax_No")
            Me.txtNTNNo.Text = ds.Tables(0).Rows(0)("NTR_No")
            Me.hdnSupplierId.Value = ds.Tables(0).Rows(0)("Supplier_ID")
            Me.txtPOTime.Text = ds.Tables(0).Rows(0)("Delivery_Time")

            If ddlPreparedBy.SelectedValue = User.Identity.Name Then

                If ds.Tables(0).Rows(0)("Competitive_Bidding_ID") = "6" Then
                    Me.ddlCompetitiveBidding.SelectedIndex = 0
                Else
                    Me.ddlCompetitiveBidding.SelectedValue = ds.Tables(0).Rows(0)("Competitive_Bidding_ID")
                End If

                If ds.Tables(0).Rows(0)("Delivery_Terms_ID") = "13" Then
                    Me.ddlDeliveryTerms.SelectedIndex = 0
                Else
                    Me.ddlDeliveryTerms.SelectedValue = ds.Tables(0).Rows(0)("Delivery_Terms_ID")
                End If

                If ds.Tables(0).Rows(0)("RFQType_ID") = "3" Then
                    Me.ddlRFQType.SelectedIndex = 0
                Else
                    Me.ddlRFQType.SelectedValue = ds.Tables(0).Rows(0)("RFQType_ID")
                End If

            ElseIf ddlPreparedBy.SelectedValue <> User.Identity.Name Then

                Me.ddlCompetitiveBidding.SelectedValue = ds.Tables(0).Rows(0)("Competitive_Bidding_ID")
                Me.ddlDeliveryTerms.SelectedValue = ds.Tables(0).Rows(0)("Delivery_Terms_ID")
                Me.ddlRFQType.SelectedValue = ds.Tables(0).Rows(0)("RFQType_ID")

            End If

            Me.ddlPaymentTerms.SelectedValue = ds.Tables(0).Rows(0)("Payment_Terms_ID")

            If ds.Tables(0).Columns.Contains("Payment_Terms_Description") And Not IsDBNull(ds.Tables(0).Rows(0)("Payment_Terms_Description")) Then 'HA added code for Payment_Terms_Description 22-Aug-22
                Me.txtPaymentTerms.Text = ds.Tables(0).Rows(0)("Payment_Terms_Description")
                showHidePaymentTermsText()
            End If


            If Not IsDBNull(ds.Tables(0).Rows(0)("RFQ_Date")) Then
                Me.txtRFQDate.Text = Format(ds.Tables(0).Rows(0)("RFQ_Date"), "dd/MM/yyyy")
            End If

            ddlPRType.SelectedValue = ds.Tables(0).Rows(0)("AMR_TYPE_ID")
            ExpenditureTypeName.Text = ds.Tables(0).Rows(0)("Expenditure_Type_Name")
            txtExpenseType.Text = ds.Tables(0).Rows(0)("Expenditure_Type_Name") + ","
            ItemTypeID.Text = ds.Tables(0).Rows(0)("Expenditure_Type_ID")
            Budgeted.Checked = ds.Tables(0).Rows(0)("Is_Budgeted")
            txtBudgeted.Text = IIf(ds.Tables(0).Rows(0)("Is_Budgeted") = True, "Budgeted,", "Non-Budgeted,")
            txtBranch_ID.Text = ds.Tables(0).Rows(0)("Branch_ID")
            lblOwn_Branch_ID.Text = ds.Tables(0).Rows(0)("Branch_ID")
            Prepare_By_Employee_ID.Text = ds.Tables(0).Rows(0)("Prepare_By_Employee_ID")
            IsthislastApproval.Checked = ds.Tables(0).Rows(0)("Is_last_Approval")
            chkIsClosed.Checked = ds.Tables(0).Rows(0)("Is_Closed")
            txtPaymentTerm.Text = ds.Tables(0).Rows(0)("Payment_term_Details") + ","
            txtCatalogue.Text = IIf(ds.Tables(0).Rows(0)("Is_Catalogue") = 1, "Catalogue,", "Non-Catalogue")
            txtOverGroupCategory.Text = ds.Tables(0).Rows(0)("over_Group_Category_ID")
            txtDepartment_ID.Text = ds.Tables(0).Rows(0)("PR_Department_ID")
            ExpenditureTypeName.Visible = True
            lblExpenditureType.Visible = True
            lblIscatalogue.Visible = True
            rdbListedItems1.Visible = True
            rdbUnListedItems2.Visible = True
            ddlPRType.Visible = True

            ddlPRType.Enabled = False
            lblPoType.Visible = True
            lblBudgeted.Visible = True
            Budgeted.Visible = True
            txtPRType.Text = ddlPRType.SelectedItem.Text + ","
            'hussain code for cer type Aug-22
            ' for CER type

            If ddlPRType.SelectedValue = AMRTypeMaster.CER Then
                'hussain ali : code for generating cer type dd
                'PopulateCERTypeDD()
                GetCERType(ds.Tables(0).Rows(0)("CER_Type_Id"))
            End If

            'Dim cerType As Integer
            'cerType = 0
            'If ds.Tables(0).Columns.Contains("CER_Type_Id") Then
            '    cerType = ds.Tables(0).Rows(0)("CER_Type_Id")
            'End If

            'GetCERType(cerType)

            If chkIsClosed.Checked = False And IsthislastApproval.Checked = True Then
                Me.rfvImportRefNo.Enabled = False
                btnSaveasDraft.Visible = False
            End If

            If chkIsClosed.Checked = True And IsthislastApproval.Checked = True Then
                If ds.Tables(12).Rows.Count > 0 Then

                    pnlCollapsible_AttachmentClosure.Visible = True
                    pnlCollapsible_AttachmentClosureHeader.Visible = True

                    Session(txtTransactionID.Text.Trim + "PoClosureAttachmentDetail") = CreatePOClosureAttachmentDetailTable()

                    Session(txtTransactionID.Text.Trim + "PoClosureAttachmentDetail") = ds.Tables(12)

                    Me.fillGVClosureAttachmentDetail(ds.Tables(12))
                    gvClosureAttachment.FooterRow.Visible = False
                    gvClosureAttachment.Columns(0).Visible = False

                End If
            End If


            txtTransaction_ID.Text = ds.Tables(0).Rows(0)("Transaction_IDs")
            If ds.Tables(0).Rows(0)("Is_Catalogue") = True Then
                rdbListedItems1.Checked = True
                gvAttachmentDetail.Visible = False
                chkShowNonCataloguePR.Checked = False

            ElseIf ds.Tables(0).Rows(0)("Is_Catalogue") = False Then
                rdbUnListedItems2.Checked = True
                gvAttachmentDetail.Visible = True
                chkShowNonCataloguePR.Checked = True
            End If

            If IsDBNull(ds.Tables(0).Rows(0)("IsSupplierApproved")) = True Then
                If Session("UserType") = "S" Then
                    '  lblSupplier.Enabled = True
                    rbIsApprovedBySupplier.Enabled = True
                Else
                    ' lblSupplier.Enabled = False
                    rbIsApprovedBySupplier.Enabled = False
                    Me.lblSuppAck.Visible = False
                    Me.lblAcceptanceDate.Visible = False

                End If
            Else
                Me.lblSuppAck.Visible = True
                rbIsApprovedBySupplier.Enabled = False
                Me.lblAcceptanceDate.Visible = True
                Me.lblAcceptanceDate.Text = "Date: " + String.Format("{0:dd/MM/yyyy hh:mm tt}", ds.Tables(0).Rows(0)("IsSupplierApprovedDate"))
                rbIsApprovedBySupplier.Enabled = False
                rbIsApprovedBySupplier.SelectedValue = IIf(ds.Tables(0).Rows(0)("IsSupplierApproved") = True, True, False)

            End If

            If rbIsApprovedBySupplier.Enabled = False Then
                Me.chkSendToVendor.Enabled = False
            End If

            If Not ds.Tables(0).Rows(0).IsNull(("Deliver_To")) Then
                Me.lblInitiatorPhoneNo.Text = IIf(ds.Tables(0).Rows(0).IsNull("InitiatorPhone"), "", ds.Tables(0).Rows(0)("InitiatorPhone"))
            End If
            Me.hdnSupplierUserID.Value = IIf(ds.Tables(0).Rows(0).IsNull("User_ID"), String.Empty, ds.Tables(0).Rows(0)("User_ID"))
            Me.ddlStatus.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("Status_ID"), 1, ds.Tables(0).Rows(0)("Status_ID"))
            txtTotalValue.Visible = False
            txtGrossValue.Visible = False
            Me.txtTotalValue.Text = String.Format("{0:#,##0.##}", ds.Tables(0).Rows(0)("Total_Amount"))
            Me.txtGrossValue.Text = String.Format("{0:N}", ds.Tables(0).Rows(0)("Total_Amount"))
            txtDeliveryDate.Enabled = False
            txtPOTime.Enabled = False

            If Not IsDBNull(ds.Tables(0).Rows(0)("Prepared_By_ID")) Then
                ViewState("PreparedByID") = ds.Tables(0).Rows(0)("Prepared_By_ID")

                Me.ddlPreparedBy.Items.Clear()
                Me.ddlPreparedBy.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Prepared_EMP_Name"), ds.Tables(0).Rows(0)("Prepared_By_ID")))
                Me.txtPreparedDate.Text = Format(ds.Tables(0).Rows(0)("Prepared_Date"), "dd/MM/yyyy hh:mm tt")
                hdnEmployeeEmail.Value = ds.Tables(0).Rows(0)("EmployeeEmail")
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Modified_By_ID")) And IsDBNull(ds.Tables(0).Rows(0)("Modified_Emp_Name")) Then
                Me.ddlModifiedBy.Items.Clear()
                Me.ddlModifiedBy.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Modified_Emp_Name"), ds.Tables(0).Rows(0)("Modified_By_ID")))
                Me.txtModifiedDate.Text = Format(ds.Tables(0).Rows(0)("Modified_Date"), "dd/MM/yyyy hh:mm tt")
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Status_Changed_By_ID")) Then
                Me.ddlStatusChangedBy.Items.Clear()
                Me.ddlStatusChangedBy.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Status_Changed_Emp_Name"), ds.Tables(0).Rows(0)("Status_Changed_By_ID")))
                Me.txtStatusChangedDate.Text = Format(ds.Tables(0).Rows(0)("Status_Changed_Date"), "dd/MM/yyyy hh:mm tt")
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved1_By_ID")) Then
                Me.ddlApproved1By.Items.Clear()
                Me.ddlApproved1By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved1_EMP_Name"), ds.Tables(0).Rows(0)("Approved1_By_ID")))
                Me.txtApproved1Date.Text = Format(ds.Tables(0).Rows(0)("Approved1_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsApproved1.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved1"), "", IIf(ds.Tables(0).Rows(0)("IsApproved1").ToString = "True", 1, 0))
                Me.ddlApproved1By.Visible = True
                Me.ddlApproved1By.Enabled = False
                Me.txtApproved1Date.Visible = True
                Me.txtApproved1Date.Enabled = False
                Me.ddlIsApproved1.Visible = True
                ddlIsApproved1.Enabled = False
                Me.lblApprovedBy1PM.Visible = True
                Me.lblApprovedBy1PM.Text = "Approval 1 By " + ds.Tables(0).Rows(0)("Designation_Approval_1")
            Else
                Me.lblApprovedBy1PM.Text = "Approval 1 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved2_By_ID")) Then
                Me.ddlApproved2By.Items.Clear()
                Me.ddlApproved2By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved2_EMP_Name"), ds.Tables(0).Rows(0)("Approved2_By_ID")))
                Me.txtApproved2Date.Text = Format(ds.Tables(0).Rows(0)("Approved2_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsApproval2.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved2"), "", IIf(ds.Tables(0).Rows(0)("IsApproved2").ToString = "True", 1, 0))
                Me.ddlApproved2By.Visible = True
                Me.txtApproved2Date.Visible = True
                Me.txtApproved2Date.Enabled = False
                Me.ddlIsApproval2.Visible = True
                Me.lblApproval2HOD.Visible = True
                Me.lblApproval2HOD.Text = "Approval 2 By " + ds.Tables(0).Rows(0)("Designation_Approval_2")
            Else
                Me.lblApproval2HOD.Text = "Approval 2 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved3_By_ID")) Then
                Me.ddlApproved3By.Items.Clear()
                Me.ddlApproved3By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved3_EMP_Name"), ds.Tables(0).Rows(0)("Approved3_By_ID")))
                Me.txtApproved3Date.Text = Format(ds.Tables(0).Rows(0)("Approved3_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsApproval3.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved3"), "", IIf(ds.Tables(0).Rows(0)("IsApproved3").ToString = "True", 1, 0))
                Me.ddlApproved3By.Visible = True
                Me.txtApproved3Date.Visible = True
                Me.ddlIsApproval3.Visible = True
                Me.lblApproval3DF.Visible = True
                Me.lblApproval3DF.Text = "Approval 3 By " + ds.Tables(0).Rows(0)("Designation_Approval_3")
            Else
                Me.lblApproval3DF.Text = "Approval 3 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved4_By_ID")) Then
                Me.ddlApproved4By.Items.Clear()
                Me.ddlApproved4By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved4_EMP_Name"), ds.Tables(0).Rows(0)("Approved4_By_ID")))
                Me.txtApproved4Date.Text = Format(ds.Tables(0).Rows(0)("Approved4_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsApproval4.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved4"), "", IIf(ds.Tables(0).Rows(0)("IsApproved4").ToString = "True", 1, 0))
                Me.ddlApproved4By.Visible = True
                Me.txtApproved4Date.Visible = True
                Me.ddlIsApproval4.Visible = True
                Me.lblApproval4GM.Visible = True
                Me.lblApproval4GM.Text = "Approval 4 By " + ds.Tables(0).Rows(0)("Designation_Approval_4")
            Else
                Me.lblApproval4GM.Text = "Approval 4 By " + AppUtility.GetEmployeeDesignation()

            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved5_By_ID")) Then
                Me.ddlApproved5By.Items.Clear()
                Me.ddlApproved5By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved5_EMP_Name"), ds.Tables(0).Rows(0)("Approved5_By_ID")))
                Me.txtApproved5Date.Text = Format(ds.Tables(0).Rows(0)("Approved5_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsApproval5.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved5"), "", IIf(ds.Tables(0).Rows(0)("IsApproved5").ToString = "True", 1, 0))
                Me.ddlApproved5By.Visible = True
                Me.txtApproved5Date.Visible = True
                Me.ddlIsApproval5.Visible = True
                Me.lblApproval5.Visible = True
                Me.lblApproval5.Text = "Approval 5 By " + ds.Tables(0).Rows(0)("Designation_Approval_5")
            Else
                Me.lblApproval5.Text = "Approval 5 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved6_By_ID")) Then
                Me.ddlApproved6By.Items.Clear()
                Me.ddlApproved6By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved6_EMP_Name"), ds.Tables(0).Rows(0)("Approved6_By_ID")))
                Me.txtApproved6Date.Text = Format(ds.Tables(0).Rows(0)("Approved6_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsApproval6.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved6"), "", IIf(ds.Tables(0).Rows(0)("IsApproved6").ToString = "True", 1, 0))
                Me.ddlApproved6By.Visible = True
                Me.txtApproved6Date.Visible = True
                Me.ddlIsApproval6.Visible = True
                Me.lblApproval6.Visible = True
                Me.lblApproval6.Text = "Approval 6 By " + ds.Tables(0).Rows(0)("Designation_Approval_6")
            Else
                Me.lblApproval6.Text = "Approval 6 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved7_By_ID")) Then
                Me.ddlApproved7By.Items.Clear()
                Me.ddlApproved7By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved7_EMP_Name"), ds.Tables(0).Rows(0)("Approved7_By_ID")))
                Me.txtApproved7Date.Text = Format(ds.Tables(0).Rows(0)("Approved7_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsApproval7.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved7"), "", IIf(ds.Tables(0).Rows(0)("IsApproved7").ToString = "True", 1, 0))
                Me.ddlApproved7By.Visible = True
                Me.txtApproved7Date.Visible = True
                Me.ddlIsApproval7.Visible = True
                Me.lblApproval7.Visible = True
                Me.lblApproval7.Text = "Approval 7 By " + ds.Tables(0).Rows(0)("Designation_Approval_7")
            Else
                Me.lblApproval7.Text = "Approval 7 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved8_By_ID")) Then
                Me.ddlApproved8By.Items.Clear()
                Me.ddlApproved8By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved8_EMP_Name"), ds.Tables(0).Rows(0)("Approved8_By_ID")))
                Me.txtApproved8Date.Text = Format(ds.Tables(0).Rows(0)("Approved8_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsApproval8.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved8"), "", IIf(ds.Tables(0).Rows(0)("IsApproved8").ToString = "True", 1, 0))
                Me.ddlApproved8By.Visible = True
                Me.txtApproved8Date.Visible = True
                Me.ddlIsApproval8.Visible = True
                Me.lblApproval8.Visible = True
                Me.lblApproval8.Text = "Approval 8 By " + ds.Tables(0).Rows(0)("Designation_Approval_8")
            Else
                Me.lblApproval8.Text = "Approval 8 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved9_By_ID")) Then
                Me.ddlApproved9By.Items.Clear()
                Me.ddlApproved9By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved9_EMP_Name"), ds.Tables(0).Rows(0)("Approved9_By_ID")))
                Me.txtApproved9Date.Text = Format(ds.Tables(0).Rows(0)("Approved9_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsApproval9.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved9"), "", IIf(ds.Tables(0).Rows(0)("IsApproved9").ToString = "True", 1, 0))
                Me.ddlApproved9By.Visible = True
                Me.txtApproved9Date.Visible = True
                Me.ddlIsApproval9.Visible = True
                Me.lblApproval9.Visible = True
                Me.lblApproval9.Text = "Approval 9 By " + ds.Tables(0).Rows(0)("Designation_Approval_9")
            Else
                Me.lblApproval9.Text = "Approval 9 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved10_By_ID")) Then
                Me.ddlApproved10By.Items.Clear()
                Me.ddlApproved10By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved10_EMP_Name"), ds.Tables(0).Rows(0)("Approved10_By_ID")))
                Me.txtApproved10Date.Text = Format(ds.Tables(0).Rows(0)("Approved10_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsApproval10.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved10"), "", IIf(ds.Tables(0).Rows(0)("IsApproved10").ToString = "True", 1, 0))
                Me.ddlApproved10By.Visible = True
                Me.txtApproved10Date.Visible = True
                Me.ddlIsApproval10.Visible = True
                Me.lblApproval10.Visible = True
                Me.lblApproval10.Text = "Approval 10 By " + ds.Tables(0).Rows(0)("Designation_Approval_10")
            Else
                Me.lblApproval10.Text = "Approval 10 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved11_By_ID")) Then
                Me.ddlApproved11By.Items.Clear()
                Me.ddlApproved11By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved11_EMP_Name"), ds.Tables(0).Rows(0)("Approved11_By_ID")))
                Me.txtApproved11Date.Text = Format(ds.Tables(0).Rows(0)("Approved11_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsApproval11.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved11"), "", IIf(ds.Tables(0).Rows(0)("IsApproved11").ToString = "True", 1, 0))
                Me.ddlApproved11By.Visible = True
                Me.txtApproved11Date.Visible = True
                Me.ddlIsApproval11.Visible = True
                Me.lblApproval11.Visible = True
                Me.lblApproval11.Text = "Approval 11 By " + ds.Tables(0).Rows(0)("Designation_Approval_11")
            Else
                Me.lblApproval11.Text = "Approval 11 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved12_By_ID")) Then
                Me.ddlApproved12By.Items.Clear()
                Me.ddlApproved12By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved12_EMP_Name"), ds.Tables(0).Rows(0)("Approved12_By_ID")))
                Me.txtApproved12Date.Text = Format(ds.Tables(0).Rows(0)("Approved12_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsApproval12.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved12"), "", IIf(ds.Tables(0).Rows(0)("IsApproved12").ToString = "True", 1, 0))
                Me.ddlApproved12By.Visible = True
                Me.txtApproved12Date.Visible = True
                Me.ddlIsApproval12.Visible = True
                Me.lblApproval12.Visible = True
                Me.lblApproval12.Text = "Approval 12 By " + ds.Tables(0).Rows(0)("Designation_Approval_12")
            Else
                Me.lblApproval12.Text = "Approval 12 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Session("UserType") = "E" Then
                If UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanEdit") And ViewState("PreparedByID") = User.Identity.Name Then
                    Me.gvPOSourceDetail.ShowFooter = True
                    Me.gvAttachmentDetail.ShowFooter = True
                    Me.gvpaymentTerm.ShowFooter = True
                    Me.gvSpecialTerms.ShowFooter = True

                Else
                    Me.gvPOSourceDetail.ShowFooter = False
                    Me.gvAttachmentDetail.ShowFooter = False
                    Me.chkShowNonCataloguePR.Visible = False
                    Me.gvpaymentTerm.ShowFooter = False
                    Me.gvSpecialTerms.ShowFooter = False

                End If

            End If

            If (Me.IsthislastApproval.Checked = True And chkIsClosed.Checked = False And ds.Tables(0).Rows(0)("Status_ID") <> 3 And ViewState("PreparedByID").ToString() = User.Identity.Name) Then
                chkIsClosed.Enabled = True
                chkIsClosed.Visible = True
                isClosed.Visible = True
            ElseIf (Me.IsthislastApproval.Checked = True And chkIsClosed.Checked = True And ds.Tables(0).Rows(0)("Status_ID") <> 3 And ViewState("PreparedByID").ToString = User.Identity.Name) Then
                chkIsClosed.Enabled = False
                chkIsClosed.Visible = True
                isClosed.Visible = True
                btnSaveasDraft.Visible = False
            Else
                chkIsClosed.Enabled = False
                chkIsClosed.Visible = False
                isClosed.Visible = False
                btnSaveasDraft.Visible = False
            End If

            Dim rst2 As Result = POBO.GetExistsUserInApprovalWorkflowSetup(txtBranch_ID.Text, rdbListedItems1.Checked, Budgeted.Checked, ItemTypeID.Text, ddlPRType.SelectedValue, AppUtility.GetEmployeeID, ViewState("POID"), User.Identity.Name)
            If ViewState("PreparedByID") = User.Identity.Name And rst2.ResultSet.Tables(1).Rows(0)("forupdate") = 1 And User.Identity.Name = Request.QueryString("SentTo") And ds.Tables(0).Rows(0)("Status_ID") <> 3 Then
                
                Dim rst1 As Result = POBO.GetPOSourceTransactionData(hdnSupplierId.Value, AppUtility.GetEmployeeID, chkShowNonCataloguePR.Checked, User.Identity.Name, ViewState("POID"))
                Me.gvPOSourceDetail.DataSource = rst1.ResultSet.Tables(0)
                Me.gvPOSourceDetail.DataBind()
                HttpContext.Current.Session("Supplier") = rst1.ResultSet.Tables(1)

                Session(txtTransactionID.Text.Trim + "POSourceDetailTable") = rst1.ResultSet.Tables(0)
                Dim rst As Result = POBO.GetPopaymentTermDetailData(ViewState("POID"), hdnSupplierId.Value, chkShowNonCataloguePR.Checked)

                For Each gvrPOSourceDetail As GridViewRow In gvPOSourceDetail.Rows

                    If rst1.ResultSet.Tables(0).Rows(Convert.ToInt16(gvrPOSourceDetail.DataItemIndex))(2) = "Non-Budgeted" Then
                        gvrPOSourceDetail.Cells(7).ForeColor = System.Drawing.Color.Red
                    End If

                Next

                Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail") = CreatePoTermDetailTable()
                Me.fillGVgvpaymentTerm(rst.ResultSet.Tables(0))

                Dim rstSupplier As Result = POBO.GetSUpplierDetail()

                Dim itemdetail As Result = POBO.GetPOItemDetailData(hdnSupplierId.Value, txtTransaction_ID.Text, chkShowNonCataloguePR.Checked, ViewState("POID"))

                Session(txtTransactionID.Text.Trim + "POItemDetailTable") = itemdetail.ResultSet.Tables(0)
                fillGVItemDetail(itemdetail.ResultSet.Tables(0))
                imgtxtDeliveryDate.Visible = True
                Me.chkShowNonCataloguePR.Enabled = True

                Session((txtTransactionID.Text.Trim() + "POSpecialPaymentTermsDetail")) = CreatePOTermsandConditionsTable()
                Me.gvSpecialTerms.DataSource = ds.Tables(11)

                Session((txtTransactionID.Text.Trim() + "POSpecialPaymentTermsDetail")) = ds.Tables(11)
                Me.gvSpecialTerms.DataBind()

                Me.fillGVgvPOpaymentTerm(CType(Session((txtTransactionID.Text.Trim + "POSpecialPaymentTermsDetail")), DataTable))

            ElseIf (ViewState("PreparedByID") = User.Identity.Name And IsthislastApproval.Checked = True And ds.Tables(0).Rows(0)("Status_ID") <> 3) Then

                imgtxtDeliveryDate.Visible = False
                Session(txtTransactionID.Text.Trim + "POSourceDetailTable") = CreatePOSourceDetailTable()
                Session(txtTransactionID.Text.Trim + "POSourceDetailTable") = ds.Tables(1)
                LoadPOSourceDetail(Session(txtTransactionID.Text.Trim + "POSourceDetailTable"))

                For Each gvrPOSourceDetail As GridViewRow In gvPOSourceDetail.Rows

                    If ds.Tables(1).Rows(Convert.ToInt16(gvrPOSourceDetail.DataItemIndex))(8) = "Non-Budgeted" Then
                        gvrPOSourceDetail.Cells(7).ForeColor = System.Drawing.Color.Red
                    End If

                Next

                Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail") = CreatePoTermDetailTable()
                Me.gvpaymentTerm.DataSource = ds.Tables(10)
                gvpaymentTerm.ShowFooter = False

                Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail") = ds.Tables(10)
                Me.gvpaymentTerm.DataBind()
                isClosed.Visible = True

                Session((txtTransactionID.Text.Trim() + "POSpecialPaymentTermsDetail")) = CreatePOTermsandConditionsTable()
                Me.gvSpecialTerms.DataSource = ds.Tables(11)
                Me.gvSpecialTerms.ShowFooter = False


                Session((txtTransactionID.Text.Trim() + "POSpecialPaymentTermsDetail")) = ds.Tables(11)
                Me.gvSpecialTerms.DataBind()

                Me.fillGVgvPOpaymentTerm(CType(Session((txtTransactionID.Text.Trim + "POSpecialPaymentTermsDetail")), DataTable))

                Session(txtTransactionID.Text.Trim + "POItemDetailTable") = ds.Tables(3)
                fillGVItemDetail(ds.Tables(3))

                If Session("UserType") = "S" And User.Identity.Name = Request.QueryString("SentTo") Then
                    btnSubmit.Visible = True
                    chkShowNonCataloguePR.Enabled = False
                Else
                    btnSubmit.Visible = False
                    chkShowNonCataloguePR.Enabled = False
                End If
                Me.chkShowNonCataloguePR.Enabled = False
            Else
                imgtxtDeliveryDate.Visible = False
                Session(txtTransactionID.Text.Trim + "POSourceDetailTable") = CreatePOSourceDetailTable()
                Session(txtTransactionID.Text.Trim + "POSourceDetailTable") = ds.Tables(1)
                LoadPOSourceDetail(Session(txtTransactionID.Text.Trim + "POSourceDetailTable"))

                For Each gvrPOSourceDetail As GridViewRow In gvPOSourceDetail.Rows

                    If ds.Tables(1).Rows(Convert.ToInt16(gvrPOSourceDetail.DataItemIndex))(8) = "Non-Budgeted" Then
                        gvrPOSourceDetail.Cells(7).ForeColor = System.Drawing.Color.Red
                    End If

                Next

                Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail") = CreatePoTermDetailTable()
                Me.gvpaymentTerm.DataSource = ds.Tables(10)
                gvpaymentTerm.ShowFooter = False

                Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail") = ds.Tables(10)
                Me.gvpaymentTerm.DataBind()

                Session((txtTransactionID.Text.Trim() + "POSpecialPaymentTermsDetail")) = CreatePOTermsandConditionsTable()
                Me.gvSpecialTerms.DataSource = ds.Tables(11)
                Session((txtTransactionID.Text.Trim() + "POSpecialPaymentTermsDetail")) = ds.Tables(11)

                Me.gvSpecialTerms.DataBind()
                Me.gvSpecialTerms.ShowFooter = False

                For Each gvr As GridViewRow In gvSpecialTerms.Rows
                    Dim txtSpecialPayment_Term As TextBox = CType(gvr.FindControl("txtSpecialPayment_Term"), TextBox)
                    If ((txtSpecialPayment_Term.Text <> String.Empty) Or ((txtSpecialPayment_Term.Text) Is Nothing)) Then
                        txtSpecialPayment_Term.Enabled = False
                    End If
                Next

                'isClosed.Visible = False
                'chkIsClosed.Visible = False
                'chkIsClosed.Enabled = False
                If Session("UserType") = "S" And User.Identity.Name = Request.QueryString("SentTo") Then
                    btnSubmit.Visible = False
                    btnSaveasDraft.Visible = False
                    chkShowNonCataloguePR.Enabled = False
                    gvSpecialTerms.ShowFooter = False
                    isClosed.Visible = False
                    chkIsClosed.Visible = False
                    chkIsClosed.Enabled = False
                Else
                    btnSubmit.Visible = False
                    btnSaveasDraft.Visible = False
                    chkShowNonCataloguePR.Enabled = False
                    'Me.lblSuppAck.Visible = True
                    'Me.lblAcceptanceDate.Visible = True
                    'Me.lblAcceptanceDate.Text = "Date: " + ds.Tables(0).Rows(0)("IsSupplierApprovedDate").ToString
                End If
                ' Me.fillGVgvpaymentTerm(ds.Tables(10))

                Session(txtTransactionID.Text.Trim + "POItemDetailTable") = ds.Tables(3)
                fillGVItemDetail(ds.Tables(3))
            End If

            Me.gvForwardSummary.Visible = True
            Me.gvForwardSummary.DataSource = ds.Tables(5)
            Me.gvForwardSummary.DataBind()

            If Request.QueryString("OperationMode") = "Edit" And ViewState("PreparedByID") = User.Identity.Name Then '' Calculate when PO on modification mode
                If ds.Tables(3).Rows.Count > 0 Or ds.Tables(4).Rows.Count > 0 Then
                    CalculateAdvanceTaxAmount()
                End If
            End If

            ''Show Total Amount on Footer of Item Detail Grid
            gvPOItemDetail.FooterRow.Cells(15).Text = "Total (PKR)"
            gvPOItemDetail.FooterRow.Cells(15).Font.Bold = True
            gvPOItemDetail.FooterRow.Cells(15).Width = 100
            gvPOItemDetail.FooterRow.Cells(15).HorizontalAlign = HorizontalAlign.Right
            gvPOItemDetail.FooterRow.Cells(16).Text = String.Format("{0:#,##0.##}", ds.Tables(0).Rows(0)("Total_Amount"))
            gvPOItemDetail.FooterRow.Cells(16).Visible = True
            gvPOItemDetail.FooterRow.Cells(16).Font.Bold = True
            gvPOItemDetail.FooterRow.Cells(16).HorizontalAlign = HorizontalAlign.Right
            txtGrossValue.Visible = False
            txtGrossValue.Text = String.Format("{0:#,##0.##}", ds.Tables(0).Rows(0)("Total_Amount"))

            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = "The record couldn't be fetched."
            Exit Sub
        End If
    End Sub
    Protected Sub SupplierDetails()

        Dim rst As Result = POBO.GetSUpplierDetailbyID(hdnSupplierId.Value)
        Dim ValidityDate As Date = rst.ResultSet.Tables(0).Rows(0)("Validity_Date").ToString()
        If (ValidityDate < Date.Now) Then
            lblerror.Text = "Supplier's Validity date has been expired. Please contact Helpdesk."
            lblerror.Visible = True
            btnLoadItems.Visible = False
            Return
        Else
            Me.txtAddress.Text = rst.ResultSet.Tables(0).Rows(0)("Address1").ToString()
            Me.txtContactNo.Text = rst.ResultSet.Tables(0).Rows(0)("Phone_No").ToString()
            Me.txtContactPerson.Text = rst.ResultSet.Tables(0).Rows(0)("Contact_Person").ToString()
            Me.txtSalesTaxNo.Text = rst.ResultSet.Tables(0).Rows(0)("Sales_Tax_No").ToString()
            Me.txtNTNNo.Text = rst.ResultSet.Tables(0).Rows(0)("NTR_No").ToString()
            Me.txtEmail.Text = rst.ResultSet.Tables(0).Rows(0)("Email").ToString()

            gvPOSourceDetail.Visible = True
            Dim rst1 As Result = POBO.GetPOSourceTransactionData(hdnSupplierId.Value, AppUtility.GetEmployeeID, chkShowNonCataloguePR.Checked, User.Identity.Name, ViewState("POID"))
            Me.gvPOSourceDetail.DataSource = rst1.ResultSet.Tables(0)
            Me.gvPOSourceDetail.DataBind()

            Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail") = CreatePoTermDetailTable()
            Me.fillGVgvpaymentTerm(Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail"))

            btnLoadItems.Visible = True
            btnCalculate.Visible = True
            lblerror.Text = " "
            lblerror.Visible = True

        End If
    End Sub
    Public Sub LoadSignatories()

        If UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanEdit") And Request.QueryString("SentTo") = User.Identity.Name Then


            'Me.SetControlsEnableStatus(True)
            Me.ddlModifiedBy.Items.Clear()
            Me.ddlModifiedBy.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
            Me.txtModifiedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
            Me.ddlModifiedBy.Enabled = True
        End If

        If UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanChangeStatus") Then
            Me.ddlStatus.Enabled = False
        Else
            Me.ddlStatus.Enabled = False
        End If
        Dim rst As Result = POBO.GetExistsUserInApprovalWorkflowSetup(lblOwn_Branch_ID.Text, rdbListedItems1.Checked, Budgeted.Checked, ItemTypeID.Text, ddlPRType.SelectedValue, AppUtility.GetEmployeeID, ViewState("POID"), User.Identity.Name)
        If Me.ddlApproved1By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanApprove1") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
            EnableNDisableApproval_1()
        ElseIf Me.ddlApproved2By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanApprove2") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
            EnableNDisableApproval_2()
        ElseIf Me.ddlApproved3By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanApprove3") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
            EnableNDisableApproval_3()
        ElseIf Me.ddlApproved4By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanApprove4") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
            EnableNDisableApproval_4()
        ElseIf Me.ddlApproved5By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanApprove5") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
            EnableNDisableApproval_5()
        ElseIf Me.ddlApproved6By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanApprove6") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
            EnableNDisableApproval_6()
        ElseIf Me.ddlApproved7By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanApprove7") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
            EnableNDisableApproval_7()
        ElseIf Me.ddlApproved8By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanApprove8") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
            EnableNDisableApproval_8()
        ElseIf Me.ddlApproved9By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanApprove9") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
            EnableNDisableApproval_9()
        ElseIf Me.ddlApproved10By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanApprove10") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
            EnableNDisableApproval_10()
        ElseIf Me.ddlApproved11By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanApprove11") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
            EnableNDisableApproval_11()
        ElseIf Me.ddlApproved12By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), POFormID, "CanApprove12") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
            EnableNDisableApproval_12()
        End If

        If rbIsApprovedBySupplier.SelectedValue <> "" Then
            If chkSendToVendor.Checked = True And rbIsApprovedBySupplier.SelectedValue = True Or rbIsApprovedBySupplier.SelectedValue = False Then
                btnSubmit.Visible = False
                rbIsApprovedBySupplier.Enabled = False
                rbIsApprovedBySupplier.Visible = True
            Else
                btnSubmit.Visible = False
            End If
        End If

        If Session("UserType") = "E" And txtTransactionID.Text <> String.Empty And User.Identity.Name <> Request.QueryString("SentTo") Then
            btnSubmit.Visible = False
        End If
    End Sub

    Private Sub PopulateBusinessObject(ByVal BusinessObject As PurchaseOrderBusinessObject)

        POBO.TransactionDate = GetMDYDate(Me.txtTransactionDate.Text.Trim)
        POBO.SupplierID = Me.hdnSupplierId.Value

        If txtPOTime.Text.Trim <> String.Empty Then ''Change For Manual Time Enter
            POBO.DeliveryDate = GetMDYDate(Me.txtDeliveryDate.Text.Trim) + " " + txtPOTime.Text.Trim
        Else
            POBO.DeliveryDate = GetMDYDate(Me.txtDeliveryDate.Text.Trim) + " " + "11:00"
        End If

        POBO.StatusID = 1

        POBO.ApprovalSequence = ApprovalSequence_1.Text

        POBO.Comment = Me.txtComment.Text.Trim
        POBO.CurrencyID = Me.ddlCurrency.SelectedValue
        POBO.ImportRefNo = Me.txtImportRefNo.Text.Trim()
        POBO.TotalAmount = CType(txtTotalValue.Text, Double)

        If Me.txtRFQDate.Text.Trim <> "" Then
            POBO.RFQDate = GetMDYDate(Me.txtRFQDate.Text.Trim)
        Else
            POBO.RFQDate = Nothing
        End If

        POBO.RFQType = ddlRFQType.SelectedValue
        POBO.CompetitiveBidding = ddlCompetitiveBidding.SelectedValue
        POBO.DeliveryTerms = ddlDeliveryTerms.SelectedValue
        POBO.PaymentTerms = ddlPaymentTerms.SelectedValue

        POBO.Payment_Terms_Description = Me.txtPaymentTerms.Text.Trim ' HA added on 22-Aug-22 for Payment_Terms_Description

        If rbIsApprovedBySupplier.SelectedValue = "False" Then
            POBO.StatusID = 3
        Else
            POBO.StatusID = Me.ddlStatus.SelectedValue
        End If

        If (rbIsApprovedBySupplier.SelectedValue <> String.Empty) Then
            POBO.IsApprovedSupplier = rbIsApprovedBySupplier.SelectedValue
        End If

        If Request.QueryString("OperationMode") = "Add" Then
            POBO.PreparedByID = Me.ddlPreparedBy.SelectedValue
            POBO.PreparedComment = ""
            POBO.PreparedDate = GetMDYDate(Me.txtPreparedDate.Text)
        End If

        If Request.QueryString("OperationMode") = "Edit" Then
            POBO.PurchaseOrderID = ViewState("POID")
            POBO.TransactionID = Me.txtTransactionID.Text.Trim

            If Me.ddlModifiedBy.Items.Count > 0 Then
                POBO.ModifiedByID = Me.ddlModifiedBy.SelectedValue
                POBO.ModifiedDate = GetMDYDate(Me.txtModifiedDate.Text)
            End If

            If Not ViewState("StatusID") = Me.ddlStatus.SelectedValue Then
                POBO.StatusChangedByID = User.Identity.Name
                POBO.StatusChangedDate = DateTime.Now

            ElseIf Me.ddlStatusChangedBy.Items.Count > 0 Then
                POBO.StatusChangedByID = Me.ddlStatusChangedBy.SelectedValue
                POBO.StatusChangedDate = GetMDYDate(Me.txtStatusChangedDate.Text)
            End If

            If (txthdnApprovalSequence.Text = "Approval1") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsApproved1.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsApproved1.SelectedValue = 2

                ElseIf btnDisApproved.Text = txtApprovals.Text Then

                    ddlIsApproved1.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval2") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsApproval2.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsApproval2.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsApproval2.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval3") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsApproval3.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsApproval3.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsApproval3.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval4") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsApproval4.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsApproval4.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsApproval4.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval5") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsApproval5.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsApproval5.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsApproval5.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval6") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsApproval6.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsApproval6.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsApproval6.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval7") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsApproval7.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsApproval7.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsApproval7.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval8") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsApproval8.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsApproval8.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsApproval8.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval9") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsApproval9.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsApproval9.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsApproval9.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval10") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsApproval10.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsApproval10.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsApproval10.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval11") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsApproval11.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsApproval11.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsApproval11.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval12") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsApproval12.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsApproval12.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsApproval12.SelectedValue = 0
                End If
            End If
            If ddlIsApproved1.SelectedValue <> "" Then
                If ddlIsApproved1.Enabled = True Then
                    POBO.Approved1ByID = Me.ddlApproved1By.SelectedValue
                    POBO.Approved1Date = GetMDYDate(Me.txtApproved1Date.Text)
                    POBO.Approved1Comment = ""

                    POBO.IsApproved1Approved = IIf(ddlIsApproved1.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsApproved1.Enabled = False And ddlApproved1By.Enabled = False Then
                    POBO.Approved1ByID = Me.ddlApproved1By.SelectedValue
                    POBO.Approved1Date = GetMDYDate(txtApproved1Date.Text)
                    POBO.IsApproved1Approved = IIf(Me.ddlIsApproved1.SelectedValue = 1, 1, 0)
                End If
            End If


            If ddlIsApproval2.SelectedValue <> "" Then
                If ddlIsApproval2.Enabled = True Then
                    POBO.Approved2ByID = Me.ddlApproved2By.SelectedValue
                    POBO.Approved2Date = GetMDYDate(Me.txtApproved2Date.Text)
                    POBO.Approved2Comment = ""
                    POBO.IsApproved2Approved = IIf(ddlIsApproval2.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsApproval2.Enabled = False And ddlApproved2By.Enabled = False Then
                    POBO.Approved2ByID = Me.ddlApproved2By.SelectedValue
                    POBO.Approved2Date = GetMDYDate(txtApproved2Date.Text)
                    POBO.IsApproved2Approved = IIf(Me.ddlIsApproval2.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsApproval3.SelectedValue <> "" Then
                If ddlIsApproval3.Enabled = True Then
                    POBO.Approved3ByID = Me.ddlApproved3By.SelectedValue
                    POBO.Approved3Date = GetMDYDate(Me.txtApproved3Date.Text)
                    POBO.Approved3Comment = ""
                    POBO.IsApproved3Approved = IIf(ddlIsApproval3.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsApproval3.Enabled = False And ddlApproved3By.Enabled = False Then
                    POBO.Approved3ByID = Me.ddlApproved3By.SelectedValue
                    POBO.Approved3Date = GetMDYDate(txtApproved3Date.Text)
                    POBO.IsApproved3Approved = IIf(Me.ddlIsApproval3.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsApproval4.SelectedValue <> "" Then
                If ddlIsApproval4.Enabled = True Then
                    POBO.Approved4ByID = Me.ddlApproved4By.SelectedValue
                    POBO.Approved4Date = GetMDYDate(Me.txtApproved4Date.Text)
                    POBO.Approved4Comment = ""
                    POBO.IsApproved4Approved = IIf(ddlIsApproval4.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsApproval4.Enabled = False And ddlApproved4By.Enabled = False Then
                    POBO.Approved4ByID = Me.ddlApproved4By.SelectedValue
                    POBO.Approved4Date = GetMDYDate(txtApproved4Date.Text)
                    POBO.IsApproved4Approved = IIf(Me.ddlIsApproval4.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsApproval5.SelectedValue <> "" Then
                If ddlIsApproval5.Enabled = True Then
                    POBO.Approved5ByID = Me.ddlApproved5By.SelectedValue
                    POBO.Approved5Date = GetMDYDate(Me.txtApproved5Date.Text)
                    POBO.Approved5Comment = ""
                    POBO.IsApproved5Approved = IIf(ddlIsApproval5.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsApproval5.Enabled = False And ddlApproved5By.Enabled = False Then
                    POBO.Approved5ByID = Me.ddlApproved5By.SelectedValue
                    POBO.Approved5Date = GetMDYDate(txtApproved5Date.Text)
                    POBO.IsApproved5Approved = IIf(Me.ddlIsApproval5.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsApproval6.SelectedValue <> "" Then
                If ddlIsApproval6.Enabled = True Then
                    POBO.Approved6ByID = Me.ddlApproved6By.SelectedValue
                    POBO.Approved6Date = GetMDYDate(Me.txtApproved6Date.Text)
                    POBO.IsApproved6Approved = IIf(ddlIsApproval6.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsApproval5.Enabled = False And ddlIsApproval5.Enabled = False Then
                    POBO.Approved6ByID = Me.ddlApproved6By.SelectedValue
                    POBO.Approved6Date = GetMDYDate(txtApproved6Date.Text)
                    POBO.IsApproved6Approved = IIf(Me.ddlIsApproval6.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsApproval7.SelectedValue <> "" Then
                If ddlIsApproval7.Enabled = True Then
                    POBO.Approved7ByID = Me.ddlApproved7By.SelectedValue
                    POBO.Approved7Date = GetMDYDate(Me.txtApproved7Date.Text)
                    POBO.IsApproved7Approved = IIf(ddlIsApproval7.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsApproval7.Enabled = False And ddlIsApproval7.Enabled = False Then
                    POBO.Approved7ByID = Me.ddlApproved7By.SelectedValue
                    POBO.Approved7Date = GetMDYDate(txtApproved7Date.Text)
                    POBO.IsApproved7Approved = IIf(Me.ddlIsApproval7.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsApproval8.SelectedValue <> "" Then
                If ddlIsApproval8.Enabled = True Then
                    POBO.Approved8ByID = Me.ddlApproved8By.SelectedValue
                    POBO.Approved8Date = GetMDYDate(Me.txtApproved8Date.Text)
                    POBO.IsApproved8Approved = IIf(ddlIsApproval8.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsApproval8.Enabled = False And ddlIsApproval8.Enabled = False Then
                    POBO.Approved8ByID = Me.ddlApproved8By.SelectedValue
                    POBO.Approved8Date = GetMDYDate(txtApproved8Date.Text)
                    POBO.IsApproved8Approved = IIf(Me.ddlIsApproval8.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsApproval9.SelectedValue <> "" Then
                If ddlIsApproval9.Enabled = True Then
                    POBO.Approved9ByID = Me.ddlApproved9By.SelectedValue
                    POBO.Approved9Date = GetMDYDate(Me.txtApproved9Date.Text)
                    POBO.IsApproved9Approved = IIf(ddlIsApproval9.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsApproval9.Enabled = False And ddlIsApproval9.Enabled = False Then
                    POBO.Approved9ByID = Me.ddlApproved9By.SelectedValue
                    POBO.Approved9Date = GetMDYDate(txtApproved9Date.Text)
                    POBO.IsApproved9Approved = IIf(Me.ddlIsApproval9.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsApproval10.SelectedValue <> "" Then
                If ddlIsApproval10.Enabled = True Then
                    POBO.Approved10ByID = Me.ddlApproved10By.SelectedValue
                    POBO.Approved10Date = GetMDYDate(Me.txtApproved10Date.Text)
                    POBO.IsApproved10Approved = IIf(ddlIsApproval10.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsApproval10.Enabled = False And ddlIsApproval10.Enabled = False Then
                    POBO.Approved10ByID = Me.ddlApproved10By.SelectedValue
                    POBO.Approved10Date = GetMDYDate(txtApproved10Date.Text)
                    POBO.IsApproved10Approved = IIf(Me.ddlIsApproval10.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsApproval11.SelectedValue <> "" Then
                If ddlIsApproval11.Enabled = True Then
                    POBO.Approved11ByID = Me.ddlApproved11By.SelectedValue
                    POBO.Approved11Date = GetMDYDate(Me.txtApproved11Date.Text)
                    POBO.IsApproved11Approved = IIf(ddlIsApproval11.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsApproval11.Enabled = False And ddlIsApproval11.Enabled = False Then
                    POBO.Approved11ByID = Me.ddlApproved11By.SelectedValue
                    POBO.Approved11Date = GetMDYDate(txtApproved11Date.Text)
                    POBO.IsApproved11Approved = IIf(Me.ddlIsApproval11.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsApproval12.SelectedValue <> "" Then
                If ddlIsApproval12.Enabled = True Then
                    POBO.Approved12ByID = Me.ddlApproved12By.SelectedValue
                    POBO.Approved12Date = GetMDYDate(Me.txtApproved12Date.Text)
                    POBO.IsApproved12Approved = IIf(ddlIsApproval12.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsApproval12.Enabled = False And ddlIsApproval12.Enabled = False Then
                    POBO.Approved12ByID = Me.ddlApproved12By.SelectedValue
                    POBO.Approved12Date = GetMDYDate(txtApproved12Date.Text)
                    POBO.IsApproved12Approved = IIf(Me.ddlIsApproval12.SelectedValue = 1, 1, 0)
                End If
            End If

        End If
    End Sub
    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click

        Dim rst As Result
        Dim rst1 As Result
        Dim SentTo As String
        Try

            Me.rfvSupplier.Enabled = True
            Me.revDeliveryDate.Enabled = True
            Me.rfvImportRefNo.Enabled = True

            Me.rfvComment.Enabled = False

            SentTo = User.Identity.Name

            Dim rstSameDepartments = POBO.GetCheckSameDepartments(txtTransaction_ID.Text, txtDepartment_ID.Text)
            Dim DepartmentID As Integer
            DepartmentID = rstSameDepartments.ResultSet.Tables(0).Rows(0)("iDepartmentID").ToString()
            Dim cerType As Integer
            cerType = 0
            ''To Save Current PO Special Terms
            Dim dtPaymentTerms As DataTable

            For Each gvr As GridViewRow In gvSpecialTerms.Rows

                Session((txtTransactionID.Text.Trim + "POSpecialPaymentTermsDetail")) = CreatePOTermsandConditionsTable()
                Dim txtSpecialPayment_Term As TextBox = CType(gvr.FindControl("txtSpecialPayment_Term"), TextBox)
                Dim txt = txtSpecialPayment_Term.Text
                If ((txtSpecialPayment_Term.Text <> String.Empty) Or ((txtSpecialPayment_Term.Text) Is Nothing)) Then

                    dtPaymentTerms = CType(Session((txtTransactionID.Text.Trim + "POSpecialPaymentTermsDetail")), DataTable)
                    Dim dr As DataRow = dtPaymentTerms.NewRow
                    dr("Special_Terms_ID") = (Convert.ToInt32(ViewState("Special_Terms_ID")) + 1)
                    dr("Special_Terms") = txtSpecialPayment_Term.Text
                    dr("Checked") = True
                    dr("tEnabled") = False
                    dtPaymentTerms.Rows.Add(dr)
                    dtPaymentTerms.AcceptChanges()
                    txtSpecialPaymentTerms.Text = (txtSpecialPaymentTerms.Text + (txtSpecialPayment_Term.Text + ","))
                    Session((txtTransactionID.Text.Trim + "POSpecialPaymentTermsDetail")) = dtPaymentTerms

                End If

            Next

            If Request.QueryString("OperationMode") = "Add" Then

                rfvddlCERType.Enabled = False

                If ddlPRType.SelectedValue = AMRTypeMaster.CER Then
                    rfvddlCERType.Enabled = True
                End If

                Me.SetMasterValidatorsEnableStatus(True)
                Page.Validate()

                If Page.IsValid = True Then

                    btnSubmit.Enabled = False
                    PopulateBusinessObject(Me.POBO)

                    POBO.IsDraftMode = False
                    POBO.IsSaveMode = True

                    Dim spilitedValue As String() = txtOverGroupCategory.Text.Split(",")
                    Dim TransacSilitedValue As String() = txtTransaction_ID.Text.Split(",")
                    'rst1 = POBO.GetApprovalSequenceAftertheApproval(lblOwn_Branch_ID.Text, rdbListedItems1.Checked, Budgeted.Checked, ItemTypeID.Text, ddlPRType.SelectedValue, txtTotalValue.Text, (ApprovalSequence_1.Text), IIf(spilitedValue(0) = String.Empty, spilitedValue(1), spilitedValue(0)), IIf(TransacSilitedValue(0) = String.Empty, TransacSilitedValue(1), TransacSilitedValue(0)))
                    rst1 = POBO.GetApprovalSequenceAftertheApproval(lblOwn_Branch_ID.Text, rdbListedItems1.Checked, Budgeted.Checked, ItemTypeID.Text, ddlPRType.SelectedValue, txtTotalValue.Text, (ApprovalSequence_1.Text), spilitedValue(0), TransacSilitedValue(0))
                    If (rst1.ResultSet.Tables(0).Rows.Count = 0) Then '' Check condition for next level user
                        lblerror.Text = "Next level approval authority of PO is not defined in PO Workflow Setup, please contact Helpdesk to proceed further."
                        lblerror.Visible = True
                        btnSubmit.Visible = True
                        btnSubmit.Enabled = True
                        Exit Sub
                    End If

                    EmailRole = "HOD Approver"
                    Routing = "for PO Approval 1"
                    EmailPendingAction = "Approval 1"
                    RoutingReason = 1
                    Activity_Type_ID = 1
                    txtSendTo.Text = rst1.ResultSet.Tables(0).Rows(0)("Employee_ID")

                    Dim dtItemDetails As DataTable = Session(txtTransactionID.Text.Trim + "POItemDetailTable")
                    dtItemDetails.Columns.Remove("PO_ID")
                    dtItemDetails.Columns.Remove("CER_Type_Id")

                    If txtPaymentTerm.Text = ",," Or txtPaymentTerm.Text = "" Then
                        lblerror.Text = "Please select payment terms before save."
                        btnSubmit.Enabled = True
                    Else
                        'hussain code for cer type Aug-22
                        If ddlPRType.SelectedValue = AMRTypeMaster.CER And ddlCERType.SelectedValue <> "" Then
                            cerType = ddlCERType.SelectedValue
                        End If

                        Dim strTransactionID As String
                        rst = Me.POBO.InsertRecord(dtItemDetails, Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"), User.Identity.Name, POFormID, SentTo, Me.txtSendingReason.Text, Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail"), Me.txtTransaction_ID.Text, AppUtility.GetEmployeeID, ddlPRType.SelectedValue, ItemTypeID.Text, Budgeted.Checked, rdbListedItems1.Checked, RoutingReason, txtTotalValue.Text, lblOwn_Branch_ID.Text, Activity_Type_ID, txtOvergroupcategory_ID.Text, spilitedValue(0), TransacSilitedValue(0), DepartmentID, Session((txtTransactionID.Text.Trim + "POSpecialPaymentTermsDetail")), cerType)
                        If rst.IsSuccessful Then

                            Dim rst2 As Result = AMRBO.GetAMRTransactionID(rst.Identity, "PO")

                            If rst2.IsSuccessful = True Then

                                strTransactionID = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
                                txtTransactionID.Text = strTransactionID
                                Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                                Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                                path += IIf(companyid = 1, "PSL/POAttachment", "HHL/POAttachment")
                                Dim line As String = ViewState("str")
                                Dim arr As New List(Of String)
                                Dim i As Integer = 0
                                If (line <> Nothing) Then
                                    For Each ExistingFileName In line.Split(",")
                                        If ExistingFileName <> "" Then
                                            Dim NewfileName As String = String.Concat(strTransactionID & "-" & ExistingFileName)
                                            Dim TheFile As New FileInfo(path & "\" + ExistingFileName)
                                            If TheFile.Exists Then

                                                File.Move(path & "\" + ExistingFileName, path & "\" + NewfileName)
                                            End If
                                            i = i + 1
                                        End If
                                    Next

                                End If
                            End If
                            rst = AMRBO.InsertDataProcurementActivityMaster(strTransactionID, User.Identity.Name, 24, 17, strTransactionID + " PO Generated")

                            '' To Update The Statuses of PR(s) As Per The Policy.
                            Dim RstUpdatePRStatus As Result = AMRBO.UpdatePRStatus(strTransactionID)

                            sendMail(rst2.ResultSet.Tables(0).Rows(0)(0).ToString(), txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "C", ApprovalActionTxt, False)
                            RemoveSession()
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + rst2.ResultSet.Tables(0).Rows(0)(0).ToString() + " has been saved successfully and sent to " + rst1.ResultSet.Tables(0).Rows(0)(3).ToString() + " " + Routing + ".'); window.location.href='../../default4.aspx'", True)
                            DisplaySaveButtons.Visible = False
                            DisplayApprovalButtons.Visible = False
                        Else
                            Me.lblerror.Visible = True
                            Me.lblerror.Text = rst.Message
                            btnSubmit.Visible = True
                            btnSubmit.Enabled = True
                            Return
                        End If
                    End If
                    'Else
                    'btnSubmit.Enabled = True 'button disabled issue
                End If
            End If

            If Request.QueryString("OperationMode") = "Edit" Then

                PageValidator()

                If ViewState("isForwardOnly") = 1 Then
                    If Request.QueryString("POID") Is Nothing Then
                        Response.Write("<Script Language=JavaScript>alert('Couldn't find PO ID in Query String.')</Script>")
                        Exit Sub
                    End If

                    rst = Me.POBO.InsertForwardRecord(User.Identity.Name, Request.QueryString("POID"), POFormID, SentTo, Me.txtSendingReason.Text, "E")

                End If

                rfvddlCERType.Enabled = False

                If ddlPRType.SelectedValue = AMRTypeMaster.CER And ddlPreparedBy.SelectedValue = Request.QueryString("SentTo") And Session("UserType") = "E" And ddlPreparedBy.SelectedValue = User.Identity.Name Then
                    rfvddlCERType.Enabled = True
                End If

                If rbIsApprovedBySupplier.SelectedValue = "False" Then
                    SentTo = Prepare_By_Employee_ID.Text
                ElseIf rbIsApprovedBySupplier.SelectedValue = "True" Then
                    SentTo = AppUtility.GetEmployeeID()
                End If

                Me.rfvImportRefNo.Enabled = False

                Dim spilitedValue As String() = txtOverGroupCategory.Text.Split(",")
                Dim TransacSilitedValue As String() = txtTransaction_ID.Text.Split(",")

                PopulateBusinessObject(Me.POBO)

                POBO.IsDraftMode = False
                POBO.IsSaveMode = True

                Me.SetMasterValidatorsEnableStatus(True)
                Page.Validate()

                If Page.IsValid = True Then

                    btnSubmit.Enabled = False

                    If (chkIsClosed.Checked = True) Then '' Closed PR Working If Procurment Department user PR want to Close''

                        If CType(Session(txtTransactionID.Text.Trim + "PoClosureAttachmentDetail"), DataTable).Rows(0)("Attachment").ToString = Nothing Or String.IsNullOrEmpty(CType(Session(txtTransactionID.Text.Trim + "PoClosureAttachmentDetail"), DataTable).Rows(0)("Attachment").ToString) Then
                            lblerror.Text = "Please add a closure attachment to continue."
                            btnSaveasDraft.Visible = False
                            lblerror.Visible = True
                            Return
                        End If

                        Dim Closed = Me.POBO.UpdatePRClosed(ViewState("POID"), chkIsClosed.Checked, AppUtility.GetEmployeeID, Session(txtTransactionID.Text.Trim + "PoClosureAttachmentDetail"))
                        txtSendTo.Text = Prepare_By_Employee_ID.Text
                        sendMail(txtTransaction_ID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "C", Is_Closed_Purchase_order, False)

                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text + " has been closed successfully" + ".'); window.location.href='../../default4.aspx'", True)
                        DisplaySaveButtons.Visible = False
                        DisplayApprovalButtons.Visible = False

                        Return
                    End If

                    If Session("UserType") <> "S" Then

                        Dim DualApprovalCheck As Result
                        Dim PrefixSubString = txtTransactionID.Text.Substring(0, 3)
                        Dim spilitedValueBranchID As String() = txtBranch_ID.Text.Split(",")
                        Dim BranchID As String

                        If spilitedValueBranchID.Length > 1 Then
                            BranchID = spilitedValueBranchID(1)
                        Else
                            BranchID = spilitedValueBranchID(0)
                        End If

                        DualApprovalCheck = POBO.DualApprovalCheck(txtTransactionID.Text, POBO.ApprovalSequence, BranchID, AppUtility.GetEmployeeID)

                        If DualApprovalCheck.ResultSet.Tables(0).Rows(0)("VAL").ToString() = "0" Then
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has already been approved.'); window.location.href='../../default4.aspx'", True)
                            btnSubmit.Visible = False
                            btnSaveasDraft.Visible = False
                            DisplaySaveButtons.Visible = False
                            DisplayApprovalButtons.Visible = False
                            Return
                        End If

                    End If

                    Dim rst2 As Result = POBO.GetExistsUserInApprovalWorkflowSetup(lblOwn_Branch_ID.Text, rdbListedItems1.Checked, Budgeted.Checked, ItemTypeID.Text, ddlPRType.SelectedValue, AppUtility.GetEmployeeID, ViewState("POID"), User.Identity.Name)
                    Dim rstVersion As Result
                    If User.Identity.Name = ViewState("PreparedByID").ToString And rst2.ResultSet.Tables(1).Rows(0)("forupdate") = 1 Then

                        rst1 = POBO.GetApprovalSequenceAftertheApproval(lblOwn_Branch_ID.Text, rdbListedItems1.Checked, Budgeted.Checked, ItemTypeID.Text, ddlPRType.SelectedValue, txtTotalValue.Text, (ApprovalSequence_1.Text), spilitedValue(0), TransacSilitedValue(0))
                        If (rst1.ResultSet.Tables(0).Rows.Count = 0) Then '' Check condition for next level user
                            lblerror.Text = "Next level approval authority of PO is not defined in PO Workflow Setup, please contact Helpdesk to proceed further."
                            lblerror.Visible = True
                            Exit Sub
                        End If
                        EmailRole = "HOD Approver"
                        Routing = "for PO Approval 1"
                        EmailPendingAction = "Approval 1"
                        RoutingReason = 1
                        Activity_Type_ID = 1
                        txtSendTo.Text = rst1.ResultSet.Tables(0).Rows(0)("Employee_ID")
                        Dim rst3 As Result = AMRBO.GetAMRTransactionID(POBO.PurchaseOrderID, "PO")
                        Dim strTransactionID As String
                        If rst3.IsSuccessful = True Then

                            strTransactionID = rst3.ResultSet.Tables(0).Rows(0)(0).ToString()
                            Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                            Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                            path += IIf(companyid = 1, "PSL/AMRAttachment", "HHL/AMRAttachment")
                            Dim line As String = ViewState("str")
                            Dim arr As New List(Of String)
                            Dim i As Integer = 0
                            If (line <> Nothing) Then


                                For Each ExistingFileName In line.Split(",")
                                    If ExistingFileName <> "" Then

                                        Dim NewfileName As String = String.Concat(ExistingFileName)

                                        Dim TheFile As New FileInfo(path & "\" + ExistingFileName)
                                        If TheFile.Exists Then

                                            File.Move(path & "\" + ExistingFileName, path & "\" + NewfileName)
                                        End If
                                        i = i + 1
                                    End If
                                Next
                            End If
                        End If

                        If txtPaymentTerm.Text = ",," Or txtPaymentTerm.Text = "" Then
                            lblerror.Text = "Please Select Payment Terms to continue."
                            btnSubmit.Visible = True
                            btnSubmit.Enabled = True
                        Else
                            CalculateAdvanceTaxAmount()

                            Dim dtItemDetails As DataTable = Session(txtTransactionID.Text.Trim + "POItemDetailTable")
                            dtItemDetails.Columns.Remove("PO_ID")

                            'Dim spilitedValue As String() = txtOverGroupCategory.Text.Split(",")
                            'Dim TransacSilitedValue As String() = txtTransaction_ID.Text.Split(",")

                            'fixing the issue for save after draft
                            If dtItemDetails.Columns.Contains("CER_Type_Id") Then
                                dtItemDetails.Columns.Remove("CER_Type_Id")
                            End If


                            'HA for update expType,Potype and cerType
                            If ddlPRType.SelectedValue = "8" And ddlCERType.SelectedValue <> "" Then
                                cerType = ddlCERType.SelectedValue
                            End If

                            rstVersion = Me.POBO.UpdateRecordVersion(dtItemDetails, Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"), User.Identity.Name, POFormID, Me.txtSendTo.Text.Trim, txtSendingReason.Text, Convert.ToInt32(AppUtility.GetEmployeeID), ddlPRType.SelectedValue, ItemTypeID.Text, Budgeted.Checked, rdbListedItems1.Checked, RoutingReason, txtTotalValue.Text, lblOwn_Branch_ID.Text, Activity_Type_ID, txtTransaction_ID.Text, Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail"), txtOverGroupCategory.Text, spilitedValue(0), TransacSilitedValue(0), DepartmentID, Session((txtTransactionID.Text.Trim + "POSpecialPaymentTermsDetail")), cerType)
                            If rstVersion.IsSuccessful Then
                                RemoveSession()
                                rst = AMRBO.InsertDataProcurementActivityMaster(txtTransactionID.Text.Trim, User.Identity.Name, 24, 17, "")
                                '' To Update The Statuses of PR(s) As Per The Policy.
                                Dim RstUpdatePRStatus As Result = AMRBO.UpdatePRStatus(txtTransactionID.Text.Trim)
                                sendMail(txtTransaction_ID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "C", ApprovalActionTxt, False)
                                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been updated successfully and sent to " + rst1.ResultSet.Tables(0).Rows(0)(3).ToString() + " " + Routing + ".'); window.location.href='../../default4.aspx'", True)
                                DisplaySaveButtons.Visible = False
                                DisplayApprovalButtons.Visible = False
                                Return
                            Else
                                Me.lblerror.Visible = True
                                Me.lblerror.Text = rstVersion.Message
                                Return
                            End If
                        End If
                    Else

                        Dim Value As Boolean = CheckApprovalHierarchy(txthdnApprovalSequence.Text)
                        Dim LastApproval As Boolean
                        If (Value <> False) Then

                            If rdbListedItems1.Checked = True Then
                                Dim rstSuspensionCheck As Result = AMRBO.GetPRSuspendedName(lblOwn_Branch_ID.Text.Trim(), txtTransactionID.Text.Trim())
                                If rstSuspensionCheck.ResultSet.Tables(0).Rows(0)(0).ToString() <> String.Empty Then
                                    lblerror.Text = rstSuspensionCheck.ResultSet.Tables(0).Rows(0)(0) + " has been revised in Master Catalogue. Please re-initiate the Purchase Order."
                                    Return
                                End If
                            End If

                            'Dim spilitedValue As String() = txtOverGroupCategory.Text.Split(",")
                            'Dim TransacSilitedValue As String() = txtTransaction_ID.Text.Split(",")
                            rst2 = POBO.GetApprovalSequenceAftertheApproval(lblOwn_Branch_ID.Text, rdbListedItems1.Checked, Budgeted.Checked, ItemTypeID.Text, ddlPRType.SelectedValue, txtTotalValue.Text, (ApprovalSequence_1.Text + 1), spilitedValue(0), TransacSilitedValue(0))
                            Dim rst4 As Result = POBO.GetApprovalSequenceAftertheApproval(lblOwn_Branch_ID.Text, rdbListedItems1.Checked, Budgeted.Checked, ItemTypeID.Text, ddlPRType.SelectedValue, txtTotalValue.Text, (ApprovalSequence_1.Text), spilitedValue(0), TransacSilitedValue(0))

                            If (rst2.ResultSet.Tables(0).Rows.Count = 0 And rst4.ResultSet.Tables(0).Rows(0)(1) = False) Then
                                lblerror.Text = "Next level approval authority of PO is not defined in PO Workflow Setup, please contact Helpdesk to proceed further."
                                btnSubmit.Visible = True
                                btnSubmit.Enabled = True
                                btnSaveasDraft.Visible = True
                                btnSaveasDraft.Enabled = True
                                Exit Sub
                            End If

                            If rdbListedItems1.Checked = True And LastApproval = True Then
                                POBO.IsApprovedSupplier = True
                            End If

                            If Session("UserType") = "S" And Request.QueryString("SentTo") = User.Identity.Name Then

                                Dim DualApprovalCheck As Result
                                DualApprovalCheck = Me.POBO.DualApprovalCheckFromSupplier(CType(Request.QueryString("POID"), Integer))

                                If Convert.ToString(DualApprovalCheck.ResultSet.Tables(0).Rows(0)("DualCheck")) = "0" Then
                                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " is already in declined state" + ". '); window.location.href='../../default4.aspx'", True)
                                    Return
                                End If

                                If Convert.ToString(DualApprovalCheck.ResultSet.Tables(0).Rows(0)("DualCheck")) = "1" Then
                                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " is already in accepted state" + ". '); window.location.href='../../default4.aspx'", True)
                                    Return
                                End If

                                If Convert.ToString(DualApprovalCheck.ResultSet.Tables(0).Rows(0)("DualCheck")) = "2" Then
                                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has already been send back from supplier" + ". '); window.location.href='../../default4.aspx'", True)
                                    Return
                                End If

                            End If

                            'HA for update expType,Potype and cerType
                            If ddlPRType.SelectedValue = AMRTypeMaster.CER And ddlCERType.SelectedValue <> "" Then
                                cerType = ddlCERType.SelectedValue
                            End If

                            rst = Me.POBO.UpdateRecord(User.Identity.Name, POFormID, SentTo, Me.txtSendingReason.Text, AppUtility.GetEmployeeID, ddlPRType.SelectedValue, ItemTypeID.Text, Budgeted.Checked, rdbListedItems1.Checked, RoutingReason, txtTotalValue.Text, lblOwn_Branch_ID.Text, Activity_Type_ID, Session("UserType"), spilitedValue(0), TransacSilitedValue(0), DepartmentID, cerType)

                            Dim rst3 As Result = POBO.GetApprovalSequenceAftertheApproval(lblOwn_Branch_ID.Text, rdbListedItems1.Checked, Budgeted.Checked, ItemTypeID.Text, ddlPRType.SelectedValue, txtTotalValue.Text, (ApprovalSequence_1.Text), spilitedValue(0), TransacSilitedValue(0))
                            If (rst3.ResultSet.Tables(0).Rows.Count > 0) Then
                                LastApproval = rst3.ResultSet.Tables(0).Rows(0)(1)
                                EmailLastApproval = LastApproval
                            End If
                            If rst.IsSuccessful Then
                                If Session("UserType") = "E" Then
                                    RemoveSession()
                                    If (LastApproval = False) Then

                                        txtSendTo.Text = rst2.ResultSet.Tables(0).Rows(0)("Employee_ID")
                                        'sendMail(txtTransaction_ID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "C", ApprovalActionTxt, False)
                                        sendMail(txtTransaction_ID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "C", ApprovalActionTxt, False)

                                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text + " has been saved successfully and sent to " + rst2.ResultSet.Tables(0).Rows(0)(3).ToString() + " " + Routing + ".'); window.location.href='../../default4.aspx'", True)
                                        DisplaySaveButtons.Visible = False
                                        DisplayApprovalButtons.Visible = False

                                    Else
                                        rst = Me.POBO.UpdateClosedPR(AppUtility.GetEmployeeID, ViewState("POID"))

                                        GenerateEmailPDF(txtTransactionID.Text.Trim())

                                        If rdbListedItems1.Checked = True Then

                                            EmailPendingAction = "PO Accepted"
                                            sendSupplierPOMailWithAttachment(txtTransaction_ID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "C", AutomatedAcceptance, True)
                                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text + " has been saved successfully and accepted automatically by the system.'); window.location.href='../../default4.aspx'", True)
                                            DisplaySaveButtons.Visible = False
                                            DisplayApprovalButtons.Visible = False

                                        Else

                                            sendSupplierPOMailWithAttachment(txtTransaction_ID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "C", SentToSupplier, True)
                                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text + " has been saved successfully and sent to " + txtSupplier.Text.Trim + ".'); window.location.href='../../default4.aspx'", True)
                                            DisplaySaveButtons.Visible = False
                                            DisplayApprovalButtons.Visible = False

                                        End If

                                        Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                                        Dim path = Server.MapPath("~/Procurement/PurchaseOrderPdfReport/")

                                        Dim path1 = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                                        path1 += IIf(companyid = 1, "PSL/PurchaseOrderPdfReport/", "HHL/PurchaseOrderPdfReport/")

                                        Dim directory As New DirectoryInfo(path)
                                        For Each file As FileInfo In directory.GetFiles()
                                            If file.Extension.ToLower().Equals(".pdf") Then
                                                file.Delete()
                                            End If
                                        Next

                                    End If
                                ElseIf Session("UserType") = "S" And Request.QueryString("SentTo") = User.Identity.Name Then

                                    txtSendTo.Text = Prepare_By_Employee_ID.Text

                                    If rbIsApprovedBySupplier.SelectedValue = True Then

                                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text + " has been accepted successfully.'); window.location.href='../../DashboardSupplier.aspx'", True)
                                        sendMail(txtTransaction_ID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "C", Accepted_by_Supplier, False)
                                        DisplaySaveButtons.Visible = False
                                        DisplayApprovalButtons.Visible = False

                                    ElseIf rbIsApprovedBySupplier.SelectedValue = False Then

                                        rst = Me.POBO.UpdateUnClosedPR(txtTransactionID.Text, User.Identity.Name, txtSendingReason.Text)
                                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text + " has been declined successfully and sent to initiator.'); window.location.href='../../DashboardSupplier.aspx'", True)
                                        sendMail(txtTransaction_ID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "C", Declined_by_Supplier, False)
                                        DisplaySaveButtons.Visible = False
                                        DisplayApprovalButtons.Visible = False

                                    End If

                                End If
                            Else
                                Me.lblerror.Visible = True
                                Me.lblerror.Text = rst.Message
                                Return
                            End If
                        End If
                    End If
                End If
            End If

        Catch ex As Exception
            btnSubmit.Enabled = True
            Me.lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Function CallContractServiceForImport(ByVal POID As String) As Boolean
        Dim isUploaded As Boolean
        isUploaded = False
        Try
            Dim contractsClient As New ContractsClient()
            contractsClient.Open()
            Dim objContract As New Contract()


            Dim com As New Company()
            com.id = Convert.ToUInt64("819") 'Test Server Company ID

            com.idSpecified = True
            objContract.buyerCompany = com

            objContract.tenderCode = "tender_572" ''test

            Dim contractorCompany As New Company()
            contractorCompany.id = Convert.ToUInt64(ViewState("Supplier_Code"))
            contractorCompany.idSpecified = True
            objContract.mainContractor = contractorCompany
            objContract.currency = ddlCurrency.SelectedItem.Text
            objContract.status = ddlStatus.SelectedValue
            objContract.totalPrice = Convert.ToDouble(txtTotalValue.Text)
            objContract.creationDate = GetMDYDate(txtPreparedDate.Text).ToString("MM/dd/yyyy") + " 00:00:00 +05:00"
            objContract.description = txtComment.Text ''commnent by zubaid for duplication of comment feild
            objContract.creationDateSpecified = True

            objContract.startDateTime = GetMDYDate(txtPreparedDate.Text).ToString("MM/dd/yyyy") + " 00:00:00 +05:00"

            objContract.startDateTimeSpecified = True


            Dim EndDate As DateTime = GetMDYDate(txtPreparedDate.Text).AddYears(1).ToString("MM/dd/yyyy") + " 00:00:00 +05:00"
            objContract.endDateTime = EndDate

            objContract.endDateTimeSpecified = True

            objContract.value = Convert.ToDouble(txtTotalValue.Text)
            objContract.valueSpecified = True
            objContract.internalReference = POID

            objContract.renewalAlertFlagSpecified = False
            objContract.renewalAlertFlagSpecified = True
            If txtModifiedDate.Text <> "" Then

                objContract.lastUpdateDate = GetMDYDate(txtModifiedDate.Text).ToString("MM/dd/yyyy") + " 00:00:00 +05:00"
            End If

            Dim objUserData As New ContractService.UserData

            objUserData.name = ddlPreparedBy.SelectedValue
            objContract.creatorUser = objUserData
            'objContract.contractType = "UBL Con Test"
            objContract.contractType = "UBL PO"
            Dim objListOfAdditionalInfo As New List(Of AdditionalInfo)()
            Dim objListOfAdditionalColumns As New List(Of AdditionalInfoValue)()

            Dim objSingleInfo As New AdditionalInfo()
            Dim objSinleValue As New AdditionalInfoValue()
            objSingleInfo.name = "PO ID"
            objSingleInfo.type = "Text"
            objSinleValue.Value = POID
            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()
            objSingleInfo.name = "Sales Tax Amount"
            objSingleInfo.type = "number"

            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()
            objSingleInfo.name = "Comment"
            objSingleInfo.type = "Text"
            objSinleValue.Value = txtSendingReason.Text '"POF151600023" 
            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()
            objSingleInfo.name = "Sales Tax WH %"
            objSingleInfo.type = "number"

            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Sales Tax WH Amount"
            objSingleInfo.type = "number"

            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Income Tax WH %"
            objSingleInfo.type = "number"

            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Income Tax WH Amount"
            objSingleInfo.type = "number"

            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Delivery By"
            objSingleInfo.type = "date"
            objSinleValue.Value = GetYMDDate(txtDeliveryDate.Text)
            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Delivery Address"
            objSingleInfo.type = "text"
            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Delivery To Email"
            objSingleInfo.type = "text"
            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)


            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Order For Email"
            objSingleInfo.type = "text"

            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)


            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Order For Detail"
            objSingleInfo.type = "text"

            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Contact Person"
            objSingleInfo.type = "text"
            objSinleValue.Value = txtContactPerson.Text
            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Sales Tax No."
            objSingleInfo.type = "text"
            objSinleValue.Value = txtSalesTaxNo.Text
            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Delivery To"
            objSingleInfo.type = "text"
            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Deliver To Contact No."
            objSingleInfo.type = "text"
            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Order For Contact No."
            objSingleInfo.type = "text"

            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Prepared By Email"
            objSingleInfo.type = "text"
            objSinleValue.Value = lblInitiatorEmail.Text
            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Prepared By Contact No."
            objSingleInfo.type = "text"
            objSinleValue.Value = lblInitiatorPhoneNo.Text
            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Gross Value "
            objSingleInfo.type = "number"

            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)

            objSingleInfo = New AdditionalInfo()
            objSinleValue = New AdditionalInfoValue()
            objListOfAdditionalColumns = New List(Of AdditionalInfoValue)()

            objSingleInfo.name = "Total Value "
            objSingleInfo.type = "number"
            objSinleValue.Value = Convert.ToDouble(txtTotalValue.Text).ToString() 'txtWHTRate.Text '"POF151600023" 
            objListOfAdditionalColumns.Add(objSinleValue)
            objSingleInfo.values = objListOfAdditionalColumns.ToArray()
            objListOfAdditionalInfo.Add(objSingleInfo)
            objContract.value = Convert.ToDouble(txtTotalValue.Text)
            'Dim objListOfItemAdditionalColumns As New List(Of AdditionalInfoValue)()

            Dim dt As New DataTable()
            dt = DirectCast(Session(txtTransactionID.Text.Trim + "POItemDetailTable"), DataTable)
            Dim objContractRows As ContractRow = Nothing
            Dim objListOfContractRows As New List(Of ContractRow)

            For Each datarow As DataRow In dt.Rows

                Dim objListOfItemAdditionalInfo As New List(Of AdditionalInfo)()
                Dim objListOfItemAdditionalColumns As New List(Of AdditionalInfoValue)()


                Dim objSingleItemInfo As New AdditionalInfo()
                Dim objSinleItemValue As New AdditionalInfoValue()
                objSingleItemInfo.name = "Net Payable Value "
                objSingleItemInfo.type = "number"

                objListOfItemAdditionalColumns.Add(objSinleItemValue)
                objSingleItemInfo.values = objListOfItemAdditionalColumns.ToArray()
                objListOfAdditionalInfo.Add(objSingleItemInfo)
                objSingleItemInfo = New AdditionalInfo()
                objSinleItemValue = New AdditionalInfoValue()
                objListOfItemAdditionalColumns = New List(Of AdditionalInfoValue)()
                objSingleItemInfo.name = "Sales Tax %"
                objSingleItemInfo.type = "number"
                objSinleItemValue.Value = Convert.ToDouble(datarow("Tax_Rate")).ToString()
                objListOfItemAdditionalColumns.Add(objSinleItemValue)
                objSingleItemInfo.values = objListOfItemAdditionalColumns.ToArray()
                objListOfAdditionalInfo.Add(objSingleItemInfo)

                objContractRows = New ContractRow()
                objContractRows.reference = Convert.ToString(datarow("Item_ID"))
                objContractRows.description = Convert.ToString(datarow("Item_Name"))
                objContract.title = "Purchase Order (" + Convert.ToString(datarow("Item_Name")) + ")"
                objContractRows.showQuantity = 1
                objContractRows.showQuantitySpecified = True

                objContractRows.quantity = Convert.ToInt64(datarow("Ordered_Quantity"))
                objContractRows.quantitySpecified = True
                objContractRows.unitPrice = Convert.ToDouble(datarow("Unit_Price"))
                objContractRows.unitPriceSpecified = True
                objContractRows.uom = Convert.ToString(datarow("Measurement_Type"))
                objContractRows.prCode = Convert.ToString(datarow("Source_Transaction_ID")) '"PRR151600012"

                objListOfContractRows.Add(objContractRows)
            Next
            objContract.additionalInfos = objListOfAdditionalInfo.ToArray()
            objContract.rows = objListOfContractRows.ToArray()
            Dim objImportContractResponse As New ImportContractResponse()
            Dim objImportContractRequest As New ImportContractRequest()
            objImportContractRequest.operationCode = "CREATE_FROM_TEMPLATE"
            objContract.templateReferenceCode = "con_34"
            objImportContractRequest.contract = objContract

            Dim xmlserializer As New XmlSerializer(objImportContractRequest.GetType())
            Using textwriter As New StringWriter()
                xmlserializer.Serialize(textwriter, objImportContractRequest)
                Dim str As String
                str = textwriter.ToString()
            End Using
            ' Import The Contract Here '
            objImportContractResponse = contractsClient.importContract(objImportContractRequest)

            ''Add by Zubaid after comformation for ghufran it will be enable
            If objImportContractResponse.contractId = 0 Then
                Throw New Exception("PO not uploaded to bravo!")
                ''Throw "asdf"
            End If

            ' Start Activation Of The Contract
            Dim objWorkflowClient As New ContractWorkflowClient()
            Dim objPriceProposalContractData As New PriceProposalContractData()

            objWorkflowClient.Open()
            Dim objPriceSubmit As New PriceSubmitContractData()
            Dim objapproveRequest As New approvePriceListRequest()

            objPriceSubmit.contractId = Convert.ToUInt64(objImportContractResponse.contractId)
            objPriceSubmit.contractIdSpecified = True
            objPriceProposalContractData.contractId = Convert.ToUInt64(objImportContractResponse.contractId)
            objPriceProposalContractData.contractIdSpecified = True

            Dim objActivateContractRequest As New activateContractRequest()
            Dim objActivateContractData As New ActivateContractData()
            objActivateContractData.contractId = Convert.ToUInt64(objImportContractResponse.contractId) ' 1962 
            objActivateContractData.contractIdSpecified = True
            objActivateContractData.forcePriceApproval = 1
            objActivateContractData.forcePriceApprovalSpecified = True
            objActivateContractRequest.activateContractReq = objActivateContractData
            Dim objContractResponse As New activateContractResponse()
            Dim objActivateResult As New WorkflowResult()
            Dim objPriceResult As New WorkflowResult()
            Dim objPriceProposal As New WorkflowResult()
            'Submitting the Price 
            objapproveRequest.priceListApproveReq = objPriceProposalContractData

            'Submitting the Activate Request
            objActivateResult = objWorkflowClient.activateContract(objActivateContractData)


            ' Start Editing Conrtact Info
            Dim objContractorEditingAdditionalInfoRequest As New startMainContractorEditingAdditionalInfoRequest()
            Dim objContractDataForWorkFlow As New ContractData()
            objContractDataForWorkFlow.contractId = Convert.ToUInt64(objImportContractResponse.contractId) '1962
            objContractDataForWorkFlow.contractIdSpecified = True

            objContractorEditingAdditionalInfoRequest.startMainContractorEditingAdditionalInfoReq = objContractDataForWorkFlow
            Dim objEditingWorkflowResult As New WorkflowResult()
            objEditingWorkflowResult = objWorkflowClient.startMainContractorEditingAdditionalInfo(objContractDataForWorkFlow)


            objWorkflowClient.Close()

            isUploaded = True
        Catch ex As Exception
            Me.lblError12.Text = ex.ToString
        End Try
        Return isUploaded
    End Function
    Private Function VerifyItemRecord() As Boolean
        If Not Session(txtTransactionID.Text.Trim + "POItemDetailTable") Is Nothing Then
            ' Verify whther Item detail exists

            For Each row As GridViewRow In Me.gvPOItemDetail.Rows
                If Not IsItemRowValid(row) Then
                    Return False
                    Exit Function
                End If
            Next

            Return True
        End If
    End Function
    Private Function IsItemRowValid(ByVal row As GridViewRow) As Boolean
        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "POItemDetailTable")
        Dim dr() As DataRow = dt.Select("SNO ='" + row.Cells(1).Text + "'")

        Dim txtItemDescription As TextBox = CType(row.FindControl("txtItemDescriptionEdit"), TextBox)

        Dim hdnUnorderedQuantity As HiddenField = CType(row.FindControl("hdnUnorderedQuantity"), HiddenField)
        Dim txtItemQuantity As TextBox = CType(row.FindControl("txtItemQuantityEdit"), TextBox)
        Dim rfvItemQuantity As RequiredFieldValidator = CType(row.FindControl("rfvItemQuantityEdit"), RequiredFieldValidator)
        Dim revItemQuantity As RegularExpressionValidator = CType(row.FindControl("revItemQuantityEdit"), RegularExpressionValidator)
        revItemQuantity.Enabled = True
        rfvItemQuantity.Enabled = True

        Dim txtItemUnitPrice As TextBox = CType(row.FindControl("txtItemUnitPriceEdit"), TextBox)
        Dim revItemUnitPrice As RegularExpressionValidator = CType(row.FindControl("revItemUnitPriceEdit"), RegularExpressionValidator)
        Dim rfvItemUnitPrice As RequiredFieldValidator = CType(row.FindControl("rfvItemUnitPriceEdit"), RequiredFieldValidator)
        ' revItemUnitPrice.Enabled = True
        rfvItemUnitPrice.Enabled = True

        Dim txtTaxRate As Label = CType(row.FindControl("txtTaxRateEdit"), Label)
        Dim txtFEDRate As TextBox = CType(row.FindControl("txtFEDRateEdit"), TextBox)
        Page.Validate()
        If Page.IsValid = True Then
            'set data into row

            If CInt(txtItemQuantity.Text.Trim) > CInt(hdnUnorderedQuantity.Value) Then
                Me.lblerror.Visible = True
                Me.lblerror.Text = "Error: The quantity at S.No. " & dr(0)("SNO") & " is over mentioned. Please check Source Quantity."
                Return False
                Exit Function
            End If

            If CInt(txtItemQuantity.Text.Trim) = 0 Then
                Me.lblerror.Visible = True
                Me.lblerror.Text = "Error: The quantity at S.No. " & dr(0)("SNO") & " should be greater than 0."
                Return False
                Exit Function
            End If

            dr(0)("Item_Description") = txtItemDescription.Text.Trim
            dr(0)("Ordered_Quantity") = txtItemQuantity.Text.Trim
            ''  dr(0)("Tax_Rate") = txtTaxRate.Text.Trim  ' GST
            dr(0)("FED_Rate") = 0 ''txtFEDRate.Text.Trim  '' Other tax
            dr(0)("Unit_Price") = txtItemUnitPrice.Text.Trim

            ''''''''''''''''''''' temp comment ''''''''''''''''''''''''''''''
            Dim _ta As Double = dr(0)("Ordered_Quantity") * dr(0)("Unit_Price")
            'Dim _tst As Double = dr(0)("Ordered_Quantity") * dr(0)("Unit_Price")

            dr(0)("Total_Amount") = _ta
            'dr(0)("Tax_Amount") = _ta * dr(0)("Tax_Rate") / 100
            'dr(0)("FED_Amount") = Math.Round(_ta * dr(0)("FED_Rate") / 100, MidpointRounding.AwayFromZero)
            'dr(0)("Net_Amount") = _ta + dr(0)("Tax_Amount") + dr(0)("FED_Amount")


            ''''''''''''''''''''''''''tenp comment end '''''''''''''''''''''''''' 

            'ViewState("GrossAmount") = ViewState("GrossAmount") + dr(0)("Total_Amount") '' Gross Value
            'ViewState("TotalSTAmount") = ViewState("TotalSTAmount") + dr(0)("Tax_Amount") '' 
            'ViewState("TotalOTAmount") = ViewState("TotalOTAmount") + dr(0)("FED_Amount") '' 
            'ViewState("NetAmount") = ViewState("NetAmount") + dr(0)("Net_Amount") '' Total Value

            Me.lblerror.Text = ""
            Return True
        End If

        Return False
    End Function
    Private Function IsServiceRowValid(ByVal row As GridViewRow) As Boolean
        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "POServiceDetailTable")
        Dim dr() As DataRow = dt.Select("SNO ='" + row.Cells(1).Text + "'")

        Dim txtServiceDescription As TextBox = CType(row.FindControl("txtServiceDescriptionEdit"), TextBox)
        Dim txtServiceQuantity As TextBox = CType(row.FindControl("txtServiceQuantityEdit"), TextBox)
        Dim rfvServiceQuantity As RequiredFieldValidator = CType(row.FindControl("rfvServiceQuantityEdit"), RequiredFieldValidator)
        Dim revServiceQuantity As RegularExpressionValidator = CType(row.FindControl("revServiceQuantityEdit"), RegularExpressionValidator)

        revServiceQuantity.Enabled = True
        rfvServiceQuantity.Enabled = True

        Dim txtServiceTotalAmount As TextBox = CType(row.FindControl("txtServiceTotalAmountEdit"), TextBox)
        Dim revServiceTotalAmount As RegularExpressionValidator = CType(row.FindControl("revServiceTotalAmountEdit"), RegularExpressionValidator)
        Dim rfvServiceTotalAmount As RequiredFieldValidator = CType(row.FindControl("rfvServiceTotalAmountEdit"), RequiredFieldValidator)
        revServiceTotalAmount.Enabled = True
        rfvServiceTotalAmount.Enabled = True

        Dim txtServiceOneTimeChargesEdit As TextBox = CType(row.FindControl("txtServiceOneTimeChargesEdit"), TextBox)

        Dim txtServiceTaxRate As TextBox = CType(row.FindControl("txtServiceTaxRateEdit"), TextBox)

        Page.Validate()
        If Page.IsValid = True Then
            'set data into row

            Dim _sta As Double = txtServiceTotalAmount.Text

            ''dr(0)("Total_Amount") = _ta

            ''''''''''''''''''' temp comment ''''''''''''''''''''''
            dr(0)("Total_Amount") = txtServiceTotalAmount.Text.Trim
            dr(0)("Service_Description") = txtServiceDescription.Text.Trim
            dr(0)("Quantity") = txtServiceQuantity.Text
            dr(0)("One_Time_Charges") = txtServiceOneTimeChargesEdit.Text

            ''''''''''''''''''' temp comment end ''''''''''''''''''''''

            Dim _ta As Double = (dr(0)("Quantity") * dr(0)("Total_Amount")) + dr(0)("One_Time_Charges")

            dr(0)("Total_AmountA") = _ta

            ''''''''''''''''''' temp comment ''''''''''''''''''''''
            dr(0)("Tax_Rate") = txtServiceTaxRate.Text.Trim
            ' '''''dr(0)("Tax_Amount") = Math.Round(_sta * dr(0)("Tax_Rate") / 100, MidpointRounding.AwayFromZero)
            dr(0)("Tax_Amount") = Math.Round(_ta * dr(0)("Tax_Rate") / 100, MidpointRounding.AwayFromZero)
            dr(0)("Net_Amount") = _ta + dr(0)("Tax_Amount")


            ''''''''''''''''''' temp comment end ''''''''''''''''''''''

            ViewState("GrossAmount") = ViewState("GrossAmount") + dr(0)("Total_AmountA") '' Gross Value
            ViewState("TotalSTAmount") = ViewState("TotalSTAmount") + dr(0)("Tax_Amount") '' 
            ViewState("NetAmount") = ViewState("NetAmount") + dr(0)("Net_Amount") '' Total Value

            Return True
        End If

        Return False
    End Function
    Protected Sub btnLoadItems_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLoadItems.Click

        If String.IsNullOrWhiteSpace(txtTransaction_ID.Text) Then
            lblerror.Text = "Please select a Purchase Request from PR Detail list to proceed."
            lblerror.Visible = True
            lblerror.Focus()
            Return
        End If

        Dim rstSameDepartments = POBO.GetCheckSameDepartments(txtTransaction_ID.Text, txtDepartment_ID.Text)
        If (rstSameDepartments.ResultSet.Tables(0).Rows.Count > 1) Then
            lblerror.Text = "Please select similiar PR(s)."
            lblerror.Visible = True
            Return
        End If

        Dim rst1 As Result = POBO.GetCheckpoParameter(txtExpenseType.Text.Trim, txtBudgeted.Text.Trim, txtCatalogue.Text.Trim, IIf(txtPRType.Text.Trim = "", ddlPRType.SelectedItem.Text, txtPRType.Text.Trim), txtOverGroupCategory.Text)
        If (rst1.ResultSet.Tables(0).Rows.Count > 1) Then
            lblerror.Text = "Please select similiar PR(s)"
            lblerror.Visible = True
            Return
        Else

            Dim Isbudgted As Boolean = rst1.ResultSet.Tables(0).Rows(0)("Is_Budgted")
            Dim isCatalog As Boolean = rst1.ResultSet.Tables(0).Rows(0)("Is_Catalogue")
            Dim Expense_Type_ID As String = rst1.ResultSet.Tables(0).Rows(0)("Expenditure_Type_ID")
            Dim PRType As String = rst1.ResultSet.Tables(0).Rows(0)("AMR_Type_ID")
            Dim Expense_Type As String = rst1.ResultSet.Tables(0).Rows(0)("iExpense_Type")
            lblerror.Text = ""
            ItemTypeID.Text = Expense_Type_ID.Trim
            Budgeted.Checked = Isbudgted
            ExpenditureTypeName.Visible = True
            lblExpenditureType.Visible = True
            lblIscatalogue.Visible = True
            rdbListedItems1.Visible = True
            rdbUnListedItems2.Visible = True
            ddlPRType.Visible = True

            lblPoType.Visible = True
            lblBudgeted.Visible = True
            Budgeted.Visible = True

            Dim rst2 As Result = AMRBO.GetPrType(isCatalog)
            Me.ddlPRType.DataSource = rst2.ResultSet.Tables(0)
            Me.ddlPRType.DataValueField = "AMR_Type_ID"
            Me.ddlPRType.DataTextField = "AMR_Type_Name"
            Me.ddlPRType.SelectedValue = PRType
            Me.ddlPRType.DataBind()

            If (isCatalog = True) Then
                rdbListedItems1.Checked = True
                rdbUnListedItems2.Checked = False
            Else
                rdbUnListedItems2.Checked = True
                rdbListedItems1.Checked = False
            End If
            ExpenditureTypeName.Text = Expense_Type
            ItemTypeID.Text = Expense_Type_ID
            txtOvergroupcategory_ID.Text = rst1.ResultSet.Tables(0).Rows(0)("Category_ID")

            Dim cerType = 0

            If (txtTransaction_ID.Text <> "") Then

                Dim rst As Result = POBO.GetPOItemDetailData(hdnSupplierId.Value, txtTransaction_ID.Text, chkShowNonCataloguePR.Checked, ViewState("POID"))

                If rst.IsSuccessful Then
                    'hussain code for cer type Aug-22
                    ' for Cer type assign value as per generated PR

                    If ddlPRType.SelectedValue = AMRTypeMaster.CER Then
                        'hussain ali : code for generating cer type dd
                        'PopulateCERTypeDD()
                        GetCERType(rst.ResultSet.Tables(0).Rows(0)("CER_Type_Id"))
                    End If

                    'If rst.ResultSet.Tables(0).Columns.Contains("CER_Type_Id") Then
                    '    cerType = rst.ResultSet.Tables(0).Rows(0)("CER_Type_Id")
                    '    'now removing the extra column from DB (we are not saving this in the DB)
                    '    rst.ResultSet.Tables(0).Columns.Remove("CER_Type_Id")
                    'End If

                    Session(txtTransactionID.Text.Trim + "POItemDetailTable") = CreatePOSourceItemDetailTable()
                    Session(txtTransactionID.Text.Trim + "POItemDetailTable") = rst.ResultSet.Tables(0)
                    fillGVItemDetail(Session(txtTransactionID.Text.Trim + "POItemDetailTable"))

                    If chkShowNonCataloguePR.Checked = False Then
                        Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail") = rst.ResultSet.Tables(1)
                        fillGVgvpaymentTermOnCatalogue(Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail"))
                    End If

                    If (chkShowNonCataloguePR.Checked = True) Then

                        For Each gvr As GridViewRow In gvPOItemDetail.Rows

                            Dim unitPrice As TextBox = DirectCast(gvr.FindControl("txtItemUnitPriceEdit"), TextBox)
                            Dim txtItemQuantityEdit As TextBox = DirectCast(gvr.FindControl("txtItemQuantityEdit"), TextBox)
                            Dim txtUnorderedQuantity As TextBox = DirectCast(gvr.FindControl("txtUnorderedQuantity"), TextBox)
                            txtItemQuantityEdit.Text = txtUnorderedQuantity.Text
                            unitPrice.Enabled = True
                        Next

                    Else
                        For Each gvr As GridViewRow In gvPOItemDetail.Rows

                            Dim unitPrice As TextBox = DirectCast(gvr.FindControl("txtItemUnitPriceEdit"), TextBox)
                            Dim txtItemQuantityEdit As TextBox = DirectCast(gvr.FindControl("txtItemQuantityEdit"), TextBox)
                            Dim txtUnorderedQuantity As TextBox = DirectCast(gvr.FindControl("txtUnorderedQuantity"), TextBox)
                            txtItemQuantityEdit.Text = txtUnorderedQuantity.Text
                            unitPrice.Enabled = False
                        Next

                    End If

                    If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                        Me.lblerror.Visible = True
                        Me.lblerror.Text = "PR Reference is invalid, Cancelled, Not Approved or PO is already Generated!"
                        btnSubmit.Visible = False
                    Else

                        Me.lblerror.Text = ""
                        btnSubmit.Visible = True
                    End If


                Else
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = rst.Message
                End If
            End If
            'hussain code for cer type Aug-22
            ' for CER type
            'GetCERType(cerType)
        End If
    End Sub
    Protected Sub fillGVItemDetail(ByVal dt As DataTable)

        Me.gvPOItemDetail.Visible = True
        Me.gvPOItemDetail.DataSource = dt
        Me.gvPOItemDetail.DataBind()

        FlagSupplierEnabled = True

    End Sub

    Protected Sub gvClosureAttachmentDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvClosureAttachment.RowCommand

        Dim fileName As String

        If e.CommandName.Equals("Add") Then

            Dim ddlAMRAttachmentType As DropDownList = DirectCast(Me.gvClosureAttachment.FooterRow.FindControl("ddlPOAttachmentTypeAdd"), DropDownList)
            Dim rfvAMRAttachmentType As RequiredFieldValidator = DirectCast(Me.gvClosureAttachment.FooterRow.FindControl("rfvPOAttachmentTypeAdd"), RequiredFieldValidator)
            rfvAMRAttachmentType.Enabled = True

            Dim fuAttachment As FileUpload = DirectCast(Me.gvClosureAttachment.FooterRow.FindControl("fuAttachmentAdd"), FileUpload)
            Dim rfvAttachment As RequiredFieldValidator = DirectCast(Me.gvClosureAttachment.FooterRow.FindControl("rfvAttachmentAdd"), RequiredFieldValidator)
            rfvAttachment.Enabled = True

            Dim txtAttachmentRefNo As TextBox = DirectCast(Me.gvClosureAttachment.FooterRow.FindControl("txtAttachmentRefNoAdd"), TextBox)
            Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString

            If Page.IsValid = True Then
                lblerror.Text = String.Empty
                If fuAttachment.HasFile Then

                    Dim filesize = fuAttachment.PostedFile.ContentLength
                    Dim LengthValue As Integer = ConfigurationManager.AppSettings("AttachmentLimits")

                    If filesize <= LengthValue Then

                        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "PoClosureAttachmentDetail")

                        Dim path = ConfigurationManager.AppSettings("ProcurementAttachPath")
                        path += IIf(companyid = 1, "PSL/POAttachment", "HHL/POAttachment")
                        If Me.gvClosureAttachment.Rows(0).Visible = False Then
                            dt.Rows.Clear()
                        End If

                        Dim dr As DataRow = dt.NewRow()

                        dr("PO_Attachment_Detail_ID") = ViewState("POAttachmentDetailID") + 1
                        dr("PO_Attachment_Type_ID") = ddlAMRAttachmentType.SelectedValue
                        dr("PO_Attachment_Type_Name") = ddlAMRAttachmentType.SelectedItem.Text
                        dr("Attachment_Ref_No") = txtAttachmentRefNo.Text.Trim

                        If fuAttachment.HasFile Then

                            'fileName = ddlAMRAttachmentType.SelectedItem.Text & System.IO.Path.GetExtension(fuAttachment.PostedFile.FileName)
                            fileName = fuAttachment.FileName

                            If Request.QueryString("OperationMode") = "Edit" Then
                                fileName = String.Concat(txtTransactionID.Text.Trim & "-", ViewState("POAttachmentDetailID") + 1 & "-" & fileName)
                            Else
                                fileName = String.Concat(ViewState("POAttachmentDetailID") + 1 & "-" & fileName)
                            End If

                            If Not Directory.Exists(path) Then
                                Directory.CreateDirectory(path)
                            End If

                            Dim SaveLocation As String = path & "\" & fileName
                            fuAttachment.PostedFile.SaveAs(SaveLocation)
                            ViewState("str") = ViewState("str") & "," & fileName

                            dr("Attachment") = fileName

                        End If

                        dt.Rows.Add(dr)
                        dt.AcceptChanges()

                        ViewState("POAttachmentDetailID") = ViewState("POAttachmentDetailID") + 1

                        Session(txtTransactionID.Text.Trim + "PoClosureAttachmentDetail") = dt

                        Me.gvClosureAttachment.DataSource = dt
                        Me.gvClosureAttachment.DataBind()
                        Me.lblerror.Text = String.Empty
                        Me.lblerror.Visible = False
                    Else
                        Me.lblerror.Visible = True
                        Me.lblerror.Text = "File size must be equals or less than 15MB"
                        btnSaveasDraft.Visible = False
                        Exit Sub
                    End If
                Else
                    lblerror.Text = "Please select a file to upload."
                    btnSaveasDraft.Visible = False
                    '  Response.Write("<Script Language=JavaScript>alert('Please select a file to upload!')</Script>")
                    Exit Sub
                End If

            End If
        End If

    End Sub

    Protected Sub gvAttachmentDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvAttachmentDetail.RowCommand

        Dim fileName As String

        If e.CommandName.Equals("Add") Then

            Dim ddlAMRAttachmentType As DropDownList = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("ddlPOAttachmentTypeAdd"), DropDownList)
            Dim rfvAMRAttachmentType As RequiredFieldValidator = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("rfvPOAttachmentTypeAdd"), RequiredFieldValidator)
            rfvAMRAttachmentType.Enabled = True

            Dim fuAttachment As FileUpload = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("fuAttachmentAdd"), FileUpload)
            Dim rfvAttachment As RequiredFieldValidator = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("rfvAttachmentAdd"), RequiredFieldValidator)
            rfvAttachment.Enabled = True

            Dim txtAttachmentRefNo As TextBox = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("txtAttachmentRefNoAdd"), TextBox)
            Dim txtSupplier_Show As CheckBox = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("txtSupplier_Show"), CheckBox)
            Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString

            If Page.IsValid = True Then
                lblerror.Text = String.Empty
                If fuAttachment.HasFile Then
                    Dim filesize = fuAttachment.PostedFile.ContentLength
                    Dim LengthValue As Integer = ConfigurationManager.AppSettings("AttachmentLimits")
                    If filesize <= LengthValue Then
                        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "AttachmentDetailTable")
                        Dim path = ConfigurationManager.AppSettings("ProcurementAttachPath")
                        path += IIf(companyid = 1, "PSL/POAttachment", "HHL/POAttachment")
                        If Me.gvAttachmentDetail.Rows(0).Visible = False Then
                            dt.Rows.Clear()
                        End If

                        Dim dr As DataRow = dt.NewRow()

                        dr("PO_Attachment_Detail_ID") = ViewState("POAttachmentDetailID") + 1
                        dr("PO_Attachment_Type_ID") = ddlAMRAttachmentType.SelectedValue
                        dr("PO_Attachment_Type_Name") = ddlAMRAttachmentType.SelectedItem.Text
                        dr("Attachment_Ref_No") = txtAttachmentRefNo.Text.Trim
                        dr("Is_Supplier_Show") = txtSupplier_Show.Checked
                        If fuAttachment.HasFile Then

                            'fileName = ddlAMRAttachmentType.SelectedItem.Text & System.IO.Path.GetExtension(fuAttachment.PostedFile.FileName)
                            fileName = fuAttachment.FileName

                            If Request.QueryString("OperationMode") = "Edit" Then
                                fileName = String.Concat(txtTransactionID.Text.Trim & "-", ViewState("POAttachmentDetailID") + 1 & "-" & fileName)
                            Else
                                fileName = String.Concat(ViewState("POAttachmentDetailID") + 1 & "-" & fileName)
                            End If

                            If Not Directory.Exists(path) Then
                                Directory.CreateDirectory(path)
                            End If

                            Dim SaveLocation As String = path & "\" & fileName
                            fuAttachment.PostedFile.SaveAs(SaveLocation)
                            ViewState("str") = ViewState("str") & "," & fileName

                            dr("Attachment") = fileName

                        End If

                        dt.Rows.Add(dr)
                        dt.AcceptChanges()

                        ViewState("POAttachmentDetailID") = ViewState("POAttachmentDetailID") + 1
                        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = dt

                        Me.gvAttachmentDetail.DataSource = dt
                        ''gvItemDetail.Columns(10).Visible = False
                        Me.gvAttachmentDetail.DataBind()
                        Me.lblerror.Text = String.Empty
                        Me.lblerror.Visible = False
                    Else
                        Me.lblerror.Visible = True
                        Me.lblerror.Text = "File size must be equals or less than 15MB"
                        btnSaveasDraft.Visible = False
                        Exit Sub
                    End If
                Else
                    lblerror.Text = "Please select a file to upload."
                    btnSaveasDraft.Visible = False
                    '  Response.Write("<Script Language=JavaScript>alert('Please select a file to upload!')</Script>")
                    Exit Sub
                End If

            End If
        End If

    End Sub
    Protected Sub gvAttachmentDetail_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs)

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "AttachmentDetailTable")
        Dim companyid = UserProfileInfo.GetProfile.CompanyID.ToString()
        Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
        path += IIf(companyid = 1, "PSL/POAttachment", "HHL/POAttachment")
        Dim SaveLocation As String = path & "\" & dt.Rows(e.RowIndex)("Attachment").ToString()
        System.IO.File.Delete(SaveLocation)

        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()

        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = dt

        fillGVAttachmentDetail(dt)

    End Sub

    Protected Sub gvClosureAttachment_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "PoClosureAttachmentDetail")
        Dim companyid = UserProfileInfo.GetProfile.CompanyID.ToString()
        Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
        path += IIf(companyid = 1, "PSL/POAttachment", "HHL/POAttachment")
        Dim SaveLocation As String = path & "\" & dt.Rows(e.RowIndex)("Attachment").ToString()
        System.IO.File.Delete(SaveLocation)

        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()

        Session(txtTransactionID.Text.Trim + "PoClosureAttachmentDetail") = dt

        fillGVClosureAttachmentDetail(dt)

    End Sub

    Protected Sub btnCalculate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCalculate.Click
        CalculateAdvanceTaxAmount()
    End Sub
    Protected Sub CalculateAdvanceTaxAmount()
        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "POItemDetailTable")
        Dim TotalValue As Decimal
        Dim TotalTax As Decimal
        Dim SumofOrderedQty As Integer
        For Each gvr As GridViewRow In gvPOItemDetail.Rows

            Dim Quantity As TextBox = DirectCast(gvr.FindControl("txtItemQuantityEdit"), TextBox)
            Dim Unit_Price As TextBox = DirectCast(gvr.FindControl("txtItemUnitPriceEdit"), TextBox)
            Dim Un_order_Qty As TextBox = DirectCast(gvr.FindControl("txtUnorderedQuantity"), TextBox)
            Dim ddlgsttax As DropDownList = DirectCast(gvr.FindControl("ddlgsttax"), DropDownList)
            Dim txttotalamount As TextBox = DirectCast(gvr.FindControl("txttotalamount"), TextBox)
            Dim txtTaxValue As TextBox = DirectCast(gvr.FindControl("txtTaxValue"), TextBox)
            Dim txtItemDescriptionEdit As TextBox = DirectCast(gvr.FindControl("txtItemDescriptionEdit"), TextBox)

            ViewState("SNO") = gvPOItemDetail.DataKeys(gvr.RowIndex).Values(0).ToString()

            Dim txtOrderedQuantity As TextBox = DirectCast(gvr.FindControl("txtOrderedQuantity"), TextBox)

            'If CDbl(Unit_Price.Text.Trim) = 0.0 Then

            '    dt.Rows(gvr.RowIndex)("NET_Amount") = (Quantity.Text.Trim * Unit_Price.Text.Trim)
            '    dt.Rows(gvr.RowIndex)("TotalPer") = 0
            '    dt.Rows(gvr.RowIndex)("TotalTaxValue") = 0
            '    dt.Rows(gvr.RowIndex)("Unit_Price") = (Unit_Price.Text.Trim)
            '    dt.Rows(gvr.RowIndex)("Total_Amount") = 0
            '    'dt.AcceptChanges()

            '    'Session(txtTransactionID.Text.Trim + "POItemDetailTable") = dt
            '    'fillGVItemDetail(Session(txtTransactionID.Text.Trim + "POItemDetailTable"))

            '    'If chkShowNonCataloguePR.Checked = False Then
            '    '    Unit_Price.Enabled = False
            '    'Else
            '    '    Unit_Price.Enabled = True
            '    'End If

            '    lblerror.Text = "Unit price must be greater than 0."

            '    lblerror.Visible = True
            '    btnSubmit.Visible = False
            '    btnSaveasDraft.Visible = False

            '    Return
            'End If

            If (CInt(Quantity.Text.Trim) > CInt(Un_order_Qty.Text.Trim)) And CInt(Un_order_Qty.Text.Trim) <> 0 Then

                lblerror.Text = "Order Quantity must not be greater than Un-Ordered Quantity."
                lblerror.Visible = True
                btnSubmit.Visible = False
                btnSaveasDraft.Visible = False
                Return
            Else

                'If (Quantity.Text.Trim = 0) Then
                '    lblerror.Text = "Order quantity should not be zero."
                '    lblerror.Visible = True
                '    btnSubmit.Visible = False
                '    btnSaveasDraft.Visible = False
                '    Return
                'End If


                If (Unit_Price.Text.Trim = 0) Then
                    lblerror.Text = "Unit Price should not be zero."
                    lblerror.Visible = True
                    btnSubmit.Visible = False
                    btnSaveasDraft.Visible = False
                    Return
                End If

                If (Quantity.Text.Trim <> 0) Then

                    lblerror.Text = ""
                    lblerror.Visible = False
                    If (Session("UserType") = "E") Then
                        btnSubmit.Visible = True
                    End If

                End If

                'TotalValue += (Quantity.Text.Trim * Unit_Price.Text.Trim)

                Dim Totalcalc As Decimal
                Dim TotalTaxcalc As Decimal
                If (ddlgsttax.SelectedValue = "0.00") Then
                    Totalcalc = (Convert.ToDecimal((Quantity.Text.Trim * Unit_Price.Text.Trim)) * 0 / 100)
                    txttotalamount.Text = Totalcalc
                Else
                    Totalcalc = (Convert.ToDecimal((Quantity.Text.Trim * Unit_Price.Text.Trim)) * Convert.ToDecimal(ddlgsttax.SelectedItem.Text) / 100)
                    txttotalamount.Text = Totalcalc

                End If

                TotalTaxcalc = ((Convert.ToDecimal((Quantity.Text.Trim * Unit_Price.Text.Trim)) + Convert.ToDecimal(txttotalamount.Text)))
                txtTaxValue.Text = TotalTaxcalc



                dt.Rows(gvr.RowIndex)("Ordered_Quantity") = Quantity.Text.Trim
                dt.Rows(gvr.RowIndex)("Total_Amount") = (Quantity.Text.Trim * Unit_Price.Text.Trim)
                dt.Rows(gvr.RowIndex)("NET_Amount") = (Quantity.Text.Trim * Unit_Price.Text.Trim)
                dt.Rows(gvr.RowIndex)("Unit_Price") = (Unit_Price.Text.Trim)
                dt.Rows(gvr.RowIndex)("Item_Description") = (txtItemDescriptionEdit.Text)
                If (ddlgsttax.SelectedValue <> "0.00") Then
                    dt.Rows(gvr.RowIndex)("GstTax") = ddlgsttax.SelectedItem.Text
                End If

                If (ddlgsttax.SelectedValue = "0.00") Then
                    dt.Rows(gvr.RowIndex)("GstTax") = ddlgsttax.SelectedValue
                End If

                dt.Rows(gvr.RowIndex)("TotalPer") = Totalcalc
                dt.Rows(gvr.RowIndex)("TotalTaxValue") = TotalTaxcalc

                'Unit_Price()
                'TotalValue += (Quantity.Text.Trim * Unit_Price.Text.Trim) + Totalcalc
                SumofOrderedQty += Quantity.Text.Trim
                TotalValue += TotalTaxcalc

                Dim dr = dt.Select("SNO=" + ViewState("SNO"))

                'dr(0)("Item_Description") = txtItemDescriptionEdit.Text

                dt.AcceptChanges()

            End If

        Next

        Session(txtTransactionID.Text.Trim + "POItemDetailTable") = dt
        fillGVItemDetail(Session(txtTransactionID.Text.Trim + "POItemDetailTable"))
        txtTotalValue.Text = TotalValue

        For Each gvr As GridViewRow In gvPOItemDetail.Rows
            Dim Unit_Price As TextBox = DirectCast(gvr.FindControl("txtItemUnitPriceEdit"), TextBox)
            If chkShowNonCataloguePR.Checked = False Then
                Unit_Price.Enabled = False
            Else
                Unit_Price.Enabled = True
            End If
        Next

        gvPOItemDetail.FooterRow.Cells(15).Text = "Total (PKR)"
        gvPOItemDetail.FooterRow.Cells(15).Font.Bold = True
        gvPOItemDetail.FooterRow.Cells(15).Width = 100
        gvPOItemDetail.FooterRow.Cells(15).HorizontalAlign = HorizontalAlign.Right
        gvPOItemDetail.FooterRow.Cells(16).Text = String.Format("{0:#,##0.##}", TotalValue)
        gvPOItemDetail.FooterRow.Cells(16).Visible = True
        gvPOItemDetail.FooterRow.Cells(16).Font.Bold = True
        gvPOItemDetail.FooterRow.Cells(16).HorizontalAlign = HorizontalAlign.Right
        txtGrossValue.Visible = False
        txtGrossValue.Text = String.Format("{0:#,##0.##}", TotalValue)

        If SumofOrderedQty = 0 Then
            lblerror.Text = "Order quantity should not be zero."
            lblerror.Visible = True
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            Return
        ElseIf SumofOrderedQty > 0 Then
            lblerror.Text = ""
            lblerror.Visible = False
            If (Session("UserType") = "E") Then
                btnSubmit.Visible = True
                btnSaveasDraft.Visible = True
            End If
        End If

    End Sub

    <System.Web.Services.WebMethod()>
    Public Shared Function GetPOValue(ByVal POTransactionDate As DateTime) As String

        Try
            Dim right As New GetEmployeeByRights2()
            Return right.GetPOValue(POTransactionDate)
        Catch ex As Exception
            Throw ex
        End Try

    End Function

    <WebMethod()>
    <Script.Services.ScriptMethod()>
    Public Shared Function GetAMRList(
        ByVal prefixText As String,
        ByVal count As Integer, ByVal contextKey As String) As String()
        Dim dt As DataTable
        Dim dv As DataView
        Dim indx As Integer = 0
        Dim suggestions As List(Of String) = New List(Of String)

        Dim _obj As New PurchaseOrderBusinessObject

        dt = _obj.GetAMRTransactionIDListData(prefixText, contextKey).Tables(0)

        dv = dt.Copy.DefaultView
        For Each dvr As DataRowView In dv
            If indx <= count Then
                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Transaction_ID") + " -- " + dvr.Item("Supplier_Name"), dvr.Item("Transaction_ID")))
                indx += 1
            End If
        Next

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

    Private Sub sendSupplierPOMailWithAttachment(ByVal TransactionID As String, ByVal txtProperty As String, ByVal PrType As String, ByVal Expensetype As String, ByVal Request_Type As String, ByVal ApprovalAction As String, ByVal LastApproval As Boolean)
        Try

            Dim IsSuccessfull As Integer
            Dim Catalogue As String
            Dim RoutedName As String
            Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "AMRItemDetailTable")
            Dim TotalPrice As Decimal

            Dim EmailAddress, CcEmail, Subject As String
            CcEmail = ""

            Dim Prefix As String = TransactionID.Substring(0, 3)
            If (Prefix = "PSL") Then
                CompanyName = "Pakistan Services Limited"
            Else
                CompanyName = "Hashwani Hotels Limited"
            End If

            Dim rst As Result = AMRBO.GetEmailtable(Me.txtSendTo.Text, Prepare_By_Employee_ID.Text, hdnSupplierId.Value, txtBranch_ID.Text, "PO", txtTransactionID.Text.Trim)
            If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                Me.lblerror.Visible = True
                Me.lblerror.Text = "Email Address is not exist."
                Exit Sub
            ElseIf (LastApproval = False) Then

                EmailAddress = rst.ResultSet.Tables(0).Rows(0)(0).ToString() ''Get Email of Sendto
                RoutedName = rst.ResultSet.Tables(0).Rows(0)(1).ToString() ''Get Email of Sendto

                If String.IsNullOrWhiteSpace(rbIsApprovedBySupplier.SelectedValue) Then
                    rbIsApprovedBySupplier.SelectedValue = True
                End If

                If rbIsApprovedBySupplier.SelectedValue = False Then
                    CcEmail = rst.ResultSet.Tables(4).Rows(0)(0).ToString()
                End If

            Else
                EmailAddress = rst.ResultSet.Tables(3).Rows(0)(0).ToString() ''Get Email of Sendto
                RoutedName = rst.ResultSet.Tables(3).Rows(0)(1).ToString() ''Get Email of Sendto
                CcEmail = rst.ResultSet.Tables(1).Rows(0)(0).ToString()
            End If

            If Me.Budgeted.Checked = True Then
                IsBudgeted = "Yes"

            Else
                IsBudgeted = "No"
            End If

            If Me.rdbListedItems1.Checked = True Then
                Catalogue = "Yes"

            Else
                Catalogue = "No"
            End If

            TransactionID = IIf(txtTransactionID.Text = "", TransactionID, txtTransactionID.Text)
            Subject = Prefix & "-P2P-" & PrType & "-" & TransactionID
            Me.lblerror.Text = ""
            TotalPrice = txtTotalValue.Text
            IsSuccessfull = SendEmailToAllSupplierWithPDF(EmailAddress, Subject, TransactionID, dt, TotalPrice, ApprovalAction, txtProperty, Catalogue, IsBudgeted, PrType, Expensetype, RoutedName, CcEmail)
            If IsSuccessfull = 1 Then
                AMRBO.InsertEmailLogs(POFormID, TransactionID, AppUtility.GetEmployeeID, EmailAddress, "E", "E")
            End If

        Catch ex As Exception

            Me.lblerror.Text = "SMTP problem , email is not sent!"
        End Try

    End Sub

    Private Sub sendMail(ByVal TransactionID As String, ByVal txtProperty As String, ByVal PrType As String, ByVal Expensetype As String, ByVal Request_Type As String, ByVal ApprovalAction As String, ByVal LastApproval As Boolean)
        Try

            Dim IsSuccessfull As Integer
            Dim Catalogue As String
            Dim RoutedName As String
            Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "AMRItemDetailTable")
            Dim TotalPrice As Decimal

            Dim EmailAddress, CcEmail, Subject As String
            CcEmail = ""

            Dim Prefix As String = TransactionID.Substring(0, 3)
            If (Prefix = "PSL") Then
                CompanyName = "Pakistan Services Limited"
            Else
                CompanyName = "Hashwani Hotels Limited"
            End If

            Dim rst As Result = AMRBO.GetEmailtable(Me.txtSendTo.Text, Prepare_By_Employee_ID.Text, hdnSupplierId.Value, txtBranch_ID.Text, "PO", txtTransactionID.Text.Trim)
            If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                Me.lblerror.Visible = True
                Me.lblerror.Text = "Email Address is not exist."
                Exit Sub
            ElseIf (LastApproval = False) Then

                EmailAddress = rst.ResultSet.Tables(0).Rows(0)(0).ToString() ''Get Email of Sendto
                RoutedName = rst.ResultSet.Tables(0).Rows(0)(1).ToString() ''Get Email of Sendto

                If IsthislastApproval.Checked = True Then

                    If String.IsNullOrWhiteSpace(rbIsApprovedBySupplier.SelectedValue) Then

                        rbIsApprovedBySupplier.SelectedValue = True

                        If txtBranch_ID.Text = "1" Then
                            CcEmail = rst.ResultSet.Tables(4).Rows(0)(0).ToString()
                        Else
                            CcEmail = rst.ResultSet.Tables(5).Rows(0)(0).ToString()
                        End If


                    End If

                    If rbIsApprovedBySupplier.SelectedValue = True Then

                        If txtBranch_ID.Text = "1" Then
                            CcEmail = rst.ResultSet.Tables(4).Rows(0)(0).ToString()
                        Else
                            CcEmail = rst.ResultSet.Tables(5).Rows(0)(0).ToString()
                        End If

                    End If

                    If rbIsApprovedBySupplier.SelectedValue = False Then

                        If txtBranch_ID.Text = "1" Then
                            CcEmail = rst.ResultSet.Tables(4).Rows(0)(0).ToString()
                        Else
                            CcEmail = rst.ResultSet.Tables(5).Rows(0)(0).ToString()
                        End If

                    End If

                End If

            Else
                EmailAddress = rst.ResultSet.Tables(3).Rows(0)(0).ToString() ''Get Email of Sendto
                RoutedName = rst.ResultSet.Tables(3).Rows(0)(1).ToString() ''Get Email of Sendto
                CcEmail = rst.ResultSet.Tables(1).Rows(0)(0).ToString()
            End If

            If Me.Budgeted.Checked = True Then
                IsBudgeted = "Yes"

            Else
                IsBudgeted = "No"
            End If

            If Me.rdbListedItems1.Checked = True Then
                Catalogue = "Yes"

            Else
                Catalogue = "No"
            End If

            TransactionID = IIf(txtTransactionID.Text = "", TransactionID, txtTransactionID.Text)
            Subject = Prefix & "-P2P-" & PrType & "-" & TransactionID
            Me.lblerror.Text = ""
            TotalPrice = txtTotalValue.Text
            IsSuccessfull = SendEmailToAllApproval(EmailAddress, Subject, TransactionID, dt, TotalPrice, ApprovalAction, txtProperty, Catalogue, IsBudgeted, PrType, Expensetype, RoutedName, CcEmail)
            If IsSuccessfull = 1 Then
                AMRBO.InsertEmailLogs(POFormID, TransactionID, AppUtility.GetEmployeeID, EmailAddress, "E", "E")
            End If

        Catch ex As Exception

            Me.lblerror.Text = "SMTP problem , email is not sent!"
        End Try

    End Sub

    Function SendEmailToAllSupplierWithPDF(ToEmail As String, subject As String, TransactionID As String, dt As DataTable, TotalPrice As Decimal, ByVal ActionText As String, ByVal txtProperty As String, ByVal Catalogue As String, ByVal IsBudgeted As String, ByVal PrType As String, ByVal ExpenseType As String, ByVal RoutedName As String, Optional ByVal CcEmail As String = Nothing) As Integer
        Try
            Dim Prefix As String = TransactionID.Substring(0, 3)
            If (Prefix = "PSL") Then
                CompanyName = "Pakistan Services Limited"
            Else
                CompanyName = "Hashwani Hotels Limited"
            End If

            Dim MailBody(30) As String
            MailBody(0) = ActionText
            MailBody(1) = "PO No. "
            MailBody(2) = TransactionID

            MailBody(3) = "Corporate office/Property: "
            MailBody(4) = txtProperty

            MailBody(5) = "Budgeted: "
            MailBody(6) = IsBudgeted

            MailBody(7) = "PO Type: "
            MailBody(8) = PrType

            MailBody(9) = "Catalogue: "
            MailBody(10) = Catalogue

            MailBody(11) = "Expenditure Type: "
            MailBody(12) = ExpenseType

            MailBody(13) = "Total Price (PKR): "
            MailBody(14) = Math.Round(Convert.ToDecimal(TotalPrice)).ToString("###,##0.##")
            MailBody(15) = "Routed to: "
            MailBody(16) = RoutedName

            ' Commented by HA (5-Sep-22) req from zuhair... this comment should not visible to supplier
            MailBody(17) = "Comment: "
            MailBody(18) = "" 'Me.txtSendingReason.Text

            MailBody(19) = "Subject:"
            MailBody(20) = txtComment.Text
            MailBody(21) = "Send By: "
            MailBody(22) = User.Identity.Name
            MailBody(23) = "Pending Action: "
            MailBody(24) = EmailPendingAction
            MailBody(25) = ""
            MailBody(26) = ""
            If (ddlPRType.SelectedValue = 10) Then
                MailBody(27) = ""
                MailBody(28) = ""
            Else

                If Catalogue = "Yes" Then
                    MailBody(27) = "Note: "
                    MailBody(28) = "PO issued against Master catalogue will be auto accepted by the system."
                Else
                    MailBody(27) = "Note: "
                    MailBody(28) = "If the PO is not declined within 48 hours it will be considered as accepted."
                End If

            End If

            MailBody(29) = "Please click following link to view details of your Purchase Order:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + " > " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "</a>"
            MailBody(30) = CompanyName
            Dim EmailFormating As EmailFormating = New EmailFormating
            EmailFormating.SendSupplierPOEmail(ToEmail, subject, MailBody, 2, CcEmail, TransactionID.Trim())
            Return 1
        Catch ex As Exception
            Return 0
        End Try
    End Function

    Function SendEmailToAllApproval(ToEmail As String, subject As String, TransactionID As String, dt As DataTable, TotalPrice As Decimal, ByVal ActionText As String, ByVal txtProperty As String, ByVal Catalogue As String, ByVal IsBudgeted As String, ByVal PrType As String, ByVal ExpenseType As String, ByVal RoutedName As String, Optional ByVal CcEmail As String = Nothing) As Integer
        Try
            Dim Prefix As String = TransactionID.Substring(0, 3)
            If (Prefix = "PSL") Then
                CompanyName = "Pakistan Services Limited"
            Else
                CompanyName = "Hashwani Hotels Limited"
            End If

            Dim MailBody(30) As String
            MailBody(0) = ActionText
            MailBody(1) = "PO No. "
            MailBody(2) = TransactionID

            MailBody(3) = "Corporate office/Property: "
            MailBody(4) = txtProperty

            MailBody(5) = "Budgeted: "
            MailBody(6) = IsBudgeted

            MailBody(7) = "PO Type: "
            MailBody(8) = PrType

            MailBody(9) = "Catalogue: "
            MailBody(10) = Catalogue

            MailBody(11) = "Expenditure Type: "
            MailBody(12) = ExpenseType

            MailBody(13) = "Total Price (PKR): "
            MailBody(14) = Math.Round(Convert.ToDecimal(TotalPrice)).ToString("###,##0.##")
            MailBody(15) = "Routed to: "
            MailBody(16) = RoutedName

            MailBody(17) = "Comment: "
            MailBody(18) = Me.txtSendingReason.Text

            MailBody(19) = "Subject:"
            MailBody(20) = txtComment.Text
            MailBody(21) = "Send By: "
            MailBody(22) = User.Identity.Name
            MailBody(23) = "Pending Action: "
            MailBody(24) = EmailPendingAction
            MailBody(25) = ""
            MailBody(26) = ""
            If (ddlPRType.SelectedValue = 10) Then
                MailBody(27) = ""
                MailBody(28) = ""
            Else

                If Catalogue = "Yes" Then
                    MailBody(27) = "Note: "
                    MailBody(28) = "PO issued against Master catalogue will be auto accepted by the system."
                Else
                    MailBody(27) = "Note: "
                    MailBody(28) = "If the PO is not declined within 48 hours it will be considered as accepted."
                End If

            End If

            MailBody(29) = "Please click following link to view details of your Purchase Order:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + " > " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "</a>"
            MailBody(30) = CompanyName
            Dim EmailFormating As EmailFormating = New EmailFormating
            EmailFormating.SendEmail(ToEmail, subject, MailBody, 2, CcEmail)
            Return 1
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Protected Sub ddlStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlStatus.SelectedIndexChanged
        If ddlStatus.SelectedValue = "3" Then
            chkSendToVendor.Visible = False
            btnSubmit.Visible = True
        Else
            chkSendToVendor.Visible = True
            btnSubmit.Visible = True
        End If
    End Sub
    Private Sub lbtnRef_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbtnRef.Click
        If Session("UserType") = "E" And Request.QueryString("SentTo") = User.Identity.Name And ViewState("PreparedByID") <> User.Identity.Name Then
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
            btnSubmit.Visible = False
            gvpaymentTerm.Enabled = False
        ElseIf Session("UserType") = "S" And Request.QueryString("SentTo") = User.Identity.Name Then
            rbIsApprovedBySupplier.Visible = True

        End If

        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString, "window.open('../Reports/PurchaseOrderReport.aspx?POTransID=" & Me.txtTransactionID.Text.Trim & "')", True)
    End Sub

    Private Sub lbtnPrintSupplier_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbtnPrintSupplier.Click
        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString, "window.open('../Reports/PurchaseOrderReport.aspx?POTransID=" & Me.txtTransactionID.Text.Trim & "&forSP=1')", True)
    End Sub

    Function sendSupplierEmail(ToEmail As String, subject As String, TransactionID As String, dt As DataTable, Optional ByVal CcEmail As String = Nothing) As Integer
        Try
            Dim MailBody(19) As String
            MailBody(0) = "Respected Supplier,"
            MailBody(1) = "The following Purchase Order (PO) on UBL P2P Portal is pending in your bucket. Please mark Accept / Reject, and arrange delivery of requested item(s):"
            MailBody(2) = "PO No.: "
            MailBody(3) = TransactionID
            MailBody(4) = "Supplier Name: "
            MailBody(5) = txtSupplier.Text.Trim
            MailBody(6) = "Item: "
            MailBody(7) = dt.Rows(0)("Item_Name")
            MailBody(8) = "Description: "
            MailBody(9) = dt.Rows(0)("Item_Description")
            MailBody(10) = "Unit Price (PKR): "
            MailBody(11) = Math.Round(Convert.ToDecimal(dt.Rows(0)("Unit_Price"))).ToString("###,##0.##")
            MailBody(12) = "Quantity: "
            MailBody(13) = dt.Rows(0)("Ordered_Quantity")
            MailBody(14) = "Total Price (PKR): "
            'MailBody(15) = Convert.ToDecimal(dt.Rows(0)("Total_Amount")).ToString("###,##0.##")
            MailBody(15) = ""
            MailBody(16) = "Comment: "
            MailBody(17) = Me.txtSendingReason.Text
            MailBody(18) = "Please access the Purchase Order by PO No. at the following link: " + "<br>" +
                            System.Configuration.ConfigurationManager.AppSettings("SupplierLink") + "<br><br>" +
                            "<u>Steps to Accept or Reject a PO:</u><br>1. Login<br>2. Click Project<br>3. Click Projects<br>4. Click My Contracts under Contracts<br>5. Click PO ID to Open<br>6. Click Additional Information under Contents Management<br>7. Click Edit<br>8. Select Purchase Order Acceptance dropdown and must enter Comments at bottom." + "<br><br>" +
                            "<u>Steps to enter a Delivery Date once complete delivery has been made:</u><br>1. Login<br>2. Click Project<br>3. Click Projects<br>4. Click My Contracts under Contracts<br>5. Click PO ID to Open<br>6. Click Additional Information under Contents Management<br>7. Click Edit<br>8. Enter Delivery Date"
            Dim email As New EmailFormating
            email.SendEmail(ToEmail, subject, MailBody, 2, CcEmail)
            Return 1
        Catch ex As Exception
            Return 0
        End Try

    End Function
    Function sendBuyerEmail(ToEmail As String, subject As String, TransactionID As String, dt As DataTable, dtsource As DataTable, TotalPrice As Decimal, Optional ByVal CcEmail As String = Nothing) As Integer
        Try
            Dim MailBody(19) As String

            MailBody(0) = "Respected User,"
            MailBody(1) = "Purchase Order against your PR has been generated successfully. Details are as follows: "
            MailBody(2) = "PO No.: "
            MailBody(3) = TransactionID
            MailBody(4) = "PR No.: "
            MailBody(5) = dtsource.Rows(0)("Source_Transaction_ID")
            MailBody(6) = "Supplier Name: "
            MailBody(7) = txtSupplier.Text.Trim
            MailBody(8) = "Item: "
            MailBody(9) = dt.Rows(0)("Item_Name")
            MailBody(10) = "Description: "
            MailBody(11) = dt.Rows(0)("Item_Description")
            MailBody(12) = "Unit Price (PKR): "
            MailBody(13) = Math.Round(Convert.ToDecimal(dt.Rows(0)("Unit_Price"))).ToString("###,##0.##")
            MailBody(14) = "Quantity: "
            MailBody(15) = dt.Rows(0)("Ordered_Quantity")
            MailBody(16) = "Total Price (PKR): "
            MailBody(17) = ""
            MailBody(18) = "Comment: " & "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" & Me.txtSendingReason.Text & "<br>" +
                            "<br>" +
                            "Please access the Purchase Order by PO No. at the following link: " + "<br>" +
                            "<a href= " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + " > " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "</a>"
            Dim email As New EmailFormating
            email.SendEmail(ToEmail, subject, MailBody, 2, CcEmail)
            Return 1
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Protected Sub chkPaymentDetail_CheckedChanged(sender As Object, e As EventArgs)

        Dim Row As GridViewRow = (CType((CType(sender, Control)).Parent.Parent, GridViewRow))

        Dim requestid As String = gvpaymentTerm.DataKeys(Row.RowIndex).Value.ToString()
        Dim PaymentDesc As TextBox = DirectCast(gvpaymentTerm.Rows(Row.RowIndex).FindControl("txtPayment_Term"), TextBox)
        Dim chkPaymentTerm As CheckBox = DirectCast(gvpaymentTerm.Rows(Row.RowIndex).FindControl("chkPaymentDetail"), CheckBox)

        If (chkPaymentTerm.Checked = True) Then
            txtPaymentTerm.Text = txtPaymentTerm.Text + PaymentDesc.Text + ","
            PaymentDesc.Enabled = False
        Else
            Dim RemovePayment As String = txtPaymentTerm.Text.Replace(PaymentDesc.Text, "")
            txtPaymentTerm.Text = RemovePayment
            PaymentDesc.Enabled = True
        End If

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail")

        If Me.gvpaymentTerm.Rows(0).Visible = False Then
            dt.Rows.Clear()
        End If

        Dim dr As DataRow = dt.NewRow()

        dt.Rows(Row.RowIndex)("GeneralTermID") = ViewState("PO_Payment_Term_ID") + 1
        dt.Rows(Row.RowIndex)("Checked") = chkPaymentTerm.Checked
        dt.Rows(Row.RowIndex)("tEnabled") = False
        dt.AcceptChanges()

        ViewState("PO_Payment_Term_ID") = ViewState("PO_Payment_Term_ID") + 1
        Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail") = dt

    End Sub
    Protected Sub gvpaymentTerm_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvpaymentTerm.RowCommand

        If e.CommandName.Equals("Add") Then

            If Page.IsValid = True Then

                lblerror.Text = String.Empty

                Dim txtFooterPayment_Term As TextBox = DirectCast(Me.gvpaymentTerm.FooterRow.FindControl("txtPayment_Term"), TextBox)

                If txtFooterPayment_Term.Text = String.Empty Or txtFooterPayment_Term.Text = "" Then
                    lblerror.Text = "Terms and Conditions are required."
                Else
                    Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail")

                    If Me.gvpaymentTerm.Rows(0).Visible = False Then
                        dt.Rows.Clear()
                    End If

                    Dim dr As DataRow = dt.NewRow()
                    dr("GeneralTermID") = ViewState("PO_Payment_Term_ID") + 1
                    dr("PO_Payment_Term_Description") = txtFooterPayment_Term.Text
                    dr("Checked") = True
                    dr("tEnabled") = False
                    txtPaymentTerm.Text = txtPaymentTerm.Text + txtFooterPayment_Term.Text + ","
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()

                    ViewState("PO_Payment_Term_ID") = ViewState("PO_Payment_Term_ID") + 1
                    Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail") = dt

                    Me.gvpaymentTerm.DataSource = dt
                    Me.gvpaymentTerm.DataBind()
                End If

            End If
        End If

    End Sub

    Protected Function CheckApprovalHierarchy(ByVal Approval_Req_Type As String) As Boolean
        Dim ReturnedValue As Boolean

        If (Approval_Req_Type = "Approval1") Then

            If ddlIsApproved1.SelectedValue = "1" Then
                ReturnedValue = Approval1_ddlIsApproved1_SelectedValue_1()
                Return ReturnedValue

            ElseIf ddlIsApproved1.SelectedValue = "2" Then
                ReturnedValue = Approval1_ddlIsApproved1_SelectedValue_2()
                Return ReturnedValue
            Else
                ReturnedValue = Approval1_ddlIsApproved1_SelectedValue_3()
                Return ReturnedValue
            End If

        ElseIf (Approval_Req_Type = "Approval2") Then
            If ddlIsApproval2.SelectedValue = "1" Then
                ReturnedValue = Approval2_ddlIsApproved2_SelectedValue_1()
                Return ReturnedValue


            ElseIf ddlIsApproval2.SelectedValue = "2" Then
                ReturnedValue = Approval2_ddlIsApproved2_SelectedValue_2()
                Return ReturnedValue
            Else
                ReturnedValue = Approval2_ddlIsApproved2_SelectedValue_3()
                Return ReturnedValue
            End If

        ElseIf (Approval_Req_Type = "Approval3") Then

            If ddlIsApproval3.SelectedValue = "1" Then
                ReturnedValue = Approval3_ddlIsApproved3_SelectedValue_1()
                Return ReturnedValue

            ElseIf ddlIsApproval3.SelectedValue = "2" Then
                ReturnedValue = Approval3_ddlIsApproved3_SelectedValue_2()
                Return ReturnedValue

            Else
                ReturnedValue = Approval3_ddlIsApproved3_SelectedValue_3()
                Return ReturnedValue

            End If
        ElseIf (Approval_Req_Type = "Approval4") Then

            If ddlIsApproval4.SelectedValue = "1" Then

                ReturnedValue = Approval4_ddlIsApproved4_SelectedValue_1()
                Return ReturnedValue
            ElseIf ddlIsApproval4.SelectedValue = "2" Then

                ReturnedValue = Approval4_ddlIsApproved4_SelectedValue_2()
                Return ReturnedValue
            Else

                ReturnedValue = Approval4_ddlIsApproved4_SelectedValue_3()
                Return ReturnedValue
            End If

        ElseIf (Approval_Req_Type = "Approval5") Then

            If ddlIsApproval5.SelectedValue = "1" Then

                ReturnedValue = Approval5_ddlIsApproved5_SelectedValue_1()
                Return ReturnedValue
            ElseIf ddlIsApproval5.SelectedValue = "2" Then

                ReturnedValue = Approval5_ddlIsApproved5_SelectedValue_2()
                Return ReturnedValue
            Else

                ReturnedValue = Approval5_ddlIsApproved5_SelectedValue_3()
                Return ReturnedValue
            End If

        ElseIf (Approval_Req_Type = "Approval6") Then

            If ddlIsApproval6.SelectedValue = "1" Then

                ReturnedValue = Approval6_ddlIsApproved6_SelectedValue_1()
                Return ReturnedValue
            ElseIf ddlIsApproval6.SelectedValue = "2" Then

                ReturnedValue = Approval6_ddlIsApproved6_SelectedValue_2()
                Return ReturnedValue
            Else

                ReturnedValue = Approval6_ddlIsApproved6_SelectedValue_3()
                Return ReturnedValue
            End If

        ElseIf (Approval_Req_Type = "Approval7") Then

            If ddlIsApproval7.SelectedValue = "1" Then

                ReturnedValue = Approval7_ddlIsApproved7_SelectedValue_1()
                Return ReturnedValue
            ElseIf ddlIsApproval7.SelectedValue = "2" Then

                ReturnedValue = Approval7_ddlIsApproved7_SelectedValue_2()
                Return ReturnedValue
            Else

                ReturnedValue = Approval7_ddlIsApproved7_SelectedValue_3()
                Return ReturnedValue
            End If

        ElseIf (Approval_Req_Type = "Approval8") Then

            If ddlIsApproval8.SelectedValue = "1" Then

                ReturnedValue = Approval8_ddlIsApproved8_SelectedValue_1()
                Return ReturnedValue
            ElseIf ddlIsApproval8.SelectedValue = "2" Then

                ReturnedValue = Approval8_ddlIsApproved8_SelectedValue_2()
                Return ReturnedValue
            Else

                ReturnedValue = Approval8_ddlIsApproved8_SelectedValue_3()
                Return ReturnedValue
            End If

        ElseIf (Approval_Req_Type = "Approval9") Then

            If ddlIsApproval9.SelectedValue = "1" Then

                ReturnedValue = Approval9_ddlIsApproved9_SelectedValue_1()
                Return ReturnedValue
            ElseIf ddlIsApproval9.SelectedValue = "2" Then

                ReturnedValue = Approval8_ddlIsApproved8_SelectedValue_2()
                Return ReturnedValue
            Else

                ReturnedValue = Approval8_ddlIsApproved8_SelectedValue_3()
                Return ReturnedValue
            End If

        ElseIf (Approval_Req_Type = "Approval10") Then

            If ddlIsApproval10.SelectedValue = "1" Then

                ReturnedValue = Approval10_ddlIsApproved10_SelectedValue_1()
                Return ReturnedValue
            ElseIf ddlIsApproval10.SelectedValue = "2" Then

                ReturnedValue = Approval10_ddlIsApproved10_SelectedValue_2()
                Return ReturnedValue
            Else

                ReturnedValue = Approval10_ddlIsApproved10_SelectedValue_3()
                Return ReturnedValue
            End If

        ElseIf (Approval_Req_Type = "Approval11") Then

            If ddlIsApproval11.SelectedValue = "1" Then

                ReturnedValue = Approval11_ddlIsApproved11_SelectedValue_1()
                Return ReturnedValue
            ElseIf ddlIsApproval11.SelectedValue = "2" Then

                ReturnedValue = Approval11_ddlIsApproved11_SelectedValue_2()
                Return ReturnedValue
            Else

                ReturnedValue = Approval11_ddlIsApproved11_SelectedValue_3()
                Return ReturnedValue
            End If

        ElseIf (Approval_Req_Type = "Approval12") Then

            If ddlIsApproval12.SelectedValue = "1" Then

                ReturnedValue = Approval12_ddlIsApproved12_SelectedValue_1()
                Return ReturnedValue
            ElseIf ddlIsApproval12.SelectedValue = "2" Then

                ReturnedValue = Approval12_ddlIsApproved12_SelectedValue_2()
                Return ReturnedValue
            Else

                ReturnedValue = Approval12_ddlIsApproved12_SelectedValue_3()
                Return ReturnedValue
            End If

        End If

        Return True
    End Function
    Protected Sub RemoveSession() '' Remove All Session Value into All Session Variable

        Session(txtTransactionID.Text.Trim + "POSourceDetailTable") = Nothing
        Session(txtTransactionID.Text.Trim + "POPaymentTermsDetailTable") = Nothing
        Session(txtTransactionID.Text.Trim + "POServiceDetailTable") = Nothing
        Session(txtTransactionID.Text.Trim + "POItemDetailTable") = Nothing
        Session(txtTransactionID.Text.Trim + "Attachments") = Nothing
        Session(txtTransactionID.Text.Trim + "POItemCostDetailTable") = Nothing
        Session("PaymentTerms") = Nothing
        Session(Me.txtTransactionID.Text + "ItemName") = Nothing
        Session(Me.txtTransactionID.Text + "OutsourceServiceName") = Nothing
        Session(txtTransactionID.Text.Trim + "InvoiceDetailTable") = Nothing
        Session(txtTransactionID.Text.Trim + "POOutsourceServiceCostDetailTable") = Nothing
        Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = Nothing
        Session(txtTransactionID.Text.Trim + "Attachments") = Nothing
        Session("ItemCategory") = Nothing
        Session("Purpose") = Nothing
        Session("Dept") = Nothing
        Session("EmployeeName") = Nothing
        Session("ItemsByCategory") = Nothing


    End Sub
    Protected Sub chkShowNonCataloguePR_CheckedChanged(sender As Object, e As EventArgs)
        Dim rst1 As Result = POBO.GetPOSourceTransactionData(IIf(hdnSupplierId.Value = "", 0, hdnSupplierId.Value), AppUtility.GetEmployeeID, chkShowNonCataloguePR.Checked, User.Identity.Name, ViewState("POID"))
        If chkShowNonCataloguePR.Checked = True Then

            gvPOSourceDetail.Columns(8).Visible = False
            Me.gvPOSourceDetail.DataSource = rst1.ResultSet.Tables(0)
            Me.gvPOSourceDetail.DataBind()

            For Each gvrPOSourceDetail As GridViewRow In gvPOSourceDetail.Rows

                If rst1.ResultSet.Tables(0).Rows(Convert.ToInt16(gvrPOSourceDetail.DataItemIndex))(2) = "Non-Budgeted" Then
                    gvrPOSourceDetail.Cells(7).ForeColor = System.Drawing.Color.Red
                End If

            Next

            gvPOItemDetail.DataSource = Nothing
            gvPOItemDetail.DataBind()
            txtGrossValue.Text = String.Empty
        Else
            gvPOSourceDetail.Columns(8).Visible = True
            Me.gvPOSourceDetail.DataSource = rst1.ResultSet.Tables(0)
            Me.gvPOSourceDetail.DataBind()

            For Each gvrPOSourceDetail As GridViewRow In gvPOSourceDetail.Rows

                If rst1.ResultSet.Tables(0).Rows(Convert.ToInt16(gvrPOSourceDetail.DataItemIndex))(2) = "Non-Budgeted" Then
                    gvrPOSourceDetail.Cells(7).ForeColor = System.Drawing.Color.Red
                End If

            Next

            gvPOItemDetail.DataSource = Nothing
            gvPOItemDetail.DataBind()
            txtGrossValue.Text = String.Empty
        End If

        HttpContext.Current.Session("Supplier") = rst1.ResultSet.Tables(1)
    End Sub
    Protected Sub txtSupplier_TextChanged(sender As Object, e As EventArgs)
        If hdnSupplierId.Value = "" Then
            Exit Sub
        End If

        Dim rst As Result = POBO.GetSUpplierDetailbyID(hdnSupplierId.Value)
        Dim ValidityDate As Date = rst.ResultSet.Tables(0).Rows(0)("Validity_Date").ToString()
        If (ValidityDate < Date.Now) Then
            lblerror.Text = "Supplier's Validity date has been expired. Please contact Helpdesk."
            lblerror.Visible = True
            btnLoadItems.Visible = False
            Return
        Else
            Me.txtBudgeted.Text = ""
            Me.txtExpenseType.Text = ""
            Me.txtCatalogue.Text = ""
            Me.txtPRType.Text = ""
            Me.txtAddress.Text = rst.ResultSet.Tables(0).Rows(0)("Address1").ToString()
            Me.txtContactNo.Text = rst.ResultSet.Tables(0).Rows(0)("Phone_No").ToString()
            Me.txtContactPerson.Text = rst.ResultSet.Tables(0).Rows(0)("Contact_Person").ToString()
            Me.txtSalesTaxNo.Text = rst.ResultSet.Tables(0).Rows(0)("Sales_Tax_No").ToString()
            Me.txtNTNNo.Text = rst.ResultSet.Tables(0).Rows(0)("NTR_No").ToString()
            Me.txtEmail.Text = rst.ResultSet.Tables(0).Rows(0)("Email").ToString()

            gvPOSourceDetail.Visible = True

            If (chkShowNonCataloguePR.Checked = False) Then

                Dim rst1 As Result = POBO.GetPOSourceTransactionData(hdnSupplierId.Value, AppUtility.GetEmployeeID, chkShowNonCataloguePR.Checked, User.Identity.Name, ViewState("POID"))
                Me.gvPOSourceDetail.DataSource = rst1.ResultSet.Tables(0)
                Me.gvPOSourceDetail.DataBind()

                For Each gvrPOSourceDetail As GridViewRow In gvPOSourceDetail.Rows

                    If rst1.ResultSet.Tables(0).Rows(Convert.ToInt16(gvrPOSourceDetail.DataItemIndex))(2) = "Non-Budgeted" Then
                        gvrPOSourceDetail.Cells(6).ForeColor = System.Drawing.Color.Red
                    End If

                Next

            End If

            Session(txtTransactionID.Text.Trim + "POItemDetailTable") = Nothing
            gvPOItemDetail.DataSource = Nothing
            gvPOItemDetail.DataBind()

            Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail") = CreatePoTermDetailTable()
            Me.fillGVgvpaymentTerm(Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail"))

            btnLoadItems.Visible = True
            btnCalculate.Visible = True
            lblerror.Text = " "
            lblerror.Visible = True

        End If
    End Sub
    Protected Sub chkIsClosed_CheckedChanged(sender As Object, e As EventArgs)

        If (chkIsClosed.Checked = True) Then

            Me.rfvImportRefNo.Enabled = False
            PageValidator()
            btnSubmit.Visible = True
            btnSaveasDraft.Visible = False

            pnlCollapsible_AttachmentClosure.Visible = True

            pnlCollapsible_AttachmentClosureHeader.Visible = True

            Session(txtTransactionID.Text.Trim + "PoClosureAttachmentDetail") = CreatePOClosureAttachmentDetailTable()
            Me.fillGVClosureAttachmentDetail(Session(txtTransactionID.Text.Trim + "PoClosureAttachmentDetail"))

        Else

            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            pnlCollapsible_AttachmentClosureHeader.Visible = False
            pnlCollapsible_AttachmentClosure.Visible = False
            Session(txtTransactionID.Text.Trim + "PoClosureAttachmentDetail") = CreatePOClosureAttachmentDetailTable()
            Me.fillGVClosureAttachmentDetail(Session(txtTransactionID.Text.Trim + "PoClosureAttachmentDetail"))

        End If

    End Sub
    Protected Sub rbIsApprovedBySupplier_SelectedIndexChanged(sender As Object, e As EventArgs)
        PageValidator()
        btnSubmit.Visible = True
        btnSendBackSupplier.Visible = False
        txtSendingReason.Focus()
    End Sub
    Protected Sub chkselect_CheckedChanged(sender As Object, e As EventArgs)

        Session(txtTransactionID.Text.Trim + "POItemDetailTable") = Nothing
        gvPOItemDetail.DataSource = Nothing
        gvPOItemDetail.DataBind()

    End Sub
    Protected Sub hlAttachmentView_Click(sender As Object, e As EventArgs)

        Dim lnk = CType(sender, LinkButton)
        Dim filename = lnk.CommandArgument.ToString()
        '  Response.Clear()
        Response.ContentType = "application\octet-stream"
        Dim file As System.IO.FileInfo = New System.IO.FileInfo(filename)
        Response.AddHeader("Content-Disposition", "attachment; filename=" & file.Name)
        'Response.AddHeader("Content-Length", file.Length.ToString())
        Response.ContentType = "application/octet-stream"
        Response.WriteFile(file.FullName)
        Response.End()
        Response.Flush()

    End Sub
    Protected Sub btnSaveasDraft_Click(sender As Object, e As EventArgs)

        Dim rst As Result
        Dim SentTo As String

        Me.rfvSupplier.Enabled = True
        Me.revDeliveryDate.Enabled = True
        Me.rfvImportRefNo.Enabled = True

        Me.rfvComment.Enabled = False
        btnSubmit.Enabled = False
        SentTo = User.Identity.Name

        Dim rstSameDepartments = POBO.GetCheckSameDepartments(txtTransaction_ID.Text, txtDepartment_ID.Text)
        Dim DepartmentID As Integer
        DepartmentID = rstSameDepartments.ResultSet.Tables(0).Rows(0)("iDepartmentID").ToString()

        ''To Save Current PO Special Terms
        Dim dtPaymentTerms As DataTable
        Dim cerType As Integer
        cerType = 0
        For Each gvr As GridViewRow In gvSpecialTerms.Rows

            Session((txtTransactionID.Text.Trim + "POSpecialPaymentTermsDetail")) = CreatePOTermsandConditionsTable()
            Dim txtSpecialPayment_Term As TextBox = CType(gvr.FindControl("txtSpecialPayment_Term"), TextBox)
            Dim txt = txtSpecialPayment_Term.Text
            If ((txtSpecialPayment_Term.Text <> String.Empty) Or ((txtSpecialPayment_Term.Text) Is Nothing)) Then

                dtPaymentTerms = CType(Session((txtTransactionID.Text.Trim + "POSpecialPaymentTermsDetail")), DataTable)
                Dim dr As DataRow = dtPaymentTerms.NewRow
                dr("Special_Terms_ID") = (Convert.ToInt32(ViewState("Special_Terms_ID")) + 1)
                dr("Special_Terms") = txtSpecialPayment_Term.Text
                dr("Checked") = True
                dr("tEnabled") = False
                dtPaymentTerms.Rows.Add(dr)
                dtPaymentTerms.AcceptChanges()
                txtSpecialPaymentTerms.Text = (txtSpecialPaymentTerms.Text + (txtSpecialPayment_Term.Text + ","))
                Session((txtTransactionID.Text.Trim + "POSpecialPaymentTermsDetail")) = dtPaymentTerms

            End If

        Next

        If Request.QueryString("OperationMode") = "Add" Then

            rfvddlCERType.Enabled = False

            If ddlPRType.SelectedValue = AMRTypeMaster.CER Then
                rfvddlCERType.Enabled = True
            End If

            Me.SetMasterValidatorsEnableStatus(True)
            Page.Validate()
            If Page.IsValid = True Then

                PopulateBusinessObject(Me.POBO)

                POBO.IsDraftMode = True
                POBO.IsSaveMode = False

                Activity_Type_ID = 1
                RoutingReason = 24
                'txtSendTo.Text = rst1.ResultSet.Tables(0).Rows(0)("Employee_ID")

                Dim dtItemDetails As DataTable = Session(txtTransactionID.Text.Trim + "POItemDetailTable")
                dtItemDetails.Columns.Remove("PO_ID")

                'fixing the issue for save after draft
                If dtItemDetails.Columns.Contains("CER_Type_Id") Then
                    dtItemDetails.Columns.Remove("CER_Type_Id")
                End If

                Dim spilitedValue As String() = txtOverGroupCategory.Text.Split(",")
                Dim TransacSilitedValue As String() = txtTransaction_ID.Text.Split(",")

                If txtPaymentTerm.Text = ",," Or txtPaymentTerm.Text = "" Then
                    lblerror.Text = "Please select payment terms before save."
                    btnSubmit.Enabled = True
                Else
                    'hussain code for cer type Aug-22
                    If ddlPRType.SelectedValue = "8" And ddlCERType.SelectedValue <> "" Then
                        cerType = ddlCERType.SelectedValue
                    End If

                    Dim strTransactionID As String
                    rst = Me.POBO.InsertRecord(dtItemDetails, Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"), User.Identity.Name, POFormID, AppUtility.GetEmployeeID, "Save as Draft: " + Me.txtSendingReason.Text, Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail"), Me.txtTransaction_ID.Text, AppUtility.GetEmployeeID, ddlPRType.SelectedValue, ItemTypeID.Text, Budgeted.Checked, rdbListedItems1.Checked, RoutingReason, txtTotalValue.Text, lblOwn_Branch_ID.Text, Activity_Type_ID, txtOvergroupcategory_ID.Text, spilitedValue(0), TransacSilitedValue(0), DepartmentID, Session((txtTransactionID.Text.Trim + "POSpecialPaymentTermsDetail")), cerType)
                    If rst.IsSuccessful Then

                        Dim rst2 As Result = AMRBO.GetAMRTransactionID(rst.Identity, "PO")

                        If rst2.IsSuccessful = True Then

                            strTransactionID = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
                            txtTransactionID.Text = strTransactionID
                            Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                            Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                            path += IIf(companyid = 1, "PSL/POAttachment", "HHL/POAttachment")
                            Dim line As String = ViewState("str")
                            Dim arr As New List(Of String)
                            Dim i As Integer = 0
                            If (line <> Nothing) Then
                                For Each ExistingFileName In line.Split(",")
                                    If ExistingFileName <> "" Then
                                        Dim NewfileName As String = String.Concat(strTransactionID & "-" & ExistingFileName)
                                        Dim TheFile As New FileInfo(path & "\" + ExistingFileName)
                                        If TheFile.Exists Then

                                            File.Move(path & "\" + ExistingFileName, path & "\" + NewfileName)
                                        End If
                                        i = i + 1
                                    End If
                                Next

                            End If
                        End If
                        rst = AMRBO.InsertDataProcurementActivityMaster(strTransactionID, User.Identity.Name, 24, 17, strTransactionID + " PO Generated")

                        '' To Update The Statuses of PR(s) As Per The Policy.
                        Dim RstUpdatePRStatus As Result = AMRBO.UpdatePRStatus(strTransactionID)

                        RemoveSession()
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + rst2.ResultSet.Tables(0).Rows(0)(0).ToString() + " has been saved as draft successfully.'); window.location.href='/Procurement/Transaction/PurchaseOrderList.aspx'", True)
                        'ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + rst2.ResultSet.Tables(0).Rows(0)(0).ToString() + " has been saved as draft successfully.'); window.location.href='Procurement/Transaction/PurchaseOrderList.aspx'", True)
                        DisplaySaveButtons.Visible = False
                        DisplayApprovalButtons.Visible = False
                    Else
                        Me.lblerror.Visible = True
                        Me.lblerror.Text = rst.Message
                        btnSubmit.Visible = True
                        btnSubmit.Enabled = True
                        Return
                    End If
                End If
            End If
        End If

        If Request.QueryString("OperationMode") = "Edit" Then

            rfvddlCERType.Enabled = False

            If ddlPRType.SelectedValue = AMRTypeMaster.CER And ddlPreparedBy.SelectedValue = Request.QueryString("SentTo") And Session("UserType") = "E" And ddlPreparedBy.SelectedValue = User.Identity.Name Then
                rfvddlCERType.Enabled = True
            End If

            PageValidator()

            Me.rfvImportRefNo.Enabled = False

            Dim spilitedValue As String() = txtOverGroupCategory.Text.Split(",")
            Dim TransacSilitedValue As String() = txtTransaction_ID.Text.Split(",")

            PopulateBusinessObject(Me.POBO)

            POBO.IsDraftMode = True
            POBO.IsSaveMode = False

            Me.SetMasterValidatorsEnableStatus(True)
            Page.Validate()

            If User.Identity.Name = ViewState("PreparedByID").ToString Then

                RoutingReason = 24
                Activity_Type_ID = 1

                Dim rst3 As Result = AMRBO.GetAMRTransactionID(POBO.PurchaseOrderID, "PO")
                Dim strTransactionID As String
                If rst3.IsSuccessful = True Then

                    strTransactionID = rst3.ResultSet.Tables(0).Rows(0)(0).ToString()
                    Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                    Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                    path += IIf(companyid = 1, "PSL/AMRAttachment", "HHL/AMRAttachment")
                    Dim line As String = ViewState("str")
                    Dim arr As New List(Of String)
                    Dim i As Integer = 0
                    If (line <> Nothing) Then

                        For Each ExistingFileName In line.Split(",")
                            If ExistingFileName <> "" Then

                                Dim NewfileName As String = String.Concat(ExistingFileName)

                                Dim TheFile As New FileInfo(path & "\" + ExistingFileName)
                                If TheFile.Exists Then

                                    File.Move(path & "\" + ExistingFileName, path & "\" + NewfileName)
                                End If
                                i = i + 1
                            End If
                        Next
                    End If
                End If

                If txtPaymentTerm.Text = ",," Or txtPaymentTerm.Text = "" Then
                    lblerror.Text = "Please Select Payment Terms to continue."
                    btnSubmit.Visible = True
                    btnSubmit.Enabled = True
                Else
                    CalculateAdvanceTaxAmount()

                    Dim dtItemDetails As DataTable = Session(txtTransactionID.Text.Trim + "POItemDetailTable")
                    dtItemDetails.Columns.Remove("PO_ID")

                    'fixing the issue for save after draft
                    If dtItemDetails.Columns.Contains("CER_Type_Id") Then
                        dtItemDetails.Columns.Remove("CER_Type_Id")
                    End If

                    'HA for update expType,Potype and cerType
                    If ddlPRType.SelectedValue = AMRTypeMaster.CER And ddlCERType.SelectedValue <> "" Then
                        cerType = ddlCERType.SelectedValue
                    End If

                    rst = Me.POBO.UpdateDraftRecord(dtItemDetails, Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"), Session(txtTransactionID.Text.Trim + "PoPaymentTermsDetail"), User.Identity.Name, POFormID, AppUtility.GetEmployeeID, "Save as Draft: " + Me.txtSendingReason.Text, AppUtility.GetEmployeeID, ddlPRType.SelectedValue, ItemTypeID.Text, Budgeted.Checked, rdbListedItems1.Checked, RoutingReason, txtTotalValue.Text, lblOwn_Branch_ID.Text, Activity_Type_ID, Session("UserType"), spilitedValue(0), TransacSilitedValue(0), DepartmentID, txtTransaction_ID.Text.Trim, Session((txtTransactionID.Text.Trim + "POSpecialPaymentTermsDetail")), cerType)

                    '' To Update The Statuses of PR(s) As Per The Policy.
                    Dim RstUpdatePRStatus As Result = AMRBO.UpdatePRStatus(txtTransactionID.Text.Trim)

                    RemoveSession()
                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been saved as draft successfully.'); window.location.href='/Procurement/Transaction/PurchaseOrderList.aspx'", True)
                    'ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + rst2.ResultSet.Tables(0).Rows(0)(0).ToString() + " has been saved as draft successfully.'); window.location.href='Procurement/Transaction/PurchaseOrderList.aspx'", True)
                    DisplaySaveButtons.Visible = False
                    DisplayApprovalButtons.Visible = False

                End If
            Else

            End If
        End If
    End Sub
    Protected Sub gvSpecialTerms_RowCommand(sender As Object, e As GridViewCommandEventArgs)

        If e.CommandName.Equals("Add") Then
            lblerror.Text = String.Empty
            Dim txtSpecialPayment_Term As TextBox = DirectCast(Me.gvSpecialTerms.FooterRow.FindControl("txtSpecialPayment_Term"), TextBox)

            If txtSpecialPayment_Term.Text.Trim() = String.Empty Or txtSpecialPayment_Term.Text = "" Then
                lblerror.Text = "Special Terms and Conditions are required."
                Return
            End If

            Dim dt As DataTable = Session((txtTransactionID.Text.Trim + "POSpecialPaymentTermsDetail"))

            If gvSpecialTerms.Rows(0).Visible = False Then
                dt.Rows.Clear()
            End If

            Dim dr As DataRow = dt.NewRow()
            dr("Special_Terms_ID") = Convert.ToInt32(ViewState("Special_Terms_ID")) + 1
            dr("Special_Terms") = txtSpecialPayment_Term.Text
            dr("Checked") = True
            dr("tEnabled") = False
            txtSpecialPaymentTerms.Text = (txtSpecialPaymentTerms.Text + (txtSpecialPayment_Term.Text + ","))
            dt.Rows.Add(dr)
            dt.AcceptChanges()
            ViewState("Special_Terms_ID") = Convert.ToInt32(ViewState("Special_Terms_ID")) + 1
            Session((txtTransactionID.Text.Trim + "POSpecialPaymentTermsDetail")) = dt
            Me.gvSpecialTerms.DataSource = dt
            Me.gvSpecialTerms.ShowFooter = False
            Me.gvSpecialTerms.DataBind()
            lblerror.Text = String.Empty

        End If
    End Sub
    Protected Sub btnSendBackSupplier_Click(sender As Object, e As EventArgs)

        Dim rstSendBack, rstUnclosedPO, DualApprovalCheck As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back For Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailPendingAction = "Modification"
        RoutingReason = 10
        Activity_Type_ID = 24

        DualApprovalCheck = Me.POBO.DualApprovalCheckFromSupplier(CType(Request.QueryString("POID"), Integer))

        If Convert.ToString(DualApprovalCheck.ResultSet.Tables(0).Rows(0)("DualCheck")) = "0" Then
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " is already in declined state" + ". '); window.location.href='../../default4.aspx'", True)
            Return
        End If

        If Convert.ToString(DualApprovalCheck.ResultSet.Tables(0).Rows(0)("DualCheck")) = "1" Then
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " is already in accepted state" + ". '); window.location.href='../../default4.aspx'", True)
            Return
        End If

        If Convert.ToString(DualApprovalCheck.ResultSet.Tables(0).Rows(0)("DualCheck")) = "2" Then
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has already been send back from supplier" + ". '); window.location.href='../../default4.aspx'", True)
            Return
        End If

        rstUnclosedPO = Me.POBO.UpdateUnClosedPR(txtTransactionID.Text, User.Identity.Name, txtSendingReason.Text)

        rstSendBack = Me.POBO.SentBackToPOInitiatorFromSupplier(Request.QueryString("POID"), User.Identity.Name, ddlPreparedBy.SelectedValue, "Sent Back from Supplier: " + txtSendingReason.Text)

        If rstSendBack.IsSuccessful Then

            RemoveSession()
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransaction_ID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", SentBackfromSupplier, False)
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)

        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rstSendBack.Message.ToString()

        End If

    End Sub
    'hussain code for cer type Aug-22
    'hussain 5-apr-22
    Private Sub PopulateCERTypeDD()
        Dim rst2 As Result = AMRBO.GetCerType()
        Me.ddlCERType.DataSource = rst2.ResultSet.Tables(0)
        Me.ddlCERType.DataValueField = "AMR_SUB_Type_ID"
        Me.ddlCERType.DataTextField = "AMR_SUB_Type_Name"
        Me.ddlCERType.DataBind()
        ddlCERType.Items.Insert(0, New ListItem("-- Select --", ""))
    End Sub
    Private Sub GetCERType(Optional ByVal cerTypeDefVal As Integer = 0)
        'If (ddlCERType.Items.Count < 2) Then
        '    PopulateCERTypeDD()
        'End If
        PopulateCERTypeDD()
        If (ddlPRType.SelectedValue = AMRTypeMaster.CER) Then
            'lblCERType.Visible = True
            ddlCERType.Visible = True
            rfvddlCERType.Enabled = True  'validation
        Else
            'lblCERType.Visible = False
            ddlCERType.Visible = False
            ddlCERType.SelectedIndex = 0
            rfvddlCERType.Enabled = False  'validation
        End If
        If cerTypeDefVal <> 0 Then
            ddlCERType.SelectedValue = cerTypeDefVal
            'ddlCERType.Enabled = False
        End If

    End Sub
    'hussain 5-apr-22

    ' HA added a button for supplier print
    Private Sub hideFieldsForSupplier()
        If Session("UserType") = "S" And Request.QueryString("SentTo") = User.Identity.Name Then
            lbtnPrintSupplier.Visible = True
            ' hidding rfq type and competitive bidding for supplier
            lblRFQType.Visible = False
            ddlRFQType.Visible = False
            rfvRFQType.Enabled = False

            lblCompetitiveBidding.Visible = False
            ddlCompetitiveBidding.Visible = False
            rfvCompetitiveBidding.Visible = False
        Else
            If Session("UserType") = "E" And Request.QueryString("SentTo") = User.Identity.Name Then ' show this for PO initiator
                lbtnPrintSupplier.Visible = True
                lbtnPrintSupplier.Text = "Print PO for Supplier"
            End If
            lbtnRef.Visible = True
        End If
    End Sub

    Protected Sub ddlPaymentTerms_SelectedIndexChanged(sender As Object, e As EventArgs)
        showHidePaymentTermsText()
    End Sub
#End Region

#Region "PR Work Flow Approval Settings"

    Protected Function Approval1_ddlIsApproved1_SelectedValue_1() As Boolean '' For First Approval

        txtSendTo.Text = User.Identity.Name
        Routing = "for PO Approval 2"
        EmailPendingAction = "Approval 2"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Order"
        RoutingReason = 2
        Activity_Type_ID = 2
        ddlIsApproved1.SelectedValue = "1"

        Return True
    End Function
    Protected Function Approval1_ddlIsApproved1_SelectedValue_2() As Boolean '' For First Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back For Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        EmailPendingAction = "Modification"
        RoutingReason = 10
        Activity_Type_ID = 24
        ddlIsApproved1.SelectedValue = "2"

        rst = Me.POBO.SentBackForPOInitiator(Request.QueryString("POID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            RemoveSession()
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransaction_ID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", SentBackfromApprovalAuthority, False)
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function
    Protected Function Approval1_ddlIsApproved1_SelectedValue_3() As Boolean '' For First Approval Cancelled
        Dim rst, rstUnclosed As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = 21
        EmailPendingAction = "PO Cancelled"
        ddlIsApproved1.SelectedValue = "0"
        rst = Me.POBO.UpdateStatusForCancelPO(Request.QueryString("POID"), User.Identity.Name, txtSendingReason.Text)
        rstUnclosed = Me.POBO.UpdateUnClosedPR(Request.QueryString("POID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ' ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text + " has been cancelled); window.location.href='../../default4.aspx'", True)
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval2_ddlIsApproved2_SelectedValue_1() As Boolean '' For Second Approval

        Routing = "for PO Approval 3"
        EmailPendingAction = "Approval 3"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Order"
        Activity_Type_ID = 3
        RoutingReason = 3
        ddlIsApproval2.SelectedValue = "1"
        Return True
    End Function
    Protected Function Approval2_ddlIsApproved2_SelectedValue_2() As Boolean '' For Second Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back For Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailPendingAction = "Modification"
        EmailRole = "Purchase Request"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsApproval2.SelectedValue = "2"
        rst = Me.POBO.SentBackForPOInitiator(Request.QueryString("POID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", SentBackfromApprovalAuthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval2_ddlIsApproved2_SelectedValue_3() As Boolean '' For Second Approval Cancelled
        Dim rst As Result

        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = 21
        EmailPendingAction = "PO Cancelled"
        ddlIsApproval2.SelectedValue = "0"
        rst = Me.POBO.UpdateStatusForCancelPO(Request.QueryString("POID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval3_ddlIsApproved3_SelectedValue_1() As Boolean '' For Third Approval

        'txtSendTo.Text = User.Identity.Name
        Routing = "for PO Approval 4"
        If EmailLastApproval = True Then
            EmailPendingAction = "For Delivery"
        Else
            EmailPendingAction = "Approval 4"
        End If

        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Order"
        RoutingReason = 4
        Activity_Type_ID = 3
        ddlIsApproval3.SelectedValue = "1"
        Return True
    End Function
    Protected Function Approval3_ddlIsApproved3_SelectedValue_2() As Boolean '' For Third Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back For Initiator"
        EmailPendingAction = "Modification"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Order"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsApproval3.SelectedValue = "2"
        rst = Me.POBO.SentBackForPOInitiator(Request.QueryString("POID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", SentBackfromApprovalAuthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function
    Protected Function Approval3_ddlIsApproved3_SelectedValue_3() As Boolean '' For Third Approval Cancelled
        Dim rst As Result
        ddlIsApproval3.SelectedValue = "0"
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        EmailPendingAction = "PO Cancelled"
        RoutingReason = 9
        Activity_Type_ID = 21
        rst = Me.POBO.UpdateStatusForCancelPO(Request.QueryString("POID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval4_ddlIsApproved4_SelectedValue_1() As Boolean '' For Four Approval

        ddlIsApproval4.SelectedValue = "1"

        Routing = "for PO Approval 5"
        If EmailLastApproval = True Then
            EmailPendingAction = "For Delivery"
        Else
            EmailPendingAction = "Approval 5"
        End If
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Order"
        RoutingReason = 5
        Activity_Type_ID = 4

        Return True
    End Function
    Protected Function Approval4_ddlIsApproved4_SelectedValue_2() As Boolean '' For Four Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back For Initiator"
        EmailPendingAction = "Modification"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Order"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsApproval4.SelectedValue = "2"
        rst = Me.POBO.SentBackForPOInitiator(Request.QueryString("POID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", SentBackfromApprovalAuthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval4_ddlIsApproved4_SelectedValue_3() As Boolean '' For Four Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = 21
        EmailPendingAction = "PO Cancelled"
        ddlIsApproval4.SelectedValue = "0"

        rst = Me.POBO.UpdateStatusForCancelPO(Request.QueryString("POID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval5_ddlIsApproved5_SelectedValue_1() As Boolean '' For Fifth Approval

        EmailSentToName = ddlPreparedBy.SelectedItem.Text

        If EmailLastApproval = True Then
            EmailPendingAction = "For Delivery"
            Routing = "for PO Approval 6"
            RoutingReason = 13
            Activity_Type_ID = 23
        Else
            EmailPendingAction = "Approval 6"
            Routing = "for PO Approval 6"
            RoutingReason = 6
            Activity_Type_ID = 7
        End If

        EmailRole = "Purchase Order"

        ddlIsApproval5.SelectedValue = "1"
        Return True
    End Function
    Protected Function Approval5_ddlIsApproved5_SelectedValue_2() As Boolean '' For Fifth Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back For Initiator"
        EmailPendingAction = "Modification"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Order"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsApproval5.SelectedValue = "2"
        rst = Me.POBO.SentBackForPOInitiator(Request.QueryString("POID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", SentBackfromApprovalAuthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval5_ddlIsApproved5_SelectedValue_3() As Boolean '' For Fifth Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = 21
        EmailPendingAction = "PO Cancelled"
        ddlIsApproval5.SelectedValue = "0"
        rst = Me.POBO.UpdateStatusForCancelPO(Request.QueryString("POID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval6_ddlIsApproved6_SelectedValue_1() As Boolean '' For Sixth Approval

        EmailSentToName = ddlPreparedBy.SelectedItem.Text

        If EmailLastApproval = True Then
            EmailPendingAction = "For Delivery"
            Routing = "for PO Approval 6"
            RoutingReason = 13
            Activity_Type_ID = 23
        Else
            EmailPendingAction = "Approval 6"
            Routing = "for PO Approval 6"
            RoutingReason = 6
            Activity_Type_ID = 7
        End If

        EmailRole = "Purchase Order"
        RoutingReason = 7
        Activity_Type_ID = 6
        ddlIsApproval6.SelectedValue = "1"
        Return True
    End Function
    Protected Function Approval6_ddlIsApproved6_SelectedValue_2() As Boolean '' For Fifth Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back For Initiator"
        EmailPendingAction = "Modification"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Order"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsApproval6.SelectedValue = "2"
        rst = Me.POBO.SentBackForPOInitiator(Request.QueryString("POID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", SentBackfromApprovalAuthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval6_ddlIsApproved6_SelectedValue_3() As Boolean '' For Fifth Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = 21
        EmailPendingAction = "PO Cancelled"
        ddlIsApproval6.SelectedValue = "0"
        rst = Me.POBO.UpdateStatusForCancelPO(Request.QueryString("POID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval7_ddlIsApproved7_SelectedValue_1() As Boolean '' For Sixth Approval
        Routing = "for PO Approval 8"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        If EmailLastApproval = True Then
            EmailPendingAction = "For Delivery"
        Else
            EmailPendingAction = "Approval 8"
        End If

        EmailRole = "Purchase Order"
        RoutingReason = 8
        Activity_Type_ID = 7
        ddlIsApproval7.SelectedValue = "1"
        Return True
    End Function
    Protected Function Approval7_ddlIsApproved7_SelectedValue_2() As Boolean '' For Fifth Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back For Initiator"
        EmailPendingAction = "Modification"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Order"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsApproval7.SelectedValue = "2"
        rst = Me.POBO.SentBackForPOInitiator(Request.QueryString("POID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", SentBackfromApprovalAuthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval7_ddlIsApproved7_SelectedValue_3() As Boolean '' For Fifth Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = 21
        EmailPendingAction = "PO Cancelled"
        ddlIsApproval7.SelectedValue = "0"
        rst = Me.POBO.UpdateStatusForCancelPO(Request.QueryString("POID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval8_ddlIsApproved8_SelectedValue_1() As Boolean '' For Sixth Approval
        Routing = "for PO Approval 9"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        If EmailLastApproval = True Then
            EmailPendingAction = "For Delivery"
        Else
            EmailPendingAction = "Approval 9"
        End If

        EmailRole = "Purchase Order"
        RoutingReason = 9
        Activity_Type_ID = 8
        ddlIsApproval8.SelectedValue = "1"
        Return True
    End Function
    Protected Function Approval8_ddlIsApproved8_SelectedValue_2() As Boolean '' For Fifth Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back For Initiator"
        EmailPendingAction = "Modification"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Order"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsApproval8.SelectedValue = "2"
        rst = Me.POBO.SentBackForPOInitiator(Request.QueryString("POID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", SentBackfromApprovalAuthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval8_ddlIsApproved8_SelectedValue_3() As Boolean '' For Fifth Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = 21
        EmailPendingAction = "PO Cancelled"
        ddlIsApproval8.SelectedValue = "0"
        rst = Me.POBO.UpdateStatusForCancelPO(Request.QueryString("POID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval9_ddlIsApproved9_SelectedValue_1() As Boolean '' For Sixth Approval
        Routing = "for PO Approval 10"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        If EmailLastApproval = True Then
            EmailPendingAction = "For Delivery"
        Else
            EmailPendingAction = "Approval 10"
        End If

        EmailRole = "Purchase Order"
        RoutingReason = 10
        Activity_Type_ID = 9
        ddlIsApproval9.SelectedValue = "1"
        Return True
    End Function
    Protected Function Approval9_ddlIsApproved9_SelectedValue_2() As Boolean '' For Fifth Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back For Initiator"
        EmailPendingAction = "Modification"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Order"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsApproval9.SelectedValue = "2"
        rst = Me.POBO.SentBackForPOInitiator(Request.QueryString("POID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", SentBackfromApprovalAuthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval9_ddlIsApproved9_SelectedValue_3() As Boolean '' For Fifth Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = 21
        EmailPendingAction = "PO Cancelled"
        ddlIsApproval9.SelectedValue = "0"
        rst = Me.POBO.UpdateStatusForCancelPO(Request.QueryString("POID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval10_ddlIsApproved10_SelectedValue_1() As Boolean '' For Sixth Approval
        Routing = "for PO Approval 11"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        If EmailLastApproval = True Then
            EmailPendingAction = "For Delivery"
        Else
            EmailPendingAction = "Approval 11"
        End If

        EmailRole = "Purchase Order"
        RoutingReason = 11
        Activity_Type_ID = 10
        ddlIsApproval10.SelectedValue = "1"
        Return True
    End Function
    Protected Function Approval10_ddlIsApproved10_SelectedValue_2() As Boolean '' For Fifth Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back For Initiator"
        EmailPendingAction = "Modification"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Order"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsApproval10.SelectedValue = "2"
        rst = Me.POBO.SentBackForPOInitiator(Request.QueryString("POID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", SentBackfromApprovalAuthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval10_ddlIsApproved10_SelectedValue_3() As Boolean '' For Fifth Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = 21
        EmailPendingAction = "PO Cancelled"
        ddlIsApproval10.SelectedValue = "0"
        rst = Me.POBO.UpdateStatusForCancelPO(Request.QueryString("POID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval11_ddlIsApproved11_SelectedValue_1() As Boolean '' For Sixth Approval
        Routing = "for PO Approval 12"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        If EmailLastApproval = True Then
            EmailPendingAction = "For Delivery"
        Else
            EmailPendingAction = "Approval 12"
        End If

        EmailRole = "Purchase Order"
        RoutingReason = 12
        Activity_Type_ID = 11
        ddlIsApproval11.SelectedValue = "1"
        Return True
    End Function
    Protected Function Approval11_ddlIsApproved11_SelectedValue_2() As Boolean '' For Fifth Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back For Initiator"
        EmailPendingAction = "Modification"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Order"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsApproval11.SelectedValue = "2"
        rst = Me.POBO.SentBackForPOInitiator(Request.QueryString("POID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", SentBackfromApprovalAuthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval11_ddlIsApproved11_SelectedValue_3() As Boolean '' For Fifth Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = 21
        EmailPendingAction = "PO Cancelled"
        ddlIsApproval11.SelectedValue = "0"
        rst = Me.POBO.UpdateStatusForCancelPO(Request.QueryString("POID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval12_ddlIsApproved12_SelectedValue_1() As Boolean '' For Sixth Approval
        Routing = "for PO Approval 13"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        If EmailLastApproval = True Then
            EmailPendingAction = "For Delivery"
        Else
            EmailPendingAction = "Approval 12"
        End If

        EmailRole = "Purchase Order"
        RoutingReason = 13
        Activity_Type_ID = 12
        ddlIsApproval12.SelectedValue = "1"
        Return True
    End Function
    Protected Function Approval12_ddlIsApproved12_SelectedValue_2() As Boolean '' For Fifth Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back For Initiator"
        EmailPendingAction = "Modification"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Order"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsApproval12.SelectedValue = "2"
        rst = Me.POBO.SentBackForPOInitiator(Request.QueryString("POID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", SentBackfromApprovalAuthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval12_ddlIsApproved12_SelectedValue_3() As Boolean '' For Fifth Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = 21
        EmailPendingAction = "PO Cancelled"
        ddlIsApproval12.SelectedValue = "0"
        rst = Me.POBO.UpdateStatusForCancelPO(Request.QueryString("POID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, txtBranch_name.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Order ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            DisplaySaveButtons.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

#End Region

#Region "EnableNDisableApproval"
    Private Sub EnableNDisableApproval_1()
        Me.ddlApproved1By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved1Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved1By.Visible = True
        Me.ddlApproved1By.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlApproved1By.Visible = True
        Me.ddlIsApproved1.Visible = True
        Me.ddlIsApproved1.Enabled = True
        Me.lblApprovedBy1PM.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsApproved1.Visible = False
        Else
            Me.ddlIsApproved1.Visible = True
        End If

        Me.ApprovalSequence_1.Text = 1
        Me.txthdnApprovalSequence.Text = "Approval1"
        If Session("UserType") = "E" And Request.QueryString("SentTo") = User.Identity.Name Then
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
        End If

    End Sub
    Private Sub EnableNDisableApproval_2()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1PM.Visible = True
        If Session("UserType") = "E" And Request.QueryString("SentTo") = User.Identity.Name Then
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
        End If
        Me.txthdnApprovalSequence.Text = "Approval2"
        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved2Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved2By.Visible = True
        Me.lblApproval2HOD.Visible = True
        Me.ApprovalSequence_1.Text = 2
        Me.ddlIsApproval2.Visible = True
        Me.ddlIsApproval2.Enabled = True
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsApproval2.Visible = False
        Else
            Me.ddlIsApproval2.Visible = True
        End If

    End Sub
    Private Sub EnableNDisableApproval_3()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1PM.Visible = True
        If Session("UserType") = "E" And Request.QueryString("SentTo") = User.Identity.Name Then
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
        End If
        Me.txthdnApprovalSequence.Text = "Approval3"
        Me.ddlApproved2By.Visible = True

        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2HOD.Visible = True
        Me.ddlIsApproval2.Visible = True
        Me.ddlIsApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsApproval3.Visible = False
        Else
            Me.ddlIsApproval3.Visible = True
        End If

        Me.ddlApproved3By.Visible = True
        Me.ddlApproved3By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved3Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3DF.Visible = True
        Me.ApprovalSequence_1.Text = 3
        Me.ddlIsApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

    End Sub
    Private Sub EnableNDisableApproval_4()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1PM.Visible = True
        If Session("UserType") = "E" And Request.QueryString("SentTo") = User.Identity.Name Then
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
        End If
        Me.txthdnApprovalSequence.Text = "Approval4"
        Me.ddlApproved2By.Visible = True

        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2HOD.Visible = True
        Me.ddlIsApproval2.Visible = True
        Me.ddlIsApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False
        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsApproval4.Visible = False
        Else
            Me.ddlIsApproval4.Visible = True
        End If


        Me.ddlApproved3By.Visible = True

        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3DF.Visible = True
        Me.ApprovalSequence_1.Text = 4
        Me.ddlIsApproval3.Visible = True
        Me.ddlIsApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved4Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4GM.Visible = True

        Me.ddlIsApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

    End Sub
    Private Sub EnableNDisableApproval_5()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1PM.Visible = True
        If Session("UserType") = "E" And Request.QueryString("SentTo") = User.Identity.Name Then
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
        End If
        Me.txthdnApprovalSequence.Text = "Approval5"
        Me.ddlApproved2By.Visible = True

        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2HOD.Visible = True
        Me.ddlIsApproval2.Visible = True
        Me.ddlIsApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False
        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsApproval5.Visible = False
        Else
            Me.ddlIsApproval5.Visible = True
        End If

        Me.ddlApproved3By.Visible = True

        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3DF.Visible = True
        Me.ApprovalSequence_1.Text = 5
        Me.ddlIsApproval3.Visible = True
        Me.ddlIsApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4GM.Visible = True

        Me.ddlIsApproval4.Visible = True
        Me.ddlIsApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlApproved5By.Visible = True
        Me.ddlApproved5By.Enabled = False
        Me.lblApproval5.Visible = True
        Me.ddlApproved5By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved5Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlIsApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

    End Sub

    Private Sub EnableNDisableApproval_6()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1PM.Visible = True
        If Session("UserType") = "E" And Request.QueryString("SentTo") = User.Identity.Name Then
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
        End If
        Me.txthdnApprovalSequence.Text = "Approval6"
        Me.ddlApproved2By.Visible = True

        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2HOD.Visible = True
        Me.ddlIsApproval2.Visible = True
        Me.ddlIsApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsApproval6.Visible = False
        Else
            Me.ddlIsApproval6.Visible = True
        End If

        Me.ddlApproved3By.Visible = True

        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3DF.Visible = True
        Me.ApprovalSequence_1.Text = 6
        Me.ddlIsApproval3.Visible = True
        Me.ddlIsApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4GM.Visible = True

        Me.ddlIsApproval4.Visible = True
        Me.ddlIsApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlIsApproval5.Visible = True
        Me.ddlIsApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

        Me.ddlApproved6By.Visible = True
        Me.ddlApproved6By.Enabled = False
        Me.lblApproval6.Visible = True
        Me.ddlApproved6By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved6Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlIsApproval6.Enabled = False
        Me.txtApproved6Date.Visible = True
        Me.txtApproved6Date.Enabled = False

    End Sub

    Private Sub EnableNDisableApproval_7()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1PM.Visible = True
        If Session("UserType") = "E" And Request.QueryString("SentTo") = User.Identity.Name Then
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
        End If
        Me.txthdnApprovalSequence.Text = "Approval7"
        Me.ddlApproved2By.Visible = True

        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2HOD.Visible = True
        Me.ddlIsApproval2.Visible = True
        Me.ddlIsApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsApproval7.Visible = False
        Else
            Me.ddlIsApproval7.Visible = True
        End If

        Me.ddlApproved3By.Visible = True

        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3DF.Visible = True
        Me.ApprovalSequence_1.Text = 7
        Me.ddlIsApproval3.Visible = True
        Me.ddlIsApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4GM.Visible = True

        Me.ddlIsApproval4.Visible = True
        Me.ddlIsApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlIsApproval5.Visible = True
        Me.ddlIsApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

        Me.ddlIsApproval6.Visible = True
        Me.ddlIsApproval6.Enabled = False
        Me.txtApproved6Date.Visible = True
        Me.txtApproved6Date.Enabled = False

        Me.ddlApproved7By.Visible = True
        Me.ddlApproved7By.Enabled = False
        Me.lblApproval7.Visible = True
        Me.ddlApproved7By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved7Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlIsApproval7.Enabled = False
        Me.txtApproved7Date.Visible = True
        Me.txtApproved7Date.Enabled = False

    End Sub


    Private Sub EnableNDisableApproval_8()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1PM.Visible = True
        If Session("UserType") = "E" And Request.QueryString("SentTo") = User.Identity.Name Then
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
        End If
        Me.txthdnApprovalSequence.Text = "Approval8"
        Me.ddlApproved2By.Visible = True

        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2HOD.Visible = True
        Me.ddlIsApproval2.Visible = True
        Me.ddlIsApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsApproval8.Visible = False
        Else
            Me.ddlIsApproval8.Visible = True
        End If

        Me.ddlApproved3By.Visible = True

        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3DF.Visible = True
        Me.ApprovalSequence_1.Text = 8
        Me.ddlIsApproval3.Visible = True
        Me.ddlIsApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4GM.Visible = True

        Me.ddlIsApproval4.Visible = True
        Me.ddlIsApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlIsApproval5.Visible = True
        Me.ddlIsApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

        Me.ddlIsApproval6.Visible = True
        Me.ddlIsApproval6.Enabled = False
        Me.txtApproved6Date.Visible = True
        Me.txtApproved6Date.Enabled = False

        Me.ddlIsApproval7.Visible = True
        Me.ddlIsApproval7.Enabled = False
        Me.txtApproved7Date.Visible = True
        Me.txtApproved7Date.Enabled = False

        Me.ddlApproved8By.Visible = True
        Me.ddlApproved8By.Enabled = False
        Me.lblApproval8.Visible = True
        Me.ddlApproved8By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved8Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlIsApproval8.Enabled = False
        Me.txtApproved8Date.Visible = True
        Me.txtApproved8Date.Enabled = False

    End Sub

    Private Sub EnableNDisableApproval_9()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1PM.Visible = True
        If Session("UserType") = "E" And Request.QueryString("SentTo") = User.Identity.Name Then
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
        End If
        Me.txthdnApprovalSequence.Text = "Approval9"
        Me.ddlApproved2By.Visible = True

        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2HOD.Visible = True
        Me.ddlIsApproval2.Visible = True
        Me.ddlIsApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsApproval9.Visible = False
        Else
            Me.ddlIsApproval9.Visible = True
        End If

        Me.ddlApproved3By.Visible = True

        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3DF.Visible = True
        Me.ApprovalSequence_1.Text = 9
        Me.ddlIsApproval3.Visible = True
        Me.ddlIsApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4GM.Visible = True

        Me.ddlIsApproval4.Visible = True
        Me.ddlIsApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlIsApproval5.Visible = True
        Me.ddlIsApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

        Me.ddlIsApproval6.Visible = True
        Me.ddlIsApproval6.Enabled = False
        Me.txtApproved6Date.Visible = True
        Me.txtApproved6Date.Enabled = False

        Me.ddlIsApproval7.Visible = True
        Me.ddlIsApproval7.Enabled = False
        Me.txtApproved7Date.Visible = True
        Me.txtApproved7Date.Enabled = False

        Me.ddlIsApproval8.Visible = True
        Me.ddlIsApproval8.Enabled = False
        Me.txtApproved8Date.Visible = True
        Me.txtApproved8Date.Enabled = False

        Me.ddlApproved9By.Visible = True
        Me.ddlApproved9By.Enabled = False
        Me.lblApproval9.Visible = True
        Me.ddlApproved9By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved9Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlIsApproval9.Enabled = False
        Me.txtApproved9Date.Visible = True
        Me.txtApproved9Date.Enabled = False

    End Sub

    Private Sub EnableNDisableApproval_10()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1PM.Visible = True
        If Session("UserType") = "E" And Request.QueryString("SentTo") = User.Identity.Name Then
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
        End If
        Me.txthdnApprovalSequence.Text = "Approval10"
        Me.ddlApproved2By.Visible = True

        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2HOD.Visible = True
        Me.ddlIsApproval2.Visible = True
        Me.ddlIsApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsApproval10.Visible = False
        Else
            Me.ddlIsApproval10.Visible = True
        End If

        Me.ddlApproved3By.Visible = True

        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3DF.Visible = True
        Me.ApprovalSequence_1.Text = 10
        Me.ddlIsApproval3.Visible = True
        Me.ddlIsApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4GM.Visible = True

        Me.ddlIsApproval4.Visible = True
        Me.ddlIsApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlIsApproval5.Visible = True
        Me.ddlIsApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

        Me.ddlIsApproval6.Visible = True
        Me.ddlIsApproval6.Enabled = False
        Me.txtApproved6Date.Visible = True
        Me.txtApproved6Date.Enabled = False

        Me.ddlIsApproval7.Visible = True
        Me.ddlIsApproval7.Enabled = False
        Me.txtApproved7Date.Visible = True
        Me.txtApproved7Date.Enabled = False

        Me.ddlIsApproval8.Visible = True
        Me.ddlIsApproval8.Enabled = False
        Me.txtApproved8Date.Visible = True
        Me.txtApproved8Date.Enabled = False

        Me.ddlIsApproval9.Visible = True
        Me.ddlIsApproval9.Enabled = False
        Me.txtApproved9Date.Visible = True
        Me.txtApproved9Date.Enabled = False

        Me.ddlApproved10By.Visible = True
        Me.ddlApproved10By.Enabled = False
        Me.lblApproval10.Visible = True
        Me.ddlApproved10By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved10Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlIsApproval10.Enabled = False
        Me.txtApproved10Date.Visible = True
        Me.txtApproved10Date.Enabled = False

    End Sub

    Private Sub EnableNDisableApproval_11()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1PM.Visible = True
        If Session("UserType") = "E" And Request.QueryString("SentTo") = User.Identity.Name Then
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
        End If
        Me.txthdnApprovalSequence.Text = "Approval11"
        Me.ddlApproved2By.Visible = True

        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2HOD.Visible = True
        Me.ddlIsApproval2.Visible = True
        Me.ddlIsApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsApproval11.Visible = False
        Else
            Me.ddlIsApproval11.Visible = True
        End If

        Me.ddlApproved3By.Visible = True

        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3DF.Visible = True
        Me.ApprovalSequence_1.Text = 11
        Me.ddlIsApproval3.Visible = True
        Me.ddlIsApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4GM.Visible = True

        Me.ddlIsApproval4.Visible = True
        Me.ddlIsApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlIsApproval5.Visible = True
        Me.ddlIsApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

        Me.ddlIsApproval6.Visible = True
        Me.ddlIsApproval6.Enabled = False
        Me.txtApproved6Date.Visible = True
        Me.txtApproved6Date.Enabled = False

        Me.ddlIsApproval7.Visible = True
        Me.ddlIsApproval7.Enabled = False
        Me.txtApproved7Date.Visible = True
        Me.txtApproved7Date.Enabled = False

        Me.ddlIsApproval8.Visible = True
        Me.ddlIsApproval8.Enabled = False
        Me.txtApproved8Date.Visible = True
        Me.txtApproved8Date.Enabled = False

        Me.ddlIsApproval9.Visible = True
        Me.ddlIsApproval9.Enabled = False
        Me.txtApproved9Date.Visible = True
        Me.txtApproved9Date.Enabled = False

        Me.ddlIsApproval10.Visible = True
        Me.ddlIsApproval10.Enabled = False
        Me.txtApproved10Date.Visible = True
        Me.txtApproved10Date.Enabled = False

        Me.ddlApproved11By.Visible = True
        Me.ddlApproved11By.Enabled = False
        Me.lblApproval11.Visible = True
        Me.ddlApproved11By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved11Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlIsApproval11.Enabled = False
        Me.txtApproved10Date.Visible = True
        Me.txtApproved10Date.Enabled = False

    End Sub

    Private Sub EnableNDisableApproval_12()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1PM.Visible = True
        If Session("UserType") = "E" And Request.QueryString("SentTo") = User.Identity.Name Then
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
        End If
        Me.txthdnApprovalSequence.Text = "Approval12"
        Me.ddlApproved2By.Visible = True

        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2HOD.Visible = True
        Me.ddlIsApproval2.Visible = True
        Me.ddlIsApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsApproval11.Visible = False
        Else
            Me.ddlIsApproval11.Visible = True
        End If

        Me.ddlApproved3By.Visible = True

        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3DF.Visible = True
        Me.ApprovalSequence_1.Text = 12
        Me.ddlIsApproval3.Visible = True
        Me.ddlIsApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4GM.Visible = True

        Me.ddlIsApproval4.Visible = True
        Me.ddlIsApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlIsApproval5.Visible = True
        Me.ddlIsApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

        Me.ddlIsApproval6.Visible = True
        Me.ddlIsApproval6.Enabled = False
        Me.txtApproved6Date.Visible = True
        Me.txtApproved6Date.Enabled = False

        Me.ddlIsApproval7.Visible = True
        Me.ddlIsApproval7.Enabled = False
        Me.txtApproved7Date.Visible = True
        Me.txtApproved7Date.Enabled = False

        Me.ddlIsApproval8.Visible = True
        Me.ddlIsApproval8.Enabled = False
        Me.txtApproved8Date.Visible = True
        Me.txtApproved8Date.Enabled = False

        Me.ddlIsApproval9.Visible = True
        Me.ddlIsApproval9.Enabled = False
        Me.txtApproved9Date.Visible = True
        Me.txtApproved9Date.Enabled = False

        Me.ddlIsApproval10.Visible = True
        Me.ddlIsApproval10.Enabled = False
        Me.txtApproved10Date.Visible = True
        Me.txtApproved10Date.Enabled = False

        Me.ddlApproved11By.Visible = True
        Me.ddlApproved11By.Enabled = False
        Me.lblApproval11.Visible = True
        Me.ddlApproved11By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved11Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlIsApproval11.Enabled = False
        Me.txtApproved10Date.Visible = True
        Me.txtApproved10Date.Enabled = False

    End Sub

#End Region

#Region "Web Methods"

    <System.Web.Script.Services.ScriptMethod(),
     System.Web.Services.WebMethod()>
    Public Shared Function GetSupplierList(ByVal prefixText As String, ByVal count As Integer) As String()

        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As List(Of String) = New List(Of String)

        dt = CType(HttpContext.Current.Session("Supplier"), DataTable)

        If (Not (dt) Is Nothing) Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = ("Supplier_Name LIKE '%" + (prefixText + "%' "))
            dv.Sort = "Supplier_Name ASC"
            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv
                If (indx <= count) Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Supplier_ID").ToString + " | " + dvr("Supplier_Name").ToString, dvr("Supplier_Name").ToString))
                    indx = (indx + 1)
                End If

            Next
        End If

        Return suggestions.ToArray

    End Function

#End Region

End Class