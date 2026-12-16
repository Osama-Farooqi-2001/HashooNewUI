Imports System.Data.SqlClient
'Imports System.Web.Mail
'Imports System.Net.Mail.MailMessage
Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL
Imports System.Web.Services

Partial Class WebInventory_InspectionReport
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Private _objDataDetail As Inspection_Detail
    Private _myDs As DataSet
    Private _myCnn As SqlConnection
    Private _myTrans As SqlTransaction
    Dim InspectionFormID As Integer = 192
#End Region

#Region " Procedure "

    Private Sub setDefaults()    ' will run when user prepare new form
        txtPreparedBy.Text = Session("UserName")
        txtPreparedBy.ToolTip = Session("UserName")
        txtInspectionDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
    End Sub

    Private Sub setInputEnabled(ByVal _value As Boolean)
        Me.gvInspectionDetail.Columns(0).Visible = _value
        'disable PO/MPR edit
        Dim lv As ListView
        lv = CType(Me.tabPOMPRItems.FindControl("lvTemplate"), ListView)
        lv.Enabled = _value

        'If _value = False Then
        '    txtPORef.ReadOnly = True
        '    Me.txtMPRRef.ReadOnly = True
        'End If

        Me.txtTransactionID.ReadOnly = True
        txtRejectionReason.ReadOnly = Not _value
        txtInspectionDate.Enabled = _value
        Me.imgInspectionDate.Visible = _value
        txtPreparedBy.ReadOnly = True
        txtPreparedDate.ReadOnly = True
        txtCheckedBy.ReadOnly = True
        txtCheckedDate.ReadOnly = True
        txtApproveBy.ReadOnly = True
        txtApproveDate.ReadOnly = True
        chkCheckedByApproved.Enabled = False
        chkApproveByApproved.Enabled = False
        lblerror.Text = ""
        Me.txtMPRRef.ReadOnly = Not _value
        Me.txtPORef.ReadOnly = Not _value
        revInspectionDate.Enabled = False
        rfvInspectionDate.Enabled = False
        revPreparedDate.Enabled = False
        rfvPreparedDate.Enabled = False
        rfvSendTo.Enabled = False
        rfvTransactionID.Enabled = False
        Me.rfvPORef.Enabled = False
        Me.rfvMPRRef.Enabled = False
        rfvPreparedBy.Enabled = False
        rfvSendTo.Enabled = False
    End Sub

    Private Sub fillDDL()
        Dim _ds As DataSet = _objDataDetail.GetStartupData()
        fillddlSendTo(_ds.Tables(0))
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

    Private Sub FillInspectionDetail()
        Dim _myTable As DataTable = CType(_objDataDetail.GetDetailData(Me.txtTransactionID.Text.Trim), DataSet).Tables(0)
        Me.gvInspectionDetail.Visible = True

        If _myTable.Rows.Count > 0 Then
            btnAddItem.Visible = False
        Else
            btnAddItem.Visible = True
        End If
        gvInspectionDetail.DataSource = _myTable
        If _myTable.Rows.Count > 0 Then
            Me.txtPORef.ReadOnly = True
            Me.txtMPRRef.ReadOnly = True
        Else
            Me.txtPORef.ReadOnly = False
            Me.txtMPRRef.ReadOnly = False
        End If
        gvInspectionDetail.DataBind()
    End Sub

    Private Sub FillPO()
        Dim rst As Result = _objDataDetail.InspectionTemplateByPO(Me.txtPORef.Text)
        If rst.IsSuccessful = False Then
            Me.lblerror.Text = rst.Message
            Exit Sub
        Else
            Me.lblerror.Text = ""
            Me.lvTemplate.DataSource = rst.ResultSet.Tables(0)
            Me.lvTemplate.DataBind()
        End If
    End Sub

    Private Sub FillMPR()
        Dim rst As Result = _objDataDetail.InspectionTemplateByMPR(Me.txtMPRRef.Text.Trim)
        If rst.IsSuccessful = False Then
            Me.lblerror.Text = rst.Message
            Exit Sub
        Else
            Me.lblerror.Text = ""
            Me.lvTemplate.DataSource = rst.ResultSet.Tables(0)
            Me.lvTemplate.DataBind()
        End If
    End Sub

    Private Sub txtClear()
        txtTransactionID.ReadOnly = True
        txtTransactionID.Text = ""
        Me.txtPORef.Text = ""
        Me.txtMPRRef.Text = ""
        ddlSendTo.SelectedIndex = 0
        txtSendingReason.Text = ""
        lblerror.Text = ""
        'rfvPORef.Enabled = False
        'rfvMPRRef.Enabled = False

        setDefaults()
        Me.gvInspectionDetail.DataSource = Nothing
        gvInspectionDetail.DataBind()
    End Sub

    Private Sub fillData()
        Dim _myTable As DataTable
        rfvTransactionID.Enabled = True
        rfvPORef.Enabled = False
        rfvMPRRef.Enabled = False

        _myTable = CType(_objDataDetail.GetMasterData(Me.txtTransactionID.Text.Trim), DataSet).Tables(0)

        If _myTable.Rows.Count > 0 Then
            txtPORef.Text = IIf(_myTable.Rows(0).IsNull("PO_Transaction_ID"), "", _myTable.Rows(0)("PO_Transaction_ID"))
            Me.txtMPRRef.Text = IIf(_myTable.Rows(0).IsNull("MPR_Transaction_ID"), "", _myTable.Rows(0)("MPR_Transaction_ID"))

            txtInspectionDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Inspection_Date"))
            hdnInspectionDate.Value = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Inspection_Date"))

            If Not IsDBNull(_myTable.Rows(0)("Make_ID")) Then
                If _myTable.Rows(0)("Make_ID") <> "" Then
                    txtPreparedBy.Text = IIf(_myTable.Rows(0).IsNull("Make_Name"), _myTable.Rows(0)("Make_ID"), _myTable.Rows(0)("Make_Name"))
                    txtPreparedBy.ToolTip = _myTable.Rows(0)("Make_ID").ToString.ToLower()
                    txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Make_Date"))
                End If
            End If
            If Not IsDBNull(_myTable.Rows(0)("Checked_By")) Then
                If _myTable.Rows(0)("Checked_By") <> "" Then
                    txtCheckedBy.Text = IIf(_myTable.Rows(0).IsNull("Checked_Name"), _myTable.Rows(0)("Checked_By"), _myTable.Rows(0)("Checked_Name"))
                    txtCheckedBy.ToolTip = _myTable.Rows(0)("Checked_By").ToString.ToLower()
                    txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Checked_Date"))
                    chkCheckedByApproved.Checked = True
                End If
            End If
            If Not IsDBNull(_myTable.Rows(0)("Approved_By")) Then
                If _myTable.Rows(0)("Approved_By") <> "" Then
                    txtApproveBy.Text = IIf(_myTable.Rows(0).IsNull("Approved_Name"), _myTable.Rows(0)("Approved_By"), _myTable.Rows(0)("Approved_Name"))
                    txtApproveBy.ToolTip = _myTable.Rows(0)("Approved_By").ToString.ToLower()
                    txtApproveDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Approved_Date"))
                    chkApproveByApproved.Checked = True
                End If
            End If

            txtIGPNo.Text = IIf(_myTable.Rows(0).IsNull("IGP_No"), "", _myTable.Rows(0)("IGP_No"))
            txtDCNo.Text = IIf(_myTable.Rows(0).IsNull("DC_No"), "", _myTable.Rows(0)("DC_No"))
            txtVehicleNo.Text = IIf(_myTable.Rows(0).IsNull("Vehicle_No"), "", _myTable.Rows(0)("Vehicle_No"))

            txtSendingReason.Text = IIf(_myTable.Rows(0).IsNull("Sending_Reason"), "", _myTable.Rows(0)("Sending_Reason"))
            Me.txtRejectionReason.Text = IIf(_myTable.Rows(0).IsNull("Reason_For_Rejection"), "", _myTable.Rows(0)("Reason_For_Rejection"))
            ViewState("SentTo") = IIf(_myTable.Rows(0).IsNull("Sent_To"), "", _myTable.Rows(0)("Sent_To"))

            ViewState("RecFound") = "1"
            'REPLACE ABOVE BY MUSHTAQ TO ACCOMODATE MPR
            If Not String.IsNullOrEmpty(Me.txtPORef.Text) And Me.txtPORef.Text <> "0" And (String.IsNullOrEmpty(Me.txtMPRRef.Text) Or Me.txtMPRRef.Text = "0") Then
                Me.FillPO()
            ElseIf Not String.IsNullOrEmpty(Me.txtMPRRef.Text) And Me.txtMPRRef.Text <> "0" And (String.IsNullOrEmpty(Me.txtPORef.Text) Or Me.txtPORef.Text = "0") Then
                Me.FillMPR()
            ElseIf (String.IsNullOrEmpty(Me.txtPORef.Text) Or Me.txtPORef.Text.Trim = "0") And (String.IsNullOrEmpty(Me.txtMPRRef.Text) Or Me.txtMPRRef.Text.Trim = "0") Then
                Me.tabPOMPRItems.Enabled = False
            End If

            FillInspectionDetail()
            If Me.txtPORef.Text.Trim.Length > 0 And Me.txtPORef.Text.Trim <> "0" Then
                Dim Supplier_ID As String = Nothing
                If _objDataDetail.ValidatePO(Me.txtPORef.Text.Trim, Supplier_ID) Then
                    'Fill Supplier
                    supplierrow.Visible = True
                    fillOrigin("S", Supplier_ID)
                End If
            End If
            If Me.txtMPRRef.Text.Trim.Length > 0 And Me.txtMPRRef.Text.Trim <> "0" And (Me.txtPORef.Text = "0" Or Me.txtPORef.Text.Trim = String.Empty) Then
                If _objDataDetail.ValidateMPR(Me.txtMPRRef.Text.Trim) Then
                    supplierrow.Visible = False
                End If
            End If
        Else
            Alert.Show("The record does not exist!")
        End If
        'End If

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
        If _cls Is Nothing Then
            _cls = New clsSetup
        End If
        _objDataDetail = New Inspection_Detail
        'Dim i As Integer
        Dim _myTable As DataTable = Nothing
        'Me.btnBack.Attributes.Add("onClick", "NavigatePage()")

        Try
            ViewState("QueryString") = Convert.ToString(Request.QueryString("TransactionId"))

            If Not Page.IsPostBack Then
                Session("UserName") = User.Identity.Name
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
                    Me.TabInspection.Visible = False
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
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), InspectionFormID, "CanPrepare") Then
                        setDefaults()
                        fillDDL()
                        setInputEnabled(True)
                        Me.ddlSendTo.SelectedValue = User.Identity.Name
                    End If
                Else
                    txtTransactionID.Text = ViewState("QueryString")
                    ddlSendTo.Enabled = True
                    btnSave.Visible = True
                    'btnReset.Visible = False
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), InspectionFormID) Then
                        Dim rows() As DataRow
                        rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + InspectionFormID.ToString())
                        fillDDL()
                        Me.ddlSendTo.SelectedValue = User.Identity.Name
                        fillData()

                        If ViewState("SentTo") <> User.Identity.Name Then
                            setInputEnabled(False)
                            Exit Sub
                        End If

                        If (UtilityMethods.IsRightAllowed(rows(0), "CanPrepare") And txtPreparedBy.ToolTip = Session("UserName")) Or UtilityMethods.IsRightAllowed(rows(0), "CanEdit") Then
                            If Me.txtApproveBy.Text.Trim = "" Then   '' 1=Prepared By
                                setInputEnabled(True)
                            End If
                        End If
                        If UtilityMethods.IsRightAllowed(rows(0), "CanCheck") Then          '' 2=Checked By
                            If Me.txtApproveBy.Text.Trim = "" Then
                                If txtCheckedBy.Text = "" Then
                                    txtCheckedBy.Text = Session("UserName")
                                    txtCheckedBy.ToolTip = Session("UserName")
                                    txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                                    setInputEnabled(True)
                                    chkCheckedByApproved.Enabled = True
                                End If
                            End If
                        End If

                        If UtilityMethods.IsRightAllowed(rows(0), "CanApprove1") Then '' 2=Approved By (Approve2By)
                            If txtApproveBy.Text = "" Then
                                txtApproveBy.Text = Session("UserName")
                                txtApproveBy.ToolTip = Session("UserName")
                                txtApproveDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                                setInputEnabled(True)
                                chkApproveByApproved.Enabled = True
                            End If
                        End If
                        If Me.gvInspectionDetail.Rows.Count > 0 Then
                            Me.txtMPRRef.ReadOnly = True
                            Me.txtPORef.ReadOnly = True
                        Else
                            Me.txtMPRRef.ReadOnly = False
                            Me.txtPORef.ReadOnly = False
                        End If
                    End If

                    End If
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Protected Sub lbtnPORef_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbtnPORef.Click
        'ViewState("click") = ViewState("click") + 1
        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString(), "window.open('../../Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&POTransactionID=" & Me.txtPORef.Text.Trim & "')", True)
    End Sub

    Protected Sub lbtnMPRRef_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbtnMPRRef.Click
        'ViewState("click") = ViewState("click") + 1
        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString(), "window.open('../../Procurement/Transaction/MaterialProcurementRequest.aspx?OperationMode=Edit&MPRTransactionID=" & Me.txtMPRRef.Text.Trim & "')", True)
    End Sub

    Private Sub btnAddItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddItem.Click
        Dim _ReturnValue(), _recDate(), _RetVal, _ActivityType, _SendingReasons As String, SourceRef As String = ""
        Dim _myTable As DataTable
        Try
            rfvTransactionID.Enabled = False
            rfvInspectionDate.Enabled = True
            revInspectionDate.Enabled = True
            rfvPreparedBy.Enabled = True
            rfvPreparedDate.Enabled = True
            revPreparedDate.Enabled = True
            rfvSendTo.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then
                _recDate = txtInspectionDate.Text.Split("/")
                _recDate(0) = _recDate(2) & "-" & _recDate(1) & "-" & _recDate(0)

                If Me.txtPORef.Text = "0" And Me.txtMPRRef.Text = "0" Then
                    Me.lblerror.Text = "PO ID/MPR ID is required!"
                    Exit Sub
                End If

                If (String.IsNullOrEmpty(Me.txtPORef.Text) Or Me.txtPORef.Text = "0") And _
                   (String.IsNullOrEmpty(Me.txtMPRRef.Text) Or Me.txtMPRRef.Text = "0") Then
                    Me.lblerror.Text = "PO ID/MPR ID is required!"
                    Exit Sub
                End If

                If Not String.IsNullOrEmpty(Me.txtPORef.Text) And Me.txtPORef.Text <> "0" Then
                    SourceRef = txtPORef.Text.Trim.ToUpper
                ElseIf Not String.IsNullOrEmpty(Me.txtMPRRef.Text) And Me.txtMPRRef.Text <> "0" Then
                    SourceRef = txtMPRRef.Text.Trim.ToUpper
                End If

                If Me.txtPORef.Text.Trim.Length > 0 And Me.txtPORef.Text.Trim <> "0" Then
                    Dim Supplier_ID As String = Nothing
                    If _objDataDetail.ValidatePO(SourceRef, Supplier_ID) Then
                        Me.lblerror.Text = ""
                    Else
                        Me.lblerror.Text = "Invalid PO ID or No items in the PO!"
                        Exit Sub
                    End If
                ElseIf Not String.IsNullOrEmpty(Me.txtMPRRef.Text) And Me.txtMPRRef.Text <> "0" And (String.IsNullOrEmpty(Me.txtPORef.Text) Or Me.txtPORef.Text = "0") Then

                    If _objDataDetail.ValidateMPR(Me.txtMPRRef.Text.Trim.ToUpper) Then
                        Me.lblerror.Text = ""
                    Else
                        Me.lblerror.Text = "Invalid MPR ID or No items in the MPR!"
                        Exit Sub
                    End If
                End If

                If ViewState("RecFound") = "0" Then
                    Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
                    Me.txtSendingReason.Text = Me.txtSendingReason.Text.Replace("'", "''")

                    _myTable = _cls.QueryTable("Select (Max(Right(Year(Start_Date), 2))+ Right(Year(Max(End_Date)), 2)) Year From SETUP_FINANCIAL_YEAR_MASTER")
                    Dim strYear As String = _myTable.Rows(0)(0)

                    _myTable = _cls.QueryTable("Select SUBSTRING(CONVERT(VARCHAR,100001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,8,5)) END)),2,5) Transaction_ID From inspection_master where SUBSTRING(Transaction_ID, 4, 4) = '" & strYear & "'")

                    If _myTable.Rows.Count > 0 Then
                        txtTransactionID.Text = "IRF" & strYear & _myTable.Rows(0)("Transaction_ID")
                    End If

                    _SendingReasons = Me.txtSendingReason.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)

                    _RetVal = _cls.Insert("Insert Into inspection_master (Transaction_ID,Inspection_Date,MPR_Transaction_ID,PO_Transaction_ID,Reason_For_Rejection,Make_ID, Make_Date,Sent_To,Sent_By,Sending_Reason,Is_Active,IGP_No,DC_No,Vehicle_No) Values ('" & txtTransactionID.Text.Trim.ToUpper & "', '" & _recDate(0) & "', '" & Me.txtMPRRef.Text.Trim.ToUpper & "', '" & Me.txtPORef.Text.Trim & "', '" & Me.txtRejectionReason.Text.Trim.Replace("'", "''") & "','" & User.Identity.Name & "', getdate(), '" & ddlSendTo.SelectedValue & "','" & User.Identity.Name & "','" & _SendingReasons & "',1,'" & txtDCNo.Text & "','" & txtIGPNo.Text & "','" & txtVehicleNo.Text & "')")
                    hdnInspectionDate.Value = String.Format("{0:dd/MM/yyyy}", CDate(_recDate(0)))
                    _ReturnValue = _RetVal.Split(";")

                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                        Exit Sub
                    Else
                        _ActivityType = "Insert"
                        'saving User Activity Log
                        _RetVal = _cls.Insert("Insert Into inventory_Setup_user_Activity_Detail (User_ID,Form_ID,Activity_Type,Activity_Date,Transaction_ID) values ('" & User.Identity.Name & "', '" & InspectionFormID & "','" & _ActivityType & "', getdate(), '" & txtTransactionID.Text.Trim.ToUpper & "')")
                        _ReturnValue = _RetVal.Split(";")

                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                        Else
                            lblerror.Text = ""
                        End If
                        ViewState("RecFound") = "1"
                    End If
                End If


                Me.FillInspectionDetail()
                'Populate Receipt Template base on PO OR MPR
                Me.tabInspecionDetail.Visible = True
                Me.tabInspecionDetail.Enabled = True
                If Not String.IsNullOrEmpty(Me.txtPORef.Text) And Me.txtPORef.Text <> "0" And (String.IsNullOrEmpty(Me.txtMPRRef.Text) Or Me.txtMPRRef.Text = "0") Then
                    Me.tabPOMPRItems.Enabled = True
                    Me.FillPO()
                ElseIf Not String.IsNullOrEmpty(Me.txtMPRRef.Text) And Me.txtMPRRef.Text <> "0" And (String.IsNullOrEmpty(Me.txtPORef.Text) Or Me.txtPORef.Text = "0") Then
                    Me.tabPOMPRItems.Enabled = True
                    Me.FillMPR()
                ElseIf (String.IsNullOrEmpty(Me.txtPORef.Text) Or Me.txtPORef.Text.Trim = "0") And (String.IsNullOrEmpty(Me.txtMPRRef.Text) Or Me.txtMPRRef.Text.Trim = "0") Then
                    Me.tabPOMPRItems.Enabled = False
                End If
                Me.TabInspection.Visible = True
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ds As New DataSet

        Dim _insert As Boolean = False
        Dim _ReturnValue(), _recDate(), _RetVal, _ActivityType, _SendingReasons As String, SourceRef As String = ""
        Dim InspectionDate As Date = DateTime.ParseExact(Me.txtInspectionDate.Text.Trim, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
        ' Dim Original_InspectionDate As Date = DateTime.ParseExact(Me.hdnInspectionDate.Value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)

        _myCnn = New SqlConnection(UserProfileInfo.GetProfile.ConnectionString)
        Try
            rfvTransactionID.Enabled = True
            rfvInspectionDate.Enabled = True
            revInspectionDate.Enabled = True
            rfvPreparedBy.Enabled = True
            rfvPreparedDate.Enabled = True
            revPreparedDate.Enabled = True
            rfvSendTo.Enabled = True
            Page.Validate()
            If Page.IsValid = True Then

                _recDate = txtInspectionDate.Text.Split("/")
                _recDate(0) = _recDate(2) & "-" & _recDate(1) & "-" & _recDate(0)

                If ViewState("RecFound") = "1" Then
                    _myCnn.Open()
                    _myTrans = _myCnn.BeginTransaction

                    Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
                    Me.txtSendingReason.Text = Me.txtSendingReason.Text.Replace("'", "''")
                    _SendingReasons = Me.txtSendingReason.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)

                    Dim rows() As DataRow
                    rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + InspectionFormID.ToString())

                    If txtPreparedBy.ToolTip = Session("UserName") Or UtilityMethods.IsRightAllowed(rows(0), "CanEdit") Then
                        _RetVal = _cls.Insert(_myCnn, _myTrans, "update inspection_master set  PO_Transaction_ID='" & Me.txtPORef.Text.Trim & "',MPR_Transaction_ID='" & Me.txtMPRRef.Text.Trim & "',Reason_For_Rejection='" & Me.txtRejectionReason.Text.Trim & "',Inspection_Date='" & _recDate(0) & "', Edit_By='" & User.Identity.Name & "', Edit_Date= getdate(),Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "',IGP_No='" & txtIGPNo.Text & "',DC_No='" & txtDCNo.Text & "',Vehicle_No='" & txtVehicleNo.Text & "'  where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                        _insert = True
                        _ActivityType = "Edit"
                    End If

                    If chkApproveByApproved.Checked = True And txtApproveBy.ToolTip = User.Identity.Name Then
                        _RetVal = _cls.Insert(_myCnn, _myTrans, "update inspection_master set Approved_By='" & User.Identity.Name & "',Approved_Date= getdate(),Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                        _insert = True
                        _ActivityType = "ApproveBy"
                    End If

                    If chkCheckedByApproved.Checked = True And txtCheckedBy.ToolTip = Session("UserName") And Me.chkCheckedByApproved.Enabled = True Then
                        _RetVal = _cls.Insert(_myCnn, _myTrans, "update inspection_master set  PO_Transaction_ID='" & Me.txtPORef.Text.Trim & "',MPR_Transaction_ID='" & Me.txtMPRRef.Text.Trim & "',Reason_For_Rejection='" & Me.txtRejectionReason.Text.Trim & "',Inspection_Date='" & _recDate(0) & "', Edit_By='" & User.Identity.Name & "', Edit_Date= getdate(),Checked_By='" & User.Identity.Name & "',Checked_Date=getdate(),Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                        _insert = True
                        _ActivityType = "CheckedBy"
                    End If

                    If _insert = True Then
                        _ReturnValue = _RetVal.Split(";")
                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                            _myTrans.Rollback()
                            Exit Sub
                        Else
                            _myTrans.Commit()
                        End If

                    ElseIf _insert = False Then
                        'it will run if a user has viewonly rights 
                        _RetVal = _cls.Insert("update inspection_master set Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")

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
                        'saving User Activity Log
                        _RetVal = _cls.Insert("Insert Into inventory_Setup_user_Activity_Detail (User_ID,Form_ID,Activity_Type,Activity_Date,Transaction_ID) values ('" & User.Identity.Name & "', '" & InspectionFormID & "','" & _ActivityType & "', getdate(), '" & txtTransactionID.Text.Trim.ToUpper & "')")
                        _ReturnValue = _RetVal.Split(";")

                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                        Else
                            lblerror.Text = ""
                        End If
                    End If

                    '' if prepared by then blank form otherwise go back to transaction status
                    If ViewState("QueryString") = "" Then
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href='inspectionlist.aspx'", True)
                        'sendMail()
                    Else
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href ='inspectionlist.aspx'", True)
                        'sendMail()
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

    Private Sub fillOrigin(ByVal _OriginTypeID As String, ByVal _ID As String)
        Dim _dt As DataTable
        Dim _sqlWhere As String = ""
        Try
            Select Case _OriginTypeID
                Case "C"
                    If _ID.Trim.Length > 0 Then _sqlWhere = " And CustomerID='" & _ID & "'"
                    _dt = _cls.QueryTable("select CustomerID id,CustomerName Name from customerprofile Where IsActive=1 " & _sqlWhere & " order by 2")

                Case "S"
                    If _ID.Trim.Length > 0 Then _sqlWhere = " And Supplier_ID='" & _ID & "'"
                    _dt = _cls.QueryTable("select Supplier_ID id,supplier_Name name from setup_supplier_master Where IsActive=1 " & _sqlWhere & " order by 2")
            End Select
            If _dt.Rows.Count > 0 Then
                Me.lblSupplier.Text = _dt.Rows(0)(1)
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Protected Sub txtPORef_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPORef.TextChanged
        If Me.txtPORef.Text.Trim.Length > 0 And Me.txtPORef.Text.Trim <> "0" Then
            Dim Supplier_ID As String = Nothing
            If _objDataDetail.ValidatePO(Me.txtPORef.Text.Trim, Supplier_ID) Then
                'Fill Supplier
                supplierrow.Visible = True
                fillOrigin("S", Supplier_ID)
                Me.lblerror.Text = ""
            Else
                Me.lblerror.Text = "Invalid PO ID or No items in the PO!"
            End If
        Else
            Me.lblerror.Text = ""
        End If
    End Sub

    Protected Sub txtMPRNo_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMPRRef.TextChanged
        If Me.txtMPRRef.Text.Trim.Length > 0 And Me.txtMPRRef.Text.Trim <> "0" And (Me.txtPORef.Text = "0" Or Me.txtPORef.Text.Trim = String.Empty) Then

            If _objDataDetail.ValidateMPR(Me.txtMPRRef.Text.Trim) Then
                supplierrow.Visible = False
                Me.lblerror.Text = ""
            Else
                Me.lblerror.Text = "Invalid MPR ID or No items in the MPR!"
            End If
        Else
            Me.lblerror.Text = ""
        End If
    End Sub

    Protected Sub lvReceiptTemplate_ItemCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCommandEventArgs) Handles lvTemplate.ItemCommand
        Dim _RetVal, _ReturnValue() As String
        Dim ddlStatus As DropDownList
        Dim txtReceiveQuantity As TextBox
        Dim txtSerial As TextBox
        Dim price As Double = 0
        Dim lblOrderedQuantity, lblReceiveCount As Label

        Select Case e.CommandName
            Case "AddItem"
                'Read in the values of the TextBoxes
                ddlStatus = e.Item.FindControl("ddlStatus")
                txtReceiveQuantity = e.Item.FindControl("txtReceiveQuantity")
                txtSerial = e.Item.FindControl("txtSerialNo")
                lblOrderedQuantity = e.Item.FindControl("lblOrderedQuantity")
                lblReceiveCount = e.Item.FindControl("lblReceiveCount")

                If txtReceiveQuantity.Text > 0 Then
                    lblerror.Text = ""
                Else
                    lblerror.Text = "Quantity must be greater than 0!"
                    Exit Sub
                End If

                If Not String.IsNullOrEmpty(txtSerial.Text) And _
                CInt(txtReceiveQuantity.Text.Trim) > 1 Then
                    lblerror.Text = "Quantity must be 1 for each item with Serial No.!"
                    Exit Sub
                End If

                'CHECK ITEM ALREADY ADDED IN INSPECTION GRID 
                _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim.ToUpper
                _objDataDetail.ItemID = e.CommandArgument
                _objDataDetail.Quantity = CDbl(txtReceiveQuantity.Text.Trim)
                _objDataDetail.SerialNo = txtSerial.Text
                _objDataDetail.Status = ddlStatus.SelectedValue
                _RetVal = _objDataDetail.InsertRecord()

                _ReturnValue = _RetVal.Split(";")
                If _ReturnValue(0) = "0" Then
                    lblerror.Text = _ReturnValue(1)
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                    FillInspectionDetail()
                    If Not String.IsNullOrEmpty(Me.txtPORef.Text) And Me.txtPORef.Text <> "0" And (String.IsNullOrEmpty(Me.txtMPRRef.Text) Or Me.txtMPRRef.Text = "0") Then
                        FillPO()
                    ElseIf Not String.IsNullOrEmpty(Me.txtMPRRef.Text) And Me.txtMPRRef.Text <> "0" And (String.IsNullOrEmpty(Me.txtPORef.Text) Or Me.txtPORef.Text = "0") Then
                        FillMPR()
                    End If
                    Me.TabInspection.ActiveTab = Me.tabInspecionDetail
                End If

                Exit Select
        End Select
    End Sub

    Protected Sub gvInspectionDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs)
        Dim _RetVal, _ReturnValue() As String

        If e.CommandName.ToLower = "remove" Then
            _objDataDetail.ID = e.CommandArgument
            _RetVal = _objDataDetail.DeleteRecord()
            _ReturnValue = _RetVal.Split(";")

            If _ReturnValue(0) = "0" Then
                lblerror.Text = _ReturnValue(1)
                Exit Sub
            Else
                Me.lblerror.Text = ""
                FillInspectionDetail()
            End If
        End If
    End Sub

#End Region

End Class
