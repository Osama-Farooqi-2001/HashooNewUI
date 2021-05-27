Imports System.Data.SqlClient
Imports System.Data
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports System.Web.Services
Imports System.Net.Mail
Imports System.Net.Mail.MailMessage
Imports System.IO
Imports iTextSharp.text.pdf
Imports iTextSharp.text

Partial Class WebInventory_Receipt
    Inherits System.Web.UI.Page

#Region "Declaration"
    Private _cls As clsSetup
    Private _objDataDetail As Receipt_Detail
    Private _myDs As DataSet
    Private _myCnn As SqlConnection
    Private _myTrans As SqlTransaction
    Dim ReceiptFormID As Integer = 163
    Private matchOrderQty As Double
    Private OrderQty As Double
    Dim POTransID As String
    Dim Activity_Type_ID As Integer
#End Region

#Region "Procedure"

    Public Function CreateReceiptSourceDetailTable() As DataTable
        Dim dt As New DataTable
        dt.Columns.Add("Receipt_Source_ID")
        dt.Columns.Add("IR_ID")
        'dt.Columns.Add("AMR_ID")
        dt.Columns.Add("MPR_ID")
        dt.Columns.Add("PO_ID")
        dt.Columns.Add("PR_ID")

        Return dt
    End Function

    'Public Function CreateBranchDetailTable() As DataTable
    '    Dim dt As New DataTable
    '    dt.Columns.Add("Branch_Name")
    '    dt.Columns.Add("Branch_Code")
    '    Return dt
    'End Function
    Private Sub setDefaults()    ' will run when user prepare new form
        txtPreparedBy.Text = Session("UserName")
        txtPreparedBy.ToolTip = Session("UserName")
        txtReceivingDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        'txtBillingDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        txtTransactionID.ReadOnly = False
        txtTransactionID.Enabled = False
    End Sub
    Private Sub setInputEnabled(ByVal _value As Boolean)
        Me.ddlDocumentID.Enabled = _value
        Me.ddlWarehouseID.Enabled = _value
        Me.dgReceiptDetail.Columns(1).Visible = _value

        Me.ddlSourceType.Visible = False
        Me.btnAddItem.Visible = _value

        Me.ddlOriginTypeID.Enabled = False
        Me.txtOriginID.Enabled = _value

        Me.btnAddItem.Enabled = _value
        Me.gvReceiptSourceDetail.Columns(0).Visible = _value
        Me.gvReceiptSourceDetail.ShowFooter = _value

        dgReceiptDetail.ShowFooter = False
        txtIssueRef.Enabled = _value
        Dim lv As ListView

        lv = CType(Me.tabPanelPO.FindControl("lvReceiptTemplate"), ListView)
        lv.Enabled = _value
        SetCostingEnabled(_value)
        txtTransactionID.Visible = False
        lblReceiptID.Visible = False
        txtReceivingDate.Enabled = _value
        imgReceivingDate.Visible = _value
        txtPreparedBy.ReadOnly = True
        txtPreparedDate.ReadOnly = True
        txtGivenBy.ReadOnly = True
        txtGivenDate.ReadOnly = True
        txtCheckedBy.ReadOnly = True
        txtCheckedDate.ReadOnly = True
        chkGivenByApproved.Enabled = False
        txtApprove2By.ReadOnly = True
        txtApprove2Date.ReadOnly = True
        chkCheckedByApproved.Enabled = False
        chkApprove2ByApproved.Enabled = False
        pnlCollapsible_Approvals.Visible = False
        lblerror.Text = ""
        txtGivenBy.Visible = False
        'txtApprove2By.Visible = False
        'txtApprove2Date.Visible = False
        txtGivenDate.Visible = False
        chkGivenByApproved.Visible = False
        'chkApprove2ByApproved.Visible = False
        revReceiveDate.Enabled = False
        'revTransactionID.Enabled = False
        revPreparedDate.Enabled = False
        rfvPreparedDate.Enabled = False
        rfvDocumentID.Enabled = False
        rfvOriginID.Enabled = False
        rfvOriginTypeID.Enabled = False
        rfvReceiveDate.Enabled = False
        ' rfvTransactionID.Enabled = False
        rfvWarehouseID.Enabled = False
        rfvPreparedBy.Enabled = False

        If Request.QueryString("OperationMode") = "Edit" Then

            Me.gvAttachmentDetail.Columns(0).Visible = False
            Me.gvReceiptSourceDetail.Columns(0).Visible = False
            Me.gvAttachmentDetail.ShowFooter = False
            Me.ddlDocumentID.Enabled = False
            Me.ddlWarehouseID.Enabled = False
            Me.ddlOriginTypeID.Enabled = False
            Me.txtOriginID.Enabled = False
            Me.txtReceivingDate.Enabled = False
            Me.txtIssueRef.Enabled = False
            Me.lblReceiptID.Text = "Receipt ID"
            Me.txtTransactionID.Visible = True
            Me.pnlCollapsible_Approvals.Visible = True

            Me.lblReceiptID.Visible = True
            For Each DataGridItem As DataGridItem In dgReceiptDetail.Items
                Dim imgManufacturingDate As System.Web.UI.WebControls.Image = DirectCast(DataGridItem.FindControl("imgManufacturingDate"), System.Web.UI.WebControls.Image)
                Dim imgExpiryDate As System.Web.UI.WebControls.Image = DirectCast(DataGridItem.FindControl("imgExpiryDate"), System.Web.UI.WebControls.Image)
                imgManufacturingDate.Visible = False
                imgExpiryDate.Visible = False
            Next

        End If

    End Sub
    Sub SetCostingEnabled(ByVal _value As Boolean)
        Dim lv As ListView
        lv = CType(Me.tabExpenseDetail.FindControl("lvExpenseType"), ListView)
        lv.Enabled = _value
        lv = CType(Me.tabPanelFinancialSummary.FindControl("lvFinancialSummary"), ListView)
        lv.Enabled = _value
    End Sub
    Sub SetCostingEditEnable(ByVal _value As Boolean)
        Dim lv As ListView
        lv = CType(Me.tabExpenseDetail.FindControl("lvExpenseType"), ListView)
        lv.Enabled = _value
        lv = CType(Me.tabPanelFinancialSummary.FindControl("lvFinancialSummary"), ListView)
        lv.Enabled = _value
    End Sub
    Sub SetExpenseTypeEnable(ByVal _value As Boolean)
        Dim lv As ListView
        lv = CType(Me.tabExpenseDetail.FindControl("lvExpenseType"), ListView)
        lv.Enabled = _value
    End Sub
    Private Sub fillDDL()
        Dim _ds As DataSet = _objDataDetail.GetStartupData(User.Identity.Name)

        fillddlDocumentID(_ds.Tables(0))
        fillddlWarehouseid(_ds.Tables(1))
        HttpContext.Current.Session("EmployeeList") = _ds.Tables(2)
        lblPropertyID.Text = _ds.Tables(3).Rows(0)(0)
        lblProperty.Text = _ds.Tables(3).Rows(0)(1)
        fillddlOriginType()
        Session("AMRAttachmentTypeTable") = _ds.Tables(4)

    End Sub
    Public Function fillddlExpenseType() As DataTable

        Return CType(Session("DTExpense"), DataTable)
    End Function
    Private Sub fillddlOriginType()
        Dim _myTable As DataTable
        AppUtility.setConfig()
        _myTable = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Tables(0)
        ddlOriginTypeID.DataSource = _myTable
        ddlOriginTypeID.DataTextField = "Name"
        ddlOriginTypeID.DataValueField = "id"
        ddlOriginTypeID.DataBind()
        ddlOriginTypeID.Items.Insert(0, New System.Web.UI.WebControls.ListItem("-- Select --", "", True))
        ddlOriginTypeID.SelectedIndex = 0
        ddlOriginTypeID.SelectedValue = "0"
    End Sub
    Private Sub fillddlOriginID(ByVal _OriginTypeID As String, ByVal _ID As String)

        Dim _ds As DataSet = _objDataDetail.GetOrginTypeID(_OriginTypeID, "", AppUtility.SelectedCompanyID, lblPropertyID.Text)
        If _ds.Tables(0).Rows.Count > 0 Or Not IsNothing(_ds.Tables(0)) Then
            HttpContext.Current.Session("OriginData") = _ds.Tables(0)
        End If

        'ddlOriginID.DataSource = _ds.Tables(0)
        'ddlOriginID.DataTextField = "Name"
        'ddlOriginID.DataValueField = "ID"
        'ddlOriginID.DataBind()
        'ddlOriginID.Items.Insert(0, New System.Web.UI.WebControls.ListItem("-- Select --", ""))
        'ddlOriginID.SelectedIndex = 0

    End Sub
    Private Sub fillddlDocumentID(ByVal _dt As DataTable)
        ddlDocumentID.DataSource = _dt
        ddlDocumentID.DataTextField = "Name"
        ddlDocumentID.DataValueField = "Form_id"
        ddlDocumentID.DataBind()
        ddlDocumentID.Items.Insert(0, New System.Web.UI.WebControls.ListItem("-- Select --", String.Empty))
        ddlDocumentID.SelectedIndex = 0
    End Sub
    Function sendSupplierEmail(ToEmail As String, Subject As String, dtPR As DataTable, dtitem As DataTable, netPayable As Decimal) As Integer
        Try
            Dim MailBody(19) As String

            MailBody(0) = "Respected Supplier"
            MailBody(1) = "Receipt on UBL P2P Portal has been marked and delivery has been made for the requested item(s):"
            MailBody(2) = "Receipt No.: "
            MailBody(3) = txtTransactionID.Text
            MailBody(4) = "PO No.: "
            MailBody(5) = ViewState("POID")
            MailBody(6) = "Item: "
            MailBody(7) = dtitem.Rows(0)("Name")
            MailBody(8) = "Description: "
            MailBody(9) = dtitem.Rows(0)("Description")
            MailBody(10) = "Serial No.: "
            MailBody(11) = ViewState("SerialNo")
            MailBody(12) = "Unit Price (PKR): "
            MailBody(13) = Math.Round(Convert.ToDecimal(dtitem.Rows(0)("Unit_Price"))).ToString("###,##0.##")
            MailBody(14) = "Quantity: "
            MailBody(15) = Convert.ToDecimal(dtitem.Rows(0)("Receive_Quantity").ToString()).ToString("###,##0.##")
            MailBody(16) = "Total Price (PKR): "
            MailBody(17) = Math.Round(Convert.ToDecimal(netPayable)).ToString("###,##0.##")
            MailBody(18) = "Supplier: &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + txtOriginID.Text

            Dim EmailFormating As EmailFormating = New EmailFormating
            EmailFormating.SendEmail(ToEmail, Subject, MailBody, 3, , , , txtTransactionID.Text.Trim())

            Return 1
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Function sendOrderForEmail(ToEmail As String, Subject As String, dtPR As DataTable, dtitem As DataTable, netPayable As Decimal, Optional ByVal CcEmail As String = Nothing) As Integer
        Try
            Dim MailBody(19) As String
            MailBody(0) = "Respected User"

            MailBody(1) = "Receipt against your PR has been marked and accepted successfully. Details are as follows:"

            MailBody(2) = "Receipt No.: "
            MailBody(3) = txtTransactionID.Text + " Ref PR No. " + dtPR.Rows(0)("Source_Transaction_ID")
            MailBody(4) = "PO No.: "
            MailBody(5) = ViewState("POID")
            MailBody(6) = "Item: "
            MailBody(7) = dtitem.Rows(0)("Name")
            MailBody(8) = "Description: "
            MailBody(9) = dtitem.Rows(0)("Description")
            MailBody(10) = "Serial No.: "
            MailBody(11) = ViewState("SerialNo")
            MailBody(12) = "Unit Price (PKR): "
            MailBody(13) = Math.Round(Convert.ToDecimal(dtitem.Rows(0)("Unit_Price"))).ToString("###,##0.##")
            MailBody(14) = "Quantity: "
            MailBody(15) = Convert.ToDecimal(dtitem.Rows(0)("Receive_Quantity").ToString()).ToString("###,##0.##")
            MailBody(16) = "Total Price (PKR): "
            MailBody(17) = Math.Round(Convert.ToDecimal(netPayable)).ToString("###,##0.##")
            MailBody(18) = "Supplier: &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + txtOriginID.Text + "<br><br>" + "Please click following link to view details of Receipt: " + "<br>" + System.Configuration.ConfigurationManager.AppSettings("DashboardLink")

            Dim EmailFormating As EmailFormating = New EmailFormating
            EmailFormating.SendEmail(ToEmail, Subject, MailBody, 3, CcEmail, , , txtTransactionID.Text.Trim())

            Return 1
        Catch ex As Exception
            Return 0
        End Try
    End Function
    Private Sub sendMail()
        Try
            Dim str As String
            Dim _emailDomain As String = AppUtility.GetEmailDomain
            Dim EmailTo, OrderFor_InvoiceAppover, PreparedBy As String, Subject As String
            Dim dt As DataTable = _cls.QueryTable("select Email from Setup_Supplier_Master Where Supplier_ID =" + Me.hdnOriginID.Value)
            Dim dt1 As DataTable = _cls.QueryTable("select email from SETUP_EMPLOYEE_PERSONAL_MASTER where Employee_ID = (select Order_From_PR from PURCHASE_ORDER_MASTER Where Transaction_ID ='" + ViewState("POID") + "')")

            Dim dtPreparedBy As DataTable = _cls.QueryTable("select email from SETUP_EMPLOYEE_PERSONAL_MASTER where User_ID = (select Make_ID from RECEIPT_MASTER Where Transaction_ID ='" + txtTransactionID.Text + "')")

            Dim dtPR As DataTable = _cls.QueryTable("SELECT POSD.Source_Transaction_ID FROM PURCHASE_ORDER_MASTER POM inner join PURCHASE_ORDER_SOURCE_DETAIL POSD on  POSD.Purchase_Order_ID = POM.Purchase_Order_ID WHERE Transaction_ID = '" + ViewState("POID") + "'")
            Dim dtitem As DataTable = _cls.QueryTable("SELECT cast(POID.Item_Description as nvarchar(max)) AS Description,POID.Quantity AS Receive_Quantity,ISNULL(POID.Unit_Price,0) AS Unit_Price,ISIM.Name,ISNULL(POM.STax_Wth_Hold,0) AS Income_Tax_WH_Perc,ISNULL(POM.WHT_RATE,0) AS Sales_Tax_WH_Perc,SUM(ISNULL(POID.Tax_Rate,0)) AS Tax_Rate FROM PURCHASE_ORDER_MASTER POM inner join PURCHASE_ORDER_ITEM_DETAIL POID on  POID.Purchase_Order_ID = POM.Purchase_Order_ID inner join INVENTORY_setup_item_master ISIM on ISIM.Item_ID = POID.Item_ID WHERE Transaction_ID = '" + ViewState("POID") + "' group by ISIM.Name,cast(POID.Item_Description as nvarchar(max)),POID.Quantity,POID.Unit_Price,POM.STax_Wth_Hold,POM.WHT_RATE")
            Dim TotalPrice As Decimal
            Dim Tax As Decimal
            Dim Income_Tax_WH_Perc As Decimal
            Dim Sales_Tax_WH_Perc As Decimal
            Dim salesTaxTotal As Decimal

            Income_Tax_WH_Perc = CType(dtitem.Rows(0)("Income_Tax_WH_Perc"), Decimal)
            Sales_Tax_WH_Perc = CType(dtitem.Rows(0)("Sales_Tax_WH_Perc"), Decimal)
            Tax = CType(dtitem.Rows(0)("Tax_Rate"), Decimal)
            salesTaxTotal = ((CType(dtitem.Rows(0)("Unit_Price"), Decimal) * CType(dtitem.Rows(0)("Receive_Quantity"), Decimal)) * Tax) / 100
            TotalPrice = CType(dtitem.Rows(0)("Unit_Price"), Decimal) * CType(dtitem.Rows(0)("Receive_Quantity"), Decimal)
            Dim Income_Tax_WH_Amount As Decimal = ((Tax * Sales_Tax_WH_Perc) / 100)
            Dim Sales_Tax_WH_Amount As Decimal = ((TotalPrice * Income_Tax_WH_Perc) / 100)
            Dim netPayable As Decimal = TotalPrice + salesTaxTotal - Income_Tax_WH_Amount - Sales_Tax_WH_Amount

            If dt.Rows.Count > 0 Then
                EmailTo = dt.Rows(0)("Email")
                OrderFor_InvoiceAppover = dt1.Rows(0)("email") + ";" + ConfigurationManager.AppSettings("InvoiceAccountOfficer")
                PreparedBy = dtPreparedBy.Rows(0)("email")
                Me.lblerror.Text = ""
            Else
                Me.lblerror.Text = "Supplier's email address is not defined in profile!"
                Exit Sub
            End If

            Dim result As Integer

            If rdbPartialQtyReceived.Checked = False And chkCheckedByApproved.Checked = True Then
                Subject = "UBL Procure-To-Pay " & txtTransactionID.Text
                'Subject = System.Configuration.ConfigurationManager.AppSettings("BuyerCompanyNameShort") + " Receipt No. " & txtTransactionID.Text & " generated against PO No." & ViewState("POID") & " Full Quantity Received!"
                result = sendSupplierEmail(EmailTo, Subject, dtPR, dtitem, netPayable)
                If result = 1 Then
                    str = _objDataDetail.InsertEmailLogs(ReceiptFormID, txtTransactionID.Text.Trim(), hdnOriginID.Value, EmailTo, "E", "S")
                End If

                'For OrderFor
                'Subject = "Email from UBL Procure-to-Pay for Receipt # " & txtTransactionID.Text & " against PO No." & ViewState("POID") & " Full Quantity Received!"
                Subject = "UBL Procure-To-Pay " & txtTransactionID.Text
                'Subject = "Receipt No. " & txtTransactionID.Text & " generated against PO No." & ViewState("POID") & " Full Quantity Received!"
                result = sendOrderForEmail(PreparedBy, Subject, dtPR, dtitem, netPayable, OrderFor_InvoiceAppover)
                If result = 1 Then
                    str = _objDataDetail.InsertEmailLogs(ReceiptFormID, txtTransactionID.Text.Trim(), hdnOriginID.Value, OrderFor_InvoiceAppover, "E", "E")
                End If

            ElseIf chkCheckedByApproved.Checked = True Then
                ''For Supplier
                'Subject = "Email from UBL Procure-to-Pay for Receipt # " & txtTransactionID.Text & " against PO No." & ViewState("POID") & " Partial Quantity Received!"
                Subject = "UBL Procure-To-Pay " & txtTransactionID.Text
                'Subject = System.Configuration.ConfigurationManager.AppSettings("BuyerCompanyNameShort") + " Receipt No. " & txtTransactionID.Text & " generated against PO No." & ViewState("POID") & " Partial Quantity Received!"
                result = sendSupplierEmail(EmailTo, Subject, dtPR, dtitem, netPayable)
                If result = 1 Then
                    str = _objDataDetail.InsertEmailLogs(ReceiptFormID, txtTransactionID.Text.Trim(), hdnOriginID.Value, EmailTo, "E", "S")
                End If

                ''For OrderFor
                'Subject = "Receipt No. " & txtTransactionID.Text & " generated against PO No." & ViewState("POID") & " Partial Quantity Received!"
                'Subject = "Email from UBL Procure-to-Pay for Receipt # " & txtTransactionID.Text & " against PO No." & ViewState("POID") & " Partial Quantity Received!"
                Subject = "UBL Procure-To-Pay " & txtTransactionID.Text
                result = sendOrderForEmail(PreparedBy, Subject, dtPR, dtitem, netPayable, OrderFor_InvoiceAppover)
                If result = 1 Then
                    str = _objDataDetail.InsertEmailLogs(ReceiptFormID, txtTransactionID.Text.Trim(), hdnOriginID.Value, OrderFor_InvoiceAppover, "E", "E")
                End If
            End If
        Catch ex As Exception
            Me.lblerror.Text = "SMTP problem , email is not sent!"
        End Try
    End Sub
    Private Sub fillddlWarehouseid(ByVal _dt As DataTable)
        ddlWarehouseID.DataSource = _dt
        ddlWarehouseID.DataTextField = "Name"
        ddlWarehouseID.DataValueField = "id"
        ddlWarehouseID.DataBind()
        Me.ddlWarehouseID.Items.Insert(0, New System.Web.UI.WebControls.ListItem("-- Select --", ""))
        Me.ddlWarehouseID.SelectedIndex = -1
    End Sub
    Function fillddlItemStatus() As DataTable
        If Session("ItemStatus") Is Nothing Then
            Dim _ds As New DataSet
            _ds.ReadXml(Request.PhysicalApplicationPath & "Inventory\xml\ItemStatus.xml")
            Session("ItemStatus") = _ds
        End If

        Return CType(Session("ItemStatus"), DataSet).Tables(0)

    End Function
    Function fillddlItemType() As DataTable

        If HttpContext.Current.Session("DSItemType") Is Nothing Then
            Dim _ds As New DataSet
            _ds.ReadXml(Request.PhysicalApplicationPath & "Inventory\xml\ItemType.xml")
            HttpContext.Current.Session("DSItemType") = _ds
        End If
        Return CType(HttpContext.Current.Session("DSItemType"), DataSet).Tables(0)

    End Function
    Function fillddlNatureID() As DataTable
        ' calling in datagrid
        Dim _myTable As DataTable

        If Session("DSNature") Is Nothing Then
            '_myTable = _cls.QueryTable("select D.Nature_ID,N.Nature from setup_form_detail D,setup_Nature_master N where D.Nature_ID = N.Nature_ID and D.Form_ID='" & ddlDocumentID.SelectedValue & "' order by 2")
            _myTable = _cls.QueryTable("select N.Item_Nature_ID Nature_ID,N.Item_Nature Nature from SETUP_ITEM_NATURE_MASTER N order by 1")

            Session("DSNature") = _myTable
        End If

        Return CType(Session("DSNature"), DataTable)

    End Function
    Private Sub fillReceiptFinancialSummary()
        Dim _myTable As DataTable = CType(_objDataDetail.ReceiptFinancialSummary(Me.txtTransactionID.Text.Trim), DataTable)
        If Not _myTable Is Nothing Then
            Me.lvFinancialSummary.DataSource = _myTable
            Me.lvFinancialSummary.DataBind()
        Else
        End If
    End Sub
    Private Sub fillDGReceiptDetail(ByVal POTransID As String, ByVal Rec_Quantities As String, ByVal Item_IDs As String, ByVal Item_Description As String, ByVal Item_Serial_No As String)
        Dim _myTable As DataSet = CType(_objDataDetail.GetDetailData(Me.txtTransactionID.Text.Trim, POTransID, Rec_Quantities, Item_IDs, Item_Description, Item_Serial_No), DataSet)
        Me.dgReceiptDetail.Visible = True
        Me.dgReceiptDetail.Columns(0).Visible = False
        txtNetAmount.Visible = False
        If _myTable.Tables(0).Rows.Count > 0 Then
            Dim totRecQty As Object = _myTable.Tables(0).Compute("Sum(iReceived_Qty)", "")

            If _myTable.Tables(0).Rows(0)("Ordered_Quantity").ToString() = Convert.ToDecimal(totRecQty) Then

                lvReceiptTemplate.Enabled = False
            Else
                lvReceiptTemplate.Enabled = True
            End If
        Else
            lvReceiptTemplate.Enabled = True
        End If

        ViewState("Receipt_detail_data") = _myTable
        dgReceiptDetail.DataSource = _myTable
        dgReceiptDetail.DataBind()
        If _myTable.Tables(0).Rows.Count > 0 Then
            dgReceiptDetail.ShowFooter = False
            dgReceiptDetail.Enabled = False
            btnSave.Visible = False
            btnCalculateTotalPrice.Visible = False
        End If

    End Sub
    Public Sub LoadReceiptSourceDetail(ByVal dtReceiptSourceDetail As DataTable)

        If Request.QueryString("OperationMode") = "Edit" Then
            Dim _ds As DataSet = _objDataDetail.GetFillPOSourceGridByTransactionID(hdnOriginID.Value, lblPropertyID.Text, User.Identity.Name, Request.QueryString("TransactionID").ToString)
            dtReceiptSourceDetail = _ds.Tables(0)
        End If


        Me.gvReceiptSourceDetail.Visible = True

        If dtReceiptSourceDetail.Rows.Count = 0 Then

            Me.gvReceiptSourceDetail.DataSource = Nothing
            Me.gvReceiptSourceDetail.DataBind()


        Else
            ViewState("ReceiptSourceDetailID") = dtReceiptSourceDetail.Rows(dtReceiptSourceDetail.Rows.Count - 1)("Purchase_Order_ID")

            If ViewState("Transaction_ID") > 0 Then

                Me.gvReceiptSourceDetail.ShowFooter = False
                Me.gvReceiptSourceDetail.DataSource = dtReceiptSourceDetail
                Me.gvReceiptSourceDetail.DataBind()
            Else
                Me.gvReceiptSourceDetail.DataSource = dtReceiptSourceDetail
                Me.gvReceiptSourceDetail.DataBind()
            End If

        End If

    End Sub
    Private Sub FillReceiptDetailPO()
        Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = CreateReceiptDetail()

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
        Dim POIDString, POID As String

        POID = "a"

        For r As Integer = 0 To dt.Rows.Count - 1
            POIDString = IIf(IsDBNull(dt.Rows(r)("PO_ID")), String.Empty, dt.Rows(r)("PO_ID"))
            POID = POID & "," & POIDString
        Next

        Dim rst As Result = _objDataDetail.ReceiptTemplateByPO(txtPurchaseOrder_ID.Text, ddlWarehouseID.SelectedValue)
        If rst.IsSuccessful = False Then
            Me.lblerror.Text = rst.Message
            Exit Sub
        Else
            If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                Me.lblerror.Text = "Please select purchase order from PO Detail."
                Exit Sub
            End If
            Me.lblerror.Text = ""

            Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = rst.ResultSet.Tables(0)
            Me.dgReceiptDetail.DataSource = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
            Me.dgReceiptDetail.DataBind()


            For Each DataGridItem As DataGridItem In dgReceiptDetail.Items

                Dim IsSeriallized As Label = DirectCast(DataGridItem.FindControl("lblIsSerialized"), Label)
                Dim Serial_No As TextBox = DirectCast(DataGridItem.FindControl("txtSerialNo"), TextBox)
                Dim Rec_Qty As TextBox = DirectCast(DataGridItem.FindControl("txtReceived_Qty"), TextBox)
                Dim Tole_Qty As TextBox = DirectCast(DataGridItem.FindControl("txttoleranceqty"), TextBox)

                If (IsSeriallized.Text = "Yes") Then
                    Serial_No.Enabled = True
                    Rec_Qty.Enabled = False
                    Rec_Qty.Text = 1
                    Tole_Qty.Enabled = False
                Else
                    Serial_No.Enabled = False
                    Rec_Qty.Enabled = True
                    Tole_Qty.Enabled = True
                End If

            Next

            ViewState("Receipt_detail_data") = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
        End If
    End Sub
    Private Sub FillPO()
        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
        Dim POIDString, POID As String

        POID = "a"

        For r As Integer = 0 To dt.Rows.Count - 1
            POIDString = IIf(IsDBNull(dt.Rows(r)("PO_ID")), String.Empty, dt.Rows(r)("PO_ID"))
            POID = POID & "," & POIDString
        Next

        Dim rst As Result = _objDataDetail.ReceiptTemplateByPO(txtPurchaseOrder_ID.Text, ddlWarehouseID.SelectedValue)
        If rst.IsSuccessful = False Then
            Me.lblerror.Text = rst.Message
            Exit Sub
        Else
            If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                Me.lblerror.Text = "No item exist."
                Exit Sub
            End If
            Me.lblerror.Text = ""
            Me.lvReceiptTemplate.DataSource = rst.ResultSet.Tables(0)
            Me.lvReceiptTemplate.DataBind()
        End If
    End Sub
    Private Sub FillMPR()

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
        Dim MPRIDString, MPRID As String

        MPRID = "a"
        For r As Integer = 0 To dt.Rows.Count - 1
            MPRIDString = IIf(IsDBNull(dt.Rows(r)("MPR_ID")), String.Empty, dt.Rows(r)("MPR_ID"))
            MPRID = MPRID & "," & MPRIDString
        Next

        Dim rst As Result = _objDataDetail.ReceiptTemplateByMPR(MPRID)
        If rst.IsSuccessful = False Then
            Me.lblerror.Text = rst.Message
            Exit Sub
        Else
            If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                Me.lblerror.Text = "No item exists!"
                Exit Sub
            End If
            Try

                Me.lblerror.Text = ""
                Me.lvReceiptTemplate.DataSource = rst.ResultSet.Tables(0)
                Me.lvReceiptTemplate.DataBind()
            Catch ex As Exception

            End Try
        End If
    End Sub
    Private Sub FillAMR()

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
        Dim AMRIDString, AMRID As String

        AMRID = "a"

        For r As Integer = 0 To dt.Rows.Count - 1
            AMRIDString = IIf(IsDBNull(dt.Rows(r)("AMR_ID")), String.Empty, dt.Rows(r)("AMR_ID"))
            AMRID = AMRID & "," & AMRIDString
        Next

        Dim rst As Result = _objDataDetail.ReceiptTemplateByAMR(AMRID)
        If rst.IsSuccessful = False Then
            Me.lblerror.Text = rst.Message
            Exit Sub
        Else
            If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                Me.lblerror.Text = "No item exists!"
                Exit Sub
            End If

            Me.lblerror.Text = ""
            Me.lvReceiptTemplate.DataSource = rst.ResultSet.Tables(0)
            Me.lvReceiptTemplate.DataBind()
        End If
    End Sub
    Private Sub FillISSUE()

    End Sub
    Private Sub FillInspection()

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
        Dim IRIDString, IRID As String

        IRID = "a"

        For r As Integer = 0 To dt.Rows.Count - 1
            IRIDString = IIf(IsDBNull(dt.Rows(r)("IR_ID")), String.Empty, dt.Rows(r)("IR_ID"))
            IRID = IRID & "," & IRIDString
        Next

        Dim rst As Result = _objDataDetail.ReceiptTemplateByInspection(IRID)
        If rst.IsSuccessful = False Then
            Me.lblerror.Text = rst.Message
            Exit Sub
        Else
            If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                Me.lblerror.Text = "No item exists!"
                Exit Sub
            End If

            Me.lblerror.Text = ""
            Me.lvReceiptTemplate.DataSource = rst.ResultSet.Tables(0)
            Me.lvReceiptTemplate.DataBind()


        End If
    End Sub
    Private Sub txtClear()
        txtTransactionID.ReadOnly = False
        txtTransactionID.Text = ""
        ddlDocumentID.SelectedIndex = 0

        txtOriginID.Text = String.Empty
        ddlOriginTypeID.SelectedIndex = 0

        ddlWarehouseID.SelectedIndex = 0

        txtSendingReasonEdit.Text = ""

        lblerror.Text = ""

        setDefaults()

        dgReceiptDetail.DataSource = Nothing
        dgReceiptDetail.DataBind()
    End Sub
    Protected Function GetMDYDate(ByVal dt As String) As DateTime
        Dim sp() As String = dt.Split("/")
        Return DateTime.Parse(sp(1) + "/" + sp(0) + "/" + sp(2))
    End Function
    Private Function getFinancialDate() As DataTable
        Dim _myTable As DataTable
        Try

            _myTable = CType(_objDataDetail.getFinancialDate(), DataSet).Tables(0)

            Return _myTable

        Catch ex As Exception
            Response.Write(ex.ToString)
            Return Nothing
        End Try
    End Function
    Public Function SetItemStatusText(ByVal status As String) As String
        Select Case status
            Case "O"
                Return "Approved"
                'Exit Select
            Case "R"
                Return "Inspection"
                'Exit Function
            Case "F"
                Return "Rejected"
            Case Else
                Return status
        End Select
    End Function
    Protected Function CheckApprovalHierarchy(ByVal Approval_Req_Type As String) As Boolean
        Dim ReturnedValue As Boolean

        If (txthdnApprovalSequence.Text = "Approval1") Then

            If btnApprove.Text = txtApprovals.Text Then
                ReturnedValue = Approval1_ddlIsApproved1_SelectedValue_1()
                Return ReturnedValue

            ElseIf btnSentBack.Text = txtApprovals.Text Then
                ReturnedValue = Approval1_ddlIsApproved1_SelectedValue_2()
                Return ReturnedValue

            ElseIf (txthdnApprovalSequence.Text = "Approval2") Then

                If btnApprove.Text = txtApprovals.Text Then
                    ReturnedValue = Approval2_ddlIsApproved2_SelectedValue_1()
                    Return ReturnedValue

                ElseIf btnSentBack.Text = txtApprovals.Text Then
                    ReturnedValue = Approval2_ddlIsApproved2_SelectedValue_2()
                    Return ReturnedValue
                End If

            ElseIf (txthdnApprovalSequence.Text = "Approval3") Then

                If btnApprove.Text = txtApprovals.Text Then
                    ReturnedValue = Approval3_ddlIsApproved3_SelectedValue_1()
                    Return ReturnedValue

                ElseIf btnSentBack.Text = txtApprovals.Text Then
                    ReturnedValue = Approval3_ddlIsApproved3_SelectedValue_2()
                    Return ReturnedValue

                End If
            End If
        End If
        Return True
    End Function
    Public Sub fillGVAttachmentDetail()
        Dim rst As Result = _objDataDetail.GetAttachmentDetailDataBO(ViewState("Request_Master_ID"))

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
#End Region

