Imports Modules.Common
Imports Security.SecurityBOL
Imports Procurement.ProcurementBOL
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Services
Imports System.Net.Mail
Imports System.Net.Mail.MailMessage
Imports System.Web
Imports Inventory.InventoryBOL
Imports System.IO
Imports OFAMSService
Imports InventoryData
Imports InventoryData.BLL
Imports System.Runtime.CompilerServices

Partial Class AdministrativeMaterialRequest
    Inherits System.Web.UI.Page

#Region "Declarations"
    Dim AMRFormID As Integer = 102
    Private AMRBO As AdministrativeMaterialRequestBusinessObject
    Dim _TransactionID As String

    Shared IsItemTrue As Boolean = True
    Shared ViewIsReadOnly As Boolean
    Dim SupplierDeliveryDate As DateTime
    Dim InvoiceDate As DateTime
    Dim CurrentDate As DateTime
    Dim DiffDays As Integer
    Dim DiffDaysinvoice As Integer
    Dim chkSupplierDelivered As Boolean = False
    Dim EmailLastApproved As Boolean = False
    Dim chkInvoiceDate As Boolean = False
    Dim Routing As String = String.Empty
    Dim PendingActionEmail As String = String.Empty
    Dim EmailRole As String = String.Empty
    Dim EmailSentToName As String = String.Empty
    Dim IsBudgeted As String = String.Empty
    Dim DualRouting As Boolean = False
    Dim secondndlevelID As Integer
    Dim RoutingReason As Integer
    Dim TotalPrice As Double
    Dim Activity_Type_ID As Integer
    Dim UserType As String
    Dim CompanyName As String
    Dim CheckCalbtnClick As Boolean
    Dim DetailSerialCount As Integer
    Dim ApprovalActionTxt As String = "A Purchase Request is pending in your bucket for necessary approval. Details are as follows:" ''sent To Approval 
    Dim Sentbackfromapprovalauthority As String = "Your Purchase Request has been sent back by approval authority for necessary action. Details are as follows:" '' Sent Back From Approval Authority
    Dim Disapprovedfromapprovalauthorit As String = "Your Purchase Request has been disapproved and cancelled by approval authority. Details are as follows:" '' DisApproved  From Approval Authority
    Dim Sentbackfromprocurement As String = "Your Purchase Request has been sent back by Purchase department for necessary action. Details are as follows:" ''Sent Back From Procurement
    Dim Senttoprocurementuser As String = "A Purchase Request is pending in your bucket for Purchase Order generation. Details are as follows:" '' Sent to procurement User 
    Dim Is_Closed_Purchase_Request As String = "Your Purchase Request has been closed by Procurment user. Details are as follows:"
#End Region

