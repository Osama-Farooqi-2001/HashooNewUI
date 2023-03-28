Imports Modules.Common
Imports Security.SecurityBOL
Imports Invoicing.InvoicingBOL
Imports System.Data
Imports System.Data.SqlClient
Imports System.Net.Mail
Imports System.Net.Mail.MailMessage
Imports Inventory.InventoryBOL
Imports System.IO

Partial Class SalesTaxInvoice
    Inherits System.Web.UI.Page

#Region "Declarations"
    Private SalesTaxInvoiceFormID As Integer = 116
    Dim _TransactionID As String
    Dim _InvoiceID As Long
    Dim CompanyName As String
    Dim Receipt_Master_ID As Integer
    Private SalesTaxInvoiceBO As SalesTaxInvoiceBusinessObject
    Private _objDataDetail As Receipt_Detail
    Private AMRBO As AdministrativeMaterialRequestBusinessObject
    Private _cls As clsSetup
    Private mail As MailMessage
    Private smtp As SmtpClient

    Dim ApprovalActionTxt As String = "A Payment Advice is pending in your bucket for necessary approval. Details are as follows: " ''sent To Approval
    Dim ClosedActionTxt As String = "A payment advice is close and finally approved. Details are as follows: " ''Finally approved Approval
#End Region

#Region "Procedure"
    Function fillddlGst() As DataTable

        'If Session("Gst") Is Nothing Then
        Dim rst As Result = _objDataDetail.GetTaxValuesData(lblPropertyID.Text)
        Dim _dt As DataTable = (rst.ResultSet.Tables(0))

        Session("Gst") = _dt
        'End If

        Return CType(Session("Gst"), DataTable)

    End Function
    
    Private Sub SetControlsEnableStatus(ByVal status As Boolean)

        Me.txtTransactionID.ReadOnly = True
        Me.txtTransactionDate.ReadOnly = True
        Me.ddlCustomer.Enabled = status
        Me.ddlStatus.Enabled = False
        Me.txtContactNo.ReadOnly = True
        Me.txtContactPerson.ReadOnly = True
        Me.txtAddress.ReadOnly = True
        Me.txtSalesTaxNo.ReadOnly = Not status
        Me.txtNTNNo.ReadOnly = Not status
        Me.txtPaymentDueDuration.ReadOnly = Not status
        Me.ddlCurrency.Enabled = status
        Me.txtComment.ReadOnly = Not status
        Me.txtWhtHoldingAmount.Enabled = status
        Me.txtCRC.Enabled = status
        Me.txtPOReceviedBy.Enabled = status
        Me.txtOrderedFor.Enabled = status
        Me.txtDeliveryDate.Enabled = status
        txtSendTo.Visible = False
        lblSendTo.Visible = False
        If Me.txtITSMNo.Text = String.Empty Then
            Me.txtITSMNo.Enabled = True
        Else
            Me.txtITSMNo.Enabled = False
        End If
        Me.txtPaymentDueDuration.ReadOnly = Not status
        Me.gvSalesTaxInvoiceSourceDetail.Columns(0).Visible = status
        Me.gvSalesTaxInvoiceSourceDetail.ShowFooter = status
        Me.btnLoadItems.Enabled = status
        Me.btnDeleteSalesTaxInvoiceItemDetail.Enabled = status
        Me.gvSalesTaxInvoiceItemDetail.ShowFooter = status
        Me.btnCalculateTotalSaleAmount.Visible = status
        Me.gvSalesTaxInvoiceServicesDetail.Enabled = status
        Me.gvSalesTaxInvoiceServicesDetail.ShowFooter = status
        If Session("UserType") = "S" Then
            Me.gvAttachmentDetail.ShowFooter = True
            Me.Label1.Visible = False
            Me.lbtnReceiptID.Visible = False
            pnAddtionalHeaderRouting.Visible = False
        End If
        Me.lblVendorInvoiceNo.Visible = True
        Me.txtVendorInvoiceNo.Visible = True
        Me.txtVendorInvoiceNo.Enabled = True
        Me.txtVendorInvoiceNo.ReadOnly = False
        Me.txtDeliveryChallanNo.Enabled = status
    End Sub
    Private Sub SetSignatoriesEnableStatus(ByVal status As Boolean)

        Me.ddlPreparedBy.Enabled = status
        Me.txtPreparedDate.ReadOnly = True

        Me.ddlModifiedBy.Enabled = status
        Me.txtModifiedDate.ReadOnly = True
        Me.ddlStatusChangedBy.Enabled = status
        Me.txtStatusChangedDate.ReadOnly = True

        Me.ddlApproved1By.Enabled = status
        Me.txtApproved1Date.ReadOnly = True
        Me.chkApproved1.Enabled = status
        Me.ddlApproved2By.Enabled = status
        Me.txtApproved2Date.ReadOnly = True
        Me.chkApproved2.Enabled = status
        Me.txtVendorInvoiceNo.ReadOnly = True
        Me.txtReceivedByCustomer.ReadOnly = True
        Me.txtReceivedDateCustomer.ReadOnly = True

    End Sub
    Private Sub SetMasterValidatorsEnableStatus(ByVal status As Boolean)

        Me.rfvTransactionID.Enabled = status
        Me.rfvTransactionDate.Enabled = status
        Me.revTransactionDate.Enabled = status
        Me.rfvStatus.Enabled = status
        ''Me.rfvCurrency.Enabled = status
        Me.revReceivedDateCustomer.Enabled = status
        Me.rfvCustomer.Enabled = status
        Me.rfvPreparedBy.Enabled = status
        Me.rfvPreparedDate.Enabled = status

    End Sub
    Public Sub LoadStartupData()

        Dim rst As Result = SalesTaxInvoiceBO.GetStartUpData(IIf(Request.QueryString("OperationMode") = "Auto", User.Identity.Name, hdnRoutingSentTo.Value))

        If rst.IsSuccessful Then
            Me.ddlStatus.DataSource = rst.ResultSet.Tables(0)
            Me.ddlStatus.DataValueField = "Status_ID"
            Me.ddlStatus.DataTextField = "Status_Name"
            Me.ddlStatus.DataBind()

            HttpContext.Current.Session("EmployeeList") = rst.ResultSet.Tables(1)

            Me.ddlCurrency.DataSource = rst.ResultSet.Tables(2)
            Me.ddlCurrency.DataValueField = "Currency_ID"
            Me.ddlCurrency.DataTextField = "Symbol"
            Me.ddlCurrency.DataBind()

            Me.ddlCustomer.DataSource = rst.ResultSet.Tables(3)
            Me.ddlCustomer.DataValueField = "Supplier_ID"
            Me.ddlCustomer.DataTextField = "Supplier_Name"
            Me.ddlCustomer.DataBind()
            Me.ddlCustomer.SelectedValue = ViewState("SupplierUser_ID")

            If Request.QueryString("OperationMode") = "Auto" Then
                Me.lblPropertyID.Text = rst.ResultSet.Tables(4).Rows(0)("Property_ID").ToString().Trim()
                Me.lblProperty.Text = rst.ResultSet.Tables(4).Rows(0)("Property_Name").ToString().Trim()
                Me.lblDepartmentID.Text = rst.ResultSet.Tables(4).Rows(0)("Department_ID").ToString().Trim()
                Me.lblDepartment.Text = rst.ResultSet.Tables(4).Rows(0)("Deparment_Name").ToString().Trim()
            End If

            Me.lblerror.Text = ""

        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return
        End If
    End Sub
    Public Function CreateSalesTaxInvoiceSourceDetailTable() As DataTable

        Dim dt As New DataTable
        dt.Columns.Add("Sales_Tax_Invoice_Source_Detail_ID")
        dt.Columns.Add("Source_Ref_ID")
        dt.Columns.Add("Receipt_ID")

        Return dt
    End Function
    Public Sub LoadSalesTaxInvoiceSourceDetail(ByVal dtSalesTaxInvoiceSourceDetail As DataTable)

        If Session("UserType") = "S" Then
            Me.gvSalesTaxInvoiceSourceDetail.Visible = False
        Else
            Me.gvSalesTaxInvoiceSourceDetail.Visible = True
        End If
        If dtSalesTaxInvoiceSourceDetail.Rows.Count = 0 Then
            dtSalesTaxInvoiceSourceDetail.Rows.Add(dtSalesTaxInvoiceSourceDetail.NewRow()) '; // add empty row
            Me.gvSalesTaxInvoiceSourceDetail.DataSource = dtSalesTaxInvoiceSourceDetail
            Me.gvSalesTaxInvoiceSourceDetail.ShowFooter = True
            Me.gvSalesTaxInvoiceSourceDetail.DataBind()
            Me.gvSalesTaxInvoiceSourceDetail.Rows(0).Visible = False
            Me.gvSalesTaxInvoiceSourceDetail.Rows(0).Controls.Clear()
            Me.gvSalesTaxInvoiceSourceDetail.Rows(0).Cells.Clear()

        Else
            Me.gvSalesTaxInvoiceSourceDetail.DataSource = dtSalesTaxInvoiceSourceDetail
            Me.gvSalesTaxInvoiceSourceDetail.DataBind()
        End If

        If Request.QueryString("OperationMode") = "Edit" Then
            lbtnReceiptID.Text = dtSalesTaxInvoiceSourceDetail.Rows(0)("Receipt_Trans_ID")
            lbtnReceiptID.CommandArgument = dtSalesTaxInvoiceSourceDetail.Rows(0)("Receipt_SentTo")
        End If
        ViewState("SalesTaxInvoiceSourceDetailID") = dtSalesTaxInvoiceSourceDetail.Rows(dtSalesTaxInvoiceSourceDetail.Rows.Count - 1)("Sales_Tax_Invoice_Source_Detail_ID")

        If ViewState("SalesTaxInvoiceSourceDetailID").ToString() = "" Then
            ViewState("SalesTaxInvoiceSourceDetailID") = 0
        End If

    End Sub
    Protected Sub LoadSalesTaxInvoiceData(ByVal ds As DataSet)

        If ds.Tables(0).Rows.Count > 0 Then
            ViewState("SalesTaxInvoiceID") = ds.Tables(0).Rows(0)("Sales_Tax_Invoice_ID")
            Me.txtTransactionID.Text = ds.Tables(0).Rows(0)("Transaction_ID")
            Me.txtTransactionDate.Text = Format(ds.Tables(0).Rows(0)("Transaction_Date"), "dd/MM/yyyy")

            Me.ddlCustomer.Items.Insert(0, New System.Web.UI.WebControls.ListItem(ds.Tables(0).Rows(0)("Customer_Name"), ds.Tables(0).Rows(0)("Customer_ID")))

            Me.txtContactNo.Text = ds.Tables(0).Rows(0)("Contact_No")
            Me.txtContactPerson.Text = ds.Tables(0).Rows(0)("Contact_Person")
            Me.txtAddress.Text = ds.Tables(0).Rows(0)("Address")
            Me.txtSalesTaxNo.Text = ds.Tables(0).Rows(0)("Sales_Tax_No")
            Me.txtWhtHoldingTax.Text = String.Format("{0:F2}", ds.Tables(0).Rows(0)("Wth_Holding_Tax"))
            Me.txtWhtHoldingAmount.Text = Format(ds.Tables(0).Rows(0)("Wth_Holding_Amount"), "###,##.#0")
            Me.txtSTax_Wth_Holding_Tax.Text = String.Format("{0:F2}", ds.Tables(0).Rows(0)("STax_Wth_Hold"))
            Me.txtSTax_Wth_Holding_Amonunt.Text = Format(ds.Tables(0).Rows(0)("STax_Wth_Hold_Amount"), "###,##.#0")
            Me.txtPOTotalAmount.Text = Format(ds.Tables(0).Compute("Sum(PO_Total_Amount)", ""), "###,##.#0")

            Me.txtPreviousPATotalAmount.Text = Format(ds.Tables(7).Rows(0)("PA_Previous_Generated_Amount"), "###,##.#0")

            Me.txtVendorInvoiceNo.Text = IIf(ds.Tables(0).Rows(0).IsNull("InvoiceNo"), String.Empty, ds.Tables(0).Rows(0)("InvoiceNo"))
            Me.txtInVoiceDate.Text = String.Format("{0:dd/MM/yyyy}", ds.Tables(0).Rows(0)("InvoiceDate"))
            Me.txtDeliveryChallanNo.Text = ds.Tables(0).Rows(0)("DeliveryChallanNo")
            Me.txtCRC.Text = ds.Tables(0).Rows(0)("CRC_No").ToString()
            Me.hdnOrderedFor.Value = ds.Tables(0).Rows(0)("Ordered_For_Employee_ID")
            Me.txtOrderedFor.Text = ds.Tables(0).Rows(0)("Ordered_For_Employee_Name")
            Me.hdnPOReceviedBy.Value = ds.Tables(0).Rows(0)("Received_By_Employee_ID")
            Me.txtPOReceviedBy.Text = ds.Tables(0).Rows(0)("Received_By_Employee_Name")
            Me.txtDeliveryDate.Text = Format(ds.Tables(0).Rows(0)("Delivery_Date"), "dd/MM/yyyy")

            Me.txtNTNNo.Text = ds.Tables(0).Rows(0)("NTN_No")
            Me.txtPaymentDueDuration.Text = ds.Tables(0).Rows(0)("Payment_Due_Duration")
            Me.txtPaymentDueDate.Text = Format(ds.Tables(0).Rows(0)("Payment_Due_Date"), "dd/MM/yyyy")
            Me.ddlCurrency.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("Currency_ID"), 1, ds.Tables(0).Rows(0)("Currency_ID"))
            Me.txtComment.Text = ds.Tables(0).Rows(0)("Comment")

            Me.ddlStatus.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("Status_ID"), 1, ds.Tables(0).Rows(0)("Status_ID"))
            Me.lblPropertyID.Text = ds.Tables(0).Rows(0)("Property_ID")
            Me.lblProperty.Text = ds.Tables(0).Rows(0)("Property_Name")
            Me.lblDepartmentID.Text = ds.Tables(0).Rows(0)("Department_ID")
            Me.lblDepartment.Text = ds.Tables(0).Rows(0)("Department_Name")
            Me.txtTotalAmount.Text = String.Format("{0:N}", ds.Tables(0).Rows(0)("Total_Sale_Amount"))
            Me.txtITSMNo.Text = IIf(ds.Tables(0).Rows(0).IsNull("ITSM_No"), "", ds.Tables(0).Rows(0)("ITSM_No"))

            Receipt_Master_ID = ds.Tables(0).Rows(0)("Receipt_Master_ID").ToString()

            ViewState("StatusID") = Me.ddlStatus.SelectedValue

            Me.txtReceivedByCustomer.Text = IIf(ds.Tables(0).Rows(0).IsNull("Received_By_Customer"), "", ds.Tables(0).Rows(0)("Received_By_Customer"))
            If Not IsDBNull(ds.Tables(0).Rows(0)("Received_Date_Customer")) And Not ds.Tables(0).Rows(0)("Received_Date_Customer") Is Nothing Then
                Me.txtReceivedDateCustomer.Text = Format(ds.Tables(0).Rows(0)("Received_Date_Customer"), "dd/MM/yyyy")
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Prepared_By_ID")) Then
                Me.ddlPreparedBy.Items.Clear()

                Me.ddlPreparedBy.Items.Add(New System.Web.UI.WebControls.ListItem(ds.Tables(0).Rows(0)("Prepared_By_ID"), ds.Tables(0).Rows(0)("Prepared_By_ID")))
                Me.txtPreparedDate.Text = Format(ds.Tables(0).Rows(0)("Prepared_Date"), "dd/MM/yyyy hh:mm tt")
                ViewState("PreparedByEmpID") = ds.Tables(0).Rows(0)("Prepared_Emp_ID")

            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Modified_By_ID")) Then
                Me.ddlModifiedBy.Items.Clear()
                Me.ddlModifiedBy.Items.Add(New System.Web.UI.WebControls.ListItem(ds.Tables(0).Rows(0)("Modified_Emp_Name"), ds.Tables(0).Rows(0)("Modified_By_ID")))
                Me.txtModifiedDate.Text = Format(ds.Tables(0).Rows(0)("Modified_Date"), "dd/MM/yyyy hh:mm tt")
            End If

            'uncomment By Zubaid
            If Not IsDBNull(ds.Tables(0).Rows(0)("Status_Changed_By_ID")) Then
                Me.ddlStatusChangedBy.Items.Clear()
                Me.ddlStatusChangedBy.Items.Add(New System.Web.UI.WebControls.ListItem(ds.Tables(0).Rows(0)("Status_Changed_Emp_Name"), ds.Tables(0).Rows(0)("Status_Changed_By_ID")))
                Me.txtStatusChangedDate.Text = Format(ds.Tables(0).Rows(0)("Status_Changed_Date"), "dd/MM/yyyy hh:mm tt")
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved1_By_ID")) Then
                Me.ddlApproved1By.Items.Clear()

                Me.ddlApproved1By.Items.Add(New System.Web.UI.WebControls.ListItem(ds.Tables(0).Rows(0)("Approved1_By_ID"), ds.Tables(0).Rows(0)("Approved1_By_ID")))
                Me.txtApproved1Date.Text = Format(ds.Tables(0).Rows(0)("Approved1_Date"), "dd/MM/yyyy hh:mm tt")
                Me.chkApproved1.Checked = True
                Me.lblApprovedBy1.Visible = True
                Me.lblApprovedBy1.Text = "Approval 1 By " + ds.Tables(0).Rows(0)("Designation_Approval_1")
                Me.ddlApproved1By.Visible = True
                Me.txtApproved1Date.Visible = True
                Me.lblStatusApproved1.Visible = True
                Me.lblStatusApproved1.Text = "Approved"

            Else ''Changes by Owais
                lblApprovedBy1.Text = "Approval 1 By " + AppUtility.GetEmployeeDesignation()
            End If


            ''zubaid
            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved2_By_ID")) Then
                Me.ddlApproved2By.Items.Clear()

                Me.ddlApproved2By.Items.Add(New System.Web.UI.WebControls.ListItem(ds.Tables(0).Rows(0)("Approved2_By_ID"), ds.Tables(0).Rows(0)("Approved2_By_ID")))
                Me.txtApproved2Date.Text = Format(ds.Tables(0).Rows(0)("Approved2_Date"), "dd/MM/yyyy hh:mm tt")
                Me.chkApproved2.Checked = True
                Me.lblApprovedBy2.Visible = True
                Me.ddlApproved2By.Visible = True
                Me.txtApproved2Date.Visible = True
                Me.lblStatusApproved2.Visible = True
                Me.lblApprovedBy2.Text = "Approval 2 By " + ds.Tables(0).Rows(0)("Designation_Approval_2")
                Me.lblStatusApproved2.Text = "Approved"
            Else ''Changes by Owais
                lblApprovedBy2.Text = "Approval 2 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved3_By_ID")) Then
                Me.ddlApproved3By.Items.Clear()

                Me.ddlApproved3By.Items.Add(New System.Web.UI.WebControls.ListItem(ds.Tables(0).Rows(0)("Approved3_By_ID"), ds.Tables(0).Rows(0)("Approved3_By_ID")))
                Me.txtApproved3Date.Text = Format(ds.Tables(0).Rows(0)("Approved3_Date"), "dd/MM/yyyy hh:mm tt")
                Me.lblApprovedBy3.Text = "Approval 3 By " + ds.Tables(0).Rows(0)("Designation_Approval_3")
                Me.lblStatusApproved3.Text = "Approved"

                Me.lblApprovedBy3.Visible = True
                Me.ddlApproved3By.Visible = True
                Me.txtApproved3Date.Visible = True
                Me.lblStatusApproved3.Visible = True
            Else ''Changes by Owais
                lblApprovedBy3.Text = "Approval 3 By " + AppUtility.GetEmployeeDesignation()
            End If

            If ds.Tables(0).Rows(0)("Closed_By_ID") <> "" Or ds.Tables(0).Rows(0)("Closed_By_ID") <> Nothing Then
                ViewState("LastApproved") = True
            Else
                ViewState("LastApproved") = False
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Received_By_ID")) Then

                Me.txtReceivedByCustomer.Text = ds.Tables(0).Rows(0).IsNull("Received_By_Customer")
                Me.txtReceivedDateCustomer.Text = ds.Tables(0).Rows(0).IsNull("Received_Date")

            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Supplier_Invoice_No")) Then
                Me.txtVendorInvoiceNo.Text = ds.Tables(0).Rows(0)("Supplier_Invoice_No").ToString()
            End If

            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable") = ds.Tables(1)
            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") = ds.Tables(2)
            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail") = ds.Tables(3)
            ''Changes by Owais 14-01-2019
            Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = ds.Tables(6)
            LoadAMRAttachmentDetail(ds.Tables(6))

            ''End changes by Owais 14-01-2019
            ViewState("POID") = ds.Tables(1).Rows(0)("Source_Ref_ID").ToString().Split()

            Me.LoadSalesTaxInvoiceSourceDetail(ds.Tables(1))
            Session("RNTransactionID") = ds.Tables(1).Rows(0)("Receipt_Trans_ID")

            Me.gvSalesTaxInvoiceItemDetail.DataSource = ds.Tables(2)
            Me.gvSalesTaxInvoiceItemDetail.DataBind()

            Me.gvSalesTaxInvoiceServicesDetail.DataSource = ds.Tables(3)
            Me.gvSalesTaxInvoiceServicesDetail.DataBind()

            If ds.Tables(2).Rows.Count > 0 Or ds.Tables(3).Rows.Count > 0 Then
                Dim ItemSumObjGrossValue, ItemSumObjtotSaleTax, ItemSumObjtotOtherTax, ItemSumObjtotValue, ServiceSumObjGrossValue, ServiceSumObjtotSaleTax, ServiceSumObjtotValue As Object
                ItemSumObjGrossValue = 0
                ItemSumObjtotOtherTax = 0
                ItemSumObjtotSaleTax = 0
                ItemSumObjtotValue = 0
                ServiceSumObjGrossValue = 0
                ServiceSumObjtotSaleTax = 0

                ServiceSumObjtotValue = 0
                If ds.Tables(2).Rows.Count > 0 Then
                    ItemSumObjGrossValue = ds.Tables(2).Compute("Sum(Total_Amount)", "")
                    ItemSumObjtotOtherTax = ds.Tables(2).Compute("Sum(additional_tax_amount)", "")

                    ItemSumObjtotSaleTax = ds.Tables(2).Compute("Sum(GST_Amount)", "")
                    ItemSumObjtotValue = ds.Tables(2).Compute("Sum(Total_Amount_Including_Tax)", "")
                End If
                If ds.Tables(3).Rows.Count > 0 Then
                    ServiceSumObjGrossValue = ds.Tables(3).Compute("Sum(Total_Amount)", "")

                    ServiceSumObjtotSaleTax = ds.Tables(3).Compute("Sum(GST_Amount)", "")
                    ServiceSumObjtotValue = ds.Tables(3).Compute("Sum(Total_Amount_Including_Tax)", "")
                End If

                txtGrossValue.Text = String.Format("{0:F2}", Convert.ToDecimal(ItemSumObjGrossValue + ServiceSumObjGrossValue).ToString("###,##0.#0")) '.ToString("###,###.#0")
                txtTaxIncAmount.Text = String.Format("{0:F2}", Convert.ToDecimal(ItemSumObjGrossValue + ItemSumObjtotSaleTax + ServiceSumObjGrossValue + ServiceSumObjtotSaleTax).ToString("###,##0.#0"))
                txtTotSaleTax.Text = String.Format("{0:F2}", Convert.ToDecimal(ItemSumObjtotSaleTax).ToString("###,##0.#0")) '.ToString("###,###.#0")
                txtOtherTax.Text = String.Format("{0:F2}", Convert.ToDecimal(ItemSumObjtotOtherTax + ServiceSumObjtotSaleTax).ToString("###,##0.#0"))
                txtTotalAmount.Text = String.Format("{0:F2}", Convert.ToDecimal(ItemSumObjtotValue + ServiceSumObjtotValue).ToString("###,##0.#0")) '.ToString("###,###.#0")

                If Me.txtTotalAmount.Text <> String.Empty And Me.txtWhtHoldingTax.Text <> String.Empty Then
                    txtWhtHoldingAmount.Text = String.Format("{0:F2}", Convert.ToDecimal((Convert.ToDecimal(txtTotalAmount.Text) * Convert.ToDecimal(txtWhtHoldingTax.Text)) / 100).ToString("###,##0.#0")) '.ToString("###,###.#0")
                End If

                If txtSTax_Wth_Holding_Tax.Text <> String.Empty Then
                    txtSTax_Wth_Holding_Amonunt.Text = String.Format("{0:F2}", Convert.ToDecimal((Convert.ToDecimal(txtTotSaleTax.Text) * Convert.ToDecimal(txtSTax_Wth_Holding_Tax.Text)) / 100).ToString("###,##0.#0")) '.ToString("###,##0.#0")
                End If

                If txtWhtHoldingAmount.Text <> String.Empty Then
                    txtNetPayableValue.Text = String.Format("{0:F2}", Convert.ToDecimal(txtTotalAmount.Text) - Convert.ToDecimal(txtWhtHoldingAmount.Text) - Convert.ToDecimal(txtSTax_Wth_Holding_Amonunt.Text).ToString("###,##0.#0")) '.ToString("###,###,##")
                End If
            End If


            If ds.Tables(4).Rows.Count > 0 Then
                Me.gvPaymentTermsDetail.DataSource = ds.Tables(4)
                Me.gvPaymentTermsDetail.DataBind()
            End If

            'Me.gvForwardSummary.Visible = True
            Me.gvForwardSummary.DataSource = ds.Tables(5)
            Me.gvForwardSummary.DataBind()

            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = "The record couldn't be fetched!"
        End If
    End Sub
    Public Sub LoadSignatories()

        'If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), SalesTaxInvoiceFormID, "CanEdit") = True And Request.QueryString("SentTo") = User.Identity.Name Then
        If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), SalesTaxInvoiceFormID, "CanEdit") = True And Me.hdnRoutingSentTo.Value = User.Identity.Name Then
            If Me.ddlApproved1By.Items.Count = 0 Then
                'if an user has edit rightsm can edit till this approval
                Me.SetControlsEnableStatus(False)

            Else
                Me.SetControlsEnableStatus(False)

            End If

            Me.ddlModifiedBy.Items.Clear()
            Me.ddlModifiedBy.Items.Add(New System.Web.UI.WebControls.ListItem(User.Identity.Name, User.Identity.Name))
            Me.txtModifiedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
            Me.ddlModifiedBy.Enabled = True
        End If
        ''zubaid

        If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), SalesTaxInvoiceFormID, "CanChangeStatus") = True Then
            If Me.ddlStatusChangedBy.Items.Count = 0 Then
                Me.ddlStatusChangedBy.Items.Add(New System.Web.UI.WebControls.ListItem(User.Identity.Name, User.Identity.Name))
                Me.txtStatusChangedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
            End If
            '   Me.ddlStatus.Enabled = True
        Else
            Me.ddlStatus.Enabled = False
        End If


        If Me.ddlApproved1By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), SalesTaxInvoiceFormID, "CanApprove1") And User.Identity.Name = hdnRoutingSentTo.Value And Session("UserType") = "E" And ddlPreparedBy.SelectedValue <> User.Identity.Name Then 'Changes by Owais'
            EnableNDisableApproval_1()
        ElseIf Me.ddlApproved2By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), SalesTaxInvoiceFormID, "CanApprove2") And User.Identity.Name = hdnRoutingSentTo.Value And Session("UserType") = "E" And ddlPreparedBy.SelectedValue <> User.Identity.Name Then 'Changes by Owais'
            EnableNDisableApproval_2()
        ElseIf Me.ddlApproved3By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), SalesTaxInvoiceFormID, "CanApprove3") And User.Identity.Name = hdnRoutingSentTo.Value And Session("UserType") = "E" And ddlPreparedBy.SelectedValue <> User.Identity.Name Then 'Changes by Owais'
            EnableNDisableApproval_3()
        ElseIf (Me.ddlApproved1By.Items.Count <> 0 And Me.ddlApproved2By.Items.Count <> 0 And Me.ddlApproved3By.Items.Count <> 0) And ViewState("LastApproved") = True Then
            ''Changes by Owais 14-01-2019
            Me.gvAttachmentDetail.Enabled = False
            Me.gvAttachmentDetail.ShowFooter = False
            Me.gvAttachmentDetail.FooterRow.Controls.Clear()
            Me.gvAttachmentDetail.Columns(3).Visible = False
            Me.gvSalesTaxInvoiceItemDetail.Enabled = False
            Me.txtSTax_Wth_Holding_Tax.Enabled = False
            Me.txtWhtHoldingTax.Enabled = False
            lblApprovedBy1.Visible = True
            lblApprovedBy2.Visible = True
            lblApprovedBy3.Visible = True
        ElseIf (User.Identity.Name <> hdnRoutingSentTo.Value And ViewState("LastApproved") = False) Then
            Me.gvAttachmentDetail.Enabled = False
            Me.gvAttachmentDetail.ShowFooter = False
            Me.gvAttachmentDetail.FooterRow.Controls.Clear()
            Me.gvAttachmentDetail.Columns(3).Visible = False
            Me.gvSalesTaxInvoiceItemDetail.Enabled = False
            Me.txtSTax_Wth_Holding_Tax.Enabled = False
            Me.txtWhtHoldingTax.Enabled = False
            ''End changes by Owais 14-01-2019
        ElseIf (User.Identity.Name = hdnRoutingSentTo.Value And ViewState("LastApproved") = False And ddlApproved1By.Items.Count > 0) Then
            Dim rstApprovalUser As Result = SalesTaxInvoiceBO.GetApprovalSequence(SalesTaxInvoiceFormID, lblPropertyID.Text, ApprovalSequence_1.Text + 1)
            If (rstApprovalUser.ResultSet.Tables(0).Rows(0)("Approval_Sequence") = 1) Then
                EnableNDisableApproval_1()
            ElseIf (Convert.ToInt32(rstApprovalUser.ResultSet.Tables(0).Rows(0)("Approval_Sequence")) = 2) Then
                EnableNDisableApproval_2()
            ElseIf (Convert.ToInt32(rstApprovalUser.ResultSet.Tables(0).Rows(0)("Approval_Sequence")) = 3) Then
                EnableNDisableApproval_3()
            End If
            Dim rst As Result = SalesTaxInvoiceBO.GetAttachmentDetailData(ViewState("SalesTaxInvoiceID"))
            If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                Me.gvAttachmentDetail.Enabled = False
                Me.gvAttachmentDetail.ShowFooter = False
                Me.gvAttachmentDetail.FooterRow.Controls.Clear()
            End If
            Me.gvSalesTaxInvoiceItemDetail.Enabled = False
            Me.txtSTax_Wth_Holding_Tax.Enabled = False
            Me.txtWhtHoldingTax.Enabled = False
        Else ' in case of view right

            btnSubmit.Visible = False
            txtSendTo.Visible = False
            txtSendingReason.Visible = False
            lblSendTo.Visible = False
            lblsendcomments.Visible = False
            'End If
        End If
    End Sub
    Protected Function GetMDYDate(ByVal dt As String) As DateTime
        Dim sp() As String = dt.Split("/")
        Return DateTime.Parse(sp(1) + "/" + sp(0) + "/" + sp(2))
    End Function
    Private Sub PopulateBusinessObject(ByVal BusinessObject As SalesTaxInvoiceBusinessObject)

        SalesTaxInvoiceBO.TransactionDate = GetMDYDate(Me.txtTransactionDate.Text.Trim)
        SalesTaxInvoiceBO.CustomerID = Me.ddlCustomer.SelectedValue
        SalesTaxInvoiceBO.SalesTaxNo = Me.txtSalesTaxNo.Text.Trim
        SalesTaxInvoiceBO.NTNNo = Me.txtNTNNo.Text.Trim
        SalesTaxInvoiceBO.PaymentDueDuration = CInt(Me.txtPaymentDueDuration.Text)
        SalesTaxInvoiceBO.CurrencyID = Me.ddlCurrency.SelectedValue
        SalesTaxInvoiceBO.Comment = Me.txtComment.Text.Trim
        SalesTaxInvoiceBO.StatusID = Me.ddlStatus.SelectedValue

        SalesTaxInvoiceBO.TotalSaleAmount = Me.txtTotalAmount.Text.Trim
        SalesTaxInvoiceBO.WthHoldingTax = Me.txtWhtHoldingTax.Text.Trim
        SalesTaxInvoiceBO.STax_Wth_Hold = Me.txtSTax_Wth_Holding_Tax.Text.Trim

        SalesTaxInvoiceBO.CRC_No = Me.txtCRC.Text.Trim

        SalesTaxInvoiceBO.Received_By_Employee_ID = Me.hdnPOReceviedBy.Value

        SalesTaxInvoiceBO.Delivery_Date = GetMDYDate(Me.txtDeliveryDate.Text.Trim)

        SalesTaxInvoiceBO.PaymentDueDate = GetMDYDate(Me.txtPaymentDueDate.Text.Trim())
        SalesTaxInvoiceBO.PaymentDueDate = GetMDYDate(Me.txtPaymentDueDate.Text.Trim())

        SalesTaxInvoiceBO.PropertyID = lblPropertyID.Text.Trim()
        SalesTaxInvoiceBO.DepartmentID = lblDepartmentID.Text.Trim()

        If Request.QueryString("OperationMode") = "Add" Or Request.QueryString("OperationMode") = "Auto" Then
            SalesTaxInvoiceBO.PreparedByID = Me.ddlPreparedBy.SelectedValue
            SalesTaxInvoiceBO.PreparedComment = "" 'Me.txtPreparedComment.Text
            SalesTaxInvoiceBO.PreparedDate = GetMDYDate(Me.txtPreparedDate.Text)
        End If

        If Request.QueryString("OperationMode") = "Edit" Then
            SalesTaxInvoiceBO.SalesTaxInvoiceID = ViewState("SalesTaxInvoiceID")
            SalesTaxInvoiceBO.TransactionID = Me.txtTransactionID.Text.Trim

            If Me.ddlModifiedBy.Items.Count > 0 Then
                SalesTaxInvoiceBO.ModifiedByID = Me.ddlModifiedBy.SelectedValue
                SalesTaxInvoiceBO.ModifiedDate = GetMDYDate(Me.txtModifiedDate.Text)
            End If

            'uncomment by Zubaid
            If Not ViewState("StatusID") = Me.ddlStatus.SelectedValue Then
                SalesTaxInvoiceBO.StatusChangedByID = User.Identity.Name
                SalesTaxInvoiceBO.StatusChangedDate = DateTime.Now

            ElseIf Me.ddlStatusChangedBy.Items.Count > 0 Then
                SalesTaxInvoiceBO.StatusChangedByID = Me.ddlStatusChangedBy.SelectedValue
                SalesTaxInvoiceBO.StatusChangedDate = GetMDYDate(Me.txtStatusChangedDate.Text)
            End If

            If Me.ddlApproved1By.Items.Count > 0 Then
                SalesTaxInvoiceBO.Approved1ByID = Me.ddlApproved1By.SelectedValue
                SalesTaxInvoiceBO.Approved1Date = GetMDYDate(Me.txtApproved1Date.Text)
                SalesTaxInvoiceBO.Approved1Comment = ""
                SalesTaxInvoiceBO.IsApproved1Approved = Me.chkApproved1.Checked
                SalesTaxInvoiceBO.ITSMNo = Me.txtITSMNo.Text
            End If

            ''Zubaid
            If Me.ddlApproved2By.Items.Count > 0 Then
                SalesTaxInvoiceBO.Approved2ByID = Me.ddlApproved2By.SelectedValue
                SalesTaxInvoiceBO.Approved2Date = GetMDYDate(Me.txtApproved2Date.Text)
                SalesTaxInvoiceBO.Approved2Comment = ""
                SalesTaxInvoiceBO.IsApproved2Approved = Me.chkApproved2.Checked
            End If

            If Me.ddlApproved3By.Items.Count > 0 Then
                SalesTaxInvoiceBO.Approved3ByID = Me.ddlApproved3By.SelectedValue
                SalesTaxInvoiceBO.Approved3Date = GetMDYDate(Me.txtApproved3Date.Text)

            End If

            If Me.txtReceivedByCustomer.Text <> "" Then
                SalesTaxInvoiceBO.ReceivedByID = txtReceivedByCustomer.Text
                SalesTaxInvoiceBO.ReceivedDate = GetMDYDate(Me.txtReceivedDateCustomer.Text)

            End If

            SalesTaxInvoiceBO.ReceivedByCustomer = Me.txtReceivedByCustomer.Text.Trim
            If Me.txtReceivedDateCustomer.Text.Trim <> "" Then
                SalesTaxInvoiceBO.ReceivedDateCustomer = GetMDYDate(Me.txtReceivedDateCustomer.Text.Trim)
            End If

            SalesTaxInvoiceBO.SupplierInvoiceNo = Me.txtVendorInvoiceNo.Text.Trim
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
        Try
            SalesTaxInvoiceBO = New SalesTaxInvoiceBusinessObject
            AMRBO = New AdministrativeMaterialRequestBusinessObject
            _objDataDetail = New Receipt_Detail
            If _cls Is Nothing Then
                _cls = New clsSetup
            End If
            If Not Page.IsPostBack Then
                ViewState("str") = ""

                Session("UserName") = User.Identity.Name
                If Session("InvoicingUserRights") Is Nothing Then
                    Dim userBO As New LoginBusinessObject()
                    ''Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Invoicing)
                    Dim rst As Result = userBO.GetUserRightsNew(User.Identity.Name)
                    If rst.IsSuccessful Then
                        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                            Session("InvoicingUserRights") = rst.ResultSet.Tables(0)
                            Session("UserType") = rst.ResultSet.Tables(1).Rows(0)("UserType")

                        Else
                            Alert.Show("You aren't allowed to access the page!")
                            Response.Redirect("../../default4.aspx", True)
                        End If
                    End If
                End If

                aceAB.ContextKey = SalesTaxInvoiceFormID

                If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), SalesTaxInvoiceFormID, "CanView") = False Then
                    Response.Write("<Script Language=JavaScript>alert('You don't have view rights of this form!')</Script>")

                    Response.Write("<Script Language=JavaScript>parent.location.href='../default4.aspx'</Script>") 'Changes by Owais
                End If

                Me.SetControlsEnableStatus(False)
                Me.SetSignatoriesEnableStatus(False)


                Dim rst1 As Result = SalesTaxInvoiceBO.GetValidUserID(User.Identity.Name)
                If rst1.ResultSet.Tables(0).Rows.Count = 0 Then

                Else
                    txtSendTo.Visible = False
                    'gvForwardSummary.Visible = False
                    lblSendTo.Visible = False
                    ViewState("Suplier_ID") = rst1.ResultSet.Tables(0).Rows(0)(0).ToString()
                End If


                If Request.QueryString("OperationMode") = "Add" Then
                    If Not Me.ddlPreparedBy.Items.Count > 0 Then
                        If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), SalesTaxInvoiceFormID, "CanPrepare") Then
                            Me.ddlPreparedBy.Items.Clear()
                            Me.ddlPreparedBy.Items.Add(New System.Web.UI.WebControls.ListItem(User.Identity.Name, User.Identity.Name))
                            Me.txtPreparedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
                            Me.ddlPreparedBy.Enabled = True
                            ddlStatus.Visible = False
                            lblStatus.Visible = False
                            'Me.txtPreparedComment.ReadOnly = False
                            Me.txtTransactionDate.Text = Format(DateTime.Now, "dd/MM/yyyy")
                            Me.SetControlsEnableStatus(True)
                            Me.LoadStartupData()

                            Me.btnSubmit.Text = "Generate Invoice"

                            Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = CreateAMRAttachmentDetailTable()
                            Me.LoadAMRAttachmentDetail(Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"))

                            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable") = CreateSalesTaxInvoiceSourceDetailTable()
                            Me.LoadSalesTaxInvoiceSourceDetail(Session(txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable"))

                            ' to avoid null error while saving if dont load items or other items
                            Dim _dtTemp As New DataTable
                            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") = _dtTemp
                            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail") = _dtTemp
                            If Session("POTransactionID") <> String.Empty Then
                                ViewState("POID") = Session("POTransactionID")
                                ViewState("RNID") = Session("RNTransactionID")
                                lbtnReceiptID.Text = Session("RNTransactionID").ToString().Trim()
                                Dim rst As Result
                                rst = SalesTaxInvoiceBO.GetPOGenerated(Session("POTransactionID"), Session("RNTransactionID"))
                                If rst.IsSuccessful Then
                                    If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                                        Dim dt As New DataTable
                                        dt = Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable")
                                        If Me.gvSalesTaxInvoiceSourceDetail.Rows(0).Visible = False Then
                                            dt.Rows.Clear()
                                        End If
                                        Dim dr As DataRow = dt.NewRow()
                                        dr("Sales_Tax_Invoice_Source_Detail_ID") = ViewState("SalesTaxInvoiceSourceDetailID") + 1
                                        dr("Source_Ref_ID") = Session("POTransactionID")  ''''' Request.QueryString("POTransactionID")

                                        dt.Rows.Add(dr)
                                        dt.AcceptChanges()

                                        ViewState("SalesTaxInvoiceSourceDetailID") = ViewState("SalesTaxInvoiceSourceDetailID") + 1
                                        Session(txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable") = dt

                                        Me.gvSalesTaxInvoiceSourceDetail.DataSource = dt
                                        Me.gvSalesTaxInvoiceSourceDetail.ShowFooter = False
                                        Me.gvSalesTaxInvoiceSourceDetail.DataBind()
                                    Else
                                        lblerror.Text = "Payment Advice is already generated!"
                                        Exit Sub
                                    End If
                                End If
                            End If
                            ddlCustomer.SelectedValue = Session("SupplierID") ''  Request.QueryString("SupplierID")
                            ddlCustomer_SelectedIndexChanged(ddlCustomer, e)
                            btnLoadItems_Click(btnSubmit, e)
                            ''Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceOtherItemDetail") = _dtTemp

                        Else
                            ' No Prepare right
                            Response.Write("<Script Language=JavaScript>alert('You aren't allowed to create a Payment Advice!')</Script>")
                            'Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                            Response.Write("<Script Language=JavaScript>parent.location.href='../default4.aspx'</Script>") 'Changes by Owais
                        End If
                    End If
                End If

                If Request.QueryString("OperationMode") = "Edit" Then
                    Dim rst As Result

                    'here load all data
                    'Dim _TransactionID As String = Request.QueryString("SalesTaxInvoiceTransactionID") 'if calling from other Forms
                    If Not String.IsNullOrEmpty(Request.QueryString("SalesTaxInvoiceID")) Then

                        Me.hdnRoutingID.Value = Request.QueryString("SalesTaxInvoiceID")
                        If Convert.ToInt64((Regex.Match(Request.QueryString("SalesTaxInvoiceID"), "\d+").Value)) Then
                            _InvoiceID = Me.hdnRoutingID.Value
                        Else
                            _TransactionID = Me.hdnRoutingID.Value 'if calling from other Forms

                        End If
                    End If

                    If _TransactionID <> Nothing And _InvoiceID = 0 Then
                        rst = Me.SalesTaxInvoiceBO.GetSalesTaxInvoiceData(_TransactionID)
                    Else
                        rst = Me.SalesTaxInvoiceBO.GetSalesTaxInvoiceData(_InvoiceID)
                    End If

                    If rst.IsSuccessful Then
                        If Not String.IsNullOrEmpty(Request.QueryString("SentTo")) Then
                            Me.hdnRoutingSentTo.Value = Request.QueryString("SentTo").ToString().Trim()
                        End If
                        Me.LoadStartupData()
                        Me.LoadSalesTaxInvoiceData(rst.ResultSet)
                        If Not Me.hdnRoutingSentTo.Value = User.Identity.Name Then
                            Me.SetControlsEnableStatus(False)
                            If User.Identity.Name = ViewState("Suplier_ID") Then
                                btnSubmit.Visible = False
                            End If
                        End If

                        If Not ViewState("isForwardOnly") = 1 Then
                            LoadSignatories()
                        End If

                        If User.Identity.Name <> Me.hdnRoutingSentTo.Value Then
                            btnSubmit.Visible = False
                            Me.SetControlsEnableStatus(False)
                            SetSignatoriesEnableStatus(False)
                        End If
                        Me.lblerror.Text = ""
                    Else
                        Me.lblerror.Text = rst.Message
                    End If
                End If

                If Request.QueryString("OperationMode") = "Auto" Then
                    If Not Me.ddlPreparedBy.Items.Count > 0 Then
                        If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), SalesTaxInvoiceFormID, "CanPrepare") Then
                            Me.ddlPreparedBy.Items.Clear()
                            ddlStatus.Visible = False
                            lblStatus.Visible = False
                            rfvtxtInvoiceDate.Enabled = False
                            rfvVendorInvoiceNo.Enabled = False
                            Me.txtTransactionDate.Text = Format(DateTime.Now, "dd/MM/yyyy")
                            Me.SetControlsEnableStatus(True)

                            Dim rstgetSupplier As Result = Me.SalesTaxInvoiceBO.Get_Supplier_UserID(Session("SupplierID"))
                            If rstgetSupplier.IsSuccessful Then
                                If rstgetSupplier.ResultSet.Tables(0).Rows.Count > 0 Then
                                    ViewState("SupplierUser_ID") = rstgetSupplier.ResultSet.Tables(0).Rows(0)("User_ID")
                                    Me.lblerror.Text = ""
                                Else
                                    Me.lblerror.Text = "Supplier User ID is not defined in Supplier profile."
                                    Exit Sub
                                End If
                            End If

                            Me.ddlPreparedBy.Items.Add(New System.Web.UI.WebControls.ListItem(User.Identity.Name, User.Identity.Name))
                            Me.txtPreparedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
                            Me.ddlPreparedBy.Enabled = True

                            Me.LoadStartupData()
                            Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = CreateAMRAttachmentDetailTable()
                            Me.LoadAMRAttachmentDetail(Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"))

                            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable") = CreateSalesTaxInvoiceSourceDetailTable()
                            Me.LoadSalesTaxInvoiceSourceDetail(Session(txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable"))

                            ' to avoid null error while saving if dont load items or other items
                            Dim _dtTemp As New DataTable
                            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") = _dtTemp
                            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail") = _dtTemp
                            If Session("POTransactionID") <> String.Empty Then
                                ViewState("POID") = Session("POTransactionID").ToString().Split(",")
                                ViewState("RNID") = Session("RNTransactionID")
                                Dim rst As Result
                                rst = SalesTaxInvoiceBO.GetPOGenerated(Session("POTransactionID"), Session("RNTransactionID"))
                                If rst.IsSuccessful Then
                                    If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                                        Dim dt As New DataTable
                                        dt = Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable")
                                        If Me.gvSalesTaxInvoiceSourceDetail.Rows(0).Visible = False Then
                                            dt.Rows.Clear()
                                        End If
                                        Dim sourceLength = DirectCast(ViewState("POID"), String()).Length
                                        If sourceLength > 1 Then
                                            For index = 1 To DirectCast(ViewState("POID"), String()).Length - 1
                                                Dim dr As DataRow = dt.NewRow()
                                                dr("Sales_Tax_Invoice_Source_Detail_ID") = ViewState("SalesTaxInvoiceSourceDetailID") + 1
                                                dr("Source_Ref_ID") = DirectCast(ViewState("POID"), String())(index)  ''''' Request.QueryString("POTransactionID")
                                                dr("Receipt_ID") = Session("RNTransactionID")
                                                dt.Rows.Add(dr)
                                            Next
                                        Else
                                            Dim dr As DataRow = dt.NewRow()
                                            dr("Sales_Tax_Invoice_Source_Detail_ID") = ViewState("SalesTaxInvoiceSourceDetailID") + 1
                                            dr("Source_Ref_ID") = ViewState("POID")(0)  ''''' Request.QueryString("POTransactionID")
                                            dr("Receipt_ID") = Session("RNTransactionID")
                                            dt.Rows.Add(dr)
                                        End If
                                        dt.AcceptChanges()

                                        ViewState("SalesTaxInvoiceSourceDetailID") = ViewState("SalesTaxInvoiceSourceDetailID") + 1
                                        Session(txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable") = dt

                                        Me.gvSalesTaxInvoiceSourceDetail.DataSource = dt
                                        Me.gvSalesTaxInvoiceSourceDetail.ShowFooter = False
                                        Me.gvSalesTaxInvoiceSourceDetail.DataBind()
                                    Else
                                        '  _objDataDetail.UpdateCancelReceiptLastApproval(Session("RNTransactionID").ToString(), User.Identity.Name)
                                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('Payment Advice is already generated. Please contact helpdesk and re-approve Receipt Note.');location.href = '../../default4.aspx';", True) 'Change by Owais'
                                        Exit Sub
                                    End If
                                End If
                            End If
                            ddlCustomer.SelectedValue = Session("SupplierID")
                            ddlCustomer_SelectedIndexChanged(ddlCustomer, e)
                            btnLoadItems_Click(btnSubmit, e)
                            btnSubmit_Click(btnSubmit, e)
                        End If
                    End If

                End If
            End If
        Catch ex As Exception
            lblerror.Text = ex.Message
            _objDataDetail.UpdateCancelReceiptLastApproval(Session("RNTransactionID").ToString(), User.Identity.Name)
        End Try
    End Sub
    Protected Sub gvSalesTaxInvoiceSourceDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)

        If e.CommandName.Equals("Add") Then

            Dim txtSourceRefID As TextBox = DirectCast(Me.gvSalesTaxInvoiceSourceDetail.FooterRow.FindControl("txtSourceRefIDAdd"), TextBox)
            Dim rfvSourceRefID As RequiredFieldValidator = DirectCast(Me.gvSalesTaxInvoiceSourceDetail.FooterRow.FindControl("rfvSourceRefIDAdd"), RequiredFieldValidator)
            rfvSourceRefID.Enabled = True

            Page.Validate("source")

            If Page.IsValid Then

                Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable")

                If Me.gvSalesTaxInvoiceSourceDetail.Rows(0).Visible = False Then
                    dt.Rows.Clear()
                End If

                Dim rst As Result = SalesTaxInvoiceBO.VerifySourceCustomer(txtSourceRefID.Text.Trim)
                Dim dr As DataRow = dt.NewRow()

                dr("Sales_Tax_Invoice_Source_Detail_ID") = ViewState("SalesTaxInvoiceSourceDetailID") + 1
                dr("Source_Ref_ID") = txtSourceRefID.Text.Trim

                dt.Rows.Add(dr)
                dt.AcceptChanges()

                ViewState("SalesTaxInvoiceSourceDetailID") = ViewState("SalesTaxInvoiceSourceDetailID") + 1
                Session(txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable") = dt

                Me.gvSalesTaxInvoiceSourceDetail.DataSource = dt
                Me.gvSalesTaxInvoiceSourceDetail.ShowFooter = False
                Me.gvSalesTaxInvoiceSourceDetail.DataBind()



            End If
        End If
    End Sub
    Protected Sub gvSalesTaxInvoiceSourceDetail_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs)

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable")

        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()

        Session(txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable") = dt
        Me.LoadSalesTaxInvoiceSourceDetail(dt)

    End Sub
    Protected Sub btnLoadItems_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLoadItems.Click

        Dim _dtTemp As New DataTable
        Dim _dtTempServies As New DataTable

        If Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") Is Nothing Then
            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") = _dtTemp
        Else
            _dtTemp = Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail")
        End If

        If Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail") Is Nothing Then
            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail") = _dtTempServies
        Else
            _dtTempServies = Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail")
        End If


        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable")
        Dim str, SourceRefID As String

        SourceRefID = "a"
        For r As Integer = 0 To dt.Rows.Count - 1
            str = dt.Rows(r)("Receipt_ID")
            SourceRefID = SourceRefID & "," & str
        Next

        Dim rst As Result = SalesTaxInvoiceBO.GetSourceItemDetailData(SourceRefID)

        If rst.IsSuccessful Then
            If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") = rst.ResultSet.Tables(0)

                Me.gvSalesTaxInvoiceItemDetail.Visible = True
                Me.gvSalesTaxInvoiceItemDetail.DataSource = rst.ResultSet.Tables(0)
                Me.gvSalesTaxInvoiceItemDetail.DataBind()

            End If
            If rst.ResultSet.Tables(1).Rows.Count > 0 Then
                Me.gvPaymentTermsDetail.Visible = True
                Me.gvPaymentTermsDetail.DataSource = rst.ResultSet.Tables(1)
                Me.gvPaymentTermsDetail.DataBind()
            End If

            If rst.ResultSet.Tables(2).Rows.Count > 0 Then
                txtOrderedFor.Text = rst.ResultSet.Tables(2).Rows(0)("Order_From_PR").ToString()
                hdnOrderedFor.Value = rst.ResultSet.Tables(2).Rows(0)("Order_From_PR_ID").ToString()
                txtCRC.Text = rst.ResultSet.Tables(2).Rows(0)("CRC_No").ToString()

                If Not IsDBNull(rst.ResultSet.Tables(2).Rows(0)("WHT_RATE")) Then
                    txtSTax_Wth_Holding_Tax.Text = String.Format("{0:F2}", Convert.ToDecimal(rst.ResultSet.Tables(2).Rows(0)("WHT_RATE"))) '   .ToString("###,###.#0")
                End If

                If Not IsDBNull(rst.ResultSet.Tables(2).Rows(0)("WHT_RATE")) Or Not String.IsNullOrEmpty(rst.ResultSet.Tables(2).Rows(0)("STax_Wth_Hold")) Then

                    txtWhtHoldingTax.Text = String.Format("{0:F2}", Convert.ToDecimal(rst.ResultSet.Tables(2).Rows(0)("STax_Wth_Hold"))) '.ToString("###,###.#0")

                End If
                If Not IsDBNull(rst.ResultSet.Tables(2).Rows(0)("Currency_ID")) Then
                    ddlCurrency.SelectedValue = rst.ResultSet.Tables(2).Rows(0)("Currency_ID").ToString()
                End If
            End If

            If rst.ResultSet.Tables(3).Rows.Count > 0 Then
                txtPOReceviedBy.Text = rst.ResultSet.Tables(3).Rows(0)("Receipt_By").ToString()
                hdnPOReceviedBy.Value = rst.ResultSet.Tables(3).Rows(0)("Receipt_By_ID").ToString()
                txtDeliveryDate.Text = Convert.ToDateTime(rst.ResultSet.Tables(3).Rows(0)("Receipt_Date").ToString()).ToString("dd/MM/yyyy")
            End If

            If rst.ResultSet.Tables(5).Rows.Count > 0 Then
                Dim CreditDays = rst.ResultSet.Tables(5).Rows(0)("CreditDays").ToString()
                txtPaymentDueDate.Text = Date.Now.AddDays(CreditDays).ToString("dd/MM/yyyy")
            End If
            If rst.ResultSet.Tables(0).Rows.Count > 0 Or rst.ResultSet.Tables(4).Rows.Count > 0 Then
                Dim ItemSumObjGrossValue, ItemSumObjtotSaleTax, ItemSumObjtotOtherTax, ItemSumObjtotValue, ServiceSumObjGrossValue, ServiceSumObjtotSaleTax, ServiceSumObjtotValue As Object
                ItemSumObjGrossValue = 0
                ItemSumObjtotOtherTax = 0
                ItemSumObjtotSaleTax = 0
                ItemSumObjtotValue = 0
                ServiceSumObjGrossValue = 0
                ServiceSumObjtotSaleTax = 0
                ServiceSumObjtotValue = 0
                If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                    ItemSumObjGrossValue = Convert.ToDecimal(rst.ResultSet.Tables(0).Compute("Sum(Total_Amount)", ""))
                    ItemSumObjtotOtherTax = Convert.ToDecimal(rst.ResultSet.Tables(0).Compute("Sum(additional_tax_amount)", ""))
                    ItemSumObjtotSaleTax = Convert.ToDecimal(rst.ResultSet.Tables(0).Rows(0)("GST_Amount"))
                    ItemSumObjtotValue = Convert.ToDecimal(rst.ResultSet.Tables(0).Compute("Sum(Total_Amount_Including_Tax)", ""))
                End If
                If rst.ResultSet.Tables(4).Rows.Count > 0 Then
                    ServiceSumObjGrossValue = rst.ResultSet.Tables(4).Compute("Sum(Total_Amount)", "")
                    ServiceSumObjtotSaleTax = rst.ResultSet.Tables(4).Compute("Sum(GST_Amount)", "")
                    ServiceSumObjtotValue = rst.ResultSet.Tables(4).Compute("Sum(Total_Amount_Including_Tax)", "")
                End If

                txtGrossValue.Text = String.Format("{0:N2}", Math.Round(Convert.ToDecimal(ItemSumObjGrossValue + ServiceSumObjGrossValue)))
                txtTotSaleTax.Text = String.Format("{0:N2}", Math.Round(ItemSumObjtotSaleTax))
                txtTaxIncAmount.Text = String.Format("{0:N2}", Math.Round(Convert.ToDecimal(ItemSumObjGrossValue + ItemSumObjtotSaleTax + ServiceSumObjGrossValue + ServiceSumObjtotSaleTax)))
                txtOtherTax.Text = String.Format("{0:N2}", Math.Round(Convert.ToDecimal(ItemSumObjtotOtherTax + ServiceSumObjtotSaleTax)))
                txtTotalAmount.Text = String.Format("{0:N2}", Math.Round(Convert.ToDecimal(ItemSumObjtotValue + ServiceSumObjtotValue))) '.ToString("###,###.###")

                If Me.txtTotalAmount.Text <> String.Empty And Me.txtWhtHoldingTax.Text <> String.Empty Then
                    txtWhtHoldingAmount.Text = String.Format("{0:N2}", Math.Round(Convert.ToDecimal((Convert.ToDecimal(txtTotalAmount.Text) * Convert.ToDecimal(txtWhtHoldingTax.Text)) / 100))) '.ToString("###,###.###")
                End If

                If txtSTax_Wth_Holding_Tax.Text <> String.Empty Then
                    txtSTax_Wth_Holding_Amonunt.Text = String.Format("{0:N2}", Math.Round(Convert.ToDecimal((Convert.ToDecimal(txtTotSaleTax.Text) * Convert.ToDecimal(txtSTax_Wth_Holding_Tax.Text)) / 100))) '.ToString("###,###.###")
                End If

                If txtWhtHoldingAmount.Text <> String.Empty Then
                    txtNetPayableValue.Text = String.Format("{0:N2}", Math.Round(Convert.ToDecimal(Convert.ToDecimal(txtTotalAmount.Text) - Convert.ToDecimal(txtWhtHoldingAmount.Text) - Convert.ToDecimal(txtSTax_Wth_Holding_Amonunt.Text)))) '.ToString("###,###.###")
                End If

            End If

            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
        End If

    End Sub
    Protected Sub BtnLoadService_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles BtnLoadService.Click
        '' must also Load include other item detail 

        Dim _dtTemp As New DataTable

        If Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail") Is Nothing Then
            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail") = _dtTemp
        Else
            _dtTemp = Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail")
        End If

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable")
        Dim str, SourceRefID As String

        SourceRefID = "a"

        For r As Integer = 0 To dt.Rows.Count - 1
            str = dt.Rows(r)("Source_Ref_ID")
            SourceRefID = SourceRefID & "," & str
        Next


        Dim rst As Result = SalesTaxInvoiceBO.GetSourceServiceDetailData(SourceRefID)

        If rst.IsSuccessful Then

            If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail") = rst.ResultSet.Tables(0)
                Me.gvSalesTaxInvoiceServicesDetail.Visible = True
                Me.gvSalesTaxInvoiceServicesDetail.DataSource = rst.ResultSet.Tables(0)
                Me.gvSalesTaxInvoiceServicesDetail.DataBind()
            Else
                lblerror.Text = "Refered Sales Order No. Does Not have Services!"
            End If
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
        End If
        'End If
    End Sub
    Private Sub sendMail(ByVal Transaction_ID As String, ByVal LastApproved As Boolean)
        Try
            Dim Prefix As String = Transaction_ID.Substring(0, 3)
            If (Prefix = "PSL") Then
                CompanyName = "Pakistan Services Limited"
            Else
                CompanyName = "Hashwani Hotels Limited"
            End If
            Dim dt As DataTable = Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail")
            Dim _emailDomain As String = AppUtility.GetEmailDomain
            Dim SupplierEmail, EmailTo, Subject As String
            Dim rst As Result = Me.SalesTaxInvoiceBO.Get_Employee_Email(Me.txtSendTo.Text.Trim)
            'Dim rstEmailInitiator As Result = Me.SalesTaxInvoiceBO.Get_Employee_Email(ViewState("POID"))
            Dim rstPRID_InitiatorEmail As Result = Me.SalesTaxInvoiceBO.GetPRIDByPOID(ViewState("POID")(0), Session("RNTransactionID"))
            If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                EmailTo = rst.ResultSet.Tables(0).Rows(0)("Email")
                Me.lblerror.Text = ""
            Else
                Me.lblerror.Text = "Employee email address is not defined in profile!"
                Exit Sub
            End If


            'If Request.QueryString("OperationMode") = "Auto" Then
            Dim rst2 As Result = Me.SalesTaxInvoiceBO.Get_Supplier_Email(Me.ddlCustomer.SelectedValue)

            If rst2.ResultSet.Tables(0).Rows.Count > 0 Then
                SupplierEmail = rst2.ResultSet.Tables(0).Rows(0)("Email")
                Me.lblerror.Text = ""
            Else
                Me.lblerror.Text = "Supplier email address is not defined in profile!"
                Exit Sub
            End If



            Dim MailBody(15) As String

            Dim EmailFormating As EmailFormating = New EmailFormating

            Subject = Prefix & "-P2P-Payment Advice ID:" & Transaction_ID
            MailBody(0) = IIf(Request.QueryString("OperationMode") = "Auto", "Respected Supplier", "Respected User")
            MailBody(1) = IIf(LastApproved, ClosedActionTxt, ApprovalActionTxt) ''Changes by Owais
            MailBody(2) = "Payment Advice ID: "
            MailBody(3) = Transaction_ID
            MailBody(4) = "PO No.: "
            MailBody(5) = ViewState("POID")(1)
            MailBody(6) = "RN No.: "
            MailBody(7) = Session("RNTransactionID").ToString().Trim()
            MailBody(8) = "Item: "
            MailBody(9) = "Please click following link to view details of your Receipt Note:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + " > " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "</a>"
            MailBody(10) = "Total Price (PKR): "
            MailBody(11) = Math.Round(Convert.ToDecimal(txtNetPayableValue.Text)).ToString("###,##0.##")
            MailBody(12) = "Supplier: "
            MailBody(13) = ddlCustomer.SelectedItem.Text
            MailBody(14) = CompanyName

            If Request.QueryString("OperationMode") = "Edit" And LastApproved = False Then
                EmailFormating.SendEmail(EmailTo, Subject, MailBody, 4, String.Empty, Transaction_ID.ToString())
                SalesTaxInvoiceBO.InsertEmailLogs(SalesTaxInvoiceFormID, Transaction_ID, AppUtility.GetEmployeeID, SupplierEmail, "E", "E")
            ElseIf Request.QueryString("OperationMode") = "Auto" Then
                EmailFormating.SendEmail(SupplierEmail, Subject, MailBody, 4, rstPRID_InitiatorEmail.ResultSet.Tables(1).Rows(0)("Email").ToString(), Transaction_ID.ToString())
                SalesTaxInvoiceBO.InsertEmailLogs(SalesTaxInvoiceFormID, Transaction_ID, AppUtility.GetEmployeeID, SupplierEmail, "S", "E")
            End If
            'ElseIf Request.QueryString("OperationMode") = "Edit" Then
            '    Dim rst2 As Result = Me.SalesTaxInvoiceBO.Get_Supplier_Email(Me.ddlCustomer.SelectedValue)
            '    If rst2.ResultSet.Tables(0).Rows.Count > 0 Then
            '        If chkApproved1.Checked = True And chkApproved1.Enabled = True Then
            '            Dim EmailFormating As EmailFormating = New EmailFormating

            '            Subject = "UBL Procure-To-Pay " & Transaction_ID
            '            Dim MailBody(15) As String
            '            MailBody(0) = "Respected User"
            '            MailBody(1) = "Payment Advice against your PR has been accepted successfully. Details are as follows:"
            '            MailBody(2) = "Payment Advice No.: "
            '            MailBody(3) = Transaction_ID
            '            MailBody(4) = "PO No.: "
            '            MailBody(5) = ViewState("POID")
            '            MailBody(6) = "PR No.: "
            '            MailBody(7) = rstPRID_InitiatorEmail.ResultSet.Tables(0).Rows(0)(0).ToString()
            '            MailBody(8) = "Item: "
            '            MailBody(9) = dt.Rows(0)("Item_Name")
            '            MailBody(10) = "Total Price (PKR): "
            '            MailBody(11) = Math.Round(Convert.ToDecimal(txtNetPayableValue.Text)).ToString("###,##0.##")
            '            MailBody(12) = "Supplier: "
            '            MailBody(13) = ddlCustomer.SelectedItem.Text
            '            MailBody(14) = "Please click following link to view details of Payment Advice: " + "<br>" +
            '                            System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "<br>"
            '            EmailFormating.SendEmail(rstPRID_InitiatorEmail.ResultSet.Tables(1).Rows(0)(0).ToString(), Subject, MailBody, 4)
            '            SalesTaxInvoiceBO.InsertEmailLogs(SalesTaxInvoiceFormID, Transaction_ID, AppUtility.GetEmployeeID, EmailTo, "E", "E")



            '            Subject = "UBL Procure-To-Pay " & Transaction_ID
            '            MailBody(0) = "Respected User"
            '            MailBody(1) = "A Payment Advice is pending in your bucket for necessary payment. Details are as follows:"
            '            MailBody(2) = "Payment Advice No.: "
            '            MailBody(3) = Transaction_ID
            '            MailBody(4) = "PO No.: "
            '            MailBody(5) = ViewState("POID")
            '            MailBody(6) = "PR No.: "
            '            MailBody(7) = rstPRID_InitiatorEmail.ResultSet.Tables(0).Rows(0)(0).ToString()
            '            MailBody(8) = "Item: "
            '            MailBody(9) = dt.Rows(0)("Item_Name")
            '            MailBody(10) = "Total Price (PKR): "
            '            MailBody(11) = Math.Round(Convert.ToDecimal(txtNetPayableValue.Text)).ToString("###,##0.##")
            '            MailBody(12) = "Supplier: "
            '            MailBody(13) = ddlCustomer.SelectedItem.Text
            '            MailBody(14) = "Please click following link to view details of Payment Advice: " + "<br>" +
            '                            System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "<br>"
            '            EmailFormating.SendEmail(EmailTo, Subject, MailBody, 4)
            '            SalesTaxInvoiceBO.InsertEmailLogs(SalesTaxInvoiceFormID, Transaction_ID, AppUtility.GetEmployeeID, EmailTo, "E", "E")

            '            ' Email to Supplier
            '            SupplierEmail = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
            '            'Subject = System.Configuration.ConfigurationManager.AppSettings("BuyerCompanyNameShort") + " Invoice No. " & Transaction_ID & " Accepted!"
            '            'Subject = "Email from UBL Procure-to-Pay for Invoice # " & Transaction_ID & " Accepted! "
            '            Subject = "UBL Procure-To-Pay " & Transaction_ID
            '            MailBody(0) = "Respected Supplier"
            '            MailBody(1) = "Payment Advice on UBL P2P Portal has been accepted and processed for payment. Details are as follows:"
            '            MailBody(2) = "Payment Advice No.: "
            '            MailBody(3) = Transaction_ID
            '            MailBody(4) = "PO No.: "
            '            MailBody(5) = ViewState("POID")
            '            MailBody(6) = "PR No.: "
            '            MailBody(7) = rstPRID_InitiatorEmail.ResultSet.Tables(0).Rows(0)(0).ToString()
            '            MailBody(8) = "Item: "
            '            MailBody(9) = dt.Rows(0)("Item_Name")
            '            MailBody(10) = "Total Price (PKR): "
            '            MailBody(11) = Math.Round(Convert.ToDecimal(txtNetPayableValue.Text)).ToString("###,##0.##")
            '            MailBody(12) = "Supplier: "
            '            MailBody(13) = ddlCustomer.SelectedItem.Text
            '            MailBody(14) = ""
            '            EmailFormating.SendEmail(SupplierEmail, Subject, MailBody, 4)
            '            SalesTaxInvoiceBO.InsertEmailLogs(SalesTaxInvoiceFormID, Transaction_ID, AppUtility.GetEmployeeID, rst2.ResultSet.Tables(0).Rows(0)(0).ToString(), "E", "S")

            '        ElseIf chkApproved2.Checked = True And chkApproved2.Enabled = True Then
            '            Dim PreparedEmail As String = ""
            '            Dim rst3 As Result = Me.SalesTaxInvoiceBO.Get_Employee_Email(Me.ddlApproved1By.SelectedValue)
            '            If rst3.ResultSet.Tables(0).Rows.Count > 0 Then
            '                PreparedEmail = rst3.ResultSet.Tables(0).Rows(0)("Email")
            '                Me.lblerror.Text = ""
            '            Else
            '                Me.lblerror.Text = "Employee email address is not defined in profile!"
            '                Exit Sub
            '            End If

            '            ' Email To Purchase Order Initator and cc to order for
            '            'Subject = "Invoice No. " & Transaction_ID & " Paid!"
            '            'Subject = "Email from UBL Procure-to-Pay for Invoice # " & Transaction_ID & " Paid! "
            '            Subject = "UBL Procure-To-Pay " & Transaction_ID
            '            Dim MailBody(15) As String
            '            MailBody(0) = "Respected User"
            '            MailBody(1) = "Payment against your PR has been processed successfully. Details are as follows: "
            '            MailBody(2) = "Payment Advice No.: "
            '            MailBody(3) = Transaction_ID
            '            MailBody(4) = "PO No.: "
            '            MailBody(5) = ViewState("POID")
            '            MailBody(6) = "PR No.: "
            '            MailBody(7) = rstPRID_InitiatorEmail.ResultSet.Tables(0).Rows(0)(0).ToString()
            '            MailBody(8) = "Item: "
            '            MailBody(9) = dt.Rows(0)("Item_Name")
            '            MailBody(10) = "Total Price (PKR): "
            '            MailBody(11) = Math.Round(Convert.ToDecimal(txtNetPayableValue.Text)).ToString("###,##0.##")
            '            MailBody(12) = "Supplier: "
            '            MailBody(13) = ddlCustomer.SelectedItem.Text
            '            MailBody(14) = "Please click following link to view details of Payment Advice: " + "<br>" +
            '                            System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "<br>"
            '            Dim EmailFormating As EmailFormating = New EmailFormating
            '            EmailFormating.SendEmail(PreparedEmail, Subject, MailBody, 4, rstPRID_InitiatorEmail.ResultSet.Tables(2).Rows(0)(0).ToString())
            '            SalesTaxInvoiceBO.InsertEmailLogs(SalesTaxInvoiceFormID, Transaction_ID, AppUtility.GetEmployeeID, EmailTo, "E", "E")

            '            ' Email To Supplier
            '            SupplierEmail = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
            '            'Subject = "UBL Procure-To-Pay Invoice No. " & Transaction_ID & " Paid!"
            '            'Subject = System.Configuration.ConfigurationManager.AppSettings("BuyerCompanyNameShort") + " Invoice No. " & Transaction_ID & " Paid!"
            '            Subject = "UBL Procure-To-Pay " & Transaction_ID
            '            MailBody(0) = "Respected Supplier"
            '            MailBody(1) = "Payment Advice on UBL P2P Portal has been paid. Details are as follows:"
            '            MailBody(2) = "Payment Advice No.: "
            '            MailBody(3) = Transaction_ID
            '            MailBody(4) = "PO No.: "
            '            MailBody(5) = ViewState("POID")
            '            MailBody(6) = "PR No.: "
            '            MailBody(7) = rstPRID_InitiatorEmail.ResultSet.Tables(0).Rows(0)(0).ToString()
            '            MailBody(8) = "Item: "
            '            MailBody(9) = dt.Rows(0)("Item_Name")
            '            MailBody(10) = "Total Price (PKR): "
            '            MailBody(11) = Math.Round(Convert.ToDecimal(txtNetPayableValue.Text)).ToString("###,##0.##")
            '            MailBody(12) = "Supplier: "
            '            MailBody(13) = ddlCustomer.SelectedItem.Text
            '            MailBody(14) = ""
            '            EmailFormating.SendEmail(SupplierEmail, Subject, MailBody, 4)
            '            SalesTaxInvoiceBO.InsertEmailLogs(SalesTaxInvoiceFormID, Transaction_ID, AppUtility.GetEmployeeID, rst2.ResultSet.Tables(0).Rows(0)(0).ToString(), "E", "S")
            '        End If
            '    End If
            'End If
            'Dim _Mail As New MailMessage(User.Identity.Name & "@" & _emailDomain, EmailTo)
        Catch ex As Exception
            'Me.lblerror.Text = ex.ToString
            Me.lblerror.Text = "SMTP problem , email is not sent!"
        End Try

    End Sub
    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        Dim rst As Result
        Try
            If txtSendTo.Text = String.Empty And txtSendTo.Visible = False Then
                Dim txtSourceRefID As LinkButton = DirectCast(Me.gvSalesTaxInvoiceSourceDetail.Rows(0).FindControl("lbtnSourceRef"), LinkButton)
                Dim rst1 As Result = SalesTaxInvoiceBO.GetPOPreparedBy(txtSourceRefID.Text)
                txtSendTo.Text = rst1.ResultSet.Tables(0).Rows(0)(0).ToString()
            ElseIf dvCpeExtender3.Visible = False Then
                lblerror.Text = "Please enter PO ID!"
                Exit Sub
            End If
            If Request.QueryString("OperationMode") = "Edit" Then
                If Session("UserType") = "E" Then

                End If
            End If

            If txtSendTo.Visible = True Then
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
            End If


            If Request.QueryString("OperationMode") = "Auto" Then
                Me.SetMasterValidatorsEnableStatus(True)
                Page.Validate("MasterSave")
                ''Page.Validate()
                If Page.IsValid = True Then
                    Dim rst3 As Result
                    rst3 = SalesTaxInvoiceBO.GetPOGenerated(Session("POTransactionID"), Session("RNTransactionID"))
                    If rst3.IsSuccessful Then
                        If rst3.ResultSet.Tables(0).Rows.Count = 0 Then
                            PopulateBusinessObject(Me.SalesTaxInvoiceBO)

                            Dim rstApprovalUser As Result = SalesTaxInvoiceBO.GetApprovalSequence(SalesTaxInvoiceFormID, lblPropertyID.Text, 1)

                            rst = Me.SalesTaxInvoiceBO.InsertRecord(User.Identity.Name, 1, SalesTaxInvoiceFormID, rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_ID"), Me.txtSendingReason.Text, "E", 1, Session(txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable"), Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail"), Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail"), Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"), Convert.ToInt32(ddlCustomer.SelectedValue))

                            Dim rst2 As Result = SalesTaxInvoiceBO.GetTransactionID(rst.Identity, "PA")
                            If rst.IsSuccessful Then
                                Dim strTransactionID As String
                                If rst2.IsSuccessful = True Then
                                    Dim rst4 As Result = Me.SalesTaxInvoiceBO.Get_SALES_TAX_INVOICE_ATTACHMENT_ID(rst.Identity)
                                    If rst4.ResultSet.Tables(0).Rows.Count > 0 Then
                                        strTransactionID = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
                                        Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                                        Dim line As String = ViewState("str")
                                        Dim arr As New List(Of String)

                                        Dim i As Integer = 0
                                        For Each ExistingFileName In line.Split(",")
                                            If ExistingFileName <> "" Then
                                                Dim FourthparamFileName As String = ExistingFileName.Split("-")(3).Trim()
                                                Dim attachmentdetailid As String = ExistingFileName.Split("-")(2).Trim()
                                                Dim NewfileName As String = String.Concat(companyid, "-", strTransactionID & "-" & rst4.ResultSet.Tables(0).Rows(i)(0) & "-" & FourthparamFileName)

                                                Dim TheFile As New FileInfo((Server.MapPath("~/Invoicing/SalesTaxInvoiceAttachment") & "\") + ExistingFileName)
                                                If TheFile.Exists Then
                                                    File.Move((Server.MapPath("~/Invoicing/SalesTaxInvoiceAttachment") & "\") + ExistingFileName, (Server.MapPath("~/Invoicing/SalesTaxInvoiceAttachment") & "\") + NewfileName)
                                                End If
                                                i = i + 1
                                            End If
                                        Next
                                    End If
                                    'Loop
                                End If

                                sendMail(rst2.ResultSet.Tables(0).Rows(0)(0).ToString(), False)
                                Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable") = Nothing
                                Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") = Nothing
                                Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail") = Nothing
                                Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = Nothing
                                ScriptManager.RegisterClientScriptBlock(Me.Page, Me.GetType, "click1", "alert('The Payment Advice ID: " + rst2.ResultSet.Tables(0).Rows(0)(0).ToString() + " has been saved successfully and sent to " + rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_Name").ToString().Trim() + ".'); window.location.href='../../default4.aspx'", True)

                            Else
                                Me.lblerror.Visible = True
                                Me.lblerror.Text = rst.Message
                                Return
                            End If
                        Else
                            lblerror.Text = "Payment Advice is already generated!"
                            Exit Sub
                        End If
                    End If
                End If
            End If

            If Request.QueryString("OperationMode") = "Add" Then
                Me.SetMasterValidatorsEnableStatus(True)
                Page.Validate("MasterSave")
                ''Page.Validate()

                If Page.IsValid = True Then
                    Dim rst3 As Result
                    rst3 = SalesTaxInvoiceBO.GetPOGenerated(Session("POTransactionID"), Session("RNTransactionID"))
                    If rst3.IsSuccessful Then
                        If rst3.ResultSet.Tables(0).Rows.Count = 0 Then
                            PopulateBusinessObject(Me.SalesTaxInvoiceBO)

                            Dim rst2 As Result = SalesTaxInvoiceBO.GetTransactionID(rst.Identity, "STI")
                            If rst.IsSuccessful Then
                                Dim strTransactionID As String
                                If rst2.IsSuccessful = True Then

                                    Dim rst4 As Result = Me.SalesTaxInvoiceBO.Get_SALES_TAX_INVOICE_ATTACHMENT_ID(rst.Identity)
                                    If rst4.ResultSet.Tables(0).Rows.Count > 0 Then
                                        strTransactionID = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
                                        Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                                        Dim line As String = ViewState("str")
                                        Dim arr As New List(Of String)
                                        Dim i As Integer = 0
                                        For Each ExistingFileName In line.Split(",")
                                            If ExistingFileName <> "" Then
                                                Dim FourthparamFileName As String = ExistingFileName.Split("-")(3).Trim()
                                                Dim attachmentdetailid As String = ExistingFileName.Split("-")(2).Trim()
                                                Dim NewfileName As String = String.Concat(companyid, "-", strTransactionID & "-" & rst4.ResultSet.Tables(0).Rows(i)(0) & "-" & FourthparamFileName)
                                                Dim TheFile As New FileInfo((Server.MapPath("~/Invoicing/SalesTaxInvoiceAttachment") & "\") + ExistingFileName)
                                                If TheFile.Exists Then
                                                    File.Move((Server.MapPath("~/Invoicing/SalesTaxInvoiceAttachment") & "\") + ExistingFileName, (Server.MapPath("~/Invoicing/SalesTaxInvoiceAttachment") & "\") + NewfileName)
                                                End If
                                                i = i + 1
                                            End If
                                        Next
                                    End If
                                    'Loop
                                End If


                                sendMail(rst2.ResultSet.Tables(0).Rows(0)(0).ToString(), False)
                                Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable") = Nothing
                                Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") = Nothing
                                Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail") = Nothing
                                Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = Nothing
                                Response.Redirect("../../Default4.aspx")

                            Else
                                Me.lblerror.Visible = True
                                Me.lblerror.Text = rst.Message
                                Return
                            End If
                        Else
                            lblerror.Text = "Payment Advice is already generated!"
                            Exit Sub
                        End If
                    End If
                End If
            End If

            If Request.QueryString("OperationMode") = "Edit" Then

                If ViewState("isForwardOnly") = 1 Then
                    If _InvoiceID = 0 Then
                        Response.Write("<Script Language=JavaScript>alert('Couldn't find Payment Advice ID in Query String!')</Script>")
                        Exit Sub
                    End If

                    If CType(txtGrossValue.Text.Trim, Double) >= CType(txtPOTotalAmount.Text.Trim, Double) Then
                        lblerror.Text = "Payment Advice amount is not greater than Total PO Amount."
                        Return
                    End If

                    rst = Me.SalesTaxInvoiceBO.InsertForwardRecord(User.Identity.Name, _InvoiceID, SalesTaxInvoiceFormID, Me.txtSendTo.Text.Trim, Me.txtSendingReason.Text)

                    If rst.IsSuccessful Then
                        sendMail(txtTransactionID.Text, False)
                        Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable") = Nothing
                        Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") = Nothing
                        Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail") = Nothing

                        Web.UI.ScriptManager.RegisterStartupScript(Me.UpdatePanel34, Me.GetType(), "click", "alert('The record has been saved successfully and the Payment Advice sent to " + txtSendTo.Text + "! ')", True)
                        Response.Redirect("~/Default4.aspx")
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
                    Dim Sequence = ApprovalSequence_1.Text + 1
                    Dim message As String = String.Empty
                    Dim IsLastApproval As Boolean = False
                    Dim InvoiceDate As String = String.Empty

                    If txtInVoiceDate.Text.Trim <> String.Empty Then
                        InvoiceDate = GetMDYDate(txtInVoiceDate.Text.Trim)
                    End If

                    Dim IsLastApprovalCheck As Result = SalesTaxInvoiceBO.GetApprovalSequence(SalesTaxInvoiceFormID, lblPropertyID.Text, ApprovalSequence_1.Text)
                    If IsLastApprovalCheck.ResultSet.Tables(0).Rows.Count = 0 Then
                        IsLastApproval = False
                    Else
                        IsLastApproval = IsLastApprovalCheck.ResultSet.Tables(0).Rows(0)("Is_Last_Approval")
                    End If

                    If IsLastApproval = True Then
                        Sequence = Sequence - 1
                    End If

                    Dim rstApprovalUser As Result = SalesTaxInvoiceBO.GetApprovalSequence(SalesTaxInvoiceFormID, lblPropertyID.Text, Sequence)
                    Me.txtSendTo.Text = rstApprovalUser.ResultSet.Tables(0).Rows(0)("User_ID")
                    If rstApprovalUser.IsSuccessful And rstApprovalUser.ResultSet.Tables(0).Rows.Count > 0 Then
                        If rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_ID") = AppUtility.GetEmployeeID And rstApprovalUser.ResultSet.Tables(0).Rows(0)("Is_Last_Approval") = True Then
                            IsLastApproval = rstApprovalUser.ResultSet.Tables(0).Rows(0)("Is_Last_Approval")
                            message = "alert('The Payment Advice ID: " + txtTransactionID.Text.Trim() + " has been saved and closed successfully.');"
                        Else
                            'message = "alert('The Payment Advice ID: " + txtTransactionID.Text.Trim() + " has been saved successfully and sent to " + rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_Name") + " for Approval.');"
                            message = "alert('The Payment Advice ID: " + txtTransactionID.Text.Trim() + " has been saved successfully and sent to " + rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_Name") + " - " + rstApprovalUser.ResultSet.Tables(0).Rows(0)("Designation") + ".');"
                        End If
                    End If

                    PopulateBusinessObject(Me.SalesTaxInvoiceBO)
                    rst = Me.SalesTaxInvoiceBO.UpdateRecord(User.Identity.Name, Sequence, SalesTaxInvoiceFormID, rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_ID"), Me.txtSendingReason.Text, rstApprovalUser.ResultSet.Tables(0).Rows(0)("User_Type"), Sequence, IsLastApproval, Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail"), Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"), Convert.ToInt32(ViewState("PreparedByEmpID")), InvoiceDate)
                    If rst.IsSuccessful Then
                        sendMail(txtTransactionID.Text, IsLastApproval)
                        Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceSourceDetailTable") = Nothing
                        Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") = Nothing
                        Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail") = Nothing
                        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = Nothing

                        If IsLastApproval = True Then
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", message + "window.location.href='../../default4.aspx'", True)
                        Else
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", message + "window.location.href='../../default4.aspx'", True)
                        End If
                    Else
                        Me.lblerror.Visible = True
                        Me.lblerror.Text = rst.Message
                        Return
                    End If
                End If
            End If

        Catch ex As Exception
            Me.lblerror.Text = ex.Message.ToString
        End Try
    End Sub
    Protected Sub btnCalculateTotalSaleAmount_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCalculateTotalSaleAmount.Click
        Dim dtItemdetail As DataTable = Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail")
        Dim SalesTaxAmount, SalesTaxWth, IncTaxWth, SalesTaxTotalAmount, TotalAmtIncTax As Double
        If gvSalesTaxInvoiceItemDetail.Rows.Count > 0 Then
            For Each row As GridViewRow In gvSalesTaxInvoiceItemDetail.Rows
                Dim SalesTaxpercent As DropDownList = CType(row.FindControl("ddlgsttax"), DropDownList)
                Dim UnitPrice As Label = CType(row.FindControl("lblUnitAmountEdit"), Label)
                Dim Qty As Label = CType(row.FindControl("lblQuantityEdit"), Label)
                SalesTaxAmount = ((UnitPrice.Text * Qty.Text) * (IIf(SalesTaxpercent.SelectedValue = String.Empty, 0, SalesTaxpercent.SelectedValue) / 100))
                dtItemdetail.Rows(row.RowIndex)("GstTax") = IIf(SalesTaxpercent.SelectedValue = String.Empty, 0, SalesTaxpercent.SelectedValue)
                dtItemdetail.Rows(row.RowIndex)("GST_Amount") = String.Format("{0:F2}", Convert.ToDecimal(SalesTaxAmount).ToString("###,##0.#0"))
                dtItemdetail.Rows(row.RowIndex)("Total_Amount_Including_Tax") = ((UnitPrice.Text * Qty.Text) + SalesTaxAmount)
            Next

            SalesTaxTotalAmount = dtItemdetail.Compute("SUM(GST_Amount)", "")
            TotalAmtIncTax = dtItemdetail.Compute("SUM(Total_Amount_Including_Tax)", "")
            txtTaxIncAmount.Text = String.Format("{0:F2}", Convert.ToDecimal(TotalAmtIncTax).ToString("###,##0.#0"))
            txtTotSaleTax.Text = String.Format("{0:F2}", Convert.ToDecimal(SalesTaxTotalAmount).ToString("###,##0.#0"))
            SalesTaxWth = (SalesTaxTotalAmount * IIf(txtSTax_Wth_Holding_Tax.Text = String.Empty, 0, txtSTax_Wth_Holding_Tax.Text) / 100)
            txtSTax_Wth_Holding_Amonunt.Text = String.Format("{0:F2}", Convert.ToDecimal(SalesTaxWth).ToString("###,##0.#0"))
            IncTaxWth = (TotalAmtIncTax * IIf(txtWhtHoldingTax.Text = String.Empty, 0, txtWhtHoldingTax.Text) / 100)
            txtWhtHoldingAmount.Text = String.Format("{0:F2}", Convert.ToDecimal(IncTaxWth).ToString("###,##0.#0"))
            txtNetPayableValue.Text = String.Format("{0:F2}", Convert.ToDecimal(TotalAmtIncTax - SalesTaxWth - IncTaxWth).ToString("###,##0.#0"))
            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") = dtItemdetail
            dtItemdetail.AcceptChanges()
            gvSalesTaxInvoiceItemDetail.DataSource = dtItemdetail
            gvSalesTaxInvoiceItemDetail.DataBind()
        End If
    End Sub
    Private Function CalculateItemSaleAmount() As Double
        Dim dr As GridViewRow

        Dim txtDescriptionEdit, txtItemQuantityEdit, txtUnitAmountEdit, txtGSTPercentageEdit, txtAdditionalTaxPercentageEdit As Label

        Dim unitamount, totalamount, gstpercentage, gstamount, additionaltaxpercentage, additionaltaxamount, totalamountincludingtax, gridTotal As Double

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Dim dtSaleItems As DataTable = Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail")
        'Dim dtSaleService As DataTable = Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail")

        If Not dtSaleItems Is Nothing Then
            For Each dr In Me.gvSalesTaxInvoiceItemDetail.Rows



                txtDescriptionEdit = DirectCast(dr.FindControl("lblDescriptionEdit"), Label)
                txtItemQuantityEdit = DirectCast(dr.FindControl("lblQuantityEdit"), Label)
                txtUnitAmountEdit = DirectCast(dr.FindControl("lblUnitAmountEdit"), Label)
                txtGSTPercentageEdit = DirectCast(dr.FindControl("lblGSTPercentageEdit"), Label)
                txtAdditionalTaxPercentageEdit = DirectCast(dr.FindControl("lbladditionaltaxpercentageedit"), Label)

                If Double.TryParse(txtUnitAmountEdit.Text.Trim(), unitamount) = False Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Unit Amount at S. No." & dr.Cells(0).Text & "  is invalid!"
                    Exit Function
                End If

                If Double.TryParse(txtGSTPercentageEdit.Text.Trim(), gstpercentage) = False Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "GST Percentage at S. No." & dr.Cells(0).Text & "  is invalid!"
                    Exit Function
                End If

                ''comment Zubaid 
                If Double.TryParse(txtAdditionalTaxPercentageEdit.Text.Trim(), additionaltaxpercentage) = False Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Additonal tax Percentage at S. No." & dr.Cells(0).Text & "  is invalid!"
                    Exit Function
                End If

                ''totalamount = (CType(txtItemQuantityEdit.Text.Trim, Double) * CType(txtUnitAmountEdit.Text.Trim, Double))   'first qty * unit sale amount
                totalamount = (CType(txtItemQuantityEdit.Text.Trim, Double) * CType(txtUnitAmountEdit.Text.Trim, Double))
                gstamount = totalamount * gstpercentage / 100
                '' comment 
                additionaltaxamount = totalamount * additionaltaxpercentage / 100
                totalamountincludingtax = totalamount + gstamount + additionaltaxamount

                gridTotal = gridTotal + totalamountincludingtax

                Dim dr2() As DataRow
                ''Dim SerialNo As String = dr.Cells(3).Text.Trim()
                dr2 = dtSaleItems.Select("SNO='" + dr.Cells(1).Text.Trim() + "'")

                If dr2.Length > 0 Then
                    dr2(0)("Unit_Amount") = unitamount
                    dr2(0)("Total_Amount") = totalamount
                    dr2(0)("GST_Percentage") = gstpercentage
                    dr2(0)("Additional_Tax_Percentage") = additionaltaxpercentage
                    ''

                    dr2(0)("GST_Amount") = gstamount
                    ''Comment 
                    dr2(0)("Additional_Tax_Amount") = additionaltaxamount
                    dr2(0)("Total_Amount_Including_Tax") = totalamountincludingtax
                End If

            Next

            dtSaleItems.AcceptChanges()

            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") = dtSaleItems
            Me.gvSalesTaxInvoiceItemDetail.DataSource = dtSaleItems
            Me.gvSalesTaxInvoiceItemDetail.DataBind()

            If Me.gvSalesTaxInvoiceItemDetail.Rows.Count > 0 Then

                Me.txtTotalAmount.Text = String.Format("{0:C}", gridTotal).Substring(1)
            End If
        End If
        Return gridTotal

    End Function
    Private Function CalculateServiceSaleAmount() As Double
        Dim dr As GridViewRow

        'Dim txtItem, txtDescriptionEdit, txtItemQuantityEdit, txtUnitAmountEdit, txtGSTPercentageEdit, txtAdditionalTaxPercentageEdit As TextBox
        Dim txtDescriptionEdit, txtItemQuantityEdit, txtUnitAmountEdit, txtGSTPercentageEdit, txtOneTimeCharges As Label
        Dim txtAdditionalTaxPercentageEdit As TextBox



        Dim unitamount, totalamount, gstpercentage, gstamount, totalamountincludingtax, gridTotal, OneTimeCharges As Double

        ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
        Dim dtSaleService As DataTable = Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail")

        If Not dtSaleService Is Nothing Then
            For Each dr In Me.gvSalesTaxInvoiceServicesDetail.Rows


                txtDescriptionEdit = DirectCast(dr.FindControl("lblDescriptionEdit"), Label)
                txtItemQuantityEdit = DirectCast(dr.FindControl("lblQuantityEdit"), Label)
                txtUnitAmountEdit = DirectCast(dr.FindControl("lblUnitAmountEdit"), Label)
                txtGSTPercentageEdit = DirectCast(dr.FindControl("lblGSTPercentageEdit"), Label)
                txtOneTimeCharges = DirectCast(dr.FindControl("lblOneTimeChargesEdit"), Label)
                txtAdditionalTaxPercentageEdit = DirectCast(dr.FindControl("txtAdditionalTaxPercentageEdit"), TextBox)

                If Double.TryParse(txtUnitAmountEdit.Text.Trim(), unitamount) = False Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Unit Amount at S. No." & dr.Cells(0).Text & "  is invalid!"
                    Exit Function
                End If

                If Double.TryParse(txtOneTimeCharges.Text.Trim(), OneTimeCharges) = False Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "One Time Charges at S. No." & dr.Cells(0).Text & "  is invalid!"
                    Exit Function
                End If

                If Double.TryParse(txtGSTPercentageEdit.Text.Trim(), gstpercentage) = False Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "GST Percentage at S. No." & dr.Cells(0).Text & "  is invalid!"
                    Exit Function
                End If



                totalamount = (CType(txtItemQuantityEdit.Text.Trim, Double) * CType(txtUnitAmountEdit.Text.Trim, Double))
                gstamount = totalamount * gstpercentage / 100

                totalamountincludingtax = totalamount + gstamount '' Zuabid + additionaltaxamount


                gridTotal = gridTotal + totalamountincludingtax

                Dim dr2() As DataRow

                dr2 = dtSaleService.Select("SNO='" + dr.Cells(1).Text.Trim() + "'")

                If dr2.Length > 0 Then
                    dr2(0)("Unit_Price") = unitamount
                    dr2(0)("Total_Amount") = totalamount
                    dr2(0)("Tax_Rate") = gstpercentage
                    dr2(0)("Additional_Tax_Percentage") = 0
                    '' Comment additionaltaxpercentage()
                    dr2(0)("One_Time_Charges") = OneTimeCharges
                    dr2(0)("GST_Amount") = gstamount
                    '' Comment dr2(0)("Additional_Tax_Amount") = additionaltaxamount
                    dr2(0)("Total_Amount_Including_Tax") = totalamountincludingtax
                End If

            Next

            dtSaleService.AcceptChanges()

            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail") = dtSaleService
            Me.gvSalesTaxInvoiceServicesDetail.DataSource = dtSaleService
            Me.gvSalesTaxInvoiceServicesDetail.DataBind()

            If Me.gvSalesTaxInvoiceServicesDetail.Rows.Count > 0 Then

                Me.txtTotalAmount.Text = String.Format("{0:C}", gridTotal).Substring(1)
            End If
        End If
        Return gridTotal

    End Function
    Protected Sub lbtnSourceRef_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lbtnSourceRef As LinkButton = CType(sender, LinkButton)
        Session("RoutingPOTransationID") = lbtnSourceRef.Text.Trim()
        Dim rnd As New Random()
        Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel8, Me.GetType(), rnd.Next(), "window.open('/Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&POTransactionID=" + Session("RoutingPOTransationID").ToString() + "')", True)
    End Sub
    Protected Sub btnDeleteSalesTaxInvoiceItemDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDeleteSalesTaxInvoiceItemDetail.Click
        Dim dt As DataTable = Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail")

        For Each row As GridViewRow In Me.gvSalesTaxInvoiceItemDetail.Rows
            Dim chkDelete As CheckBox = CType(row.FindControl("chkDeleteSalesTaxInvoiceItemDetail"), CheckBox)

            If chkDelete.Checked = True Then
                dt.Rows(row.RowIndex).Delete()
            End If
        Next

        dt.AcceptChanges()
        Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") = dt
        Me.gvSalesTaxInvoiceItemDetail.Visible = True
        Me.gvSalesTaxInvoiceItemDetail.DataSource = dt
        Me.gvSalesTaxInvoiceItemDetail.DataBind()

    End Sub

    <System.Web.Script.Services.ScriptMethod()> _
<System.Web.Services.WebMethod()> _
    Public Shared Function GetEmployee( _
    ByVal prefixText As String, _
    ByVal count As Integer) As String()

        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("EmployeeList")

        dv = dt.Copy.DefaultView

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

        Dim foundRows As DataRow() = dt.Select("USER_ID='" & SentTo & "'", "", DataViewRowState.OriginalRows)

        If foundRows.Length <= 0 Then
            Return False
        Else
            Return True
        End If
    End Function

    <System.Web.Script.Services.ScriptMethod()> _
<System.Web.Services.WebMethod()> _
    Public Shared Function GetItemList( _
            ByVal prefixText As String, _
            ByVal count As Integer) As String()
        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("ItemsByCategory")

        If dt Is Nothing Then
            Dim _obj As New SalesTaxInvoiceBusinessObject
            dt = _obj.GetItemMasterData("").Tables(0)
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
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Item_ID") + "  ---  " + dvr.Item("Name"), dvr.Item("Item_ID")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function
    Function IsItemValid(ByVal ItemID As String) As Boolean
        Dim dt As DataTable
        dt = HttpContext.Current.Session("ItemsByCategory")

        Dim foundRows As DataRow() = dt.Select("Item_ID='" & ItemID & "'", "", DataViewRowState.OriginalRows)

        If foundRows.Length <= 0 Then
            Return False
        Else
            Return True
        End If
    End Function
    Public Sub txtitem_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim hdnItemCode As HiddenField
        hdnItemCode = CType(Me.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("hdnItemCode"), HiddenField)
        Dim lblMeasurementUnit As Label = CType(Me.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("lblMeasurementUnit"), Label)

        Dim ItemID As String = CType(sender, TextBox).Text.Substring(0, CType(sender, TextBox).Text.IndexOf(" ---")).Trim

        If ItemID <> "" Then
            If IsItemValid(ItemID) Then
                hdnItemCode.Value = ItemID.Trim.ToUpper

                Me.lblerror.Text = ""
            Else
                Me.lblerror.Text = "The item does not exist in the inventory!"
                lblMeasurementUnit.Text = ""
                Exit Sub
            End If
        End If
    End Sub
    Protected Sub gvSalesTaxInvoiceItemDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
        If e.CommandName.Equals("Add") Then

            Page.Validate()
            If Page.IsValid Then
                Dim dt As DataTable = Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail")

                Dim txtItem As TextBox = DirectCast(Me.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("txtitem"), TextBox)
                Dim hdnItem As HiddenField = DirectCast(Me.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("hdnItemCode"), HiddenField)

                Dim txtDescriptionAdd As TextBox = DirectCast(Me.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("txtDescriptionAdd"), TextBox)
                Dim txtItemQuantityAdd As TextBox = DirectCast(Me.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("txtItemQuantityAdd"), TextBox)
                Dim txtUnitAmountAdd As TextBox = DirectCast(Me.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("txtUnitAmountAdd"), TextBox)

                Dim txtGSTPercentageAdd As TextBox = DirectCast(Me.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("txtGSTPercentageAdd"), TextBox)
                Dim txtAdditionalTaxPercentageAdd As TextBox = DirectCast(Me.gvSalesTaxInvoiceItemDetail.FooterRow.FindControl("txtAdditionalTaxPercentageAdd"), TextBox)

                If Me.gvSalesTaxInvoiceItemDetail.Rows(0).Visible = False Then
                    dt.Rows.Clear()
                End If

                Dim dr As DataRow = dt.NewRow()

                dr("SNO") = dt.Rows(dt.Rows.Count - 1)("SNO") + 1
                dr("Sales_Tax_Invoice_Item_Detail_ID") = ViewState("SalesTaxInvoiceItemDetailID") + 1
                dr("Item_ID") = hdnItem.Value 'ddlItemAdd.SelectedValue
                dr("Item_Name") = txtItem.Text.Substring(hdnItem.Value.Length() + 6, txtItem.Text.Length() - (hdnItem.Value.Length() + 6))
                dr("Description") = txtDescriptionAdd.Text.Trim
                dr("Quantity") = txtItemQuantityAdd.Text
                dr("Unit_Amount") = txtUnitAmountAdd.Text
                dr("Total_Amount") = txtItemQuantityAdd.Text * txtUnitAmountAdd.Text
                dr("GST_Percentage") = txtGSTPercentageAdd.Text
                dr("GST_Amount") = (txtItemQuantityAdd.Text * txtUnitAmountAdd.Text) * txtGSTPercentageAdd.Text / 100
                dr("Additional_Tax_Percentage") = txtAdditionalTaxPercentageAdd.Text
                dr("Additional_Tax_Amount") = ((txtItemQuantityAdd.Text * txtUnitAmountAdd.Text) * txtGSTPercentageAdd.Text / 100) * txtAdditionalTaxPercentageAdd.Text / 100
                dr("Total_Amount_Including_Tax") = (((txtItemQuantityAdd.Text * txtUnitAmountAdd.Text) * txtGSTPercentageAdd.Text / 100) * txtAdditionalTaxPercentageAdd.Text / 100) + (txtItemQuantityAdd.Text * txtUnitAmountAdd.Text)
                dt.Rows.Add(dr)
                dt.AcceptChanges()

                ViewState("SalesTaxInvoiceItemDetailID") = ViewState("SalesTaxInvoiceItemDetailID") + 1
                Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceItemDetail") = dt
                'Me.gvItemDetail.FooterRow.FindControl("txtAvailablequantit") = Convert.ToString(AMRBO.GetAvailablequantity())

                Me.gvSalesTaxInvoiceItemDetail.DataSource = dt
                Me.gvSalesTaxInvoiceItemDetail.DataBind()

            End If
        End If
    End Sub
    Protected Sub ddlCustomer_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlCustomer.SelectedIndexChanged

        Dim rst As Result = SalesTaxInvoiceBO.GetSalesTaxInvoiceCustomerData(ddlCustomer.SelectedValue)

        If rst.IsSuccessful Then

            Me.txtContactPerson.Text = rst.ResultSet.Tables(0).Rows(0)("ContactPerson")
            Me.txtAddress.Text = rst.ResultSet.Tables(0).Rows(0)("Address")
            Me.txtContactNo.Text = rst.ResultSet.Tables(0).Rows(0)("Phone")

            Me.txtSalesTaxNo.Text = rst.ResultSet.Tables(0).Rows(0)("Sales_Tax_No")
            Me.txtNTNNo.Text = rst.ResultSet.Tables(0).Rows(0)("NTR_No")

        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Exit Sub
        End If


    End Sub
    Protected Sub gvSalesTaxInvoiceServicesDetail_RowCommand(sender As Object, e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvSalesTaxInvoiceServicesDetail.RowCommand
        If e.CommandName.Equals("Add") Then

            Page.Validate()
            ' If Page.IsValid Then
            Dim dt As DataTable = Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail")

            'Dim ddlSite As DropDownList = DirectCast(Me.gvSalesTaxInvoiceServicesDetail.FooterRow.FindControl("ddlSite"), DropDownList)
            Dim ddlService As DropDownList = DirectCast(Me.gvSalesTaxInvoiceServicesDetail.FooterRow.FindControl("ddlService"), DropDownList)
            Dim txtQuantity As TextBox = DirectCast(Me.gvSalesTaxInvoiceServicesDetail.FooterRow.FindControl("txtItemQuantityAdd"), TextBox)
            Dim txtDescription As TextBox = DirectCast(Me.gvSalesTaxInvoiceServicesDetail.FooterRow.FindControl("txtDescriptionAdd"), TextBox)
            ''Dim txtStartDate As TextBox = DirectCast(Me.gvSalesTaxInvoiceServicesDetail.FooterRow.FindControl("txtStartDateAdd"), TextBox)
            ''Dim txtEndDate As TextBox = DirectCast(Me.gvSalesTaxInvoiceServicesDetail.FooterRow.FindControl("txtEndDateAdd"), TextBox)
            Dim txtUnitAmount As TextBox = DirectCast(Me.gvSalesTaxInvoiceServicesDetail.FooterRow.FindControl("txtUnitAmountAdd"), TextBox)
            Dim txtGSTPercentage As TextBox = DirectCast(Me.gvSalesTaxInvoiceServicesDetail.FooterRow.FindControl("txtGSTPercentageAdd"), TextBox)
            Dim txtAdditionalTaxPercentage As TextBox = DirectCast(Me.gvSalesTaxInvoiceServicesDetail.FooterRow.FindControl("txtAdditionalTaxPercentageAdd"), TextBox)

            If Me.gvSalesTaxInvoiceServicesDetail.Rows(0).Visible = False Then
                dt.Rows.Clear()
            End If

            Dim dr As DataRow = dt.NewRow()

            dr("SNO") = dt.Rows(dt.Rows.Count - 1)("SNO") + 1
            dr("Sales_Tax_Invoice_Service_Detail_ID") = ViewState("SalesTaxInvoiceServiceDetailID") + 1
            'dr("Site_ID") = ddlSite.SelectedValue 'ddlItemAdd.SelectedValue
            'dr("Site_Name") = ddlSite.SelectedItem.Text
            dr("Service_ID") = ddlService.SelectedValue 'ddlItemAdd.SelectedValue
            dr("Service_Name") = ddlService.SelectedItem.Text
            dr("Quantity") = txtQuantity.Text
            dr("Description") = txtDescription.Text
            ''dr("Start_Date") = Convert.ToDateTime(txtStartDate.Text)
            ''dr("End_Date") = CType(txtEndDate.Text, DateTime)
            dr("Unit_Price") = txtUnitAmount.Text
            dr("Total_Amount") = txtQuantity.Text * txtUnitAmount.Text
            dr("Tax_Rate") = txtGSTPercentage.Text
            dr("GST_Amount") = (txtQuantity.Text * txtUnitAmount.Text) * txtGSTPercentage.Text / 100
            dr("Additional_Tax_Percentage") = txtAdditionalTaxPercentage.Text
            dr("Additional_Tax_Amount") = ((txtQuantity.Text * txtUnitAmount.Text) * txtGSTPercentage.Text / 100) * txtAdditionalTaxPercentage.Text / 100
            dr("Total_Amount_Including_Tax") = (((txtQuantity.Text * txtUnitAmount.Text) * txtGSTPercentage.Text / 100) * txtAdditionalTaxPercentage.Text / 100) + (txtQuantity.Text * txtUnitAmount.Text)

            dt.Rows.Add(dr)
            dt.AcceptChanges()

            ViewState("SalesTaxInvoiceServiceDetailID") = ViewState("SalesTaxInvoiceServiceDetailID") + 1
            Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail") = dt

            Me.gvSalesTaxInvoiceServicesDetail.DataSource = dt
            Me.gvSalesTaxInvoiceServicesDetail.DataBind()


        End If

        'End If
    End Sub
    Protected Sub btnDeleteSalesTaxInvoiceServiceDetail_Click(sender As Object, e As System.EventArgs) Handles btnDeleteSalesTaxInvoiceServiceDetail.Click
        Dim dt As DataTable = Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail")

        For Each row As GridViewRow In Me.gvSalesTaxInvoiceServicesDetail.Rows
            Dim chkDelete As CheckBox = CType(row.FindControl("chkDeleteSalesTaxInvoiceServiceDetail"), CheckBox)

            If chkDelete.Checked = True Then
                dt.Rows(row.RowIndex).Delete()
            End If
        Next

        dt.AcceptChanges()
        Session(Me.txtTransactionID.Text.Trim + "SalesTaxInvoiceServiceDetail") = dt
        Me.gvSalesTaxInvoiceServicesDetail.Visible = True
        Me.gvSalesTaxInvoiceServicesDetail.DataSource = dt
        Me.gvSalesTaxInvoiceServicesDetail.DataBind()
    End Sub
    Public Sub LoadAMRAttachmentDetail(ByVal dtAMRAttachment As DataTable)
        Me.gvAttachmentDetail.Visible = True
        Me.gvAttachmentDetail.ShowFooter = True
        If dtAMRAttachment.Rows.Count = 0 Then
            dtAMRAttachment.Rows.Add(dtAMRAttachment.NewRow()) '; // add empty row
            Me.gvAttachmentDetail.DataSource = dtAMRAttachment
            Me.gvAttachmentDetail.DataBind()
            Me.gvAttachmentDetail.Rows(0).Visible = False
            Me.gvAttachmentDetail.Rows(0).Controls.Clear()
            Me.gvAttachmentDetail.Rows(0).Cells.Clear()
        Else
            Me.gvAttachmentDetail.DataSource = dtAMRAttachment
            Me.gvAttachmentDetail.DataBind()
        End If

        ViewState("AMRAttachmentDetailID") = dtAMRAttachment.Rows(dtAMRAttachment.Rows.Count - 1)("Sales_Tax_Invoice_Attachment_Detail_ID")

        If ViewState("AMRAttachmentDetailID").ToString() = "" Then
            ViewState("AMRAttachmentDetailID") = 0
        End If
    End Sub
    Protected Sub gvAttachmentDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvAttachmentDetail.RowCommand

        Dim rst As Result
        Dim fileName As String
        If e.CommandName.Equals("Add") Then
            hdnAMRAttachment.Value = True
            Dim fuAttachment As FileUpload = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("fuAttachmentAdd"), FileUpload)
            Dim rfvAttachment As RequiredFieldValidator = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("rfvAttachmentAdd"), RequiredFieldValidator)
            rfvAttachment.Enabled = True
            Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
            ''Changes by Owais 14-01-2019
            If Page.IsValid = True Then
                If fuAttachment.HasFile Then
                    Dim filesize = fuAttachment.PostedFile.ContentLength
                    Dim attachmentLimit = Convert.ToInt32(ConfigurationManager.AppSettings("AttachmentLimits")) ''Changes by Owais
                    If filesize <= attachmentLimit Then
                        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "AttachmentDetailTable")
                        If Not IsNothing(dt) Then
                            If Me.gvAttachmentDetail.Rows(0).Visible = False Then
                                dt.Rows.Clear()
                            End If
                        Else
                            dt = CreateAMRAttachmentDetailTable()
                        End If
                        Dim dr As DataRow = dt.NewRow()



                        dr("Sales_Tax_Invoice_Attachment_Detail_ID") = ViewState("AMRAttachmentDetailID") + 1
                        If fuAttachment.HasFile Then
                            Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                            path += IIf(companyid = 1, "PSL/PAAttachment", "HHL/PAAttachment")
                            fileName = fuAttachment.FileName
                            If Request.QueryString("OperationMode") = "Edit" Then
                                fileName = String.Concat(txtTransactionID.Text.Trim & "-" & dt.Rows.Count + 1 & "-" & fileName)
                            Else
                                fileName = String.Concat(ViewState("AMRAttachmentDetailID") + 1 & "-" & fileName)
                            End If
                            ''End changes by Owais 14-01-2019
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
                        ViewState("AMRAttachmentDetailID") = ViewState("AMRAttachmentDetailID") + 1
                        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = dt
                        Me.gvAttachmentDetail.DataSource = dt
                        Me.gvAttachmentDetail.DataBind()
                        Me.lblerror.Text = String.Empty
                        Me.lblerror.Visible = False
                    Else
                        Me.lblerror.Visible = True
                        Me.lblerror.Text = "File size must be equals or less than 15MB"
                        Exit Sub
                    End If
                Else
                    Response.Write("<Script Language=JavaScript>alert('Please select a file to upload!')</Script>")
                    Exit Sub
                End If
            End If
        End If
    End Sub
    Protected Sub gvAttachmentDetail_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvAttachmentDetail.RowDeleting
        hdnAMRAttachment.Value = True
        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "AttachmentDetailTable")
        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()
        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = dt
        LoadAMRAttachmentDetail(dt)
    End Sub
    Public Function CreateAMRAttachmentDetailTable() As DataTable
        Dim dt As New DataTable
        dt.Columns.Add("Sales_Tax_Invoice_Attachment_Detail_ID")
        dt.Columns.Add("Sales_Tax_Invoice_ID")
        dt.Columns.Add("Attachment")
        dt.Columns.Add("Transaction_ID")
        Return dt
    End Function
    Public Sub fillGVAttachmentDetail()
        Dim rst As Result = SalesTaxInvoiceBO.GetAttachmentDetailData(ViewState("SalesTaxInvoiceID"))

        If rst.IsSuccessful Then
            Me.gvAttachmentDetail.Visible = True
            Me.gvAttachmentDetail.ShowFooter = True
            If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                'rst.ResultSet.Tables(0).Rows.Add(rst.ResultSet.Tables(0).NewRow()) '; // add empty row
                'Me.gvAttachmentDetail.DataSource = rst.ResultSet.Tables(0)
                'Me.gvAttachmentDetail.DataBind()
                'Me.gvAttachmentDetail.Rows(0).Visible = False
                'Me.gvAttachmentDetail.Rows(0).Controls.Clear()
                'Me.gvAttachmentDetail.Rows(0).Cells.Clear()
            Else
                Me.gvAttachmentDetail.DataSource = rst.ResultSet.Tables(0)
                Me.gvAttachmentDetail.DataBind()
                Me.gvAttachmentDetail.ShowFooter = True
                'Me.gvAttachmentDetail.Columns(3).Visible = False
            End If

            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
        End If

    End Sub
    Protected Sub lbtnReceiptID_Click(sender As Object, e As EventArgs)
        Dim lbtnReceiptID As LinkButton = CType(sender, LinkButton)
        Session("RoutingRNTransationID") = lbtnReceiptID.Text.Trim()
        Dim SentTo = lbtnReceiptID.CommandArgument
        Dim rnd As New Random()
        'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel8, Me.GetType(), rnd.Next(), "window.open('/Inventory/Transactions/Receipt.aspx?OperationMode=Edit')", True)
        Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel8, Me.GetType(), rnd.Next(), "window.open('/Inventory/Transactions/Receipt.aspx?OperationMode=Edit&TransactionID=" + lbtnReceiptID.Text.Trim() + "&SentTo=" + SentTo + "')", True)
    End Sub
    Protected Sub Btnpdf_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Try
            Dim SupplierEmail As String
            Dim rst2 As Result = Me.SalesTaxInvoiceBO.Get_Supplier_Email(Me.ddlCustomer.SelectedValue)

            If rst2.ResultSet.Tables(0).Rows.Count > 0 Then
                SupplierEmail = rst2.ResultSet.Tables(0).Rows(0)("Email")
                Me.lblerror.Text = ""
            Else
                Me.lblerror.Text = "Supplier email address is not defined in profile!"
                Exit Sub
            End If

            Dim _Mail2 As New MailMessage("no-reply@ubl.com.pk", SupplierEmail)
            Dim _Smtp2 As New SmtpClient()
            _Mail2.IsBodyHtml = True
            Dim Bytes2 As Byte() = File.ReadAllBytes(Server.MapPath("~/Invoicing/InvoicePDF/" + txtTransactionID.Text.ToString().Trim() + ".pdf"))
            _Mail2.Attachments.Add(New Attachment(New MemoryStream(Bytes2), "Invoice_" + txtTransactionID.Text.ToString().Trim() + ".pdf"))
            _Mail2.Subject = System.Configuration.ConfigurationManager.AppSettings("BuyerCompanyNameShort") + " Payment Advice No." & txtTransactionID.Text & ""
            _Mail2.Body = "<b><u>" + System.Configuration.ConfigurationManager.AppSettings("BuyerCompanyNameLong") + "</u> </b> <br> <br> The attached Payment Advice No. " & txtTransactionID.Text & ". " & "<br> Ref Purchase Order No. " & ViewState("POID") & "<br> has been generated and forwarded to the buyer for payment processing. <br><br><i>Note: This is a system generated email.</i>"
            _Smtp2.Send(_Mail2)
            SalesTaxInvoiceBO.InsertEmailLogs(SalesTaxInvoiceFormID, txtTransactionID.Text, AppUtility.GetEmployeeID, SupplierEmail, "E", "S")
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Payment Advice has been sent to supplier!')", True)
        Catch ex As Exception
            lblerror.Text = ex.Message.ToString()
        End Try

    End Sub
    Protected Sub hlAttachmentView_Click(sender As Object, e As EventArgs)
        Dim lnk = CType(sender, LinkButton)
        Dim filename = lnk.CommandArgument.ToString()
        Response.Clear()
        Response.ContentType = "application\octet-stream"
        Dim file As System.IO.FileInfo = New System.IO.FileInfo(filename)
        Response.AddHeader("Content-Disposition", "attachment; filename=" & file.Name)
        Response.AddHeader("Content-Length", file.Length.ToString())
        Response.ContentType = "application/octet-stream"
        Response.WriteFile(file.FullName)
        Response.Flush()
    End Sub
#End Region

#Region "EnableNDisableApproval"
    Private Sub EnableNDisableApproval_1()
        Me.ddlApproved1By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved1Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved1By.Visible = True
        Me.ddlApproved1By.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.lblApprovedBy1.Visible = True
        Me.lblApprovedBy2.Visible = False
        Me.ddlApproved2By.Visible = False
        Me.txtApproved2Date.Visible = False
        Me.ddlApproved3By.Visible = False
        Me.txtApproved2Date.Visible = False
        Me.lblApprovedBy3.Visible = False
        Me.txtApproved3Date.Visible = False
        ''Changes by Owais 14-01-2019
        Me.ApprovalSequence_1.Text = 1
        btnSubmit.Visible = True
        btnCalculateTotalSaleAmount.Visible = True

        Me.lblVendorInvoiceNo.Visible = True 'Changes by Owais'
        Me.txtVendorInvoiceNo.Visible = True
        Me.txtVendorInvoiceNo.Enabled = True
        Me.txtVendorInvoiceNo.ReadOnly = False
        Me.lblStatusApproved1.Visible = True
        Me.txtInVoiceDate.Enabled = True
        Me.imgInvoiceDate.Visible = True
        ''End changes by Owais 14-01-2019
    End Sub
    Private Sub EnableNDisableApproval_2()
        ''Changes by Owais 14-01-2019
        Dim Editable As Boolean = False

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.lblApprovedBy1.Visible = True
        If hdnRoutingSentTo.Value = User.Identity.Name Then
            Me.ddlApproved2By.Visible = False
            Me.txtApproved2Date.Visible = False
            Me.lblApprovedBy2.Visible = False
            Me.lblApprovedBy2.Visible = False
            Me.btnSubmit.Visible = True
        End If
        Me.ddlApproved2By.Visible = True
        Me.txtApproved2Date.Visible = True
        Me.lblApprovedBy2.Visible = True
        Me.ddlApproved2By.Enabled = False
        Me.txtApproved2Date.Enabled = False
        Me.ddlApproved2By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved2Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.lblApprovedBy3.Visible = False
        Me.txtApproved3Date.Visible = False
        Me.ddlApproved3By.Visible = False
        Me.ApprovalSequence_1.Text = 2
        Dim rstApprovalUser As Result = SalesTaxInvoiceBO.GetApprovalSequence(SalesTaxInvoiceFormID, lblPropertyID.Text, ApprovalSequence_1.Text)
        If rstApprovalUser.IsSuccessful Then
            If rstApprovalUser.ResultSet.Tables.Count > 0 And rstApprovalUser.ResultSet.Tables(0).Rows.Count > 0 Then
                Editable = rstApprovalUser.ResultSet.Tables(0).Rows(0)("Is_Editable")
            Else
                Editable = False
            End If

        End If
        Me.lblStatusApproved1.Visible = True
        Me.lblStatusApproved2.Visible = True
        Me.lblVendorInvoiceNo.Visible = True 'Changes by Owais'
        Me.txtVendorInvoiceNo.Visible = True
        Me.txtVendorInvoiceNo.Enabled = False
        Me.txtVendorInvoiceNo.ReadOnly = True
        If Editable = True Then
            Me.gvSalesTaxInvoiceItemDetail.Enabled = True
            Me.gvAttachmentDetail.Columns(3).Visible = True
            Me.txtSTax_Wth_Holding_Tax.Enabled = True
            Me.txtWhtHoldingTax.Enabled = True
            Me.btnCalculateTotalSaleAmount.Visible = True
            Me.txtInVoiceDate.Enabled = True
            Me.imgInvoiceDate.Visible = True
            Me.txtVendorInvoiceNo.Enabled = True
        Else
            Me.gvAttachmentDetail.Enabled = False
            Me.gvAttachmentDetail.ShowFooter = False
            Me.gvAttachmentDetail.FooterRow.Controls.Clear()
            Me.gvAttachmentDetail.Columns(3).Visible = False
            Me.gvSalesTaxInvoiceItemDetail.Enabled = False
            Me.txtSTax_Wth_Holding_Tax.Enabled = False
            Me.txtWhtHoldingTax.Enabled = False
            Me.btnCalculateTotalSaleAmount.Visible = False
            Me.txtInVoiceDate.Enabled = False
            Me.imgInvoiceDate.Visible = False
            Me.txtVendorInvoiceNo.Enabled = False
        End If
        ''End changes by Owais 14-01-2019
    End Sub
    Private Sub EnableNDisableApproval_3()
        ''Changes by Owais 14-01-2019
        Dim Editable As Boolean = False

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.lblApprovedBy1.Visible = True
        Me.ddlApproved2By.Visible = True
        Me.txtApproved2Date.Visible = True
        Me.lblApprovedBy2.Visible = True
        If hdnRoutingSentTo.Value = User.Identity.Name Then
            Me.ddlApproved3By.Visible = False
            Me.txtApproved3Date.Visible = False
            Me.lblApprovedBy3.Visible = False
            Me.btnSubmit.Visible = True
        End If
        Me.ddlApproved3By.Visible = True
        Me.txtApproved3Date.Visible = True
        Me.lblApprovedBy3.Visible = True
        Me.ddlApproved3By.Enabled = False
        Me.txtApproved3Date.Enabled = False
        Me.ddlApproved3By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved3Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ApprovalSequence_1.Text = 2
        Me.btnSubmit.Visible = True
        Me.lblVendorInvoiceNo.Visible = False 'Changes by Owais'
        Me.txtVendorInvoiceNo.Visible = False
        Me.txtVendorInvoiceNo.Enabled = False
        Me.txtVendorInvoiceNo.ReadOnly = True
        Dim rstApprovalUser As Result = SalesTaxInvoiceBO.GetApprovalSequence(SalesTaxInvoiceFormID, lblPropertyID.Text, ApprovalSequence_1.Text + 1)
        If rstApprovalUser.IsSuccessful Then
            If rstApprovalUser.ResultSet.Tables.Count > 0 And rstApprovalUser.ResultSet.Tables(0).Rows.Count > 0 Then
                Editable = rstApprovalUser.ResultSet.Tables(0).Rows(0)("Is_Editable")
            Else
                Editable = False
            End If

        End If
        If Editable = True Then
            Me.gvSalesTaxInvoiceItemDetail.Enabled = True
            Me.txtSTax_Wth_Holding_Tax.Enabled = True
            Me.txtWhtHoldingTax.Enabled = True
            Me.btnCalculateTotalSaleAmount.Visible = True
        Else
            Me.gvAttachmentDetail.Enabled = False
            Me.gvAttachmentDetail.ShowFooter = False
            Me.gvAttachmentDetail.FooterRow.Controls.Clear()
            Me.gvAttachmentDetail.Columns(3).Visible = False
            Me.gvSalesTaxInvoiceItemDetail.Enabled = False
            Me.txtSTax_Wth_Holding_Tax.Enabled = False
            Me.txtWhtHoldingTax.Enabled = False
            Me.btnCalculateTotalSaleAmount.Visible = False
        End If
        ''End changes by Owais 14-01-2019
    End Sub

#End Region

End Class