#Region "Events"

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If _cls Is Nothing Then
            _cls = New clsSetup
        End If
        _objDataDetail = New Receipt_Detail
        Try
            ViewState("QueryString") = Me.hdnRoutingID.Value

            If Request.QueryString("OperationMode") = "Edit" Then
                If Not Session("RoutingReceiptTransactionID") Is Nothing Then
                    Me.hdnRoutingID.Value = Session("RoutingReceiptTransactionID")
                End If

                setInputEnabled(False)
                SetCostingEnabled(False)
                SetCostingEditEnable(False)
                'Me.btnAvgUnitPrice.Visible = True

                btnSave.Visible = False

                ViewState("QueryString") = Request.QueryString("TransactionID").ToString
            End If

            If Not Page.IsPostBack Then

                hdnROSD.Value = False
                Session("DTExpense") = Nothing
                Session("Items") = Nothing

                Session("UserName") = User.Identity.Name
                Dim blnLogin As Boolean = False

                If Session("InventoryUserRights") Is Nothing Then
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
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default4.aspx'</Script>")
                    Exit Sub
                End If

                If ViewState("QueryString") = "" Then
                    ViewState("OrderQty") = 0
                    ViewState("matchOrderQty") = 0
                    pnlCollapsible_Approvals.Visible = True
                    pnlApprovals.Visible = True
                    Me.TabReceipt.Visible = False
                    AppUtility.setConfig()

                    If HttpContext.Current.Session("DSFinancialDate") Is Nothing = False Then
                        Dim _dtTemp As DataTable = CType(HttpContext.Current.Session("DSFinancialDate"), DataTable)

                        If System.DateTime.Today.ToShortDateString() > CDate(_dtTemp.Rows(0)("End_Date")) Then
                            Response.Write("<Script Language=JavaScript>alert('New transaction is not allowed, because financial year has already ended! Please start new financial year balance process.')</Script>")
                            Response.Write("<Script Language=JavaScript>window.location.href='../default4.aspx'</Script>")
                            Exit Sub
                        End If
                    Else
                        Response.Write("<Script Language=JavaScript>window.location.href='../default4.aspx'</Script>")
                        Exit Sub
                    End If

                    txtClear()
                    ViewState("RecFound") = "0" 'Add mode validation in btnsave
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), ReceiptFormID, "CanPrepare") Then
                        setDefaults()
                        fillDDL()
                        setInputEnabled(True)
                        ddlDocumentID.SelectedValue = 1
                        FillbyDefaultValues() '' For by Default Values Add

                        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = CreateDCAttachmentDetailTable()
                        Me.LoadDCAttachmentDetail(Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"))

                        Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = CreateReceiptSourceDetailTable()
                        LoadReceiptSourceDetail(Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable"))

                    End If

                Else
                    lbtnRef.Visible = False
                    txtTransactionID.Text = ViewState("QueryString")
                    txtTransactionID.ReadOnly = True

                    btnSave.Visible = True

                    pnlApprovals.Visible = True
                    pnlCollapsible_Approvals.Visible = True

                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), ReceiptFormID) Then
                        Dim rows() As DataRow
                        rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + ReceiptFormID.ToString())
                        fillDDL()
                        fillData()

                        Me.TabReceipt.ActiveTabIndex = 0

                        'If ViewState("SentTo") <> User.Identity.Name Then
                        '    setInputEnabled(False)
                        '    If UtilityMethods.IsRightAllowed(rows(0), "CanApprove2") Then '' 2=Approved By (Approve2By)
                        '        SetCostingEnabled(True)
                        '        SetCostingEditEnable(True)
                        '    End If

                        'End If

                        'If (UtilityMethods.IsRightAllowed(rows(0), "CanPrepare") And txtPreparedBy.ToolTip = Session("UserName")) Or UtilityMethods.IsRightAllowed(rows(0), "CanEdit") Then    '' 1=Prepared By
                        '    If Me.txtCheckedBy.Text.Trim = "" Then   '' 1=Prepared By
                        '        setInputEnabled(True)
                        '        SetCostingEnabled(True)

                        '    End If
                        'End If
                        If UtilityMethods.IsRightAllowed(rows(0), "CanApprove1") And AppUtility.GetEmployeeID <> ViewState("PreparedByID").ToString Then                           '' 2=Checked By
                            If txtCheckedBy.Text.Trim = "" Then
                                chkCheckedByApproved.Enabled = False
                                setInputEnabled(False)
                                EnableNDisableApproval_1()

                            ElseIf UtilityMethods.IsRightAllowed(rows(0), "CanApprove2") And AppUtility.GetEmployeeID <> ViewState("PreparedByID").ToString Then '' 2=Approved By (Approve2By)
                                ' SetCostingEnabled(True)
                                If Me.chkCheckedByApproved.Checked = True And Me.chkCheckedByApproved.Enabled = False Then
                                    If txtApprove2By.Text = "" Then
                                        EnableNDisableApproval_2()
                                        setInputEnabled(False)

                                        If Me.ddlDocumentID.SelectedValue = 43 Then  'Store Transfer ID
                                            Me.btnAvgUnitPrice.Visible = True
                                        Else
                                            Me.btnAvgUnitPrice.Visible = False
                                        End If
                                        'Else
                                        '    SetCostingEditEnable(True)
                                    End If
                                End If
                            End If
                        End If

                            'If UtilityMethods.IsRightAllowed(rows(0), "CanApprove1") Then '' 3=Approved By (Given By)
                            '    If txtGivenBy.Text = "" Then
                            '        txtGivenBy.Text = Session("UserName")
                            '        txtGivenBy.ToolTip = Session("UserName")
                            '        txtGivenDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                            '        chkGivenByApproved.Enabled = True
                            '    End If
                            'End If

                        End If

                'If chkCheckedByApproved.Checked = True And txtCheckedBy.Text <> User.Identity.Name Then
                '    btnSave.Visible = False
                'End If

                End If

            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    Private Sub btnAddItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddItem.Click
        Dim _recDate(), _SendingReasons As String
        Dim _myDt As DataTable
        Try
            lblerror.Text = String.Empty
            dgReceiptDetail.DataSource = Nothing
            dgReceiptDetail.DataBind()
            rfvDocumentID.Enabled = True
            rfvReceiveDate.Enabled = True
            revReceiveDate.Enabled = True
            rfvWarehouseID.Enabled = True
            rfvOriginTypeID.Enabled = True
            rfvOriginID.Enabled = True
            rfvPreparedBy.Enabled = True
            rfvPreparedDate.Enabled = True
            revPreparedDate.Enabled = True
            rfvWarehouseID.Enabled = True

            Page.Validate("Save")
            If Page.IsValid = True Then

                If ddlWarehouseID.SelectedValue = "" Then
                    lblerror.Text = "Please select store."
                    Return
                End If

                _recDate = txtReceivingDate.Text.Split("/")
                _recDate(0) = _recDate(2) & "-" & _recDate(1) & "-" & _recDate(0)

                If CDate(_recDate(0)) > Now Then
                    Me.lblerror.Text = "Receipt Date must be less than or equal to current date!"
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                End If

                Dim _dtTemp As DataTable = getFinancialDate()  'CType(HttpContext.Current.Session("DSFinancialDate"), DataTable)

                If Not (CDate(_recDate(0)) >= CDate(_dtTemp.Rows(0)("Start_Date")) And CDate(_recDate(0)) <= CDate(_dtTemp.Rows(0)("End_Date"))) Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Receipt Date must be within the financial year period!"
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                End If

                If ViewState("RecFound") = "0" Then

                    _myDt = _objDataDetail.GetTransactionDateMax()

                    If _myDt.Rows.Count > 0 Then
                        If _myDt.Rows(0).IsNull(0) = False Then

                            If CDate(_recDate(0)) = CDate(DateTime.Now.Date) Or CDate(_recDate(0)) <> CDate(_myDt.Rows(0)(0)).Date Then
                                _recDate(0) = _recDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())
                            Else

                                _recDate(0) = _recDate(0) + " " + String.Format("{0:HH:mm:ss}", CDate(_myDt.Rows(0)(0)).AddSeconds(40))
                            End If

                            If (CDate(_recDate(0)) >= CDate(_dtTemp.Rows(0)("Start_Date"))) Then

                                If CDate(_recDate(0)).Date < CDate(_myDt.Rows(0)(0)).Date Then
                                    Me.lblerror.Text = "Receipt Date must be greater than or equal to the last Receipt Date i.e (" & CDate(_myDt.Rows(0)(0)).ToString("dd/MM/yyyy") & ")!"
                                    Exit Sub
                                Else
                                    Me.lblerror.Text = ""
                                End If
                            End If

                        Else
                            _recDate(0) = _recDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())
                        End If
                    Else
                        _recDate(0) = _recDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())
                    End If


                    Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
                    Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")

                    '_myTable = _cls.QueryTable("Select (Right(Year(Start_Date), 2) + Right(Year(End_Date), 2)) Year From SETUP_FINANCIAL_YEAR_MASTER WHERE '" + _recDate(0) + "' BETWEEN Start_Date AND End_Date")
                    'Dim strYear As String = _myTable.Rows(0)(0)

                    '_myTable = _cls.QueryTable("Select SUBSTRING(CONVERT(VARCHAR,100001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,8,5)) END)),2,5) Transaction_ID From receipt_master where SUBSTRING(Transaction_ID, 4, 4) = '" & strYear & "'")

                    'If _myTable.Rows.Count > 0 Then
                    '    ' txtTransactionID.Text = "REC" & strYear & _myTable.Rows(0)("Transaction_ID")
                    '    txtTransactionID.ReadOnly = True
                    'End If

                    _SendingReasons = Me.txtSendingReasonEdit.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)


                    '  _RetVal = _cls.Insert("Insert Into receipt_master (Transaction_ID,Receipt_Date,Document_ID,Origin_Type,Origin_ID,Warehouse_ID, Make_ID, Make_Date,Sent_To,Sent_By,Sending_Reason,CRC_Code) Values ('" & txtTransactionID.Text.Trim.ToUpper & "',  '" & _recDate(0) & "', '" & ddlDocumentID.SelectedValue & "', '" & ddlOriginTypeID.SelectedValue & "', '" & ddlOriginID.SelectedValue & "', '" & ddlWarehouseID.SelectedValue & "', '" & User.Identity.Name & "', getdate(), '" & User.Identity.Name & "','" & User.Identity.Name & "','" & _SendingReasons & "','" & "" & "')")

                    hdnReceiptDate.Value = String.Format("{0:dd/MM/yyyy}", CDate(_recDate(0)))
                    hdnReceiptTime.Value = String.Format("{0:HH:mm:ss}", CDate(_recDate(0)))

                    '_ReturnValue = _RetVal.Split(";")
                    'If _ReturnValue(0) = "0" Then
                    '    lblerror.Text = _ReturnValue(1)
                    '    Exit Sub
                    'Else
                    '    _ActivityType = "Insert"

                    '    _RetVal = _cls.Insert("Insert Into inventory_Setup_user_Activity_Detail (User_ID,Form_ID,Activity_Type,Activity_Date,Transaction_ID) values ('" & User.Identity.Name & "', '" & ReceiptFormID & "','" & _ActivityType & "', getdate(), '" & txtTransactionID.Text.Trim.ToUpper & "')")
                    '    _ReturnValue = _RetVal.Split(";")

                    '    If _ReturnValue(0) = "0" Then
                    '        lblerror.Text = _ReturnValue(1)
                    '    Else
                    '        lblerror.Text = ""
                    '    End If
                    '    
                    'End If
                End If
                ViewState("RecFound") = "1"

                'Me.fillDGReceiptDetail(txtPurchaseOrder_ID.Text)

                Me.TabReceipt.Visible = True
                Me.TabReceipt.Enabled = True

                If Not Session("ReceiptSourceDetailTable") Is Nothing Then ' it was created in Source Detail before click Add Item
                    Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = Session("ReceiptSourceDetailTable")
                End If

                If ddlSourceType.SelectedValue = "None" Then
                    tabPanelPO.Enabled = False
                    Me.dgReceiptDetail.ShowFooter = True

                ElseIf ddlSourceType.SelectedValue = "PO" Then
                    tabPanelPO.Enabled = False
                    Me.FillReceiptDetailPO()
                    Me.fillReceiptFinancialSummary()
                    Me.dgReceiptDetail.ShowFooter = False

                End If
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    Public Function HighlightDuplicate(ByVal grv As DataTable) As Boolean

        For currentRow As Integer = 0 To grv.Rows.Count - 1
            Dim rowToCompare As DataRow = grv.Rows(currentRow)
            For otherRow As Integer = currentRow + 1 To grv.Rows.Count - 1
                Dim row As DataRow = grv.Rows(otherRow)
                Dim duplicateRow As Boolean = False
                If rowToCompare.Item("SNo").ToString().Trim() = row.Item("SNo").ToString().Trim() Then
                    duplicateRow = True
                End If

                If duplicateRow Then
                    Return duplicateRow
                End If
            Next
        Next
        Return False
    End Function
    Protected Sub btnSave_Click(sender As Object, e As EventArgs)

        Dim Rest As Result
        Dim _ds As New DataSet
        Dim NextLevelEmployee As DataSet
        Dim InsertSysActMaster As Result
        Dim _insert As Boolean = False
        Dim _ReturnValue(), _recDate(), _RetVal, _ActivityType, _SendingReasons As String
        _myCnn = New SqlConnection(UserProfileInfo.GetProfile.ConnectionString)
        Dim _myDt As DataTable
        Me.lblerror.Visible = True
        ViewState("SerialNo") = ""
        If ViewState("QueryString") = "" Then
            For Each DataGridItem As DataGridItem In dgReceiptDetail.Items
                Dim SerialNo As String = DirectCast(DataGridItem.FindControl("txtSerialNo"), TextBox).Text
                Dim IsSerialized As String = DirectCast(DataGridItem.FindControl("lblIsSerialized"), Label).Text
                If IsSerialized = "Yes" And SerialNo <> "" Then
                    Dim valid As Boolean = Me.HighlightDuplicate(ViewState("Receipt_detail_data"))
                    If valid Then
                        lblerror.Text = "Duplicate Serial No(s). are not allowed, please enter valid Serial No."
                        Exit Sub
                    Else
                        ViewState("SerialNo") = IIf(ViewState("SerialNo").ToString() = "", SerialNo.ToString(), ViewState("SerialNo").ToString() + "," + SerialNo.ToString())
                    End If
                End If
            Next
        End If

        Try
            rfvDocumentID.Enabled = True
            rfvReceiveDate.Enabled = True
            revReceiveDate.Enabled = True
            rfvWarehouseID.Enabled = True
            rfvOriginTypeID.Enabled = True
            rfvOriginID.Enabled = True
            rfvPreparedBy.Enabled = True
            rfvPreparedDate.Enabled = True
            revPreparedDate.Enabled = True

            Page.Validate("Save")
            If Page.IsValid = True Then

                If dgReceiptDetail.Items.Count = 0 Then
                    lblerror.Text = "Please Add Quantity!"
                    Exit Sub
                End If

                _recDate = txtReceivingDate.Text.Split("/")
                _recDate(0) = _recDate(2) & "-" & _recDate(1) & "-" & _recDate(0) & " " & hdnReceiptTime.Value

                If CDate(_recDate(0)) > Now Then
                    Me.lblerror.Text = "Receipt Date must be less than or equal to current date!"
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                End If

                Dim _dtTemp As DataTable = getFinancialDate() 'CType(HttpContext.Current.Session("DSFinancialDate"), DataTable)

                If Not (CDate(_recDate(0)) >= CDate(_dtTemp.Rows(0)("Start_Date")) And CDate(_recDate(0)) <= CDate(_dtTemp.Rows(0)("End_Date"))) Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Transaction ID and Receipt Date must be within the financial year period!"
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                End If

                _myDt = _objDataDetail.GetTransactionDate(GetMDYDate(Me.hdnReceiptDate.Value) + " " + Me.hdnReceiptTime.Value)

                If _myDt.Rows.Count > 0 Then
                    If _myDt.Rows(0).IsNull(0) = False Then
                        If CDate(_recDate(0)).Date < CDate(_myDt.Rows(0)(0)).Date Then
                            Me.lblerror.Text = "Receipt Date must be greater than or equal to the last Receipt Date i.e (" & CDate(_myDt.Rows(0)(0)).ToString("dd/MM/yyyy") & ")!"
                            Exit Sub
                        Else
                            Me.lblerror.Text = ""
                        End If
                    End If
                    If _myDt.Rows(0).IsNull(1) = False Then
                        If CDate(_recDate(0)).Date > CDate(_myDt.Rows(0)(1)).Date Then
                            Me.lblerror.Text = "Receipt Date must be less than or equal to the next Receipt Date i.e (" & CDate(_myDt.Rows(0)(1)).ToString("dd/MM/yyyy") & ")!"
                            Exit Sub
                        Else
                            Me.lblerror.Text = ""
                        End If
                    End If
                End If

                If ViewState("RecFound") = "1" Then

                    If txtPreparedBy.ToolTip = Session("UserName") And ViewState("QueryString") = "" Then

                        Dim ReceiveDate = GetMDYDate(txtReceivingDate.Text)
                        Rest = _objDataDetail.InsertRecord(ReceiveDate, ddlDocumentID.SelectedItem.Text, lblPropertyID.Text, AppUtility.GetEmployeeID, ddlWarehouseID.SelectedValue, ddlOriginTypeID.SelectedValue, hdnOriginID.Value, txtIssueRef.Text, txtPurchaseOrder_ID.Text, txtRec_Quantities.Text, txtItem_IDs.Text, txtDescription.Text, txtSerial_No.Text, Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable"), Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"))
                        Dim strTransactionID As String
                        If Rest.IsSuccessful Then
                            Dim rst2 As DataSet = _objDataDetail.GetReceiptTransactionID(Rest.Identity, "RN")

                            If rst2.Tables(0).Rows.Count > 0 Then

                                strTransactionID = rst2.Tables(0).Rows(0)(0).ToString()
                                Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                                Dim line As String = ViewState("str")
                                Dim arr As New List(Of String)
                                Dim i As Integer = 0
                                If line <> "" Or line <> Nothing Then
                                    For Each ExistingFileName In line.Split(",")
                                        If ExistingFileName <> "" Then
                                            Dim ExistingFileName2 As String = strTransactionID & "-" & ExistingFileName
                                            Dim FourthparamFileName As String = ExistingFileName2.Split("-")(3).Trim()
                                            Dim attachmentdetailid As String = ExistingFileName2.Split("-")(2).Trim()
                                            Dim NewfileName As String = String.Concat(strTransactionID & "-" & companyid & "-" & attachmentdetailid & "-" & FourthparamFileName)
                                            Dim TheFile As New FileInfo((Server.MapPath("~/Inventory/ReceiptAttachment") & "\") + ExistingFileName)
                                            If TheFile.Exists Then
                                                File.Move((Server.MapPath("~/Inventory/ReceiptAttachment") & "\") + ExistingFileName, (Server.MapPath("~/Inventory/ReceiptAttachment") & "\") + NewfileName)
                                            End If
                                            i = i + 1
                                        End If
                                    Next
                                End If

                            End If
                            Activity_Type_ID = 1
                            NextLevelEmployee = _objDataDetail.GetNextLevelEmployeeData(Convert.ToInt32(ReceiptFormID), Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ddlWarehouseID.SelectedValue), 1, False)
                            InsertSysActMaster = _objDataDetail.InsertSysActRecord(User.Identity.Name, Rest.Identity.ToString(), ReceiptFormID, Activity_Type_ID, NextLevelEmployee.Tables(0).Rows(0)("Employee_ID"), txtSendingReasonEdit.Text.Trim, "E", 1)
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Receipt Note ID: " + strTransactionID + " has been saved successfully and sent to " + NextLevelEmployee.Tables(0).Rows(0)(1).ToString() + ".'); window.location.href='../../default4.aspx'", True)
                        End If

                    Else
                        Dim LastApproval As Boolean
                        _myCnn.Open()
                        _myTrans = _myCnn.BeginTransaction

                        Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
                        Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
                        _SendingReasons = Me.txtSendingReasonEdit.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)

                        Dim rows() As DataRow
                        rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + ReceiptFormID.ToString())


                        If chkCheckedByApproved.Checked = True And txtCheckedBy.ToolTip = Session("UserName") Then
                            Dim dt As DataSet = _objDataDetail.TRANSACTIONEXISTINGCHECKING(Me.txtTransactionID.Text.Trim)
                            'Dim dt As DataTable = _cls.QueryTable("Select Transaction_ID from Receipt_master where Checked_Date Is Not NULL and Transaction_ID ='" & Me.txtTransactionID.Text.Trim & "'")
                            If dt.Tables(0).Rows.Count > 0 Then
                                lblerror.Text = "The transaction is already Checked By!"
                                Exit Sub
                            Else
                                Me.lblerror.Text = ""
                            End If


                        End If


                        Dim nextEmployee As DataSet = _objDataDetail.GetNextLevelEmployeeData(Convert.ToInt32(ReceiptFormID), Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ddlWarehouseID.SelectedValue), (Me.ApprovalSequence_1.Text + 1), False)
                        Dim lastApprovalChecked As DataSet = _objDataDetail.GetNextLevelEmployeeData(Convert.ToInt32(ReceiptFormID), Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ddlWarehouseID.SelectedValue), (Me.ApprovalSequence_1.Text), False)
                        If (lastApprovalChecked.Tables(0).Rows.Count > 0) Then
                            LastApproval = lastApprovalChecked.Tables(0).Rows(0)(2) '' Set Last Approval into current user
                        End If

                        If IsNothing(nextEmployee) Or nextEmployee.Tables(0).Rows.Count = 0 And LastApproval = False Then
                            lblerror.Visible = True
                            lblerror.Text = "Next level approval authority of Receipt Not is not defined in Receipt Workflow Setup, please contact Helpdesk to proceed further."
                            Return
                        End If
                        If chkCheckedByApproved.Checked = True And txtCheckedBy.ToolTip = Session("UserName") Then

                            'If Me.rdbFullQtyReceived.Checked = False Then
                            '    lblerror.Text = "Please enter full quantity then click Save! "
                            '    Exit Sub
                            'Else
                            '    lblerror.Text = ""
                            'End If

                            _RetVal = _objDataDetail.ProcessReceipt(_myCnn, _myTrans, Me.txtTransactionID.Text.Trim, Me.ddlWarehouseID.SelectedValue, Me.ddlOriginTypeID.SelectedValue, Me.hdnOriginID.Value, Me.ddlDocumentID.SelectedValue, GetMDYDate(Me.txtReceivingDate.Text) + " " + hdnReceiptTime.Value)

                            _ReturnValue = _RetVal.Split(";")

                            If _ReturnValue(0) = "0" Then
                                lblerror.Text = _ReturnValue(1)
                                Exit Sub
                            Else
                                Me.lblerror.Text = ""

                                _RetVal = _objDataDetail.UpdateReceiptMaster(ViewState("Receipt_Master_ID"))

                                _ReturnValue = _RetVal.Split(";")

                                Activity_Type_ID = 2
                            End If

                            NextLevelEmployee = _objDataDetail.GetNextLevelEmployeeData(Convert.ToInt32(ReceiptFormID), Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ddlWarehouseID.SelectedValue), (Me.ApprovalSequence_1.Text + 1), False)
                            InsertSysActMaster = _objDataDetail.InsertSysActRecord(User.Identity.Name, ViewState("Receipt_Master_ID"), ReceiptFormID, Activity_Type_ID, NextLevelEmployee.Tables(0).Rows(0)("Employee_ID"), txtSendingReasonEdit.Text.Trim, "E", 1)
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Receipt Note ID: " + txtTransactionID.Text.ToString() + " has been saved successfully and sent to " + NextLevelEmployee.Tables(0).Rows(0)(1).ToString() + ".'); window.location.href='../../default4.aspx'", True)
                        End If


                        'If _insert = True Then

                        '    _RetVal = _cls.Insert(_myCnn, _myTrans, "update receipt_master set Receipt_Date='" & _recDate(0) & "',Document_ID='" & ddlDocumentID.SelectedValue & "',Origin_Type='" & ddlOriginTypeID.SelectedValue & "',Origin_ID='" & ddlOriginID.SelectedValue & "',Warehouse_ID='" & ddlWarehouseID.SelectedValue & "', Edit_By='" & User.Identity.Name & "', Edit_Date= getdate(),Checked_By='" & User.Identity.Name & "',Checked_Date=getdate(),Sent_To='" & User.Identity.Name & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "', Is_Full_Qty_Rec = '" & IsFullQtyRec & "', CRC_Code = '" & "" & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                        '    _ActivityType = "CheckedBy"

                        'ElseIf _insert = False Then
                        '    _myTrans.Rollback()
                        '    Exit Sub
                        'End If
                    End If


                    If chkApprove2ByApproved.Checked = True And txtApprove2By.ToolTip = User.Identity.Name Then
                        _RetVal = _objDataDetail.UpdateReceiptMasterApproved(ViewState("Receipt_Master_ID"))
                        _ReturnValue = _RetVal.Split(";")
                        Session("POTransactionID") = ViewState("POID")
                        Session("SupplierID") = hdnOriginID.Value
                        Session("RNTransactionID") = txtTransactionID.Text.Trim()
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Receipt Note ID: " + txtTransactionID.Text.ToString() + " has been saved successfully" + ".'); window.location.href='../../Invoicing/Transaction/SalesTaxInvoice.aspx?OperationMode=Auto'", True)
                        _ActivityType = "Approve2By"
                    End If
                    ''''''' comment below recently
                    'If _insert = True Then
                    '    _ReturnValue = _RetVal.Split(";")
                    '    If _ReturnValue(0) = "0" Then
                    '        lblerror.Text = _ReturnValue(1)
                    '        _myTrans.Rollback()
                    '        Exit Sub
                    '    Else

                    '        _myTrans.Commit()

                    '        If hdnROSD.Value = True Then
                    '            Dim rst3 As Result = _objDataDetail.InsertReceiptSourceDetailRecords(_myCnn, Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable"), Me.txtTransactionID.Text.Trim)
                    '            If Not rst3.IsSuccessful Then
                    '                lblerror.Text = rst3.Message
                    '                Exit Sub
                    '            End If
                    '        End If

                    '        'Session("DSPOSite") = Nothing
                    '        Session("DTExpense") = Nothing
                    '        Session("Items") = Nothing
                    '        Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = Nothing
                    '        Session("RoutingReceiptTransactionID") = Nothing
                    '    End If
                    'End If

                    'If chkApprove2ByApproved.Checked = True And txtApprove2By.ToolTip = User.Identity.Name Then

                    '    If Me.ddlDocumentID.SelectedValue = 8 Or Me.ddlDocumentID.SelectedValue = 43 Then ' in case of Store Return & Transfer only

                    '        strTransactions = _objDataDetail.GetUnApproved2Transaction(Me.txtTransactionID.Text.Trim, Me.ddlWarehouseID.SelectedValue, CDate(_recDate(0)))
                    '        If strTransactions <> String.Empty Then
                    '            Me.lblerror.Text = String.Concat("Please enter costing first and approve the previous transaction(s) ", strTransactions, " !")
                    '            Exit Sub
                    '        End If


                    '        If Me.ddlDocumentID.SelectedValue = 43 Then ' for Transfer update price as per Origin Warehouse
                    '            _RetVal = _objDataDetail.UpdateAveragePrice(Me.txtTransactionID.Text, Me.GetMDYDate(Me.txtReceivingDate.Text) + " " + hdnReceiptTime.Value, Me.ddlOriginID.SelectedValue, Me.GetMDYDate(Me.txtCheckedDate.Text))
                    '            '''''''''''''''''''''''''''''''' 
                    '        End If
                    '        _ReturnValue = _RetVal.Split(";")
                    '        If _ReturnValue(0) = "0" Then
                    '            lblerror.Text = _ReturnValue(1)
                    '            Exit Sub
                    '        Else
                    '            Me.lblerror.Text = ""
                    '        End If
                    '    End If
                    'End If



                    '---- Approved By and Check By if same.
                    'If chkGivenByApproved.Checked = True And txtGivenBy.ToolTip = Session("UserName") Then
                    '    _RetVal = _cls.Insert(_myCnn, _myTrans, "update receipt_master set Given_By='" & User.Identity.Name & "',Given_Date= getdate(),Sent_To='" & User.Identity.Name & "', Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                    '    _insert = True
                    '    _ActivityType = "GivenBy"
                    'End If





                    'ElseIf _insert = False Then
                    '    'it will run if a user has viewonly rights 
                    '    _RetVal = _cls.Insert("update receipt_master set Sent_To='" & User.Identity.Name & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")

                    '    _ReturnValue = _RetVal.Split(";")
                    '    If _ReturnValue(0) = "0" Then
                    '        lblerror.Text = _ReturnValue(1)
                    '        Exit Sub
                    '    Else
                    '        Me.lblerror.Text = ""
                    '    End If
                    'End If

                    'If _insert = True Then

                    '    _RetVal = _cls.Insert("Insert Into inventory_Setup_user_Activity_Detail (User_ID,Form_ID,Activity_Type,Activity_Date,Transaction_ID) values ('" & User.Identity.Name & "', '" & ReceiptFormID & "','" & _ActivityType & "', getdate(), '" & txtTransactionID.Text.Trim.ToUpper & "')")
                    '    _ReturnValue = _RetVal.Split(";")

                    '    If _ReturnValue(0) = "0" Then
                    '        lblerror.Text = _ReturnValue(1)
                    '    Else
                    '        lblerror.Text = ""
                    '    End If
                    'End If
                    'If ViewState("QueryString") = "" And chkCheckedByApproved.Checked = True Then

                    '    btnSave.Enabled = False
                    '    Me.GeneratePDF(txtTransactionID.Text.Trim)
                    '    sendMail()
                    '    Dim rnd As New Random()
                    '    Session("POTransactionID") = ViewState("POID")
                    '    Session("SupplierID") = ddlOriginID.SelectedValue

                    '    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href='../../Invoicing/Transaction/SalesTaxInvoice.aspx?OperationMode=Auto'", True)


                    'ElseIf ViewState("QueryString") <> "" And chkCheckedByApproved.Checked = True Then
                    '    btnSave.Enabled = False
                    '    Me.GeneratePDF(txtTransactionID.Text.Trim)
                    '    sendMail()
                    '    Session("POTransactionID") = ViewState("POID")
                    '    Session("SupplierID") = ddlOriginID.SelectedValue

                    '    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href='../../Invoicing/Transaction/SalesTaxInvoice.aspx?OperationMode=Auto'", True)
                    'End If
                End If

            End If
            'End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally
            '_myCnn.Close()
            '_myCnn.Dispose()
        End Try
    End Sub
    Private Sub fillData()
        Dim _myTable As DataTable
        '  rfvTransactionID.Enabled = True

        Page.Validate()
        If Page.IsValid = True Then
            _myTable = CType(_objDataDetail.GetMasterData(Me.txtTransactionID.Text.Trim), DataSet).Tables(0)
            If _myTable.Rows.Count > 0 Then

                ddlDocumentID.SelectedValue = IIf(_myTable.Rows(0).IsNull("documentTR_ID"), "---Select---", _myTable.Rows(0)("documentTR_ID"))

                txtReceivingDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Receipt_Date"))
                hdnReceiptDate.Value = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Receipt_Date"))
                hdnReceiptTime.Value = String.Format("{0:HH:mm:ss}", _myTable.Rows(0)("Receipt_Date"))

                If IsDBNull(_myTable.Rows(0)("Is_Full_Qty_Rec")) = False Then
                    If _myTable.Rows(0)("Is_Full_Qty_Rec") = True Then
                        rdbFullQtyReceived.Checked = True

                    ElseIf _myTable.Rows(0)("Is_Full_Qty_Rec") = False Then
                        rdbPartialQtyReceived.Checked = True

                    End If
                End If

                chkIsClosed.Checked = IIf(_myTable.Rows(0)("Is_Closed"), True, False)
                If chkIsClosed.Checked Then
                    isClosed.Visible = True
                    chkIsClosed.Visible = True
                Else
                    isClosed.Visible = False
                    chkIsClosed.Visible = False
                End If

                ViewState("PreparedByID") = _myTable.Rows(0)("Make_ID")
                ViewState("Receipt_Master_ID") = _myTable.Rows(0)("Receipt_Master_ID")
                If Not IsDBNull(_myTable.Rows(0)("Make_ID")) Then
                    txtPreparedBy.Text = IIf(_myTable.Rows(0).IsNull("Make_Name"), _myTable.Rows(0)("Make_ID"), _myTable.Rows(0)("Make_Name"))
                    txtPreparedBy.ToolTip = _myTable.Rows(0)("Make_ID").ToString.ToLower()
                    txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Make_Date"))
                End If

                If Not IsDBNull(_myTable.Rows(0)("Given_By")) Then
                    txtGivenBy.Text = IIf(_myTable.Rows(0).IsNull("Given_Name"), _myTable.Rows(0)("Given_By"), _myTable.Rows(0)("Given_Name"))
                    txtGivenBy.ToolTip = _myTable.Rows(0)("Given_By").ToString.ToLower()
                    txtGivenDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Given_Date"))
                    chkGivenByApproved.Checked = True
                End If

                If Not String.IsNullOrEmpty(_myTable.Rows(0)("Checked_By")) Then
                    txtCheckedBy.Text = IIf(_myTable.Rows(0).IsNull("Checked_Name"), _myTable.Rows(0)("Checked_By"), _myTable.Rows(0)("Checked_Name"))
                    txtCheckedBy.ToolTip = _myTable.Rows(0)("Checked_By").ToString.ToLower()
                    txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", _myTable.Rows(0)("Checked_Date"))
                    chkCheckedByApproved.Checked = True
                    lblCheckedby.Text = "Approval 1 By " + _myTable.Rows(0)("Designation_Approval_1")
                Else
                    lblCheckedby.Text = "Approval 1 By " + AppUtility.GetEmployeeDesignation()
                    chkCheckedByApproved.Visible = True
                    'Else
                    '    lblCheckedby.Visible = False
                    '    txtCheckedDate.Visible = False
                    '    txtCheckedBy.Visible = False
                    '    chkCheckedByApproved.Visible = False
                End If

                If Not String.IsNullOrEmpty(_myTable.Rows(0)("Approved2_By")) Then
                    txtApprove2By.Text = IIf(_myTable.Rows(0).IsNull("Approved2_Name"), _myTable.Rows(0)("Approved2_By"), _myTable.Rows(0)("Approved2_Name"))
                    txtApprove2By.ToolTip = _myTable.Rows(0)("Approved2_By").ToString.ToLower()
                    txtApprove2Date.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", _myTable.Rows(0)("Approved2_Date"))
                    chkApprove2ByApproved.Checked = True
                    lblApprovedBy2.Text = "Approval 2 By " + _myTable.Rows(0)("Designation_Approval_2")
                Else
                    lblApprovedBy2.Text = "Approval 2 By " + AppUtility.GetEmployeeDesignation()
                    ''txtApprove2Date.Visible = True
                    'Else
                    '    chkApprove2ByApproved.Checked = True
                    '    chkApprove2ByApproved.Visible = False
                    '    lblApprovedBy2.Visible = False
                    '    txtApprove2By.Visible = False
                    '    txtApprove2Date.Visible = False
                End If

                txtSendingReasonEdit.Text = IIf(_myTable.Rows(0).IsNull("Sending_Reason"), "", _myTable.Rows(0)("Sending_Reason"))
                ddlWarehouseID.SelectedValue = IIf(_myTable.Rows(0).IsNull("warehouse_id"), "", _myTable.Rows(0)("warehouse_id"))

                ddlOriginTypeID.SelectedValue = IIf(_myTable.Rows(0).IsNull("Origin_Type"), "S", _myTable.Rows(0)("Origin_Type"))
                ViewState("SentTo") = IIf(_myTable.Rows(0).IsNull("Sent_To"), "", _myTable.Rows(0)("Sent_To"))

                Dim _myOriginID As Integer ' used due to _myDs value changed
                _myOriginID = IIf(_myTable.Rows(0).IsNull("Origin_ID"), "", _myTable.Rows(0)("Origin_ID"))

                fillddlOriginID(ddlOriginTypeID.SelectedValue, _myOriginID)
                hdnOriginID.Value = _myOriginID
                txtOriginID.Text = _myTable.Rows(0)("Name")
                ViewState("RecFound") = "1"
                txtTransactionID.ReadOnly = True

                If _myTable.DataSet.Tables(1).Rows.Count > 0 Then
                    fillDGReceiptDetail(_myTable.DataSet.Tables(1).Rows(0)(4).ToString(), "", "", "", "")
                Else
                    fillDGReceiptDetail("", "", "", "", "")
                End If

                fillReceiptFinancialSummary()

                Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = CreateDCAttachmentDetailTable()
                Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = _myTable.DataSet.Tables(3)
                Me.LoadDCAttachmentDetail(Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"))

                'ViewState("POID") = _myTable.DataSet.Tables(1).Rows(0)("PO_ID").ToString()
                ViewState("POID") = _myTable.DataSet.Tables(1).Rows(0)("Purchase_Order_ID").ToString()
                Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = _myTable.DataSet.Tables(1)

                If Me.chkCheckedByApproved.Checked = True And chkCheckedByApproved.Enabled = False Then
                    Me.gvReceiptSourceDetail.Columns(0).Visible = False
                    Me.gvReceiptSourceDetail.ShowFooter = False

                Else
                    Me.gvReceiptSourceDetail.Columns(0).Visible = True
                    Me.gvReceiptSourceDetail.ShowFooter = True

                End If

                LoadReceiptSourceDetail(_myTable.DataSet.Tables(1))

                Me.gvForwardSummary.Visible = True
                Me.gvForwardSummary.DataSource = _myTable.DataSet.Tables(4)
                Me.gvForwardSummary.DataBind()

            Else

                Alert.Show("The record does not exist!")

            End If
        End If
    End Sub
    Private Sub ddlOriginTypeID_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlOriginTypeID.SelectedIndexChanged

        If Not ddlOriginTypeID.SelectedValue = "" Then
            fillddlOriginID(ddlOriginTypeID.SelectedValue, "")
        End If


    End Sub
    Private Sub dgReceiptDetail_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgReceiptDetail.ItemCommand
        Dim _RetVal, _ReturnValue() As String

        Dim txtQuantity, txtDescription As TextBox

        Dim rfvQuantity As RequiredFieldValidator
        Dim price As Double = 0

        Try
            Select Case e.CommandName
                Case "Update"

                    txtQuantity = e.Item.FindControl("Edit_Quantity")
                    txtDescription = e.Item.FindControl("Edit_Description")
                    rfvQuantity = e.Item.FindControl("rfvQuantityEdit")
                    rfvQuantity.Enabled = True

                    Page.Validate()
                    If Page.IsValid = True Then
                        If CDbl(txtQuantity.Text.Trim) > 0.0 And txtQuantity.Text.Trim <> "" Then
                            lblerror.Text = ""
                        Else
                            lblerror.Text = "Quantity must be greater than 0!"
                            Exit Sub
                        End If
                        _objDataDetail.ID = CType(ViewState("ItemUniqueID"), Long)
                        _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim.ToUpper

                        _objDataDetail.Quantity = txtQuantity.Text.Trim

                        _objDataDetail.Description = txtDescription.Text

                        _objDataDetail.NatureID = 1
                        _objDataDetail.Status = "O"
                        _objDataDetail.Type = "L"

                        _objDataDetail.FromSerialNo = ""
                        _objDataDetail.ToSerialNo = ""
                        _RetVal = _objDataDetail.UpdateRecord()

                        _ReturnValue = _RetVal.Split(";")
                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                            Exit Sub
                        Else
                            Me.lblerror.Text = ""
                            dgReceiptDetail.ShowFooter = True
                            dgReceiptDetail.EditItemIndex = -1
                            fillDGReceiptDetail("", "", "", "", "")
                        End If
                    End If
                Case "Cancel"
                    Me.lblerror.Text = ""
                    dgReceiptDetail.ShowFooter = True
                    dgReceiptDetail.EditItemIndex = -1
                    fillDGReceiptDetail("", "", "", "", "")

                Case "Edit"
                    ViewState("ItemUniqueID") = CType(dgReceiptDetail.DataKeys(e.Item.ItemIndex), String)
                    dgReceiptDetail.ShowFooter = False
                    dgReceiptDetail.EditItemIndex = e.Item.ItemIndex
                    fillDGReceiptDetail("", "", "", "", "")

                Case "Delete"
                    Dim Quatity As Label = e.Item.FindControl("lblReceived_Qty")
                    'Zubaid Add below viewstate
                    ViewState("TotReceivedQty") = CDbl(ViewState("TotReceivedQty")) - Quatity.Text
                    ViewState("matchOrderQty") = CDbl(ViewState("matchOrderQty")) - 1
                    If CDbl(ViewState("matchOrderQty")) = CDbl(ViewState("OrderQty")) Then
                        rdbFullQtyReceived.Checked = True
                        rdbPartialQtyReceived.Checked = False
                    Else
                        rdbPartialQtyReceived.Checked = True
                        rdbFullQtyReceived.Checked = False
                    End If

                    ViewState("ItemUniqueID") = CType(dgReceiptDetail.DataKeys(e.Item.ItemIndex), String)

                    _objDataDetail.ID = CType(ViewState("ItemUniqueID"), Long)
                    _RetVal = _objDataDetail.DeleteRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                    Else
                        Me.lblerror.Text = ""
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert6", "alert('The record has been deleted!')", True)
                    End If


                    fillDGReceiptDetail(ViewState("POID"), "", "", "", "")
                    fillReceiptFinancialSummary()

                    TabReceipt.ActiveTabIndex = 1

            End Select

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    Protected Sub Command(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCommandEventArgs) Handles lvReceiptTemplate.ItemCommand

        Dim txtSerialNo, txtReceiveQuantity, txtDesc, txtFromSeries, txtToSeries, txtItem_ID As New TextBox
        Dim price As Double = 0
        Dim lblOrderedQuantity, lblReceiveCount As Label
        Me.lblerror.Text = String.Empty
        Dim Rec_Quantities As String
        Dim Item_IDs As String
        Dim Serial_No As String
        Dim Description As String
        Select Case e.CommandName
            Case "AddItem"
                txtSerialNo = e.Item.FindControl("txtSerialNo")
                txtReceiveQuantity = e.Item.FindControl("txtReceiveQuantity")
                lblOrderedQuantity = e.Item.FindControl("lblOrderedQuantity")
                lblReceiveCount = e.Item.FindControl("lblReceiveCount")
                txtDesc = e.Item.FindControl("txtDesc")
                txtFromSeries = e.Item.FindControl("txtFromSeries")
                txtToSeries = e.Item.FindControl("txtToSeries")

                If CDbl(txtReceiveQuantity.Text.Trim) > 0.0 And txtReceiveQuantity.Text.Trim <> "" Then
                    lblerror.Text = ""
                Else
                    lblerror.Text = "Quantity must be greater than 0!"
                    Exit Sub
                End If

                If CDbl(lblReceiveCount.Text) + CDbl(txtReceiveQuantity.Text.Trim) > CDbl(lblOrderedQuantity.Text.Trim) Then
                    lblerror.Text = String.Concat("Received Quantity must not be greater than Ordered Quantity!")  '', CDbl(lblOrderedQuantity.Text.Trim) - CDbl(lblReceiveCount.Text.Trim)
                    Exit Sub
                Else
                    lblerror.Text = String.Empty
                End If


                Dim rst As Result = _objDataDetail.ValidateReceipt(Me.txtTransactionID.Text.Trim, e.CommandArgument.ToString, txtSerialNo.Text.Trim, 1, "O", CType(txtReceiveQuantity.Text.Trim, Double), GetMDYDate(Me.txtReceivingDate.Text) + " " + hdnReceiptTime.Value, Me.ddlOriginTypeID.SelectedValue, Me.hdnOriginID.Value, Me.ddlDocumentID.SelectedValue, Me.ddlWarehouseID.SelectedValue)

                If rst.IsSuccessful = False Then
                    Me.lblerror.Text = rst.Message
                    Exit Sub
                End If
                For Each DataGridItem As ListViewDataItem In lvReceiptTemplate.Items
                    Dim _myTable As DataTable
                    If txtSerialNo.Text.Trim.Length > 0 Then
                        txtReceiveQuantity.Text = 1 ' it's because Serial No. item must have 1 quantity

                        ViewState("SerialNo") = txtSerialNo.Text
                        _myTable = _objDataDetail.SelectCountRecord(Me.txtTransactionID.Text.Trim, e.CommandArgument, txtSerialNo.Text.Trim, 0)

                        If _myTable.Rows(0)(0) > 0 Then
                            Me.lblerror.Text = "Error: The item already exists in this transaction!"
                            Exit Sub
                        End If
                    End If

                    Dim POBalanceQty As Double
                    Dim Tot, TotReceiptQty As Double

                    Dim _objDetail As New Receipt_Detail()

                    Dim dsReceiveQty As DataSet


                    Dim ItemID = e.CommandArgument.ToString.Split(",")
                    dsReceiveQty = _objDetail.GetPOReceiptItemQty(ItemID(1), ItemID(0))
                    Dim Item_ID As HiddenField = CType(DataGridItem.FindControl("hdnItem_ID"), HiddenField)
                    Dim ReceiveQuantity As TextBox = CType(DataGridItem.FindControl("txtReceiveQuantity"), TextBox)
                    Dim SerialNo As TextBox = CType(DataGridItem.FindControl("txtSerialNo"), TextBox)
                    Dim txtDescription As TextBox = CType(DataGridItem.FindControl("txtDesc"), TextBox)
                    If (ReceiveQuantity.Text.Trim <> 0) Then
                        Rec_Quantities = Rec_Quantities + ReceiveQuantity.Text.Trim + ","
                        txtRec_Quantities.Text = txtRec_Quantities.Text + ReceiveQuantity.Text.Trim + ","

                        Item_IDs = Item_IDs + Item_ID.Value + ","
                        txtItem_IDs.Text = txtItem_IDs.Text + Item_ID.Value + ","

                        Serial_No = Serial_No + SerialNo.Text.Trim + ","
                        txtSerial_No.Text = txtSerial_No.Text + SerialNo.Text.Trim + ","

                        Description = Description + txtDescription.Text.Trim + ","
                        txtDescription.Text = txtDescription.Text + txtDescription.Text.Trim + ","

                        If dsReceiveQty.Tables(1).Rows.Count > 0 Then

                            TotReceiptQty = CDbl(dsReceiveQty.Tables(1).Rows(0)(0))
                        Else
                            TotReceiptQty = 0
                        End If

                        If Request.QueryString("OperationMode") = "Edit" Then
                            ViewState("TotReceivedQty") = CDbl(ViewState("TotReceivedQty")) + CDbl(txtReceiveQuantity.Text)

                            Tot = TotReceiptQty + CDbl(txtReceiveQuantity.Text)
                        Else
                            ViewState("TotReceivedQty") = CDbl(ViewState("TotReceivedQty")) + CDbl(txtReceiveQuantity.Text)
                            Tot = TotReceiptQty + CDbl(ViewState("TotReceivedQty"))

                        End If
                        Dim POQty As Double

                        POQty = CDbl(dsReceiveQty.Tables(0).Rows(0)(0))

                        POBalanceQty = POQty - Tot
                        ViewState("matchOrderQty") = CDbl(ViewState("matchOrderQty")) + 1

                        ViewState("OrderQty") = CDbl(lblOrderedQuantity.Text.Trim)
                        If CDbl(ViewState("matchOrderQty")) = CDbl(lblOrderedQuantity.Text.Trim) Then
                            rdbFullQtyReceived.Checked = True
                            rdbPartialQtyReceived.Checked = False
                            btnSave.Enabled = True

                        Else
                            rdbPartialQtyReceived.Checked = True
                            rdbFullQtyReceived.Checked = False
                        End If

                        If POBalanceQty = 0 Then
                            rdbFullQtyReceived.Checked = True
                            rdbPartialQtyReceived.Checked = False
                            TabReceipt.ActiveTabIndex = 0
                        Else
                            rdbPartialQtyReceived.Checked = True
                            rdbFullQtyReceived.Checked = False
                        End If

                        Dim ItemID1 = e.CommandArgument.ToString.Split(",")
                        _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim.ToUpper
                        _objDataDetail.ItemID = ItemID1(0)
                        _objDataDetail.Description = txtDesc.Text
                        _objDataDetail.SerialNo = txtSerialNo.Text.Trim
                        _objDataDetail.Quantity = txtReceiveQuantity.Text.Trim


                        _objDataDetail.Cost = 0

                        _objDataDetail.NatureID = 1

                        _objDataDetail.Status = "O"

                        _objDataDetail.Type = "L"

                        _objDataDetail.TAXRate = 0
                        _objDataDetail.FEDRate = 0

                        _objDataDetail.POBalanceQty = CDbl(lblOrderedQuantity.Text) - TotReceiptQty

                        '_RetVal = _objDataDetail.InsertRecord()


                        '_ReturnValue = _RetVal.Split(";")
                        ' If _ReturnValue(0) = "0" Then
                        'lblerror.Text = _ReturnValue(1)
                        ' Exit Sub
                        ' Else
                    End If
                Next
                Me.lblerror.Text = ""
                dgReceiptDetail.EditItemIndex = -1
                fillDGReceiptDetail(txtPurchaseOrder_ID.Text, Rec_Quantities, Item_IDs, Description, Serial_No)

                POTransID = ""

                Me.fillReceiptFinancialSummary()
                txtSerialNo.Text = ""
                ' End If

                Exit Select
        End Select
    End Sub
    Protected Sub lvReceiptTemplate_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewItemEventArgs) Handles lvReceiptTemplate.ItemDataBound
        Dim lblOrderedQuantity, lblReceiveCount As Label
        Dim txtSerialNo, txtReceiveQuantity As TextBox
        Dim btnAdd As Button

        If e.Item.ItemType = ListViewItemType.DataItem Then
            btnAdd = e.Item.FindControl("btnAdd")
            lblOrderedQuantity = e.Item.FindControl("lblOrderedQuantity")
            lblReceiveCount = e.Item.FindControl("lblReceiveCount")
            txtSerialNo = e.Item.FindControl("txtSerialNo")
            txtReceiveQuantity = e.Item.FindControl("txtReceiveQuantity")
            If lblOrderedQuantity.Text.Trim = lblReceiveCount.Text.Trim Then
                txtSerialNo.Enabled = False
                txtReceiveQuantity.Enabled = False
                btnAdd.Enabled = False
            End If

        End If
    End Sub
    Protected Sub lvFinancialSummary_ItemCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCommandEventArgs) Handles lvFinancialSummary.ItemCommand
        Dim _ReturnValue(), _RetVal As String
        Dim lblReceiveQuantity As Label
        Dim txtTaxRate, txtFEDRate, txtUnitPrice, txtTotalValue, txthandlingCharges As TextBox

        Select Case e.CommandName
            Case "AddItem"

                For Each lvi As ListViewItem In lvFinancialSummary.Items
                    Dim id As String = lvFinancialSummary.DataKeys(lvi.DataItemIndex).Value
                    txtUnitPrice = lvi.FindControl("txtUnitPrice")
                    txtTotalValue = lvi.FindControl("txtTotalValue")
                    txtTaxRate = lvi.FindControl("txtTaxRate")
                    txtFEDRate = lvi.FindControl("txtFEDRate")
                    txthandlingCharges = lvi.FindControl("txthandlingCharges")
                    lblReceiveQuantity = lvi.FindControl("lblReceiveQuantity")

                    If Not String.IsNullOrEmpty(txtUnitPrice.Text.Trim) Then
                        txtTotalValue.Text = txtUnitPrice.Text * lblReceiveQuantity.Text
                    End If

                    If txtUnitPrice.Text.Trim <> "0" And IsNumeric(txtUnitPrice.Text.Trim) Then
                        lblerror.Text = ""

                    End If

                    _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim.ToUpper
                    '_objDataDetail.ItemID = e.CommandArgument
                    _objDataDetail.Cost = IIf(String.IsNullOrEmpty(txtUnitPrice.Text.Trim) Or Not IsNumeric(txtUnitPrice.Text.Trim), 0, txtUnitPrice.Text.Trim)
                    _objDataDetail.TotalValue = IIf(String.IsNullOrEmpty(txtTotalValue.Text) Or Not IsNumeric(txtTotalValue.Text), 0, txtTotalValue.Text.Trim)
                    _objDataDetail.TAXRate = IIf(String.IsNullOrEmpty(txtTaxRate.Text) Or Not IsNumeric(txtTaxRate.Text), 0, txtTaxRate.Text.Trim)
                    _objDataDetail.FEDRate = IIf(String.IsNullOrEmpty(txtFEDRate.Text) Or Not IsNumeric(txtFEDRate.Text), 0, txtFEDRate.Text.Trim)
                    _objDataDetail.HandlingCharges = IIf(String.IsNullOrEmpty(txthandlingCharges.Text) Or Not IsNumeric(txthandlingCharges.Text), 0, txthandlingCharges.Text.Trim)
                    _RetVal = _objDataDetail.UpdateReceiptFinancialSummary(id, _objDataDetail.Cost, _objDataDetail.TotalValue, _objDataDetail.TAXRate, _objDataDetail.FEDRate, _objDataDetail.HandlingCharges)
                    '_RetVal = _objDataDetail.UpdateReceiptFinancialSummary(Me.txtTransactionID.Text.Trim, e.CommandArgument.ToString, txtUnitPrice.Text.Trim, txtTaxRate.Text.Trim, txtFEDRate.Text.Trim, txthandlingCharges.Text.Trim)
                    _ReturnValue = _RetVal.Split(";")

                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                        Exit Sub
                    Else
                        Me.lblerror.Text = ""

                    End If

                Next
                fillDGReceiptDetail("", "", "", "", "")
                fillReceiptFinancialSummary()
        End Select
    End Sub
    Protected Sub lvFinancialSummary_ItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewItemEventArgs) Handles lvFinancialSummary.ItemDataBound
        Dim txtTaxRate, txtFEDRate, txtUnitPrice As TextBox

        If e.Item.ItemType = ListViewItemType.DataItem Then
            txtUnitPrice = e.Item.FindControl("txtUnitPrice")
            txtTaxRate = e.Item.FindControl("txtTaxRate")
            txtFEDRate = e.Item.FindControl("txtFEDRate")

            If chkApprove2ByApproved.Checked = True And chkApprove2ByApproved.Enabled = False Then
                txtUnitPrice.Enabled = False

            Else
                txtUnitPrice.Enabled = True

            End If
        End If
    End Sub
    Protected Sub lvExpenseType_ItemCanceling(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCancelEventArgs) Handles lvExpenseType.ItemCanceling
        Me.lvExpenseType.EditIndex = -1

    End Sub
    Protected Sub lvExpenseType_ItemCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCommandEventArgs) Handles lvExpenseType.ItemCommand
        Select Case e.CommandName
            Case "Update"
                UpdateExpenseType(e.CommandArgument, e.Item)
                Exit Select
            Case "Insert"
                InsertExpenseType(e.Item)
                Exit Select
            Case "Delete"
                DeleteExpenseType(e.CommandArgument)
                Me.lvExpenseType.DataBind()
                Exit Select
        End Select
    End Sub
    Sub InsertExpenseType(ByVal InsertItem As ListViewItem)

        Dim _ReturnValue(), _RetVal As String
        Dim ddl As DropDownList
        Dim txtExpenseAmount As TextBox
        Dim txtRemarks As TextBox

        ddl = InsertItem.FindControl("ddlExpenseType")
        If ddl.SelectedValue = "" Then
            lblerror.Text = "Error: Expense Type is required!"
            Exit Sub
        End If
        txtExpenseAmount = InsertItem.FindControl("txtExpenseAmount")
        txtRemarks = InsertItem.FindControl("txtRemarks")
        _RetVal = _cls.Insert("INSERT INTO RECEIPT_DETAIL_EXPENSE(Transaction_ID,Expense_Type_ID,Expense_Amount,Remarks) Values('" & Me.txtTransactionID.Text.Trim & "','" & ddl.SelectedValue & "','" & txtExpenseAmount.Text.Trim & "','" & txtRemarks.Text.Trim & "')")
        _ReturnValue = _RetVal.Split(";")
        If _ReturnValue(0) = "0" Then
            lblerror.Text = _ReturnValue(1)
            Exit Sub
        Else
            lblerror.Text = ""
            Me.lvExpenseType.EditIndex = -1
            'fillExpenseType()
        End If
    End Sub
    Sub UpdateExpenseType(ByVal Receipt_Expense_Type_ID As Int64, ByVal editItem As ListViewItem)
        Dim _ReturnValue(), _RetVal As String
        Dim ddl As DropDownList
        Dim txtExpenseAmount As TextBox
        Dim txtRemarksEdit As TextBox

        ddl = editItem.FindControl("ddlExpenseType")
        txtExpenseAmount = editItem.FindControl("txtExpenseAmount")
        txtRemarksEdit = editItem.FindControl("txtRemarksEdit")
        _RetVal = _cls.Insert("UPDATE RECEIPT_DETAIL_EXPENSE SET Expense_Type_ID='" & ddl.SelectedValue & "',Expense_Amount='" & txtExpenseAmount.Text.Trim & "', Remarks='" & txtRemarksEdit.Text.Trim & "' WHERE Receipt_Expense_Detail_ID='" & Receipt_Expense_Type_ID.ToString & "'")
        _ReturnValue = _RetVal.Split(";")
        If _ReturnValue(0) = "0" Then
            lblerror.Text = _ReturnValue(1)
            Exit Sub
        Else
            lblerror.Text = ""
            Me.lvExpenseType.EditIndex = -1
            'fillExpenseType()
        End If

    End Sub
    Sub DeleteExpenseType(ByVal Receipt_Expense_Type_ID As Int64)
        Dim _ReturnValue(), _RetVal As String
        _RetVal = _cls.Insert("DELETE FROM RECEIPT_DETAIL_EXPENSE WHERE Receipt_Expense_Detail_ID='" & Receipt_Expense_Type_ID.ToString & "'")
        _ReturnValue = _RetVal.Split(";")
        If _ReturnValue(0) = "0" Then
            lblerror.Text = _ReturnValue(1)
            Exit Sub
        Else
            lblerror.Text = ""
            Me.lvExpenseType.EditIndex = -1
            'fillExpenseType()
        End If
    End Sub
    Protected Sub lvExpenseType_ItemDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewDeleteEventArgs) Handles lvExpenseType.ItemDeleting
        e.Cancel = True
    End Sub
    Protected Sub lvExpenseType_ItemInserting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewInsertEventArgs) Handles lvExpenseType.ItemInserting
        e.Cancel = True
    End Sub
    Protected Sub lvExpenseType_ItemUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewUpdateEventArgs) Handles lvExpenseType.ItemUpdating
        e.Cancel = True
    End Sub
    Protected Sub lvExpenseType_ItemEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewEditEventArgs) Handles lvExpenseType.ItemEditing
        Me.lvExpenseType.EditIndex = e.NewEditIndex
        'fillExpenseType()
    End Sub
    Sub ddlExpenseType_Init(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim list As DropDownList = DirectCast(sender, DropDownList)
        list.DataSource = fillddlExpenseType()
        list.DataTextField = "Expense_Type_Name"
        list.DataValueField = "Expense_Type_ID"
        list.DataBind()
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
    Public Sub txtitem_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim footerIndex As Integer = Me.dgReceiptDetail.Controls(0).Controls.Count - 1
            Dim lblMeasurementUnit As Label = CType(Me.dgReceiptDetail.Controls(0).Controls(footerIndex).FindControl("lblMeasurementUnit"), Label)
            Dim ddlAddNature As DropDownList = CType(Me.dgReceiptDetail.Controls(0).Controls(footerIndex).FindControl("Add_Nature"), DropDownList)

            Dim hdnItemCode As HiddenField
            'Dim txtUnitPrice As TextBox

            hdnItemCode = CType(Me.dgReceiptDetail.Controls(0).Controls(footerIndex).FindControl("hdnItemCode"), HiddenField)

            If CType(sender, TextBox).Text.Trim = String.Empty Then
                Exit Sub
            End If

            Dim ItemID As String = CType(sender, TextBox).Text.Substring(CType(sender, TextBox).Text.IndexOf("-- ") + 2).Trim

            If ItemID <> "" Then
                If IsItemValid(ItemID) Then

                    hdnItemCode.Value = ItemID.Trim.ToUpper
                    Dim rst As Result = _objDataDetail.GetItemData(ItemID.Trim.ToUpper)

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
        Catch ex As Exception
            Me.lblerror.Text = ex.ToString
        End Try
    End Sub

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
            Dim _objDetail As New Receipt_Detail()
            dt = _objDetail.GetItemMasterData("").Tables(0)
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
    Protected Sub btnAvgUnitPrice_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAvgUnitPrice.Click


    End Sub
    Protected Sub gvReceiptSourceDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvReceiptSourceDetail.RowCommand
        hdnROSD.Value = True
        If e.CommandName.Equals("Add") Then


            Dim txtPOID As TextBox = DirectCast(Me.gvReceiptSourceDetail.FooterRow.FindControl("txtPOIDAdd"), TextBox)


            If txtPOID.Text <> "" Then
                Dim Supplier_ID As String = Nothing

                Dim dtSup As New DataTable
                dtSup = _objDataDetail.ValidatePO(txtPOID.Text.Substring(0, txtPOID.Text.IndexOf(" ")).Trim(), Supplier_ID)

                If dtSup.Rows.Count > 0 Then
                    ddlOriginTypeID.SelectedValue = "S"

                    fillddlOriginID("S", dtSup.Rows(0)(1).ToString())
                    Me.hdnOriginID.Value = dtSup.Rows(0)(1)

                    Me.lblerror.Text = ""

                Else
                    Me.lblerror.Text = "Invalid PO ID " & txtPOID.Text.Trim & " !"
                    txtPOID.Text = ""
                    Exit Sub
                End If



            End If

            Dim dt As New DataTable
            dt = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")

            If Me.gvReceiptSourceDetail.Rows(0).Visible = False Then
                dt.Rows.Clear()
            End If
            Dim dr As DataRow = dt.NewRow()

            dr("Receipt_Source_ID") = ViewState("ReceiptSourceDetailID") + 1
            dr("IR_ID") = DBNull.Value
            Dim PRID() As String
            PRID = txtPOID.Text.Split("|")
            dr("PR_ID") = PRID(3)
            dr("PO_ID") = txtPOID.Text.Substring(0, txtPOID.Text.IndexOf(" ")).Trim()

            dt.Rows.Add(dr)
            dt.AcceptChanges()

            ViewState("ReceiptSourceDetailID") = ViewState("ReceiptSourceDetailID") + 1
            Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = dt

            Me.LoadReceiptSourceDetail(dt)
            ''Zubaid 28-10-2015
            ddlOriginTypeID.Enabled = False

        End If
        ' End If
    End Sub
    Protected Sub gvReceiptSourceDetail_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvReceiptSourceDetail.RowDeleting
        hdnROSD.Value = True
        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")

        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()

        Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = dt
        Me.LoadReceiptSourceDetail(dt)

        lvReceiptTemplate.DataSource = Nothing
        lvReceiptTemplate.DataBind()

        dgReceiptDetail.DataSource = Nothing
        dgReceiptDetail.DataBind()

        TabReceipt.Visible = False
        Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = CreateReceiptSourceDetailTable()
        _cls.UpdateByQuery("DELETE FROM RECEIPT_DETAIL WHERE Transaction_ID='" & txtTransactionID.Text & "'")
        txtClear()
        ddlDocumentID.SelectedValue = 1
        ddlWarehouseID.SelectedValue = 1
        ViewState("RecFound") = 0
    End Sub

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

    <WebMethod()> _
<Script.Services.ScriptMethod()> _
    Public Shared Function GetProjectOrderList( _
ByVal prefixText As String, _
ByVal count As Integer) As String()
        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)



        Dim _objDetail As New Receipt_Detail()
        dt = _objDetail.GetProjectOrderTransactionIDListData(prefixText, HttpContext.Current.Session("UserName")).Tables(0)

        'Dim Num As Double
        'Dim isNum As Boolean = Double.TryParse(c, Num)
        Dim indx As Integer = 0

        dv = dt.Copy.DefaultView

        For Each dvr As DataRowView In dv

            If indx <= count Then


                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("CustomerName") + " | " + dvr.Item("Transaction_ID"), dvr.Item("    Transaction_ID")))

                indx += 1
            End If

        Next

        Return suggestions.ToArray()
    End Function
    Protected Sub txtPOIDAdd_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim txtPOIDAdd As TextBox = DirectCast(Me.gvReceiptSourceDetail.FooterRow.FindControl("txtPOIDAdd"), TextBox)
            Dim txtPRIDAdd As TextBox = DirectCast(Me.gvReceiptSourceDetail.FooterRow.FindControl("txtPRIDAdd"), TextBox)
            Dim str() As String
            str = txtPOIDAdd.Text.Split("|")

            txtPRIDAdd.Text = str(3).Trim + " |" + str(1) + "|" + str(2) + "| " + str(0)


            Dim dt As DataTable
            Dim _objDetail As New Receipt_Detail()

        Catch ex As Exception

        End Try
    End Sub
    Protected Sub txtPRIDAdd_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim txtPRIDAdd As TextBox = DirectCast(Me.gvReceiptSourceDetail.FooterRow.FindControl("txtPRIDAdd"), TextBox)
            Dim txtPOIDAdd As TextBox = DirectCast(Me.gvReceiptSourceDetail.FooterRow.FindControl("txtPOIDAdd"), TextBox)
            Dim str() As String
            str = txtPRIDAdd.Text.Split("|")

            txtPOIDAdd.Text = str(3).Trim + " |" + str(1) + "|" + str(2) + "| " + str(0)
        Catch ex As Exception

        End Try
    End Sub

    <WebMethod()> _
 <Script.Services.ScriptMethod()> _
    Public Shared Function GetPOList( _
ByVal prefixText As String, _
ByVal count As Integer) As String()
        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)

        Dim _obj As New Receipt_Detail
        dt = _obj.GetProjectOrderTransactionIDListData(prefixText, HttpContext.Current.Session("UserName")).Tables(0)

        Dim indx As Integer = 0

        dv = dt.Copy.DefaultView

        For Each dvr As DataRowView In dv
            If indx <= count Then


                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Transaction_ID") + " | " + dvr.Item("Supplier_Name") + " | " + dvr.Item("Item_Name") + " | " + dvr.Item("PR_ID"), dvr.Item("Transaction_ID")))

                indx += 1
            End If
        Next

        Return suggestions.ToArray()
    End Function

    <WebMethod()> _
 <Script.Services.ScriptMethod()> _
    Public Shared Function GetPRList( _
ByVal prefixText As String, _
ByVal count As Integer) As String()
        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)

        Dim _obj As New Receipt_Detail
        dt = _obj.GetProjectOrderTransactionIDListData(prefixText, HttpContext.Current.Session("UserName")).Tables(1)

        Dim indx As Integer = 0

        dv = dt.Copy.DefaultView

        For Each dvr As DataRowView In dv
            If indx <= count Then


                suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Transaction_ID") + " | " + dvr.Item("Supplier_Name") + " | " + dvr.Item("Item_Name") + " | " + dvr.Item("PO_ID"), dvr.Item("Transaction_ID")))

                indx += 1
            End If
        Next

        Return suggestions.ToArray()
    End Function
    Protected Sub lblPOID_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Dim lbPOID As LinkButton = CType(sender, LinkButton)
        If lbPOID.ToString <> String.Empty Then
            Session("RoutingPOTransationID") = lbPOID.Text
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString, "window.open('../../Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit')", True)
        End If
    End Sub
    Protected Sub lblPRID_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Dim lblPRID As LinkButton = CType(sender, LinkButton)
        If lblPRID.ToString <> String.Empty Then
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString, "window.open('../../Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit&AMRTransactionID=" & lblPRID.Text.Trim & "')", True)
        End If
    End Sub
    Private Sub lbtnRef_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbtnRef.Click
        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString, "window.open('../reports/ReceiptReport.aspx?RSSTransID=" & Me.txtTransactionID.Text.Trim & "')", True)
    End Sub
    Protected Sub lbtnRoutingTransactionID_Command(sender As Object, e As CommandEventArgs)
        Dim _transactionID = e.CommandArgument.ToString()
        Session("RoutingTransactionID") = _transactionID

        ScriptManager.RegisterClientScriptBlock(Me.Page, GetType(Page), "click", "window.open('/Procurement/Transaction/AdministrativeMaterialRequest.aspx?OperationMode=Edit' ,'_blank')", True)
    End Sub
    Private Sub GeneratePDF(ByVal Transaction_ID As String)
        Try
            Dim rst As Result
            Dim ReceiptBO As Receipt_Detail = New Receipt_Detail()
            rst = ReceiptBO.GetReport(Transaction_ID)
            If rst.IsSuccessful Then
                If rst.ResultSet.Tables(0).Rows.Count > 0 Then


                    Dim bytes As [Byte]()
                    Using ms = New MemoryStream()
                        Using doc = New Document()
                            Using writer = PdfWriter.GetInstance(doc, ms)
                                doc.Open()
                                Dim BuyerLogo As String = ConfigurationManager.AppSettings("ReceiptLogoImage")
                                Dim img As String = BuyerLogo ' "Images/premier.png"
                                Dim url2 As String = Request.Url.GetLeftPart(UriPartial.Authority) + VirtualPathUtility.ToAbsolute("~/" + img)

                                Dim example_html = "<div style=""width:auto;height:auto;"">" +
                                                        "<table style='width:100%;'>" +
                                                            "<tr>" +
                                                            "<td style='width:40%;'><img height='80'  src='" + url2 + "' /></td><td style='padding-left:0px;'><u><b>RECEIPT</b></u></td>" +
                                                            "</tr>" +
                                                        "</table>" +
                                                        "<div style='padding-top:20px;'>" +
                                                        "<table style='border: 1px solid #000000;width: 100%;font-size: 9pt;'>" +
                                                            "<tr>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                            "</tr>" +
                                                            "<tr>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                            "</tr>" +
                                                            "<tr>" +
                                                                "<td style='text-align:right; font-size: 9pt;font-family: Arial;font-weight: 300;' >Receipt ID:</td>" +
                                                                "<td style='text-align:left; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + rst.ResultSet.Tables(0).Rows(0)("Transaction_ID").ToString() + "</td>" +
                                                                "<td style='text-align:right; font-size: 9pt;font-family: Arial;font-weight: 300;'>Receipt Date:</td>" +
                                                                "<td style='text-align:left; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + Convert.ToDateTime(rst.ResultSet.Tables(0).Rows(0)("Receipt_Date").ToString()).ToString("dd/MM/yyyy") + "</td>" +
                                                            "</tr>" +
                                                            "<tr>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                            "</tr>" +
                                                            "<tr>" +
                                                                "<td style='text-align:right; font-size: 9pt;font-family: Arial;font-weight: 300;'>Supplier Name:</td>" +
                                                                "<td style='text-align:left; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + rst.ResultSet.Tables(0).Rows(0)("Origin_Name").ToString() + "</td>" +
                                                            "</tr>" +
                                                            "<tr>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                            "</tr>" +
                                                            "<tr>" +
                                                                "<td style='text-align:right; font-size: 9pt;font-family: Arial;font-weight: 300;'>Order For:</td>" +
                                                                "<td style='text-align:left; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + rst.ResultSet.Tables(0).Rows(0)("OrderForName").ToString() + "</td>" +
                                                                "<td style='text-align:right; font-size: 9pt;font-family: Arial;font-weight: 300;' >CRC:</td>" +
                                                                "<td style='text-align:left; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + rst.ResultSet.Tables(0).Rows(0)("CRC_Code").ToString() + "</td>" +
                                                            "</tr>" +
                                                            "<tr>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                            "</tr>" +
                                                            "<tr>" +
                                                                "<td style='text-align:right; font-size: 9pt;font-family: Arial;font-weight: 300;'>Delivery Address:</td>" +
                                                                "<td style='text-align:left; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + rst.ResultSet.Tables(0).Rows(0)("DeliveryAddress").ToString() + "</td>" +
                                                            "</tr>" +
                                                            "<tr>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                            "</tr>" +
                                                            "<tr>" +
                                                                "<td style='text-align:right; font-size: 9pt;font-family: Arial;font-weight: 300;'>Order for Detail:</td>" +
                                                                "<td style='text-align:left; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + rst.ResultSet.Tables(0).Rows(0)("OrderForDetail").ToString() + "</td>" +
                                                            "</tr>" +
                                                            "<tr>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                            "</tr>" +
                                                            "<tr>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                            "</tr>" +
                                                        "</table>" +
                                                        "</div>" +
                                                        "<div style='padding-top:10px;'>" +
                                                        "<table cellspacing='0' style='border:1px solid black;width:40%;font-size:9pt;'>" +
                                                            "<tr>" +
                                                                "<td  style='text-align:center;border-bottom:1px solid black;'>PO ID</td>" +
                                                            "</tr>" +
                                                            "<tr>" +
                                                                "<td  style='text-align:center;'>" + rst.ResultSet.Tables(1).Rows(0)("PO_ID") + "</td>" +
                                                            "</tr>" +
                                                        "</table>" +
                                                        "</div>" +
                                                        "<div style='padding-top:10px;'>" +
                                                        "<table cellspacing='0' style='border:1px solid #000000;width:100%;'>" +
                                                            "<tr>" +
                                                               "<td rowspan='2' style='width: 70px;border-bottom: 1px solid #000000;border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'>S.No.</td>" +
                                                               "<td colspan='3'  style='border-bottom: 1px solid #000000;border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'>Item</td>" +
                                                               "<td colspan='3'  style='border-bottom: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'>Quantity</td>" +
                                                            "</tr>" +
                                                            "<tr>" +
                                                                "<td style='width:20%; border-bottom: 1px solid #000000;border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> Name </td>" +
                                                                "<td style='width:20%;border-bottom: 1px solid #000000;border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> Description </td>" +
                                                                "<td style='width:18%;border-bottom: 1px solid #000000;border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> Serial No. </td>" +
                                                                "<td style='border-bottom: 1px solid #000000;border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> Ordered </td>" +
                                                                "<td style='border-bottom: 1px solid #000000;border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> Received </td>" +
                                                                "<td style='border-bottom: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> Balance </td>" +
                                                            "</tr>"
                                For value As Integer = 1 To rst.ResultSet.Tables(2).Rows.Count
                                    Dim SerialNoExists As Boolean = IIf(Not String.IsNullOrEmpty(rst.ResultSet.Tables(2).Rows(value - 1)("Serial_No").ToString()), True, False)
                                    example_html += "<tr>" +
                                                            "<td style='border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> " + rst.ResultSet.Tables(2).Rows(value - 1)("SNo").ToString() + "</td>" +
                                                            "<td style='border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + rst.ResultSet.Tables(2).Rows(value - 1)("Item Name").ToString() + "  </td>" +
                                                            "<td style='border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> " + rst.ResultSet.Tables(2).Rows(value - 1)("Item Description").ToString() + " </td>" +
                                                            "<td style='border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> " + rst.ResultSet.Tables(2).Rows(value - 1)("Serial_No").ToString() + " </td>" +
                                                            "<td style='border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> " + Math.Round(Convert.ToDecimal(IIf(SerialNoExists = True, 1, rst.ResultSet.Tables(2).Rows(value - 1)("Ordered_Quantity").ToString()))).ToString("###,###.##") + " </td>" +
                                                            "<td style='border-right: 1px solid #000000;text-align:center;font-size: 9pt;font-family: Arial;font-weight: 300;'> " + Math.Round(Convert.ToDecimal(IIf(SerialNoExists = True, 1, rst.ResultSet.Tables(2).Rows(value - 1)("Rec_Quantity").ToString()))).ToString("###,###.##") + "  </td>" +
                                                            "<td style='text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> " + Math.Round(Convert.ToDecimal(rst.ResultSet.Tables(2).Rows(value - 1)("POBalanceQty").ToString())).ToString("###,##0.##") + " </td>" +
                                                        "</tr>"
                                Next

                                example_html += "</table>" +
                                                "</div>" +
                                                "<div style='padding-top:10px;'>" +
                                                    "<table cellspacing='0' style='border:1px solid black;width:40%;font-size:9pt;'>" +
                                                        "<tr>" +
                                                                "<td style='text-align:center;border-bottom:1px solid black;border-right:1px solid black;'>Branch Name</td>" +
                                                                "<td style='text-align:center;border-bottom:1px solid black;'>Branch Code</td>" +
                                                        "</tr>" +
                                                        "<tr>" +
                                                                "<td style='text-align:center;border-right:1px solid black;'>" + rst.ResultSet.Tables(3).Rows(0)("Branch_Name").ToString() + "</td>" +
                                                                "<td style='text-align:center;'>" + rst.ResultSet.Tables(3).Rows(0)("Branch_Code").ToString() + "</td>" +
                                                        "</tr>" +
                                                "</table>" +
                                                "</div>" +
                                                "<div style='padding-top:20px;'>" +
                                                    "<table style='width:100%;font-size:9pt;text-align:center;border-spacing: 10px;'>" +
                                                        "<tr>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                                "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
                                                        "</tr>" +
                                                        "<tr>" +
                                                                "<td style='width: 208px; border-bottom: 1px solid #000000;'>" + rst.ResultSet.Tables(0).Rows(0)("Origin_Name").ToString() + "</td>" +
                                                                "<td style='width: 208px; border-bottom: 1px solid #000000;'>" + rst.ResultSet.Tables(0).Rows(0)("Make_Name").ToString() + "</td>" +
                                                        "</tr>" +
                                                         "<tr>" +
                                                                "<td style='text-align:center; font-size: 9pt;font-family: Arial;font-weight: bold;'>Delivered By</td>" +
                                                                "<td style='text-align:center; font-size: 9pt;font-family: Arial;font-weight: bold;'>Received By</td>" +
                                                        "</tr>" +
                                                "</table>" +
                                            "<br />" +
                                            "<br />" +
                                            "<br />" +
                                            "<br />" +
                                            "<br />" +
                                            "<br />" +
                                            "<br />" +
                                            "<br />" +
                                            "<p style='font-size:9pt;' >Disclaimer: Received goods in working condition.</p>" +
                                            "<p style='font-size:9pt;' >This is a system generated document and does not require any signature.</p>" +
                                            "</div>" +
                                                    "</div>"

                                Using srHtml = New StringReader(example_html)
                                    iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, doc, srHtml)
                                End Using
                                doc.Close()
                            End Using
                        End Using
                        bytes = ms.ToArray()
                    End Using
                    Dim SaveLocation As String = Server.MapPath("~/Inventory/ReceiptPDF")
                    Dim fileName As String = rst.ResultSet.Tables(0).Rows(0)("Transaction_ID").ToString() + ".pdf"
                    Dim testFile = Path.Combine(SaveLocation, fileName)
                    System.IO.File.WriteAllBytes(testFile, bytes)

                End If
            End If
        Catch ex As Exception
            lblerror.Text = ex.Message.ToString()
        End Try
    End Sub
    Protected Sub txtOriginID_TextChanged(sender As Object, e As EventArgs)
        Dim _ds As DataSet = _objDataDetail.GetFillPOSourceGrid(hdnOriginID.Value, lblPropertyID.Text, User.Identity.Name)
        LoadReceiptSourceDetail(_ds.Tables(0))
    End Sub
    Protected Sub btnCalculateTotalPrice_Click(sender As Object, e As EventArgs)
        ' Dim txtDesc, txtFromSeries, txtToSeries, txtItem_ID As New TextBox
        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
        Me.lblerror.Text = String.Empty

        For Each DataGridItem As DataGridItem In dgReceiptDetail.Items
            Dim txtRec_Qty As TextBox = DirectCast(DataGridItem.FindControl("txtReceived_Qty"), TextBox)
            Dim txtSerialNo = DirectCast(DataGridItem.FindControl("txtSerialNo"), TextBox)
            Dim Add_Description = DirectCast(DataGridItem.FindControl("Add_Description"), TextBox)
            Dim Item_ID = DirectCast(DataGridItem.FindControl("lblItem_ID"), Label)
            Dim lblIsSerialized = DirectCast(DataGridItem.FindControl("lblIsSerialized"), Label)
            Dim Tolerance_Qty = DirectCast(DataGridItem.FindControl("txttoleranceqty"), TextBox)
            Dim ManufactoredDate = DirectCast(DataGridItem.FindControl("txtManufacturingDate"), TextBox)
            Dim txtExpiryDate = DirectCast(DataGridItem.FindControl("txtExpiryDate"), TextBox)
            Dim txtWarrantyperiod = DirectCast(DataGridItem.FindControl("txtWarrantyperiod"), TextBox)
            Dim tlblOrderedQuantity = DirectCast(DataGridItem.FindControl("lblOrdered_Quantity"), Label)
            Dim tlblReceiveCount = DirectCast(DataGridItem.FindControl("lblReceiveCount"), Label)
            Dim tlblUnit_price = DirectCast(DataGridItem.FindControl("lblUnit_price"), Label)

            If CDbl(txtRec_Qty.Text.Trim) > tlblOrderedQuantity.Text Then
                lblerror.Text = "Received quantity cannot greater then order quantity."
                Exit Sub

            End If

            If (txtRec_Qty.Text.Trim <> 0 And txtSerialNo.Text.Trim <> "" And lblIsSerialized.Text = "Yes") Then

                Dim rst As Result = _objDataDetail.ValidateReceipt(Me.txtTransactionID.Text.Trim, Item_ID.Text, txtSerialNo.Text.Trim, 1, "O", CType(txtRec_Qty.Text.Trim, Double), GetMDYDate(Me.txtReceivingDate.Text) + " " + hdnReceiptTime.Value, Me.ddlOriginTypeID.SelectedValue, Me.hdnOriginID.Value, Me.ddlDocumentID.SelectedValue, Me.ddlWarehouseID.SelectedValue)

                If rst.IsSuccessful = False Then
                    Me.lblerror.Text = rst.Message
                    Exit Sub
                End If

                txtSerialNo.Enabled = True
                txtRec_Qty.Enabled = False
                Tolerance_Qty.Enabled = False

                Dim POBalanceQty As Double
                Dim Tot, TotReceiptQty As Double

                Dim _objDetail As New Receipt_Detail()

                Dim ItemID = Item_ID



                If (ManufactoredDate.Text <> "") Then
                    Dim Manufactured_Date = GetMDYDate(ManufactoredDate.Text)
                    dt.Rows(DataGridItem.ItemIndex)("Manufacturing_Date") = Manufactured_Date
                End If
                If (txtExpiryDate.Text <> "") Then
                    Dim ExpiryDate = GetMDYDate(txtExpiryDate.Text)
                    dt.Rows(DataGridItem.ItemIndex)("Expiry_Date") = ExpiryDate
                End If


                dt.Rows(DataGridItem.ItemIndex)("Serial_No") = txtSerialNo.Text.Trim()
                dt.Rows(DataGridItem.ItemIndex)("iReceived_Qty") = txtRec_Qty.Text.Trim()
                dt.Rows(DataGridItem.ItemIndex)("Tolerance_Qty") = Tolerance_Qty.Text.Trim()
                Dim Total_Qty As Decimal = (Convert.ToDecimal(Tolerance_Qty.Text) + Convert.ToDecimal(txtRec_Qty.Text))

                dt.Rows(DataGridItem.ItemIndex)("Total_Value") = (Convert.ToDecimal(Total_Qty) * Convert.ToDecimal(tlblUnit_price.Text))

                dt.Rows(DataGridItem.ItemIndex)("Warranty_Period") = txtWarrantyperiod.Text()

                dt.AcceptChanges()

                txtRec_Quantities.Text = txtRec_Quantities.Text + txtRec_Qty.Text.Trim + ","

                txtItem_IDs.Text = txtItem_IDs.Text + Item_ID.Text + ","

                If Request.QueryString("OperationMode") = "Edit" Then
                    ViewState("TotReceivedQty") = CDbl(ViewState("TotReceivedQty")) + CDbl(txtRec_Qty.Text)

                    Tot = TotReceiptQty + CDbl(txtRec_Qty.Text)
                Else
                    ViewState("TotReceivedQty") = CDbl(ViewState("TotReceivedQty")) + CDbl(txtRec_Qty.Text)
                    Tot = TotReceiptQty + CDbl(ViewState("TotReceivedQty"))

                End If

                ViewState("matchOrderQty") = CDbl(ViewState("matchOrderQty")) + 1

                If POBalanceQty = 0 Then
                    rdbFullQtyReceived.Checked = True
                    rdbPartialQtyReceived.Checked = False
                    TabReceipt.ActiveTabIndex = 0
                Else
                    rdbPartialQtyReceived.Checked = True
                    rdbFullQtyReceived.Checked = False
                End If

            ElseIf (txtRec_Qty.Text.Trim <> 0 And txtSerialNo.Text.Trim = Nothing And lblIsSerialized.Text = "No") Then

                Dim POBalanceQty As Double
                Dim Tot, TotReceiptQty As Double

                Dim _objDetail As New Receipt_Detail()

                txtSerialNo.Enabled = False
                txtRec_Qty.Enabled = True
                Tolerance_Qty.Enabled = True

                Dim ItemID = Item_ID
                If (ManufactoredDate.Text <> "") Then
                    Dim Manufactured_Date = GetMDYDate(ManufactoredDate.Text)
                    dt.Rows(DataGridItem.ItemIndex)("Manufacturing_Date") = Manufactured_Date
                End If
                If (txtExpiryDate.Text <> "") Then
                    Dim ExpiryDate = GetMDYDate(txtExpiryDate.Text)
                    dt.Rows(DataGridItem.ItemIndex)("Expiry_Date") = ExpiryDate
                End If


                dt.Rows(DataGridItem.ItemIndex)("Serial_No") = txtSerialNo.Text.Trim()
                dt.Rows(DataGridItem.ItemIndex)("iReceived_Qty") = txtRec_Qty.Text.Trim()
                dt.Rows(DataGridItem.ItemIndex)("Tolerance_Qty") = Tolerance_Qty.Text.Trim()
                dt.Rows(DataGridItem.ItemIndex)("POBalanceQty") = Convert.ToDecimal(tlblOrderedQuantity.Text) - Convert.ToDecimal(txtRec_Qty.Text.Trim())
                Dim Total_Qty As Decimal = (Convert.ToDecimal(Tolerance_Qty.Text) + Convert.ToDecimal(txtRec_Qty.Text))

                dt.Rows(DataGridItem.ItemIndex)("Total_Value") = (Convert.ToDecimal(Total_Qty) * Convert.ToDecimal(tlblUnit_price.Text))

                dt.Rows(DataGridItem.ItemIndex)("Warranty_Period") = txtWarrantyperiod.Text()

                dt.AcceptChanges()

                txtRec_Quantities.Text = txtRec_Quantities.Text + txtRec_Qty.Text.Trim + ","

                txtItem_IDs.Text = txtItem_IDs.Text + Item_ID.Text + ","

                If Request.QueryString("OperationMode") = "Edit" Then
                    ViewState("TotReceivedQty") = CDbl(ViewState("TotReceivedQty")) + CDbl(txtRec_Qty.Text)

                    Tot = TotReceiptQty + CDbl(txtRec_Qty.Text)
                Else
                    ViewState("TotReceivedQty") = CDbl(ViewState("TotReceivedQty")) + CDbl(txtRec_Qty.Text)
                    Tot = TotReceiptQty + CDbl(ViewState("TotReceivedQty"))

                End If

                ViewState("matchOrderQty") = CDbl(ViewState("matchOrderQty")) + 1

                If POBalanceQty = 0 Then
                    rdbFullQtyReceived.Checked = True
                    rdbPartialQtyReceived.Checked = False
                    TabReceipt.ActiveTabIndex = 0
                Else
                    rdbPartialQtyReceived.Checked = True
                    rdbFullQtyReceived.Checked = False
                End If
            End If
        Next
        Me.lblerror.Text = ""

        dgReceiptDetail.EditItemIndex = -1
        Me.dgReceiptDetail.DataSource = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
        Me.dgReceiptDetail.DataBind()
        Me.fillReceiptFinancialSummary()

        For Each DataGridItem As DataGridItem In dgReceiptDetail.Items
            Dim txtRec_Qty As TextBox = DirectCast(DataGridItem.FindControl("txtReceived_Qty"), TextBox)
            Dim txtSerialNo = DirectCast(DataGridItem.FindControl("txtSerialNo"), TextBox)

            Dim lblIsSerialized = DirectCast(DataGridItem.FindControl("lblIsSerialized"), Label)
            Dim Tolerance_Qty = DirectCast(DataGridItem.FindControl("txttoleranceqty"), TextBox)

            If (lblIsSerialized.Text = "Yes") Then
                txtSerialNo.Enabled = True
                txtRec_Qty.Enabled = False

                Tolerance_Qty.Enabled = False
            Else
                txtSerialNo.Enabled = False
                txtRec_Qty.Enabled = True
                Tolerance_Qty.Enabled = True
            End If
        Next

    End Sub
    Public Function CreateReceiptDetail() As DataTable
        Dim dt As New DataTable
        dt.Columns.Add("UniqueID")
        dt.Columns.Add("SNo")
        dt.Columns.Add("Item_ID")
        dt.Columns.Add("Item_Name")
        dt.Columns.Add("Description")
        dt.Columns.Add("Serial_No")
        dt.Columns.Add("Ordered_Quantity")
        dt.Columns.Add("Unit_price")
        dt.Columns.Add("iReceived_Qty")
        dt.Columns.Add("Tolerance_Qty")
        dt.Columns.Add("Measurement_Type")
        dt.Columns.Add("Total_Value")
        dt.Columns.Add("POBalanceQty")
        dt.Columns.Add("Manufacturing_Date")
        dt.Columns.Add("Expiry_Date")
        dt.Columns.Add("Warranty_Period")
        dt.Columns.Add("IsSerialized")

        Return dt

    End Function
    Protected Sub ddlDocumentID_SelectedIndexChanged(sender As Object, e As EventArgs)

        If ddlDocumentID.SelectedItem.Text = "Store Transfer" Then
            Dim Origin As String = "St"
            fillddlOriginID(Origin, "")
            ddlOriginTypeID.SelectedValue = "St"
            Session("EmployeeOrSupplierOrStore") = "St"
        ElseIf ddlDocumentID.SelectedItem.Text = "-- Select --" Then
            fillddlOriginID("SL", "")
            ddlOriginTypeID.SelectedItem.Text = "-- Select --"
            Session("EmployeeOrSupplierOrStore") = ""
        ElseIf ddlDocumentID.SelectedItem.Text = "Store Return" Then
            Dim Origin As String = "E"
            ddlOriginTypeID.SelectedValue = "E"
            Session("EmployeeOrSupplierOrStore") = "E"
            fillddlOriginID(Origin, "")
        ElseIf ddlDocumentID.SelectedItem.Text = "Purchase" Then
            Dim Origin As String = "S"
            ddlOriginTypeID.SelectedValue = "S"
            Session("EmployeeOrSupplierOrStore") = "S"
            fillddlOriginID(Origin, "")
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

        Me._objDataDetail.ReceiptAttachmentDetailID = Me.gvAttachmentDetail.DataKeys(e.RowIndex).Values(0).ToString()
        Me._objDataDetail.Request_Master_ID = ViewState("Request_Master_ID")
        Me._objDataDetail.AttachmentRefNo = txtAttachmentRefNo.Text.Trim

        rst = Me._objDataDetail.UpdateAttachmentRecordBO()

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
    Protected Sub gvAttachmentDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvAttachmentDetail.RowCommand

        Dim rst As Result
        Dim fileName As String

        If e.CommandName.Equals("Add") Then

            Dim ddlAMRAttachmentType As DropDownList = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("ddlAMRAttachmentTypeAdd"), DropDownList)
            Dim rfvAMRAttachmentType As RequiredFieldValidator = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("rfvAMRAttachmentTypeAdd"), RequiredFieldValidator)
            rfvAMRAttachmentType.Enabled = True

            Dim fuAttachment As FileUpload = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("fuAttachmentAdd"), FileUpload)
            Dim rfvAttachment As RequiredFieldValidator = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("rfvAttachmentAdd"), RequiredFieldValidator)
            rfvAttachment.Enabled = True

            Dim txtAttachmentRefNo As TextBox = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("txtAttachmentRefNoAdd"), TextBox)
            Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString

            If Page.IsValid = True Then
                lblerror.Text = String.Empty
                If fuAttachment.HasFile Then

                    Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "AttachmentDetailTable")

                    If Me.gvAttachmentDetail.Rows(0).Visible = False Then
                        dt.Rows.Clear()
                    End If

                    Dim dr As DataRow = dt.NewRow()

                    dr("Receipt_Attachment_Detail_ID") = ViewState("ReceiptAttachmentDetailID") + 1
                    dr("AMR_Attachment_Type_ID") = ddlAMRAttachmentType.SelectedValue
                    dr("AMR_Attachment_Type_Name") = ddlAMRAttachmentType.SelectedItem.Text
                    dr("Attachment_Ref_No") = txtAttachmentRefNo.Text.Trim

                    If fuAttachment.HasFile Then

                        fileName = ddlAMRAttachmentType.SelectedItem.Text & System.IO.Path.GetExtension(fuAttachment.PostedFile.FileName)

                        If Request.QueryString("OperationMode") = "Edit" Then
                            fileName = String.Concat(txtTransactionID.Text.Trim + "-" + companyid, "-", ViewState("ReceiptAttachmentDetailID") + 1 & "-" & fileName)
                        Else
                            fileName = String.Concat(companyid, "-", ViewState("ReceiptAttachmentDetailID") + 1 & "-" & fileName)
                        End If

                        Dim SaveLocation As String = Server.MapPath("~/Inventory/ReceiptAttachment") & "\" & fileName
                        fuAttachment.PostedFile.SaveAs(SaveLocation)

                        ViewState("str") = ViewState("str") & "," & fileName
                        dr("Attachment") = fileName

                    End If
                    dt.Rows.Add(dr)
                    dt.AcceptChanges()

                    ViewState("ReceiptAttachmentDetailID") = ViewState("ReceiptAttachmentDetailID") + 1
                    Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = dt

                    Me.gvAttachmentDetail.DataSource = dt
                    Me.gvAttachmentDetail.DataBind()

                Else
                    Response.Write("<Script Language=JavaScript>alert('Please select a file to upload!')</Script>")
                    Exit Sub
                End If

            End If
        End If

    End Sub
    Protected Sub gvAttachmentDetail_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvAttachmentDetail.RowDeleting

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "AttachmentDetailTable")

        Dim SaveLocation As String = Server.MapPath("~/Inventory/ReceiptAttachment/") + dt.Rows(e.RowIndex)("Attachment").ToString
        System.IO.File.Delete(SaveLocation)
        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()

        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = dt
        LoadDCAttachmentDetail(dt)

    End Sub
    Public Function fillddlDCAttachmentType() As DataTable
        Return CType(Session("AMRAttachmentTypeTable"), DataTable)
    End Function
    Public Function CreateDCAttachmentDetailTable() As DataTable

        Dim dt As New DataTable
        dt.Columns.Add("Receipt_Attachment_Detail_ID")
        dt.Columns.Add("Receipt_Master_ID")
        dt.Columns.Add("AMR_Attachment_Type_ID")
        dt.Columns.Add("AMR_Attachment_Type_Name")
        dt.Columns.Add("Attachment")
        dt.Columns.Add("Attachment_Ref_No")

        Return dt

    End Function
    Public Sub LoadDCAttachmentDetail(ByVal dtAMRAttachment As DataTable)
        Me.gvAttachmentDetail.Visible = True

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

        ViewState("ReceiptAttachmentDetailID") = dtAMRAttachment.Rows(dtAMRAttachment.Rows.Count - 1)("Receipt_Attachment_Detail_ID")

        If ViewState("ReceiptAttachmentDetailID").ToString() = "" Then
            ViewState("ReceiptAttachmentDetailID") = 0
        End If
    End Sub
    Protected Sub FillbyDefaultValues()
        Dim Origin As String = "S"
        ddlOriginTypeID.SelectedValue = "S"
        fillddlOriginID(Origin, "")
    End Sub