#Region "Procedure"

    Public Sub LoadStartupData(ByVal UserID As String)

        Dim rst As Result = AMRBO.GetStartUpData(UserID)

        If rst.IsSuccessful Then
            ''Fill Employee Data in List 
            Session("EmployeeList") = rst.ResultSet.Tables(0)

            ''Fill Status Data in dropdown
            Me.ddlStatus.DataSource = rst.ResultSet.Tables(1)
            Me.ddlStatus.DataValueField = "Status_ID"
            Me.ddlStatus.DataTextField = "Status_Name"
            Me.ddlStatus.DataBind()

            ''Fill Attachment Data in List 
            Session("AMRAttachmentTypeTable") = rst.ResultSet.Tables(2)

            Session("ddlCategoryTable") = rst.ResultSet.Tables(7)

            Me.SecondLevelCategory.DataSource = rst.ResultSet.Tables(11)
            Me.SecondLevelCategory.DataValueField = "Category_ID"
            Me.SecondLevelCategory.DataTextField = "Category_Name"
            Me.SecondLevelCategory.DataBind()


            Me.ddlExpenseType.DataSource = rst.ResultSet.Tables(14)
            Me.ddlExpenseType.DataValueField = "Expenditure_Type_ID"
            Me.ddlExpenseType.DataTextField = "Expenditure_Type_Name"
            Me.ddlExpenseType.DataBind()
            ddlExpenseType.Items.Insert(0, New ListItem("-- Select --", ""))


            SecondLevelCategory.Items.Insert(0, New ListItem("--Select--", ""))
            lblProperty.Text = Convert.ToString(rst.ResultSet.Tables(10).Rows(0)(0).ToString())
            lblPropertyID.Text = Convert.ToString(rst.ResultSet.Tables(10).Rows(0)(1).ToString())

            lblDepartment.Text = Convert.ToString(rst.ResultSet.Tables(10).Rows(0)(2).ToString())
            lblDepartmentID.Text = Convert.ToString(rst.ResultSet.Tables(10).Rows(0)(3).ToString())

            HttpContext.Current.Session("Department") = rst.ResultSet.Tables(12)

            Dim CategoryCode As Result
            CategoryCode = AMRBO.GetItemSearchCatNonCat(rdbListedItems.Checked, User.Identity.Name, IIf(SecondLevelCategory.SelectedValue = "", 0, SecondLevelCategory.SelectedValue))
            HttpContext.Current.Session("Items") = CategoryCode.ResultSet.Tables(0)
        End If
    End Sub
    Public Sub LoadDetailStartupData()
        ''Dim rst As Result = AMRBO.GetDetailStartUpData(User.Identity.Name.ToString())

        Dim rst As Result = AMRBO.GetDetailStartUpData()
        If rst.IsSuccessful Then
            ' Session("ItemCategory") = rst.ResultSet.Tables(0)
            Session("OutSourceService") = rst.ResultSet.Tables(0)

            Session("Purpose") = rst.ResultSet.Tables(1)
            'Session("Dept") = rst.ResultSet.Tables(3)
            'Session("EmployeeName") = rst.ResultSet.Tables(4)
            'Session("PaymentMode") = rst.ResultSet.Tables(5)
            Session("Supplier") = rst.ResultSet.Tables(2)
            Session("DurationType") = rst.ResultSet.Tables(3)
            'Session("BudgetHeadName") = rst.ResultSet.Tables(8)
            Session("ServicePurpose") = rst.ResultSet.Tables(4)
            Session("BranchDetail") = rst.ResultSet.Tables(5)


            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return
        End If
    End Sub
    Public Function CreateAMRItemDetailTable() As DataTable
        Dim dt As New DataTable
        dt.Columns.Add("SNO")
        dt.Columns.Add("AMR_Item_Detail_ID")
        dt.Columns.Add("Administrative_Material_Requisition_ID")
        dt.Columns.Add("Item_ID")
        dt.Columns.Add("Item_Name")
        dt.Columns.Add("Item_Description")
        dt.Columns.Add("Quantity")
        dt.Columns.Add("Purpose_ID")
        dt.Columns.Add("Purpose_Name")
        dt.Columns.Add("Department_Detail_ID")
        dt.Columns.Add("Dept_Name")
        dt.Columns.Add("User_ID")
        dt.Columns.Add("User_Name")
        dt.Columns.Add("OrderForDetail")
        dt.Columns.Add("Payment_Mode_ID")
        dt.Columns.Add("Payment_Mode_Name")
        dt.Columns.Add("Estimated_Unit_Price")
        dt.Columns.Add("Estimated_Sales_Tax_Perc")
        dt.Columns.Add("Estimated_Sales_Tax_Amount")
        dt.Columns.Add("Payment_Terms")
        dt.Columns.Add("Available_Quantity")
        dt.Columns.Add("Measurement_Type")
        dt.Columns.Add("Expenditure_Type_ID")
        dt.Columns.Add("Expenditure_Type_Name")
        dt.Columns.Add("PHF_Available_Quantity")
        dt.Columns.Add("BudgetHead_Name")
        dt.Columns.Add("Employee_ID")
        dt.Columns.Add("Total_Price")
        dt.Columns.Add("Net_Total_Price")
        dt.Columns.Add("Tag_Number")
        dt.Columns.Add("Capex_Ref_No")
        dt.Columns.Add("PervItemID")
        dt.Columns.Add("PervItemName")
        dt.Columns.Add("DOP")
        dt.Columns.Add("PervItemUnitPrice")
        dt.Columns.Add("Acc_Dep")
        dt.Columns.Add("Book_Value")
        dt.Columns.Add("Serial_No")
        dt.Columns.Add("Unit_Price")
        dt.Columns.Add("Expense_Budget_ID")
        dt.Columns.Add("Category_Name")
        dt.Columns.Add("Category_ID")
        dt.Columns.Add("ItemType")
        dt.Columns.Add("Supplier_ID")
        dt.Columns.Add("Supplier_Name")
        dt.Columns.Add("Effective_Date")
        dt.Columns.Add("Validity_Date")
        dt.Columns.Add("Catalog_ID")
        dt.Columns.Add("Catalog_Item_Detail_ID")
        dt.Columns.Add("BudgetHead")
        dt.Columns.Add("BudgetedStatus")
        dt.Columns.Add("budgetedValueBefore")
        dt.Columns.Add("ItemTotalPrice")
        dt.Columns.Add("budgetedValueAfter")
        dt.Columns.Add("Fix_Asset_Code")
        Return dt

    End Function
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
    Public Sub LoadAMRItemDetail(ByVal dtAMRItems As DataTable)
        Me.gvItemDetail.Visible = True

        If dtAMRItems.Rows.Count = 0 Then
            dtAMRItems.Rows.Add(dtAMRItems.NewRow()) '; // add empty row
            Me.gvItemDetail.DataSource = dtAMRItems

            Me.gvItemDetail.ShowFooter = True
            Me.gvItemDetail.DataBind()
            Me.gvItemDetail.Rows(0).Visible = False
            Me.gvItemDetail.Rows(0).Controls.Clear()
            Me.gvItemDetail.Rows(0).Cells.Clear()

        Else
            Me.gvItemDetail.ShowFooter = True
            Me.gvItemDetail.DataSource = dtAMRItems
            Me.gvItemDetail.DataBind()
            Me.gvItemDetail.FooterRow.Cells(11).Text = "Total"
            Me.gvItemDetail.FooterRow.Cells(11).Font.Bold = True
            Me.gvItemDetail.FooterRow.Cells(11).HorizontalAlign = HorizontalAlign.Right
            Me.gvItemDetail.FooterRow.Cells(13).Text = String.Format("{0:#,##0.##}", Convert.ToInt64(dtAMRItems.Rows(0)("Total_Price")))
            gvItemDetail.FooterRow.Cells(13).Font.Bold = True

        End If

        ViewState("AMRItemDetailID") = dtAMRItems.Rows(dtAMRItems.Rows.Count - 1)("AMR_Item_Detail_ID")

        If ViewState("AMRItemDetailID").ToString() = "" Then
            ViewState("AMRItemDetailID") = 0
        End If
    End Sub
    Public Sub LoadClosureAMRAttachmentDetail(ByVal dtClosureAMRAttachment As DataTable)
        Me.gvClosureAttachment.Visible = True


        If dtClosureAMRAttachment.Rows.Count = 0 Then
            DetailSerialCount = dtClosureAMRAttachment.Rows.Count
            dtClosureAMRAttachment.Rows.Add(dtClosureAMRAttachment.NewRow()) '; // add empty row
            Me.gvClosureAttachment.DataSource = dtClosureAMRAttachment
            Me.gvClosureAttachment.DataBind()
            Me.gvClosureAttachment.Rows(0).Visible = False
            Me.gvClosureAttachment.Rows(0).Controls.Clear()
            Me.gvClosureAttachment.Rows(0).Cells.Clear()

        Else
            Me.gvClosureAttachment.DataSource = dtClosureAMRAttachment
            Me.gvClosureAttachment.DataBind()

        End If

        ViewState("AMRAttachmentDetailID") = dtClosureAMRAttachment.Rows(dtClosureAMRAttachment.Rows.Count - 1)("AMR_Attachment_Detail_ID")

        If ViewState("AMRAttachmentDetailID").ToString() = "" Then
            ViewState("AMRAttachmentDetailID") = 0
        End If
    End Sub
    Public Sub LoadAMRAttachmentDetail(ByVal dtAMRAttachment As DataTable)
        Me.gvAttachmentDetail.Visible = True


        If dtAMRAttachment.Rows.Count = 0 Then
            DetailSerialCount = dtAMRAttachment.Rows.Count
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

        ViewState("AMRAttachmentDetailID") = dtAMRAttachment.Rows(dtAMRAttachment.Rows.Count - 1)("AMR_Attachment_Detail_ID")

        If ViewState("AMRAttachmentDetailID").ToString() = "" Then
            ViewState("AMRAttachmentDetailID") = 0
        End If
    End Sub
    Public Sub LoadItemCostEstimationDetail(ByVal dtItemCost As DataTable)
        Me.gvItemCostEstimation.Visible = True

        If dtItemCost.Rows(0)(1).ToString <> "" Or (dtItemCost.Rows(0)(1).ToString <> "0" And dtItemCost.Rows(0)(1).ToString <> "") Then
            ViewState("TotalPrice") = Convert.ToDouble(dtItemCost.Rows(0)("Total_Price"))
            Me.gvItemCostEstimation.DataSource = dtItemCost
            Me.gvItemCostEstimation.DataBind()
        Else
            Me.gvItemCostEstimation.DataSource = Nothing
            Me.gvItemCostEstimation.DataBind()
        End If
    End Sub
    Public Sub fillGVAttachmentDetail()
        Dim rst As Result = AMRBO.GetAttachmentDetailData(ViewState("AMRID"))

        If rst.IsSuccessful Then
            Me.gvAttachmentDetail.Visible = True

            If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                rst.ResultSet.Tables(0).Rows.Add(rst.ResultSet.Tables(0).NewRow()) '; // add empty row
                Me.gvAttachmentDetail.DataSource = rst.ResultSet.Tables(0)
                Me.gvAttachmentDetail.DataBind()
                Me.gvAttachmentDetail.Rows(0).Visible = False
                Me.gvAttachmentDetail.Rows(0).Controls.Clear()
                Me.gvAttachmentDetail.Rows(0).Cells.Clear()
            Else
                Me.gvAttachmentDetail.DataSource = rst.ResultSet.Tables(0)
                Me.gvAttachmentDetail.DataBind()
            End If

            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
        End If

    End Sub
    Public Function fillddlAMRAttachmentType() As DataTable
        Return CType(Session("AMRAttachmentTypeTable"), DataTable)
    End Function
    'hussain alter method
    'Protected Function GetMDYDate(ByVal dt As String) As DateTime
    '    'dt = dt.Split(" ")(0) 'fixing for date and time e.g. "11-12-2022 06:50 PM"
    '    'fixing format issue dd-MM-yyyy
    '    Dim sp() As String
    '    If dt.Contains("/") Then
    '        sp = dt.Split("/")
    '    ElseIf dt.Contains("-") Then
    '        sp = dt.Split("-")
    '    End If
    '    'end code fixing
    '    Return DateTime.Parse(sp(1) + "/" + sp(0) + "/" + sp(2))
    'End Function
    Protected Function GetMDYDate(ByVal dt As String) As DateTime
        Dim sp() As String = dt.Split("/")
        Return DateTime.Parse(sp(1) + "/" + sp(0) + "/" + sp(2))
    End Function
    Public Function fillddlPurpose() As DataTable
        Return CType(Session("Purpose"), DataTable)
    End Function
    Public Function fillddlDept() As DataTable
        Return CType(Session("Dept"), DataTable)
    End Function
    Private Sub SetControlsEnableStatus(ByVal status As Boolean)

        Me.txtTransactionID.ReadOnly = True
        Me.txtTransactionDate.Enabled = status

        If Request.QueryString("OperationMode") = "Add" Then

            Me.ddlStatus.Enabled = False
        Else
            Me.ddlStatus.Enabled = False
            If Request.QueryString("SentTo") = User.Identity.Name Then
                Me.txtSendingReason.Visible = True
                Me.lblComment.Visible = True
            Else
                Me.txtSendingReason.Visible = False
                Me.lblComment.Visible = False
            End If
        End If

        Me.btnLoadItems.Enabled = status
        Me.btnSubmit.Visible = status
        Me.txtSendingReason.ValidationGroup = status
        Me.gvAttachmentDetail.ShowFooter = status
        Me.gvAttachmentDetail.Columns(5).Visible = status


        Me.gvItemDetail.ShowFooter = True
        Me.gvItemDetail.Enabled = status
        Me.rdbListedItems.Enabled = status
        Me.rdbUnListedItems.Enabled = status
        ' Me.ddlPRType.Enabled = status
        Me.txtMaterialRequiredDate.Enabled = status
        Me.txtDepartment.Enabled = status
        Me.imgMaterialRequiredDate.Visible = status
        Me.SecondLevelCategory.Enabled = status
        rdbListedItems.Enabled = status
        Me.gvItemCostEstimation.Enabled = False
        ddlExpenseType.Enabled = status
        txtComment.Enabled = status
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
        Me.ddlIsApproved1.Enabled = status

        Me.ddlApproved2By.Enabled = status
        Me.txtApproved2Date.ReadOnly = True
        Me.ddlIsddlApproval2.Enabled = status

        Me.ddlApproved3By.Enabled = status
        Me.txtApproved3Date.ReadOnly = True
        Me.ddlIsddlApproval3.Enabled = status

        Me.ddlApproved4By.Enabled = status
        Me.txtApproved4Date.ReadOnly = True
        Me.ddlIsddlApproval4.Enabled = status

        Me.ddlApproved5By.Enabled = status
        Me.txtApproved5Date.ReadOnly = True
        Me.ddlIsddlApproval5.Enabled = status

        Me.ddlApproved6By.Enabled = status
        Me.txtApproved6Date.ReadOnly = True
        Me.ddlIsddlApproval6.Enabled = status

        Me.ddlApproved7By.Enabled = status
        Me.txtApproved7Date.ReadOnly = True
        Me.ddlIsddlApproval7.Enabled = status

        Me.ddlApproved8By.Enabled = status
        Me.txtApproved8Date.ReadOnly = True
        Me.ddlIsddlApproval8.Enabled = status

        Me.ddlApproved9By.Enabled = status
        Me.txtApproved9Date.ReadOnly = True
        Me.ddlIsddlApproval9.Enabled = status

        Me.ddlApproved10By.Enabled = status
        Me.txtApproved10Date.ReadOnly = True
        Me.ddlIsddlApproval10.Enabled = status

        Me.ddlApproved11By.Enabled = status
        Me.txtApproved11Date.ReadOnly = True
        Me.ddlIsddlApproval11.Enabled = status

        Me.ddlApproved12By.Enabled = status
        Me.txtApproved12Date.ReadOnly = True
        Me.ddlIsddlApproval12.Enabled = status

    End Sub
    Private Sub SetMasterValidatorsEnableStatus(ByVal status As Boolean)
        'Me.rfvTransactionDate.Enabled = status
        'Me.revTransactionDate.Enabled = status
        Me.rfvStatus.Enabled = status
        Me.rfvPreparedBy.Enabled = status
        Me.rfvPreparedDate.Enabled = status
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

        AMRBO = New AdministrativeMaterialRequestBusinessObject

        If Not Page.IsPostBack Then

            Session("UserName") = User.Identity.Name
            Session("ItemsByCategory") = Nothing
            Session("CatalogItem") = 1

            ViewState("str") = ""

            If Session("UserRights") Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As New Result
                rst = userBO.GetUserRightsNew(User.Identity.Name)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("UserRights") = rst.ResultSet.Tables(0)
                        Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                    Else
                        Response.Redirect("../../default4.aspx", True)
                    End If
                End If
            End If

            If UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanView") = False Then
                Response.Redirect("../default4.aspx", True)
            End If

            Page.Form.Attributes.Add("enctype", "multipart/form-data")

            Me.SetControlsEnableStatus(False)
            Me.SetSignatoriesEnableStatus(False)

            If Request.QueryString("OperationMode") = "Add" Then
                AddItems.Visible = True
                ViewState("ITEMID") = String.Empty

                Panl1.Visible = True
                dvOtherSignatories.Visible = False
                ddlStatus.Enabled = False
                ddlStatus.Visible = False
                btnClone.Visible = True
                lblStatus.Visible = False
                txtVersion.Visible = False
                lblVersion.Visible = False
                ' lblexpensetype.Visible = True
                'ExpenditureTypeName_A.Visible = False
                gvAttachmentDetail.Columns(1).Visible = False
                gvAttachmentDetail.Columns(2).Visible = False
                Dim rst As Result = AMRBO.GetStartUpData(User.Identity.Name)
                txtDepartment.Text = Convert.ToString(rst.ResultSet.Tables(10).Rows(0)(2).ToString())
                hdnDepartmentCode.Value = Convert.ToString(rst.ResultSet.Tables(10).Rows(0)(3).ToString())

                If Not Me.ddlPreparedBy.Items.Count > 0 Then

                    If UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanPrepare") Then

                        Me.ddlPreparedBy.Items.Clear()
                        Me.ddlPreparedBy.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
                        Me.txtPreparedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
                        Me.ddlPreparedBy.Enabled = True
                        Me.txtTransactionDate.Text = Format(DateTime.Now, "dd/MM/yyyy")
                        SetControlsEnableStatus(True)
                        btnCalculateTotalPrice.Visible = True
                        rdbListedItems.Checked = True
                        LoadStartupData(User.Identity.Name.ToString())
                        LoadDetailStartupData()

                        Dim rst1 As Result = AMRBO.GetPrType(True)
                        Me.ddlPRType.DataSource = rst1.ResultSet.Tables(0)
                        Me.ddlPRType.DataValueField = "AMR_Type_ID"
                        Me.ddlPRType.DataTextField = "AMR_Type_Name"
                        Me.ddlPRType.DataBind()
                        ddlPRType.Items.Insert(0, New ListItem("-- Select --", ""))

                        Dim rnd As New Random()
                        Me.txtTransactionID.Text = "newAMR" + rnd.Next(1000, 99999999).ToString()
                        Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = CreateAMRItemDetailTable()
                        LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))

                        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = CreateAMRAttachmentDetailTable()
                        Me.LoadAMRAttachmentDetail(Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"))

                        HttpContext.Current.Session("Items") = Nothing

                    Else
                        ' No Prepare right
                        Response.Write("<Script Language=JavaScript>alert('You aren't allowed to create a PR!')</Script>")
                        Response.Write("<Script Language=JavaScript>parent.location.href='../default4.aspx'</Script>")
                    End If
                End If
            End If

            If Request.QueryString("OperationMode") = "Edit" Then

                Dim rst As New Result
                Dim _ID As String

                Dim url As String = HttpContext.Current.Request.Url.AbsoluteUri.ToString()   ''Request.Url.ToString()

                txtTransactionID.Visible = True
                lblRequestReferenceID.Visible = True
                btnClone.Visible = False
                btnPRTemplateClone.Visible = False
                gvPrClone.Visible = False
                gvAttachmentDetail.Columns(1).Visible = False
                gvAttachmentDetail.Columns(2).Visible = False

                _TransactionID = Request.QueryString("AMRTransactionID") 'if calling from other Forms

                If _TransactionID <> Nothing Then
                    rst = Me.AMRBO.GetAMRData(Me._TransactionID, User.Identity.Name)
                Else
                    rst = Me.AMRBO.GetAMRData(CType(Request.QueryString("AMRID"), Long), User.Identity.Name) 'if calling from other List Forms
                    _ID = CType(Request.QueryString("AMRID"), String)
                End If

                If rst.IsSuccessful Then
                    Me.LoadStartupData(rst.ResultSet.Tables(0).Rows(0)("Prepared_By_ID"))

                    Dim rst2 As Result = AMRBO.GetPrType(rdbListedItems.Checked)
                    Me.ddlPRType.DataSource = rst2.ResultSet.Tables(0)
                    Me.ddlPRType.DataValueField = "AMR_Type_ID"
                    Me.ddlPRType.DataTextField = "AMR_Type_Name"
                    Me.ddlPRType.DataBind()

                    Me.LoadAMRData(rst.ResultSet)

                    If Not ViewState("isForwardOnly") = 1 Then
                        LoadSignatories()
                    End If

                    If Request.QueryString("SentTo") <> ddlPreparedBy.SelectedValue Then
                        gvAttachmentDetail.Columns(0).Visible = False
                    End If

                    If Request.QueryString("SentTo") <> User.Identity.Name Then
                        lblAddItem.Visible = False
                        txtItemSearch.Visible = False
                        btnSearchItem.Visible = False
                        btnSubmit.Visible = False
                        AddItems.Visible = False
                        btnPRTemplateClone.Visible = False
                        mp1.Hide()
                        Panl1.Visible = False
                        PanelPRClone.Visible = False
                        mpClone.Hide()
                        btnGeneratePO.Visible = False
                        btnSaveasDraft.Visible = False
                        ddlCERType.Enabled = False
                    Else
                        lblAddItem.Visible = False
                        txtItemSearch.Visible = False
                        btnSearchItem.Visible = False
                        AddItems.Visible = False
                        btnPRTemplateClone.Visible = False
                        mp1.Hide()
                        Panl1.Visible = False
                        PanelPRClone.Visible = False
                        ddlCERType.Enabled = False
                        mpClone.Hide()

                        ''Updated By Zuhair 23-11-2020, Bug Fixed: User Select Perishable Item and Major Group Selected and Items of Same Major Group Will Appear
                        If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList And chkbx_IsPerishable.Checked = True Then
                            SecondLevelCategory.Enabled = False
                            AddItems.Enabled = False
                            Dim rstPerishable As Result = AMRBO.GET_IS_PERECIABLE_ITEM(rdbListedItems.Checked, lblPropertyID.Text, hdnDepartmentCode.Value)
                            HttpContext.Current.Session("Items") = rstPerishable.ResultSet.Tables(1)
                        End If

                    End If

                Else
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = rst.Message
                End If
                Dim rst1 As Result = AMRBO.GetExistsUserInApprovalWorkflowSetup(lblPropertyID.Text, rdbListedItems.Checked, rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, AppUtility.GetEmployeeID, ViewState("AMRID"), ViewState("PreparedByID").ToString)
                btnCalculateTotalPrice.Visible = False


                If (User.Identity.Name = ViewState("PreparedByID").ToString) Then

                    lblAddItem.Visible = False
                    txtItemSearch.Visible = False
                    btnSearchItem.Visible = False
                    btnCalculateTotalPrice.Visible = False
                    mp1.Hide()
                    mpClone.Hide()
                    AddItems.Visible = False
                    If ddlCERType.SelectedIndex = 0 Then
                        ddlCERType.Enabled = True
                        rfvddlCERType.Enabled = True
                    End If

                    Panl1.Visible = False
                    PanelPRClone.Visible = False

                    ''Updated By Zuhair 23-11-2020, Bug Fixed: User Select Perishable Item and Major Group Selected and Items of Same Major Group Will Appear
                    If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList And chkbx_IsPerishable.Checked = True Then
                        SecondLevelCategory.Enabled = False
                        AddItems.Enabled = False
                        Dim rstPerishable As Result = AMRBO.GET_IS_PERECIABLE_ITEM(rdbListedItems.Checked, lblPropertyID.Text, hdnDepartmentCode.Value)
                        HttpContext.Current.Session("Items") = rstPerishable.ResultSet.Tables(1)
                    End If

                End If

                If User.Identity.Name = ViewState("PreparedByID").ToString And IsthislastApproval.Checked = False And rst1.ResultSet.Tables(1).Rows(0)("forupdate") = 1 And Request.QueryString("SentTo") = User.Identity.Name Then

                    lblAddItem.Visible = True
                    txtItemSearch.Visible = True
                    btnSearchItem.Visible = True
                    btnSubmit.Visible = True
                    btnSaveasDraft.Visible = True
                    btnApproved.Visible = False
                    btnDisApproved.Visible = False
                    btnSentBack.Visible = False
                    btnGeneratePO.Visible = False
                    lblComment.Visible = True
                    lblCommentValidatorSign.Visible = True
                    txtSendingReason.Visible = True
                    AddItems.Visible = True
                    Panl1.Visible = True
                    btnSentBackToIntitaor.Visible = False
                    btnCalculateTotalPrice.Visible = True

                    ''Updated By Zuhair 23-11-2020, Bug Fixed: User Select Perishable Item and Major Group Selected and Items of Same Major Group Will Appear
                    If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList And chkbx_IsPerishable.Checked = True Then
                        SecondLevelCategory.Enabled = False
                        AddItems.Enabled = False
                        Dim rstPerishable As Result = AMRBO.GET_IS_PERECIABLE_ITEM(rdbListedItems.Checked, lblPropertyID.Text, hdnDepartmentCode.Value)
                        HttpContext.Current.Session("Items") = rstPerishable.ResultSet.Tables(1)
                    End If

                    For Each fdr As GridViewRow In gvItemDetail.Rows

                        Dim Item_ID As Label = DirectCast(fdr.FindControl("lblItemId"), Label)
                        If Not String.IsNullOrWhiteSpace(Item_ID.Text) Then
                            ViewState("ITEMID") += String.Concat(",", Item_ID.Text)
                        End If

                    Next


                ElseIf User.Identity.Name = ViewState("PreparedByID").ToString And IsthislastApproval.Checked = True And Request.QueryString("SentTo") = User.Identity.Name Then

                    lblAddItem.Visible = False
                    txtItemSearch.Visible = False
                    btnSearchItem.Visible = False
                    btnSentBackToIntitaor.Text = " Send Back To Procurement User"
                    lblComment.Visible = True
                    lblCommentValidatorSign.Visible = True
                    txtSendingReason.Visible = True
                    chkbx_SentBackToInitiator.Visible = False
                    lblSentBackToInitiator.Visible = False
                    btnSubmit.Visible = False
                    btnSaveasDraft.Visible = False
                    btnSentBackToIntitaor.Visible = True
                    AddItems.Visible = False
                    Panl1.Visible = False
                    mpClone.Hide()
                    PanelPRClone.Visible = False
                    btnCalculateTotalPrice.Visible = False

                ElseIf User.Identity.Name <> ViewState("PreparedByID").ToString And IsthislastApproval.Checked = True And Request.QueryString("SentTo") = User.Identity.Name Then

                    lblAddItem.Visible = False
                    txtItemSearch.Visible = False
                    btnSearchItem.Visible = False
                    btnSubmit.Visible = False
                    btnSaveasDraft.Visible = False
                    btnGeneratePO.Visible = False
                    lblComment.Visible = False
                    lblCommentValidatorSign.Visible = False
                    txtSendingReason.Visible = False

                    ''Update By Zuhair 23-11-2020, Bug Fixed On PO Generated PO Initiator Resend To Initiator.
                    If rst.ResultSet.Tables(9).Rows(0)("POSDID") <> 0 Then
                        lblSentBackToInitiator.Visible = False
                        chkbx_SentBackToInitiator.Visible = False
                    Else
                        lblSentBackToInitiator.Visible = True
                        chkbx_SentBackToInitiator.Visible = True
                    End If

                    btnSentBackToIntitaor.Visible = False
                    AddItems.Visible = False
                    Panl1.Visible = False
                    mpClone.Hide()
                    PanelPRClone.Visible = False
                    isClosed.Visible = True
                    chkIsClosed.Visible = True

                    If chkIsClosed.Checked = True Then
                        chkIsClosed.Enabled = False
                    Else
                        chkIsClosed.Enabled = True
                    End If

                    btnCalculateTotalPrice.Visible = False

                ElseIf User.Identity.Name <> ViewState("PreparedByID").ToString And IsthislastApproval.Checked = False And rst1.ResultSet.Tables(0).Rows(0)("CheckValueinPRSetup") <> 0 And Me.ApprovalSequence_1.Text = 1 And Request.QueryString("SentTo") = User.Identity.Name Then

                    lblAddItem.Visible = False
                    txtItemSearch.Visible = False
                    btnSearchItem.Visible = False
                    btnSubmit.Visible = False
                    btnSaveasDraft.Visible = False
                    btnApproved.Visible = True
                    btnDisApproved.Visible = True
                    btnSentBack.Visible = True
                    btnGeneratePO.Visible = False
                    lblComment.Visible = True
                    lblCommentValidatorSign.Visible = True
                    txtSendingReason.Visible = True
                    chkbx_SentBackToInitiator.Visible = False
                    lblSentBackToInitiator.Visible = False
                    btnSentBackToIntitaor.Visible = False
                    AddItems.Visible = False
                    Panl1.Visible = False
                    mpClone.Hide()
                    PanelPRClone.Visible = False

                    btnCalculateTotalPrice.Visible = False

                ElseIf User.Identity.Name <> ViewState("PreparedByID").ToString And IsthislastApproval.Checked = False And rst1.ResultSet.Tables(0).Rows(0)("CheckValueinPRSetup") <> 0 And Me.ApprovalSequence_1.Text <> 1 Then

                End If

                ddlPRType.Enabled = False


                Dim CurrentUser As Result = AMRBO.GetApprovalSequenceAftertheApproval(lblPropertyID.Text.Trim, rdbListedItems.Checked, Me.rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, Convert.ToDouble(ViewState("TotalPrice")), ApprovalSequence_1.Text, IIf(SecondLevelCategory.SelectedValue = "", 0, SecondLevelCategory.SelectedValue)) '' get current level user and working for PM approval
                If (CurrentUser.ResultSet.Tables(0).Rows.Count > 0) Then
                    If (CurrentUser.ResultSet.Tables(0).Rows(0)("is_Editable") = True And IsthislastApproval.Checked = False) Then

                        If (rdbListedItems.Checked = False) Then
                            Dim Rest As Result = AMRBO.GetAttachmentPR(ViewState("AMRID"))

                            gvAttachmentDetail.Visible = True
                            gvAttachmentDetail.Enabled = True
                            Me.gvAttachmentDetail.ShowFooter = True
                            Me.gvAttachmentDetail.Columns(5).Visible = True
                            gvAttachmentDetail.Columns(0).Visible = True
                            gvAttachmentDetail.Columns(1).Visible = True
                            gvAttachmentDetail.Visible = True
                            Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = CreateAMRAttachmentDetailTable()
                            Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = Rest.ResultSet.Tables(0)
                            Me.LoadAMRAttachmentDetail(Rest.ResultSet.Tables(0))
                            txtApprovals.Text = "Approve"
                            btnSubmit.Visible = True
                            btnApproved.Visible = False
                            btnDisApproved.Visible = False
                            btnSentBack.Visible = True
                            gvItemDetail.Enabled = True
                            For Each gvr As GridViewRow In gvItemDetail.Rows
                                Dim txtUnitPrice As TextBox = DirectCast(gvr.FindControl("txtUnitPrice"), TextBox)
                                Dim txtItemDescription As TextBox = DirectCast(gvr.FindControl("txtItemDescription"), TextBox)
                                Dim Quanity As TextBox = DirectCast(gvr.FindControl("txtItemQuantityAdd"), TextBox)
                                txtUnitPrice.Enabled = True
                                txtItemDescription.Enabled = False
                                Quanity.Enabled = False
                                btnCalculateTotalPrice.Visible = True
                            Next
                        End If
                    End If
                End If
                ''commented on 22-Sep-22
                ''for CER type selected val
                'Dim cerType As Integer = 0
                'If rst.ResultSet.Tables(0).Columns.Contains("CER_Type_Id") Then
                '    cerType = rst.ResultSet.Tables(0).Rows(0)("CER_Type_Id")
                'End If
                'GetCERType(cerType)
                ''end CER type code
            End If

            ViewState("startRowIndex") = 0
            ViewState("currentPageNumber") = 0
        Else

        End If

    End Sub
    Protected Sub LoadAMRData(ByVal ds As DataSet)

        Dim rst As Result
        If ds.Tables(0).Rows.Count > 0 Then
            ViewState("AMRID") = ds.Tables(0).Rows(0)("Administrative_Material_Requisition_ID")
            Me.rbdisbudgted.Checked = ds.Tables(0).Rows(0)("Is_Budgeted")
            Me.lblBudgeted.Visible = True
            Me.rbdisbudgted.Visible = True
            Me.txtVersion.Text = ds.Tables(0).Rows(0)("Version")
            If (Me.txtVersion.Text > 1) Then
                txtVersion.Visible = True
                lblVersion.Visible = True
            Else
                txtVersion.Visible = False
                lblVersion.Visible = False
            End If
            Me.txtTransactionID.Text = ds.Tables(0).Rows(0)("Transaction_ID")
            Me.txtTransactionDate.Text = Format(ds.Tables(0).Rows(0)("Transaction_Date"), "dd/MM/yyyy")
            Me.ddlPRType.SelectedValue = ds.Tables(0).Rows(0)("AMR_Type_ID")
            ddlExpenseType.SelectedValue = ds.Tables(0).Rows(0)("Expenditure_Type_ID")

            'commented on 22-Sep-22
            'GetCERType()

            'hussain code for cer type 22-Sep-22
            'for CER type selected val

            If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.CER Then
                'hussain ali : code for generating cer type dd
                PopulateCERTypeDD()
                GetCERType(ds.Tables(0).Rows(0)("CER_Type_Id"))
            End If

            'end CER type code

            Me.txtTotalValue.Text = ds.Tables(0).Rows(0)("Total_Price")
            Me.lblGrandtotal.Visible = False
            Me.txtgrandtotal.Visible = False
            Me.txtgrandtotal.Text = ds.Tables(0).Rows(0)("Total_Price")
            Me.ShowGrandTotal.Visible = False
            ShowGrandTotal.Text = String.Format("{0:#,##0.##}", ds.Tables(0).Rows(0)("Total_Price"))
            Me.SecondLevelCategory.SelectedValue = ds.Tables(0).Rows(0)("Category_Id")

            Me.IsthislastApproval.Checked = ds.Tables(0).Rows(0)("Is_last_Approval")
            Me.hdnDepartmentCode.Value = ds.Tables(0).Rows(0)("Department_ID")
            Me.txtDepartment.Text = ds.Tables(0).Rows(0)("Name")
            Me.Prepare_By_Employee_ID.Text = ds.Tables(0).Rows(0)("Prepare_By_Employee_ID")
            Me.chkIsClosed.Checked = ds.Tables(0).Rows(0)("Is_Closed")
            txtComment.Text = ds.Tables(0).Rows(0)("Comment")
            If (IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList) Then
                chkbx_IsPerishable.Visible = True
                chkbx_IsPerishable.Enabled = False
                lblPerishable.Visible = True
                chkbx_IsPerishable.Checked = True
            End If
            If (Me.chkIsClosed.Checked = True) Then
                chkIsClosed.Enabled = False
                chkIsClosed.Visible = True
                isClosed.Visible = True

                If ds.Tables(10).Rows.Count > 0 Then

                    pnlCollapsible_AttachmentClosure.Visible = True
                    pnlCollapsible_AttachmentClosureHeader.Visible = True

                    Session(txtTransactionID.Text.Trim + "ClosureAttachmentDetailTable") = CreateAMRClosureAttachmentDetailTable()

                    Session(txtTransactionID.Text.Trim + "ClosureAttachmentDetailTable") = ds.Tables(10)

                    Me.LoadClosureAMRAttachmentDetail(ds.Tables(10))
                    gvClosureAttachment.FooterRow.Visible = False
                    gvClosureAttachment.Columns(0).Visible = False

                End If


            Else
                chkIsClosed.Enabled = False
                chkIsClosed.Visible = False
                isClosed.Visible = False
            End If
            If Not IsDBNull(ds.Tables(0).Rows(0)("Material_Required_Date")) Then
                Me.txtMaterialRequiredDate.Text = Format(ds.Tables(0).Rows(0)("Material_Required_Date"), "dd/MM/yyyy")
                Me.imgMaterialRequiredDate.Visible = False
                Me.txtMaterialRequiredDate.Enabled = False
            End If

            Me.ddlStatus.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("Status_ID"), 1, ds.Tables(0).Rows(0)("Status_ID"))
            If IsDBNull(ds.Tables(0).Rows(0)("CatalogItem")) = False Then
                If ds.Tables(0).Rows(0)("CatalogItem") = True Then
                    rdbListedItems.Checked = True
                    gvAttachmentDetail.Visible = False

                ElseIf ds.Tables(0).Rows(0)("CatalogItem") = False Then
                    rdbUnListedItems.Checked = True
                    gvAttachmentDetail.Visible = True

                End If
            End If

            Dim CategoryCode As Result

            CategoryCode = AMRBO.GetItemSearchCatNonCat(rdbListedItems.Checked, User.Identity.Name, ds.Tables(0).Rows(0)("Category_Id"))
            HttpContext.Current.Session("Items") = CategoryCode.ResultSet.Tables(0)

            ViewState("StatusID") = Me.ddlStatus.SelectedValue

            If Not IsDBNull(ds.Tables(0).Rows(0)("Prepared_By_ID")) Then

                ViewState("Prepared_ID") = ds.Tables(0).Rows(0)("Prepared_ID")
                ViewState("PreparedByID") = ds.Tables(0).Rows(0)("Prepared_By_ID")
                Me.ddlPreparedBy.Items.Clear()
                Me.ddlPreparedBy.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Prepared_EMP_Name"), ds.Tables(0).Rows(0)("Prepared_By_ID")))
                Me.txtPreparedDate.Text = Format(ds.Tables(0).Rows(0)("Prepared_Date"), "dd/MM/yyyy hh:mm tt")

            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Modified_By_ID")) Then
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
                Me.txtApproved1Date.Visible = True
                Me.ddlIsApproved1.Visible = True
                Me.lblApprovedBy1.Visible = True
                Me.lblApprovedBy1.Text = "Approval 1 By " + ds.Tables(0).Rows(0)("Designation_Approval_1")
            Else
                Me.lblApprovedBy1.Text = "Approval 1 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved2_By_ID")) Then
                Me.ddlApproved2By.Items.Clear()
                Me.ddlApproved2By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved2_EMP_Name"), ds.Tables(0).Rows(0)("Approved2_By_ID")))
                Me.txtApproved2Date.Text = Format(ds.Tables(0).Rows(0)("Approved2_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsddlApproval2.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved2"), "", IIf(ds.Tables(0).Rows(0)("IsApproved2").ToString = "True", 1, 0))
                Me.ddlApproved2By.Visible = True
                Me.txtApproved2Date.Visible = True
                Me.ddlIsddlApproval2.Visible = True
                Me.lblApproval2Df.Visible = True
                Me.lblApproval2Df.Text = "Approval 2 By " + ds.Tables(0).Rows(0)("Designation_Approval_2")
            Else
                Me.lblApproval2Df.Text = "Approval 2 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved3_By_ID")) Then
                Me.ddlApproved3By.Items.Clear()
                Me.ddlApproved3By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved3_EMP_Name"), ds.Tables(0).Rows(0)("Approved3_By_ID")))
                Me.txtApproved3Date.Text = Format(ds.Tables(0).Rows(0)("Approved3_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsddlApproval3.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved3"), "", IIf(ds.Tables(0).Rows(0)("IsApproved3").ToString = "True", 1, 0))
                Me.ddlApproved3By.Visible = True
                Me.txtApproved3Date.Visible = True
                Me.ddlIsddlApproval3.Visible = True
                Me.lblApproval3GM.Visible = True
                Me.lblApproval3GM.Text = "Approval 3 By " + ds.Tables(0).Rows(0)("Designation_Approval_3")
            Else
                Me.lblApproval3GM.Text = "Approval 3 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved4_By_ID")) Then
                Me.ddlApproved4By.Items.Clear()
                Me.ddlApproved4By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved4_EMP_Name"), ds.Tables(0).Rows(0)("Approved4_By_ID")))
                Me.txtApproved4Date.Text = Format(ds.Tables(0).Rows(0)("Approved4_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsddlApproval4.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved4"), "", IIf(ds.Tables(0).Rows(0)("IsApproved4").ToString = "True", 1, 0))
                Me.ddlApproved4By.Visible = True
                Me.txtApproved4Date.Visible = True
                Me.ddlIsddlApproval4.Visible = True
                Me.lblApproval4DFOPS.Visible = True
                Me.lblApproval4DFOPS.Text = "Approval 4 By " + ds.Tables(0).Rows(0)("Designation_Approval_4")
            Else
                Me.lblApproval4DFOPS.Text = "Approval 4 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved5_By_ID")) Then
                Me.ddlApproved5By.Items.Clear()
                Me.ddlApproved5By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved5_EMP_Name"), ds.Tables(0).Rows(0)("Approved5_By_ID")))
                Me.txtApproved5Date.Text = Format(ds.Tables(0).Rows(0)("Approved5_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsddlApproval5.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved5"), "", IIf(ds.Tables(0).Rows(0)("IsApproved5").ToString = "True", 1, 0))
                Me.ddlApproved5By.Visible = True
                Me.txtApproved5Date.Visible = True
                Me.ddlIsddlApproval5.Visible = True
                Me.lblApproval5CorpHOD.Visible = True
                Me.lblApproval5CorpHOD.Text = "Approval 5 By " + ds.Tables(0).Rows(0)("Designation_Approval_5")
            Else
                Me.lblApproval5CorpHOD.Text = "Approval 5 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved6_By_ID")) Then
                Me.ddlApproved6By.Items.Clear()
                Me.ddlApproved6By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved6_EMP_Name"), ds.Tables(0).Rows(0)("Approved6_By_ID")))
                Me.txtApproved6Date.Text = Format(ds.Tables(0).Rows(0)("Approved6_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsddlApproval6.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved6"), "", IIf(ds.Tables(0).Rows(0)("IsApproved6").ToString = "True", 1, 0))
                Me.ddlApproved6By.Visible = True
                Me.txtApproved6Date.Visible = True
                Me.ddlIsddlApproval6.Visible = True
                Me.lblApproval6VPOPS.Visible = True
                Me.lblApproval6VPOPS.Text = "Approval 6 By " + ds.Tables(0).Rows(0)("Designation_Approval_6")
            Else
                Me.lblApproval6VPOPS.Text = "Approval 6 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved7_By_ID")) Then
                Me.ddlApproved7By.Items.Clear()
                Me.ddlApproved7By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved7_EMP_Name"), ds.Tables(0).Rows(0)("Approved7_By_ID")))
                Me.txtApproved7Date.Text = Format(ds.Tables(0).Rows(0)("Approved7_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsddlApproval7.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved7"), "", IIf(ds.Tables(0).Rows(0)("IsApproved7").ToString = "True", 1, 0))
                Me.ddlApproved7By.Visible = True
                Me.txtApproved7Date.Visible = True
                Me.ddlIsddlApproval7.Visible = True
                Me.lblApproved7CFO.Visible = True
                Me.lblApproved7CFO.Text = "Approval 7 By " + ds.Tables(0).Rows(0)("Designation_Approval_7")
            Else
                Me.lblApproved7CFO.Text = "Approval 7 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved8_By_ID")) Then
                Me.ddlApproved8By.Items.Clear()
                Me.ddlApproved8By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved8_EMP_Name"), ds.Tables(0).Rows(0)("Approved8_By_ID")))
                Me.txtApproved8Date.Text = Format(ds.Tables(0).Rows(0)("Approved8_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsddlApproval8.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved8"), "", IIf(ds.Tables(0).Rows(0)("IsApproved8").ToString = "True", 1, 0))
                Me.ddlApproved8By.Visible = True
                Me.txtApproved8Date.Visible = True
                Me.ddlIsddlApproval8.Visible = True
                Me.lblApproved8CFOHD.Visible = True
                Me.lblApproved8CFOHD.Text = "Approval 8 By " + ds.Tables(0).Rows(0)("Designation_Approval_8")
            Else
                Me.lblApproved8CFOHD.Text = "Approval 8 By " + AppUtility.GetEmployeeDesignation()
            End If


            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved9_By_ID")) Then
                Me.ddlApproved9By.Items.Clear()
                Me.ddlApproved9By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved9_EMP_Name"), ds.Tables(0).Rows(0)("Approved9_By_ID")))
                Me.txtApproved9Date.Text = Format(ds.Tables(0).Rows(0)("Approved9_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsddlApproval9.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved9"), "", IIf(ds.Tables(0).Rows(0)("IsApproved9").ToString = "True", 1, 0))
                Me.ddlApproved9By.Visible = True
                Me.txtApproved9Date.Visible = True
                Me.ddlIsddlApproval9.Visible = True
                Me.lblApproved9CFOHD.Visible = True
                Me.lblApproved9CFOHD.Text = "Approval 9 By " + ds.Tables(0).Rows(0)("Designation_Approval_9")
            Else
                Me.lblApproved9CFOHD.Text = "Approval 9 By " + AppUtility.GetEmployeeDesignation()
            End If

            If Not IsDBNull(ds.Tables(0).Rows(0)("Approved10_By_ID")) Then
                Me.ddlApproved10By.Items.Clear()
                Me.ddlApproved10By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved10_EMP_Name"), ds.Tables(0).Rows(0)("Approved10_By_ID")))
                Me.txtApproved10Date.Text = Format(ds.Tables(0).Rows(0)("Approved10_Date"), "dd/MM/yyyy hh:mm tt")
                Me.ddlIsddlApproval10.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved10"), "", IIf(ds.Tables(0).Rows(0)("IsApproved10").ToString = "True", 1, 0))
                Me.ddlApproved10By.Visible = True
                Me.txtApproved10Date.Visible = True
                Me.ddlIsddlApproval10.Visible = True
                Me.lblApproved10FA.Visible = True
                Me.lblApproved10FA.Text = "Approval 10 By " + ds.Tables(0).Rows(0)("Designation_Approval_10")
            Else
                Me.lblApproved10FA.Text = "Approval 10 By " + AppUtility.GetEmployeeDesignation()
            End If

            If AppUtility.SelectedCompanyID = Companies.HHL Then

                If Not IsDBNull(ds.Tables(0).Rows(0)("Approved11_By_ID")) Then
                    Me.ddlApproved11By.Items.Clear()
                    Me.ddlApproved11By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved11_EMP_Name"), ds.Tables(0).Rows(0)("Approved11_By_ID")))
                    Me.txtApproved11Date.Text = Format(ds.Tables(0).Rows(0)("Approved11_Date"), "dd/MM/yyyy hh:mm tt")
                    Me.ddlIsddlApproval11.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved11"), "", IIf(ds.Tables(0).Rows(0)("IsApproved11").ToString = "True", 1, 0))
                    Me.ddlApproved11By.Visible = True
                    Me.txtApproved11Date.Visible = True
                    Me.ddlIsddlApproval11.Visible = True
                    Me.lblApproved11FA.Visible = True
                    Me.lblApproved11FA.Text = "Approval 11 By " + ds.Tables(0).Rows(0)("Designation_Approval_11")
                Else
                    Me.lblApproved11FA.Text = "Approval 11 By " + AppUtility.GetEmployeeDesignation()
                End If

                If Not IsDBNull(ds.Tables(0).Rows(0)("Approved12_By_ID")) Then
                    Me.ddlApproved12By.Items.Clear()
                    Me.ddlApproved12By.Items.Add(New ListItem(ds.Tables(0).Rows(0)("Approved12_EMP_Name"), ds.Tables(0).Rows(0)("Approved12_By_ID")))
                    Me.txtApproved12Date.Text = Format(ds.Tables(0).Rows(0)("Approved12_Date"), "dd/MM/yyyy hh:mm tt")
                    Me.ddlIsddlApproval12.SelectedValue = IIf(ds.Tables(0).Rows(0).IsNull("IsApproved12"), "", IIf(ds.Tables(0).Rows(0)("IsApproved12").ToString = "True", 1, 0))
                    Me.ddlApproved12By.Visible = True
                    Me.txtApproved12Date.Visible = True
                    Me.ddlIsddlApproval12.Visible = True
                    Me.lblApproved12FA.Visible = True
                    Me.lblApproved12FA.Text = "Approval 12 By " + ds.Tables(0).Rows(0)("Designation_Approval_12")
                Else
                    Me.lblApproved12FA.Text = "Approval 12 By " + AppUtility.GetEmployeeDesignation()
                End If
            End If

            If UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanEdit") And User.Identity.Name = Me.ddlPreparedBy.SelectedValue And Me.ddlApproved1By.Items.Count = 0 And Request.QueryString("SentTo") = User.Identity.Name Then

                Me.LoadDetailStartupData()
                Me.gvItemDetail.ShowFooter = True
                Me.gvAttachmentDetail.ShowFooter = True
            Else
                Me.LoadDetailStartupData()
                Me.gvItemDetail.ShowFooter = True
                Me.gvAttachmentDetail.ShowFooter = False
            End If

            ViewState("Item_ID") = ds.Tables(1).Rows(0)("Item_ID").ToString()
            Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = ds.Tables(1)
            rst = Me.AMRBO.LoadItemCostEstimationDetail(ViewState("AMRID"), lblPropertyID.Text, hdnDepartmentCode.Value)
            If ds.Tables(1).Rows.Count = 1 And rst.ResultSet.Tables(0).Rows.Count > 0 Then

                Me.gvItemDetail.ShowFooter = True
                gvItemDetail.DataSource = rst.ResultSet.Tables(0)
                gvItemDetail.DataBind()

                Me.gvItemDetail.FooterRow.Cells(11).Text = "Total"
                Me.gvItemDetail.FooterRow.Cells(11).Font.Bold = True
                Me.gvItemDetail.FooterRow.Cells(11).HorizontalAlign = HorizontalAlign.Right
                Me.gvItemDetail.FooterRow.Cells(13).Text = String.Format("{0:#,##0.##}", Convert.ToInt64(ds.Tables(0).Rows(0)("Total_Price")))
                gvItemDetail.FooterRow.Cells(13).Font.Bold = True
            Else

                Me.LoadAMRItemDetail(rst.ResultSet.Tables(0))

            End If

            If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                Me.LoadItemCostEstimationDetail(rst.ResultSet.Tables(0))

            End If
            For Each gvrItemCost As GridViewRow In gvItemDetail.Rows
                If Not IsDBNull(rst.ResultSet.Tables(0).Rows(Convert.ToInt16(gvrItemCost.DataItemIndex))(7)) Then
                    If rst.ResultSet.Tables(0).Rows(Convert.ToInt16(gvrItemCost.DataItemIndex))(7) = "Non-Budgeted" Then
                        gvrItemCost.Cells(22).ForeColor = System.Drawing.Color.Red
                    End If
                End If
            Next
            Me.gvForwardSummary.Visible = True
            Me.gvForwardSummary.DataSource = ds.Tables(3)
            Me.gvForwardSummary.DataBind()

            Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = CreateAMRAttachmentDetailTable()

            Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = ds.Tables(5)

            Me.LoadAMRAttachmentDetail(ds.Tables(5))

            If ds.Tables(4).Rows.Count > 0 Then
                btnGeneratePO.Visible = False
            End If

            If ds.Tables(8).Rows.Count > 0 Then
                gvPODetail.DataSource = ds.Tables(8)
                gvPODetail.DataBind()
            End If
            Dim rst2 As Result = AMRBO.GetExistsUserInApprovalWorkflowSetup(lblPropertyID.Text, rdbListedItems.Checked, rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, AppUtility.GetEmployeeID, ViewState("AMRID"), User.Identity.Name)

            If (User.Identity.Name = Me.ddlPreparedBy.SelectedValue And rst2.ResultSet.Tables(1).Rows(0)("forupdate") = 1 And Request.QueryString("SentTo") = User.Identity.Name) Then
                If Me.IsthislastApproval.Checked = True Then
                    Me.SetControlsEnableStatus(False)
                    Me.SetSignatoriesEnableStatus(False)
                ElseIf Me.IsthislastApproval.Checked = False Then
                    Me.SetControlsEnableStatus(True)
                    Me.SetSignatoriesEnableStatus(True)
                End If
            Else
                Me.SetControlsEnableStatus(False)
                Me.SetSignatoriesEnableStatus(False)
            End If

            Me.txtMaterialRequiredDate.Enabled = False
            Me.imgMaterialRequiredDate.Visible = False
            Me.ddlExpenseType.Enabled = False

            If rdbUnListedItems.Checked = True Then
                gvAttachmentDetail.Visible = True
                For Each gvr As GridViewRow In gvItemDetail.Rows
                    Dim txtUnitPrice As TextBox = DirectCast(gvr.FindControl("txtUnitPrice"), TextBox)
                    txtUnitPrice.Enabled = True
                Next
            End If
            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = "The record couldn't be fetched!"
            Exit Sub
        End If
    End Sub
    Protected Sub LoadSignatories()
        If UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanEdit") And Request.QueryString("SentTo") = User.Identity.Name Then

            Me.ddlModifiedBy.Items.Clear()
            Me.ddlModifiedBy.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
            Me.txtModifiedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
            Me.ddlModifiedBy.Enabled = True
        End If

        If UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanChangeStatus") Then
            Me.ddlStatus.Enabled = False
        Else
            Me.ddlStatus.Enabled = False
        End If
        Dim rst As Result = AMRBO.GetExistsUserInApprovalWorkflowSetup(lblPropertyID.Text, rdbListedItems.Checked, rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, AppUtility.GetEmployeeID, ViewState("AMRID"), User.Identity.Name)
        If ddlStatus.SelectedValue <> 3 Then

            If (rst.ResultSet.Tables(2).Rows.Count = 0) Then
                Response.Write("<Script Language=JavaScript>alert('You aren't allowed to approve a Purchase Request.')</Script>")
                Response.Write("<Script Language=JavaScript>window.location.href='../../default4.aspx'</Script>")
                Return
            End If

            If Me.ddlApproved1By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove1") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_1()
            ElseIf Me.ddlApproved2By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove2") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinPRSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_2()
            ElseIf Me.ddlApproved3By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove3") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinPRSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_3()
            ElseIf Me.ddlApproved4By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove4") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinPRSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_4()
            ElseIf Me.ddlApproved5By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove5") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinPRSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_5()
            ElseIf Me.ddlApproved6By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove6") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinPRSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_6()
            ElseIf Me.ddlApproved7By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove7") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinPRSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_7()
            ElseIf Me.ddlApproved8By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove8") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinPRSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_8()
            ElseIf Me.ddlApproved9By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove9") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinPRSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_9()
            ElseIf Me.ddlApproved10By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove10") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinPRSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_10()
            ElseIf Me.ddlApproved11By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove11") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinPRSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_11()
            ElseIf Me.ddlApproved12By.Items.Count = 0 And UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanApprove12") And User.Identity.Name = Request.QueryString("SentTo") And IsthislastApproval.Checked = False And rst.ResultSet.Tables(0).Rows(0)("CheckValueinPRSetup") <> 0 And rst.ResultSet.Tables(1).Rows(0)("forupdate") = 0 Then
                EnableNDisableApproval_12()
            Else
                btnSubmit.Visible = False
                Return
            End If

        ElseIf ddlStatus.SelectedValue <> 3 Then
            If UtilityMethods.IsRightAllowed(Session("UserRights"), AMRFormID, "CanChangeStatus") Then
                Me.SetControlsEnableStatus(False)
                Me.ddlStatus.Enabled = False
            Else
                Me.SetControlsEnableStatus(False)
                Me.ddlStatus.Enabled = False
            End If
        Else
            Me.SetControlsEnableStatus(False)
            Me.ddlStatus.Enabled = False
            btnSubmit.Visible = False
        End If
    End Sub
    Private Sub PopulateBusinessObject(ByVal AMRBO As AdministrativeMaterialRequestBusinessObject)

        AMRBO.TransactionDate = GetMDYDate(Me.txtTransactionDate.Text.Trim)
        AMRBO.AMR_Type_ID = Me.ddlPRType.SelectedValue

        If txtMaterialRequiredDate.Text <> "" Then
            AMRBO.MaterialRequiredDate = GetMDYDate(Me.txtMaterialRequiredDate.Text.Trim)
        End If
        If rdbListedItems.Checked = True And rdbUnListedItems.Checked = False Then
            AMRBO.IsCatalogItem = True

        ElseIf rdbListedItems.Checked = False And rdbUnListedItems.Checked = True Then
            AMRBO.IsCatalogItem = False
        End If

        AMRBO.Category_Id = IIf(SecondLevelCategory.SelectedValue = "", -1, SecondLevelCategory.SelectedValue)
        AMRBO.Department_For_Req = hdnDepartmentCode.Value
        If Request.QueryString("OperationMode") = "Add" Then
            AMRBO.PreparedByID = Me.ddlPreparedBy.SelectedValue
            AMRBO.PreparedComment = "" 'Me.txtPreparedComment.Text
            AMRBO.PreparedDate = GetMDYDate(Me.txtPreparedDate.Text)
            AMRBO.StatusID = Me.ddlStatus.SelectedValue
        End If

        If Request.QueryString("OperationMode") = "Edit" Then
            AMRBO.AdministrativeMaterialRequisitionID = ViewState("AMRID")
            AMRBO.TransactionID = Me.txtTransactionID.Text.Trim

            If Me.ddlIsApproved1.SelectedValue = "0" Then
                AMRBO.StatusID = 3
            Else
                AMRBO.StatusID = Me.ddlStatus.SelectedValue
            End If

            If Me.ddlModifiedBy.Items.Count > 0 Then
                AMRBO.ModifiedByID = Me.ddlModifiedBy.SelectedValue
                AMRBO.ModifiedDate = GetMDYDate(Me.txtModifiedDate.Text)
            End If

            If Not ViewState("StatusID") = Me.ddlStatus.SelectedValue Then
                AMRBO.StatusChangedByID = User.Identity.Name
                AMRBO.StatusChangedDate = DateTime.Now

            ElseIf Me.ddlStatusChangedBy.Items.Count > 0 Then
                AMRBO.StatusChangedByID = Me.ddlStatusChangedBy.SelectedValue
                AMRBO.StatusChangedDate = GetMDYDate(Me.txtStatusChangedDate.Text)
            End If

            AMRBO.ApprovalSequence = ApprovalSequence_1.Text.Trim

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
                    ddlIsddlApproval2.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval2.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval2.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval3") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval3.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval3.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval3.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval4") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval4.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval4.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval4.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval5") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval5.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval5.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval5.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval6") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval6.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval6.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval6.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval7") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval7.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval7.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval7.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval8") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval8.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval8.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval8.SelectedValue = 0
                End If
            End If


            If (txthdnApprovalSequence.Text = "Approval9") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval9.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval9.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval9.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval10") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval10.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval10.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval10.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval11") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval11.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval11.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval11.SelectedValue = 0
                End If
            End If

            If (txthdnApprovalSequence.Text = "Approval12") Then

                If btnApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval12.SelectedValue = 1

                ElseIf btnSentBack.Text = txtApprovals.Text Then

                    ddlIsddlApproval12.SelectedValue = 2
                ElseIf btnDisApproved.Text = txtApprovals.Text Then
                    ddlIsddlApproval12.SelectedValue = 0
                End If
            End If

            If ddlIsApproved1.SelectedValue <> "" Then
                If ddlIsApproved1.Enabled = True Then
                    AMRBO.Approved1ByID = Me.ddlApproved1By.SelectedValue
                    AMRBO.Approved1Date = GetMDYDate(Me.txtApproved1Date.Text)
                    AMRBO.Approved1Comment = "" 'Me.txtApproved1Comment.Text 
                    AMRBO.IsApproved1Approved = IIf(ddlIsApproved1.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsApproved1.Enabled = False And ddlApproved1By.Enabled = False Then
                    AMRBO.Approved1ByID = Me.ddlApproved1By.SelectedValue
                    AMRBO.Approved1Date = GetMDYDate(txtApproved1Date.Text)
                    AMRBO.IsApproved1Approved = IIf(Me.ddlIsApproved1.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval2.SelectedValue <> "" Then
                If ddlIsddlApproval2.Enabled = True Then
                    AMRBO.Approved2ByID = Me.ddlApproved2By.SelectedValue
                    AMRBO.Approved2Date = GetMDYDate(Me.txtApproved2Date.Text)
                    AMRBO.Approved2Comment = "" 'Me.txtApproved1Comment.Text
                    AMRBO.IsApproved2Approved = IIf(ddlIsddlApproval2.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval2.Enabled = False And ddlApproved2By.Enabled = False Then
                    AMRBO.Approved2ByID = Me.ddlApproved2By.SelectedValue
                    AMRBO.Approved2Date = GetMDYDate(txtApproved2Date.Text)
                    AMRBO.IsApproved2Approved = IIf(Me.ddlIsddlApproval2.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval3.SelectedValue <> "" Then
                If ddlIsddlApproval3.Enabled = True Then
                    AMRBO.Approved3ByID = Me.ddlApproved3By.SelectedValue
                    AMRBO.Approved3Date = GetMDYDate(Me.txtApproved3Date.Text)
                    AMRBO.Approved3Comment = "" 'Me.txtApproved1Comment.Text
                    AMRBO.IsApproved3Approved = IIf(ddlIsddlApproval3.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval3.Enabled = False And ddlApproved3By.Enabled = False Then
                    AMRBO.Approved3ByID = Me.ddlApproved3By.SelectedValue
                    AMRBO.Approved3Date = GetMDYDate(txtApproved3Date.Text)
                    AMRBO.IsApproved3Approved = IIf(Me.ddlIsddlApproval3.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval4.SelectedValue <> "" Then
                If ddlIsddlApproval4.Enabled = True Then
                    AMRBO.Approved4ByID = Me.ddlApproved4By.SelectedValue
                    AMRBO.Approved4Date = GetMDYDate(Me.txtApproved4Date.Text)
                    AMRBO.Approved4Comment = "" 'Me.txtApproved1Comment.Text
                    AMRBO.IsApproved4Approved = IIf(ddlIsddlApproval4.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval4.Enabled = False And ddlApproved4By.Enabled = False Then
                    AMRBO.Approved4ByID = Me.ddlApproved4By.SelectedValue
                    AMRBO.Approved4Date = GetMDYDate(txtApproved4Date.Text)
                    AMRBO.IsApproved4Approved = IIf(Me.ddlIsddlApproval4.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval5.SelectedValue <> "" Then
                If ddlIsddlApproval5.Enabled = True Then
                    AMRBO.Approved5ByID = Me.ddlApproved5By.SelectedValue
                    AMRBO.Approved5Date = GetMDYDate(Me.txtApproved5Date.Text)
                    AMRBO.Approved5Comment = "" 'Me.txtApproved1Comment.Text
                    AMRBO.IsApproved5Approved = IIf(ddlIsddlApproval5.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval5.Enabled = False And ddlApproved5By.Enabled = False Then
                    AMRBO.Approved5ByID = Me.ddlApproved5By.SelectedValue
                    AMRBO.Approved5Date = GetMDYDate(txtApproved5Date.Text)
                    AMRBO.IsApproved5Approved = IIf(Me.ddlIsddlApproval5.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval6.SelectedValue <> "" Then
                If ddlIsddlApproval6.Enabled = True Then
                    AMRBO.Approved6ByID = Me.ddlApproved6By.SelectedValue
                    AMRBO.Approved6Date = GetMDYDate(Me.txtApproved6Date.Text)
                    AMRBO.Approved6Comment = "" 'Me.txtApproved1Comment.Text
                    AMRBO.IsApproved6Approved = IIf(ddlIsddlApproval6.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval6.Enabled = False And ddlApproved6By.Enabled = False Then
                    AMRBO.Approved6ByID = Me.ddlApproved6By.SelectedValue
                    AMRBO.Approved6Date = GetMDYDate(txtApproved6Date.Text)
                    AMRBO.IsApproved6Approved = IIf(Me.ddlIsddlApproval6.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval7.SelectedValue <> "" Then
                If ddlIsddlApproval7.Enabled = True Then
                    AMRBO.Approved7ByID = Me.ddlApproved7By.SelectedValue
                    AMRBO.Approved7Date = GetMDYDate(Me.txtApproved7Date.Text)
                    AMRBO.Approved7Comment = "" 'Me.txtApproved1Comment.Text
                    AMRBO.IsApproved7Approved = IIf(ddlIsddlApproval7.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval7.Enabled = False And ddlApproved7By.Enabled = False Then
                    AMRBO.Approved7ByID = Me.ddlApproved7By.SelectedValue
                    AMRBO.Approved7Date = GetMDYDate(txtApproved7Date.Text)
                    AMRBO.IsApproved7Approved = IIf(Me.ddlIsddlApproval7.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval8.SelectedValue <> "" Then
                If ddlIsddlApproval8.Enabled = True Then
                    AMRBO.Approved8ByID = Me.ddlApproved8By.SelectedValue
                    AMRBO.Approved8Date = GetMDYDate(Me.txtApproved8Date.Text)
                    AMRBO.Approved8Comment = "" 'Me.txtApproved1Comment.Text
                    AMRBO.IsApproved8Approved = IIf(ddlIsddlApproval8.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval8.Enabled = False And ddlApproved8By.Enabled = False Then
                    AMRBO.Approved8ByID = Me.ddlApproved8By.SelectedValue
                    AMRBO.Approved8Date = GetMDYDate(txtApproved8Date.Text)
                    AMRBO.IsApproved8Approved = IIf(Me.ddlIsddlApproval8.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval9.SelectedValue <> "" Then
                If ddlIsddlApproval9.Enabled = True Then
                    AMRBO.Approved9ByID = Me.ddlApproved9By.SelectedValue
                    AMRBO.Approved9Date = GetMDYDate(Me.txtApproved9Date.Text)
                    AMRBO.Approved9Comment = ""
                    AMRBO.IsApproved9Approved = IIf(ddlIsddlApproval9.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval9.Enabled = False And ddlApproved9By.Enabled = False Then
                    AMRBO.Approved9ByID = Me.ddlApproved9By.SelectedValue
                    AMRBO.Approved9Date = GetMDYDate(txtApproved9Date.Text)
                    AMRBO.IsApproved9Approved = IIf(Me.ddlIsddlApproval9.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval10.SelectedValue <> "" Then
                If ddlIsddlApproval10.Enabled = True Then
                    AMRBO.Approved10ByID = Me.ddlApproved10By.SelectedValue
                    AMRBO.Approved10Date = GetMDYDate(Me.txtApproved10Date.Text)
                    AMRBO.Approved10Comment = ""
                    AMRBO.IsApproved10Approved = IIf(ddlIsddlApproval10.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval10.Enabled = False And ddlApproved10By.Enabled = False Then
                    AMRBO.Approved10ByID = Me.ddlApproved10By.SelectedValue
                    AMRBO.Approved10Date = GetMDYDate(txtApproved10Date.Text)
                    AMRBO.IsApproved10Approved = IIf(Me.ddlIsddlApproval10.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval11.SelectedValue <> "" Then
                If ddlIsddlApproval11.Enabled = True Then
                    AMRBO.Approved11ByID = Me.ddlApproved10By.SelectedValue
                    AMRBO.Approved11Date = GetMDYDate(Me.txtApproved10Date.Text)
                    AMRBO.IsApproved11Approved = IIf(ddlIsddlApproval11.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval11.Enabled = False And ddlApproved11By.Enabled = False Then
                    AMRBO.Approved11ByID = Me.ddlApproved11By.SelectedValue
                    AMRBO.Approved11Date = GetMDYDate(txtApproved11Date.Text)
                    AMRBO.IsApproved11Approved = IIf(Me.ddlIsddlApproval11.SelectedValue = 1, 1, 0)
                End If
            End If

            If ddlIsddlApproval12.SelectedValue <> "" Then
                If ddlIsddlApproval12.Enabled = True Then
                    AMRBO.Approved12ByID = Me.ddlApproved12By.SelectedValue
                    AMRBO.Approved12Date = GetMDYDate(Me.txtApproved12Date.Text)
                    AMRBO.IsApproved12Approved = IIf(ddlIsddlApproval12.SelectedValue = 1, 1, 0)

                ElseIf Me.ddlIsddlApproval12.Enabled = False And ddlApproved12By.Enabled = False Then
                    AMRBO.Approved12ByID = Me.ddlApproved12By.SelectedValue
                    AMRBO.Approved12Date = GetMDYDate(txtApproved12Date.Text)
                    AMRBO.IsApproved12Approved = IIf(Me.ddlIsddlApproval12.SelectedValue = 1, 1, 0)
                End If
            End If

        End If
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
            Dim secondndlevelID As Integer = SecondLevelCategory.SelectedValue
            Dim rst1 As Result = AMRBO.GetCatalogItems(rdbListedItems.Checked, 0, vbNull, secondndlevelID, AMRFormID, Convert.ToInt32(ViewState("startRowIndex")), lblPropertyID.Text, hdnDepartmentCode.Value)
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
            Dim rst1 As Result = AMRBO.GETITEMBYCATEGORY(rdbListedItems.Checked, CategoryID, txtItemsID.Text.Trim, secondndlevelID, lblPropertyID.Text, hdnDepartmentCode.Value, AMRFormID, ViewState("startRowIndex"))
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
        mp1.Show()
    End Sub
    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim rst As Result
        Dim rstSupervisor As Result
        Dim cerType As Integer
        cerType = 0
        Try

            If Request.QueryString("OperationMode") = "Add" Then

                Me.SetMasterValidatorsEnableStatus(True)
                If (chkbx_IsPerishable.Checked = True Or IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList) Then
                    rfvsecondlevel.Enabled = False
                End If

                If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.CER Then
                    rfvddlCERType.Enabled = True
                Else
                    rfvddlCERType.Enabled = False
                End If

                btnSubmit.Enabled = False
                btnSaveasDraft.Enabled = False

                Page.Validate("AddItem")
                If Page.IsValid = True Then

                    Dim isMarketValue As Integer = If((IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList), 1, 0)
                    Dim DuplicateValues As Result = AMRBO.GetDuplicateValues(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), isMarketValue)
                    ' HA condition for checking that if Market type but non-preishable is added in the items
                    If DuplicateValues.IsSuccessful And isMarketValue Then
                        If DuplicateValues.ResultSet.Tables(1).Rows.Count > 0 And (DuplicateValues.ResultSet.Tables(1).Rows(0)("ItemsList").ToString) <> "" Then
                            lblerror.Text = "Only Parishable items can be added. Please remove these items : " + (DuplicateValues.ResultSet.Tables(1).Rows(0)("ItemsList").ToString)
                            lblerror.Focus()
                            Return
                        End If
                    End If
                    If CType(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), DataTable).Rows(0)("Item_ID").ToString = Nothing Or String.IsNullOrEmpty(CType(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), DataTable).Rows(0)("Item_ID").ToString) Then
                        lblerror.Text = "Please add an item to continue."
                        btnSubmit.Enabled = True
                        btnSubmit.Visible = True
                        btnSaveasDraft.Enabled = True
                        btnSaveasDraft.Visible = True
                        Return
                    End If

                    If isCheckedbudgetnnonBudgeted.Text = 1 Then
                        lblerror.Text = "Please note Budget Status should be similar in a PR. Please enter item accordingly to proceed."
                        btnSubmit.Enabled = True
                        btnSubmit.Visible = True
                        btnSaveasDraft.Enabled = True
                        btnSaveasDraft.Visible = True
                        Return
                    End If

                    For Each gvrItemCost As GridViewRow In gvItemDetail.Rows

                        Dim txtItemDescription As TextBox = DirectCast(gvrItemCost.FindControl("txtItemDescription"), TextBox)
                        Dim lblItemName As Label = DirectCast(gvrItemCost.FindControl("lblItemName"), Label)

                        If String.IsNullOrWhiteSpace(txtItemDescription.Text) Then
                            lblerror.Text = "Please add Description / Specification of Item " + lblItemName.Text + "."
                            Return
                        End If

                    Next

                    If DuplicateValues.ResultSet.Tables(0).Rows.Count > 0 Then
                        lblerror.Text = "Duplicate articles have been added wrongly, please enter an article at once."
                        lblerror.Focus()
                        Return

                    Else
                        PopulateBusinessObject(Me.AMRBO)

                        ''Draft Mode Working (Save Mode True Because User Saving & Sending To Approval Authority)
                        AMRBO.IsSaveMode = True
                        AMRBO.IsDraftMode = False

                        rstSupervisor = AMRBO.GetSupervisor(User.Identity.Name)
                        If rstSupervisor.ResultSet.Tables(0).Rows.Count > 0 Then
                            If rstSupervisor.ResultSet.Tables(0).Rows(0)(3).ToString() <> "" And rstSupervisor.ResultSet.Tables(0).Rows(0)(3).ToString() <> Nothing Then
                                txtSendTo.Text = rstSupervisor.ResultSet.Tables(0).Rows(0)(3).ToString()
                                EmailSentToName = rstSupervisor.ResultSet.Tables(0).Rows(0)(2).ToString()
                                EmailRole = "HOD Approval"
                                Routing = "for HOD Approval"
                                PendingActionEmail = "Approval 1"
                                RoutingReason = 1
                                Activity_Type_ID = 1
                            Else

                                lblerror.Text = "P2P ID of next level supervisor is not available or may not be active, hence PR cannot be generated."
                                Exit Sub
                            End If
                        Else
                            lblerror.Text = "P2P Profile of next level supervisor is not available or may not be active, hence PR cannot be generated."
                            Exit Sub
                        End If
                        'hussain code for cer type Aug-22
                        If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.CER And ddlCERType.SelectedValue <> "" Then
                            cerType = ddlCERType.SelectedValue
                        End If

                        rst = Me.AMRBO.InsertRecord(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"), User.Identity.Name, AMRFormID, Me.txtSendTo.Text.Trim, Me.txtSendingReason.Text, RoutingReason, Me.lblPropertyID.Text.Trim, Me.rdbListedItems.Checked, ddlExpenseType.SelectedValue, Me.rbdisbudgted.Checked, txtTotalValue.Text.Trim, Activity_Type_ID, lblDepartmentID.Text, txtComment.Text, cerType)

                        If rst.IsSuccessful Then
                            Dim rst2 As Result = AMRBO.GetAMRTransactionID(rst.Identity, "PR")
                            Dim strTransactionID As String
                            If rst2.IsSuccessful = True Then

                                strTransactionID = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
                                Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                                Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                                path += IIf(companyid = 1, "PSL/AMRAttachment", "HHL/AMRAttachment")
                                Dim line As String = ViewState("str")
                                Dim arr As New List(Of String)
                                Dim i As Integer = 0
                                Dim attachmentdetailid As Integer = 0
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

                            sendMail(rst2.ResultSet.Tables(0).Rows(0)(0).ToString(), lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "C", ApprovalActionTxt, False)
                            RemoveSession()
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + rst2.ResultSet.Tables(0).Rows(0)(0).ToString() + " has been saved successfully and sent to " + rstSupervisor.ResultSet.Tables(0).Rows(0)(2).ToString() + " " + Routing + ".'); window.location.href='../../default4.aspx'", True)
                            Display.Visible = False
                            DisplayApprovalButtons.Visible = False
                        Else
                            Me.lblerror.Visible = True
                            Me.lblerror.Text = rst.Message
                            Return
                        End If
                    End If
                End If
            End If

            If Request.QueryString("OperationMode") = "Edit" Then

                If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.CER And ddlPreparedBy.SelectedValue = Request.QueryString("SentTo") And ddlPreparedBy.SelectedValue = User.Identity.Name Then
                    If ddlCERType.SelectedIndex = 0 Then
                        rfvddlCERType.Enabled = True
                        lblerror.Text = "CER Type is required."
                        Return
                    End If
                End If

                Me.SetMasterValidatorsEnableStatus(True)
                If Page.IsValid = True Then

                    PopulateBusinessObject(Me.AMRBO)

                    AMRBO.IsSaveMode = True
                    AMRBO.IsDraftMode = False

                    Dim isMarketValue As Integer = If((IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList), 1, 0)
                    Dim DuplicateValues As Result = AMRBO.GetDuplicateValues(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), isMarketValue)
                    ' HA condition for checking that if Market type but non-preishable is added in the items
                    If DuplicateValues.IsSuccessful And isMarketValue And txtApprovals.Text <> "Send Back To Initiator" And txtApprovals.Text <> "Disapprove" Then
                        If DuplicateValues.ResultSet.Tables(1).Rows.Count > 0 And (DuplicateValues.ResultSet.Tables(1).Rows(0)("ItemsList").ToString) <> "" Then
                            lblerror.Text = "Only Parishable items can be added. Please remove these items : " + (DuplicateValues.ResultSet.Tables(1).Rows(0)("ItemsList").ToString)
                            lblerror.Focus()
                            Return
                        End If
                    End If

                    Dim DualApprovalCheck As Result
                    Dim PrefixSubString = txtTransactionID.Text.Substring(0, 3)
                    DualApprovalCheck = AMRBO.DualApprovalCheck(txtTransactionID.Text, AMRBO.ApprovalSequence, lblPropertyID.Text, AppUtility.GetEmployeeID)

                    If DualApprovalCheck.ResultSet.Tables(0).Rows(0)("VAL").ToString() = "0" Then
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has already been approved.'); window.location.href='../../default4.aspx'", True)
                        btnSubmit.Visible = False
                        btnSaveasDraft.Visible = False
                        Return
                    End If

                    If CType(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), DataTable).Rows.Count = 0 Then
                        lblerror.Text = "Please calculate value before save."
                        Return
                    End If

                    If CType(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), DataTable).Rows(0)("Item_ID").ToString = Nothing Or String.IsNullOrEmpty(CType(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), DataTable).Rows(0)("Item_ID").ToString) Then
                        lblerror.Text = "Please add an item to continue."
                        Return
                    End If

                    If CType(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), DataTable).Rows(0)("Item_Description").ToString = Nothing Or String.IsNullOrEmpty(CType(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), DataTable).Rows(0)("Item_Description").ToString) Then
                        lblerror.Text = "Please add Description / Specifications to continue."
                        Return
                    End If

                    For Each gvrItemCost As GridViewRow In gvItemDetail.Rows

                        Dim txtItemDescription As TextBox = DirectCast(gvrItemCost.FindControl("txtItemDescription"), TextBox)
                        Dim lblItemName As Label = DirectCast(gvrItemCost.FindControl("lblItemName"), Label)

                        If String.IsNullOrWhiteSpace(txtItemDescription.Text) Then
                            lblerror.Text = "Please add Description / Specification of Item " + lblItemName.Text + "."
                            Return
                        End If

                    Next

                    If (chkIsClosed.Checked = False) Then
                        For Each gvrItemCost As GridViewRow In gvItemDetail.Rows

                            Dim txtItemDescription As TextBox = DirectCast(gvrItemCost.FindControl("txtItemDescription"), TextBox)
                            Dim lblItemName As Label = DirectCast(gvrItemCost.FindControl("lblItemName"), Label)

                            If String.IsNullOrWhiteSpace(txtItemDescription.Text) Then
                                lblerror.Text = "Please add Description / Specification of Item " + lblItemName.Text + "."
                                Return
                            End If

                        Next
                    End If

                    If DuplicateValues.IsSuccessful Then
                        If DuplicateValues.ResultSet.Tables(0).Rows.Count > 0 Then
                            lblerror.Text = "Please select a single item from a single supplier."
                            lblerror.Focus()
                            Return
                        End If
                    End If

                    lblCommentValidatorSign.Text = String.Empty

                    If (chkIsClosed.Checked = True) Then '' Closed PR Working If Procurment Department user PR want to Close''

                        If CType(Session(txtTransactionID.Text.Trim + "ClosureAttachmentDetailTable"), DataTable).Rows(0)("Attachment").ToString = Nothing Or String.IsNullOrEmpty(CType(Session(txtTransactionID.Text.Trim + "ClosureAttachmentDetailTable"), DataTable).Rows(0)("Attachment").ToString) Then
                            lblerror.Text = "Please add a closure attachment to continue."
                            btnSaveasDraft.Visible = False
                            Return
                        End If

                        Dim Closed = Me.AMRBO.UpdatePRClosed(ViewState("AMRID"), AppUtility.GetEmployeeID, chkIsClosed.Checked, Session(txtTransactionID.Text.Trim + "ClosureAttachmentDetailTable"))
                        txtSendTo.Text = Prepare_By_Employee_ID.Text
                        sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Is_Closed_Purchase_Request, False)
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text + " has been closed successfully" + ".'); window.location.href='../../default4.aspx'", True)
                        Display.Visible = False
                        DisplayApprovalButtons.Visible = False
                        Return
                    End If

                    Dim rst2 As Result = AMRBO.GetExistsUserInApprovalWorkflowSetup(lblPropertyID.Text, rdbListedItems.Checked, rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, AppUtility.GetEmployeeID, ViewState("AMRID"), User.Identity.Name)

                    If User.Identity.Name = ViewState("PreparedByID").ToString And rst2.ResultSet.Tables(1).Rows(0)("forupdate") = 1 Then '' Resubmit to Initiator

                        rstSupervisor = AMRBO.GetSupervisor(User.Identity.Name)
                        Dim rstVersion As Result
                        If rstSupervisor.ResultSet.Tables(0).Rows.Count > 0 Then
                            If rstSupervisor.ResultSet.Tables(0).Rows(0)(3).ToString() <> "" And rstSupervisor.ResultSet.Tables(0).Rows(0)(3).ToString() <> Nothing Then
                                txtSendTo.Text = rstSupervisor.ResultSet.Tables(0).Rows(0)(3).ToString()
                                EmailSentToName = rstSupervisor.ResultSet.Tables(0).Rows(0)(2).ToString()
                                EmailRole = "HOD Approval"
                                PendingActionEmail = "Approval 1"
                                Routing = "for HOD Approval"
                                RoutingReason = 1
                                Activity_Type_ID = 16
                            Else

                                lblerror.Text = "P2P ID of next level supervisor is not available or may not be active, hence PR cannot be generated."
                                Exit Sub
                            End If
                        Else
                            lblerror.Text = "P2P Profile of next level supervisor is not available or may not be active, hence PR cannot be generated."
                            Exit Sub
                        End If

                        Dim rst3 As Result = AMRBO.GetAMRTransactionID(AMRBO.AdministrativeMaterialRequisitionID, "PR")
                        Dim strTransactionID As String
                        If rst3.IsSuccessful = True Then

                            strTransactionID = rst3.ResultSet.Tables(0).Rows(0)(0).ToString()
                            Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                            Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                            path += IIf(companyid = 1, "PSL/AMRAttachment", "HHL/AMRAttachment")
                            Dim line As String = ViewState("str")
                            Dim arr As New List(Of String)
                            Dim i As Integer = 0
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

                        rstVersion = Me.AMRBO.UpdateRecordVersion(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"), User.Identity.Name, AMRFormID, Me.txtSendTo.Text.Trim, txtSendingReason.Text, RoutingReason, lblPropertyID.Text.Trim, rdbListedItems.Checked, Me.rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, Me.txtTotalValue.Text, AMRBO.ApprovalSequence, Me.IsthislastApproval.Checked, Activity_Type_ID, txtComment.Text, IIf(ddlCERType.SelectedValue = "", 0, ddlCERType.SelectedValue))

                        If rstVersion.IsSuccessful Then '' PR Update Creator
                            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", ApprovalActionTxt, False)
                            RemoveSession()
                            If Me.IsthislastApproval.Checked = True Then '' re send to procurement department 
                                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to Procurement department.'); window.location.href='../../default4.aspx'", True)
                                Display.Visible = False
                                DisplayApprovalButtons.Visible = False
                            Else '' updated to next level approval
                                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been updated successfully and sent to " + rstSupervisor.ResultSet.Tables(0).Rows(0)(2).ToString() + " " + Routing + ". '); window.location.href='../../default4.aspx'", True)
                                Display.Visible = False
                                DisplayApprovalButtons.Visible = False
                            End If

                            Return
                        Else
                            Me.lblerror.Visible = True
                            Me.lblerror.Text = rstVersion.Message
                            Return
                        End If

                    Else '' For Approval Updated and sent next level

                        Dim LastApproval As Boolean '' checking last approval

                        rst = AMRBO.GetApprovalSequenceAftertheApproval(lblPropertyID.Text.Trim, rdbListedItems.Checked, Me.rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, Convert.ToDouble(ViewState("TotalPrice")), (AMRBO.ApprovalSequence + 1), IIf(SecondLevelCategory.SelectedValue = "", 0, SecondLevelCategory.SelectedValue)) '' Get Next level user 
                        Dim rst1 As Result = AMRBO.GetApprovalSequenceAftertheApproval(lblPropertyID.Text.Trim, rdbListedItems.Checked, Me.rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, Convert.ToDouble(ViewState("TotalPrice")), (AMRBO.ApprovalSequence), IIf(SecondLevelCategory.SelectedValue = "", 0, SecondLevelCategory.SelectedValue)) '' get current level user

                        If (rst1.ResultSet.Tables(0).Rows.Count > 0) Then
                            LastApproval = rst1.ResultSet.Tables(0).Rows(0)(1) '' Set Last Approval into current user
                            EmailLastApproved = LastApproval
                        End If
                        'If (rst.ResultSet.Tables(0).Rows.Count = 0 And LastApproval = False And txtApprovals.Text <> "Send Back To Initiator" And txtApprovals.Text <> "Disapproved") Then '' Check condition for next level user
                        If (rst.ResultSet.Tables(0).Rows.Count = 0 And LastApproval = False And txtApprovals.Text <> "Send Back To Initiator" And txtApprovals.Text <> "Disapprove") Then '' Check condition for next level user ''Changes by Owais
                            lblerror.Text = "Next level approval authority of PR is not defined in PR Workflow Setup, please contact Helpdesk to proceed further."
                            btnApproved.Visible = True
                            btnDisApproved.Visible = True
                            btnSentBack.Visible = True
                            btnSubmit.Visible = False
                            btnSaveasDraft.Visible = False
                            Exit Sub
                        End If

                        rst1 = AMRBO.GetEmployeeForSecondLevelCategory(rdbListedItems.Checked, Me.rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, Convert.ToDouble(ViewState("TotalPrice")), AMRBO.Category_Id, lblPropertyID.Text.Trim)

                        'If ((LastApproval = True Or LastApproval = False) And (rst.ResultSet.Tables(0).Rows.Count = 1 And rst1.ResultSet.Tables(0).Rows.Count = 0 And btnSentBack.Text <> txtApprovals.Text And txtApprovals.Text <> "Disapproved")) Then '' check condition for procurement user
                        If ((LastApproval = True Or LastApproval = False) And (rst.ResultSet.Tables(0).Rows.Count = 1 And rst1.ResultSet.Tables(0).Rows.Count = 0 And btnSentBack.Text <> txtApprovals.Text And txtApprovals.Text <> "Disapprove")) Then '' check condition for procurement user ''Changes by Owais
                            If (rst.ResultSet.Tables(0).Rows.Count = 0 Or rst1.ResultSet.Tables(0).Rows.Count = 0) Then
                                lblerror.Text = "Procurement department user is not defined in Procurement Category Assignment Setup, please contact Helpdesk to proceed further."
                                btnApproved.Visible = True
                                btnDisApproved.Visible = True
                                btnSentBack.Visible = True
                                btnSubmit.Visible = False
                                btnSaveasDraft.Visible = False
                                Exit Sub
                            End If

                        Else '' going for approval
                            Dim Employeename As String
                            Dim Value As Boolean = CheckApprovalHierarchy(txthdnApprovalSequence.Text)
                            If (Value <> False) Then

                                If rdbListedItems.Checked = True Then
                                    Dim rstSuspensionCheck As Result = AMRBO.GetPRSuspendedName(lblPropertyID.Text.Trim(), txtTransactionID.Text.Trim())
                                    If rstSuspensionCheck.ResultSet.Tables(0).Rows(0)(0).ToString() <> String.Empty Then
                                        lblerror.Text = rstSuspensionCheck.ResultSet.Tables(0).Rows(0)(0) + " has been revised in Master Catalogue. Please re-initiate the Purchase Request."
                                        Return
                                    End If
                                End If

                                rst = Me.AMRBO.UpdateRecord(User.Identity.Name, AMRFormID, Me.txtSendTo.Text.Trim, txtSendingReason.Text, RoutingReason, lblPropertyID.Text.Trim, rdbListedItems.Checked, Me.rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, Convert.ToDouble(ViewState("TotalPrice")), AMRBO.ApprovalSequence, LastApproval, Activity_Type_ID, IIf(SecondLevelCategory.SelectedValue = "", 0, SecondLevelCategory.SelectedValue), Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"))
                                txtSendTo.Text = AMRBO.SentToID
                                Dim rstNextLevelUser As Result '' for Approval Users
                                rstNextLevelUser = AMRBO.GetApprovalSequenceAftertheApproval(lblPropertyID.Text, rdbListedItems.Checked, Me.rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, Convert.ToDouble(ViewState("TotalPrice")), (AMRBO.ApprovalSequence + 1), IIf(SecondLevelCategory.SelectedValue = "", 0, SecondLevelCategory.SelectedValue))

                                rst = AMRBO.GetEmployeeForSecondLevelCategory(rdbListedItems.Checked, rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, Convert.ToDouble(ViewState("TotalPrice")), AMRBO.Category_Id, lblPropertyID.Text)
                                If (rst.ResultSet.Tables(0).Rows.Count > 0) Then
                                    Employeename = rst.ResultSet.Tables(0).Rows(0)(2) '' procurement User
                                End If

                                Dim islastApproval As Result
                                islastApproval = AMRBO.GetLastApproval(ViewState("AMRID"))

                                If (islastApproval.ResultSet.Tables(0).Rows(0)(0) = True) Then
                                    RemoveSession()
                                    sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "C", Senttoprocurementuser, islastApproval.ResultSet.Tables(0).Rows(0)(0))
                                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text + " has been saved successfully and sent to " + Employeename + " of Procurement department for Purchase Order generation" + ".'); window.location.href='../../default4.aspx'", True)
                                    Display.Visible = False
                                    DisplayApprovalButtons.Visible = False
                                Else
                                    sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "C", ApprovalActionTxt, False)
                                    IsthislastApproval.Checked = AMRBO.IsLastApproval
                                    If rst.IsSuccessful Then
                                        RemoveSession()
                                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text + " has been saved successfully and sent to " + rstNextLevelUser.ResultSet.Tables(0).Rows(0)(3).ToString + " (" + rstNextLevelUser.ResultSet.Tables(0).Rows(0)(4).ToString + ")" + " " + Routing + ".'); window.location.href='../../default4.aspx'", True)
                                        Display.Visible = False
                                        DisplayApprovalButtons.Visible = False
                                    Else
                                        Me.lblerror.Visible = True
                                        Me.lblerror.Text = rst.Message
                                        Return
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        Catch ex As Exception
            Me.lblerror.Text = ex.ToString
            txtSendTo.Text = ""
        End Try
    End Sub
    Protected Sub btnCalculateTotalPrice_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = CreateAMRItemDetailTable()
        Dim Quantity As String
        Dim Unit_Price As String
        Dim Item_ID As String
        'Dim ItemDesc As String
        'Dim Fix_Asset_Code As String
        Dim TotalValue As Decimal
        'Dim Supplier_Name As String
        'Dim Effective_Date As String
        'Dim Validity_Date As String
        'Dim Supplier_ID As String
        ShowGrandTotal.Visible = False

        For Each gvr As GridViewRow In gvItemDetail.Rows

            Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "AMRItemDetailTable")

            Dim ItemId As Label = DirectCast(gvr.FindControl("lblItemId"), Label)
            Dim Category_ID As Label = DirectCast(gvr.FindControl("lblCategoryID"), Label)
            Dim ItemName As Label = DirectCast(gvr.FindControl("lblItemName"), Label)
            Dim ItemDescription As TextBox = gvr.FindControl("txtItemDescription")
            Dim tQuantityAdd As TextBox = DirectCast(gvr.FindControl("txtItemQuantityAdd"), TextBox)
            Dim UnitPrice As Label = DirectCast(gvr.FindControl("lblunitPrice"), Label)
            Dim unitpriceVal As TextBox = DirectCast(gvr.FindControl("txtUnitPrice"), TextBox)
            Dim txtfixassetcode As TextBox = DirectCast(gvr.FindControl("txtfixassetcode"), TextBox)
            Dim ExpenditureTypeName As Label = DirectCast(gvr.FindControl("lblExpenTypeName"), Label)
            Dim Purpose_ID As DropDownList = DirectCast(gvr.FindControl("ddlPurposeAdd"), DropDownList)
            Dim Expense_Budget_ID As Label = DirectCast(gvr.FindControl("lblExpenseBudgetID"), Label)
            Dim SupplierName As Label = DirectCast(gvr.FindControl("lblSupplierName"), Label)
            Dim EffectiveDate As Label = DirectCast(gvr.FindControl("lblEffectiveDate"), Label)
            Dim ValidityDate As Label = DirectCast(gvr.FindControl("lblValidityDate"), Label)
            Dim SupplierID As Label = DirectCast(gvr.FindControl("lblSupplierID"), Label)
            Dim Catalog_ID As Label = DirectCast(gvr.FindControl("Catalog_ID"), Label)
            Dim Catalog_Item_Detail_ID As Label = DirectCast(gvr.FindControl("Catalog_Item_Detail_ID"), Label)

            If String.IsNullOrWhiteSpace(Category_ID.Text) Then
                lblerror.Text = "Please select and add Item then click Calculate button."
                lblerror.Visible = True
                lblerror.Focus()
                Return
            End If

            Dim dr As DataRow = dt.NewRow()
            If (Expense_Budget_ID.Text = "" Or Expense_Budget_ID.Text = "0") Then
                lblerror.Text = "Please add budget before Calculate value."
                Return
            End If


            For Each gvrItemCost As GridViewRow In gvItemDetail.Rows

                Dim txtItemDescription As TextBox = DirectCast(gvrItemCost.FindControl("txtItemDescription"), TextBox)
                Dim lblItemName As Label = DirectCast(gvrItemCost.FindControl("lblItemName"), Label)

                If tQuantityAdd.Text.Trim <> 0 Then
                    If String.IsNullOrWhiteSpace(txtItemDescription.Text) Then
                        lblerror.Text = "Please add Description / Specification of Item " + lblItemName.Text + "."
                        Return
                    End If
                End If


            Next

            If (tQuantityAdd.Text.Trim <> 0) Then
                lblerror.Text = ""

                Quantity = Quantity + tQuantityAdd.Text.Trim + ","
                If (rdbListedItems.Checked = True) Then
                    'Unit_Price = Unit_Price + UnitPrice.Text.Trim + ","

                    Unit_Price = Unit_Price + unitpriceVal.Text.Trim.Replace(",", "") + ","
                    dr("Estimated_Unit_Price") = UnitPrice.Text.Trim
                    TotalValue += (tQuantityAdd.Text.Trim * UnitPrice.Text.Trim)

                Else

                    Unit_Price = Unit_Price + unitpriceVal.Text.Trim.Replace(",", "") + ","
                    'Unit_Price = Unit_Price + unitpriceVal.Text.Trim + ","
                    dr("Estimated_Unit_Price") = unitpriceVal.Text.Trim
                    TotalValue += (tQuantityAdd.Text.Trim * unitpriceVal.Text.Trim)

                End If

                Item_ID = Item_ID + ItemId.Text.Trim + ","
                'ItemDesc = ItemDesc + ItemDescription.Text.Trim + "=|"
                'Fix_Asset_Code = Fix_Asset_Code + txtfixassetcode.Text.Trim + "=|"
                'Supplier_Name = Supplier_Name + SupplierName.Text.Trim + "=|"
                'Effective_Date = Effective_Date + EffectiveDate.Text.Trim + "=|"
                'Validity_Date = Validity_Date + ValidityDate.Text.Trim + "=|"
                'Supplier_ID = Supplier_ID + SupplierID.Text.Trim + "=|"

                txtTotalValue.Text = TotalValue

                ViewState("Item_ID") = ItemId.Text

                dr("AMR_Item_Detail_ID") = ViewState("AMRItemDetailID") + 1
                dr("Item_ID") = ItemId.Text
                dr("Item_Name") = ItemName.Text
                dr("Item_Description") = ItemDescription.Text
                dr("Quantity") = tQuantityAdd.Text.Trim

                dr("Purpose_ID") = Purpose_ID.SelectedValue
                dr("Tag_Number") = ""
                dr("PervItemID") = 0
                dr("PervItemName") = ""
                dr("DOP") = 0
                dr("PervItemUnitPrice") = 0
                dr("Serial_No") = 0
                dr("Acc_Dep") = ""
                dr("Book_Value") = 0
                dr("Capex_Ref_No") = ""
                dr("Purpose_ID") = Purpose_ID.SelectedValue
                dr("Category_ID") = Category_ID.Text.Trim
                dr("Expense_Budget_ID") = Expense_Budget_ID.Text.Trim
                dr("Fix_Asset_Code") = txtfixassetcode.Text
                dr("Supplier_Name") = SupplierName.Text
                dr("Effective_Date") = EffectiveDate.Text
                dr("Validity_Date") = ValidityDate.Text
                dr("Catalog_ID") = Catalog_ID.Text
                dr("Catalog_Item_Detail_ID") = Catalog_Item_Detail_ID.Text
                dr("Supplier_ID") = SupplierID.Text

                dt.Rows.Add(dr)
                dt.AcceptChanges()
                ViewState("AMRItemDetailID") = ViewState("AMRItemDetailID") + 1
                Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = dt
                CheckCalbtnClick = True

            End If
        Next

        txtgrandtotal.Visible = False
        lblGrandtotal.Visible = False
        ShowGrandTotal.Visible = False
        txtgrandtotal.Text = TotalValue
        ShowGrandTotal.Text = String.Format("{0:#,##0.##}", TotalValue)

        Dim isMarketValue As Integer = If((IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList), 1, 0)
        Dim DuplicateValues As Result = AMRBO.GetDuplicateValues(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), isMarketValue)
        ' HA condition for checking that if Market type but non-preishable is added in the items
        If DuplicateValues.IsSuccessful And isMarketValue Then
            If DuplicateValues.ResultSet.Tables(1).Rows.Count > 0 And (DuplicateValues.ResultSet.Tables(1).Rows(0)("ItemsList").ToString) <> "" Then
                lblerror.Text = "Only Parishable items can be added. Please remove these items : " + (DuplicateValues.ResultSet.Tables(1).Rows(0)("ItemsList").ToString)
                lblerror.Focus()
                Return
            End If
        End If
        '' Duplicate articles have been added wrongly, please enter an article at once.
        If DuplicateValues.IsSuccessful Then
            If DuplicateValues.ResultSet.Tables(0).Rows.Count > 0 Then
                lblerror.Text = "Duplicate articles have been added wrongly, please enter an article at once."
                lblerror.Focus()
                Return
            End If
        End If

        Dim rst1 As Result = AMRBO.GetCostValuationGrid(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), "", lblPropertyID.Text, hdnDepartmentCode.Value)

        IsBudgtedornonBudgeted.Text = rst1.ResultSet.Tables(0).Rows(0)(6)

        ViewState("ITEMID") = Item_ID

        Dim rst2 As Result = AMRBO.GetCostValuationGrid(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), IsBudgtedornonBudgeted.Text, lblPropertyID.Text, hdnDepartmentCode.Value)
        isCheckedbudgetnnonBudgeted.Text = rst2.ResultSet.Tables(0).Rows(0)(10)
        rbdisbudgted.Checked = rst2.ResultSet.Tables(0).Rows(0)(11)

        Me.gvItemDetail.DataSource = rst1.ResultSet.Tables(0)
        Me.gvItemDetail.DataBind()

        For Each gvrItemCost As GridViewRow In gvItemDetail.Rows

            'Dim txtItemDescription As TextBox = DirectCast(gvrItemCost.FindControl("txtItemDescription"), TextBox)
            'Dim lblItemName As Label = DirectCast(gvrItemCost.FindControl("lblItemName"), Label)
            If rst1.ResultSet.Tables(0).Rows(Convert.ToInt16(gvrItemCost.DataItemIndex))(6) = "Non-Budgeted" Then
                gvrItemCost.Cells(22).ForeColor = System.Drawing.Color.Red
            End If

            'If String.IsNullOrWhiteSpace(txtItemDescription.Text) Then
            '    lblerror.Text = "Please add Description / Specification of Item " + lblItemName.Text + "."
            '    Return
            'End If

        Next

        If (rdbListedItems.Checked = False) Then
            For Each gvr As GridViewRow In gvItemDetail.Rows

                Dim unitPrice As TextBox = DirectCast(gvr.FindControl("txtUnitPrice"), TextBox)
                unitPrice.Enabled = True

            Next
        End If

        'Dim rstCapexOpex As Result = AMRBO.GET_SELECTED_ITEM_LIST(rdbListedItems.Checked, ViewState("ITEMID"), ddlExpenseType.SelectedValue, lblPropertyID.Text, hdnDepartmentCode.Value)

        'For Each dr In rstCapexOpex.ResultSet.Tables(0).Rows

        '    Dim rstSetCapexOpexValue As Result = AMRBO.GET_SELECTED_ITEM_LIST(rdbListedItems.Checked, ViewState("ITEMID"), ddlExpenseType.SelectedValue, lblPropertyID.Text, hdnDepartmentCode.Value)
        '    Dim isOpexNCapexItem As Integer = rstSetCapexOpexValue.ResultSet.Tables(0).Rows(0)(43)
        '    isCheckedValueOpexnCapex.Text = isOpexNCapexItem

        'Next

        Dim CurrentUser As Result = AMRBO.GetApprovalSequenceAftertheApproval(lblPropertyID.Text.Trim, rdbListedItems.Checked, Me.rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, Convert.ToDouble(ViewState("TotalPrice")), ApprovalSequence_1.Text, IIf(SecondLevelCategory.SelectedValue = "", 0, SecondLevelCategory.SelectedValue)) '' get current level user and working for PM approval
        If (CurrentUser.ResultSet.Tables(0).Rows.Count > 0) Then
            If (CurrentUser.ResultSet.Tables(0).Rows(0)("is_Editable") = True And IsthislastApproval.Checked = False) Then

                If (rdbListedItems.Checked = False) Then
                    Dim Rest As Result = AMRBO.GetAttachmentPR(ViewState("AMRID"))

                    gvAttachmentDetail.Visible = True
                    gvAttachmentDetail.Enabled = True
                    Me.gvAttachmentDetail.ShowFooter = True
                    Me.gvAttachmentDetail.Columns(5).Visible = True
                    gvAttachmentDetail.Columns(0).Visible = True
                    gvAttachmentDetail.Columns(1).Visible = True
                    gvAttachmentDetail.Visible = True

                    txtApprovals.Text = "Approve"
                    btnSubmit.Visible = True
                    btnApproved.Visible = False
                    btnDisApproved.Visible = False
                    btnSentBack.Visible = True
                    gvItemDetail.Enabled = True
                    For Each gvr As GridViewRow In gvItemDetail.Rows
                        Dim txtUnitPrice As TextBox = DirectCast(gvr.FindControl("txtUnitPrice"), TextBox)
                        Dim txtItemDescription As TextBox = DirectCast(gvr.FindControl("txtItemDescription"), TextBox)
                        Dim Quanity As TextBox = DirectCast(gvr.FindControl("txtItemQuantityAdd"), TextBox)
                        txtUnitPrice.Enabled = True
                        txtItemDescription.Enabled = False
                        Quanity.Enabled = False
                        btnCalculateTotalPrice.Visible = True
                    Next
                End If
            End If
        End If
        ViewState("TotalPrice") = TotalValue
        gvItemDetail.FooterRow.Cells(11).Text = "Total"
        gvItemDetail.FooterRow.Cells(11).Font.Bold = True
        gvItemDetail.FooterRow.Cells(11).HorizontalAlign = HorizontalAlign.Right
        gvItemDetail.FooterRow.Cells(13).Text = String.Format("{0:#,##0.##}", TotalValue)
        gvItemDetail.FooterRow.Cells(13).Font.Bold = True
        lblerror.Text = String.Empty
    End Sub
    Protected Sub gvItemDetail_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs)

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "AMRItemDetailTable")
        'Dim dr() As DataRow = dt.Select("MPR_Item_Detail_ID=" & ViewState("Selected_MPRItemDetailID"))

        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()

        Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = dt
        Me.LoadAMRItemDetail(dt)

        Me.gvItemDetail.Columns(8).Visible = False
        Me.gvItemDetail.Columns(9).Visible = False
        Me.gvItemDetail.Columns(10).Visible = False
        Me.gvItemDetail.Columns(11).Visible = False
        Me.gvItemDetail.Columns(12).Visible = False
        Me.gvItemDetail.Columns(13).Visible = False


        Me.LoadItemCostEstimationDetail(dt)
        Me.txtMaterialRequiredDate.Text = String.Empty

    End Sub
    Public Function CreateAMRAttachmentDetailTable() As DataTable

        Dim dt As New DataTable
        dt.Columns.Add("AMR_Attachment_Detail_ID")
        dt.Columns.Add("AdministrativeMaterialRequisitionID")
        dt.Columns.Add("AMR_Attachment_Type_ID")
        dt.Columns.Add("AMR_Attachment_Type_Name")
        dt.Columns.Add("Attachment")
        dt.Columns.Add("Transaction_ID")
        dt.Columns.Add("Attachment_Ref_No")

        Return dt

    End Function
    Public Function CreateAMRClosureAttachmentDetailTable() As DataTable

        Dim dt As New DataTable
        dt.Columns.Add("AMR_Attachment_Detail_ID")
        dt.Columns.Add("AdministrativeMaterialRequisitionID")
        dt.Columns.Add("AMR_Attachment_Type_ID")
        dt.Columns.Add("AMR_Attachment_Type_Name")
        dt.Columns.Add("Attachment")
        dt.Columns.Add("Transaction_ID")
        dt.Columns.Add("Attachment_Ref_No")

        Return dt

    End Function
    Protected Sub gvAttachmentDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvAttachmentDetail.RowCommand

        Dim fileName As String

        If e.CommandName.Equals("Add") Then

            'hdnAMRAttachment.Value = True

            Dim ddlAMRAttachmentType As DropDownList = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("ddlAMRAttachmentTypeAdd"), DropDownList)
            Dim rfvAMRAttachmentType As RequiredFieldValidator = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("rfvAMRAttachmentTypeAdd"), RequiredFieldValidator)
            rfvAMRAttachmentType.Enabled = True

            Dim fuAttachment As FileUpload = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("fuAttachmentAdd"), FileUpload)
            Dim rfvAttachment As RequiredFieldValidator = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("rfvAttachmentAdd"), RequiredFieldValidator)
            rfvAttachment.Enabled = True

            Dim txtAttachmentRefNo As TextBox = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("txtAttachmentRefNoAdd"), TextBox)
            Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString()

            If Page.IsValid = True Then
                lblerror.Text = String.Empty
                If fuAttachment.HasFile Then
                    Dim filesize = fuAttachment.PostedFile.ContentLength
                    Dim LengthValue As Integer = ConfigurationManager.AppSettings("AttachmentLimits")
                    If filesize <= LengthValue Then
                        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "AttachmentDetailTable")
                        Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                        path += IIf(companyid = 1, "PSL/AMRAttachment", "HHL/AMRAttachment")
                        If Me.gvAttachmentDetail.Rows(0).Visible = False Then
                            dt.Rows.Clear()
                        End If

                        Dim dr As DataRow = dt.NewRow()

                        dr("AMR_Attachment_Detail_ID") = ViewState("AMRAttachmentDetailID") + 1
                        dr("AMR_Attachment_Type_ID") = ddlAMRAttachmentType.SelectedValue
                        dr("AMR_Attachment_Type_Name") = ddlAMRAttachmentType.SelectedItem.Text
                        dr("Attachment_Ref_No") = txtAttachmentRefNo.Text.Trim

                        If fuAttachment.HasFile Then
                            fileName = fuAttachment.FileName
                            If Request.QueryString("OperationMode") = "Edit" Then
                                fileName = String.Concat(txtTransactionID.Text.Trim & "-" & ViewState("AMRAttachmentDetailID") + 1 & "-" & fileName)
                            Else
                                fileName = String.Concat(ViewState("AMRAttachmentDetailID") + 1 & "-" & fileName)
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

                        ViewState("AMRAttachmentDetailID") = ViewState("AMRAttachmentDetailID") + 1
                        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = dt

                        Dim CurrentUser As Result = AMRBO.GetApprovalSequenceAftertheApproval(lblPropertyID.Text.Trim, rdbListedItems.Checked, Me.rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, Convert.ToDouble(ViewState("TotalPrice")), ApprovalSequence_1.Text, IIf(SecondLevelCategory.SelectedValue = String.Empty, 0, SecondLevelCategory.SelectedValue)) '' get current level user and working for PM approval
                        If (CurrentUser.ResultSet.Tables(0).Rows.Count > 0) Then
                            If (CurrentUser.ResultSet.Tables(0).Rows(0)("is_Editable") = True And IsthislastApproval.Checked = False) Then
                                btnSentBack.Visible = True
                            End If
                        End If

                        Me.gvAttachmentDetail.DataSource = dt
                        Me.gvAttachmentDetail.DataBind()
                        Me.lblerror.Text = String.Empty
                    Else
                        Me.lblerror.Text = "File size must be equals or less than 15MB"
                        Exit Sub
                    End If
                Else
                    lblerror.Text = "Please select a file to upload."
                    '' Response.Write("<Script Language=JavaScript>alert('Please select a file to upload!')</Script>")
                    Exit Sub
                End If

            End If
        End If

    End Sub
    Protected Sub gvAttachmentDetail_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles gvAttachmentDetail.RowCancelingEdit
        Me.gvAttachmentDetail.ShowFooter = True
        Me.gvAttachmentDetail.EditIndex = -1
        Me.fillGVAttachmentDetail()

    End Sub
    Protected Sub gvAttachmentDetail_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles gvAttachmentDetail.RowUpdating
        Dim rst As Result

        Dim txtAttachmentRefNo As TextBox = DirectCast(Me.gvAttachmentDetail.Rows(e.RowIndex).FindControl("txtAttachmentRefNoEdit"), TextBox)

        Me.AMRBO.AMRAttachmentDetailID = Me.gvAttachmentDetail.DataKeys(e.RowIndex).Values(0).ToString()
        Me.AMRBO.AdministrativeMaterialRequisitionID = ViewState("AMRID")
        Me.AMRBO.AttachmentRefNo = txtAttachmentRefNo.Text.Trim

        rst = Me.AMRBO.UpdateAttachmentRecord()

        If rst.IsSuccessful Then

            Me.lblerror.Visible = False
            Me.lblerror.Text = ""
            Me.gvAttachmentDetail.ShowFooter = True
            Me.gvAttachmentDetail.EditIndex = -1
            Me.fillGVAttachmentDetail()
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
        End If
    End Sub
    Protected Sub gvAttachmentDetail_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvAttachmentDetail.RowDeleting

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "AttachmentDetailTable")
        Dim companyid = UserProfileInfo.GetProfile.CompanyID.ToString()
        Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
        path += IIf(companyid = 1, "PSL/AMRAttachment", "HHL/AMRAttachment")

        'Dim SaveLocation As String = Server.MapPath("~/Procurement/AMRAttachment/") + dt.Rows(e.RowIndex)("Attachment").ToString
        Dim SaveLocation As String = path & "\" & dt.Rows(e.RowIndex)("Attachment").ToString()
        System.IO.File.Delete(SaveLocation)
        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()

        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = dt
        LoadAMRAttachmentDetail(dt)

    End Sub
    Private Sub sendMail(ByVal TransactionID As String, ByVal txtProperty As String, ByVal txtDepartment As String, ByVal PrType As String, ByVal Expensetype As String, ByVal Request_Type As String, ByVal ApprovalAction As String, ByVal LastApproval As Boolean)
        Try

            Dim Prefix As String = TransactionID.Substring(0, 3)
            If (Prefix = "PSL") Then
                CompanyName = "Pakistan Services Limited"
            Else
                CompanyName = "Hashwani Hotels Limited"
            End If
            Dim IsSuccessfull As Integer
            Dim Catalogue As String
            Dim RoutedName As String
            Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "AMRItemDetailTable")
            Dim TotalPrice As Decimal

            Dim EmailAddress, CcEmail, Subject As String
            CcEmail = ""
            Dim PR_Type As String = TransactionID.Substring(3, 2)
            Dim rst As Result = AMRBO.GetEmailtable(Me.txtSendTo.Text, Prepare_By_Employee_ID.Text, 0, lblPropertyID.Text, PR_Type, txtTransactionID.Text.Trim)
            'If rst.ResultSet.Tables(0).Rows.Count = 0 Or rst.ResultSet.Tables(1).Rows.Count = 0 Then
            '    Me.lblerror.Visible = True
            '    Me.lblerror.Text = "Email Address is not exist."
            '    Exit Sub
            'ElseIf (LastApproval = False) Then

            '    EmailAddress = rst.ResultSet.Tables(0).Rows(0)(0).ToString() ''Get Email of Sendto
            '    RoutedName = rst.ResultSet.Tables(0).Rows(0)(1).ToString() ''Get Email of Sendto
            'Else

            '    EmailAddress = rst.ResultSet.Tables(0).Rows(0)(0).ToString() ''Get Email of Sendto
            '    RoutedName = rst.ResultSet.Tables(0).Rows(0)(1).ToString() ''Get Email of Sendto
            '    CcEmail = rst.ResultSet.Tables(1).Rows(0)(0).ToString()
            'End If

            If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                Me.lblerror.Visible = True
                Me.lblerror.Text = "Email Address is not exist."
                Exit Sub
            ElseIf (LastApproval = False) Then

                EmailAddress = rst.ResultSet.Tables(0).Rows(0)(0).ToString() ''Get Email of Sendto
                RoutedName = rst.ResultSet.Tables(0).Rows(0)(1).ToString() ''Get Email of Sendto
            Else
                If rst.ResultSet.Tables(1).Rows.Count = 0 Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Email Address is not exist."
                    Exit Sub
                End If
                EmailAddress = rst.ResultSet.Tables(0).Rows(0)(0).ToString() ''Get Email of Sendto
                RoutedName = rst.ResultSet.Tables(0).Rows(0)(1).ToString() ''Get Email of Sendto
                CcEmail = rst.ResultSet.Tables(1).Rows(0)(0).ToString()
            End If

            If Me.rbdisbudgted.Checked = True Then
                IsBudgeted = "Yes"

            Else
                IsBudgeted = "No"
            End If

            If Me.rdbListedItems.Checked = True Then
                Catalogue = "Yes"

            Else
                Catalogue = "No"
            End If

            TransactionID = TransactionID
            Subject = Prefix & "-P2P-" & PrType & "-" & TransactionID
            Me.lblerror.Text = ""
            TotalPrice = txtTotalValue.Text
            IsSuccessfull = SendEmailToAllApproval(EmailAddress, Subject, TransactionID, dt, TotalPrice, ApprovalAction, txtProperty, txtDepartment, Catalogue, IsBudgeted, PrType, Expensetype, RoutedName, CcEmail)
            If IsSuccessfull = 1 Then
                AMRBO.InsertEmailLogs(AMRFormID, TransactionID, AppUtility.GetEmployeeID, EmailAddress, "E", "E")
            End If

        Catch ex As Exception

            Me.lblerror.Text = "SMTP problem , email is not sent!"
        End Try

    End Sub

    <System.Web.Script.Services.ScriptMethod>
       <System.Web.Services.WebMethod>
    Public Shared Function GetEmployeeList( _
    ByVal prefixText As String, _
    ByVal count As Integer) As String()
        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("EmployeeList")


        'If dt Is Nothing Then
        '    Dim _obj As New AdministrativeMaterialRequestBusin essObject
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
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("USER_ID") + " | " + dvr.Item("EMP_Name") + " | " + dvr.Item("Designation"), dvr.Item("USER_ID")))
                    'suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("EMP_Name") + " | " + dvr.Item("Designation") + " | " + dvr.Item("Employee_ID") + " | " + dvr.Item("USER_ID"), dvr.Item("USER_ID")))
                    ''suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("EMP_Name") + " | " + dvr.Item("USER_ID") + " | " + dvr.Item("Designation") + " | " + dvr.Item("Department_Name"), dvr.Item("USER_ID")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function
    Protected Sub gvItemDetail_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs)

        If e.Row.RowType = DataControlRowType.DataRow Then
            Dim ddlExpenditureTypeEdit As DropDownList = e.Row.FindControl("ddlExpenditureTypeEdit")
            Dim ddlItemBudgetHeadEdit As DropDownList = e.Row.FindControl("ddlItemBudgetHeadEdit")
            Dim ddlItemDeptEdit As DropDownList = e.Row.FindControl("ddlItemDeptEdit")
            Dim txtItemDescriptionEdit As DropDownList = e.Row.FindControl("txtItemDescriptionEdit")
            Dim txtItemDescriptionAdd As DropDownList = e.Row.FindControl("txtItemDescriptionAdd")

            Dim dr As DataRowView = e.Row.DataItem
            If ddlExpenditureTypeEdit IsNot Nothing Then
                If dr("Expenditure_Type_Id") Is DBNull.Value Then
                    ddlExpenditureTypeEdit.Items.Add(New ListItem("--Select--", String.Empty))

                Else
                    ddlExpenditureTypeEdit.Items.Add(New ListItem(dr("Expenditure_Type_Name"), dr("Expenditure_Type_Id")))
                End If
            End If

            If rdbListedItems.Checked = True Then

                If txtItemDescriptionAdd IsNot Nothing Then

                    txtItemDescriptionAdd.Enabled = False
                End If
            Else
                If txtItemDescriptionAdd IsNot Nothing Then
                    txtItemDescriptionAdd.Enabled = True
                End If

            End If

        End If

    End Sub
    Protected Sub rdbListedItems_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbListedItems.CheckedChanged

        If rdbListedItems.Checked = True Then
            Session("CatalogItem") = 1
            gvAttachmentDetail.Visible = False

        ElseIf rdbListedItems.Checked = False Then
            Session("CatalogItem") = 0
            gvAttachmentDetail.Visible = True

        End If
    End Sub
    Protected Sub rdbUnListedItems_CheckedChanged(sender As Object, e As System.EventArgs) Handles rdbUnListedItems.CheckedChanged

        If rdbUnListedItems.Checked = True Then
            Session("CatalogItem") = 1
            gvAttachmentDetail.Visible = True

        ElseIf rdbUnListedItems.Checked = False Then
            Session("CatalogItem") = 0
            gvAttachmentDetail.Visible = False
        End If
    End Sub
    Protected Sub btnGeneratePO_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Session("AMRTransactionID") = Nothing
        If Session("AMRTransactionID") = Nothing Then
            Session("AMRTransactionID") = txtTransactionID.Text.Trim
            Session("UserType") = "E"
            Response.Redirect("../../Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Add")
            'ScriptManager.RegisterStartupScript(Me.Page, Me.GetType(), New Guid().ToString(), "window.open('../../Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Add ')", True)
        End If

    End Sub
    Protected Sub chkbx_SentBackToInitiator_CheckedChanged(sender As Object, e As EventArgs)
        If chkbx_SentBackToInitiator.Checked = True Then
            lblComment.Visible = True
            lblCommentValidatorSign.Visible = True
            txtSendingReason.Visible = True
            btnSentBackToIntitaor.Visible = True
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            '  chkIsClosed.Checked = False
        ElseIf chkbx_SentBackToInitiator.Checked = False Then
            lblComment.Visible = False
            lblCommentValidatorSign.Visible = False
            txtSendingReason.Visible = False
            btnSentBackToIntitaor.Visible = False
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
        End If

    End Sub
    Protected Sub btnSentBackToIntitaor_Click(sender As Object, e As EventArgs)

        Dim rst As Result
        Dim rst2 As Result
        If (chkbx_SentBackToInitiator.Checked = False) Then
            rst2 = Me.AMRBO.SentBackToInitiatorEmailAddress(chkbx_SentBackToInitiator.Checked, IsthislastApproval.Checked, User.Identity.Name, Convert.ToInt32(ViewState("AMRID")), txtSendingReason.Text)
            If (rst2.ResultSet.Tables(0).Rows.Count > 0) Then

                txtSendTo.Text = rst2.ResultSet.Tables(0).Rows(0)(0)
                rst = Me.AMRBO.SentBackToInitiator(chkbx_SentBackToInitiator.Checked, IsthislastApproval.Checked, User.Identity.Name, Convert.ToInt32(ViewState("AMRID")), txtSendingReason.Text)
                If (rst.IsSuccessful = True) Then

                    sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "C", Senttoprocurementuser, False)
                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text + " has been sent back to " + rst.ResultSet.Tables(0).Rows(0)("UserLevel") + " successfully.'); window.location.href='../../default4.aspx'", True)
                    btnSubmit.Visible = False
                End If
            End If
        Else
            rst = Me.AMRBO.SentBackToInitiator(chkbx_SentBackToInitiator.Checked, IsthislastApproval.Checked, User.Identity.Name, Convert.ToInt32(ViewState("AMRID")), txtSendingReason.Text)
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            If (rst.IsSuccessful = True) Then
                sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "C", Sentbackfromprocurement, False)
                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text + " has been sent back to " + rst.ResultSet.Tables(0).Rows(0)("UserLevel") + " successfully.'); window.location.href='../../default4.aspx'", True)
                btnSubmit.Visible = False
            End If
        End If

    End Sub
    Function sendApprovedEmail(ToEmail As String, subject As String, TransactionID As String, dt As DataTable, TotalPrice As Decimal, ByVal ActionText As String, Optional ByVal CcEmail As String = Nothing) As Integer
        Try
            Dim MailBody(30) As String
            'MailBody(0) = "Dear User"
            ''MailBody(0) = "The following Purchase Request (PR) on UBL P2P Portal has been arrived into your Pending Action for necessary approval and processing: "
            MailBody(0) = ActionText
            MailBody(1) = "PR No.: "
            MailBody(2) = TransactionID

            MailBody(3) = "Budgeted: "
            MailBody(4) = IsBudgeted

            MailBody(5) = "Order For: "
            'MailBody(6) = Me.ddlOrderFor.SelectedItem.Text

            MailBody(7) = "Item: "
            MailBody(8) = dt.Rows(0)("Item_Name")

            MailBody(9) = "Description: "
            MailBody(10) = dt.Rows(0)("Item_Description")

            MailBody(11) = "Quantity: "
            MailBody(12) = dt.Rows(0)("Quantity")

            MailBody(13) = "Unit Price (PKR): "
            MailBody(14) = Math.Round(Convert.ToDecimal(dt.Rows(0)("Estimated_Unit_Price"))).ToString("###,##0.##")

            MailBody(15) = "Total Price (PKR): "
            MailBody(16) = Math.Round(Convert.ToDecimal(TotalPrice)).ToString("###,##0.##")



            If Request.QueryString("OperationMode") = "Add" Then
                MailBody(17) = "Routed to: "
                MailBody(18) = txtSendTo.Text
                MailBody(19) = "Routed to Name: "
                MailBody(20) = EmailSentToName
                MailBody(21) = "Role: "
                MailBody(22) = EmailRole
                MailBody(23) = ""
                MailBody(24) = ""
                MailBody(25) = ""
                MailBody(26) = ""
            ElseIf Request.QueryString("OperationMode") = "Edit" Then
                MailBody(17) = "Routed to: "
                MailBody(18) = txtSendTo.Text
                MailBody(19) = "Routed to Name: "
                MailBody(20) = EmailSentToName
                MailBody(21) = "Role: "
                MailBody(22) = EmailRole
                MailBody(23) = "Approved By: "
                MailBody(24) = User.Identity.Name
                MailBody(25) = "Approver Name: "
                MailBody(26) = AppUtility.GetEmployeeName
            End If

            MailBody(27) = "Comment: "
            MailBody(28) = Me.txtSendingReason.Text
            MailBody(29) = "Please click following link to view details of your Purchase Request:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + " > " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "</a>"
            Dim EmailFormating As EmailFormating = New EmailFormating
            EmailFormating.SendEmail(ToEmail, subject, MailBody, 1, CcEmail)
            Return 1
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Function SendEmailToAllApproval(ToEmail As String, subject As String, TransactionID As String, dt As DataTable, TotalPrice As Decimal, ByVal ActionText As String, ByVal txtProperty As String, ByVal txtDepartment As String, ByVal Catalogue As String, ByVal IsBudgeted As String, ByVal PrType As String, ByVal ExpenseType As String, ByVal RoutedName As String, Optional ByVal CcEmail As String = Nothing) As Integer
        Try
            Dim MailBody(30) As String
            MailBody(0) = ActionText
            MailBody(1) = "PR No."
            MailBody(2) = TransactionID

            MailBody(3) = "Corporate office/Property: "
            MailBody(4) = txtProperty

            MailBody(5) = "Department: "
            MailBody(6) = txtDepartment

            MailBody(7) = "Budgeted: "
            MailBody(8) = IsBudgeted

            MailBody(9) = "PR Type: "
            MailBody(10) = PrType

            MailBody(11) = "Catalogue: "
            MailBody(12) = Catalogue

            MailBody(13) = "Expenditure Type: "
            MailBody(14) = ExpenseType

            MailBody(15) = "Total Price (PKR): "
            MailBody(16) = Math.Round(Convert.ToDecimal(TotalPrice)).ToString("###,##0.##")
            MailBody(17) = "Routed to: "
            MailBody(18) = RoutedName

            MailBody(19) = "Comment: "
            MailBody(20) = Me.txtSendingReason.Text

            MailBody(21) = "Subject:"
            MailBody(22) = txtComment.Text
            MailBody(23) = "Send By: "
            MailBody(24) = User.Identity.Name
            MailBody(25) = "Pending Action: "
            MailBody(26) = PendingActionEmail
            MailBody(27) = ""
            MailBody(28) = ""
            MailBody(29) = "Please click following link to view details of your Purchase Request:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + " > " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "</a>"
            MailBody(30) = CompanyName
            Dim EmailFormating As EmailFormating = New EmailFormating
            EmailFormating.SendEmail(ToEmail, subject, MailBody, 1, CcEmail)
            Return 1
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Protected Sub SendIDCreationEmail(ToEmail As String, subject As String)
        Dim MailBody(19) As String
        MailBody(0) = "Respected Supervisor,"
        MailBody(1) = "Your team member is unable to generate Purchase Request on P2P due to unavailability of your P2P User ID."
        MailBody(2) = ""
        MailBody(3) = "Kindly log a call on http://itsm.ubl.com.pk/ along with the attachment of ID Creation Form and your U-Connect profile snapshot on a word document."
        MailBody(4) = ""
        MailBody(5) = ""
        MailBody(6) = ""
        MailBody(7) = "We are highly obliged for your perseverance."
        MailBody(8) = "Best Regards,"
        MailBody(9) = ""
        Dim EmailFormating As EmailFormating = New EmailFormating
        EmailFormating.SendEmail(ToEmail, subject, MailBody, 6)
        AMRBO.InsertEmailLogs(AMRFormID, "", AppUtility.GetEmployeeID, ToEmail, "E", "E", "Email sent to Supervisour for Account creation")
    End Sub
    Function sendDisApprovedEmail(ToEmail As String, subject As String, TransactionID As String, dt As DataTable, TotalPrice As Decimal, ByVal ActionText As String, Optional ByVal CcEmail As String = Nothing) As Integer
        Try
            Dim MailBody(30) As String
            'MailBody(0) = "Dear User"
            ''MailBody(0) = "The following Purchase Request (PR) on UBL P2P Portal has been arrived into your Pending Action for necessary approval and processing: "
            MailBody(0) = ActionText
            MailBody(1) = "PR No.: "
            MailBody(2) = TransactionID

            MailBody(3) = "Budgeted: "
            MailBody(4) = IsBudgeted

            MailBody(5) = "Order For: "
            ' MailBody(6) = Me.ddlOrderFor.SelectedItem.Text

            MailBody(7) = "Item: "
            MailBody(8) = dt.Rows(0)("Item_Name")

            MailBody(9) = "Description: "
            MailBody(10) = dt.Rows(0)("Item_Description")

            MailBody(11) = "Quantity: "
            MailBody(12) = dt.Rows(0)("Quantity")

            MailBody(13) = "Unit Price (PKR): "
            MailBody(14) = Math.Round(Convert.ToDecimal(dt.Rows(0)("Estimated_Unit_Price"))).ToString("###,##0.##")

            MailBody(15) = "Total Price (PKR): "
            MailBody(16) = Math.Round(Convert.ToDecimal(TotalPrice)).ToString("###,##0.##")

            MailBody(17) = "Routed to: "
            MailBody(18) = txtSendTo.Text
            MailBody(19) = "Routed to Name: "
            MailBody(20) = EmailSentToName
            MailBody(21) = "Role: "
            MailBody(22) = EmailRole
            MailBody(23) = "Disapproved By: "
            MailBody(24) = User.Identity.Name
            MailBody(25) = "Disapprover Name: "
            MailBody(26) = AppUtility.GetEmployeeName

            MailBody(27) = "Comment: "
            MailBody(28) = Me.txtSendingReason.Text
            MailBody(29) = "Please click following link to view details of your Purchase Request:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + " > " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "</a>"
            Dim EmailFormating As EmailFormating = New EmailFormating
            EmailFormating.SendEmail(ToEmail, subject, MailBody, AMRFormID, CcEmail)
            Return 1
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Protected Sub Category_btn_Click1(sender As Object, e As EventArgs)
        ViewState("startRowIndex") = 0
        ViewState("currentPageNumber") = 0
        Dim secondndlevelID As Integer = SecondLevelCategory.SelectedValue
        Dim CategoryID As Integer = IIf(ClientTxt.Text = "", 0, ClientTxt.Text)
        Dim rst1 As Result = AMRBO.GETITEMBYCATEGORY(rdbListedItems.Checked, CategoryID, txtItemsID.Text.Trim, secondndlevelID, lblPropertyID.Text, hdnDepartmentCode.Value, AMRFormID, ViewState("startRowIndex"))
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

        mp1.Show()

    End Sub
    Protected Sub SecondLevelCategory_SelectedIndexChanged(sender As Object, e As EventArgs)

        If SecondLevelCategory.SelectedValue = "" Then
            LoadStartupData(User.Identity.Name.ToString())
            Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = CreateAMRItemDetailTable()

            LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))
            txtItemsID.Text = String.Empty
            ViewState("ITEMID") = String.Empty
            Return
        End If

        Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = CreateAMRItemDetailTable()
        Dim rst As Result = AMRBO.SP_GET_ITEM_DETAIL_BY_CATALOG_N_NON_CATALOG(Request.QueryString("AMRID"), rdbListedItems.Checked, SecondLevelCategory.SelectedValue)

        Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = rst.ResultSet.Tables(0)
        LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))

        gvItemCostEstimation.DataSource = Nothing
        gvItemCostEstimation.DataBind()

        Dim secondndlevelID As Integer = SecondLevelCategory.SelectedValue
        Dim Res As Result = AMRBO.GetCategory(secondndlevelID)
        ListCategorynItem.DataSource = Res.ResultSet.Tables(0)
        ListCategorynItem.DataBind()
        hdnItemID.Value = ""
        txtItemsID.Text = Nothing

        Dim CategoryCode As Result

        CategoryCode = AMRBO.GetItemSearchCatNonCat(rdbListedItems.Checked, User.Identity.Name, secondndlevelID)
        HttpContext.Current.Session("Items") = CategoryCode.ResultSet.Tables(0)

        txtItemsID.Text = String.Empty

        ViewState("ITEMID") = String.Empty

    End Sub

    'Protected Sub SecondLevelCategory_SelectedIndexChanged(sender As Object, e As EventArgs)

    '    If SecondLevelCategory.SelectedValue = "" Then
    '        LoadStartupData(User.Identity.Name.ToString())
    '        Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = CreateAMRItemDetailTable()
    '        'Dim rstVal As Result = AMRBO.SP_GET_ITEM_DETAIL_BY_CATALOG_N_NON_CATALOG(Request.QueryString("AMRID"), rdbListedItems.Checked, SecondLevelCategory.SelectedValue)

    '        'Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = rstVal.ResultSet.Tables(0)
    '        LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))
    '        Return
    '    End If

    '    Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = CreateAMRItemDetailTable()
    '    Dim rst As Result = AMRBO.SP_GET_ITEM_DETAIL_BY_CATALOG_N_NON_CATALOG(Request.QueryString("AMRID"), rdbListedItems.Checked, SecondLevelCategory.SelectedValue)

    '    Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = rst.ResultSet.Tables(0)
    '    LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))

    '    gvItemCostEstimation.DataSource = Nothing
    '    gvItemCostEstimation.DataBind()

    '    Dim secondndlevelID As Integer = SecondLevelCategory.SelectedValue
    '    Dim Res As Result = AMRBO.GetCategory(secondndlevelID)
    '    ListCategorynItem.DataSource = Res.ResultSet.Tables(0)
    '    ListCategorynItem.DataBind()
    '    hdnItemID.Value = ""
    '    txtItemsID.Text = Nothing

    '    Dim CategoryCode As Result
    '    'CategoryCode = AMRBO.GetCategoryIDByItemSearch("", secondndlevelID)
    '    CategoryCode = AMRBO.GetItemSearchCatNonCat(rdbListedItems.Checked, User.Identity.Name, secondndlevelID)
    '    HttpContext.Current.Session("Items") = CategoryCode.ResultSet.Tables(0)


    '    'If Request.QueryString("OperationMode") = "Edit" Then
    '    '    CategoryCode = AMRBO.GetItemSearchCatNonCat(rdbListedItems.Checked, User.Identity.Name, secondndlevelID)
    '    '    HttpContext.Current.Session("Items") = CategoryCode.ResultSet.Tables(0)
    '    'End If

    '    txtItemsID.Text = String.Empty

    '    ViewState("ITEMID") = String.Empty

    'End Sub
    Protected Sub AddItems_Click(sender As Object, e As EventArgs)

        Page.Validate("AddItem")
        If (Page.IsValid = True) Then

            txtItemsID.Text = ViewState("ITEMID")

            ViewState("startRowIndex") = 0
            ViewState("currentPageNumber") = 0

            If SecondLevelCategory.SelectedValue = String.Empty Then
                rfvsecondlevel.Enabled = True
                secondndlevelID = 0
                Return
            Else
                secondndlevelID = SecondLevelCategory.SelectedValue
            End If

            Dim Res As Result = AMRBO.GetCategory(secondndlevelID)
            ListCategorynItem.DataSource = Res.ResultSet.Tables(0)
            ListCategorynItem.DataBind()
            lblsecondlevel_A.Text = Res.ResultSet.Tables(0).Rows(0)(3)
            'Cancel.Visible = False
            Dim rst1 As Result = AMRBO.GetCatalogItems(rdbListedItems.Checked, 0, txtItemsID.Text, secondndlevelID, AMRFormID, Convert.ToInt32(ViewState("startRowIndex")), lblPropertyID.Text, hdnDepartmentCode.Value)

            If rst1.IsSuccessful Then

                btnFirst.Visible = True
                btnPrevious.Visible = True
                btnNext.Visible = True
                btnLast.Visible = True
                lblCurrentPage.Visible = True
                lbltotalPages.Visible = True
                lblPageText1.Visible = True
                lblPageText2.Visible = True
                lblmdynamicChanges.Text = "Most frequently used items"
                chkbx_MostFrequent.Checked = True
                lblcdynamicChanges.Visible = False
                lblmdynamicChanges.Visible = False
                If (rst1.ResultSet.Tables(0).Rows.Count > 0) Then
                    lblsecondlevel_A.Text = rst1.ResultSet.Tables(0).Rows(0)(7)
                End If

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
                mp1.Show()

                Dim rst2 As Result = AMRBO.GetCatalogSearchItem(rdbListedItems.Checked, "-1", secondndlevelID, Convert.ToInt32(lblPropertyID.Text))
                Dim view As DataView = New DataView(rst2.ResultSet.Tables(0))
                Dim distinctValues As DataTable = view.ToTable(True, "Item_ID", "Item_Name")

                HttpContext.Current.Session("Item_Detail") = distinctValues
            End If
        End If

    End Sub
    Protected Sub rdbListedItems_CheckedChanged1(sender As Object, e As EventArgs)

        ' HA market list fix 28-9-22
        If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList Then
            getMarketListItems(True)
        ElseIf IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) <> 0 Then
            getNonMarketListItems(True)
        End If

        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = CreateAMRAttachmentDetailTable()
        Me.LoadAMRAttachmentDetail(Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"))


        Me.gvItemCostEstimation.DataSource = Nothing
        Me.gvItemCostEstimation.DataBind()

        ViewState("ITEMID") = String.Empty
        hdnItemSearch.Value = String.Empty
        txtItemSearch.Text = String.Empty
    End Sub
    Protected Sub rdbUnListedItems_CheckedChanged1(sender As Object, e As EventArgs)

        ' HA market list fix 28-9-22
        If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList Then
            getMarketListItems(True)
        ElseIf IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) <> 0 Then
            getNonMarketListItems(True)
        End If

        Me.gvItemCostEstimation.DataSource = Nothing
        Me.gvItemCostEstimation.DataBind()

        ViewState("ITEMID") = String.Empty
        hdnItemSearch.Value = String.Empty
        txtItemSearch.Text = String.Empty

        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = CreateAMRAttachmentDetailTable()
        Me.LoadAMRAttachmentDetail(Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"))
    End Sub
    Protected Sub AddnClose_Click(sender As Object, e As EventArgs)

        If txtItemsID.Text.Trim = String.Empty Or txtItemsID.Text.Trim = "" Then
            lblerror2.Text = "Please select any item to continue."
            mp1.Show()
        Else
            Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = CreateAMRItemDetailTable()
            ViewState("ITEMID") = txtItemsID.Text
            Dim rst1 As Result = AMRBO.GET_SELECTED_ITEM_LIST(rdbListedItems.Checked, txtItemsID.Text, ddlExpenseType.SelectedValue, lblPropertyID.Text, hdnDepartmentCode.Value, txtSupplierIDs.Text, txtCatalogIDs.Text, txtCatalogItemDetailIDs.Text, 0, ViewState("AMRID"))
            ddlExpenseType.SelectedValue = rst1.ResultSet.Tables(0).Rows(0)(4)
            'hussain code for cer type Aug-22
            GetCERType()

            Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = rst1.ResultSet.Tables(0)
            LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))
            If (rdbListedItems.Checked = False) Then
                For Each gvr As GridViewRow In gvItemDetail.Rows
                    Dim unitPrice As TextBox = DirectCast(gvr.FindControl("txtUnitPrice"), TextBox)
                    unitPrice.Enabled = True
                Next
            End If
            ExpenseType()
            MaterialRequiredDate()
        End If
    End Sub
    Protected Function CheckApprovalHierarchy(ByVal Approval_Req_Type As String) As Boolean
        Dim ReturnedValue As Boolean

        If (txthdnApprovalSequence.Text = "Approval1") Then

            If btnApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval1_ddlIsApproved1_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then
                ReturnedValue = Approval1_ddlIsApproved1_SelectedValue_2()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval1_ddlIsApproved1_SelectedValue_3()
                Return ReturnedValue
            End If

        ElseIf (txthdnApprovalSequence.Text = "Approval2") Then

            If btnApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval2_ddlIsApproved2_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval2_ddlIsApproved2_SelectedValue_3()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then
                ReturnedValue = Approval2_ddlIsApproved2_SelectedValue_2()
                Return ReturnedValue
            End If

        ElseIf (txthdnApprovalSequence.Text = "Approval3") Then

            If btnApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval3_ddlIsApproved3_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval3_ddlIsApproved3_SelectedValue_3()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then
                ReturnedValue = Approval3_ddlIsApproved3_SelectedValue_2()
                Return ReturnedValue

            End If
        ElseIf (txthdnApprovalSequence.Text = "Approval4") Then

            If btnApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval4_ddlIsApproved4_SelectedValue_1()
                Return ReturnedValue
            ElseIf btnDisApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval4_ddlIsApproved4_SelectedValue_3()
                Return ReturnedValue
            ElseIf btnSentBack.Text = txtApprovals.Text Then

                ReturnedValue = Approval4_ddlIsApproved4_SelectedValue_2()
                Return ReturnedValue
            End If
        ElseIf (txthdnApprovalSequence.Text = "Approval5") Then

            If btnApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval5_ddlIsApproved5_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval5_ddlIsApproved5_SelectedValue_3()
                Return ReturnedValue
            ElseIf btnSentBack.Text = txtApprovals.Text Then
                ReturnedValue = Approval5_ddlIsApproved5_SelectedValue_2()
                Return ReturnedValue

            End If
        ElseIf (txthdnApprovalSequence.Text = "Approval6") Then

            If btnApproved.Text = txtApprovals.Text Then
                ReturnedValue = Approval6_ddlIsApproved6_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval6_ddlIsApproved6_SelectedValue_3()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then
                ReturnedValue = Approval6_ddlIsApproved6_SelectedValue_2()
                Return ReturnedValue

            End If

        ElseIf (txthdnApprovalSequence.Text = "Approval7") Then

            If btnApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval7_ddlIsApproved7_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval7_ddlIsApproved7_SelectedValue_3()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then
                ReturnedValue = Approval7_ddlIsApproved7_SelectedValue_2()
                Return ReturnedValue

            End If

        ElseIf (txthdnApprovalSequence.Text = "Approval8") Then

            If btnApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval8_ddlIsApproved8_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval8_ddlIsApproved8_SelectedValue_3()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then

                ReturnedValue = Approval8_ddlIsApproved8_SelectedValue_2()
                Return ReturnedValue

            End If

        ElseIf (txthdnApprovalSequence.Text = "Approval7") Then

            If btnApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval7_ddlIsApproved7_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval7_ddlIsApproved7_SelectedValue_3()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then
                ReturnedValue = Approval7_ddlIsApproved7_SelectedValue_2()
                Return ReturnedValue

            End If

        ElseIf (txthdnApprovalSequence.Text = "Approval8") Then

            If btnApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval8_ddlIsApproved8_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval8_ddlIsApproved8_SelectedValue_3()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then

                ReturnedValue = Approval8_ddlIsApproved8_SelectedValue_2()
                Return ReturnedValue

            End If

        ElseIf (txthdnApprovalSequence.Text = "Approval9") Then

            If btnApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval9_ddlIsApproved9_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval9_ddlIsApproved9_SelectedValue_3()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then
                ReturnedValue = Approval9_ddlIsApproved9_SelectedValue_2()
                Return ReturnedValue

            End If

        ElseIf (txthdnApprovalSequence.Text = "Approval10") Then

            If btnApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval10_ddlIsApproved10_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval10_ddlIsApproved10_SelectedValue_3()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then

                ReturnedValue = Approval10_ddlIsApproved10_SelectedValue_2()
                Return ReturnedValue

            End If

        ElseIf (txthdnApprovalSequence.Text = "Approval11") Then

            If btnApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval11_ddlIsApproved11_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval11_ddlIsApproved11_SelectedValue_3()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then

                ReturnedValue = Approval11_ddlIsApproved11_SelectedValue_2()
                Return ReturnedValue

            End If

        ElseIf (txthdnApprovalSequence.Text = "Approval12") Then

            If btnApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval12_ddlIsApproved12_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnDisApproved.Text = txtApprovals.Text Then

                ReturnedValue = Approval12_ddlIsApproved12_SelectedValue_3()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then

                ReturnedValue = Approval12_ddlIsApproved12_SelectedValue_2()
                Return ReturnedValue

            End If
        End If

        Return True
    End Function
    Protected Sub RemoveSession() '' Remove All Session Value into All Session Variable

        Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = Nothing
        Session(txtTransactionID.Text.Trim + "Attachments") = Nothing
        Session("ItemCategory") = Nothing
        Session("Purpose") = Nothing
        Session("Dept") = Nothing
        Session("EmployeeName") = Nothing
        Session("ItemsByCategory") = Nothing
        ' sendMail(txtTransactionID.Text)
        Session(txtTransactionID.Text.Trim + "OutSourceServiceDetailTable") = Nothing
        Session(txtTransactionID.Text.Trim + "InvoiceDetailTable") = Nothing

    End Sub
    Protected Sub BtnSearch_Click(sender As Object, e As EventArgs)
        lblmdynamicChanges.Visible = False
        lblcdynamicChanges.Visible = False
        chkbx_MostFrequent.Checked = False
        Dim secondndlevelID As Integer = SecondLevelCategory.SelectedValue
        Dim rst1 As Result = AMRBO.GetCatalogSearchItem(rdbListedItems.Checked, hdnItemID.Value, secondndlevelID, Convert.ToInt32(lblPropertyID.Text))
        CatalogID.DataSource = rst1.ResultSet.Tables(0)
        CatalogID.DataBind()
        mp1.Show()
    End Sub
    Protected Sub chkbx_MostFrequent_CheckedChanged(sender As Object, e As EventArgs)

        If chkbx_MostFrequent.Checked = True Then
            lblmdynamicChanges.Visible = True
            lblmdynamicChanges.Text = "Most frequently used item"
            lblcdynamicChanges.Visible = False
            lblcdynamicChanges.Text = String.Empty

            secondndlevelID = SecondLevelCategory.SelectedValue
            Dim Res As Result = AMRBO.GetCategory(secondndlevelID)
            ListCategorynItem.DataSource = Res.ResultSet.Tables(0)
            ListCategorynItem.DataBind()
            '    txtItemsID.Text = Nothing
            lblsecondlevel_A.Text = Res.ResultSet.Tables(0).Rows(0)(3)
            'Cancel.Visible = False
            Dim rst1 As Result = AMRBO.GetCatalogItems(rdbListedItems.Checked, 0, txtItemsID.Text, secondndlevelID, AMRFormID, Convert.ToInt32(ViewState("startRowIndex")), lblPropertyID.Text, hdnDepartmentCode.Value)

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
                If (rst1.ResultSet.Tables(0).Rows.Count > 0) Then
                    lblsecondlevel_A.Text = rst1.ResultSet.Tables(0).Rows(0)(7)
                End If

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
                mp1.Show()

                Dim rst2 As Result = AMRBO.GetCatalogSearchItem(rdbListedItems.Checked, hdnItemID.Value, secondndlevelID, Convert.ToInt32(lblPropertyID.Text))

                Dim view As DataView = New DataView(rst2.ResultSet.Tables(0))
                Dim distinctValues As DataTable = view.ToTable(True, "Item_ID", "Item_Name")

                HttpContext.Current.Session("Item_Detail") = distinctValues
            End If
        Else
            Me.CatalogID.DataSource = Nothing
            Me.CatalogID.DataBind()
            mp1.Show()
        End If

    End Sub
    Protected Sub btnPRTemplateClone_Click(sender As Object, e As EventArgs)
        rfvsecondlevel.Enabled = False

        'CER type is not required for clone
        rfvddlCERType.Enabled = False

        Page.Validate("AddItem")
        If (Page.IsValid = True) Then
            hdnItemID.Value = String.Empty
            txtPRItemSearch.Text = Nothing
            txtPRItemSearch.Text = String.Empty
            '  PanelPRClone.Visible = True
            If SecondLevelCategory.SelectedValue = String.Empty Then
                secondndlevelID = 0
            Else
                secondndlevelID = SecondLevelCategory.SelectedValue
            End If

            'secondndlevelID = SecondLevelCategory.SelectedValue = "", 
            Dim rst2 As Result = AMRBO.GetItemByPRClone(lblPropertyID.Text, lblDepartmentID.Text)
            HttpContext.Current.Session("Item_Category_Detail") = rst2.ResultSet.Tables(0)

            PanelPRClone.Visible = True
            Dim rst1 As Result = AMRBO.GetSearchItemPRClone(Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(lblDepartmentID.Text), txtPRItemSearch.Text.Trim)

            gvPrClone.DataSource = rst1.ResultSet.Tables(0)
            gvPrClone.DataBind()

            mpClone.Show()

        End If
    End Sub
    Protected Sub btnPrCloneSearch_Click(sender As Object, e As EventArgs) Handles btnPrCloneSearch.Click

        PanelPRClone.Visible = True
        Dim rst1 As Result = AMRBO.GetSearchItemPRClone(Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(lblDepartmentID.Text), txtPRItemSearch.Text.Trim)
        gvPrClone.DataSource = rst1.ResultSet.Tables(0)
        gvPrClone.DataBind()
        mpClone.Show()

    End Sub
    Protected Sub rbdPRIds_CheckedChanged(sender As Object, e As EventArgs)
        Dim selectButton As RadioButton = CType(sender, RadioButton)
        Dim row As GridViewRow = CType(selectButton.Parent.Parent, GridViewRow)
        Dim a As Integer = row.RowIndex
        For Each rw As GridViewRow In gvPrClone.Rows
            If selectButton.Checked Then
                If (rw.RowIndex <> a) Then
                    Dim rd As RadioButton = CType(rw.FindControl("rbdPRIds"), RadioButton)
                    rd.Checked = False
                End If

            End If

        Next
        mpClone.Show()
    End Sub
    Protected Sub btnClone_Click(sender As Object, e As EventArgs)
        If txthdnPRID.Text = "" Or txthdnPRID.Text = Nothing Then
            lblErrorClone.Text = "Select any PR to Clone."
            mpClone.Show()
        Else
            Dim rst As Result
            rst = AMRBO.PRCloneByPRID(Convert.ToInt32(txthdnPRID.Text.Trim))
            txtMaterialRequiredDate.Text = rst.ResultSet.Tables(0).Rows(0)("Material_Required_Date").ToString()
            ViewState("ITEMID") = String.Empty

            'for PR type  (HA)
            If rst.ResultSet.Tables(1).Columns.Contains("AMR_Type_ID") Then
                If rst.ResultSet.Tables(1).Rows(0)("AMR_Type_ID") <> 0 Then

                    Dim selectedVal As Integer = rst.ResultSet.Tables(1).Rows(0)("AMR_Type_ID")
                    'if item not in the list then add it
                    If ddlPRType.Items.FindByValue(selectedVal) Is Nothing Then
                        Dim rst1 As Result = AMRBO.GetPrType(True)
                        ddlPRType.DataSource = rst1.ResultSet.Tables(0)
                        ddlPRType.DataValueField = "AMR_Type_ID"
                        ddlPRType.DataTextField = "AMR_Type_Name"
                        ddlPRType.DataBind()
                    End If

                    ddlPRType.SelectedValue = selectedVal
                    If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.CER Then
                        ddlPRType.Enabled = False
                    End If

                End If
            End If


            If rst.ResultSet.Tables(0).Rows(0)("Is_Catalog") = "Yes" Then
                rdbListedItems.Checked = True
                rdbUnListedItems.Checked = False
            Else
                rdbUnListedItems.Checked = True
                rdbListedItems.Checked = False
            End If

            Dim Category As Result


            'ddlPRType.SelectedValue = rst.ResultSet.Tables(0).Rows(0)("AMR_Type_ID")

            ' Me.ItemType.Text = rst.ResultSet.Tables(1).Rows(0)("ItemType")
            gvItemDetail.DataSource = rst.ResultSet.Tables(1)
            gvItemDetail.DataBind()

            For Each gvrItemID As GridViewRow In gvItemDetail.Rows

                Dim lblItemId As Label = DirectCast(gvrItemID.FindControl("lblItemId"), Label)
                ViewState("ITEMID") += String.Concat(",", lblItemId.Text)

            Next
            Dim PrType As Integer = IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue)
            If (PrType = 10 And PrType <> 0) Then
                SecondLevelCategory.Enabled = False
                AddItems.Enabled = False
                Dim rst1 As Result = AMRBO.GET_SELECTED_ITEM_LIST(rdbListedItems.Checked, ViewState("ITEMID"), ddlExpenseType.SelectedValue, lblPropertyID.Text, hdnDepartmentCode.Value, txtSupplierIDs.Text, txtCatalogIDs.Text, txtCatalogItemDetailIDs.Text, 1, ViewState("AMRID"))
                Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = rst1.ResultSet.Tables(0)
                LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))
                ddlExpenseType.SelectedValue = rst1.ResultSet.Tables(0).Rows(0)(4)
                'hussain code for cer type Aug-22

                'for cer type (HA)
                If rst.ResultSet.Tables(1).Columns.Contains("CER_Type_Id") Then
                    If rst.ResultSet.Tables(1).Rows(0)("CER_Type_Id") <> 0 Then
                        ddlCERType.SelectedValue = rst.ResultSet.Tables(1).Rows(0)("CER_Type_Id")

                    End If
                End If

                GetCERType()

                Dim rst2 As Result = AMRBO.GET_IS_PERECIABLE_ITEM(rdbListedItems.Checked, lblPropertyID.Text, hdnDepartmentCode.Value)
                HttpContext.Current.Session("Items") = rst2.ResultSet.Tables(1)
            ElseIf (PrType <> 0) Then
                SecondLevelCategory.SelectedValue = rst.ResultSet.Tables(0).Rows(0)("Category_ID")
                Category = AMRBO.GetItemSearchCatNonCat(rdbListedItems.Checked, User.Identity.Name, IIf(SecondLevelCategory.SelectedValue = "", 0, SecondLevelCategory.SelectedValue))
                HttpContext.Current.Session("Items") = Category.ResultSet.Tables(0)
                SecondLevelCategory.Enabled = True
                AddItems.Enabled = True
                chkbx_IsPerishable.Visible = False
                lblPerishable.Visible = False
                ddlExpenseType.SelectedValue = rst.ResultSet.Tables(1).Rows(0)("Expenditure_Type_ID")
                'hussain code for cer type Aug-22
                GetCERType()

                chkbx_IsPerishable.Checked = False
                Dim rst1 As Result = AMRBO.GET_SELECTED_ITEM_LIST(rdbListedItems.Checked, ViewState("ITEMID"), ddlExpenseType.SelectedValue, lblPropertyID.Text, hdnDepartmentCode.Value, txtSupplierIDs.Text, txtCatalogIDs.Text, txtCatalogItemDetailIDs.Text, 1, ViewState("AMRID"))
                Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = rst1.ResultSet.Tables(0)
                LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))
            End If

            mpClone.Hide()
            txthdnPRID.Text = ""
            isCheckedValueOpexnCapex.Text = "0"
            isCheckedbudgetnnonBudgeted.Text = "0"

            If (rdbListedItems.Checked = False) Then
                For Each gvr As GridViewRow In gvItemDetail.Rows

                    Dim unitPrice As TextBox = DirectCast(gvr.FindControl("txtUnitPrice"), TextBox)
                    unitPrice.Enabled = True
                Next
            End If

        End If
    End Sub
    Protected Sub txtDepartment_TextChanged(sender As Object, e As EventArgs)
        Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = CreateAMRItemDetailTable()
        LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))
        Me.gvItemCostEstimation.DataSource = Nothing
        Me.gvItemCostEstimation.DataBind()
        ViewState("ITEMID") = Nothing
    End Sub
    Protected Sub chkIsClosed_CheckedChanged(sender As Object, e As EventArgs)
        If (chkIsClosed.Checked = True) Then

            lblComment.Visible = True
            lblCommentValidatorSign.Visible = True
            txtSendingReason.Visible = True
            btnSubmit.Visible = True
            chkbx_SentBackToInitiator.Visible = False
            lblSentBackToInitiator.Visible = False
            btnSentBackToIntitaor.Visible = False
            ''Attachment For PR Closure
            pnlCollapsible_AttachmentClosure.Visible = True
            pnlCollapsible_AttachmentClosureHeader.Visible = True
            Session(txtTransactionID.Text.Trim + "ClosureAttachmentDetailTable") = CreateAMRClosureAttachmentDetailTable()
            Me.LoadClosureAMRAttachmentDetail(Session(txtTransactionID.Text.Trim + "ClosureAttachmentDetailTable"))
            btnSaveasDraft.Visible = False
        Else
            lblComment.Visible = False
            lblCommentValidatorSign.Visible = False
            txtSendingReason.Visible = False
            btnSubmit.Visible = False
            btnSentBackToIntitaor.Visible = False
            chkbx_SentBackToInitiator.Visible = True
            lblSentBackToInitiator.Visible = True
            chkbx_SentBackToInitiator.Checked = False
            ''Attachment For PR Closure
            pnlCollapsible_AttachmentClosure.Visible = False
            pnlCollapsible_AttachmentClosureHeader.Visible = False
            Session(txtTransactionID.Text.Trim + "ClosureAttachmentDetailTable") = CreateAMRClosureAttachmentDetailTable()
            Me.LoadClosureAMRAttachmentDetail(Session(txtTransactionID.Text.Trim + "ClosureAttachmentDetailTable"))
            btnSaveasDraft.Visible = False
        End If

    End Sub
    Protected Sub gvClosureAttachment_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvClosureAttachment.RowDeleting

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "ClosureAttachmentDetailTable")
        Dim companyid = UserProfileInfo.GetProfile.CompanyID.ToString()
        Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
        path += IIf(companyid = 1, "PSL/AMRAttachment", "HHL/AMRAttachment")

        'Dim SaveLocation As String = Server.MapPath("~/Procurement/AMRAttachment/") + dt.Rows(e.RowIndex)("Attachment").ToString
        Dim SaveLocation As String = path & "\" & dt.Rows(e.RowIndex)("Attachment").ToString()
        System.IO.File.Delete(SaveLocation)
        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()

        Session(txtTransactionID.Text.Trim + "ClosureAttachmentDetailTable") = dt
        LoadClosureAMRAttachmentDetail(dt)

    End Sub
    Protected Sub gvClosureAttachment_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvClosureAttachment.RowCommand
        Dim fileName As String

        If e.CommandName.Equals("Add") Then

            'hdnAMRAttachment.Value = True

            Dim ddlAMRAttachmentType As DropDownList = DirectCast(Me.gvClosureAttachment.FooterRow.FindControl("ddlAMRAttachmentTypeAdd"), DropDownList)
            Dim rfvAMRAttachmentType As RequiredFieldValidator = DirectCast(Me.gvClosureAttachment.FooterRow.FindControl("rfvAMRAttachmentTypeAdd"), RequiredFieldValidator)
            rfvAMRAttachmentType.Enabled = True

            Dim fuClosureAttachmentAdd As FileUpload = DirectCast(Me.gvClosureAttachment.FooterRow.FindControl("fuClosureAttachmentAdd"), FileUpload)
            Dim rfvClosureAttachmentAdd As RequiredFieldValidator = DirectCast(Me.gvClosureAttachment.FooterRow.FindControl("rfvClosureAttachmentAdd"), RequiredFieldValidator)
            rfvClosureAttachmentAdd.Enabled = True

            Dim txtAttachmentRefNo As TextBox = DirectCast(Me.gvClosureAttachment.FooterRow.FindControl("txtAttachmentRefNoAdd"), TextBox)
            Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString()

            If Page.IsValid = True Then
                lblerror.Text = String.Empty
                If fuClosureAttachmentAdd.HasFile Then
                    Dim filesize = fuClosureAttachmentAdd.PostedFile.ContentLength
                    Dim LengthValue As Integer = ConfigurationManager.AppSettings("AttachmentLimits")
                    If filesize <= LengthValue Then
                        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "ClosureAttachmentDetailTable")
                        Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                        path += IIf(companyid = 1, "PSL/AMRAttachment", "HHL/AMRAttachment")
                        If Me.gvClosureAttachment.Rows(0).Visible = False Then
                            dt.Rows.Clear()
                        End If

                        Dim dr As DataRow = dt.NewRow()

                        dr("AMR_Attachment_Detail_ID") = ViewState("AMRAttachmentDetailID") + 1
                        dr("AMR_Attachment_Type_ID") = ddlAMRAttachmentType.SelectedValue
                        dr("AMR_Attachment_Type_Name") = ddlAMRAttachmentType.SelectedItem.Text
                        dr("Attachment_Ref_No") = txtAttachmentRefNo.Text.Trim

                        If fuClosureAttachmentAdd.HasFile Then
                            fileName = fuClosureAttachmentAdd.FileName
                            If Request.QueryString("OperationMode") = "Edit" Then
                                fileName = String.Concat(txtTransactionID.Text.Trim & "-" & ViewState("AMRAttachmentDetailID") + 1 & "-" & fileName)
                            Else
                                fileName = String.Concat(ViewState("AMRAttachmentDetailID") + 1 & "-" & fileName)
                            End If
                            If Not Directory.Exists(path) Then
                                Directory.CreateDirectory(path)
                            End If
                            Dim SaveLocation As String = path & "\" & fileName
                            fuClosureAttachmentAdd.PostedFile.SaveAs(SaveLocation)
                            ViewState("str") = ViewState("str") & "," & fileName
                            dr("Attachment") = fileName
                        End If
                        dt.Rows.Add(dr)
                        dt.AcceptChanges()

                        ViewState("AMRAttachmentDetailID") = ViewState("AMRAttachmentDetailID") + 1
                        Session(txtTransactionID.Text.Trim + "ClosureAttachmentDetailTable") = dt

                        Dim CurrentUser As Result = AMRBO.GetApprovalSequenceAftertheApproval(lblPropertyID.Text.Trim, rdbListedItems.Checked, Me.rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, Convert.ToDouble(ViewState("TotalPrice")), ApprovalSequence_1.Text, SecondLevelCategory.SelectedValue) '' get current level user and working for PM approval
                        If (CurrentUser.ResultSet.Tables(0).Rows.Count > 0) Then
                            If (CurrentUser.ResultSet.Tables(0).Rows(0)("is_Editable") = True And IsthislastApproval.Checked = False) Then
                                btnSentBack.Visible = True
                            End If
                        End If

                        Me.gvClosureAttachment.DataSource = dt
                        Me.gvClosureAttachment.DataBind()
                        Me.lblerror.Text = String.Empty
                        btnSaveasDraft.Visible = False
                    Else
                        Me.lblerror.Text = "File size must be equals or less than 15MB"
                        Exit Sub
                    End If
                Else
                    lblerror.Text = "Please select a file to upload."
                    '' Response.Write("<Script Language=JavaScript>alert('Please select a file to upload!')</Script>")
                    Exit Sub
                End If

            End If
        End If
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
        ' Response.Flush()
    End Sub
    Protected Sub btnSearchItem_Click(sender As Object, e As EventArgs)

        If Not String.IsNullOrWhiteSpace(txtItemSearch.Text) Then

            Dim CategoryCode As Result
            Dim Category As Result
            CategoryCode = AMRBO.GetCategoryIDByItemSearch(hdnItemSearch.Value, 0)

            If (txtMaterialRequiredDate.Text = "") Then
                lblerror.Text = "Please select required date."
                Return

            End If

            If (ddlPRType.SelectedValue = "") Then
                lblerror.Text = "Please select PR type."
                Return

            End If
            lblerror.Text = Nothing
            ''Updated By Zuhair 23-11-2020, Bug Fixed: User Select Perishable Item and Major Group Selected and Items of Same Major Group Will Appear.
            If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList Then '' HA perichable check condition removed, to resolve the conflict
                Dim rst1 As Result = AMRBO.GET_IS_PERECIABLE_ITEM(rdbListedItems.Checked, lblPropertyID.Text, hdnDepartmentCode.Value)
                HttpContext.Current.Session("Items") = rst1.ResultSet.Tables(1)
            Else
                SecondLevelCategory.SelectedValue = CategoryCode.ResultSet.Tables(0).Rows(0)("Category_ID").ToString()
                Category = AMRBO.GetItemSearchCatNonCat(rdbListedItems.Checked, User.Identity.Name, IIf(SecondLevelCategory.SelectedValue = "", 0, SecondLevelCategory.SelectedValue))
                HttpContext.Current.Session("Items") = Category.ResultSet.Tables(0)
            End If

            For Each gvr As GridViewRow In gvItemDetail.Rows

                Dim Item_ID As Label = DirectCast(gvr.FindControl("lblItemId"), Label)

                If rdbListedItems.Checked <> True Then
                    If Item_ID.Text <> String.Empty Then
                        If ViewState("ITEMID").ToString().Contains(hdnItemSearch.Value) Then
                            lblerror.Text = "Item already exists."
                            Return
                        End If
                    End If
                End If

                If Not String.IsNullOrWhiteSpace(Item_ID.Text) Then

                    ViewState("ITEMID") += String.Concat(",", hdnItemSearch.Value)
                    Dim rst1 As Result = AMRBO.GET_SELECTED_ITEM_LIST(rdbListedItems.Checked, ViewState("ITEMID"), ddlExpenseType.SelectedValue, lblPropertyID.Text, hdnDepartmentCode.Value, txtSupplierIDs.Text, txtCatalogIDs.Text, txtCatalogItemDetailIDs.Text, 1, ViewState("AMRID"))
                    'fixing the issue where expense type is already locked no need to re change expense type
                    If ddlExpenseType.Enabled Then
                        ddlExpenseType.SelectedValue = rst1.ResultSet.Tables(0).Rows(0)(4)
                        'hussain code for cer type Aug-22
                        GetCERType()
                        'ddlExpenseType_SelectedIndexChanged(sender, New EventArgs())
                    End If

                    txtItemSearch.Text = String.Empty
                    hdnItemSearch.Value = String.Empty
                    Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = rst1.ResultSet.Tables(0)

                    LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))
                    If (rdbListedItems.Checked = False) Then

                        For Each gvrd As GridViewRow In gvItemDetail.Rows

                            Dim unitPrice As TextBox = DirectCast(gvrd.FindControl("txtUnitPrice"), TextBox)
                            unitPrice.Enabled = True
                        Next
                    End If
                    Exit For
                Else
                    ViewState("ITEMID") += String.Concat(",", hdnItemSearch.Value)
                    Dim rst1 As Result = AMRBO.GET_SELECTED_ITEM_LIST(rdbListedItems.Checked, ViewState("ITEMID"), ddlExpenseType.SelectedValue, lblPropertyID.Text, hdnDepartmentCode.Value, txtSupplierIDs.Text, txtCatalogIDs.Text, txtCatalogItemDetailIDs.Text, 1, ViewState("AMRID"))
                    If ddlExpenseType.Enabled Then
                        ddlExpenseType.SelectedValue = rst1.ResultSet.Tables(0).Rows(0)(4)
                        ExpenseType()
                    End If
                    Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = rst1.ResultSet.Tables(0)
                    txtItemSearch.Text = String.Empty
                    hdnItemSearch.Value = String.Empty

                    LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))
                    If (rdbListedItems.Checked = False) Then
                        For Each gvrd As GridViewRow In gvItemDetail.Rows

                            Dim unitPrice As TextBox = DirectCast(gvrd.FindControl("txtUnitPrice"), TextBox)
                            unitPrice.Enabled = True
                        Next
                    End If
                    Exit For
                End If

            Next

        End If

    End Sub
    Protected Sub chkbx_IsPerishable_CheckedChanged(sender As Object, e As EventArgs)
        If chkbx_IsPerishable.Checked = True Then
            AddItems.Enabled = False
            txtItemSearch.Enabled = True
            btnSearchItem.Enabled = True
            SecondLevelCategory.Enabled = False

            Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = CreateAMRItemDetailTable()
            Dim rst1 As Result = AMRBO.GET_IS_PERECIABLE_ITEM(rdbListedItems.Checked, lblPropertyID.Text, hdnDepartmentCode.Value)
            Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = rst1.ResultSet.Tables(0)
            LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))
            ddlExpenseType.SelectedValue = rst1.ResultSet.Tables(0).Rows(0)(4)
            'hussain code for cer type Aug-22
            PopulateCERTypeDD()
            GetCERType()

            HttpContext.Current.Session("Items") = rst1.ResultSet.Tables(1)

            If (rdbListedItems.Checked = False) Then
                For Each gvr As GridViewRow In gvItemDetail.Rows
                    Dim unitPrice As TextBox = DirectCast(gvr.FindControl("txtUnitPrice"), TextBox)
                    Dim Item_ID As Label = DirectCast(gvr.FindControl("lblItemId"), Label)
                    unitPrice.Enabled = True
                    ViewState("ITEMID") += Item_ID.Text + ","
                Next
            End If
        Else
            txtItemSearch.Enabled = True
            btnSearchItem.Enabled = True

            If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList Then
                AddItems.Enabled = False
                SecondLevelCategory.Enabled = False

                ''Show Perishable Items in Search Box
                Dim rst1 As Result = AMRBO.GET_IS_PERECIABLE_ITEM(rdbListedItems.Checked, lblPropertyID.Text, hdnDepartmentCode.Value)
                HttpContext.Current.Session("Items") = rst1.ResultSet.Tables(1)
            Else
                AddItems.Enabled = True
                SecondLevelCategory.Enabled = True
                ''Show Non-Perishable Items in Search Box
                Dim CategoryCode As Result
                CategoryCode = AMRBO.GetItemSearchCatNonCat(rdbListedItems.Checked, User.Identity.Name, IIf(SecondLevelCategory.SelectedValue = "", 0, SecondLevelCategory.SelectedValue))
                HttpContext.Current.Session("Items") = CategoryCode.ResultSet.Tables(0)
            End If

            Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = CreateAMRItemDetailTable()
            LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))

            'If (rdbListedItems.Checked = False) Then
            '    For Each gvr As GridViewRow In gvItemDetail.Rows
            '        Dim unitPrice As TextBox = DirectCast(gvr.FindControl("txtUnitPrice"), TextBox)
            '        unitPrice.Enabled = True
            '    Next
            'End If
        End If

    End Sub
    Protected Sub ddlPRType_SelectedIndexChanged(sender As Object, e As EventArgs)

        If (IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList) Then
            lblPerishable.Visible = True
            chkbx_IsPerishable.Visible = True
            AddItems.Enabled = False
            txtItemSearch.Enabled = True
            btnSearchItem.Enabled = True
            SecondLevelCategory.Enabled = False
            'fixing if there is item already added through capex then unset it (HA)
            unsetAlreadyAddedItems()
            ' end my code fixing
            ''Show Perishable Items in Search Box
            'Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = CreateAMRItemDetailTable()
            Dim rst1 As Result = AMRBO.GET_IS_PERECIABLE_ITEM(rdbListedItems.Checked, lblPropertyID.Text, hdnDepartmentCode.Value)

            HttpContext.Current.Session("Items") = rst1.ResultSet.Tables(1)

        ElseIf IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) <> AMRTypeMaster.MarketList Then

            lblPerishable.Visible = False
            chkbx_IsPerishable.Visible = False
            chkbx_IsPerishable.Checked = False
            AddItems.Enabled = True
            txtItemSearch.Enabled = True
            btnSearchItem.Enabled = True
            SecondLevelCategory.Enabled = True

            Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = CreateAMRItemDetailTable()
            LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))

            ''Show Non Perishable Items in Search Box
            Dim CategoryCode As Result
            CategoryCode = AMRBO.GetItemSearchCatNonCat(rdbListedItems.Checked, User.Identity.Name, IIf(SecondLevelCategory.SelectedValue = "", 0, SecondLevelCategory.SelectedValue))
            HttpContext.Current.Session("Items") = CategoryCode.ResultSet.Tables(0)

        End If
    End Sub
    Sub getNonMarketListItems(Optional isCatalogueChanged As Boolean = False)

        lblPerishable.Visible = False
        chkbx_IsPerishable.Visible = False
        chkbx_IsPerishable.Checked = False
        AddItems.Enabled = True
        txtItemSearch.Enabled = True
        btnSearchItem.Enabled = True
        SecondLevelCategory.Enabled = True

        'Code to generate the grid of items
        Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = CreateAMRItemDetailTable() ' loaded with default value header only
        If isCatalogueChanged And Request.QueryString("AMRID") <> 0 Then
            Dim rst As Result = AMRBO.SP_GET_ITEM_DETAIL_BY_CATALOG_N_NON_CATALOG(Request.QueryString("AMRID"), rdbListedItems.Checked, IIf(SecondLevelCategory.SelectedValue = "", 0, SecondLevelCategory.SelectedValue))

            If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = rst.ResultSet.Tables(0) 'loaded with already added items in the DB
                lblerror.Text = String.Empty
            End If
        End If
        LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))

        ''Show Non Perishable Items in Search Box
        Dim CategoryCode As Result
        CategoryCode = AMRBO.GetItemSearchCatNonCat(rdbListedItems.Checked, User.Identity.Name, IIf(SecondLevelCategory.SelectedValue = "", 0, SecondLevelCategory.SelectedValue))
        HttpContext.Current.Session("Items") = CategoryCode.ResultSet.Tables(0)

    End Sub
    Sub getMarketListItems(Optional isCatalogueChanged As Boolean = False)
        lblPerishable.Visible = True
        chkbx_IsPerishable.Visible = True
        AddItems.Enabled = False
        txtItemSearch.Enabled = True
        btnSearchItem.Enabled = True
        SecondLevelCategory.Enabled = False

        'Code to generate the grid of items
        Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = CreateAMRItemDetailTable() ' loaded with default value header only
        If isCatalogueChanged And Request.QueryString("AMRID") <> 0 Then
            Dim rst As Result = AMRBO.SP_GET_ITEM_DETAIL_BY_CATALOG_N_NON_CATALOG(Request.QueryString("AMRID"), rdbListedItems.Checked, IIf(SecondLevelCategory.SelectedValue = "", 0, SecondLevelCategory.SelectedValue))

            If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = rst.ResultSet.Tables(0) 'loaded with already added items in the DB
                lblerror.Text = String.Empty
            End If
        End If
        LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))


        ''Show Perishable Items in Search Box
        Dim rst1 As Result = AMRBO.GET_IS_PERECIABLE_ITEM(rdbListedItems.Checked, lblPropertyID.Text, hdnDepartmentCode.Value)

        HttpContext.Current.Session("Items") = rst1.ResultSet.Tables(1)
    End Sub

    Protected Sub ddlExpenseType_SelectedIndexChanged(sender As Object, e As EventArgs)
        ExpenseType()
    End Sub
    Private Sub ExpenseType()

        If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList And IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) <> 0 Then
            If String.IsNullOrEmpty(ViewState("ITEMID")) Then
                unsetAlreadyAddedItems()
            End If


        ElseIf IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) <> 0 Then

            If (IIf(ddlExpenseType.SelectedValue = "", 0, ddlExpenseType.SelectedValue) = ExpenditureType.CAPEX) Then

                Dim rst1 As Result = AMRBO.GetPrType(True)
                Me.ddlPRType.DataSource = rst1.ResultSet.Tables(0)
                Me.ddlPRType.DataValueField = "AMR_Type_ID"
                Me.ddlPRType.DataTextField = "AMR_Type_Name"
                Me.ddlPRType.DataBind()
                ddlPRType.Enabled = False
                ddlPRType.SelectedValue = 8

                'hussain ali : code for generating cer type dd
                PopulateCERTypeDD()
                GetCERType() 'hussain code for cer type Aug-22

            Else
                MaterialRequiredDate()
                ''Below Condition is to Hide if Expense Type is Opex While Adding an Item (By Zuhair)
                PopulateCERTypeDD()
                ddlCERType.Visible = False
                ddlCERType.SelectedIndex = 0
                rfvddlCERType.Enabled = False
            End If

            'fixing for additional bug if market list is selected first then it should be reverted to non market list (HA)
            If lblPerishable.Visible And IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) <> AMRTypeMaster.MarketList Then
                getNonMarketListItems()
            End If

        End If

    End Sub

    Private Sub unsetAlreadyAddedItems()
        SecondLevelCategory.SelectedValue = ""
        txtItemSearch.Text = String.Empty
        hdnItemSearch.Value = String.Empty
        ' now removing already added items from details gridview
        Session(txtTransactionID.Text.Trim + "AMRItemDetailTable") = CreateAMRItemDetailTable()
        LoadAMRItemDetail(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"))

        txtItemsID.Text = String.Empty
        ViewState("ITEMID") = String.Empty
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
        If (IIf(ddlExpenseType.SelectedValue = "", 0, ddlExpenseType.SelectedValue) = ExpenditureType.CAPEX) Then
            'lblCERType.Visible = True
            ddlCERType.Visible = True
            rfvddlCERType.Enabled = True  'validation
        Else
            'lblCERType.Visible = False
            ddlCERType.Visible = False
            If (ddlCERType.Items.Count > 0) Then
                ddlCERType.SelectedIndex = 0
            End If
            rfvddlCERType.Enabled = False  'validation
        End If
        If cerTypeDefVal <> 0 Then
            ddlCERType.SelectedValue = cerTypeDefVal
            ddlCERType.Enabled = False
        End If

    End Sub
    'end hussain 5-apr-22
    Private Sub MaterialRequiredDate()

        Dim ddlPrSelectedVal As String = ddlPRType.SelectedValue

        If (IIf(ddlExpenseType.SelectedValue = "", 0, ddlExpenseType.SelectedValue) = ExpenditureType.CAPEX And ddlExpenseType.SelectedItem.Text <> "") Then
            Dim rst2 As Result = AMRBO.GetPrType(True)
            Me.ddlPRType.DataSource = rst2.ResultSet.Tables(0)
            Me.ddlPRType.DataValueField = "AMR_Type_ID"
            Me.ddlPRType.DataTextField = "AMR_Type_Name"
            Me.ddlPRType.DataBind()
            ddlPRType.Enabled = False
            ddlPRType.SelectedValue = 8
            Return
        End If

        Dim rst1 As Result = AMRBO.Getprtypeselection(GetMDYDate(Me.txtMaterialRequiredDate.Text.Trim))

        If (rst1.ResultSet.Tables(0).Rows(0)("Error") = "-1") Then
            lblerror.Text = "You cannot select a required date earlier than current date."
            Return
        End If
        lblerror.Text = Nothing
        If (rst1.ResultSet.Tables(0).Rows.Count() > 1) Then
            Me.ddlPRType.DataSource = rst1.ResultSet.Tables(0)
            Me.ddlPRType.DataValueField = "AMR_Type_ID"
            Me.ddlPRType.DataTextField = "AMR_Type_Name"
            Me.ddlPRType.DataBind()
            ddlPRType.Items.Insert(0, New ListItem("-- Select --", ""))
            ddlPRType.Enabled = True
        Else
            Me.ddlPRType.DataSource = rst1.ResultSet.Tables(0)
            Me.ddlPRType.DataValueField = "AMR_Type_ID"
            Me.ddlPRType.DataTextField = "AMR_Type_Name"
            Me.ddlPRType.DataBind()

            ddlPRType.Enabled = False
        End If
        'selected value for market value
        'If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList And IIf(ddlExpenseType.SelectedValue = "", 0, ddlExpenseType.SelectedValue) = ExpenditureType.OPEX Then
        '    ddlPRType.SelectedValue = ddlPrSelectedVal
        'End If
        'selected value for market value
        If ddlPrSelectedVal = AMRTypeMaster.MarketList Then
            ddlPRType.SelectedValue = ddlPrSelectedVal
        Else
            If (Not ddlPRType.Items.FindByValue(ddlPrSelectedVal) Is Nothing) Then
                ddlPRType.SelectedValue = ddlPrSelectedVal
            End If

        End If
    End Sub
    Protected Sub txtMaterialRequiredDate_TextChanged(sender As Object, e As EventArgs)

        If (IIf(ddlExpenseType.SelectedValue = "", 0, ddlExpenseType.SelectedValue) = ExpenditureType.CAPEX And ddlExpenseType.SelectedItem.Text <> "") Then
            Dim rst2 As Result = AMRBO.GetPrType(True)
            Me.ddlPRType.DataSource = rst2.ResultSet.Tables(0)
            Me.ddlPRType.DataValueField = "AMR_Type_ID"
            Me.ddlPRType.DataTextField = "AMR_Type_Name"
            Me.ddlPRType.DataBind()
            ddlPRType.Enabled = False
            ddlPRType.SelectedValue = 8

            Return
        End If

        Dim rst1 As Result = AMRBO.Getprtypeselection(GetMDYDate(Me.txtMaterialRequiredDate.Text.Trim))

        If (rst1.ResultSet.Tables(0).Rows(0)("Error") = "-1") Then
            lblerror.Text = "You cannot select a required date earlier than current date."
            Return
        End If

        lblerror.Text = Nothing

        If (rst1.ResultSet.Tables(0).Rows.Count() > 1) Then

            Me.ddlPRType.DataSource = rst1.ResultSet.Tables(0)
            Me.ddlPRType.DataValueField = "AMR_Type_ID"
            Me.ddlPRType.DataTextField = "AMR_Type_Name"
            Me.ddlPRType.DataBind()
            ddlPRType.Items.Insert(0, New ListItem("-- Select --", ""))
            ddlPRType.Enabled = True

            If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = 0 Then
                HttpContext.Current.Session("Items") = Nothing
                hdnItemSearch.Value = String.Empty
                txtItemSearch.Text = String.Empty
                Return
            End If

            If (IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) <> AMRTypeMaster.MarketList) Then
                getNonMarketListItems()
            End If

        Else
            Me.ddlPRType.DataSource = rst1.ResultSet.Tables(0)
            Me.ddlPRType.DataValueField = "AMR_Type_ID"
            Me.ddlPRType.DataTextField = "AMR_Type_Name"
            Me.ddlPRType.DataBind()

            ddlPRType.Enabled = False

            If (IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) <> AMRTypeMaster.MarketList) Then
                getNonMarketListItems()
            End If

        End If
    End Sub
    Protected Sub btnSaveasDraft_Click(sender As Object, e As EventArgs)

        Dim rst As Result
        Dim cerType As Integer
        cerType = 0
        If Request.QueryString("OperationMode") = "Add" Then
            Me.SetMasterValidatorsEnableStatus(True)
            If (chkbx_IsPerishable.Checked = True Or IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList) Then
                rfvsecondlevel.Enabled = False
            End If

            If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.CER Then
                rfvddlCERType.Enabled = True
            Else
                rfvddlCERType.Enabled = False
            End If

            btnSubmit.Enabled = False
            Page.Validate("AddItem")
            If Page.IsValid = True Then

                Dim isMarketValue As Integer = If((IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList), 1, 0)
                Dim DuplicateValues As Result = AMRBO.GetDuplicateValues(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), isMarketValue)
                ' HA condition for checking that if Market type but non-preishable is added in the items
                If DuplicateValues.IsSuccessful And isMarketValue Then
                    If DuplicateValues.ResultSet.Tables(1).Rows.Count > 0 And (DuplicateValues.ResultSet.Tables(1).Rows(0)("ItemsList").ToString) <> "" Then
                        lblerror.Text = "Only Parishable items can be added. Please remove these items : " + (DuplicateValues.ResultSet.Tables(1).Rows(0)("ItemsList").ToString)
                        lblerror.Focus()
                        Return
                    End If
                End If
                If CType(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), DataTable).Rows(0)("Item_ID").ToString = Nothing Or String.IsNullOrEmpty(CType(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), DataTable).Rows(0)("Item_ID").ToString) Then
                    lblerror.Text = "Please add an item to continue."
                    btnSubmit.Enabled = True
                    btnSubmit.Visible = True
                    Return
                End If

                For Each gvrItemCost As GridViewRow In gvItemDetail.Rows

                    Dim txtItemDescription As TextBox = DirectCast(gvrItemCost.FindControl("txtItemDescription"), TextBox)
                    Dim lblItemName As Label = DirectCast(gvrItemCost.FindControl("lblItemName"), Label)

                    If String.IsNullOrWhiteSpace(txtItemDescription.Text) Then
                        lblerror.Text = "Please add Description / Specification of Item " + lblItemName.Text + "."
                        Return
                    End If

                Next

                If isCheckedbudgetnnonBudgeted.Text = 1 Then
                    lblerror.Text = "Please note Budget Status should be similar in a PR. Please enter item accordingly to proceed."
                    btnSubmit.Enabled = True
                    btnSubmit.Visible = True
                    Return
                End If

                If DuplicateValues.ResultSet.Tables(0).Rows.Count > 0 Then
                    lblerror.Text = "Duplicate articles have been added wrongly, please enter an article at once."
                    lblerror.Focus()
                    Return

                Else
                    PopulateBusinessObject(Me.AMRBO)

                    ''Draft Mode Working (Draft Mode True Because User Saving as Draft)
                    AMRBO.IsSaveMode = False
                    AMRBO.IsDraftMode = True
                    RoutingReason = 24
                    'hussain code for cer type Aug-22
                    If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.CER And ddlCERType.SelectedValue <> "" Then
                        cerType = ddlCERType.SelectedValue
                    End If

                    rst = Me.AMRBO.InsertRecord(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"), User.Identity.Name, AMRFormID, AppUtility.GetEmployeeID, "Save as Draft: " + Me.txtSendingReason.Text, RoutingReason, Me.lblPropertyID.Text.Trim, Me.rdbListedItems.Checked, ddlExpenseType.SelectedValue, Me.rbdisbudgted.Checked, txtTotalValue.Text.Trim, Activity_Type_ID, lblDepartmentID.Text, txtComment.Text, cerType)
                    If rst.IsSuccessful Then
                        Dim rst2 As Result = AMRBO.GetAMRTransactionID(rst.Identity, "PR")
                        Dim strTransactionID As String
                        If rst2.IsSuccessful = True Then

                            strTransactionID = rst2.ResultSet.Tables(0).Rows(0)(0).ToString()
                            Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                            Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                            path += IIf(companyid = 1, "PSL/AMRAttachment", "HHL/AMRAttachment")
                            Dim line As String = ViewState("str")
                            Dim arr As New List(Of String)
                            Dim i As Integer = 0
                            Dim attachmentdetailid As Integer = 0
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

                        RemoveSession()
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + rst2.ResultSet.Tables(0).Rows(0)(0).ToString() + " has been saved as draft successfully.'); window.location.href='/Procurement/Transaction/AdministrativeMaterialRequestList.aspx'", True)
                        Display.Visible = False
                        DisplayApprovalButtons.Visible = False
                    Else
                        Me.lblerror.Visible = True
                        Me.lblerror.Text = rst.Message
                        Return
                    End If
                End If
            End If
        End If

        If Request.QueryString("OperationMode") = "Edit" Then

            Me.SetMasterValidatorsEnableStatus(True)

            If IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.CER And ddlPreparedBy.SelectedValue = Request.QueryString("SentTo") And ddlPreparedBy.SelectedValue = User.Identity.Name Then
                If ddlCERType.SelectedIndex = 0 Then
                    rfvddlCERType.Enabled = True
                    lblerror.Text = "CER Type is required."
                    Return
                End If
            End If

            If Page.IsValid = True Then

                PopulateBusinessObject(Me.AMRBO)

                Dim isMarketValue As Integer = If((IIf(ddlPRType.SelectedValue = "", 0, ddlPRType.SelectedValue) = AMRTypeMaster.MarketList), 1, 0)
                Dim DuplicateValues As Result = AMRBO.GetDuplicateValues(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), isMarketValue)
                ' HA condition for checking that if Market type but non-preishable is added in the items
                If DuplicateValues.IsSuccessful And isMarketValue Then
                    If DuplicateValues.ResultSet.Tables(1).Rows.Count > 0 And (DuplicateValues.ResultSet.Tables(1).Rows(0)("ItemsList").ToString) <> "" Then
                        lblerror.Text = "Only Parishable items can be added. Please remove these items : " + (DuplicateValues.ResultSet.Tables(1).Rows(0)("ItemsList").ToString)
                        lblerror.Focus()
                        Return
                    End If
                End If
                Dim DualApprovalCheck As Result
                Dim PrefixSubString = txtTransactionID.Text.Substring(0, 3)
                DualApprovalCheck = AMRBO.DualApprovalCheck(txtTransactionID.Text, AMRBO.ApprovalSequence, lblPropertyID.Text, AppUtility.GetEmployeeID)

                If DualApprovalCheck.ResultSet.Tables(0).Rows(0)("VAL").ToString() = "0" Then
                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has already been approved.'); window.location.href='../../default4.aspx'", True)
                    btnSubmit.Visible = False
                    Display.Visible = False
                    DisplayApprovalButtons.Visible = False
                    Return
                End If

                If CType(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), DataTable).Rows(0)("Item_ID").ToString = Nothing Or String.IsNullOrEmpty(CType(Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), DataTable).Rows(0)("Item_ID").ToString) Then
                    lblerror.Text = "Please add an item to continue."
                    Return
                End If

                For Each gvrItemCost As GridViewRow In gvItemDetail.Rows

                    Dim txtItemDescription As TextBox = DirectCast(gvrItemCost.FindControl("txtItemDescription"), TextBox)
                    Dim lblItemName As Label = DirectCast(gvrItemCost.FindControl("lblItemName"), Label)

                    If String.IsNullOrWhiteSpace(txtItemDescription.Text) Then
                        lblerror.Text = "Please add Description / Specification of Item " + lblItemName.Text + "."
                        Return
                    End If

                Next

                If DuplicateValues.IsSuccessful Then
                    If DuplicateValues.ResultSet.Tables(0).Rows.Count > 0 Then
                        lblerror.Text = "Please select a single item from a single supplier."
                        lblerror.Focus()
                        Return
                    End If
                End If

                Dim rst2 As Result = AMRBO.GetExistsUserInApprovalWorkflowSetup(lblPropertyID.Text, rdbListedItems.Checked, rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, AppUtility.GetEmployeeID, ViewState("AMRID"), User.Identity.Name)

                If User.Identity.Name = ViewState("PreparedByID").ToString And rst2.ResultSet.Tables(1).Rows(0)("forupdate") = 1 Then '' Resubmit to Initiator

                    Dim rst3 As Result = AMRBO.GetAMRTransactionID(AMRBO.AdministrativeMaterialRequisitionID, "PR")
                    Dim strTransactionID As String
                    If rst3.IsSuccessful = True Then

                        strTransactionID = rst3.ResultSet.Tables(0).Rows(0)(0).ToString()
                        Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                        Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                        path += IIf(companyid = 1, "PSL/AMRAttachment", "HHL/AMRAttachment")
                        Dim line As String = ViewState("str")
                        Dim arr As New List(Of String)
                        Dim i As Integer = 0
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

                    AMRBO.IsDraftMode = True
                    AMRBO.IsSaveMode = False
                    RoutingReason = 24
                    rst = Me.AMRBO.UpdateRecord(User.Identity.Name, AMRFormID, AppUtility.GetEmployeeID, "Save as Draft: " + txtSendingReason.Text, RoutingReason, lblPropertyID.Text.Trim, rdbListedItems.Checked, Me.rbdisbudgted.Checked, ddlExpenseType.SelectedValue, ddlPRType.SelectedValue, Convert.ToDouble(ViewState("TotalPrice")), AMRBO.ApprovalSequence, False, Activity_Type_ID, IIf(SecondLevelCategory.SelectedValue = "", 0, SecondLevelCategory.SelectedValue), Session(txtTransactionID.Text.Trim + "AMRItemDetailTable"), Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"))
                    RemoveSession()
                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been saved as draft successfully.'); window.location.href='/Procurement/Transaction/AdministrativeMaterialRequestList.aspx'", True)
                    Display.Visible = False
                    DisplayApprovalButtons.Visible = False

                End If
            End If
        End If

    End Sub

#End Region

#Region "PR Work Flow Approval Settings"
    Protected Function Approval1_ddlIsApproved1_SelectedValue_1() As Boolean '' For First Approval

        txtSendTo.Text = User.Identity.Name
        Routing = "for PR Approval 2"
        PendingActionEmail = "Approval 2"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        RoutingReason = 2
        Activity_Type_ID = 2
        ddlIsApproved1.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval1_ddlIsApproved1_SelectedValue_2() As Boolean '' For First Approval Sent to Initiator
        Dim rst As Result

        Routing = "Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        PendingActionEmail = "Modification"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsApproved1.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            'ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click2", "alert('The Purchase Request ID: " + txtTransactionID.Text + " has been sent back to initiator for modification.); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False

        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If


    End Function
    Protected Function Approval1_ddlIsApproved1_SelectedValue_3() As Boolean '' For First Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        PendingActionEmail = "Cancelled PR"
        Activity_Type_ID = 21
        ddlIsApproved1.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.UpdateStatusForCancelPR(Request.QueryString("AMRID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            'ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text + " has been cancelled.); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval2_ddlIsApproved2_SelectedValue_1() As Boolean '' For Second Approval

        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        Routing = "for PR Approval 3"
        PendingActionEmail = "Approval 3"
        Activity_Type_ID = 3
        RoutingReason = 3
        ddlIsddlApproval2.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval2_ddlIsApproved2_SelectedValue_2() As Boolean '' For Second Approval Sent to Initiator
        Dim rst As Result

        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        PendingActionEmail = "Modification"
        EmailRole = "Purchase Request"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsddlApproval2.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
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
        PendingActionEmail = "Cancelled PR"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        ddlIsddlApproval2.SelectedValue = "0"
        rst = Me.AMRBO.UpdateStatusForCancelPR(Request.QueryString("AMRID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval3_ddlIsApproved3_SelectedValue_1() As Boolean '' For Third Approval

        txtSendTo.Text = User.Identity.Name
        Routing = "for PR Approval 4"
        PendingActionEmail = "Approval 4"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        RoutingReason = 4
        Activity_Type_ID = 3
        ddlIsddlApproval3.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval3_ddlIsApproved3_SelectedValue_2() As Boolean '' For Third Approval Sent to Initiator
        Dim rst As Result

        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        PendingActionEmail = "Modification"
        EmailRole = "Purchase Request"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsddlApproval2.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            RemoveSession()
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Sentbackfromapprovalauthority, False)
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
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

        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        PendingActionEmail = "Cancelled PR"
        Activity_Type_ID = 21
        ddlIsddlApproval2.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.UpdateStatusForCancelPR(Request.QueryString("AMRID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval4_ddlIsApproved4_SelectedValue_1() As Boolean '' For Four Approval

        Routing = "for PR Approval 5"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        If EmailLastApproved = True Then
            PendingActionEmail = "PO Generation"
        Else
            PendingActionEmail = "Approval 5"
        End If
        EmailRole = "Purchase Request"
        RoutingReason = 5
        Activity_Type_ID = 4
        ddlIsddlApproval4.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval4_ddlIsApproved4_SelectedValue_2() As Boolean '' For Four Approval Sent to Initiator
        Dim rst As Result

        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        PendingActionEmail = "Modification"
        EmailRole = "Purchase Request"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsddlApproval4.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()

            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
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
        PendingActionEmail = "Cancelled PR"
        ddlIsddlApproval4.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.UpdateStatusForCancelPR(Request.QueryString("AMRID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval5_ddlIsApproved5_SelectedValue_1() As Boolean '' For Fifth Approval

        txtSendTo.Text = User.Identity.Name
        Routing = "for PR Approval 6"
        If EmailLastApproved = True Then
            PendingActionEmail = "PO Generation"
        Else
            PendingActionEmail = "Approval 6"
        End If
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        RoutingReason = 6
        Activity_Type_ID = 5
        ddlIsddlApproval5.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval5_ddlIsApproved5_SelectedValue_2() As Boolean '' For Fifth Approval Sent to Initiator
        Dim rst As Result

        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        PendingActionEmail = "Modification"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsddlApproval5.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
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
        PendingActionEmail = "Cancelled PR"
        ddlIsddlApproval5.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.UpdateStatusForCancelPR(Request.QueryString("AMRID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval6_ddlIsApproved6_SelectedValue_1() As Boolean '' For six Approval

        txtSendTo.Text = User.Identity.Name
        Routing = "for PR Approval 7"
        If EmailLastApproved = True Then
            PendingActionEmail = "PO Generation"
        Else
            PendingActionEmail = "Approval 7"
        End If
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        RoutingReason = 7
        Activity_Type_ID = 6
        ddlIsddlApproval6.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval6_ddlIsApproved6_SelectedValue_2() As Boolean '' For six Approval Sent to Initiator
        Dim rst As Result

        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        PendingActionEmail = "Modification"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsddlApproval6.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval6_ddlIsApproved6_SelectedValue_3() As Boolean '' For six Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        Activity_Type_ID = 21
        PendingActionEmail = "Cancelled PR"
        ddlIsddlApproval6.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.UpdateStatusForCancelPR(Request.QueryString("AMRID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval7_ddlIsApproved7_SelectedValue_1() As Boolean '' For Seven Approval

        txtSendTo.Text = User.Identity.Name
        Routing = "for PR Approval 8"
        If EmailLastApproved = True Then
            PendingActionEmail = "PO Generation"
        Else
            PendingActionEmail = "Approval 8"
        End If
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        RoutingReason = 8
        Activity_Type_ID = 7
        ddlIsddlApproval7.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval7_ddlIsApproved7_SelectedValue_2() As Boolean '' For Seven Approval Sent to Initiator
        Dim rst As Result

        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        PendingActionEmail = "Modification"
        EmailRole = "Purchase Request"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsddlApproval7.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval7_ddlIsApproved7_SelectedValue_3() As Boolean '' For Seven Approval Cancelled

        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        PendingActionEmail = "Cancelled PR"
        Activity_Type_ID = 21
        ddlIsddlApproval7.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.UpdateStatusForCancelPR(Request.QueryString("AMRID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval8_ddlIsApproved8_SelectedValue_1() As Boolean '' For Eight Approval 
        txtSendTo.Text = User.Identity.Name
        ' Routing = "for Purchase Request Approval"
        If EmailLastApproved = True Then
            PendingActionEmail = "PO Generation"
        Else
            PendingActionEmail = "Approval 9"
        End If
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        RoutingReason = 18
        Activity_Type_ID = 8
        ddlIsddlApproval8.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval8_ddlIsApproved8_SelectedValue_2() As Boolean '' For Eight Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        PendingActionEmail = "Modification"
        EmailRole = "Purchase Request"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsddlApproval8.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval8_ddlIsApproved8_SelectedValue_3() As Boolean '' For Eight Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        PendingActionEmail = "Cancelled PR"
        Activity_Type_ID = 21
        ddlIsddlApproval8.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.UpdateStatusForCancelPR(Request.QueryString("AMRID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function


    'Protected Function Approval9_ddlIsApproved9_SelectedValue_1() As Boolean '' For Eight Approval 
    '    txtSendTo.Text = User.Identity.Name
    '    ' Routing = "for Purchase Request Approval"
    '    EmailSentToName = ddlPreparedBy.SelectedItem.Text
    '    EmailRole = "Purchase Request"
    '    RoutingReason = 18
    '    Activity_Type_ID = 8
    '    ddlIsddlApproval8.SelectedValue = "1"
    '    If Request.QueryString("SentTo") = User.Identity.Name Then
    '        btnSubmit.Visible = False
    '        btnApproved.Visible = True
    '        btnDisApproved.Visible = True
    '        btnSentBack.Visible = True
    '    End If
    '    Return True
    'End Function
    'Protected Function Approval8_ddlIsApproved8_SelectedValue_2() As Boolean '' For Eight Approval Sent to Initiator
    '    Dim rst As Result
    '    txtSendTo.Text = User.Identity.Name
    '    Routing = "Sent Back to Initiator"
    '    EmailSentToName = ddlPreparedBy.SelectedItem.Text
    '    EmailRole = "Purchase Request"
    '    RoutingReason = 10
    '    Activity_Type_ID = 17
    '    ddlIsddlApproval8.SelectedValue = "2"
    '    If Request.QueryString("SentTo") = User.Identity.Name Then
    '        btnSubmit.Visible = False
    '        btnApproved.Visible = True
    '        btnDisApproved.Visible = True
    '        btnSentBack.Visible = True
    '    End If
    '    rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
    '    If rst.IsSuccessful Then
    '        txtSendTo.Text = Prepare_By_Employee_ID.Text
    '        sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName_A.Text, "U", Sentbackfromapprovalauthority, False)
    '        RemoveSession()
    '        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
    '        Return False
    '    Else
    '        Me.lblerror.Visible = True
    '        Me.lblerror.Text = rst.Message
    '        Return True
    '    End If

    'End Function
    'Protected Function Approval8_ddlIsApproved8_SelectedValue_3() As Boolean '' For Eight Approval Cancelled
    '    Dim rst As Result
    '    txtSendTo.Text = ddlPreparedBy.SelectedValue
    '    EmailSentToName = ddlPreparedBy.SelectedItem.Text
    '    EmailRole = "Initiator"
    '    RoutingReason = 9
    '    Activity_Type_ID = 21
    '    ddlIsddlApproval8.SelectedValue = "0"
    '    If Request.QueryString("SentTo") = User.Identity.Name Then
    '        btnSubmit.Visible = False
    '        btnApproved.Visible = True
    '        btnDisApproved.Visible = True
    '        btnSentBack.Visible = True
    '    End If
    '    rst = Me.AMRBO.UpdateStatusForCancelPR(Request.QueryString("AMRID"), User.Identity.Name)
    '    If rst.IsSuccessful Then
    '        txtSendTo.Text = Prepare_By_Employee_ID.Text
    '        sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName_A.Text, "U", Disapprovedfromapprovalauthorit, False)
    '        RemoveSession()
    '        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
    '        Return False
    '    Else
    '        Me.lblerror.Visible = True
    '        Me.lblerror.Text = rst.Message
    '        Return True
    '    End If
    'End Function
    Protected Function Approval9_ddlIsApproved9_SelectedValue_1() As Boolean '' For Nine Approval 
        txtSendTo.Text = User.Identity.Name
        ' Routing = "for Purchase Request Approval"
        If EmailLastApproved = True Then
            PendingActionEmail = "PO Generation"
        Else
            PendingActionEmail = "Approval 10"
        End If
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        RoutingReason = 19
        Activity_Type_ID = 8
        ddlIsddlApproval9.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval9_ddlIsApproved9_SelectedValue_2() As Boolean '' For Eight Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        PendingActionEmail = "Modification"
        EmailRole = "Purchase Request"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsddlApproval9.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval9_ddlIsApproved9_SelectedValue_3() As Boolean '' For Eight Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        PendingActionEmail = "Cancelled PR"
        Activity_Type_ID = 21
        ddlIsddlApproval9.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.UpdateStatusForCancelPR(Request.QueryString("AMRID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval10_ddlIsApproved10_SelectedValue_1() As Boolean '' For Tenth Approval 
        txtSendTo.Text = User.Identity.Name
        ' Routing = "for Purchase Request Approval"
        If EmailLastApproved = True Then
            PendingActionEmail = "PO Generation"
        Else
            PendingActionEmail = "Approval 11"
        End If
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        RoutingReason = 32
        Activity_Type_ID = 12
        ddlIsddlApproval10.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval10_ddlIsApproved10_SelectedValue_2() As Boolean '' For Eight Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        PendingActionEmail = "Modification"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsddlApproval8.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval10_ddlIsApproved10_SelectedValue_3() As Boolean '' For Eight Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        PendingActionEmail = "Cancelled PR"
        Activity_Type_ID = 21
        ddlIsddlApproval8.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.UpdateStatusForCancelPR(Request.QueryString("AMRID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval11_ddlIsApproved11_SelectedValue_1() As Boolean '' For Tenth Approval 
        txtSendTo.Text = User.Identity.Name
        ' Routing = "for Purchase Request Approval"
        If EmailLastApproved = True Then
            PendingActionEmail = "PO Generation"
        Else
            PendingActionEmail = "Approval 11"
        End If
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        RoutingReason = 33
        Activity_Type_ID = 13
        ddlIsddlApproval11.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval11_ddlIsApproved11_SelectedValue_2() As Boolean '' For Eight Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        PendingActionEmail = "Modification"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsddlApproval11.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval11_ddlIsApproved11_SelectedValue_3() As Boolean '' For Eight Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        PendingActionEmail = "Cancelled PR"
        Activity_Type_ID = 21
        ddlIsddlApproval11.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.UpdateStatusForCancelPR(Request.QueryString("AMRID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If
    End Function

    Protected Function Approval12_ddlIsApproved12_SelectedValue_1() As Boolean '' For Tenth Approval 
        txtSendTo.Text = User.Identity.Name
        ' Routing = "for Purchase Request Approval"
        If EmailLastApproved = True Then
            PendingActionEmail = "PO Generation"
        Else
            PendingActionEmail = "Approval 11"
        End If
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        RoutingReason = 33
        Activity_Type_ID = 23
        ddlIsddlApproval12.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval12_ddlIsApproved12_SelectedValue_2() As Boolean '' For Eight Approval Sent to Initiator
        Dim rst As Result
        txtSendTo.Text = User.Identity.Name
        Routing = "Sent Back to Initiator"
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Purchase Request"
        PendingActionEmail = "Modification"
        RoutingReason = 10
        Activity_Type_ID = 17
        ddlIsddlApproval12.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Sentbackfromapprovalauthority, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
            DisplayApprovalButtons.Visible = False
            Return False
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return True
        End If

    End Function
    Protected Function Approval12_ddlIsApproved12_SelectedValue_3() As Boolean '' For Eight Approval Cancelled
        Dim rst As Result
        txtSendTo.Text = ddlPreparedBy.SelectedValue
        EmailSentToName = ddlPreparedBy.SelectedItem.Text
        EmailRole = "Initiator"
        RoutingReason = 9
        PendingActionEmail = "Cancelled PR"
        Activity_Type_ID = 21
        ddlIsddlApproval12.SelectedValue = "0"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        rst = Me.AMRBO.UpdateStatusForCancelPR(Request.QueryString("AMRID"), User.Identity.Name, txtSendingReason.Text)
        If rst.IsSuccessful Then
            txtSendTo.Text = Prepare_By_Employee_ID.Text
            sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ddlExpenseType.SelectedItem.Text, "U", Disapprovedfromapprovalauthorit, False)
            RemoveSession()
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been cancelled" + ". '); window.location.href='../../default4.aspx'", True)
            Display.Visible = False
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

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsApproved1.Visible = False
        Else
            Me.ddlIsApproved1.Visible = True
        End If

        Me.ddlIsApproved1.Enabled = False
        Me.lblApprovedBy1.Visible = True
        Me.ApprovalSequence_1.Text = 1
        Me.txthdnApprovalSequence.Text = "Approval1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
    End Sub
    Private Sub EnableNDisableApproval_2()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval2.Visible = False
        Else
            Me.ddlIsddlApproval2.Visible = True
        End If

        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved2Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved2By.Visible = True
        Me.lblApproval2Df.Visible = True
        Me.ApprovalSequence_1.Text = 2
        Me.txthdnApprovalSequence.Text = "Approval2"
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False
    End Sub
    Private Sub EnableNDisableApproval_3()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2Df.Visible = True
        Me.ddlIsddlApproval2.Visible = True
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval3.Visible = False
        Else
            Me.ddlIsddlApproval3.Visible = True
        End If

        Me.ddlApproved3By.Visible = True
        Me.ddlApproved3By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved3Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3GM.Visible = True
        Me.ApprovalSequence_1.Text = 3
        Me.txthdnApprovalSequence.Text = "Approval3"

        Me.ddlIsddlApproval3.Enabled = False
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
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2Df.Visible = True
        Me.ddlIsddlApproval2.Visible = True
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        Me.ddlApproved3By.Visible = True
        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3GM.Visible = True
        Me.ddlIsddlApproval3.Visible = True
        Me.ddlIsddlApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval4.Visible = False
        Else
            Me.ddlIsddlApproval4.Visible = True
        End If

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved4Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4DFOPS.Visible = True
        Me.ApprovalSequence_1.Text = 4
        Me.txthdnApprovalSequence.Text = "Approval4"
        Me.ddlIsddlApproval4.Enabled = False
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
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2Df.Visible = True
        Me.ddlIsddlApproval2.Visible = True
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        Me.ddlApproved3By.Visible = True
        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3GM.Visible = True
        Me.ddlIsddlApproval3.Visible = True
        Me.ddlIsddlApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4DFOPS.Visible = True
        Me.ddlIsddlApproval4.Visible = True
        Me.ddlIsddlApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval5.Visible = False
        Else
            Me.ddlIsddlApproval5.Visible = True
        End If

        Me.ddlApproved5By.Visible = True
        Me.ddlApproved5By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved5Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved5By.Enabled = False
        Me.lblApproval5CorpHOD.Visible = True
        Me.ApprovalSequence_1.Text = 5
        Me.txthdnApprovalSequence.Text = "Approval5"
        Me.ddlIsddlApproval5.Enabled = False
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
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2Df.Visible = True
        Me.ddlIsddlApproval2.Visible = True
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        Me.ddlApproved3By.Visible = True
        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3GM.Visible = True
        Me.ddlIsddlApproval3.Visible = True
        Me.ddlIsddlApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4DFOPS.Visible = True
        Me.ddlIsddlApproval4.Visible = True
        Me.ddlIsddlApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlApproved5By.Visible = True
        Me.ddlApproved5By.Enabled = False
        Me.lblApproval5CorpHOD.Visible = True
        Me.ddlIsddlApproval5.Visible = True
        Me.ddlIsddlApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval6.Visible = False
        Else
            Me.ddlIsddlApproval6.Visible = True
        End If

        Me.ddlApproved6By.Visible = True
        Me.ddlApproved6By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved6Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved6By.Enabled = False
        Me.lblApproval6VPOPS.Visible = True
        Me.ApprovalSequence_1.Text = 6
        Me.txthdnApprovalSequence.Text = "Approval6"
        Me.ddlIsddlApproval6.Enabled = False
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
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2Df.Visible = True
        Me.ddlIsddlApproval2.Visible = True
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        Me.ddlApproved3By.Visible = True
        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3GM.Visible = True
        Me.ddlIsddlApproval3.Visible = True
        Me.ddlIsddlApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4DFOPS.Visible = True
        Me.ddlIsddlApproval4.Visible = True
        Me.ddlIsddlApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlApproved5By.Visible = True
        Me.ddlApproved5By.Enabled = False
        Me.lblApproval5CorpHOD.Visible = True
        Me.ddlIsddlApproval5.Visible = True
        Me.ddlIsddlApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

        Me.ddlApproved6By.Visible = True
        Me.ddlApproved6By.Enabled = False
        Me.lblApproval6VPOPS.Visible = True
        Me.ddlIsddlApproval6.Visible = True
        Me.ddlIsddlApproval6.Enabled = False
        Me.txtApproved6Date.Visible = True
        Me.txtApproved6Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval7.Visible = False
        Else
            Me.ddlIsddlApproval7.Visible = True
        End If

        Me.ddlApproved7By.Visible = True
        Me.ddlApproved7By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved7Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved7By.Enabled = False
        Me.lblApproved7CFO.Visible = True
        Me.ApprovalSequence_1.Text = 7
        Me.txthdnApprovalSequence.Text = "Approval7"
        Me.ddlIsddlApproval7.Enabled = False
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
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2Df.Visible = True
        Me.ddlIsddlApproval2.Visible = True
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        Me.ddlApproved3By.Visible = True
        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3GM.Visible = True
        Me.ddlIsddlApproval3.Visible = True
        Me.ddlIsddlApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4DFOPS.Visible = True
        Me.ddlIsddlApproval4.Visible = True
        Me.ddlIsddlApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlApproved5By.Visible = True
        Me.ddlApproved5By.Enabled = False
        Me.lblApproval5CorpHOD.Visible = True
        Me.ddlIsddlApproval5.Visible = True
        Me.ddlIsddlApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

        Me.ddlApproved6By.Visible = True
        Me.ddlApproved6By.Enabled = False
        Me.lblApproval6VPOPS.Visible = True
        Me.ddlIsddlApproval6.Visible = True
        Me.ddlIsddlApproval6.Enabled = False
        Me.txtApproved6Date.Visible = True
        Me.txtApproved6Date.Enabled = False

        Me.ddlApproved7By.Visible = True
        Me.ddlApproved7By.Enabled = False
        Me.lblApproved7CFO.Visible = True
        Me.ddlIsddlApproval7.Visible = True
        Me.ddlIsddlApproval7.Enabled = False
        Me.txtApproved7Date.Visible = True
        Me.txtApproved7Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval8.Visible = False
        Else
            Me.ddlIsddlApproval8.Visible = True
        End If

        Me.ddlApproved8By.Visible = True
        Me.ddlApproved8By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved8Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved8By.Enabled = False
        Me.lblApproved8CFOHD.Visible = True
        Me.ApprovalSequence_1.Text = 8
        Me.txthdnApprovalSequence.Text = "Approval8"
        Me.ddlIsddlApproval8.Enabled = False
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
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2Df.Visible = True
        Me.ddlIsddlApproval2.Visible = True
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        Me.ddlApproved3By.Visible = True
        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3GM.Visible = True
        Me.ddlIsddlApproval3.Visible = True
        Me.ddlIsddlApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4DFOPS.Visible = True
        Me.ddlIsddlApproval4.Visible = True
        Me.ddlIsddlApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlApproved5By.Visible = True
        Me.ddlApproved5By.Enabled = False
        Me.lblApproval5CorpHOD.Visible = True
        Me.ddlIsddlApproval5.Visible = True
        Me.ddlIsddlApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

        Me.ddlApproved6By.Visible = True
        Me.ddlApproved6By.Enabled = False
        Me.lblApproval6VPOPS.Visible = True
        Me.ddlIsddlApproval6.Visible = True
        Me.ddlIsddlApproval6.Enabled = False
        Me.txtApproved6Date.Visible = True
        Me.txtApproved6Date.Enabled = False

        Me.ddlApproved7By.Visible = True
        Me.ddlApproved7By.Enabled = False
        Me.lblApproved7CFO.Visible = True
        Me.ddlIsddlApproval7.Visible = True
        Me.ddlIsddlApproval7.Enabled = False
        Me.txtApproved7Date.Visible = True
        Me.txtApproved7Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval9.Visible = False
        Else
            Me.ddlIsddlApproval9.Visible = True
        End If

        Me.ddlApproved8By.Visible = True
        Me.ddlApproved8By.Enabled = False
        Me.lblApproved8CFOHD.Visible = True
        Me.ddlIsddlApproval8.Enabled = False
        Me.txtApproved8Date.Visible = True
        Me.txtApproved8Date.Enabled = False

        Me.ddlApproved9By.Visible = True
        Me.ddlApproved9By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved9Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved9By.Enabled = False
        Me.lblApproved9CFOHD.Visible = True
        Me.ApprovalSequence_1.Text = 9
        Me.txthdnApprovalSequence.Text = "Approval9"
        Me.ddlIsddlApproval9.Enabled = False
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
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2Df.Visible = True
        Me.ddlIsddlApproval2.Visible = True
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        Me.ddlApproved3By.Visible = True
        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3GM.Visible = True
        Me.ddlIsddlApproval3.Visible = True
        Me.ddlIsddlApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4DFOPS.Visible = True
        Me.ddlIsddlApproval4.Visible = True
        Me.ddlIsddlApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlApproved5By.Visible = True
        Me.ddlApproved5By.Enabled = False
        Me.lblApproval5CorpHOD.Visible = True
        Me.ddlIsddlApproval5.Visible = True
        Me.ddlIsddlApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

        Me.ddlApproved6By.Visible = True
        Me.ddlApproved6By.Enabled = False
        Me.lblApproval6VPOPS.Visible = True
        Me.ddlIsddlApproval6.Visible = True
        Me.ddlIsddlApproval6.Enabled = False
        Me.txtApproved6Date.Visible = True
        Me.txtApproved6Date.Enabled = False

        Me.ddlApproved7By.Visible = True
        Me.ddlApproved7By.Enabled = False
        Me.lblApproved7CFO.Visible = True
        Me.ddlIsddlApproval7.Visible = True
        Me.ddlIsddlApproval7.Enabled = False
        Me.txtApproved7Date.Visible = True
        Me.txtApproved7Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval10.Visible = False
        Else
            Me.ddlIsddlApproval10.Visible = True
        End If

        Me.ddlApproved8By.Visible = True
        Me.ddlApproved8By.Enabled = False
        Me.lblApproved8CFOHD.Visible = True
        Me.ddlIsddlApproval8.Enabled = False
        Me.txtApproved8Date.Visible = True
        Me.txtApproved8Date.Enabled = False

        Me.ddlApproved9By.Visible = True
        Me.ddlApproved9By.Enabled = False
        Me.lblApproved9CFOHD.Visible = True
        Me.ddlIsddlApproval9.Enabled = False
        Me.txtApproved9Date.Visible = True
        Me.txtApproved9Date.Enabled = False

        Me.ddlApproved10By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved10Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved10By.Visible = True
        Me.ddlApproved10By.Enabled = False
        Me.lblApproved10FA.Visible = True
        Me.ddlIsddlApproval10.Enabled = False
        Me.txtApproved10Date.Visible = True
        Me.txtApproved10Date.Enabled = False

        Me.ApprovalSequence_1.Text = 10
        Me.txthdnApprovalSequence.Text = "Approval10"
    End Sub
    Private Sub EnableNDisableApproval_11()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2Df.Visible = True
        Me.ddlIsddlApproval2.Visible = True
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        Me.ddlApproved3By.Visible = True
        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3GM.Visible = True
        Me.ddlIsddlApproval3.Visible = True
        Me.ddlIsddlApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4DFOPS.Visible = True
        Me.ddlIsddlApproval4.Visible = True
        Me.ddlIsddlApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlApproved5By.Visible = True
        Me.ddlApproved5By.Enabled = False
        Me.lblApproval5CorpHOD.Visible = True
        Me.ddlIsddlApproval5.Visible = True
        Me.ddlIsddlApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

        Me.ddlApproved6By.Visible = True
        Me.ddlApproved6By.Enabled = False
        Me.lblApproval6VPOPS.Visible = True
        Me.ddlIsddlApproval6.Visible = True
        Me.ddlIsddlApproval6.Enabled = False
        Me.txtApproved6Date.Visible = True
        Me.txtApproved6Date.Enabled = False

        Me.ddlApproved7By.Visible = True
        Me.ddlApproved7By.Enabled = False
        Me.lblApproved7CFO.Visible = True
        Me.ddlIsddlApproval7.Visible = True
        Me.ddlIsddlApproval7.Enabled = False
        Me.txtApproved7Date.Visible = True
        Me.txtApproved7Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval11.Visible = False
        Else
            Me.ddlIsddlApproval11.Visible = True
        End If

        Me.ddlApproved8By.Visible = True
        Me.ddlApproved8By.Enabled = False
        Me.lblApproved8CFOHD.Visible = True
        Me.ddlIsddlApproval8.Enabled = False
        Me.txtApproved8Date.Visible = True
        Me.txtApproved8Date.Enabled = False


        Me.ddlApproved9By.Visible = True
        Me.ddlApproved9By.Enabled = False
        Me.lblApproved9CFOHD.Visible = True
        Me.ddlIsddlApproval9.Enabled = False
        Me.txtApproved9Date.Visible = True
        Me.txtApproved9Date.Enabled = False

        Me.ddlApproved10By.Visible = True
        Me.ddlApproved10By.Enabled = False
        Me.lblApproved10FA.Visible = True
        Me.ddlIsddlApproval10.Enabled = False
        Me.txtApproved10Date.Visible = True
        Me.txtApproved10Date.Enabled = False

        Me.ddlApproved11By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved11Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved11By.Visible = True
        Me.ddlApproved11By.Enabled = False
        Me.lblApproved11FA.Visible = True
        Me.ddlIsddlApproval11.Enabled = False
        Me.txtApproved11Date.Visible = True
        Me.txtApproved11Date.Enabled = False
        Me.ApprovalSequence_1.Text = 11
        Me.txthdnApprovalSequence.Text = "Approval11"
    End Sub
    Private Sub EnableNDisableApproval_12()

        Me.ddlApproved1By.Enabled = False
        Me.ddlApproved1By.Visible = True
        Me.txtApproved1Date.Enabled = False
        Me.txtApproved1Date.Visible = True
        Me.ddlIsApproved1.Enabled = False
        Me.ddlIsApproved1.Visible = True
        Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSubmit.Visible = False
            btnSaveasDraft.Visible = False
            btnApproved.Visible = True
            btnDisApproved.Visible = True
            btnSentBack.Visible = True
        End If
        Me.ddlApproved2By.Visible = True
        Me.ddlApproved2By.Enabled = False
        Me.lblApproval2Df.Visible = True
        Me.ddlIsddlApproval2.Visible = True
        Me.ddlIsddlApproval2.Enabled = False
        Me.txtApproved2Date.Visible = True
        Me.txtApproved2Date.Enabled = False

        Me.ddlApproved3By.Visible = True
        Me.ddlApproved3By.Enabled = False
        Me.lblApproval3GM.Visible = True
        Me.ddlIsddlApproval3.Visible = True
        Me.ddlIsddlApproval3.Enabled = False
        Me.txtApproved3Date.Visible = True
        Me.txtApproved3Date.Enabled = False

        Me.ddlApproved4By.Visible = True
        Me.ddlApproved4By.Enabled = False
        Me.lblApproval4DFOPS.Visible = True
        Me.ddlIsddlApproval4.Visible = True
        Me.ddlIsddlApproval4.Enabled = False
        Me.txtApproved4Date.Visible = True
        Me.txtApproved4Date.Enabled = False

        Me.ddlApproved5By.Visible = True
        Me.ddlApproved5By.Enabled = False
        Me.lblApproval5CorpHOD.Visible = True
        Me.ddlIsddlApproval5.Visible = True
        Me.ddlIsddlApproval5.Enabled = False
        Me.txtApproved5Date.Visible = True
        Me.txtApproved5Date.Enabled = False

        Me.ddlApproved6By.Visible = True
        Me.ddlApproved6By.Enabled = False
        Me.lblApproval6VPOPS.Visible = True
        Me.ddlIsddlApproval6.Visible = True
        Me.ddlIsddlApproval6.Enabled = False
        Me.txtApproved6Date.Visible = True
        Me.txtApproved6Date.Enabled = False

        Me.ddlApproved7By.Visible = True
        Me.ddlApproved7By.Enabled = False
        Me.lblApproved7CFO.Visible = True
        Me.ddlIsddlApproval7.Visible = True
        Me.ddlIsddlApproval7.Enabled = False
        Me.txtApproved7Date.Visible = True
        Me.txtApproved7Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            Me.ddlIsddlApproval12.Visible = False
        Else
            Me.ddlIsddlApproval12.Visible = True
        End If

        Me.ddlApproved8By.Visible = True
        Me.ddlApproved8By.Enabled = False
        Me.lblApproved8CFOHD.Visible = True
        Me.ddlIsddlApproval8.Enabled = False
        Me.txtApproved8Date.Visible = True
        Me.txtApproved8Date.Enabled = False


        Me.ddlApproved9By.Visible = True
        Me.ddlApproved9By.Enabled = False
        Me.lblApproved9CFOHD.Visible = True
        Me.ddlIsddlApproval9.Enabled = False
        Me.txtApproved9Date.Visible = True
        Me.txtApproved9Date.Enabled = False

        Me.ddlApproved10By.Visible = True
        Me.ddlApproved10By.Enabled = False
        Me.lblApproved10FA.Visible = True
        Me.ddlIsddlApproval10.Enabled = False
        Me.txtApproved10Date.Visible = True
        Me.txtApproved10Date.Enabled = False

        Me.ddlApproved11By.Visible = True
        Me.ddlApproved11By.Enabled = False
        Me.lblApproved11FA.Visible = True
        Me.ddlIsddlApproval11.Enabled = False
        Me.txtApproved11Date.Visible = True
        Me.txtApproved11Date.Enabled = False

        Me.ddlApproved12By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApproved12Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        Me.ddlApproved12By.Visible = True
        Me.ddlApproved12By.Enabled = False
        Me.lblApproved12FA.Visible = True
        Me.ddlIsddlApproval12.Enabled = False
        Me.txtApproved12Date.Visible = True
        Me.txtApproved12Date.Enabled = False
        Me.ApprovalSequence_1.Text = 12
        Me.txthdnApprovalSequence.Text = "Approval12"

    End Sub

#End Region

#Region "Web Methods"

    <System.Web.Script.Services.ScriptMethod>
    <System.Web.Services.WebMethod>
    Public Shared Function GetDepartmentList(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As List(Of String) = New List(Of String)()
        dt = CType(HttpContext.Current.Session("Department"), DataTable)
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
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Department_ID").ToString() & " | " + dvr("Name").ToString(), dvr("Name").ToString()))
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

#End Region

End Class