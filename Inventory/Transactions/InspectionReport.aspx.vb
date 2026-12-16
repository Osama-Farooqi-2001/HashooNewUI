Imports System.Data.SqlClient
Imports System.Data
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports System.Web.Services

Partial Class WebInventory_InspectionReport
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Private _objDataDetail As Inspection_Detail
    Private _myDs As DataSet
    Private _myCnn As SqlConnection
    Private _myTrans As SqlTransaction
    Dim InspectionFormID As Integer = 203
#End Region

#Region " Procedure "

    Private Sub setDefaults()    ' will run when user prepare new form
        txtPreparedBy.Text = AppUtility.GetEmployeeName 'Session("UserName")
        txtPreparedBy.ToolTip = AppUtility.GetEmployeeName 'Session("UserName")
        txtInspectionDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", DateAndTime.Now)


        txtApproveBy.Text = AppUtility.GetEmployeeName
        txtApproveBy.ToolTip = AppUtility.GetEmployeeName
        txtApproveDate.Text = String.Format("{0:dd/MM/yyyy hh:mm tt}", DateAndTime.Now)

    End Sub
    Private Sub setInputEnabled(ByVal _value As Boolean)
        Me.txtTransactionID.ReadOnly = True
        txtInspectionDate.ReadOnly = True 'Not _value
        imgInspectionDate.Visible = False ' _value
        ddlOriginTypeID.Enabled = False
        ddlOriginTypeID.Visible = False
        ddlOriginID.Enabled = False
        ddlStatus.Enabled = False
        Me.gvInspectionDetail.Columns(0).Visible = _value
        txtRejectionReason.ReadOnly = Not _value
        txtPreparedBy.ReadOnly = True
        txtPreparedDate.ReadOnly = True
        txtApproveBy.ReadOnly = True
        txtApproveDate.ReadOnly = True
        Me.chkApproveByApproved.Enabled = _value
        Me.txtPORef.ReadOnly = Not _value
        Me.txtComments.ReadOnly = Not _value
        Dim lv As ListView
        lv = CType(Me.tabPOMPRItems.FindControl("lvTemplate"), ListView)
        lv.Enabled = _value
        lblerror.Text = ""
        Me.btnSave.Enabled = _value
        Me.btnAddItem.Enabled = _value

    End Sub
    Private Sub fillPOListAndBranchCode()
        Dim _ds As DataSet = _objDataDetail.GetStartupPODetal_AndEmpBranch_Dep(User.Identity.Name)
        HttpContext.Current.Session("POList") = _ds.Tables(1)
        lblPropertyName.Text = _ds.Tables(0).Rows(0)("Branch_Name").ToString
        hdnPropertyID.Value = _ds.Tables(0).Rows(0)("Branch_ID").ToString
        lblDeptName.Text = _ds.Tables(0).Rows(0)("Department_Name").ToString
        hdnDeptID.Value = _ds.Tables(0).Rows(0)("Department_ID").ToString
    End Sub
    Private Sub fillDDL()

        Dim _ds As DataSet = _objDataDetail.GetStartupData()
        Me.ddlStatus.DataSource = _ds.Tables(0)
        Me.ddlStatus.DataValueField = "Status_ID"
        Me.ddlStatus.DataTextField = "Status_Name"
        Me.ddlStatus.DataBind()
        'HttpContext.Current.Session("POList") = _ds.Tables(1)

        'lblPropertyName.Text = _ds.Tables(2).Rows(0)("Branch_Name").ToString
        'lblDeptName.Text = _ds.Tables(3).Rows(0)("Department_Name").ToString

        fillddlOriginType()

        'HttpContext.Current.Session("EmployeeList") = _ds.Tables(0)


    End Sub
    Private Sub fillddlOriginType()
        Dim _myTable As DataTable
        AppUtility.setConfig()
        _myTable = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Tables(0)
        ddlOriginTypeID.DataSource = _myTable
        ddlOriginTypeID.DataTextField = "Name"
        ddlOriginTypeID.DataValueField = "id"
        ddlOriginTypeID.DataBind()
        ddlOriginTypeID.Items.Insert(0, New ListItem("-- Select --", ""))
        ddlOriginTypeID.SelectedIndex = 0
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
            'Me.txtMPRRef.ReadOnly = True
        Else
            Me.txtPORef.ReadOnly = False
            'Me.txtMPRRef.ReadOnly = False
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
    Private Sub FillAMR()
        Dim rst As Result = _objDataDetail.InspectionTemplateByAMR(Me.txtPORef.Text.Trim)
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
        ''Me.txtMPRRef.Text = ""
        '' txtsendto.text.trimctedIndex = 0
        'txtSendingReason.Text = ""
        lblerror.Text = ""
        'rfvPORef.Enabled = False
        'rfvMPRRef.Enabled = False

        setDefaults()
        Me.gvInspectionDetail.DataSource = Nothing
        gvInspectionDetail.DataBind()
    End Sub
    Private Sub fillData(ByVal ds As DataSet)
        hdn_Inspection_ID.Value = ds.Tables(0).Rows(0)("Inspection_Report_ID").ToString()
        txtTransactionID.Text = ds.Tables(0).Rows(0)("Transaction_ID").ToString()
        txtInspectionDate.Text = DateTime.Parse(ds.Tables(0).Rows(0)("Inspection_Date").ToString()).ToString("dd/MM/yyyy")
        txtPORef.Text = ds.Tables(0).Rows(0)("PO_Transaction_ID").ToString()
        ddlOriginTypeID.SelectedValue = ds.Tables(0).Rows(0)("Origin_Type").ToString()
        ddlOriginID.Items.Insert(0, New ListItem(ds.Tables(0).Rows(0)("Supplier_Name").ToString(), ds.Tables(0).Rows(0)("Origin_ID").ToString()))
        txtRejectionReason.Text = ds.Tables(0).Rows(0)("Reason_For_Rejection").ToString()

        txtPreparedBy.Text = ds.Tables(0).Rows(0)("Make_Name").ToString()
        txtPreparedDate.Text = DateTime.Parse(ds.Tables(0).Rows(0)("Make_Date")).ToString("dd/MM/yyyy hh:mm:ss tt")

        If Not IsDBNull(ds.Tables(0).Rows(0)("Edit_By")) Then
            hdnModifiedByID.Value = ds.Tables(0).Rows(0)("Edit_By").ToString()
            txtModifiedBy.Text = ds.Tables(0).Rows(0)("Edit_By_Name").ToString()
            txtModifiedDate.Text = DateTime.Parse(ds.Tables(0).Rows(0)("Edit_Date").ToString()).ToString("dd/MM/yyyy hh:mm:ss tt")
        End If
        If Not IsDBNull(ds.Tables(0).Rows(0)("Approved_By")) Then
            hdnApproveByID.Value = ds.Tables(0).Rows(0)("Approved_By").ToString()
            txtApproveBy.Text = ds.Tables(0).Rows(0)("Approved_Name").ToString()
            txtApproveDate.Text = DateTime.Parse(ds.Tables(0).Rows(0)("Approved_Date").ToString()).ToString("dd/MM/yyyy hh:mm:ss tt")
            chkApproveByApproved.Checked = True
        Else
            hdnApproveByID.Value = AppUtility.GetEmployeeID
            txtApproveBy.Text = AppUtility.GetEmployeeName
            txtApproveDate.Text = DateTime.Now
        End If
        Session(txtTransactionID.Text.Trim() + "InspectionReportDetailTable") = ds.Tables(1)
        Me.gvInspectionDetail.Visible = True
        gvInspectionDetail.DataSource = ds.Tables(1)
        gvInspectionDetail.DataBind()

        gvForwardSummary.DataSource = ds.Tables(2)
        gvForwardSummary.DataBind()

        If Not IsDBNull(ds.Tables(0).Rows(0)("Is_Closed")) And ds.Tables(0).Rows(0)("Is_Closed").ToString() = "True" Then
            setInputEnabled(False)
            lblPropertyName.Text = ds.Tables(0).Rows(0)("Branch_Name").ToString()
            lblDeptName.Text = ds.Tables(0).Rows(0)("Department_Name").ToString()
        Else
            fillPOListAndBranchCode()
            setInputEnabled(True)
        End If


        
    End Sub