#End Region

#Region "Work Flow Approval Settings"

    Protected Function Approval1_ddlIsApproved1_SelectedValue_1() As Boolean '' For First Approval

        'txtSendTo.Text = User.Identity.Name
        'Routing = "for PR Approval 2"
        'EmailSentToName = ddlPreparedBy.SelectedItem.Text
        'EmailRole = "Purchase Request"
        'RoutingReason = 2
        Activity_Type_ID = 2
        'ddlIsApproved1.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnApprove.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval1_ddlIsApproved1_SelectedValue_2() As Boolean '' For First Approval Sent to Initiator
        'Dim rst As Result

        'Routing = "Sent Back to Initiator"
        'EmailSentToName = ddlPreparedBy.SelectedItem.Text

        'RoutingReason = 10
        'Activity_Type_ID = 17
        'ddlIsApproved1.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnApprove.Visible = True
            btnSentBack.Visible = True
        End If
        'rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        'If rst.IsSuccessful Then
        'txtSendTo.Text = Prepare_By_Employee_ID.Text
        'sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName_A.Text, "U", Sentbackfromapprovalauthority, False)
        'RemoveSession()
        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
        'ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click2", "alert('The Purchase Request ID: " + txtTransactionID.Text + " has been sent back to initiator for modification.); window.location.href='../../default4.aspx'", True)
        Return False

        'Else
        'Me.lblerror.Visible = True
        'Me.lblerror.Text = rst.Message
        'Return True
        'End If


    End Function

    Protected Function Approval2_ddlIsApproved2_SelectedValue_1() As Boolean '' For Second Approval

        'EmailSentToName = ddlPreparedBy.SelectedItem.Text
        'EmailRole = "Purchase Request"
        'Routing = "for PR Approval 3"
        Activity_Type_ID = 3
        'RoutingReason = 3
        'ddlIsddlApproval2.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnApprove.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval2_ddlIsApproved2_SelectedValue_2() As Boolean '' For Second Approval Sent to Initiator
        'Dim rst As Result

        'txtSendTo.Text = User.Identity.Name
        'Routing = "Sent Back to Initiator"
        'EmailSentToName = ddlPreparedBy.SelectedItem.Text
        'EmailRole = "Purchase Request"
        'RoutingReason = 10
        'Activity_Type_ID = 17
        'ddlIsddlApproval2.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnApprove.Visible = True
            btnSentBack.Visible = True
        End If
        'rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        'If rst.IsSuccessful Then
        'txtSendTo.Text = Prepare_By_Employee_ID.Text
        'sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName_A.Text, "U", Sentbackfromapprovalauthority, False)
        'RemoveSession()
        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
        Return False
        'Else
        '    Me.lblerror.Visible = True
        '    Me.lblerror.Text = rst.Message
        '    Return True
        'End If

    End Function

    Protected Function Approval3_ddlIsApproved3_SelectedValue_1() As Boolean '' For Third Approval

        'txtSendTo.Text = User.Identity.Name
        'Routing = "for PR Approval 4"
        'EmailSentToName = ddlPreparedBy.SelectedItem.Text
        'EmailRole = "Purchase Request"
        'RoutingReason = 4
        Activity_Type_ID = 4
        'ddlIsddlApproval3.SelectedValue = "1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnApprove.Visible = True
            btnSentBack.Visible = True
        End If
        Return True
    End Function
    Protected Function Approval3_ddlIsApproved3_SelectedValue_2() As Boolean '' For Third Approval Sent to Initiator
        Dim rst As Result

        'txtSendTo.Text = User.Identity.Name
        'Routing = "Sent Back to Initiator"
        'EmailSentToName = ddlPreparedBy.SelectedItem.Text
        'EmailRole = "Purchase Request"
        'RoutingReason = 10
        'Activity_Type_ID = 17
        'ddlIsddlApproval2.SelectedValue = "2"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnApprove.Visible = True
            btnSentBack.Visible = True
        End If
        'rst = Me.AMRBO.SentBackForInitiator(Request.QueryString("AMRID"), User.Identity.Name, ddlPreparedBy.SelectedValue, txtSendingReason.Text)
        If rst.IsSuccessful Then
            'RemoveSession()
            'txtSendTo.Text = Prepare_By_Employee_ID.Text
            'sendMail(txtTransactionID.Text, lblProperty.Text, txtDepartment.Text, ddlPRType.SelectedItem.Text, ExpenditureTypeName_A.Text, "U", Sentbackfromapprovalauthority, False)
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Purchase Request ID: " + txtTransactionID.Text.Trim + " has been sent back to initiator for modification" + ". '); window.location.href='../../default4.aspx'", True)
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
        'Me.ddlApproved1By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtCheckedDate.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        'Me.ddlApproved1By.Visible = True
        'Me.ddlApproved1By.Enabled = False
        Me.txtCheckedDate.Visible = True
        'Me.ddlApproved1By.Visible = True
        txtCheckedBy.Text = Session("UserName")
        txtCheckedBy.ToolTip = Session("UserName")
        txtCheckedBy.Visible = True
        chkCheckedByApproved.Visible = True
        Me.lblCheckedby.Visible = True
        Me.ApprovalSequence_1.Text = 1
        Activity_Type_ID = 2
        Me.txthdnApprovalSequence.Text = "Approval1"
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnApprove.Visible = True
            btnSentBack.Visible = False
            Me.txtCheckedDate.Visible = True
            Me.txtCheckedDate.Enabled = False
            Me.chkCheckedByApproved.Visible = True
            Me.chkCheckedByApproved.Checked = True
            Me.chkCheckedByApproved.Enabled = False
            Me.txtCheckedBy.Visible = True
            Me.txtCheckedBy.Enabled = False
            Me.lblCheckedby.Visible = True

        Else
            Me.txtCheckedDate.Visible = True
            Me.txtCheckedDate.Enabled = False
            Me.chkCheckedByApproved.Visible = True
            Me.chkCheckedByApproved.Checked = True
            Me.chkCheckedByApproved.Enabled = True
            Me.txtCheckedBy.Visible = True
            Me.txtCheckedBy.Enabled = True
            Me.lblCheckedby.Visible = True
        End If
    End Sub
    Private Sub EnableNDisableApproval_2()

        'Me.ddlApproved1By.Enabled = False
        'Me.ddlApproved1By.Visible = True
        Me.txtCheckedDate.Enabled = False
        Me.txtCheckedDate.Visible = True
        txtCheckedBy.Visible = True
        chkCheckedByApproved.Visible = True
        chkApprove2ByApproved.Visible = True
        Me.lblCheckedby.Visible = True

        Activity_Type_ID = 3
        'Me.ddlApproved2By.Visible = True
        'Me.ddlApproved2By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        Me.txtApprove2Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        'Me.ddlApproved2By.Visible = True
        Me.lblApprovedBy2.Visible = True
        Me.ApprovalSequence_1.Text = 2
        Me.txthdnApprovalSequence.Text = "Approval2"
        'Me.ddlIsddlApproval2.Enabled = False
        Me.txtApprove2Date.Visible = True
        Me.txtApprove2Date.Enabled = False
        txtApprove2By.Visible = True
        txtApprove2By.Text = Session("UserName")
        txtApprove2By.ToolTip = Session("UserName")
        txtApprove2Date.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        chkApprove2ByApproved.Enabled = True

        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnApprove.Visible = True
            btnSentBack.Visible = False

            Me.txtCheckedDate.Enabled = False
            Me.txtCheckedDate.Visible = True
            txtCheckedBy.Visible = True
            chkCheckedByApproved.Visible = True
            chkApprove2ByApproved.Visible = True
            Me.lblCheckedby.Visible = True

            Me.txtApprove2Date.Visible = True
            Me.txtApprove2Date.Enabled = False
            Me.txtApprove2By.Visible = True
            Me.chkApprove2ByApproved.Visible = True
            Me.chkApprove2ByApproved.Checked = True
            Me.chkApprove2ByApproved.Enabled = False
            Me.lblApprovedBy2.Visible = True
        Else
            Me.txtApprove2Date.Visible = True
            Me.txtApprove2Date.Enabled = False
            Me.txtApprove2By.Visible = True
            Me.chkApprove2ByApproved.Visible = True
            Me.chkApprove2ByApproved.Checked = True
            Me.chkApprove2ByApproved.Enabled = False
            Me.lblApprovedBy2.Visible = True
        End If

    End Sub
    Private Sub EnableNDisableApproval_3()

        'Me.ddlApproved1By.Enabled = False
        'Me.ddlApproved1By.Visible = True
        'Me.txtApproved1Date.Enabled = False
        'Me.txtApproved1Date.Visible = True
        'Me.ddlIsApproved1.Enabled = False
        'Me.ddlIsApproved1.Visible = True
        'Me.lblApprovedBy1.Visible = True
        If Request.QueryString("SentTo") = User.Identity.Name Then
            btnSave.Visible = False
            btnApprove.Visible = True
            btnSentBack.Visible = True
        End If
        'Me.ddlApproved2By.Visible = True
        'Me.ddlApproved2By.Enabled = False
        'Me.lblApprovedBy2.Visible = True
        'Me.ddlIsddlApproval2.Visible = True
        'Me.ddlIsddlApproval2.Enabled = False
        Me.txtApprove2Date.Visible = True
        Me.txtApprove2Date.Enabled = False

        If Request.QueryString("SentTo") = User.Identity.Name Then
            'Me.ddlIsddlApproval3.Visible = False
        Else
            'Me.ddlIsddlApproval3.Visible = True
        End If

        'Me.ddlApproved3By.Visible = True
        'Me.ddlApproved3By.Items.Add(New ListItem(User.Identity.Name, User.Identity.Name))
        'Me.txtApprove3Date.Text = Format(DateTime.Now, "dd/MM/yyyy hh:mm tt")
        'Me.ddlApproved3By.Enabled = False
        'Me.lblApprovedBy3.Visible = True
        Me.ApprovalSequence_1.Text = 3
        Me.txthdnApprovalSequence.Text = "Approval3"

        'Me.ddlIsddlApproval3.Enabled = False
        'Me.txtApprove3Date.Visible = True
        'Me.txtApprove3Date.Enabled = False
    End Sub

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
