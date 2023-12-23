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
Imports System.Globalization
Imports Invoicing.InvoicingBOL

Partial Class WebInventory_Receipt
    Inherits System.Web.UI.Page

#Region "Declaration"
    Private _cls As clsSetup
    Private _objDataDetail As Receipt_Detail
    Private SalesTaxInvoiceBO As SalesTaxInvoiceBusinessObject
    Private _myDs As DataSet
    Private _myCnn As SqlConnection
    Private _myTrans As SqlTransaction
    Dim ReceiptFormID As Integer = 163
    Private SalesTaxInvoiceFormID As Integer = 116
    Private matchOrderQty As Double
    Private OrderQty As Double
    Dim POTransID As String
    Dim Activity_Type_ID As Integer
    Dim CompanyName As String

    Dim ApprovalActionTxt As String = "A Receipt Note is pending in your bucket for necessary approval. Details are as follows:"
    Dim InvoiceCreationAct As String = "Receipt Note has been finally approved. Details are as follows:"
#End Region

#Region "Procedure"

    Function fillddlGst() As DataTable

        If Session("Gst") Is Nothing Then
            Dim rst As Result = _objDataDetail.GetTaxValuesData(lblPropertyID.Text)
            Dim _dt As DataTable = (rst.ResultSet.Tables(0))

            Session("Gst") = _dt
        End If

        Return CType(Session("Gst"), DataTable)

    End Function
    Public Function CreateReceiptSourceDetailTable() As DataTable
        Dim dt As New DataTable
        dt.Columns.Add("Receipt_Source_ID")
        dt.Columns.Add("IR_ID")
        dt.Columns.Add("MPR_ID")
        dt.Columns.Add("PO_ID")
        dt.Columns.Add("PR_ID")

        Return dt
    End Function
    Private Sub setDefaults()    ' will run when user prepare new form
        txtPreparedBy.Text = Session("UserName")
        txtPreparedBy.ToolTip = Session("UserName")
        txtReceivingDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm:tt}", DateTime.Now)
        txtTransactionID.ReadOnly = False
        txtTransactionID.Enabled = False
    End Sub
    Private Sub setInputEnabled(ByVal _value As Boolean)
        Me.ddlDocumentID.Enabled = _value
        Me.ddlWarehouseID.Enabled = _value
        Me.dgReceiptDetail.Columns(1).Visible = _value

        Me.ddlSourceType.Visible = False
        Me.btnAddItem.Visible = _value
        Me.txtOriginID.Enabled = _value

        Me.btnAddItem.Enabled = _value
        Me.gvReceiptSourceDetail.Columns(0).Visible = _value
        Me.gvReceiptSourceDetail.ShowFooter = _value
        txtIssueRef.Enabled = _value
        Dim lv As ListView

        lv = CType(Me.tabPanelPO.FindControl("lvReceiptTemplate"), ListView)
        lv.Enabled = _value
        SetCostingEnabled(_value)
        txtTransactionID.Visible = False
        lblReceiptID.Visible = False
        txtReceivingDate.Enabled = _value
        txtReceiptTime.Enabled = _value
        'imgReceivingDate.Visible = _value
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
        pnlCollapsible_Approvals.Visible = True
        lblerror.Text = ""
        txtGivenBy.Visible = False
        txtGivenDate.Visible = False
        chkGivenByApproved.Visible = False
        revReceiveDate.Enabled = False
        rfvPreparedDate.Enabled = False
        rfvDocumentID.Enabled = False
        rfvOriginID.Enabled = False
        rfvOriginTypeID.Enabled = False
        rfvReceiveDate.Enabled = False
        rfvWarehouseID.Enabled = False
        rfvPreparedBy.Enabled = False
        rfvInvoiceDate.Enabled = False
        If Request.QueryString("OperationMode") = "Edit" Then

            Me.txtItemSearch.Visible = False    ''Search Item & PO
            Me.btnSearchItem.Visible = False
            lblAddItem.Visible = False
            Me.lblReceiptID.Visible = True
            Me.lblStatusCaption.Visible = True
            Me.lblStatus.Visible = True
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
            'Me.pnlCollapsible_Approvals.Visible = True
            Me.txtSendingReasonEdit.Enabled = False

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
        Dim _ds As DataSet = _objDataDetail.GetStartupData(User.Identity.Name, txtTransactionID.Text.Trim())
        fillddlDocumentID(_ds.Tables(0))
        If ViewState("QueryString") = String.Empty Then
            fillddlWarehouseid(_ds.Tables(1))
        Else
            fillddlWarehouseid(_ds.Tables(6))
        End If

        HttpContext.Current.Session("EmployeeList") = _ds.Tables(2)
        lblPropertyID.Text = _ds.Tables(3).Rows(0)(0)
        lblProperty.Text = _ds.Tables(3).Rows(0)(1)
        fillddlOriginType()

        HttpContext.Current.Session("Department") = _ds.Tables(5)
        Session("AMRAttachmentTypeTable") = _ds.Tables(4)

        If Request.QueryString("OperationMode") = "Edit" Then
            fillddlDocumentID(_ds.Tables(7))
            ddlDocumentID.SelectedValue = _ds.Tables(7).Rows(0)("Form_ID").ToString()
        End If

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
        If Not IsNothing(_ds) Then
            If _ds.Tables(0).Rows.Count > 0 Or Not IsNothing(_ds.Tables(0)) Then
                HttpContext.Current.Session("OriginData") = _ds.Tables(0)
            End If
        End If
    End Sub
    Private Sub fillddlDocumentID(ByVal _dt As DataTable)
        ddlDocumentID.DataSource = _dt
        ddlDocumentID.DataTextField = "Name"
        ddlDocumentID.DataValueField = "Form_id"
        ddlDocumentID.DataBind()
        ddlDocumentID.Items.Insert(0, New System.Web.UI.WebControls.ListItem("-- Select --", String.Empty))
        ddlDocumentID.SelectedIndex = 0
    End Sub
    Private Sub fillddlWarehouseid(ByVal _dt As DataTable)
        ddlWarehouseID.DataSource = _dt
        ddlWarehouseID.DataTextField = "Name"
        ddlWarehouseID.DataValueField = "id"
        ddlWarehouseID.DataBind()
        Me.ddlWarehouseID.Items.Insert(0, New System.Web.UI.WebControls.ListItem("-- Select --", "-1"))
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
        Dim _myTable As DataTable

        If Session("DSNature") Is Nothing Then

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
        ViewState("Total") = _myTable.Tables(1).Rows(0)("Total_Price")
        ViewState("Receipt_detail_data") = _myTable
        dgReceiptDetail.DataSource = _myTable
        dgReceiptDetail.DataBind()

        For Each DataGridItem As DataGridItem In dgReceiptDetail.Items

            Dim lblTotal_Value = DirectCast(DataGridItem.FindControl("lblTotal_Value"), Label)
            Dim ddlgst = DirectCast(DataGridItem.FindControl("ddlgsttax"), DropDownList)
            Dim txtTotalAmount = DirectCast(DataGridItem.FindControl("txtTotalAmount"), TextBox)
            Dim txtTaxValue = DirectCast(DataGridItem.FindControl("txtTaxValue"), TextBox)
            Dim lblItem_ID As Label = DirectCast(DataGridItem.FindControl("lblItem_ID"), Label)
            Dim lblItem_Name As Label = DirectCast(DataGridItem.FindControl("lblItem_Name"), Label)

            Dim Totalcalc As Decimal
            Dim TotalTaxcalc As Decimal
            If (ddlgst.SelectedValue = 0) Then
                Totalcalc = (Convert.ToDecimal(lblTotal_Value.Text) * 0 / 100)
                txtTotalAmount.Text = Totalcalc
            Else
                Totalcalc = (Convert.ToDecimal(lblTotal_Value.Text) * Convert.ToDecimal(ddlgst.SelectedItem.Text) / 100)
                txtTotalAmount.Text = Totalcalc
            End If
            TotalTaxcalc = (Convert.ToDecimal(lblTotal_Value.Text) + Convert.ToDecimal(Totalcalc))
            txtTaxValue.Text = TotalTaxcalc
        Next
        If _myTable.Tables(0).Rows.Count > 0 Then
            dgReceiptDetail.Enabled = False
            btnSave.Visible = False
            btnCalculateTotalPrice.Visible = False
        End If

    End Sub
    Public Sub LoadReceiptSourceDetail(ByVal dtReceiptSourceDetail As DataTable)

        If Request.QueryString("OperationMode") = "Edit" Then
            Dim _ds As DataSet = _objDataDetail.GetFillPOSourceGridByTransactionID(hdnOriginID.Value, lblPropertyID.Text, User.Identity.Name, Request.QueryString("TransactionID").ToString)
            dtReceiptSourceDetail = _ds.Tables(0)

            If dtReceiptSourceDetail.Rows.Count > 0 Then
                For index = 0 To dtReceiptSourceDetail.Rows.Count - 1
                    If dtReceiptSourceDetail.Rows.Count > 1 Then
                        ViewState("POID") = String.Concat(",", dtReceiptSourceDetail.Rows(index)("Transaction_ID").ToString(), ViewState("POID"))
                    Else
                        ViewState("POID") = dtReceiptSourceDetail.Rows(index)("Transaction_ID").ToString()
                        Exit For
                    End If
                Next
            End If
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

        If String.IsNullOrEmpty(txtPurchaseOrder_ID.Text) Then
            Me.lblerror.Text = "Please select a PO."
            Exit Sub
        ElseIf String.IsNullOrEmpty(ddlWarehouseID.SelectedValue) Then
            Me.lblerror.Text = "Please select store."
        End If

        Dim rst As Result = _objDataDetail.ReceiptTemplateByPO(txtPurchaseOrder_ID.Text, ddlWarehouseID.SelectedValue)
        If rst.IsSuccessful = False Then
            Me.lblerror.Text = rst.Message
            Exit Sub
        Else
            If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                Me.lblerror.Text = "Please select valid store as per selected article."
                Exit Sub
            End If
            Me.lblerror.Text = ""

            Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = rst.ResultSet.Tables(0)
            Me.dgReceiptDetail.DataSource = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
            Me.dgReceiptDetail.DataBind()

            For Each DataGridItem As DataGridItem In dgReceiptDetail.Items

                Dim temp = DataGridItem.ItemType
                Dim IsSeriallized As Label = DirectCast(DataGridItem.FindControl("lblIsSerialized"), Label)

                Dim Serial_No As TextBox = DirectCast(DataGridItem.FindControl("txtSerialNo"), TextBox)
                Dim Rec_Qty As TextBox = DirectCast(DataGridItem.FindControl("txtReceived_Qty"), TextBox)
                Dim Tole_Qty As TextBox = DirectCast(DataGridItem.FindControl("txttoleranceqty"), TextBox)
                Dim lblItem_ID As Label = DirectCast(DataGridItem.FindControl("lblItem_ID"), Label)
                Dim lblItem_Name As Label = DirectCast(DataGridItem.FindControl("lblItem_Name"), Label)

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
            lblErrorReceiptDetail.Text = String.Empty

            ViewState("Receipt_detail_data") = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")

            txtIssueRef.Text = rst.ResultSet.Tables(1).Rows(0)(0).ToString()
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
    Private Sub fillData()
        Dim _myTable As DataTable

        rfvDeliveryChallan.Enabled = False
        rfvInvoiceDate.Enabled = False

        Page.Validate()
        If Page.IsValid = True Then
            _myTable = CType(_objDataDetail.GetMasterData(Me.txtTransactionID.Text.Trim), DataSet).Tables(0)
            If _myTable.Rows.Count > 0 Then

                ddlDocumentID.SelectedValue = IIf(_myTable.Rows(0).IsNull("documentTR_ID"), "---Select---", _myTable.Rows(0)("documentTR_ID"))

                txtReceivingDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Receipt_Date"))
                hdnReceiptDate.Value = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Receipt_Date"))
                hdnReceiptTime.Value = String.Format("{0:HH:mm:ss}", _myTable.Rows(0)("Receipt_Date"))
                txtReceiptTime.Text = String.Format("{0:hh:mm tt}", _myTable.Rows(0)("Receipt_Date"))
                txtIssueNote.Text = _myTable.Rows(0)("Issue_Note_Transaction_ID")

                lblProperty.Text = _myTable.Rows(0)("Branch_Name")
                lblPropertyID.Text = _myTable.Rows(0)("Branch_ID")

                Me.txtIssueRef.Text = _myTable.Rows(0)("Import_Ref_No")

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
                ''  If _myTable.Rows(0)("InvoiceDate") <> "&nbsp;" Then
                txtInVoiceDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("InvoiceDate"))
                'End If

                txtInvoiceNo.Text = IIf(_myTable.Rows(0).IsNull("InvoiceNo"), String.Empty, _myTable.Rows(0)("InvoiceNo"))
                txtdeliverychallan.Text = IIf(_myTable.Rows(0).IsNull("DeliveryChallanNo"), String.Empty, _myTable.Rows(0)("DeliveryChallanNo"))
                txtInvoiceNo.Enabled = False
                txtdeliverychallan.Enabled = False
                txtInVoiceDate.Enabled = False
                imgInvoiceDate.Visible = False
                ViewState("PreparedByID") = _myTable.Rows(0)("Make_ID")
                ViewState("Receipt_Master_ID") = _myTable.Rows(0)("Receipt_Master_ID")
                ViewState("Make_User_ID") = _myTable.Rows(0)("Make_User_ID")
                If Not IsDBNull(_myTable.Rows(0)("Make_ID")) Then

                    txtPreparedBy.Text = IIf(_myTable.Rows(0).IsNull("Make_User_ID"), _myTable.Rows(0)("Make_ID"), _myTable.Rows(0)("Make_Name"))
                    txtPreparedBy.ToolTip = _myTable.Rows(0)("Make_ID").ToString.ToLower()

                    txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm:tt}", _myTable.Rows(0)("Make_Date")) 'Changes by Owais'
                End If

                If Not IsDBNull(_myTable.Rows(0)("Given_By")) Then

                    txtGivenBy.Text = _myTable.Rows(0)("Given_By")
                    txtGivenBy.ToolTip = _myTable.Rows(0)("Given_By").ToString.ToLower()
                    txtGivenDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Given_Date"))
                    chkGivenByApproved.Checked = True
                End If

                If Not String.IsNullOrEmpty(_myTable.Rows(0)("Checked_By")) Then

                    txtCheckedBy.Text = _myTable.Rows(0)("Checked_Name")
                    txtCheckedBy.ToolTip = _myTable.Rows(0)("Checked_By").ToString.ToLower()
                    txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", _myTable.Rows(0)("Checked_Date"))
                    chkCheckedByApproved.Checked = True
                    lblCheckedby.Visible = True
                    txtCheckedBy.Visible = True
                    txtCheckedDate.Visible = True
                    chkCheckedByApproved.Visible = True
                    txtCheckedBy.Enabled = False
                    txtCheckedDate.Enabled = False
                    lblCheckedby.Text = "Approval 1 By " + _myTable.Rows(0)("Designation_Approval_1")
                Else
                    lblCheckedby.Text = "Approval 1 By " + AppUtility.GetEmployeeDesignation()

                End If

                If Not String.IsNullOrEmpty(_myTable.Rows(0)("Approved2_By")) Then

                    txtApprove2By.Text = _myTable.Rows(0)("Approved2_Name")
                    txtApprove2By.ToolTip = _myTable.Rows(0)("Approved2_By").ToString.ToLower()
                    txtApprove2Date.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", _myTable.Rows(0)("Approved2_Date"))
                    chkApprove2ByApproved.Checked = True
                    chkCheckedByApproved.Checked = True
                    lblApprovedBy2.Visible = True
                    txtApprove2By.Visible = True
                    txtApprove2Date.Visible = True
                    chkApprove2ByApproved.Visible = True
                    txtApprove2By.Enabled = False
                    txtApprove2Date.Enabled = False
                    lblApprovedBy2.Text = "Approval 2 By " + _myTable.Rows(0)("Designation_Approval_2")
                Else
                    lblApprovedBy2.Text = "Approval 2 By " + AppUtility.GetEmployeeDesignation()

                End If

                Me.lblStatus.Text = _myTable.Rows(0)("Status")

                txtSendingReasonEdit.Text = IIf(_myTable.Rows(0).IsNull("Sending_Reason"), "", _myTable.Rows(0)("Sending_Reason"))
                ddlWarehouseID.SelectedValue = IIf(_myTable.Rows(0).IsNull("warehouse_id"), "", _myTable.Rows(0)("warehouse_id"))


                txtDepartment.Text = IIf(_myTable.Rows(0).IsNull("DirectDepartment"), "", _myTable.Rows(0)("DirectDepartment"))
                hdnDepartmentID.Value = IIf(_myTable.Rows(0).IsNull("DirectDepartmentID"), "", _myTable.Rows(0)("DirectDepartmentID"))


                ddlOriginTypeID.SelectedValue = IIf(_myTable.Rows(0).IsNull("Origin_Type"), "S", _myTable.Rows(0)("Origin_Type"))
                ViewState("SentTo") = IIf(_myTable.Rows(0).IsNull("Sent_To"), "", _myTable.Rows(0)("Sent_To"))

                Dim _myOriginID As Integer ' used due to _myDs value changed
                _myOriginID = IIf(_myTable.Rows(0).IsNull("Origin_ID"), "", _myTable.Rows(0)("Origin_ID"))

                fillddlOriginID(ddlOriginTypeID.SelectedValue, _myOriginID)
                hdnOriginID.Value = _myOriginID
                txtOriginID.Text = _myTable.Rows(0)("Name")
                lblEmpDepartment.Text = _myTable.Rows(0)("Origin_Depart")
                lblEmpDepartment.Visible = False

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

                Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = _myTable.DataSet.Tables(1)

                If Me.chkCheckedByApproved.Checked = True And chkCheckedByApproved.Enabled = False Then
                    Me.gvReceiptSourceDetail.Columns(0).Visible = False
                    Me.gvReceiptSourceDetail.ShowFooter = False

                ElseIf Me.chkCheckedByApproved.Checked = False And chkCheckedByApproved.Enabled = False Then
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
    Private Sub PurchaseEnableDisbale()

        'For Purchase Visible True & False
        Dim Origin As String = "S"
        ddlOriginTypeID.SelectedValue = "S"
        Session("EmployeeOrSupplierOrStore") = "S"
        rfvDeliveryChallan.Enabled = True
        lblEmpDepartment.Visible = False
        rfvInvoiceDate.Enabled = True
        ddlOriginTypeID.Enabled = True
        lblReceiptDate.Text = "Receipt Date"
        lblInvoiceNo.Visible = True
        txtInvoiceNo.Visible = True
        lblImporRef.Visible = True
        txtIssueRef.Visible = True
        lblRequiredForDepartment.Visible = True
        hdnDepartmentID.Value = String.Empty
        txtDepartment.Visible = True
        txtDepartment.Text = String.Empty
        lblInvoiceNo.Visible = True
        txtInvoiceNo.Visible = True
        lblInvoiceDate.Visible = True
        txtInVoiceDate.Visible = True
        imgInvoiceDate.Visible = True
        txtInVoiceDate.Text = String.Empty
        lblDelivery.Visible = True
        txtdeliverychallan.Visible = True
        rfvDeliveryChallan.Enabled = True
        dcnumber.Visible = True
        pnlCollapsible_SourceDetail.Visible = True
        btnAddItem.Visible = True
        store.Visible = True
        Purchasing.Visible = True
        StoreReturn.Visible = False
        hdnOriginID.Value = String.Empty
        txtOriginID.Text = String.Empty
        ddlWarehouseID.SelectedValue = "-1"
        lblStore.Visible = True
        ddlWarehouseID.Visible = True
        gvReceiptSourceDetail.DataSource = Nothing
        gvReceiptSourceDetail.DataBind()
        btnCalculateTotalPrice.Visible = True
        txtReceiptTime.Visible = True
        lbl_UnitPrice.Visible = False
        lbl_txtUnitPrice.Visible = False
        spanInvoiceDate.Visible = True
        lblIssueNoteID.Visible = False
        spnIssueNoteID.Visible = False
        txtIssueNote.Visible = False
        tdlblDeliveryChallan.Visible = True
        tdtxtDeliveryChallan.Visible = True
        tdlblIssueNoteID.Visible = False
        tdtxtIssueNote.Visible = False
        ddlWarehouseID.Enabled = True
        'btnLoadStoreReturnItems.Visible = False

        fillddlOriginID(Origin, "")

    End Sub
    Private Sub StoreReturnEnableDisable()

        'For Store Return Visible True & False
        Dim Origin As String = "D"
        ddlOriginTypeID.SelectedValue = "D"
        Session("EmployeeOrSupplierOrStore") = "D"
        rfvDeliveryChallan.Enabled = False
        rfvInvoiceDate.Enabled = False
        lblEmpDepartment.Visible = False
        ddlOriginTypeID.Enabled = False
        lblReceiptDate.Text = "Return Date"
        lblInvoiceNo.Visible = False
        txtInvoiceNo.Visible = False
        lblImporRef.Visible = False
        txtIssueRef.Visible = False
        lblRequiredForDepartment.Visible = False
        hdnDepartmentID.Value = String.Empty
        txtDepartment.Visible = False
        txtDepartment.Text = String.Empty
        lblInvoiceNo.Visible = False
        txtInvoiceNo.Visible = False
        lblInvoiceDate.Visible = False
        txtInVoiceDate.Visible = False
        imgInvoiceDate.Visible = False
        pnlCollapsible_SourceDetail.Visible = False
        pnlSourceDetail.Visible = False
        ImgSourceDetail.Visible = True
        txtInVoiceDate.Text = String.Empty
        lblDelivery.Visible = False
        txtdeliverychallan.Visible = False
        rfvDeliveryChallan.Enabled = False
        dcnumber.Visible = False
        pnlCollapsible_SourceDetail.Visible = False
        btnAddItem.Visible = False
        lblStore.Visible = False
        ddlWarehouseID.Visible = False
        store.Visible = False
        Purchasing.Visible = False
        StoreReturn.Visible = True
        hdnOriginID.Value = String.Empty
        txtOriginID.Text = String.Empty
        ddlWarehouseID.SelectedValue = "-1"
        gvReceiptSourceDetail.DataSource = Nothing
        gvReceiptSourceDetail.DataBind()
        btnCalculateTotalPrice.Visible = False
        txtReceiptTime.Visible = False
        lbl_UnitPrice.Visible = True
        lbl_txtUnitPrice.Visible = True
        spanInvoiceDate.Visible = False
        fillddlOriginID(Origin, "")

    End Sub
    Private Sub sendMail(ByVal TransactionID As String, ByVal txtProperty As String, ByVal txtDocument As String, ByVal ApprovalAction As String, ByVal SentTo As Integer, ByVal LastApproval As Boolean)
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

            Dim rst As Result = _objDataDetail.GetEmailtable(SentTo, IIf(String.IsNullOrEmpty(ViewState("MakeEmpID")), AppUtility.GetEmployeeID, ViewState("MakeEmpID")), 0)
            If rst.ResultSet.Tables(0).Rows.Count = 0 Or rst.ResultSet.Tables(1).Rows.Count = 0 Then
                Me.lblerror.Visible = True
                Me.lblerror.Text = "Email Address is not exist."
                Exit Sub
            Else
                EmailAddress = rst.ResultSet.Tables(0).Rows(0)(0).ToString() ''Get Email of Sendto
                RoutedName = rst.ResultSet.Tables(0).Rows(0)(1).ToString() ''Get Email of Sendto
            End If

            TransactionID = TransactionID
            'Subject = Prefix & "-P2P-" & TransactionID
            Subject = Prefix & "-P2P-Receipt ID:" & TransactionID 'Changes by Owais'
            Me.lblerror.Text = ""
            IsSuccessfull = SendEmailToAllApproval(EmailAddress, Subject, TransactionID, dt, txtProperty.Trim(), txtDocument.Trim(), ApprovalAction, IIf(LastApproval, ViewState("Make_User_ID"), RoutedName), CcEmail)
            If IsSuccessfull = 1 Then
                _objDataDetail.InsertEmailLogs(ReceiptFormID, TransactionID, AppUtility.GetEmployeeID, EmailAddress, "E", "E")
            End If


        Catch ex As Exception

            Me.lblerror.Text = "SMTP problem , email is not sent!"
        End Try

    End Sub
    Public Function SendEmailToAllApproval(ToEmail As String, subject As String, TransactionID As String, dt As DataTable, ByVal txtProperty As String, ByVal txtDocument As String, ByVal ActionText As String, ByVal RoutedName As String, Optional ByVal CcEmail As String = Nothing) As Integer
        Try
            Dim MailBody(23) As String
            MailBody(0) = ActionText
            'MailBody(1) = "RN No.:"
            MailBody(1) = "RN ID:" 'Changes by Owais
            MailBody(2) = TransactionID.Trim()

            MailBody(3) = "Corporate office/Property: "
            MailBody(4) = txtProperty.Trim()

            'MailBody(5) = "Document: "
            MailBody(5) = "Receipt Type: " 'Changes by Owais
            MailBody(6) = txtDocument.Trim()

            MailBody(7) = "Receipt Date: "
            MailBody(8) = Me.txtReceivingDate.Text.Trim()

            MailBody(9) = "Origin Type: "
            MailBody(10) = Me.ddlOriginTypeID.SelectedItem.ToString().Trim()

            MailBody(11) = "Origin: "
            MailBody(12) = Me.txtOriginID.Text.Trim()

            MailBody(13) = "Store: "
            MailBody(14) = Me.ddlWarehouseID.SelectedItem.ToString().Trim()

            MailBody(17) = "Routed To: "
            MailBody(18) = RoutedName.Trim()

            MailBody(19) = "Sent By: "
            MailBody(20) = User.Identity.Name.Trim()

            MailBody(21) = "Comment: "
            MailBody(22) = Me.txtSendingReasonEdit.Text.Trim()

            MailBody(15) = "Please click following link to view details of your Receipt Note:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + " > " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "</a>"
            MailBody(16) = CompanyName
            Dim EmailFormating As EmailFormating = New EmailFormating
            EmailFormating.SendEmail(ToEmail, subject, MailBody, 8, CcEmail)
            Return 1
        Catch ex As Exception
            Return 0
        End Try
    End Function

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
        SalesTaxInvoiceBO = New SalesTaxInvoiceBusinessObject
        Try
            ViewState("QueryString") = Me.hdnRoutingID.Value

            If Request.QueryString("OperationMode") = "Edit" Then
                If Not Session("RoutingReceiptTransactionID") Is Nothing Then
                    Me.hdnRoutingID.Value = Session("RoutingReceiptTransactionID")
                End If

                setInputEnabled(False)
                SetCostingEnabled(False)
                SetCostingEditEnable(False)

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
                    Response.Write("<Script Language=JavaScript>parent.location.href='../../default4.aspx'</Script>")
                    Exit Sub
                End If

                If ViewState("QueryString") = "" Then

                    ViewState("OrderQty") = 0
                    ViewState("matchOrderQty") = 0
                    'pnlCollapsible_Approvals.Visible = True
                    pnlApprovals.Visible = True
                    Me.TabReceipt.Visible = False
                    AppUtility.setConfig()

                    If HttpContext.Current.Session("DSFinancialDate") Is Nothing = False Then
                        Dim _dtTemp As DataTable = CType(HttpContext.Current.Session("DSFinancialDate"), DataTable)

                        If System.DateTime.Today.ToShortDateString() > CDate(_dtTemp.Rows(0)("End_Date")) Then
                            Response.Write("<Script Language=JavaScript>alert('New transaction is not allowed, because financial year has already ended! Please start new financial year balance process.')</Script>")
                            Response.Write("<Script Language=JavaScript>window.location.href='../../default4.aspx'</Script>")
                            Exit Sub
                        End If
                    Else
                        Response.Write("<Script Language=JavaScript>window.location.href='../../default4.aspx'</Script>")
                        Exit Sub
                    End If

                    txtClear()
                    ViewState("RecFound") = "0" 'Add mode validation in btnsave

                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), ReceiptFormID, "CanPrepare") Then

                        setDefaults()
                        fillDDL()
                        setInputEnabled(True)
                        ddlDocumentID.SelectedValue = 1
                        ddlDocumentID.Enabled = False
                        ddlOriginTypeID.Enabled = False
                        FillbyDefaultValues() '' For by Default Values Add
                        Dim rnd As New Random()
                        Me.txtTransactionID.Text = "newRec" + rnd.Next(1000, 99999999).ToString()
                        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = CreateDCAttachmentDetailTable()
                        Me.LoadDCAttachmentDetail(Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"))

                        Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = CreateReceiptSourceDetailTable()
                        LoadReceiptSourceDetail(Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable"))
                    Else
                        Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                        Response.Write("<Script Language=JavaScript>parent.location.href='../../default4.aspx'</Script>")
                        Exit Sub
                    End If

                Else
                    lbtnRef.Visible = False
                    txtTransactionID.Text = ViewState("QueryString")
                    txtTransactionID.ReadOnly = True
                    btnSave.Visible = True
                    pnlApprovals.Visible = True
                    'pnlCollapsible_Approvals.Visible = True

                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), ReceiptFormID) Then
                        Dim rows() As DataRow
                        rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + ReceiptFormID.ToString())
                        fillDDL()

                        If ddlDocumentID.SelectedValue = "4" Or ddlDocumentID.SelectedItem.Text = "Store Return" Then 'For Store Return

                            StoreReturnEnableDisable()
                            fillData()
                            StoreReturn.Visible = False
                            chkIssueNoteGeneration.Visible = False
                            lblStore.Visible = True
                            ddlWarehouseID.Visible = True

                            tdlblDeliveryChallan.Visible = False
                            tdtxtDeliveryChallan.Visible = False

                            lblIssueNoteID.Visible = True
                            spnIssueNoteID.Visible = True
                            txtIssueNote.Visible = True
                            txtIssueNote.Enabled = False

                        ElseIf ddlDocumentID.SelectedValue = "1" Or ddlDocumentID.SelectedItem.Text = "Purchase" Then 'For Purchasing

                            PurchaseEnableDisbale()
                            fillData()
                            Purchasing.Visible = True
                            ddlOriginTypeID.Enabled = False
                            ddlWarehouseID.Enabled = False
                            imgReceivingDate.Visible = False
                            btnAddItem.Visible = False

                        End If

                        Me.TabReceipt.ActiveTabIndex = 0
                        If UtilityMethods.IsRightAllowed(rows(0), "CanApprove1") And AppUtility.GetEmployeeID <> ViewState("PreparedByID").ToString Then                           '' 2=Checked By
                            If txtCheckedBy.Text.Trim = "" Then
                                chkCheckedByApproved.Enabled = False
                                setInputEnabled(False)
                                EnableNDisableApproval_1()
                            End If
                        ElseIf UtilityMethods.IsRightAllowed(rows(0), "CanApprove2") And AppUtility.GetEmployeeID <> ViewState("PreparedByID").ToString Then '' 2=Approved By (Approve2By)

                            If Me.chkCheckedByApproved.Checked = True And Me.chkCheckedByApproved.Enabled = False Then
                                If txtApprove2By.Text = "" Then
                                    EnableNDisableApproval_2()
                                    setInputEnabled(False)
                                    If Me.ddlDocumentID.SelectedValue = 43 Then  'Store Transfer ID
                                        Me.btnAvgUnitPrice.Visible = True
                                    Else
                                        Me.btnAvgUnitPrice.Visible = False
                                    End If

                                End If
                            End If
                        End If
                    End If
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
            rfvInvoiceDate.Enabled = True
            'revPreparedDate.Enabled = True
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

                Dim _dtTemp As Result = getFinancialDate(CDate(_recDate(0)))

                If Not (CDate(_recDate(0)) >= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("Start_Date")) And CDate(_recDate(0)) <= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("End_Date"))) Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Receipt Date must be within the financial year period!"
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                End If

                If ViewState("RecFound") = "0" Then

                    ''comment out below condition on HG request to allow back dated transactions
                    '_myDt = _objDataDetail.GetTransactionDateMax(ddlWarehouseID.SelectedValue)

                    'If _myDt.Rows.Count > 0 Then
                    '    If _myDt.Rows(0).IsNull(0) = False Then

                    '        If CDate(_recDate(0)) = CDate(DateTime.Now.Date) Or CDate(_recDate(0)) <> CDate(_myDt.Rows(0)(0)).Date Then
                    '            _recDate(0) = _recDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())
                    '        Else

                    '            _recDate(0) = _recDate(0) + " " + String.Format("{0:HH:mm:ss}", CDate(_myDt.Rows(0)(0)).AddSeconds(40))
                    '        End If

                    '        If (CDate(_recDate(0)) >= CDate(_dtTemp.Rows(0)("Start_Date"))) Then

                    '            If CDate(_recDate(0)).Date < CDate(_myDt.Rows(0)(0)).Date Then
                    '                Me.lblerror.Text = "Receipt Date must be greater than or equal to the last Receipt Date i.e (" & CDate(_myDt.Rows(0)(0)).ToString("dd/MM/yyyy") & ")!"
                    '                Exit Sub
                    '            Else
                    '                Me.lblerror.Text = ""
                    '            End If
                    '        End If

                    '    Else
                    '        _recDate(0) = _recDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())
                    '    End If
                    'Else

                    _recDate(0) = _recDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())
                    'End If

                    Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
                    Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")

                    _SendingReasons = Me.txtSendingReasonEdit.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)

                    hdnReceiptDate.Value = String.Format("{0:dd/MM/yyyy}", CDate(_recDate(0)))

                End If

                If txtReceiptTime.Text <> String.Empty Then
                    hdnReceiptTime.Value = String.Format("{0:HH:mm tt}", txtReceiptTime.Text.Trim)
                Else
                    hdnReceiptTime.Value = String.Format("{0:HH:mm:ss}", CDate(_recDate(0)))
                End If

                ''Code Block For Validation Receipt Date Which Lie in the Current Month Period.
                Dim rst As Result = _objDataDetail.MONTHCHECKBYUSERDETAIL(GetMDYDate(Me.hdnReceiptDate.Value) + " " + Me.hdnReceiptTime.Value, lblPropertyID.Text)


                If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                    Me.lblerror.Text = "Please note month of the Receipt Date has been closed, please enter valid Receipt Date."
                    Return
                ElseIf rst.ResultSet.Tables(1).Rows.Count > 0 And Convert.ToInt32(rst.ResultSet.Tables(1).Rows(0)("StatusCheck")) <> 1 Then

                    Me.lblerror.Text = "Please note previous month of the Receipt Date is not yet closed, Please close previous month prior to making new month's Receipts."
                    Return

                End If

                ''Code Block For Validation Invoice Date Which Lie in the Current Month Period.
                Dim rstInvoiceDate As Result = _objDataDetail.MONTHCHECKBYUSERDETAIL(GetMDYDate(Me.txtInVoiceDate.Text), lblPropertyID.Text)


                If rstInvoiceDate.ResultSet.Tables(0).Rows.Count > 0 Then
                    Me.lblerror.Text = "Please note month of the Invoice Date has been closed, please enter valid Invoice Date."
                    Return
                ElseIf rstInvoiceDate.ResultSet.Tables(1).Rows.Count > 0 And Convert.ToInt32(rstInvoiceDate.ResultSet.Tables(1).Rows(0)("StatusCheck")) <> 1 Then

                    Me.lblerror.Text = "Please note previous month of the Invoice Date is not yet closed, Please close previous month prior to making new month's Receipts."
                    Return

                End If

                ViewState("RecFound") = "1"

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

                    txtdeliverychallan.Enabled = False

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
        Dim strTransactions As String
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

        If (txtDepartment.Enabled = True And (txtDepartment.Text = "" Or hdnDepartmentID.Value = "")) Then
            lblerror.Text = "Please enter Required for Department for direct article."
            Return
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
            rfvInvoiceDate.Enabled = False

            Page.Validate("Save")
            If Page.IsValid = True Then

                If dgReceiptDetail.Items.Count = 0 Then
                    lblerror.Text = "Please Add Quantity."
                    Exit Sub
                End If

                _recDate = txtReceivingDate.Text.Split("/")

                If txtReceiptTime.Text <> String.Empty Then
                    hdnReceiptTime.Value = String.Format("{0:HH:mm tt}", txtReceiptTime.Text.Trim)
                End If

                _recDate(0) = _recDate(2) & "-" & _recDate(1) & "-" & _recDate(0) & " " & hdnReceiptTime.Value

                If CDate(_recDate(0)) > Now Then
                    Me.lblerror.Text = "Receipt Date must be less than or equal to current date!"
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                End If

                Dim _dtTemp As Result = getFinancialDate(CDate(_recDate(0)))

                If (txtApprove2By.Text = String.Empty And txtApprove2By.Text = User.Identity.Name) Then

                    If txtApprove2By.Text = String.Empty And txtApprove2By.Text = "" Then

                        If Not (CDate(_recDate(0)) >= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("Start_Date")) And CDate(_recDate(0)) <= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("End_Date"))) Then
                            Me.lblerror.Visible = True
                            Me.lblerror.Text = "Transaction ID and Receipt Date must be within the financial year period!"
                            Exit Sub
                        Else
                            Me.lblerror.Text = ""
                        End If

                    End If
                End If

                ''Code Block For Validation Receipt Date Which Lie in the Current Month Period.
                Dim rst As Result = _objDataDetail.MONTHCHECKBYUSERDETAIL(_recDate(0), lblPropertyID.Text)

                If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                    Me.lblerror.Text = "Please note month of the Receipt Date has been closed, please enter valid Receipt Date."
                    Return
                ElseIf rst.ResultSet.Tables(1).Rows.Count > 0 And Convert.ToInt32(rst.ResultSet.Tables(1).Rows(0)("StatusCheck")) <> 1 Then
                    Me.lblerror.Text = "Please note previous month of the Receipt Date is not yet closed, Please close previous month prior to making new month's Receipts."
                    Return
                End If


                ''Code Block For Validation Invoice Date Which Lie in the Current Month Period.
                Dim rstInvoiceDate As Result = _objDataDetail.MONTHCHECKBYUSERDETAIL(GetMDYDate(Me.txtInVoiceDate.Text), lblPropertyID.Text)


                If rstInvoiceDate.ResultSet.Tables(0).Rows.Count > 0 Then
                    Me.lblerror.Text = "Please note month of the Invoice Date has been closed, please enter valid Invoice Date."
                    Return
                ElseIf rstInvoiceDate.ResultSet.Tables(1).Rows.Count > 0 And Convert.ToInt32(rstInvoiceDate.ResultSet.Tables(1).Rows(0)("StatusCheck")) <> 1 Then

                    Me.lblerror.Text = "Please note previous month of the Invoice Date is not yet closed, Please close previous month prior to making new month's Receipts."
                    Return

                End If

                If ViewState("RecFound") = "1" Then

                    Dim LastApproval As Boolean
                    If txtPreparedBy.ToolTip = Session("UserName") And ViewState("QueryString") = "" Then

                        Dim ReceiveDate = GetMDYDate(txtReceivingDate.Text)

                        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
                        'dt.Columns.Remove("TotalPer")
                        'dt.Columns.Remove("TotalTaxValue")
                        'dt.AcceptChanges()

                        If ddlDocumentID.SelectedItem.Text = "Store Return" And ddlDocumentID.SelectedValue = "4" Then

                            Dim StoreReturnInsert As Result
                            Dim Transaction_ID_Store_Return As String

                            Dim dtReceiptDetail As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")

                            For index = 0 To dtReceiptDetail.Rows.Count - 1
                                If Not String.IsNullOrEmpty(dtReceiptDetail.Rows(index)("Manufacturing_Date").ToString()) Then
                                    dtReceiptDetail.Rows(index)("Manufacturing_Date") = GetMDYDate(dtReceiptDetail.Rows(index)("Manufacturing_Date"))
                                End If
                                If Not String.IsNullOrEmpty(dtReceiptDetail.Rows(index)("Expiry_Date").ToString()) Then
                                    dtReceiptDetail.Rows(index)("Expiry_Date") = GetMDYDate(dtReceiptDetail.Rows(index)("Expiry_Date"))
                                End If
                            Next

                            dtReceiptDetail.Columns.Remove("TotalPer")
                            dtReceiptDetail.Columns.Remove("TotalTaxValue")
                            dtReceiptDetail.AcceptChanges()

                            StoreReturnInsert = _objDataDetail.InsertStoreReturnRecord(_recDate(0), ddlDocumentID.SelectedItem.Text, lblPropertyID.Text, AppUtility.GetEmployeeID, ddlWarehouseID.SelectedValue, ddlOriginTypeID.SelectedValue, hdnOriginID.Value, dtReceiptDetail, Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"), txtIssueNote.Text.Trim(), "")

                            If StoreReturnInsert.IsSuccessful Then

                                Dim rst2 As DataSet = _objDataDetail.GetReceiptTransactionID(StoreReturnInsert.Identity, "RN")

                                If rst2.Tables(0).Rows.Count > 0 Then

                                    Transaction_ID_Store_Return = rst2.Tables(0).Rows(0)(0).ToString()

                                    Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString()
                                    Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                                    path += IIf(companyid = 1, "PSL/ReceiptAttachment", "HHL/ReceiptAttachment")
                                    Dim line As String = ViewState("str")
                                    Dim arr As New List(Of String)
                                    Dim i As Integer = 0

                                    If line <> "" Or line <> Nothing Then
                                        For Each ExistingFileName In line.Split(",")
                                            If ExistingFileName <> "" Then
                                                Dim ExistingFileName2 As String = Transaction_ID_Store_Return & "-" & ExistingFileName
                                                Dim FourthparamFileName As String = ExistingFileName2.Split("-")(3).Trim()
                                                Dim attachmentdetailid As String = ExistingFileName2.Split("-")(2).Trim()
                                                Dim NewfileName As String = String.Concat(Transaction_ID_Store_Return & "-" & companyid & "-" & attachmentdetailid & "-" & FourthparamFileName)
                                                Dim TheFile As New FileInfo(path & "\" + ExistingFileName)
                                                If TheFile.Exists Then
                                                    File.Move(path & "\" + ExistingFileName, path & "\" + NewfileName)
                                                End If
                                                i = i + 1
                                            End If
                                        Next
                                    End If

                                End If

                                Activity_Type_ID = 1
                                NextLevelEmployee = _objDataDetail.GetNextLevelEmployeeData(Convert.ToInt32(ReceiptFormID), Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ddlWarehouseID.SelectedValue), 1, False)
                                InsertSysActMaster = _objDataDetail.InsertSysActRecord(User.Identity.Name, StoreReturnInsert.Identity.ToString(), ReceiptFormID, Activity_Type_ID, NextLevelEmployee.Tables(0).Rows(0)("Employee_ID"), txtSendingReasonEdit.Text.Trim, "E", 1)
                                sendMail(Transaction_ID_Store_Return.ToString(), Me.lblProperty.Text.Trim(), Me.ddlDocumentID.SelectedItem.ToString().Trim(), ApprovalActionTxt, NextLevelEmployee.Tables(0).Rows(0)("Employee_ID").ToString(), False)
                                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Store Return ID: " + Transaction_ID_Store_Return.ToString() + " has been saved successfully and sent to " + NextLevelEmployee.Tables(0).Rows(0)(1).ToString() + " - " + NextLevelEmployee.Tables(0).Rows(0)("Designation").ToString().Trim() + ".');window.location.href='../../Inventory/Transactions/Receipt.aspx'", True)

                                Return

                            End If
                        End If

                        For index = 0 To dt.Rows.Count - 1
                            If Not String.IsNullOrEmpty(dt.Rows(index)("Manufacturing_Date")) Then
                                dt.Rows(index)("Manufacturing_Date") = GetMDYDate(dt.Rows(index)("Manufacturing_Date"))
                            End If
                            If Not String.IsNullOrEmpty(dt.Rows(index)("Expiry_Date")) Then
                                dt.Rows(index)("Expiry_Date") = GetMDYDate(dt.Rows(index)("Expiry_Date"))
                            End If
                        Next

                        dt.AcceptChanges()
                        Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = dt
                        Dim dt1 As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")

                        Dim rst1 As Result = _objDataDetail.OverReceiving(txtPurchaseOrder_ID.Text, lblPropertyID.Text, dt1)

                        If rst1.ResultSet.Tables(0).Rows.Count > 0 Then
                            Me.lblerror.Text = "Please Note you are entering receiving quantity more than approved on Purchase Order, please contact your administrator."
                            Return

                        End If
                        If (txtInVoiceDate.Text <> "") Then
                            Rest = _objDataDetail.InsertRecord(_recDate(0), ddlDocumentID.SelectedItem.Text, lblPropertyID.Text, AppUtility.GetEmployeeID, ddlWarehouseID.SelectedValue, ddlOriginTypeID.SelectedValue, hdnOriginID.Value, txtIssueRef.Text, txtPurchaseOrder_ID.Text, txtRec_Quantities.Text, txtItem_IDs.Text, txtDescription.Text, txtSerial_No.Text, txtdeliverychallan.Text, txtInvoiceNo.Text, GetMDYDate(Me.txtInVoiceDate.Text.Trim), dt, Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"), IIf(hdnDepartmentID.Value = "", 0, hdnDepartmentID.Value))
                        Else
                            txtInVoiceDate.Text = Nothing
                            Rest = _objDataDetail.InsertRecord(_recDate(0), ddlDocumentID.SelectedItem.Text, lblPropertyID.Text, AppUtility.GetEmployeeID, ddlWarehouseID.SelectedValue, ddlOriginTypeID.SelectedValue, hdnOriginID.Value, txtIssueRef.Text, txtPurchaseOrder_ID.Text, txtRec_Quantities.Text, txtItem_IDs.Text, txtDescription.Text, txtSerial_No.Text, txtdeliverychallan.Text, txtInvoiceNo.Text, Nothing, dt, Session(txtTransactionID.Text.Trim + "AttachmentDetailTable"), IIf(hdnDepartmentID.Value = "", 0, hdnDepartmentID.Value))

                        End If

                        Dim strTransactionID As String
                        If Rest.IsSuccessful Then
                            Dim rst2 As DataSet = _objDataDetail.GetReceiptTransactionID(Rest.Identity, "RN")

                            If rst2.Tables(0).Rows.Count > 0 Then

                                strTransactionID = rst2.Tables(0).Rows(0)(0).ToString()
                                Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString()
                                Dim path = System.Configuration.ConfigurationManager.AppSettings("ProcurementAttachPath")
                                path += IIf(companyid = 1, "PSL/ReceiptAttachment", "HHL/ReceiptAttachment")
                                Dim line As String = ViewState("str")
                                Dim arr As New List(Of String)
                                Dim i As Integer = 0
                                If line <> "" Or line <> Nothing Then
                                    For Each ExistingFileName In line.Split(",")
                                        If ExistingFileName <> "" Then
                                            Dim ExistingFileName2 As String = strTransactionID & "-" & ExistingFileName
                                            Dim FourthparamFileName As String = ExistingFileName2.Split("-")(4).Trim()
                                            Dim attachmentdetailid As String = ExistingFileName2.Split("-")(2).Trim()
                                            Dim attachmentdetailid2 As String = ExistingFileName2.Split("-")(3).Trim()
                                            Dim NewfileName As String = String.Concat(strTransactionID & "-" & companyid & "-" & attachmentdetailid & "-" & attachmentdetailid2 & "-" & FourthparamFileName)
                                            Dim TheFile As New FileInfo(path & "\" + ExistingFileName)
                                            If TheFile.Exists Then
                                                File.Move(path & "\" + ExistingFileName, path & "\" + NewfileName)
                                            End If
                                            i = i + 1
                                        End If
                                    Next
                                End If

                            End If

                            'If rst2.Tables(0).Rows.Count > 0 Then

                            '    strTransactionID = rst2.Tables(0).Rows(0)(0).ToString()
                            '    Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString
                            '    Dim line As String = ViewState("str")
                            '    Dim arr As New List(Of String)
                            '    Dim i As Integer = 0
                            '    If line <> "" Or line <> Nothing Then
                            '        For Each ExistingFileName In line.Split(",")
                            '            If ExistingFileName <> "" Then
                            '                Dim ExistingFileName2 As String = strTransactionID & "-" & ExistingFileName
                            '                Dim FourthparamFileName As String = ExistingFileName2.Split("-")(3).Trim()
                            '                Dim attachmentdetailid As String = ExistingFileName2.Split("-")(2).Trim()
                            '                Dim NewfileName As String = String.Concat(strTransactionID & "-" & companyid & "-" & attachmentdetailid & "-" & FourthparamFileName)
                            '                Dim TheFile As New FileInfo((Server.MapPath("~/Inventory/ReceiptAttachment") & "\") + ExistingFileName)
                            '                If TheFile.Exists Then
                            '                    File.Move((Server.MapPath("~/Inventory/ReceiptAttachment") & "\") + ExistingFileName, (Server.MapPath("~/Inventory/ReceiptAttachment") & "\") + NewfileName)
                            '                End If
                            '                i = i + 1
                            '            End If
                            '        Next
                            '    End If

                            'End If
                            Activity_Type_ID = 1
                            NextLevelEmployee = _objDataDetail.GetNextLevelEmployeeData(Convert.ToInt32(ReceiptFormID), Convert.ToInt32(lblPropertyID.Text), Convert.ToInt32(ddlWarehouseID.SelectedValue), 1, False)
                            InsertSysActMaster = _objDataDetail.InsertSysActRecord(User.Identity.Name, Rest.Identity.ToString(), ReceiptFormID, Activity_Type_ID, NextLevelEmployee.Tables(0).Rows(0)("Employee_ID"), txtSendingReasonEdit.Text.Trim, "E", 1)
                            sendMail(strTransactionID, Me.lblProperty.Text.Trim(), Me.ddlDocumentID.SelectedItem.ToString().Trim(), ApprovalActionTxt, NextLevelEmployee.Tables(0).Rows(0)("Employee_ID").ToString(), False)

                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Receipt Note ID: " + strTransactionID + " has been saved successfully and sent to " + NextLevelEmployee.Tables(0).Rows(0)(1).ToString() + " - " + NextLevelEmployee.Tables(0).Rows(0)("Designation").ToString().Trim() + ".');window.location.href='../../Inventory/Transactions/Receipt.aspx'", True)
                        Else
                            lblerror.Text = Rest.Message
                            Return
                        End If

                    Else

                        _myCnn.Open()
                        _myTrans = _myCnn.BeginTransaction

                        Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")

                        _SendingReasons = Me.txtSendingReasonEdit.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)

                        Dim rows() As DataRow
                        rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + ReceiptFormID.ToString())


                        If chkCheckedByApproved.Checked = True And txtCheckedBy.ToolTip = Session("UserName") Then

                            Dim dt As DataSet = _objDataDetail.TRANSACTIONEXISTINGCHECKING(Me.txtTransactionID.Text.Trim)

                            If dt.Tables(0).Rows.Count > 0 Then
                                lblerror.Text = "The transaction is already Checked By."
                                btnApprove.Enabled = False
                                Exit Sub
                            Else
                                Me.lblerror.Text = ""
                            End If

                        End If

                        strTransactions = _objDataDetail.GetUnCheckedTransaction(Me.txtTransactionID.Text.Trim, Me.ddlWarehouseID.SelectedValue, CDate(_recDate(0)))
                        If strTransactions <> String.Empty Then
                            Me.lblerror.Text = String.Concat("The earlier transaction(s) ", strTransactions, IIf(strTransactions.IndexOf(",") >= 0, " are ", " is "), "pending; please Check-by it first!")
                            btnApprove.Enabled = False
                            Exit Sub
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

                            If ddlDocumentID.SelectedItem.Text = "Store Return" And ddlDocumentID.SelectedValue = "4" Then

                                _RetVal = _objDataDetail.ProcessReceipt(_myCnn, _myTrans, Me.txtTransactionID.Text.Trim, Me.ddlWarehouseID.SelectedValue, Me.ddlOriginTypeID.SelectedValue, Me.hdnOriginID.Value, Me.ddlDocumentID.SelectedValue, GetMDYDate(Me.txtReceivingDate.Text) + " " + hdnReceiptTime.Value, lblPropertyID.Text)

                                _ReturnValue = _RetVal.Split(";")

                                If _ReturnValue(0) = "0" Then
                                    lblerror.Text = _ReturnValue(1)
                                    Exit Sub
                                Else
                                    Me.lblerror.Text = ""

                                    _RetVal = _objDataDetail.UpdateReceiptMaster(ViewState("Receipt_Master_ID"))

                                    _ReturnValue = _RetVal.Split(";")

                                    Activity_Type_ID = 2

                                    _RetVal = _objDataDetail.UpdateReceiptMasterApproved(ViewState("Receipt_Master_ID"))

                                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Store Return ID: " + txtTransactionID.Text.ToString() + " has been saved successfully" + ".'); window.location.href='../../Inventory/Transactions/ReceiptList.aspx'", True)
                                End If

                                Return

                            End If


                            _RetVal = _objDataDetail.ProcessReceipt(_myCnn, _myTrans, Me.txtTransactionID.Text.Trim, Me.ddlWarehouseID.SelectedValue, Me.ddlOriginTypeID.SelectedValue, Me.hdnOriginID.Value, Me.ddlDocumentID.SelectedValue, GetMDYDate(Me.txtReceivingDate.Text) + " " + hdnReceiptTime.Value, lblPropertyID.Text)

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
                            InsertSysActMaster = _objDataDetail.InsertSysActRecord(User.Identity.Name, ViewState("Receipt_Master_ID"), ReceiptFormID, Activity_Type_ID, NextLevelEmployee.Tables(0).Rows(0)("Employee_ID"), txtSendingReasonEdit.Text.Trim, "E", Me.ApprovalSequence_1.Text + 1)
                            sendMail(Me.txtTransactionID.Text.Trim(), Me.lblProperty.Text.Trim(), Me.ddlDocumentID.SelectedItem.ToString().Trim(), ApprovalActionTxt, NextLevelEmployee.Tables(0).Rows(0)("Employee_ID").ToString(), False)

                            If (chkIssueNoteGeneration.Checked = True) Then
                                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Receipt Note ID: " + txtTransactionID.Text.Trim() + " has been saved successfully and sent to " + NextLevelEmployee.Tables(0).Rows(0)(1).ToString() + " - " + NextLevelEmployee.Tables(0).Rows(0)("Designation").ToString() + ".'); window.location.href='Issue.aspx?OperationMode=DIN&RID=" + txtTransactionID.Text.ToString() + "'", True)
                                btnApprove.Enabled = False
                            Else
                                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Receipt Note ID: " + txtTransactionID.Text.ToString() + " has been saved successfully and sent to " + NextLevelEmployee.Tables(0).Rows(0)(1).ToString() + " - " + NextLevelEmployee.Tables(0).Rows(0)("Designation").ToString() + ".'); window.location.href='../../Inventory/Transactions/ReceiptList.aspx'", True)
                                btnApprove.Enabled = False
                            End If
                        End If

                    End If

                    If chkApprove2ByApproved.Checked = True And txtApprove2By.ToolTip = User.Identity.Name Then

                        _RetVal = _objDataDetail.UpdateReceiptMasterApproved(ViewState("Receipt_Master_ID"))
                        _ReturnValue = _RetVal.Split(";")

                        Session("POTransactionID") = ViewState("POID")
                        Session("SupplierID") = hdnOriginID.Value
                        Session("RNTransactionID") = txtTransactionID.Text.Trim()
                        If LastApproval Then
                            Activity_Type_ID = 15
                            InsertSysActMaster = _objDataDetail.InsertSysActRecord(User.Identity.Name, ViewState("Receipt_Master_ID"), ReceiptFormID, Activity_Type_ID, txtPreparedBy.ToolTip, txtSendingReasonEdit.Text.Trim, "E", Me.ApprovalSequence_1.Text + 1)
                        End If
                        If Me.ddlOriginTypeID.SelectedValue = "S" And ddlDocumentID.SelectedValue = 1 Then
                            sendMail(Me.txtTransactionID.Text.Trim(), Me.lblProperty.Text.Trim(), Me.ddlDocumentID.SelectedItem.ToString().Trim(), InvoiceCreationAct, AppUtility.GetEmployeeID, LastApproval)
                            PaymentAdviceGenerationProcess()
                            ScriptManager.RegisterClientScriptBlock(Me.Page, Me.GetType, "click1", "alert('The Receipt Note ID: " + txtTransactionID.Text + " has been saved successfully and The Payment Advice ID: " + SalesTaxInvoiceBO.PaymentAdvTransactionID.ToString() + " has been generated" + ".'); window.location.href='../../default4.aspx'", True)
                            btnApprove.Enabled = False
                        Else
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Receipt Note ID: " + txtTransactionID.Text.ToString() + " has been saved successfully" + ".'); window.location.href='../../Inventory/Transactions/ReceiptList.aspx'", True)
                            btnApprove.Enabled = False
                        End If
                        _ActivityType = "Approve2By"
                    End If

                End If

            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub
    Private Sub ddlOriginTypeID_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlOriginTypeID.SelectedIndexChanged

        Me.txtOriginID.Text = String.Empty
        Me.hdnOriginID.Value = String.Empty
        Me.gvReceiptSourceDetail.DataSource = Nothing
        Me.gvReceiptSourceDetail.DataBind()
        If Not ddlOriginTypeID.SelectedValue = "" Then
            fillddlOriginID(ddlOriginTypeID.SelectedValue, "")
        End If

    End Sub
    Private Sub PaymentAdviceGenerationProcess()

        Dim rst As Result
        rst = SalesTaxInvoiceBO.GetPOGenerated(ViewState("POID"), txtTransactionID.Text)
        If rst.IsSuccessful Then
            If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('Payment Advice is already generated. Please contact helpdesk and re-approve Receipt Note.');location.href = '../../default4.aspx';", True) 'Change by Owais'
                Exit Sub
            Else
                Dim rstApprovalUser As Result = SalesTaxInvoiceBO.GetApprovalSequence(SalesTaxInvoiceFormID, lblPropertyID.Text, 1)

                Dim rst1 As Result = SalesTaxInvoiceBO.AutoInsertRecord(txtTransactionID.Text, User.Identity.Name)
                SalesTaxInvoiceBO.PaymentAdvTransactionID = rst1.Message
                If rst1.IsSuccessful Then
                    PaymentadvicesendMail(txtTransactionID.Text, False)
                    'ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "alert('The Receipt Note ID: " + txtTransactionID.Text.ToString() + " has been saved successfully & Payment Advice has been generated " + ".'); '", True)
                    'ScriptManager.RegisterClientScriptBlock(Me.Page, Me.GetType, "click1", "alert('The Payment Advice ID: " + txtTransactionID.Text + " has been saved successfully and sent to " + rstApprovalUser.ResultSet.Tables(0).Rows(0)("Employee_Name").ToString().Trim() + ".'); window.location.href='../../default4.aspx'", True)
                End If
            End If
        End If
    End Sub
    Private Sub PaymentadvicesendMail(ByVal Transaction_ID As String, ByVal LastApproved As Boolean)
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

            Dim rstApprovalUser As Result = SalesTaxInvoiceBO.GetApprovalSequence(SalesTaxInvoiceFormID, lblPropertyID.Text, 1)
            Dim Sentto As String = rstApprovalUser.ResultSet.Tables(0).Rows(0)("User_ID")

            Dim rst As Result = Me.SalesTaxInvoiceBO.Get_Employee_Email(Sentto.Trim)



            Dim rstPRID_InitiatorEmail As Result = Me.SalesTaxInvoiceBO.GetPRIDByPOID(ViewState("POID")(0), txtTransactionID.Text)
            If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                EmailTo = rst.ResultSet.Tables(0).Rows(0)("Email")
                Me.lblerror.Text = ""
            Else
                Me.lblerror.Text = "Employee email address is not defined in profile!"
                Exit Sub
            End If


            Dim MailBody(15) As String

            Dim EmailFormating As EmailFormating = New EmailFormating

            Subject = Prefix & "-P2P-Payment Advice ID:" & Transaction_ID
            MailBody(0) = IIf(Request.QueryString("OperationMode") = "Auto", "Respected Supplier", "Respected User")
            MailBody(1) = IIf(LastApproved, "", ApprovalActionTxt) ''Changes by Owais
            MailBody(2) = "Payment Advice ID: "
            MailBody(3) = Transaction_ID
            MailBody(4) = "PO No.: "
            MailBody(5) = ViewState("POID")(1)
            MailBody(6) = "RN No.: "
            MailBody(7) = Session("RNTransactionID").ToString().Trim()
            MailBody(8) = "Item: "
            MailBody(9) = "Please click following link to view details of your Receipt Note:" + "<br>" + "<a href= " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + " > " + System.Configuration.ConfigurationManager.AppSettings("DashboardLink") + "</a>"
            MailBody(10) = "Total Price (PKR): "
            MailBody(11) = ""       'Math.Round(Convert.ToDecimal(txtNetPayableValue.Text)).ToString("###,##0.##")
            MailBody(12) = "Supplier: "
            MailBody(13) = txtOriginID.Text
            MailBody(14) = CompanyName


            EmailFormating.SendEmail(EmailTo, Subject, MailBody, 4, String.Empty, Transaction_ID.ToString())
            SalesTaxInvoiceBO.InsertEmailLogs(SalesTaxInvoiceFormID, Transaction_ID, AppUtility.GetEmployeeID, SupplierEmail, "E", "E")
            'ElseIf Request.QueryString("OperationMode") = "Auto" Then
            '    EmailFormating.SendEmail(SupplierEmail, Subject, MailBody, 4, rstPRID_InitiatorEmail.ResultSet.Tables(1).Rows(0)("Email").ToString(), Transaction_ID.ToString())
            '    SalesTaxInvoiceBO.InsertEmailLogs(SalesTaxInvoiceFormID, Transaction_ID, AppUtility.GetEmployeeID, SupplierEmail, "S", "E")


        Catch ex As Exception
            'Me.lblerror.Text = ex.ToString
            Me.lblerror.Text = "SMTP problem , email is not sent!"
        End Try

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
                    'dgReceiptDetail.ShowFooter = False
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

                    End If


                    fillDGReceiptDetail(ViewState("POID"), "", "", "", "")
                    fillReceiptFinancialSummary()

                    TabReceipt.ActiveTabIndex = 1

            End Select

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    Protected Sub dgReceiptDetail_ItemDataBound(sender As Object, e As DataGridItemEventArgs)
        'ViewState("Total") = IIf(ViewState("Total") = 0, 0, ViewState("Total"))
        dgReceiptDetail.ShowFooter = True
        Select Case CInt((e.Item.ItemType))
            Case CInt(ListItemType.Item), CInt(ListItemType.AlternatingItem)
                Dim lbltotal = CType(e.Item.FindControl("lblTotal_Value"), Label)
                'Dim rst As Result = _objDataDetail.GetTaxValuesData(lblPropertyID.Text)

                '     Dim list As DropDownList = CType(e.Item.FindControl("ddlgsttax"), DropDownList)

                'list.DataTextField = "Tax_Name"
                'list.DataValueField = "Tax_Mapping_ID"
                'list.DataSource = rst.ResultSet.Tables(0)
                'list.DataBind()
                'If lbltotal.Text > 0 Then
                'ViewState("Total") += Convert.ToDouble(lbltotal.Text)
                'End If
            Case CInt(ListItemType.Footer)
                e.Item.Cells(20).Text = "Total"
                e.Item.Cells(21).Text = String.Format("{0:##,##0.##}", ViewState("Total"))
        End Select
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
    'Private Sub GeneratePDF(ByVal Transaction_ID As String)
    '    Try
    '        Dim rst As Result
    '        Dim ReceiptBO As Receipt_Detail = New Receipt_Detail()
    '        rst = ReceiptBO.GetReport(Transaction_ID)
    '        If rst.IsSuccessful Then
    '            If rst.ResultSet.Tables(0).Rows.Count > 0 Then


    '                Dim bytes As [Byte]()
    '                Using ms = New MemoryStream()
    '                    Using doc = New Document()
    '                        Using writer = PdfWriter.GetInstance(doc, ms)
    '                            doc.Open()
    '                            Dim BuyerLogo As String = ConfigurationManager.AppSettings("ReceiptLogoImage")
    '                            Dim img As String = BuyerLogo ' "Images/premier.png"
    '                            Dim url2 As String = Request.Url.GetLeftPart(UriPartial.Authority) + VirtualPathUtility.ToAbsolute("~/" + img)

    '                            Dim example_html = "<div style=""width:auto;height:auto;"">" +
    '                                                    "<table style='width:100%;'>" +
    '                                                        "<tr>" +
    '                                                        "<td style='width:40%;'><img height='80'  src='" + url2 + "' /></td><td style='padding-left:0px;'><u><b>RECEIPT</b></u></td>" +
    '                                                        "</tr>" +
    '                                                    "</table>" +
    '                                                    "<div style='padding-top:20px;'>" +
    '                                                    "<table style='border: 1px solid #000000;width: 100%;font-size: 9pt;'>" +
    '                                                        "<tr>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                        "</tr>" +
    '                                                        "<tr>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                        "</tr>" +
    '                                                        "<tr>" +
    '                                                            "<td style='text-align:right; font-size: 9pt;font-family: Arial;font-weight: 300;' >Receipt ID:</td>" +
    '                                                            "<td style='text-align:left; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + rst.ResultSet.Tables(0).Rows(0)("Transaction_ID").ToString() + "</td>" +
    '                                                            "<td style='text-align:right; font-size: 9pt;font-family: Arial;font-weight: 300;'>Receipt Date:</td>" +
    '                                                            "<td style='text-align:left; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + Convert.ToDateTime(rst.ResultSet.Tables(0).Rows(0)("Receipt_Date").ToString()).ToString("dd/MM/yyyy") + "</td>" +
    '                                                        "</tr>" +
    '                                                        "<tr>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                        "</tr>" +
    '                                                        "<tr>" +
    '                                                            "<td style='text-align:right; font-size: 9pt;font-family: Arial;font-weight: 300;'>Supplier Name:</td>" +
    '                                                            "<td style='text-align:left; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + rst.ResultSet.Tables(0).Rows(0)("Origin_Name").ToString() + "</td>" +
    '                                                        "</tr>" +
    '                                                        "<tr>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                        "</tr>" +
    '                                                        "<tr>" +
    '                                                            "<td style='text-align:right; font-size: 9pt;font-family: Arial;font-weight: 300;'>Order For:</td>" +
    '                                                            "<td style='text-align:left; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + rst.ResultSet.Tables(0).Rows(0)("OrderForName").ToString() + "</td>" +
    '                                                            "<td style='text-align:right; font-size: 9pt;font-family: Arial;font-weight: 300;' >CRC:</td>" +
    '                                                            "<td style='text-align:left; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + rst.ResultSet.Tables(0).Rows(0)("CRC_Code").ToString() + "</td>" +
    '                                                        "</tr>" +
    '                                                        "<tr>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                        "</tr>" +
    '                                                        "<tr>" +
    '                                                            "<td style='text-align:right; font-size: 9pt;font-family: Arial;font-weight: 300;'>Delivery Address:</td>" +
    '                                                            "<td style='text-align:left; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + rst.ResultSet.Tables(0).Rows(0)("DeliveryAddress").ToString() + "</td>" +
    '                                                        "</tr>" +
    '                                                        "<tr>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                        "</tr>" +
    '                                                        "<tr>" +
    '                                                            "<td style='text-align:right; font-size: 9pt;font-family: Arial;font-weight: 300;'>Order for Detail:</td>" +
    '                                                            "<td style='text-align:left; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + rst.ResultSet.Tables(0).Rows(0)("OrderForDetail").ToString() + "</td>" +
    '                                                        "</tr>" +
    '                                                        "<tr>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                        "</tr>" +
    '                                                        "<tr>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                        "</tr>" +
    '                                                    "</table>" +
    '                                                    "</div>" +
    '                                                    "<div style='padding-top:10px;'>" +
    '                                                    "<table cellspacing='0' style='border:1px solid black;width:40%;font-size:9pt;'>" +
    '                                                        "<tr>" +
    '                                                            "<td  style='text-align:center;border-bottom:1px solid black;'>PO ID</td>" +
    '                                                        "</tr>" +
    '                                                        "<tr>" +
    '                                                            "<td  style='text-align:center;'>" + rst.ResultSet.Tables(1).Rows(0)("PO_ID") + "</td>" +
    '                                                        "</tr>" +
    '                                                    "</table>" +
    '                                                    "</div>" +
    '                                                    "<div style='padding-top:10px;'>" +
    '                                                    "<table cellspacing='0' style='border:1px solid #000000;width:100%;'>" +
    '                                                        "<tr>" +
    '                                                           "<td rowspan='2' style='width: 70px;border-bottom: 1px solid #000000;border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'>S.No.</td>" +
    '                                                           "<td colspan='3'  style='border-bottom: 1px solid #000000;border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'>Item</td>" +
    '                                                           "<td colspan='3'  style='border-bottom: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'>Quantity</td>" +
    '                                                        "</tr>" +
    '                                                        "<tr>" +
    '                                                            "<td style='width:20%; border-bottom: 1px solid #000000;border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> Name </td>" +
    '                                                            "<td style='width:20%;border-bottom: 1px solid #000000;border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> Description </td>" +
    '                                                            "<td style='width:18%;border-bottom: 1px solid #000000;border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> Serial No. </td>" +
    '                                                            "<td style='border-bottom: 1px solid #000000;border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> Ordered </td>" +
    '                                                            "<td style='border-bottom: 1px solid #000000;border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> Received </td>" +
    '                                                            "<td style='border-bottom: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> Balance </td>" +
    '                                                        "</tr>"
    '                            For value As Integer = 1 To rst.ResultSet.Tables(2).Rows.Count
    '                                Dim SerialNoExists As Boolean = IIf(Not String.IsNullOrEmpty(rst.ResultSet.Tables(2).Rows(value - 1)("Serial_No").ToString()), True, False)
    '                                example_html += "<tr>" +
    '                                                        "<td style='border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> " + rst.ResultSet.Tables(2).Rows(value - 1)("SNo").ToString() + "</td>" +
    '                                                        "<td style='border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'>" + rst.ResultSet.Tables(2).Rows(value - 1)("Item Name").ToString() + "  </td>" +
    '                                                        "<td style='border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> " + rst.ResultSet.Tables(2).Rows(value - 1)("Item Description").ToString() + " </td>" +
    '                                                        "<td style='border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> " + rst.ResultSet.Tables(2).Rows(value - 1)("Serial_No").ToString() + " </td>" +
    '                                                        "<td style='border-right: 1px solid #000000;text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> " + Math.Round(Convert.ToDecimal(IIf(SerialNoExists = True, 1, rst.ResultSet.Tables(2).Rows(value - 1)("Ordered_Quantity").ToString()))).ToString("###,###.##") + " </td>" +
    '                                                        "<td style='border-right: 1px solid #000000;text-align:center;font-size: 9pt;font-family: Arial;font-weight: 300;'> " + Math.Round(Convert.ToDecimal(IIf(SerialNoExists = True, 1, rst.ResultSet.Tables(2).Rows(value - 1)("Rec_Quantity").ToString()))).ToString("###,###.##") + "  </td>" +
    '                                                        "<td style='text-align:center; font-size: 9pt;font-family: Arial;font-weight: 300;'> " + Math.Round(Convert.ToDecimal(rst.ResultSet.Tables(2).Rows(value - 1)("POBalanceQty").ToString())).ToString("###,##0.##") + " </td>" +
    '                                                    "</tr>"
    '                            Next

    '                            example_html += "</table>" +
    '                                            "</div>" +
    '                                            "<div style='padding-top:10px;'>" +
    '                                                "<table cellspacing='0' style='border:1px solid black;width:40%;font-size:9pt;'>" +
    '                                                    "<tr>" +
    '                                                            "<td style='text-align:center;border-bottom:1px solid black;border-right:1px solid black;'>Branch Name</td>" +
    '                                                            "<td style='text-align:center;border-bottom:1px solid black;'>Branch Code</td>" +
    '                                                    "</tr>" +
    '                                                    "<tr>" +
    '                                                            "<td style='text-align:center;border-right:1px solid black;'>" + rst.ResultSet.Tables(3).Rows(0)("Branch_Name").ToString() + "</td>" +
    '                                                            "<td style='text-align:center;'>" + rst.ResultSet.Tables(3).Rows(0)("Branch_Code").ToString() + "</td>" +
    '                                                    "</tr>" +
    '                                            "</table>" +
    '                                            "</div>" +
    '                                            "<div style='padding-top:20px;'>" +
    '                                                "<table style='width:100%;font-size:9pt;text-align:center;border-spacing: 10px;'>" +
    '                                                    "<tr>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                            "<td>&nbsp;&nbsp;</td><td>&nbsp;&nbsp;</td>" +
    '                                                    "</tr>" +
    '                                                    "<tr>" +
    '                                                            "<td style='width: 208px; border-bottom: 1px solid #000000;'>" + rst.ResultSet.Tables(0).Rows(0)("Origin_Name").ToString() + "</td>" +
    '                                                            "<td style='width: 208px; border-bottom: 1px solid #000000;'>" + rst.ResultSet.Tables(0).Rows(0)("Make_Name").ToString() + "</td>" +
    '                                                    "</tr>" +
    '                                                     "<tr>" +
    '                                                            "<td style='text-align:center; font-size: 9pt;font-family: Arial;font-weight: bold;'>Delivered By</td>" +
    '                                                            "<td style='text-align:center; font-size: 9pt;font-family: Arial;font-weight: bold;'>Received By</td>" +
    '                                                    "</tr>" +
    '                                            "</table>" +
    '                                        "<br />" +
    '                                        "<br />" +
    '                                        "<br />" +
    '                                        "<br />" +
    '                                        "<br />" +
    '                                        "<br />" +
    '                                        "<br />" +
    '                                        "<br />" +
    '                                        "<p style='font-size:9pt;' >Disclaimer: Received goods in working condition.</p>" +
    '                                        "<p style='font-size:9pt;' >This is a system generated document and does not require any signature.</p>" +
    '                                        "</div>" +
    '                                                "</div>"

    '                            Using srHtml = New StringReader(example_html)
    '                                iTextSharp.tool.xml.XMLWorkerHelper.GetInstance().ParseXHtml(writer, doc, srHtml)
    '                            End Using
    '                            doc.Close()
    '                        End Using
    '                    End Using
    '                    bytes = ms.ToArray()
    '                End Using
    '                Dim SaveLocation As String = Server.MapPath("~/Inventory/ReceiptPDF")
    '                Dim fileName As String = rst.ResultSet.Tables(0).Rows(0)("Transaction_ID").ToString() + ".pdf"
    '                Dim testFile = Path.Combine(SaveLocation, fileName)
    '                System.IO.File.WriteAllBytes(testFile, bytes)

    '            End If
    '        End If
    '    Catch ex As Exception
    '        lblerror.Text = ex.Message.ToString()
    '    End Try
    'End Sub
    Protected Sub txtOriginID_TextChanged(sender As Object, e As EventArgs)

        If Not String.IsNullOrEmpty(hdnOriginID.Value) Then

            If ddlDocumentID.SelectedItem.Text = "Store Return" Then

                lblStore.Visible = True
                ddlWarehouseID.Visible = True
                store.Visible = True
                Purchasing.Visible = False
                StoreReturn.Visible = True
                lblMeasurementType.Visible = True
                ddlWarehouseID.SelectedValue = "-1"
                lblIssueNoteID.Visible = True
                txtIssueNote.Visible = True
                txtIssueNote.Text = String.Empty
                spnIssueNoteID.Visible = True
                tdlblDeliveryChallan.Visible = False
                tdtxtDeliveryChallan.Visible = False
                tdlblIssueNoteID.Visible = True
                tdtxtIssueNote.Visible = True
                ddlWarehouseID.Enabled = False
                'btnLoadStoreReturnItems.Visible = True

                Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = Nothing
                Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
                dgReceiptDetail.DataSource = dt
                dgReceiptDetail.DataBind()

                HttpContext.Current.Session("StoreReturn") = String.Empty

                Dim _dsIssueNoteList As DataSet = _objDataDetail.GetIssueNoteList(hdnOriginID.Value, lblPropertyID.Text, GetMDYDate(txtReceivingDate.Text))
                HttpContext.Current.Session("IssueNoteData") = _dsIssueNoteList.Tables(0)

            Else

                Dim _ds As DataSet = _objDataDetail.GetFillPOSourceGrid(hdnOriginID.Value, lblPropertyID.Text, User.Identity.Name, hdnItemSearch.Value)
                HttpContext.Current.Session("Items") = _ds.Tables(1)
                Purchasing.Visible = True
                StoreReturn.Visible = False
                lblMeasurementType.Visible = False
                tdlblDeliveryChallan.Visible = True
                tdtxtDeliveryChallan.Visible = True
                tdlblIssueNoteID.Visible = False
                tdtxtIssueNote.Visible = False
                ddlWarehouseID.Enabled = True
                txtOriginID.Enabled = False
                'btnLoadStoreReturnItems.Visible = False
                LoadReceiptSourceDetail(_ds.Tables(0))

            End If

        End If

    End Sub
    Protected Sub btnCalculateTotalPrice_Click(sender As Object, e As EventArgs)
        'Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = CreateReceiptDetail()
        Page.Validate("Save")
        If Page.IsValid = True Then

            ViewState("Total") = 0
            Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")

            If Not dt.Columns.Contains("TotalPer") Then
                dt.Columns.Add("TotalPer", GetType(Decimal))
            End If

            If Not dt.Columns.Contains("TotalTaxValue") Then
                dt.Columns.Add("TotalTaxValue", GetType(Decimal))
            End If

            Me.lblerror.Text = String.Empty
            Dim count As Integer = 0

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
                Dim lblBalance_Quantity = DirectCast(DataGridItem.FindControl("lblBalance_Quantity"), Label)
                Dim tlblUnit_price = DirectCast(DataGridItem.FindControl("lblUnit_price"), TextBox)
                Dim txtRejectedQty = DirectCast(DataGridItem.FindControl("txtRejected_Qty"), TextBox)
                Dim txtRemarks = DirectCast(DataGridItem.FindControl("txtRemarks"), TextBox)
                Dim ddlgst = DirectCast(DataGridItem.FindControl("ddlgsttax"), DropDownList)
                Dim txtTotalAmount = DirectCast(DataGridItem.FindControl("txtTotalAmount"), TextBox)
                Dim txtTaxValue = DirectCast(DataGridItem.FindControl("txtTaxValue"), TextBox)

                If CDbl(txtRec_Qty.Text.Trim) + CDbl(Tolerance_Qty.Text.Trim) <= 0 Then
                    count += 1
                    'lblErrorReceiptDetail.Text = "Received quantity must be greater than zero."
                    'Exit Sub
                End If

                Dim Total_Qty As Decimal = (Convert.ToDecimal(Tolerance_Qty.Text) + Convert.ToDecimal(txtRec_Qty.Text))
                Dim TotalValue As Decimal = Convert.ToDecimal((Convert.ToDecimal(Total_Qty) * Convert.ToDecimal(tlblUnit_price.Text)))
                dt.Rows(DataGridItem.ItemIndex)("Total_Value") = TotalValue

                Dim Totalcalc As Decimal
                Dim TotalTaxcalc As Decimal
                If (ddlgst.SelectedValue = "0.00") Then
                    Totalcalc = (Convert.ToDecimal(TotalValue) * 0 / 100)
                    txtTotalAmount.Text = Totalcalc

                Else
                    Totalcalc = ((Convert.ToDecimal(TotalValue) * Convert.ToDecimal(ddlgst.SelectedItem.Text)) / 100)
                    txtTotalAmount.Text = Totalcalc

                End If

                TotalTaxcalc = ((Convert.ToDecimal(TotalValue) + Convert.ToDecimal(txtTotalAmount.Text)))
                txtTaxValue.Text = TotalTaxcalc
                ViewState("Total") += TotalTaxcalc

                If (txtSerialNo.Text.Trim <> "" And lblIsSerialized.Text = "Yes") Then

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
                        dt.Rows(DataGridItem.ItemIndex)("Manufacturing_Date") = Manufactured_Date.ToString("dd/MM/yyyy")
                    End If
                    If (txtExpiryDate.Text <> "") Then
                        Dim ExpiryDate = GetMDYDate(txtExpiryDate.Text)
                        dt.Rows(DataGridItem.ItemIndex)("Expiry_Date") = ExpiryDate.ToString("dd/MM/yyyy")
                    End If

                    dt.Rows(DataGridItem.ItemIndex)("Serial_No") = txtSerialNo.Text.Trim()
                    dt.Rows(DataGridItem.ItemIndex)("iReceived_Qty") = txtRec_Qty.Text.Trim()
                    dt.Rows(DataGridItem.ItemIndex)("Unit_Price") = tlblUnit_price.Text.Trim()
                    dt.Rows(DataGridItem.ItemIndex)("Tolerance_Qty") = Tolerance_Qty.Text
                    'Dim Total_Qty As Decimal = (Convert.ToDecimal(txtRec_Qty.Text))
                    If (ddlgst.SelectedValue <> 0) Then
                        dt.Rows(DataGridItem.ItemIndex)("GstTax") = ddlgst.SelectedItem.Text '' Convert.ToDouble(ddlgst.SelectedItem.Text)
                    End If

                    dt.Rows(DataGridItem.ItemIndex)("TotalPer") = Totalcalc
                    dt.Rows(DataGridItem.ItemIndex)("TotalTaxValue") = TotalTaxcalc
                    dt.Rows(DataGridItem.ItemIndex)("Total_Value") = Convert.ToDecimal((Convert.ToDecimal(Total_Qty) * Convert.ToDecimal(tlblUnit_price.Text)))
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

                    Dim Received_Rejected As Double = (CDbl(txtRec_Qty.Text) + CDbl(txtRejectedQty.Text))
                    If Received_Rejected > lblBalance_Quantity.Text Then
                        lblErrorReceiptDetail.Text = "Received Quantity + Rejected Quantity must be less than or equal to Balance Quantity."
                        Return
                    Else
                        lblErrorReceiptDetail.Text = String.Empty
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

                ElseIf (txtRec_Qty.Text.Trim <> "" And txtSerialNo.Text.Trim = Nothing And lblIsSerialized.Text = "No" And txtRec_Qty.Text.Trim <> "0.00") Then

                    Dim POBalanceQty As Double
                    Dim Tot, TotReceiptQty As Double

                    Dim _objDetail As New Receipt_Detail()

                    txtSerialNo.Enabled = False
                    txtRec_Qty.Enabled = True
                    Tolerance_Qty.Enabled = True

                    Dim ItemID = Item_ID
                    If (ManufactoredDate.Text <> "") Then
                        Dim Manufactured_Date = GetMDYDate(ManufactoredDate.Text)
                        dt.Rows(DataGridItem.ItemIndex)("Manufacturing_Date") = Manufactured_Date.ToString("dd/MM/yyyy")
                    End If
                    If (txtExpiryDate.Text <> "") Then
                        Dim ExpiryDate = GetMDYDate(txtExpiryDate.Text)
                        dt.Rows(DataGridItem.ItemIndex)("Expiry_Date") = ExpiryDate.ToString("dd/MM/yyyy")
                    End If

                    'If CDbl(txtRec_Qty.Text) > lblBalance_Quantity.Text Then
                    '    lblErrorReceiptDetail.Text = "Received Quantity must not be greater than Balance Quantity."
                    '    Return
                    'Else
                    '    lblErrorReceiptDetail.Text = String.Empty
                    'End If

                    Dim Received_Rejected As Double = (CDbl(txtRec_Qty.Text) + CDbl(txtRejectedQty.Text))
                    If Received_Rejected > lblBalance_Quantity.Text Then
                        lblErrorReceiptDetail.Text = "Received Quantity + Rejected Quantity must be less than or equal to Balance Quantity."
                        Return
                    Else
                        lblErrorReceiptDetail.Text = String.Empty
                    End If

                    Dim ToleranceQuantity As Double

                    If Convert.ToDecimal(Tolerance_Qty.Text) <> 0 Then
                        Dim result = _objDataDetail.GetComConfigValue("ToleranceQuantity")
                        ToleranceQuantity = (Convert.ToDecimal(tlblOrderedQuantity.Text) * Convert.ToDecimal(result.Identity) / 100).ToString
                    End If

                    If Convert.ToDecimal(Tolerance_Qty.Text) > Convert.ToDecimal(ToleranceQuantity) Then
                        lblErrorReceiptDetail.Text = "Tolerance Quantity must not be greater than 3% of Order Quantity."
                        lblErrorReceiptDetail.Visible = True
                        Return
                    End If

                    'Dim Received_Rejected As Double = (CDbl(txtRec_Qty.Text) + CDbl(txtRejectedQty.Text))

                    'If CDbl(lblBalance_Quantity.Text) < Received_Rejected Then
                    '    lblCalculateGrid.Text = "Received Quantity + Rejected Quantity must be less than or equal to Balance Quantity."
                    '    lblCalculateGrid.Visible = True
                    '    Return
                    'End If

                    dt.Rows(DataGridItem.ItemIndex)("Serial_No") = txtSerialNo.Text.Trim()
                    dt.Rows(DataGridItem.ItemIndex)("iReceived_Qty") = txtRec_Qty.Text.Trim()
                    dt.Rows(DataGridItem.ItemIndex)("Unit_Price") = tlblUnit_price.Text.Trim()
                    dt.Rows(DataGridItem.ItemIndex)("Tolerance_Qty") = Tolerance_Qty.Text
                    dt.Rows(DataGridItem.ItemIndex)("Rejected_Qty") = txtRejectedQty.Text
                    dt.Rows(DataGridItem.ItemIndex)("Remarks") = txtRemarks.Text
                    If (ddlgst.SelectedValue <> 0) Then
                        dt.Rows(DataGridItem.ItemIndex)("GstTax") = ddlgst.SelectedItem.Text
                    Else
                        dt.Rows(DataGridItem.ItemIndex)("GstTax") = ddlgst.SelectedValue
                    End If

                    dt.Rows(DataGridItem.ItemIndex)("TotalPer") = Totalcalc
                    dt.Rows(DataGridItem.ItemIndex)("TotalTaxValue") = TotalTaxcalc

                    dt.Rows(DataGridItem.ItemIndex)("POBalanceQty") = Convert.ToDecimal(lblBalance_Quantity.Text)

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

                ElseIf (txtSerialNo.Text.Trim = Nothing And lblIsSerialized.Text = "No" And txtRec_Qty.Text.Trim = "0.00") Then

                    dt.Rows(DataGridItem.ItemIndex)("iReceived_Qty") = txtRec_Qty.Text.Trim()

                    dt.AcceptChanges()

                    'ElseIf (txtSerialNo.Text.Trim = "" And lblIsSerialized.Text = "Yes") Then
                    '    Dim iwn As Integer = DataGridItem.ItemIndex
                    '    dt.Rows.Remove(iwn)

                End If
            Next
            Me.lblerror.Text = ""
            Me.lblErrorReceiptDetail.Text = ""
            Me.dgReceiptDetail.DataSource = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
            Me.dgReceiptDetail.DataBind()

            Dim dtItemDetail As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
            dtItemDetail.Columns.Remove("TotalPer")
            dtItemDetail.Columns.Remove("TotalTaxValue")
            Dim _ds As Result = _objDataDetail.CheckPurchasedirectItem(dtItemDetail)
            If (Not IsNothing(_ds)) Then

                If (_ds.ResultSet.Tables(0).Rows.Count() > 0) Then
                    txtDepartment.Enabled = True

                Else

                    txtDepartment.Enabled = False
                End If
            End If

            Me.fillReceiptFinancialSummary()
            If count = dgReceiptDetail.Items.Count Then
                For Each DataGridItem As DataGridItem In dgReceiptDetail.Items
                    'Dim txtRec_Qty As TextBox = DirectCast(DataGridItem.FindControl("txtReceived_Qty"), TextBox)
                    Dim txtSerialNo = DirectCast(DataGridItem.FindControl("txtSerialNo"), TextBox)
                    txtSerialNo.Enabled = False
                Next
                lblErrorReceiptDetail.Text = "Received quantity must be greater than zero."
                dt = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
                Exit Sub
            Else
                Me.btnSave.Enabled = True
            End If

            For Each DataGridItem As DataGridItem In dgReceiptDetail.Items

                Dim txtRec_Qty As TextBox = DirectCast(DataGridItem.FindControl("txtReceived_Qty"), TextBox)
                Dim txtSerialNo = DirectCast(DataGridItem.FindControl("txtSerialNo"), TextBox)
                Dim lblIsSerialized = DirectCast(DataGridItem.FindControl("lblIsSerialized"), Label)
                Dim Tolerance_Qty = DirectCast(DataGridItem.FindControl("txttoleranceqty"), TextBox)
                Dim lblItem_ID As Label = DirectCast(DataGridItem.FindControl("lblItem_ID"), Label)
                Dim lblItem_Name As Label = DirectCast(DataGridItem.FindControl("lblItem_Name"), Label)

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
        End If
    End Sub
    Public Function CreateReceiptDetail() As DataTable
        Dim dt As New DataTable
        dt.Columns.Add("UniqueID")
        dt.Columns.Add("SNo")
        dt.Columns.Add("Item_ID")
        dt.Columns.Add("Item_Name")
        dt.Columns.Add("Stock_Item")
        dt.Columns.Add("Description")
        dt.Columns.Add("Serial_No")
        dt.Columns.Add("Ordered_Quantity")
        dt.Columns.Add("Unit_price")
        dt.Columns.Add("iReceived_Qty")
        dt.Columns.Add("Tolerance_Qty")
        dt.Columns.Add("Measurement_Type")
        dt.Columns.Add("Total_Value", GetType(Decimal))
        dt.Columns.Add("POBalanceQty")
        dt.Columns.Add("Manufacturing_Date", GetType(Date))
        dt.Columns.Add("Expiry_Date", GetType(Date))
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

        ElseIf ddlDocumentID.SelectedItem.Text = "Store Return" And ddlDocumentID.SelectedValue = "4" Then

            StoreReturnEnableDisable()

            Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = Nothing
            dgReceiptDetail.DataSource = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
            dgReceiptDetail.DataBind()


        ElseIf ddlDocumentID.SelectedValue = "1" Then

            PurchaseEnableDisbale()

            Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = Nothing
            dgReceiptDetail.DataSource = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
            dgReceiptDetail.DataBind()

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
            btnSave.Enabled = True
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
                        path += IIf(companyid = 1, "PSL/ReceiptAttachment", "HHL/ReceiptAttachment")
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
                                fileName = String.Concat(companyid, "-", lblPropertyID.Text, "-", ViewState("ReceiptAttachmentDetailID") + 1 & "-" & fileName)


                                'fileName = String.Concat(companyid, "-", ViewState("ReceiptAttachmentDetailID") + 1 + "-" + lblPropertyID.Text + "-" + fileName)
                            End If

                            If Not Directory.Exists(path) Then
                                Directory.CreateDirectory(path)
                            End If

                            Dim SaveLocation As String = path & "\" & fileName
                            fuAttachment.PostedFile.SaveAs(SaveLocation)

                            ViewState("str") = ViewState("str") & "," & fileName
                            dr("Attachment") = fileName
                            dt.Rows.Add(dr)
                            dt.AcceptChanges()
                            ViewState("ReceiptAttachmentDetailID") = ViewState("ReceiptAttachmentDetailID") + 1
                            Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = dt
                            Me.gvAttachmentDetail.DataSource = dt
                            Me.gvAttachmentDetail.DataBind()
                            Me.btnSave.Enabled = False
                        End If
                    Else
                        Me.lblerror.Text = "File size must be equals or less than 15MB"
                        Exit Sub
                    End If
                Else
                    Response.Write("<Script Language=JavaScript>alert('Please select a file to upload!')</Script>")
                    'Exit Sub
                End If
            End If
            Dim DtItemDetail As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")

            If Not DtItemDetail.Columns.Contains("TotalPer") Then
                DtItemDetail.Columns.Add("TotalPer", GetType(Decimal))
            End If

            If Not DtItemDetail.Columns.Contains("TotalTaxValue") Then
                DtItemDetail.Columns.Add("TotalTaxValue", GetType(Decimal))
            End If

            Me.dgReceiptDetail.DataSource = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")

            Me.dgReceiptDetail.DataBind()
        End If

    End Sub

    'Protected Sub gvAttachmentDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvAttachmentDetail.RowCommand

    '    Dim rst As Result
    '    Dim fileName As String

    '    If e.CommandName.Equals("Add") Then
    '        btnSave.Enabled = True
    '        Dim ddlAMRAttachmentType As DropDownList = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("ddlAMRAttachmentTypeAdd"), DropDownList)
    '        Dim rfvAMRAttachmentType As RequiredFieldValidator = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("rfvAMRAttachmentTypeAdd"), RequiredFieldValidator)
    '        rfvAMRAttachmentType.Enabled = True

    '        Dim fuAttachment As FileUpload = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("fuAttachmentAdd"), FileUpload)
    '        Dim rfvAttachment As RequiredFieldValidator = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("rfvAttachmentAdd"), RequiredFieldValidator)
    '        rfvAttachment.Enabled = True

    '        Dim txtAttachmentRefNo As TextBox = DirectCast(Me.gvAttachmentDetail.FooterRow.FindControl("txtAttachmentRefNoAdd"), TextBox)
    '        Dim companyid As String = UserProfileInfo.GetProfile.CompanyID.ToString

    '        If Page.IsValid = True Then
    '            lblerror.Text = String.Empty
    '            If fuAttachment.HasFile Then

    '                Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "AttachmentDetailTable")

    '                If Me.gvAttachmentDetail.Rows(0).Visible = False Then
    '                    dt.Rows.Clear()
    '                End If

    '                Dim dr As DataRow = dt.NewRow()

    '                dr("Receipt_Attachment_Detail_ID") = ViewState("ReceiptAttachmentDetailID") + 1
    '                dr("AMR_Attachment_Type_ID") = ddlAMRAttachmentType.SelectedValue
    '                dr("AMR_Attachment_Type_Name") = ddlAMRAttachmentType.SelectedItem.Text
    '                dr("Attachment_Ref_No") = txtAttachmentRefNo.Text.Trim

    '                If fuAttachment.HasFile Then

    '                    fileName = ddlAMRAttachmentType.SelectedItem.Text & System.IO.Path.GetExtension(fuAttachment.PostedFile.FileName)

    '                    If Request.QueryString("OperationMode") = "Edit" Then
    '                        fileName = String.Concat(txtTransactionID.Text.Trim + "-" + companyid, "-", ViewState("ReceiptAttachmentDetailID") + 1 & "-" & fileName)
    '                    Else
    '                        fileName = String.Concat(companyid, "-", ViewState("ReceiptAttachmentDetailID") + 1 & "-" & fileName)
    '                    End If

    '                    Dim SaveLocation As String = Server.MapPath("~/Inventory/ReceiptAttachment") & "\" & fileName
    '                    fuAttachment.PostedFile.SaveAs(SaveLocation)

    '                    ViewState("str") = ViewState("str") & "," & fileName
    '                    dr("Attachment") = fileName

    '                End If
    '                dt.Rows.Add(dr)
    '                dt.AcceptChanges()

    '                ViewState("ReceiptAttachmentDetailID") = ViewState("ReceiptAttachmentDetailID") + 1
    '                Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = dt

    '                Me.gvAttachmentDetail.DataSource = dt
    '                Me.gvAttachmentDetail.DataBind()

    '                Me.btnSave.Enabled = False

    '        Else
    '            Response.Write("<Script Language=JavaScript>alert('Please select a file to upload!')</Script>")
    '            'Exit Sub
    '        End If
    '        End If
    '        Dim DtItemDetail As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")

    '        If Not DtItemDetail.Columns.Contains("TotalPer") Then
    '            DtItemDetail.Columns.Add("TotalPer", GetType(Decimal))
    '        End If

    '        If Not DtItemDetail.Columns.Contains("TotalTaxValue") Then
    '            DtItemDetail.Columns.Add("TotalTaxValue", GetType(Decimal))
    '        End If

    '        Me.dgReceiptDetail.DataSource = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")

    '        Me.dgReceiptDetail.DataBind()
    '    End If

    'End Sub
    Protected Sub gvAttachmentDetail_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvAttachmentDetail.RowDeleting

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "AttachmentDetailTable")

        Dim SaveLocation As String = Server.MapPath("~/Inventory/ReceiptAttachment/") + dt.Rows(e.RowIndex)("Attachment").ToString
        System.IO.File.Delete(SaveLocation)
        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()

        Session(txtTransactionID.Text.Trim + "AttachmentDetailTable") = dt
        LoadDCAttachmentDetail(dt)

        Me.dgReceiptDetail.DataSource = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
        Me.dgReceiptDetail.DataBind()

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
    Protected Sub ddlWarehouseID_SelectedIndexChanged(sender As Object, e As EventArgs)
        Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = Nothing
        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
        dgReceiptDetail.DataSource = dt
        dgReceiptDetail.DataBind()

        'If ddlDocumentID.SelectedItem.Text = "Store Return" Then
        '    btnAddItem_StoreReturn.Visible = True
        '    btnSearchItem.Visible = False
        '    Dim _recDate() As String
        '    _recDate = txtReceivingDate.Text.Split("/")
        '    _recDate(0) = _recDate(2) & "-" & _recDate(1) & "-" & _recDate(0)

        '    Dim _ds As DataSet = _objDataDetail.GetFillStoreReturnItems(ddlWarehouseID.SelectedValue, _recDate(0), hdnOriginID.Value, AppUtility.GetEmployeeID())
        '    HttpContext.Current.Session("StoreReturn") = _ds.Tables(0)
        'Else
        btnAddItem_StoreReturn.Visible = False
        btnSearchItem.Visible = True
        'End If

    End Sub
    Protected Sub btnSearchItem_Click(sender As Object, e As EventArgs)
        Page.Validate("Save")
        If Page.IsValid = True Then
            If Not String.IsNullOrEmpty(hdnOriginID.Value) Then
                If String.IsNullOrEmpty(txtItemSearch.Text) Then
                    hdnItemSearch.Value = String.Empty
                End If

                Dim _ds As DataSet = _objDataDetail.GetFillPOSourceGrid(hdnOriginID.Value, lblPropertyID.Text, User.Identity.Name, hdnItemSearch.Value)
                LoadReceiptSourceDetail(_ds.Tables(0))
            End If
        End If
    End Sub
    'Protected Sub hlAttachmentView_Click(sender As Object, e As EventArgs)
    '    Dim lnk = CType(sender, LinkButton)
    '    Dim filename = lnk.CommandArgument.ToString()
    '    Response.ContentType = "application\octet-stream"
    '    Dim file As System.IO.FileInfo = New System.IO.FileInfo(filename)
    '    Response.AddHeader("Content-Disposition", "attachment; filename=" & file.Name)
    '    Response.ContentType = "application/octet-stream"
    '    Response.WriteFile(file.FullName)
    '    Response.End()
    '    Response.Flush()
    'End Sub
    Protected Sub txtSearchArticle_TextChanged(sender As Object, e As EventArgs)

        If Not String.IsNullOrEmpty(txtSearchArticle.Text) Then

            Dim _recDate() As String
            _recDate = txtReceivingDate.Text.Split("/")
            _recDate(0) = _recDate(2) & "-" & _recDate(1) & "-" & _recDate(0)

            Dim _ds As DataSet = _objDataDetail.GetFillStoreReturnItemsByItemID(ddlWarehouseID.SelectedValue, _recDate(0), hdnOriginID.Value, AppUtility.GetEmployeeID(), hdnStoreReturnItem.Value, txtIssueNote.Text.Trim())
            If (_ds.Tables(0).Rows.Count() > 0) Then
                lblnQty.Text = String.Format("{0:N2}", Double.Parse(_ds.Tables(0).Rows(0)("Issue_Quantity")))
                lblUoM.Text = _ds.Tables(0).Rows(0)("Measurement_Type").ToString().Trim()
                lbl_txtUnitPrice.Text = String.Format("{0:N2}", Double.Parse(_ds.Tables(0).Rows(0)("AVG_Unit_Price").ToString().Trim()))
                lblPendingQty.Text = String.Format("{0:N2}", Double.Parse(_ds.Tables(0).Rows(0)("PreviousReceiptQty")))
                hdnSerialized.Value = _ds.Tables(0).Rows(0)("Serialized")
                hdnStockItem.Value = _ds.Tables(0).Rows(0)("Stock_Item")
                txtTransfertqty.Text = "0.00"
            Else
                lblnQty.Text = "0.00"
                lblUoM.Text = String.Empty
                lbl_txtUnitPrice.Text = "0.00"
                hdnSerialized.Value = String.Empty
                lblPendingQty.Text = String.Empty
                hdnStockItem.Value = String.Empty
                txtTransfertqty.Text = "0.00"
            End If

        Else
            lblnQty.Text = "0.00"
            lblUoM.Text = String.Empty
            lbl_txtUnitPrice.Text = "0.00"
            hdnSerialized.Value = String.Empty
            lblPendingQty.Text = String.Empty
            hdnStockItem.Value = String.Empty
            txtTransfertqty.Text = "0.00"
        End If

    End Sub
    Protected Sub hlAttachmentView_Click(sender As Object, e As EventArgs)
        Dim lnk = CType(sender, LinkButton)
        Dim filename = lnk.CommandArgument.ToString()
        Response.ContentType = "application\octet-stream"
        Dim file As System.IO.FileInfo = New System.IO.FileInfo(filename)
        Response.AddHeader("Content-Disposition", "attachment; filename=" & file.Name)
        Response.ContentType = "application/octet-stream"
        Response.WriteFile(file.FullName)
        Response.End()
        Response.Flush()
    End Sub
    Protected Sub btnAddItem_StoreReturn_Click(sender As Object, e As EventArgs)

        Dim _recDate() As String
        Dim StockQty As Decimal = lblnQty.Text
        Dim UnitPrice As Decimal = lbl_txtUnitPrice.Text
        Dim count As Integer = dgReceiptDetail.Items.Count

        _recDate = txtReceivingDate.Text.Split("/")
        _recDate(0) = _recDate(2) & "-" & _recDate(1) & "-" & _recDate(0)

        If CDate(_recDate(0)) > Now Then
            Me.lblerror.Text = "Return Date must be less than or equal to current date."
            Exit Sub
        Else
            Me.lblerror.Text = ""
        End If

        Dim _dtTemp As Result = getFinancialDate(CDate(_recDate(0)))

        If Not (CDate(_recDate(0)) >= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("Start_Date")) And CDate(_recDate(0)) <= CDate(_dtTemp.ResultSet.Tables(0).Rows(0)("End_Date"))) Then
            Me.lblerror.Visible = True
            Me.lblerror.Text = "Return Date must be within the financial year period."
            Exit Sub
        Else
            Me.lblerror.Text = ""
        End If

        'If ViewState("RecFound") = "0" Then

        _recDate(0) = _recDate(0) + " " + String.Format("{0:HH:mm:ss}", DateTime.Now())

        Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
        Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")

        hdnReceiptDate.Value = String.Format("{0:dd/MM/yyyy}", CDate(_recDate(0)))

        'End If

        Dim IssueNoteDate As Result = _objDataDetail.CHECKISSUENOTEDATE(txtIssueNote.Text.Trim())

        Dim IssueDate As Date = String.Format("{0:dd/MM/yyyy}", CDate(IssueNoteDate.ResultSet.Tables(0).Rows(0)("Issue_Date")))
        'Dim ReceiptDate As Date = String.Format("{0:dd/MM/yyyy}", CDate(hdnReceiptDate.Value))

        If CDate(IssueDate) > GetMDYDate(hdnReceiptDate.Value) And CDate(IssueDate) <> GetMDYDate(hdnReceiptDate.Value) Then
            lblerror.Text = "Return date can not be lesser then selected issue note date (" + IssueNoteDate.ResultSet.Tables(0).Rows(0)("Issue_Date") + ")."
            Return
        Else
            lblerror.Text = String.Empty
        End If

        If txtReceiptTime.Text <> String.Empty Then
            hdnReceiptTime.Value = String.Format("{0:HH:mm tt}", txtReceiptTime.Text.Trim)
        Else
            hdnReceiptTime.Value = String.Format("{0:HH:mm:ss}", CDate(_recDate(0)))
        End If

        Dim rst As Result = _objDataDetail.MONTHCHECKBYUSERDETAIL(GetMDYDate(Me.hdnReceiptDate.Value) + " " + Me.hdnReceiptTime.Value, lblPropertyID.Text)

        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
            Me.lblerror.Text = "Please note month of the Return Date has been closed, please enter valid Receipt Date."
            Return
        ElseIf rst.ResultSet.Tables(1).Rows.Count > 0 And Convert.ToInt32(rst.ResultSet.Tables(1).Rows(0)("StatusCheck")) <> 1 Then

            Me.lblerror.Text = "Please note previous month of the Return Date is not yet closed, Please close previous month prior to making new month's Receipts."
            Return

        End If

        If (txtTransfertqty.Text > (StockQty)) Then
            lblerror.Text = "Return Quantity cannot exceed Issued quantity."
            Return
            Exit Sub
        End If

        If (txtTransfertqty.Text = "0.00" Or txtTransfertqty.Text = String.Empty) Then
            lblerror.Text = "Return Quantity must be greater then zero."
            Return
            Exit Sub
        End If

        If (UnitPrice) = 0.0 Or (UnitPrice) < 0 Then
            lblerror.Text = "Unit Price is zero or less then zero."
            Return
            Exit Sub
        End If

        Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")

        Dim ItemDetails As DataTable
        ItemDetails = New DataTable("ItemDetails")

        Me.lblerror.Text = String.Empty

        If Not String.IsNullOrWhiteSpace(txtSearchArticle.Text) Then

            Dim Total_Qty As Decimal = (Convert.ToDecimal(txtTransfertqty.Text))
            Dim TotalValue As Decimal = Convert.ToDecimal((Convert.ToDecimal(Total_Qty) * Convert.ToDecimal(lbl_txtUnitPrice.Text)))

            For Each DataGridItem As DataGridItem In dgReceiptDetail.Items

                Dim lblItem_ID As Label = DirectCast(DataGridItem.FindControl("lblItem_ID"), Label)

                If lblItem_ID.Text <> String.Empty Then
                    If ViewState("ITEMID").ToString().Contains(hdnStoreReturnItem.Value) Then
                        lblerror.Text = "Item already exists."
                        Return
                    End If
                End If

            Next

            If Not String.IsNullOrWhiteSpace(hdnStoreReturnItem.Value) Then

                ViewState("ITEMID") += String.Concat(",", hdnStoreReturnItem.Value)

                Dim dr As DataRow = ItemDetails.NewRow()

                dgReceiptDetail.Enabled = False

                If Not ItemDetails.Columns.Contains("UniqueID") Then
                    ItemDetails.Columns.Add("UniqueID", GetType(String))
                    dr("UniqueID") = count + 1
                Else
                    dr("UniqueID") = count + 1
                End If

                If Not ItemDetails.Columns.Contains("SNo") Then
                    ItemDetails.Columns.Add("SNo", GetType(String))
                    dr("SNo") = count + 1
                Else
                    dr("SNo") = count + 1
                End If

                If Not ItemDetails.Columns.Contains("Is_Serialized") Then
                    ItemDetails.Columns.Add("Is_Serialized", GetType(String))
                    dr("Is_Serialized") = hdnSerialized.Value
                Else
                    dr("Is_Serialized") = hdnSerialized.Value
                End If

                If Not ItemDetails.Columns.Contains("Item_ID") Then
                    ItemDetails.Columns.Add("Item_ID", GetType(String))
                    dr("Item_ID") = hdnStoreReturnItem.Value
                Else
                    dr("Item_ID") = hdnStoreReturnItem.Value
                End If

                If Not ItemDetails.Columns.Contains("Ordered_Quantity") Then
                    ItemDetails.Columns.Add("Ordered_Quantity", GetType(String))
                    dr("Ordered_Quantity") = 0.0
                Else
                    dr("Ordered_Quantity") = 0.0
                End If

                If Not ItemDetails.Columns.Contains("Item_Name") Then
                    ItemDetails.Columns.Add("Item_Name", GetType(String))
                    dr("Item_Name") = txtSearchArticle.Text
                Else
                    dr("Item_Name") = txtSearchArticle.Text
                End If

                If Not ItemDetails.Columns.Contains("Stock_Item") Then
                    ItemDetails.Columns.Add("Stock_Item", GetType(String))
                    dr("Stock_Item") = hdnStockItem.Value
                Else
                    dr("Stock_Item") = hdnStockItem.Value
                End If

                If Not ItemDetails.Columns.Contains("Description") Then
                    ItemDetails.Columns.Add("Description", GetType(String))
                    dr("Description") = String.Empty
                Else
                    dr("Description") = String.Empty
                End If

                If Not ItemDetails.Columns.Contains("Unit_Price") Then
                    ItemDetails.Columns.Add("Unit_Price", GetType(String))
                    dr("Unit_Price") = lbl_txtUnitPrice.Text.Trim()
                Else
                    dr("Unit_Price") = lbl_txtUnitPrice.Text.Trim()
                End If

                If Not ItemDetails.Columns.Contains("Total_Value") Then
                    ItemDetails.Columns.Add("Total_Value", GetType(String))
                    dr("Total_Value") = (Total_Qty * lbl_txtUnitPrice.Text.Trim())
                Else
                    dr("Total_Value") = (Total_Qty * lbl_txtUnitPrice.Text.Trim())
                End If

                If Not ItemDetails.Columns.Contains("POBalanceQty") Then
                    ItemDetails.Columns.Add("POBalanceQty", GetType(String))
                    dr("POBalanceQty") = "0.00"
                Else
                    dr("POBalanceQty") = "0.00"
                End If

                If Not ItemDetails.Columns.Contains("iReceived_Qty") Then
                    ItemDetails.Columns.Add("iReceived_Qty", GetType(String))
                    dr("iReceived_Qty") = Total_Qty
                Else
                    dr("iReceived_Qty") = Total_Qty
                End If

                If Not ItemDetails.Columns.Contains("Serial_No") Then
                    ItemDetails.Columns.Add("Serial_No", GetType(String))
                    dr("Serial_No") = String.Empty
                Else
                    dr("Serial_No") = String.Empty
                End If

                If Not ItemDetails.Columns.Contains("Tolerance_Qty") Then
                    ItemDetails.Columns.Add("Tolerance_Qty", GetType(String))
                    dr("Tolerance_Qty") = 0.0
                Else
                    dr("Tolerance_Qty") = 0.0
                End If

                If Not ItemDetails.Columns.Contains("Rejected_Qty") Then
                    ItemDetails.Columns.Add("Rejected_Qty", GetType(String))
                    dr("Rejected_Qty") = 0.0
                Else
                    dr("Rejected_Qty") = 0.0
                End If

                If Not ItemDetails.Columns.Contains("GstTax") Then
                    ItemDetails.Columns.Add("GstTax", GetType(String))
                    dr("GstTax") = "0.00"
                Else
                    dr("GstTax") = "0.00"
                End If

                If Not ItemDetails.Columns.Contains("Remarks") Then
                    ItemDetails.Columns.Add("Remarks", GetType(String))
                    dr("Remarks") = String.Empty
                Else
                    dr("Remarks") = String.Empty
                End If

                If Not ItemDetails.Columns.Contains("TotalPer") Then
                    ItemDetails.Columns.Add("TotalPer", GetType(String))
                    dr("TotalPer") = 0.0
                Else
                    dr("TotalPer") = 0.0
                End If

                If Not ItemDetails.Columns.Contains("TotalTaxValue") Then
                    ItemDetails.Columns.Add("TotalTaxValue", GetType(String))
                    dr("TotalTaxValue") = 0.0
                Else
                    dr("TotalTaxValue") = 0.0
                End If

                If Not ItemDetails.Columns.Contains("Measurement_Type") Then
                    ItemDetails.Columns.Add("Measurement_Type", GetType(String))
                    dr("Measurement_Type") = lblUoM.Text.Trim()
                Else
                    dr("Measurement_Type") = lblUoM.Text.Trim()
                End If

                If Not ItemDetails.Columns.Contains("Manufacturing_Date") Then
                    ItemDetails.Columns.Add("Manufacturing_Date", GetType(String))
                    dr("Manufacturing_Date") = String.Empty
                Else
                    dr("Manufacturing_Date") = String.Empty
                End If

                If Not ItemDetails.Columns.Contains("Expiry_Date") Then
                    ItemDetails.Columns.Add("Expiry_Date", GetType(String))
                    dr("Expiry_Date") = String.Empty
                Else
                    dr("Expiry_Date") = String.Empty
                End If

                If Not ItemDetails.Columns.Contains("Warranty_Period") Then
                    ItemDetails.Columns.Add("Warranty_Period", GetType(String))
                    dr("Warranty_Period") = "0"
                Else
                    dr("Warranty_Period") = "0"
                End If

                If Not ItemDetails.Columns.Contains("Category_Name") Then
                    ItemDetails.Columns.Add("Category_Name", GetType(String))
                    dr("Category_Name") = String.Empty
                Else
                    dr("Category_Name") = String.Empty
                End If

                If Not ItemDetails.Columns.Contains("iPO_Item_Detail_ID") Then
                    ItemDetails.Columns.Add("iPO_Item_Detail_ID", GetType(String))
                    dr("iPO_Item_Detail_ID") = String.Empty
                Else
                    dr("iPO_Item_Detail_ID") = String.Empty
                End If

                If Not ItemDetails.Columns.Contains("i_PO_Transaction_ID") Then
                    ItemDetails.Columns.Add("i_PO_Transaction_ID", GetType(String))
                    dr("i_PO_Transaction_ID") = String.Empty
                Else
                    dr("i_PO_Transaction_ID") = String.Empty
                End If

                ItemDetails.Rows.Add(dr)
                ItemDetails.AcceptChanges()

                Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable") = ItemDetails
                dgReceiptDetail.DataSource = Session(txtTransactionID.Text.Trim + "ReceiptSourceDetailTable")
                dgReceiptDetail.DataBind()

                hdnStoreReturnItem.Value = String.Empty
                txtSearchArticle.Text = String.Empty
                hdnStockItem.Value = String.Empty
                hdnSerialized.Value = String.Empty
                lbl_txtUnitPrice.Text = String.Empty
                lblUoM.Text = String.Empty
                lblnQty.Text = String.Empty
                txtTransfertqty.Text = String.Empty
                ddlWarehouseID.Enabled = False
                ddlDocumentID.Enabled = False
                txtReceivingDate.Enabled = False
                imgReceivingDate.Visible = False
                txtOriginID.Enabled = False
                btnSave.Enabled = True
                ViewState("RecFound") = "1"

            End If

        End If

    End Sub
    Protected Sub txtIssueNote_TextChanged(sender As Object, e As EventArgs)

        If txtIssueNote.Text.Trim() <> String.Empty Then

            btnAddItem_StoreReturn.Visible = True
            btnSearchItem.Visible = False
            Dim _recDate() As String
            _recDate = txtReceivingDate.Text.Split("/")
            _recDate(0) = _recDate(2) & "-" & _recDate(1) & "-" & _recDate(0)

            Dim _ds As DataSet = _objDataDetail.GetFillStoreReturnItems(_recDate(0), hdnOriginID.Value, AppUtility.GetEmployeeID(), txtIssueNote.Text.Trim())
            HttpContext.Current.Session("StoreReturn") = _ds.Tables(0)

            ddlWarehouseID.SelectedValue = Convert.ToInt32(_ds.Tables(1).Rows(0)("Warehouse_ID"))

            txtReceivingDate.Enabled = False
            ddlDocumentID.Enabled = False
            txtOriginID.Enabled = False
            txtIssueNote.Enabled = False
        Else
            rfvtxtIssueNote.Enabled = True
        End If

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
        Me.lblAddItem.Visible = False
        Me.txtItemSearch.Visible = False
        Me.btnSearchItem.Visible = False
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

        Dim _ds As Result = _objDataDetail.CheckIssueNoteCheckBoxDirectItem(txtTransactionID.Text)
        If (Not IsNothing(_ds)) Then

            If (_ds.ResultSet.Tables(0).Rows.Count() > 0) Then

                If ddlDocumentID.SelectedValue = "4" Or ddlDocumentID.SelectedItem.Text = "Store Return" Then
                    'lblIssueNoteGeneration.Visible = True
                    chkIssueNoteGeneration.Visible = False
                    chkIssueNoteGeneration.Checked = False
                    chkIssueNoteGeneration.Enabled = False
                ElseIf ddlDocumentID.SelectedValue = "1" Or ddlDocumentID.SelectedItem.Text = "Purchase" Then
                    'lblIssueNoteGeneration.Visible = True
                    chkIssueNoteGeneration.Visible = True
                    chkIssueNoteGeneration.Checked = True
                    chkIssueNoteGeneration.Enabled = True
                End If

            End If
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
        Me.lblAddItem.Visible = False
        Me.txtItemSearch.Visible = False
        Me.btnSearchItem.Visible = False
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
        Me.lblAddItem.Visible = False
        Me.txtItemSearch.Visible = False
        Me.btnSearchItem.Visible = False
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
                    If dvr.DataView.Table.Columns.Contains("Department") Then
                        suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("ID").ToString() & " | " + dvr("Name").ToString(), dvr("Name").ToString() + " | " + dvr("Department").ToString()))
                    Else
                        suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("ID").ToString() & " | " + dvr("Name").ToString(), dvr("Name").ToString()))
                    End If

                    indx += 1
                End If
            Next
        End If

        Return suggestions.ToArray()
    End Function

    <WebMethod()> _
     <Script.Services.ScriptMethod()> _
    Public Shared Function GetIssueNoteList( _
  ByVal prefixText As String, _
  ByVal count As Integer) As String()
        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As List(Of String) = New List(Of String)()
        If Not IsNothing(CType(HttpContext.Current.Session("IssueNoteData"), DataTable)) Then

            dt = CType(HttpContext.Current.Session("IssueNoteData"), DataTable)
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
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("ID").ToString(), dvr("Name").ToString()))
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

    <System.Web.Script.Services.ScriptMethod>
<System.Web.Services.WebMethod>
    Public Shared Function GetStoreReturnItemName(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable
        dt = Nothing

        Dim dv As DataView
        dv = Nothing
        Dim suggestions As List(Of String) = New List(Of String)

        dt = CType(HttpContext.Current.Session("StoreReturn"), DataTable)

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
    Public Shared Function GetDepartmentList(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As List(Of String) = New List(Of String)()
        dt = CType(HttpContext.Current.Session("Department"), DataTable)
        If (dt IsNot Nothing) Then
            dv = dt.Copy().DefaultView
            dv.RowFilter = "Department_Name Like  '%" & prefixText & "%' "
            dv.Sort = "Department_Name Asc"
            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv
                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Department_Id").ToString() & " | " + dvr("Department_Name").ToString(), dvr("Department_Name").ToString()))
                    indx += 1
                End If
            Next
        End If

        Return suggestions.ToArray()
    End Function

#End Region

End Class