#End Region

#Region " Events "

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub
    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Me.Load
        If _cls Is Nothing Then
            _cls = New clsSetup
        End If
        _objDataDetail = New Inspection_Detail
        TabInspection.ActiveTab = tabInspecionDetail
        Try
            'ViewState("QueryString") = Convert.ToString(Request.QueryString("TransactionId"))

            If Not Page.IsPostBack Then
                Session("UserName") = User.Identity.Name
                Dim blnLogin As Boolean = False
                If Session("InventoryUserRights") Is Nothing Then
                    Dim userBO As New LoginBusinessObject()
                    Dim rst As Result = userBO.GetUserRightsNew(HttpContext.Current.User.Identity.Name)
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
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If

                setInputEnabled(False)

                If Request.QueryString("OperationMode") = "Add" Then
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), InspectionFormID, "CanPrepare") Then
                        Me.litINID.Visible = False
                        Me.txtTransactionID.Visible = False
                        Me.TabInspection.Visible = False
                        Me.ddlStatus.Visible = False
                        Me.lblStatus.Visible = False
                        AppUtility.setConfig()
                        If HttpContext.Current.Session("DSFinancialDate") Is Nothing = False Then
                            Dim _dtTemp As DataTable = CType(HttpContext.Current.Session("DSFinancialDate"), DataTable)
                        Else
                            Response.Write("<Script Language=JavaScript>window.location.href='../default.aspx'</Script>")
                            Exit Sub
                        End If
                        txtClear()
                        setDefaults()
                        fillDDL()
                        fillPOListAndBranchCode()
                        setInputEnabled(True)
                        Session(txtTransactionID.Text.Trim() + "InspectionReportDetailTable") = CreateInspectionReportDetailTable()
                    End If


                ElseIf Request.QueryString("OperationMode") = "Edit" Then
                    'If ViewState("SentTo") <> User.Identity.Name Then
                    '    setInputEnabled(False)
                    '    Exit Sub
                    'End If
                    setInputEnabled(True)
                    Dim _TransactionID = Request.QueryString("IPTransactionID")
                    Dim ds As DataSet
                    fillDDL()
                    ds = _objDataDetail.GetMasterData(_TransactionID)
                    fillData(ds)

                End If



                'If ViewState("QueryString") = "" Then
                '    txtTransactionID.Text = Request.QueryString("TransactionID")
                'Else
                '    '= ViewState("QueryString")
                '    '' txtsendto.Enabled = True
                '    'btnSave.Visible = True
                '    'btnReset.Visible = False
                '    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), InspectionFormID) Then
                '        Dim rows() As DataRow
                '        rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + InspectionFormID.ToString())
                '        fillDDL()
                '        '' Me.txtsendto.text.trimctedValue = User.Identity.Name
                '        fillData()

                '        If ViewState("SentTo") <> User.Identity.Name Then
                '            setInputEnabled(False)
                '            Exit Sub
                '        End If

                '        If (UtilityMethods.IsRightAllowed(rows(0), "CanPrepare") And txtPreparedBy.ToolTip = Session("UserName")) Or UtilityMethods.IsRightAllowed(rows(0), "CanEdit") Then
                '            If Me.txtApproveBy.Text.Trim = "" Then   '' 1=Prepared By
                '                setInputEnabled(True)
                '            End If
                '        End If
                '        'If UtilityMethods.IsRightAllowed(rows(0), "CanCheck") Then          '' 2=Checked By
                '        '    If Me.txtApproveBy.Text.Trim = "" Then
                '        '        If txtCheckedBy.Text = "" Then
                '        '            txtCheckedBy.Text = Session("UserName")
                '        '            txtCheckedBy.ToolTip = Session("UserName")
                '        '            txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                '        '            setInputEnabled(True)
                '        '            chkCheckedByApproved.Enabled = True
                '        '        End If
                '        '    End If
                '        'End If

                '        'If UtilityMethods.IsRightAllowed(rows(0), "CanApprove1") Then '' 2=Approved By (Approve2By)
                '        '    If txtApproveBy.Text = "" Then
                '        '        txtApproveBy.Text = Session("UserName")
                '        '        txtApproveBy.ToolTip = Session("UserName")
                '        '        txtApproveDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                '        '        setInputEnabled(True)
                '        '        chkApproveByApproved.Enabled = True
                '        '    End If
                '        'End If
                '        'If Me.gvInspectionDetail.Rows.Count > 0 Then
                '        '    'Me.txtMPRRef.ReadOnly = True
                '        '    Me.txtPORef.ReadOnly = True
                '        'Else
                '        '    'Me.txtMPRRef.ReadOnly = False
                '        '    Me.txtPORef.ReadOnly = False
                '        'End If
                '    End If

                'End If
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    Protected Sub lbtnPORef_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lbtnPORef.Click
        'ViewState("click") = ViewState("click") + 1
        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString(), "window.open('../../Procurement/Transaction/PurchaseOrder.aspx?OperationMode=Edit&POTransactionID=" & Me.txtPORef.Text.Trim & "')", True)
    End Sub
    Private Sub btnAddItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddItem.Click
        'Dim _ReturnValue(), _recDate(), _RetVal, _ActivityType, _SendingReasons As String,
        Dim SourceRef As String = ""
        'Dim _myTable As DataTable
        Try
            'rfvTransactionID.Enabled = False
            rfvInspectionDate.Enabled = True
            revInspectionDate.Enabled = True
            rfvPreparedBy.Enabled = True
            rfvPreparedDate.Enabled = False
            revPreparedDate.Enabled = False
            rfvOriginTypeID.Enabled = True
            rfvOriginID.Enabled = True
            ''  rfvSendTo.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then

                If (String.IsNullOrEmpty(Me.txtPORef.Text) Or Me.txtPORef.Text = "0") Then
                    Me.lblerror.Text = "PO ID is required!"
                    Exit Sub
                End If
                SourceRef = txtPORef.Text.Trim.ToUpper

                If Not _objDataDetail.ValidatePO(SourceRef) Then
                    Me.lblerror.Text = "Invalid PO ID or No item in the PO!"
                    Exit Sub
                End If
                Me.tabInspecionDetail.Visible = True
                Me.tabInspecionDetail.Enabled = True
                If Not String.IsNullOrEmpty(Me.txtPORef.Text) And Me.txtPORef.Text <> "0" Then
                    Me.tabPOMPRItems.Enabled = True
                    Me.FillPO()
                ElseIf (String.IsNullOrEmpty(Me.txtPORef.Text) Or Me.txtPORef.Text.Trim = "0") Then
                    Me.tabPOMPRItems.Enabled = False
                End If
                Me.TabInspection.Visible = True
                Me.TabInspection.ActiveTabIndex = 1
                Dim dt As DataTable = Session(txtTransactionID.Text.Trim() + "InspectionReportDetailTable")
                dt.Rows.Clear()
                dt.AcceptChanges()
                gvInspectionDetail.DataSource = dt
                gvInspectionDetail.DataBind()


                '_recDate = txtInspectionDate.Text.Split("/")
                '_recDate(0) = _recDate(2) & "-" & _recDate(1) & "-" & _recDate(0)
                'If Me.txtPORef.Text = "0" Then
                '    Me.lblerror.Text = "PO ID is required!"
                '    Exit Sub
                'End If
                'If Not String.IsNullOrEmpty(Me.txtPORef.Text) And Me.txtPORef.Text <> "0" Then
                'End If
                'If Me.txtPORef.Text.Trim.Length > 0 And Me.txtPORef.Text.Trim <> "0" Then
                '    'Dim Supplier_ID As String = Nothing
                '    ''If _objDataDetail.ValidatePO(SourceRef, Supplier_ID) Then


                '    If _objDataDetail.ValidatePO(SourceRef) Then
                '        Me.lblerror.Text = ""
                '    Else
                '        Me.lblerror.Text = "Invalid PO ID or No item in the PO!"
                '        Exit Sub
                '    End If
                'End If
                'If ViewState("RecFound") = "0" Then
                '    'Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
                '    'Me.txtSendingReason.Text = Me.txtSendingReason.Text.Replace("'", "''")

                '    '_myTable = _cls.QueryTable("Select (Max(Right(Year(Start_Date), 2))+ Right(Year(Max(End_Date)), 2)) Year From SETUP_FINANCIAL_YEAR_MASTER")
                '    'Dim strYear As String = _myTable.Rows(0)(0)

                '    '_myTable = _cls.QueryTable("Select SUBSTRING(CONVERT(VARCHAR,100001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,11,5)) END)),2,5) Transaction_ID From inspection_master where SUBSTRING(Transaction_ID, 7, 4) = '" & strYear & "'")

                '    'If _myTable.Rows.Count > 0 Then
                '    '    txtTransactionID.Text = "BCIIRF" & strYear & _myTable.Rows(0)("Transaction_ID")
                '    'End If
                '    'If _myTable.Rows.Count > 0 Then
                '    '    Dim CompanyCode As String = AppUtility.GetCompanyCode()
                '    '    txtTransactionID.Text = CompanyCode & "REC" & strYear & _myTable.Rows(0)("Transaction_ID")
                '    '    txtTransactionID.ReadOnly = True
                '    'End If
                '    '_SendingReasons = Me.txtSendingReason.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)
                '    ''_RetVal = _cls.Insert("Insert Into inspection_master (Transaction_ID,Inspection_Date,MPR_Transaction_ID,PO_Transaction_ID,Reason_For_Rejection,Make_ID, Make_Date,Sent_To,Sent_By,Sending_Reason,Is_Active,IGP_No,DC_No,Vehicle_No) Values ('" & txtTransactionID.Text.Trim.ToUpper & "', '" & _recDate(0) & "', '" & Me.txtMPRRef.Text.Trim.ToUpper & "', '" & Me.txtPORef.Text.Trim & "', '" & Me.txtRejectionReason.Text.Trim.Replace("'", "''") & "','" & User.Identity.Name & "', getdate(), '" & txtsendto.text.trimctedValue & "','" & User.Identity.Name & "','" & _SendingReasons & "',1,'" & txtDCNo.Text & "','" & txtIGPNo.Text & "','" & txtVehicleNo.Text & "')")
                '    '_RetVal = _cls.Insert("Insert Into inspection_master (Transaction_ID,Inspection_Date,MPR_Transaction_ID,PO_Transaction_ID,Origin_Type,Origin_ID,Reason_For_Rejection,Make_ID, Make_Date,Sent_To,Sent_By,Sending_Reason,Is_Active) Values ('" & txtTransactionID.Text.Trim.ToUpper & "', '" & _recDate(0) & "', '" & Me.txtMPRRef.Text.Trim.ToUpper & "', '" & Me.txtPORef.Text.Trim & "', '" & ddlOriginTypeID.SelectedValue & "', " & ddlOriginID.SelectedValue & ", '" & Me.txtRejectionReason.Text.Trim.Replace("'", "''") & "','" & User.Identity.Name & "', getdate(), '" & User.Identity.Name & "','" & User.Identity.Name & "','" & _SendingReasons & "',1)")
                '    'hdnInspectionDate.Value = String.Format("{0:dd/MM/yyyy}", CDate(_recDate(0)))
                '    ' _ReturnValue = _RetVal.Split(";")
                '    'If _ReturnValue(0) = "0" Then
                '    '    lblerror.Text = _ReturnValue(1)
                '    '    Exit Sub
                '    'Else
                '    '    _ActivityType = "Insert"
                '    '    'saving User Activity Log
                '    '    _RetVal = _cls.Insert("Insert Into inventory_Setup_user_Activity_Detail (User_ID,Form_ID,Activity_Type,Activity_Date,Transaction_ID) values ('" & User.Identity.Name & "', '" & InspectionFormID & "','" & _ActivityType & "', getdate(), '" & txtTransactionID.Text.Trim.ToUpper & "')")
                '    '    _ReturnValue = _RetVal.Split(";")

                '    '    If _ReturnValue(0) = "0" Then
                '    '        lblerror.Text = _ReturnValue(1)
                '    '    Else
                '    '        lblerror.Text = ""
                '    '    End If
                '    '    ViewState("RecFound") = "1"
                '    'End If
                'End If


                'Me.FillInspectionDetail()
                'Populate Receipt Template base on PO OR MPR
              


                'ElseIf Not String.IsNullOrEmpty(Me.txtMPRRef.Text) And Me.txtMPRRef.Text <> "0" And (String.IsNullOrEmpty(Me.txtPORef.Text) Or Me.txtPORef.Text = "0") Then
                '    Me.tabPOMPRItems.Enabled = True
                '    Me.FillMPR()
                'ElseIf (String.IsNullOrEmpty(Me.txtPORef.Text) Or Me.txtPORef.Text.Trim = "0") And (String.IsNullOrEmpty(Me.txtMPRRef.Text) Or Me.txtMPRRef.Text.Trim = "0") Then
                '    Me.tabPOMPRItems.Enabled = False
                'End If
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    Protected Function GetMDYDate(ByVal dt As String) As DateTime
        Dim sp() As String = dt.Split("/")
        Return DateTime.Parse(sp(1) + "/" + sp(0) + "/" + sp(2))
    End Function
    Private Sub PopulateBusniessObject()
      
        _objDataDetail.Inspection_Date = GetMDYDate(txtInspectionDate.Text)
        _objDataDetail.POID = txtPORef.Text.ToString().Trim()
        _objDataDetail.Origin_Type = CType(ddlOriginTypeID.SelectedValue.ToString().Trim(), Char)
        _objDataDetail.Origin_ID = CType(ddlOriginID.SelectedValue, Integer)
        _objDataDetail.Status_ID = CType(ddlStatus.SelectedValue, Integer)
        _objDataDetail.ReasonForRejection = txtRejectionReason.Text
        _objDataDetail.Branch_ID = CType(hdnPropertyID.Value, Integer)
        _objDataDetail.Dep_ID = CType(hdnDeptID.Value, Integer)
        If chkApproveByApproved.Checked Then
            _objDataDetail.Approved_By = AppUtility.GetEmployeeID 'hdnApproveByID.Value
            _objDataDetail.IsApproved_By = chkApproveByApproved.Checked
            _objDataDetail.Approved_Date = DateTime.Now 'GetMDYDate(txtApproveDate.Text)
            _objDataDetail.Is_Closed = True
        End If
        If Request.QueryString("OperationMode") = "Add" Then
            _objDataDetail.Make_ID = AppUtility.GetEmployeeID
            _objDataDetail.Make_Date = DateTime.Now
        ElseIf Request.QueryString("OperationMode") = "Edit" Then
            _objDataDetail.Inspection_ID = Int64.Parse(hdn_Inspection_ID.Value)
            _objDataDetail.Edit_By = AppUtility.GetEmployeeID
            _objDataDetail.Edit_Date = DateTime.Now
        End If
    End Sub
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim rst As Result

            rfvPreparedBy.Enabled = False
            rfvPreparedDate.Enabled = False
            revPreparedDate.Enabled = False

            'rfvTransactionID.Enabled = False
            rfvInspectionDate.Enabled = True
            revInspectionDate.Enabled = True
        
            rfvOriginTypeID.Enabled = True
            rfvOriginID.Enabled = True
            Page.Validate()
            If Page.IsValid = True Then
                PopulateBusniessObject()
                Dim dtItemDetail As DataTable = CType(Session(txtTransactionID.Text.Trim() + "InspectionReportDetailTable"), DataTable)
                If dtItemDetail.Rows.Count > 0 Then
                    If dtItemDetail.Columns.Contains("Inspection_Report_Detail_ID") _
                        And dtItemDetail.Columns.Contains("Name") _
                        And dtItemDetail.Columns.Contains("Measurement_Type") _
                        And dtItemDetail.Columns.Contains("Is_Serialized") _
                        And dtItemDetail.Columns.Contains("StatusName") Then
                        dtItemDetail.Columns.Remove("Inspection_Report_Detail_ID")
                        dtItemDetail.Columns.Remove("Name")
                        dtItemDetail.Columns.Remove("Measurement_Type")
                        dtItemDetail.Columns.Remove("Is_Serialized")
                        dtItemDetail.Columns.Remove("StatusName")
                    End If
                    If Request.QueryString("OperationMode") = "Add" Then
                        rfvPreparedBy.Enabled = True
                        rfvPreparedDate.Enabled = False
                        revPreparedDate.Enabled = False
                        rst = _objDataDetail.InsertMasterRecord(dtItemDetail, User.Identity.Name, InspectionFormID, AppUtility.GetEmployeeID, txtComments.Text, "E")
                        If rst.IsSuccessful Then
                            HttpContext.Current.Session("POList") = Nothing
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href='../../default4.aspx'", True)
                        End If
                    ElseIf Request.QueryString("OperationMode") = "Edit" Then
                        rst = _objDataDetail.UpdateMasterRecord(dtItemDetail, User.Identity.Name, InspectionFormID, AppUtility.GetEmployeeID, txtComments.Text, "E")
                        If rst.IsSuccessful Then
                            HttpContext.Current.Session("POList") = Nothing
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href='../../default4.aspx'", True)
                        End If
                    End If
                    'sendMail()
                Else
                    lblerror.Text = "Please Add Detail. "
                End If
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try

        'Finally
        '    _myCnn.Close()
        '    _myCnn.Dispose()

        'Dim _ds As New DataSet

        'Dim _insert As Boolean = False
        'Dim _ReturnValue(), _recDate(), _RetVal, _ActivityType, _SendingReasons As String, SourceRef As String = ""
        'Dim InspectionDate As Date = DateTime.ParseExact(Me.txtInspectionDate.Text.Trim, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
        ' Dim Original_InspectionDate As Date = DateTime.ParseExact(Me.hdnInspectionDate.Value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)

        ' _myCnn = New SqlConnection(UserProfileInfo.GetProfile.ConnectionString)
        'If txtSendTo.Text.Trim = "" Then
        '    Me.lblerror.Text = "Please enter Send To Employee!"
        '    Exit Sub

        'Else
        '    If IsSentToValid(txtSendTo.Text.Trim) Then
        '        Me.lblerror.Text = ""
        '    Else
        '        Me.lblerror.Text = "Send To Employee does not exist!"
        '        Exit Sub
        '    End If
        'End If

        '_recDate = txtInspectionDate.Text.Split("/")
        '_recDate(0) = _recDate(2) & "-" & _recDate(1) & "-" & _recDate(0)
        'If ViewState("RecFound") = "1" Then
        '    _myCnn.Open()
        '    _myTrans = _myCnn.BeginTransaction

        '    Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
        '    Me.txtSendingReason.Text = Me.txtSendingReason.Text.Replace("'", "''")
        '    _SendingReasons = Me.txtSendingReason.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)

        '    Dim rows() As DataRow
        '    rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + InspectionFormID.ToString())

        '    If txtPreparedBy.ToolTip = Session("UserName") Or UtilityMethods.IsRightAllowed(rows(0), "CanEdit") Then
        '        ''_RetVal = _cls.Insert(_myCnn, _myTrans, "update inspection_master set  PO_Transaction_ID='" & Me.txtPORef.Text.Trim & "',MPR_Transaction_ID='" & Me.txtMPRRef.Text.Trim & "',Reason_For_Rejection='" & Me.txtRejectionReason.Text.Trim & "',Inspection_Date='" & _recDate(0) & "', Edit_By='" & User.Identity.Name & "', Edit_Date= getdate(),Sent_To='" & txtsendto.text.trim & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "',IGP_No='" & txtIGPNo.Text & "',DC_No='" & txtDCNo.Text & "',Vehicle_No='" & txtVehicleNo.Text & "'  where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
        '        '_RetVal = _cls.Insert(_myCnn, _myTrans, "update inspection_master set  PO_Transaction_ID='" & Me.txtPORef.Text.Trim & "',MPR_Transaction_ID='" & Me.txtMPRRef.Text.Trim & "',Origin_Type='" & ddlOriginTypeID.SelectedValue & "',Origin_ID='" & ddlOriginID.SelectedValue & "',Reason_For_Rejection='" & Me.txtRejectionReason.Text.Trim & "',Inspection_Date='" & _recDate(0) & "', Edit_By='" & User.Identity.Name & "', Edit_Date= getdate(),Sent_To='" & txtSendTo.Text.Trim & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "'  where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
        '        _insert = True
        '        _ActivityType = "Edit"
        '    End If

        '    If chkApproveByApproved.Checked = True And txtApproveBy.ToolTip = User.Identity.Name Then
        '        ''_RetVal = _cls.Insert(_myCnn, _myTrans, "update inspection_master set Approved_By='" & User.Identity.Name & "',Approved_Date= getdate(),Sent_To='" & txtsendto.text.trim & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
        '        '_RetVal = _cls.Insert(_myCnn, _myTrans, "update inspection_master set Approved_By='" & User.Identity.Name & "',Approved_Date= getdate(),Sent_To='" & txtSendTo.Text.Trim & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
        '        _insert = True
        '        _ActivityType = "ApproveBy"
        '    End If

        '    If chkCheckedByApproved.Checked = True And txtCheckedBy.ToolTip = Session("UserName") And Me.chkCheckedByApproved.Enabled = True Then
        '        '_RetVal = _cls.Insert(_myCnn, _myTrans, "update inspection_master set  PO_Transaction_ID='" & Me.txtPORef.Text.Trim & "',MPR_Transaction_ID='" & Me.txtMPRRef.Text.Trim & "',Reason_For_Rejection='" & Me.txtRejectionReason.Text.Trim & "',Inspection_Date='" & _recDate(0) & "', Edit_By='" & User.Identity.Name & "', Edit_Date= getdate(),Checked_By='" & User.Identity.Name & "',Checked_Date=getdate(),Sent_To='" & txtSendTo.Text.Trim & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
        '        _insert = True
        '        _ActivityType = "CheckedBy"
        '    End If

        '    If _insert = True Then
        '        _ReturnValue = _RetVal.Split(";")
        '        If _ReturnValue(0) = "0" Then
        '            lblerror.Text = _ReturnValue(1)
        '            _myTrans.Rollback()
        '            Exit Sub
        '        Else
        '            _myTrans.Commit()
        '        End If

        '    ElseIf _insert = False Then
        '        'it will run if a user has viewonly rights 
        '        _RetVal = _cls.Insert("update inspection_master set Sent_To='" & txtSendTo.Text.Trim & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")

        '        _ReturnValue = _RetVal.Split(";")
        '        If _ReturnValue(0) = "0" Then
        '            lblerror.Text = _ReturnValue(1)
        '            Exit Sub
        '        Else
        '            Me.lblerror.Text = ""
        '        End If
        '    End If

        '    Alert.Show(_ReturnValue(1))

        '    If _insert = True Then
        '        'saving User Activity Log
        '        _RetVal = _cls.Insert("Insert Into inventory_Setup_user_Activity_Detail (User_ID,Form_ID,Activity_Type,Activity_Date,Transaction_ID) values ('" & User.Identity.Name & "', '" & InspectionFormID & "','" & _ActivityType & "', getdate(), '" & txtTransactionID.Text.Trim.ToUpper & "')")
        '        _ReturnValue = _RetVal.Split(";")

        '        If _ReturnValue(0) = "0" Then
        '            lblerror.Text = _ReturnValue(1)
        '        Else
        '            lblerror.Text = ""
        '        End If
        '    End If

        '    '' if prepared by then blank form otherwise go back to transaction status
        '    If ViewState("QueryString") = "" Then
        '        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href='inspectionlist.aspx'", True)
        '        'sendMail()
        '    Else
        '        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href ='inspectionlist.aspx'", True)
        '        'sendMail()
        '    End If
        ' End If
    End Sub
    Private Function CreateInspectionReportDetailTable() As DataTable
        Dim dt As DataTable = New DataTable()
        dt.Columns.Add("Inspection_Report_Detail_ID")
        dt.Columns.Add("Inspection_Report_ID")
        dt.Columns.Add("Item_ID")
        dt.Columns.Add("Name")
        dt.Columns.Add("Serial_No")
        dt.Columns.Add("Measurement_Type")
        dt.Columns.Add("Is_Serialized")
        dt.Columns.Add("Quantity")
        dt.Columns.Add("Status")
        dt.Columns.Add("StatusName")
        dt.Columns.Add("Description")
        Return dt
    End Function 
    Protected Sub lvReceiptTemplate_ItemCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ListViewCommandEventArgs) Handles lvTemplate.ItemCommand
        'Dim _RetVal, _ReturnValue() As String
        Dim ddlStatus As DropDownList
        Dim txtReceiveQuantity As TextBox
        Dim txtSerial As TextBox
        Dim txtdescription As TextBox
        Dim price As Double = 0
        Dim lblOrderedQuantity, lblReceiveCount, lblItemName As Label
        'Dim hdnMeasurementType As HiddenField
        Dim lblMeasumenetType As Label

        Select Case e.CommandName
            Case "AddItem"
                'Read in the values of the TextBoxes
                ddlStatus = e.Item.FindControl("ddlStatus")
                txtReceiveQuantity = e.Item.FindControl("txtReceiveQuantity")
                txtSerial = e.Item.FindControl("txtSerialNo")
                lblOrderedQuantity = e.Item.FindControl("lblOrderedQuantity")
                lblReceiveCount = e.Item.FindControl("lblReceiveCount")
                txtdescription = e.Item.FindControl("txtDescription")
                lblItemName = e.Item.FindControl("lblItemName")
                'hdnMeasurementType = e.Item.FindControl("hdnMeasurementType")
                lblMeasumenetType = e.Item.FindControl("lblMeasumenetType")

                Dim dt As DataTable = Session(txtTransactionID.Text.Trim() + "InspectionReportDetailTable")
                Dim sumQuntity As Integer = dt.AsEnumerable().Where(Function(row) row.Field(Of String)("Item_ID") = e.CommandArgument.ToString().Trim()).Sum(Function(row) row.Field(Of Decimal)("Quantity"))

                If txtReceiveQuantity.Text > 0 Then
                    lblerror.Text = ""
                Else
                    lblerror.Text = "Quantity must be greater than 0!"
                    Exit Sub
                End If

                If Convert.ToInt32(txtReceiveQuantity.Text) <= Convert.ToInt32(lblOrderedQuantity.Text) Then
                    lblerror.Text = ""
                Else
                    lblerror.Text = "Received Quantity must be less than  or equal to Order Quantity."
                    Me.TabInspection.ActiveTabIndex = 1
                    Exit Sub
                End If

                If Not String.IsNullOrEmpty(txtSerial.Text) And CInt(txtReceiveQuantity.Text.Trim) > 1 Then
                    lblerror.Text = "Quantity must be 1 for each item with Serial No.!"
                    Exit Sub
                End If

                If sumQuntity < lblOrderedQuantity.Text Then
                    lblerror.Text = ""
                Else
                    lblerror.Text = "Received Quantity must be less than  or equal to Order Quantity."
                    Me.TabInspection.ActiveTabIndex = 1
                    Exit Sub
                End If

                Dim dr As DataRow = dt.NewRow()
                dr("Inspection_Report_Detail_ID") = Convert.ToInt32(ViewState("Inspection_Report_Detail_ID")) + 1
                dr("Inspection_Report_ID") = 0
                dr("Item_ID") = e.CommandArgument.ToString().Trim()
                dr("Name") = lblItemName.Text
                dr("Serial_No") = txtSerial.Text
                dr("Quantity") = CDbl(txtReceiveQuantity.Text.Trim)
                dr("Status") = ddlStatus.SelectedValue
                dr("StatusName") = ddlStatus.SelectedItem.Text
                dr("Description") = txtdescription.Text.Trim
                dr("Measurement_Type") = lblMeasumenetType.Text.ToString().Trim()
                dt.Rows.Add(dr)
                dt.AcceptChanges()
                ViewState("Inspection_Report_Detail_ID") = Convert.ToInt64(ViewState("Inspection_Report_Detail_ID")) + 1
                Session(txtTransactionID.Text.Trim() + "InspectionReportDetailTable") = dt
                Me.gvInspectionDetail.DataSource = dt
                Me.gvInspectionDetail.DataBind()

                 
                Exit Select
        End Select
    End Sub
     
    <WebMethod()> _
  <Script.Services.ScriptMethod()> _
    Public Shared Function GetPOList(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)()
        dt = CType(HttpContext.Current.Session("POList"), DataTable)
        If (dt IsNot Nothing) Then
            dv = dt.Copy().DefaultView
            dv.RowFilter = "Transaction_ID Like  '%" & prefixText & "%' "
            dv.Sort = "Transaction_ID Asc"
            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv
                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Transaction_ID").ToString() & " | " + dvr("Branch_Name").ToString(), dvr("Transaction_ID").ToString()))
                    indx += 1
                End If
            Next
        End If

        Return suggestions.ToArray()
    End Function 
    Protected Sub txtPORef_TextChanged(sender As Object, e As EventArgs) Handles txtPORef.TextChanged
        Try
            ddlOriginID.Items.Clear()
            'ddlOriginID.Enabled = True
            'ddlOriginTypeID.Enabled = True
            ddlOriginTypeID.SelectedIndex = -1

            Dim _ds As DataSet = _objDataDetail.GetSupplierByPOID(txtPORef.Text)
            If _ds.Tables.Count > 0 Then
                If _ds.Tables(0).Rows.Count > 0 Then
                    ddlOriginTypeID.SelectedValue = "S"
                    ddlOriginTypeID.Enabled = False
                    ddlOriginID.Items.Insert(0, New ListItem(_ds.Tables(0).Rows(0)("Supplier_Name").ToString, _ds.Tables(0).Rows(0)("Supplier_ID").ToString))
                    ddlOriginID.Enabled = False
                    lblerror.Text = ""
                Else
                    '                    Throw New Exception("Table(0) row is not > 0")
                End If
            Else
                '               Throw New Exception("Table Count is not > 0")
            End If
        Catch ex As Exception
            lblerror.Text = ex.Message.ToString()
        End Try


    End Sub
    Protected Sub gvInspectionDetail_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)
        'Dim _RetVal, _ReturnValue() As String
        Dim dt As DataTable = Session(txtTransactionID.Text.Trim() + "InspectionReportDetailTable")
        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()
        Me.gvInspectionDetail.DataSource = dt
        Me.gvInspectionDetail.DataBind()

        If dt.Rows.Count = 0 Then
            Me.TabInspection.ActiveTabIndex = 1
        End If

    End Sub

#End Region
    
End Class
