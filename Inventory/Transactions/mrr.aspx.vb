Imports System.Data.SqlClient
''Imports System.Net.Mail
''Imports System.Net.Mail.MailMessage
Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL
Imports System.Web.Services

Partial Class WebInventory_mrr
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Private objMRR As MRR_Detail
    Private _myCnn As SqlConnection
    Private _myDs As DataSet
    Private _myTrans As SqlTransaction
    Private MRRFormID As Integer = 159
#End Region

#Region " Procedure "

    Private Sub setDefaults()
        txtPreparedBy.Text = Session("UserName")
        txtPreparedBy.ToolTip = Session("UserName")
        txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        txtMRRDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        txtMRDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        txtTransactionID.ReadOnly = True
        txtPHFRef.Text = "0"
    End Sub

    'Public Function fillddlItemID() As DataTable
    '    Dim _myTable As DataTable
    '    Dim param As New ArrayList
    '    Dim paramValues As New ArrayList

    '    If Session("DTItem") Is Nothing Then
    '        If Not ckbAllItems.Checked Then
    '            param.Add("Service_ID")
    '            paramValues.Add(Me.hdnServiceCode.Value)
    '        End If

    '        _myTable = CType(_cls.FillDataSet("SP_MRR_GET_SERVICE_ITEM_DATA", param, paramValues), DataSet).Tables(0)
    '        Session("DTItem") = _myTable
    '    End If

    '    Return CType(Session("DTItem"), DataTable)

    'End Function

    Private Sub fillDDL()
        Try
            fillddlRequiredForType()

            If txtPHFRef.Text.Trim.Length > 11 Then ' for New PHF
                '_myDs = _cls.Query("select (First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) User_Name, Lower(User_ID) 'User_ID' from setup_employee_personal_master where User_ID in (Select distinct User_ID from inventory_setup_assign_user_group where Group_ID in (Select distinct Group_ID from inventory_setup_group_detail where Group_Type_ID in (1,2,3,4,6) And Form_ID = (select Form_ID from inventory_setup_form_master where Name='MRR.aspx'))) order by 1 ; select Nature_ID,Nature from setup_nature_master where Nature_ID IN (select Nature_ID from setup_form_detail where Form_ID=37)")
                'New Security
                '_myDs = _cls.Query("SELECT [USER_ID],First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name AS [User_Name] FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] WHERE IsActive=1 And USER_ID in (select distinct User_ID from SECURITY_EMPLOYEE_ROLES SER INNER JOIN SECURITY_ROLE_RIGHTS SRR ON SER.ROLE_ID = SRR.ROLE_ID INNER JOIN SECURITY_FORMS SFM ON SRR.Form_ID=SFM.Form_ID and SFM.Form_Name = 'Material Requisition Request' WHERE (Can_View=1 OR Can_Prepare_By =1 OR Can_Change_Status_By=1 OR Can_Approve1_By=1 or Can_Approve2_By=1 or Can_Approve3_By=1 or Can_Receive_By=1)) ORDER BY First_Name + ' ' + Last_Name ; select Nature_ID,Nature from setup_nature_master where Nature_ID IN (select Nature_ID from setup_form_detail where Form_ID=" & Me.MRRFormID.ToString & ")")
                '_myDs = _cls.Query("SELECT [USER_ID],First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name AS [User_Name] FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] WHERE IsActive=1 And USER_ID in (select distinct User_ID from SECURITY_EMPLOYEE_ROLES SER INNER JOIN SECURITY_ROLE_RIGHTS SRR ON SER.ROLE_ID = SRR.ROLE_ID INNER JOIN SECURITY_FORMS SFM ON SRR.Form_ID=SFM.Form_ID and SFM.Form_Name = 'Material Requisition Request' WHERE (Can_View=1 OR Can_Prepare_By =1 OR Can_Change_Status_By=1 OR Can_Approve1_By=1 or Can_Approve2_By=1 or Can_Approve3_By=1 or Can_Receive_By=1)) ORDER BY First_Name + ' ' + Last_Name ; select Nature_ID,Nature from setup_nature_master order by Nature")
                _myDs = objMRR.GetStartupData(False)

                fillddlSendTo(_myDs.Tables(0))
                'Me.ddlServiceID.Items.Clear()
                Me.ddlPurposeID.Items.Clear()
                fillddlNatureID(_myDs.Tables(1))

            Else ' for old PHF
                '_myDs = _cls.Query("select Service_ID ID , Name from setup_Service_master order by 2 ; select purpose_id 'ID',Name from setup_Purpose_master order by 2 ; select (First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) User_Name, Lower(User_ID) 'User_ID' from setup_employee_personal_master where User_ID in (Select distinct User_ID from inventory_setup_assign_user_group where Group_ID in (Select distinct Group_ID from [inventory_setup_group_detail] where Group_Type_ID in (1,2,3,4,6) And Form_ID = (select Form_ID from [inventory_setup_form_master] where Name='MRR.aspx'))) order by 1 ; select Nature_ID,Nature from setup_nature_master where Nature_ID IN (select Nature_ID from setup_form_detail where Form_ID=37)")
                'new security
                '_myDs = _cls.Query("select Service_ID ID , Name from setup_Service_master order by 2 ; select purpose_id 'ID',Name from setup_Purpose_master order by 2 ; SELECT [USER_ID],First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name AS [User_Name] FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] WHERE IsActive=1 And USER_ID in (select distinct User_ID from SECURITY_EMPLOYEE_ROLES SER INNER JOIN SECURITY_ROLE_RIGHTS SRR ON SER.ROLE_ID = SRR.ROLE_ID INNER JOIN SECURITY_FORMS SFM ON SRR.Form_ID=SFM.Form_ID and SFM.Form_Name = 'Material Requisition Request' WHERE (Can_View=1 OR Can_Prepare_By =1 OR Can_Change_Status_By=1 OR Can_Approve1_By=1 or Can_Approve2_By=1 or Can_Approve3_By=1 or Can_Receive_By=1)) ORDER BY First_Name + ' ' + Last_Name ; select Nature_ID,Nature from setup_nature_master where Nature_ID IN (select Nature_ID from setup_form_detail where Form_ID=" & Me.MRRFormID.ToString & ")")
                _myDs = objMRR.GetStartupData(True)
                'ViewState("DTNature") = _myDs.Tables(3)

                Session("ServiceByCategory") = _myDs.Tables(0)
                fillddlPurposeID()
                fillddlSendTo(_myDs.Tables(2))
                fillddlNatureID(_myDs.Tables(3))
            End If

        Catch ex As Exception
            Me.lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub setInputEnabled(ByVal _value As Boolean)
        'btnSearch.Visible = False
        ddlPurposeID.Enabled = _value
        Me.txtServiceID.ReadOnly = Not _value
        Me.txtJobCode.ReadOnly = Not _value
        Me.txtProjectionCode.ReadOnly = Not _value
        ' ddlServiceID.Enabled = _value
        'dgMRRDetail.Columns(0).Visible = _value
        'dgMRRDetail.Columns(1).Visible = _value
        'dgMRRDetail.ShowFooter = _value
        Me.gvItemDetail.Columns(0).Visible = _value
        ' Me.gvItemDetail.Columns(1).Visible = _value
        Me.gvItemDetail.ShowFooter = False
        Me.gvItemDetail.Enabled = _value

        If Not Me.txtPHFRef.Text.Trim.Length > 11 Then
            Me.gvItemDetail.ShowFooter = _value
        End If

        txtRemarks.Enabled = _value
        txtMRRDate.ReadOnly = True
        txtMRDate.Enabled = _value
        imgMRDate.Visible = _value
        txtPreparedBy.ReadOnly = True
        txtPreparedDate.ReadOnly = True
        txtReceivedBy.ReadOnly = True
        txtReceivedDate.ReadOnly = True
        txtCheckedBy.ReadOnly = True
        txtCheckedDate.ReadOnly = True
        txtApprovedBy.ReadOnly = True
        txtApprovedDate.ReadOnly = True

        Me.chkApprovedByApproved.Enabled = False
        Me.chkReceivedByApproved.Enabled = False
        Me.chkCheckedByApproved.Enabled = False
        Me.chkVerifiedByApproved.Enabled = False
        Me.lblerror.Text = ""

        revMRRDate.Enabled = False
        rfvMRRDate.Enabled = False
        revMRDate.Enabled = False
        rfvMRDate.Enabled = False
        rfvRequiredID.Enabled = False
        rfvRFTypeID.Enabled = False
        rfvPHFRef.Enabled = False
        rfvTransactionID.Enabled = False
        rfvPurposeID.Enabled = False
        rfvServiceID.Enabled = False
        rfvPreparedBy.Enabled = False
        revPreparedDate.Enabled = False
        rfvPreparedDate.Enabled = False
        rfvSendTo.Enabled = False
        Me.rfvSite.Enabled = False
        Me.rfvLink.Enabled = False
    End Sub

    'Private Sub sendMail()
    '    Dim _Mail As New MailMessage(User.Identity.Name & "@comstar.com.pk", ddlSendTo.SelectedValue & "@comstar.com.pk")
    '    Dim _Smtp As New SmtpClient("mail.comstar.com.pk") '10.16.102.12

    '    '_Mail.From = Session("UserName") & " <" & ViewState("UserID") & "@comstar.com.pk>"
    '    '_Mail.To = ddlSendTo.SelectedValue & "@comstar.com.pk"
    '    _Mail.IsBodyHtml = True
    '    _Mail.Priority = MailPriority.Normal
    '    _Mail.Subject = "MRR No. " & txtTransactionID.Text & " Arrived"
    '    _Mail.Body = "Material Requisition Request Transaction No." & txtTransactionID.Text & " arrived into your account for necessary action." & "<br> Web site: <a href=https://cdns.comstar.com.pk> cdns.comstar.com.pk</a> <br><br><i>Note: This is a system generated email.</i>"
    '    ' _Smtp.Send(_Mail)

    'End Sub

    Private Sub fillddlSendTo(ByVal _dt As DataTable)

        ddlSendTo.DataSource = _dt
        ddlSendTo.DataTextField = "User_Name"
        ddlSendTo.DataValueField = "User_ID"
        ddlSendTo.DataBind()
        Me.ddlSendTo.SelectedValue = User.Identity.Name
        'ddlSendTo.Items.Insert(0, New ListItem(txtPreparedBy.Text, User.Identity.Name))

    End Sub

    Private Sub fillddlRequiredForType()
        Dim _myTable As DataTable
        AppUtility.setConfig()
        _myTable = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Tables(0)

        ddlRFTypeID.DataSource = _myTable
        ddlRFTypeID.DataMember = _myTable.TableName
        ddlRFTypeID.DataTextField = "Name"
        ddlRFTypeID.DataValueField = "id"
        'ddlRFTypeID.SelectedValue = "C"
        ddlRFTypeID.DataBind()
        ddlRFTypeID.Items.Insert(0, New ListItem("--Select--", ""))
        ddlRFTypeID.SelectedIndex = 0
    End Sub

    Private Sub fillddlRequiredID(ByVal _TypeID As String, ByVal _ID As String)
        Dim _dt As DataTable
        Dim _sqlWhere As String = ""
        Try
            Select Case _TypeID
                Case "C"
                    If _ID.Trim.Length > 0 Then _sqlWhere = " And CustomerID='" & _ID & "'"
                    _dt = _cls.QueryTable("select CustomerID id,CustomerName Name from customerprofile Where IsActive=1 " & _sqlWhere & " order by 2")

                Case "S"
                    If _ID.Trim.Length > 0 Then _sqlWhere = " And Supplier_ID='" & _ID & "'"
                    _dt = _cls.QueryTable("select Supplier_ID id,supplier_Name name from setup_supplier_master Where IsActive=1 " & _sqlWhere & " order by 2")

                Case "D"
                    If _ID.Trim.Length > 0 Then _sqlWhere = " And department_ID='" & _ID & "'"
                    _dt = _cls.QueryTable("select department_ID id,Name name from setup_department_master Where IsActive=1 " & _sqlWhere & " order by 2")

                Case "W"
                    If _ID.Trim.Length > 0 Then _sqlWhere = " And Warehouse_ID='" & _ID & "'"
                    _dt = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master Where IsActive=1 " & _sqlWhere & " order by 2")
            End Select

            ddlRequiredID.DataSource = _dt
            ddlRequiredID.DataMember = _dt.TableName
            ddlRequiredID.DataTextField = "Name"
            ddlRequiredID.DataValueField = "ID"
            '    ddlRequiredID.SelectedIndex = 0
            ddlRequiredID.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    'Private Sub fillddlServiceID(ByVal _dt As DataTable, Optional ByVal visible As Boolean = True)
    '    Me.ddlServiceID.DataSource = _dt
    '    Me.ddlServiceID.DataTextField = "Name"
    '    Me.ddlServiceID.DataValueField = "ID"
    '    Me.ddlServiceID.DataBind()
    '    If visible Then
    '        Me.ddlServiceID.Items.Insert(0, New ListItem(" --- Select ---", ""))
    '        Me.ddlServiceID.SelectedIndex = 0
    '    End If

    'End Sub

    Private Sub fillddlPurposeID()
        ddlPurposeID.DataSource = _myDs.Tables(1)
        ddlPurposeID.DataMember = _myDs.Tables(1).TableName
        ddlPurposeID.DataTextField = "Name"
        ddlPurposeID.DataValueField = "Id"
        ddlPurposeID.DataBind()
        ddlPurposeID.Items.Insert(0, New ListItem("--Select--", ""))
        ddlPurposeID.SelectedIndex = 0
    End Sub

    Private Sub fillddlSite()
        Try
            Dim _dt As DataTable
            _dt = _cls.QueryTable("Select s.Site_ID,s.Site_Name+' '+c.City_Name 'Site_Name' from setup_site_master s, setup_city_master c where s.City_ID=c.City_ID and s.Main_Type='" & ddlRFTypeID.SelectedValue & "' and s.Main_ID='" & ddlRequiredID.SelectedValue & "' and s.IsActive=1 order by 2")

            Me.ddlSite.DataSource = _dt
            Me.ddlSite.DataMember = _dt.TableName
            Me.ddlSite.DataTextField = "Site_Name"
            Me.ddlSite.DataValueField = "Site_ID"
            Me.ddlSite.DataBind()

            Me.ddlLink.DataSource = _dt
            Me.ddlLink.DataMember = _dt.TableName
            Me.ddlLink.DataTextField = "Site_Name"
            Me.ddlLink.DataValueField = "Site_ID"
            Me.ddlLink.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlNatureID(ByVal _dt As DataTable)

        Me.ddlNature.DataSource = _dt '_myDs.Tables(3)
        Me.ddlNature.DataTextField = "Nature"
        Me.ddlNature.DataValueField = "Nature_ID"
        Me.ddlNature.DataBind()

        'Return CType(Session("DTNature"), DataTable)
    End Sub

    'Private Function CreateDataSetRow(ByVal _dataSet As DataSet, ByVal _dataValue As String, ByVal _dataText As String) As DataSet
    '    Dim temprow As DataRow
    '    Try
    '        'reate a new DataRow with the same schema as the DataTable
    '        temprow = _dataSet.Tables(0).NewRow
    '        'set the column values
    '        temprow(0) = IIf(_dataValue = "", DBNull.Value, _dataValue)
    '        temprow(1) = _dataText
    '        'Add the DataRow to the DataTable
    '        _dataSet.Tables(0).Rows.InsertAt(temprow, 0)

    '        Return _dataSet

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try

    'End Function

    'Private Sub AutoFillItem()
    '    Dim _ReturnValue(), _RetVal As String
    '    Dim _LinkID As String
    '    Try
    '        If Me.txtPHFRef.Text.Trim.Length > 11 Then
    '            If Me.ddlSite.SelectedIndex = 0 Then
    '                _LinkID = Me.ddlSite.Items(1).Value
    '            Else
    '                _LinkID = Me.ddlSite.Items(0).Value
    '            End If

    '        Else ' old PHF
    '            _LinkID = Me.ddlLink.SelectedValue
    '        End If


    '        If Me.chkAutoFillItem.Checked = True Then
    '            _RetVal = _cls.Insert("INSERT INTO MRR_Detail1 (Transaction_ID, Item_ID,Quantity,Nature_ID,From_Site_ID,To_Site_ID) Select '" & Me.txtTransactionID.Text.Trim & "', SASIM.Item_ID, 1, " & Me.ddlNature.SelectedValue & ", " & Me.ddlSite.SelectedValue & ", " & _LinkID & " from setup_assign_service_item_master SASIM where SASIM.Service_ID=" & Me.ddlServiceID.SelectedValue & " And SASIM.Is_Primary=1")
    '            _ReturnValue = _RetVal.Split(";")

    '            If _ReturnValue(0) = "0" Then
    '                lblerror.Text = _ReturnValue(1)
    '                Exit Sub
    '            Else
    '                lblerror.Text = ""
    '            End If
    '        End If

    '    Catch ex As Exception
    '        Me.lblerror.Text = ex.ToString
    '    End Try
    'End Sub

    Private Sub fillGVItem()
        Dim _myTable, _myTable2 As DataTable
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _dv As DataView
        Me.gvItemDetail.Visible = True

        If Me.txtPHFRef.Text.Trim.Length > 11 Then ' 
            param.Add("PH_Link_Detail_ID")
            param.Add("From_Site_ID")
            param.Add("From_Site_Name")
            param.Add("To_Site_ID")
            param.Add("To_Site_Name")
            param.Add("MRR_Transaction_ID")
            paramValues.Add(Me.ddlLink.SelectedValue)
            paramValues.Add(Me.ddlSite.SelectedValue)
            paramValues.Add(Me.ddlSite.SelectedItem.Text)

            If Me.ddlSite.SelectedIndex = 0 Then
                paramValues.Add(Me.ddlSite.Items(1).Value)
                paramValues.Add(Me.ddlSite.Items(1).Text)
            Else
                paramValues.Add(Me.ddlSite.Items(0).Value)
                paramValues.Add(Me.ddlSite.Items(0).Text)
            End If

            paramValues.Add(Me.txtTransactionID.Text.Trim)

            _myTable = CType(_cls.FillDataSet("SP_MRR_GET_PH_ITEM_DATA", param, paramValues), DataSet).Tables(0)
            Session(Me.txtTransactionID.Text & "MRR") = _myTable

          

            If _myTable.Rows.Count = 0 Then
                Me.lblerror.Text = "No Item data found; Causes: MRR has already been generated for the PHF items, Or No Item is available in the PHF!"

                _myTable2 = CType(_cls.FillDataSet("SP_RF_GET_PH_ITEM_DATA", param, paramValues), DataSet).Tables(0)
                Session(Me.txtTransactionID.Text & "RF") = _myTable2

                If _myTable2.Rows.Count = 0 Then
                    Me.lblerror.Text = "No Item data found; Causes: MRR has already been generated for the PHF items, Or No Item is available in the PHF!"
                    Exit Sub
                Else
                    Me.ddlNature.SelectedValue = _myTable.Rows(0)("Nature_ID")
                    Me.lblerror.Text = ""

                End If

            Else
                Me.ddlNature.SelectedValue = _myTable.Rows(0)("Nature_ID")
                Me.lblerror.Text = ""
            End If

            Me.gvItemDetail.ShowFooter = False
            Me.gvItemDetail.DataSource = _myTable
            Me.gvItemDetail.Columns(3).Visible = True
            Me.gvItemDetail.Columns(6).Visible = True
            Me.gvItemDetail.Columns(7).Visible = True
            Me.gvItemDetail.Columns(9).Visible = True
            Me.gvItemDetail.Columns(11).Visible = True
            Me.gvItemDetail.DataBind()
            Me.gvItemDetail.Columns(3).Visible = False
            Me.gvItemDetail.Columns(6).Visible = False
            Me.gvItemDetail.Columns(7).Visible = False
            Me.gvItemDetail.Columns(9).Visible = False
            Me.gvItemDetail.Columns(11).Visible = False

            Me.txtPHFRef.Enabled = False
            Me.ddlRFTypeID.Enabled = False
            Me.ddlRequiredID.Enabled = False
            Me.txtServiceID.ReadOnly = True
            Me.ddlSite.Enabled = False
            Me.ddlLink.Enabled = False
            Me.ddlNature.Enabled = False
            Me.btnAddItem.Visible = False

        Else ' old PHF
            If Me.chkAutoFillItem.Checked = True Then
                param.Add("Service_ID")
                param.Add("Nature_ID")
                param.Add("Nature")
                param.Add("From_Site_ID")
                param.Add("From_Site_Name")
                param.Add("To_Site_ID")
                param.Add("To_Site_Name")
                paramValues.Add(Me.hdnServiceCode.Value)
                paramValues.Add(Me.ddlNature.SelectedValue)
                paramValues.Add(Me.ddlNature.SelectedItem.Text)
                paramValues.Add(Me.ddlSite.SelectedValue)
                paramValues.Add(Me.ddlSite.SelectedItem.Text)
                paramValues.Add(Me.ddlLink.SelectedValue)
                paramValues.Add(Me.ddlLink.SelectedItem.Text)

                _myTable = CType(_cls.FillDataSet("SP_MRR_GET_SERVICE_ITEM_DATA", param, paramValues), DataSet).Tables(0)
                Session("DTItem") = _myTable.Copy

                _dv = _myTable.DefaultView
                _dv.RowFilter = "Is_Primary = 1"
                Session(Me.txtTransactionID.Text & "MRR") = _dv.ToTable

                For a As Integer = 0 To CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable).Rows.Count - 1
                    CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable).Rows(a)("SNo") = a + 1
                Next

                Me.gvItemDetail.ShowFooter = True
                Me.gvItemDetail.DataSource = CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable)
                Me.gvItemDetail.Columns(3).Visible = True
                Me.gvItemDetail.Columns(6).Visible = True
                Me.gvItemDetail.Columns(7).Visible = True
                Me.gvItemDetail.Columns(9).Visible = True
                Me.gvItemDetail.Columns(11).Visible = True
                Me.gvItemDetail.DataBind()
                Me.gvItemDetail.Columns(3).Visible = False
                Me.gvItemDetail.Columns(6).Visible = False
                Me.gvItemDetail.Columns(7).Visible = False
                Me.gvItemDetail.Columns(9).Visible = False
                Me.gvItemDetail.Columns(11).Visible = False
                If Me.txtPHFRef.Text = "0" Then
                    Me.gvItemDetail.Columns(12).Visible = False
                End If
                Me.txtPHFRef.Enabled = False
                Me.ddlRFTypeID.Enabled = False
                Me.ddlRequiredID.Enabled = False
                Me.txtServiceID.ReadOnly = True
                Me.ddlSite.Enabled = False
                Me.ddlLink.Enabled = False
                Me.ddlNature.Enabled = False
                Me.btnAddItem.Visible = False

            Else ' Not Autofill
                'If Not Me.ckbAllItems.Checked Then
                '    param.Add("Service_ID")
                '    paramValues.Add(Me.hdnServiceCode.Value)
                'End If

                _myTable = CType(_cls.FillDataSet("SP_MRR_GET_SERVICE_ITEM_DATA", param, paramValues), DataSet).Tables(0)

                Session("DTItem") = _myTable.Copy
                _myTable.Rows.Clear()
                Session(Me.txtTransactionID.Text & "MRR") = _myTable.Copy

                _myTable.Rows.Add(_myTable.NewRow())

                Me.gvItemDetail.ShowFooter = True
                Me.gvItemDetail.DataSource = _myTable
                Me.gvItemDetail.Columns(3).Visible = True
                Me.gvItemDetail.Columns(6).Visible = True
                Me.gvItemDetail.Columns(7).Visible = True
                Me.gvItemDetail.Columns(9).Visible = True
                Me.gvItemDetail.Columns(11).Visible = True
                Me.gvItemDetail.DataBind()
                Me.gvItemDetail.Columns(3).Visible = False
                Me.gvItemDetail.Columns(6).Visible = False
                Me.gvItemDetail.Columns(7).Visible = False
                Me.gvItemDetail.Columns(9).Visible = False
                Me.gvItemDetail.Columns(11).Visible = False
                If Me.txtPHFRef.Text = "0" Then
                    Me.gvItemDetail.Columns(12).Visible = False
                End If
                Me.gvItemDetail.Rows(0).Visible = False
                Me.gvItemDetail.Rows(0).Controls.Clear()
                Me.gvItemDetail.Rows(0).Cells.Clear()

            End If
        End If
    End Sub

    Private Sub fillGVMRRItem(ByVal _dt As DataTable)
        Me.gvItemDetail.Visible = True

        If _dt.Rows.Count > 0 Then
            Me.txtPHFRef.Enabled = False
            Me.ddlRFTypeID.Enabled = False
            Me.ddlRequiredID.Enabled = False
            Me.txtServiceID.ReadOnly = True
            Me.ddlSite.Enabled = False
            Me.ddlLink.Enabled = False
            Me.ddlNature.Enabled = False
            Me.btnAddItem.Visible = False

            If Not Me.txtPHFRef.Text.Trim.Length > 11 Then ' if not new PHF then set single site
                Me.ddlLink.Items.Clear()
                Me.ddlSite.Items.Clear()
                Me.ddlLink.Items.Add(New ListItem(_dt.Rows(0)("To_Site_Name"), _dt.Rows(0)("To_Site_ID")))
                Me.ddlSite.Items.Add(New ListItem(_dt.Rows(0)("From_Site_Name"), _dt.Rows(0)("From_Site_ID")))
            Else
                Me.ddlSite.SelectedValue = _dt.Rows(0)("From_Site_ID")
            End If

            Me.ddlNature.SelectedValue = _dt.Rows(0)("Nature_ID")
        End If

        'If Me.txtPHFRef.Text.Trim.Length > 11 Then
        '    Me.gvItemDetail.ShowFooter = False
        'Else
        '    Me.gvItemDetail.ShowFooter = True
        'End If

        Session(Me.txtTransactionID.Text & "MRR") = _dt
        Me.gvItemDetail.DataSource = _dt
        Me.gvItemDetail.Columns(3).Visible = True
        Me.gvItemDetail.Columns(6).Visible = True
        Me.gvItemDetail.Columns(7).Visible = True
        Me.gvItemDetail.Columns(9).Visible = True
        Me.gvItemDetail.Columns(11).Visible = True
        Me.gvItemDetail.DataBind()
        Me.gvItemDetail.Columns(3).Visible = False
        Me.gvItemDetail.Columns(6).Visible = False
        Me.gvItemDetail.Columns(7).Visible = False
        Me.gvItemDetail.Columns(9).Visible = False
        Me.gvItemDetail.Columns(11).Visible = False

    End Sub

    'Private Sub fillDGMRRDetail()
    '    Dim _dt As DataTable
    '    Try
    '        dgMRRDetail.Visible = True

    '        _dt = _cls.QueryTable("Select r.ID 'UniqueID' , r.Item_ID,i.Name 'Item Name' ,r.Quantity,i.Measurement_Type,r.Nature_ID,N.Nature 'Nature',From_Site_ID,To_Site_ID,(s1.Site_Name+' '+c1.City_Name) 'From_Site',(s2.Site_Name+' '+c2.City_Name) 'To_Site' from MRR_Detail1 r,setup_item_master i,setup_Nature_Master N,setup_site_master s1,setup_site_master s2, setup_City_Master C1,setup_City_Master C2 where s1.City_ID=c1.City_ID and s2.City_ID=c2.City_ID and (r.From_Site_ID=s1.Site_ID and r.To_Site_ID=s2.Site_ID) and r.Nature_ID=N.Nature_ID and r.Item_ID = i.Item_ID and r.Transaction_ID = '" & Me.txtTransactionID.Text & "' order by i.Name")
    '        Session("MRRDetail") = _dt

    '        If _dt.Rows.Count > 0 Then
    '            txtPHFRef.Enabled = False
    '            ddlRFTypeID.Enabled = False
    '            ddlRequiredID.Enabled = False
    '            ddlServiceID.Enabled = False
    '            Me.ddlSite.Enabled = False
    '            Me.ddlLink.Enabled = False
    '            Me.ddlNature.Enabled = False
    '            btnAddItem.Visible = False

    '            'Me.ddlSite.SelectedValue = _dt.Rows(0)("From_Site_ID")
    '            'Me.ddlLink.SelectedValue = _dt.Rows(0)("To_Site_ID")

    '            If Not Me.txtPHFRef.Text.Trim.Length > 11 Then ' if not new PHF then set single site
    '                Me.ddlLink.Items.Clear()
    '                Me.ddlSite.Items.Clear()
    '                Me.ddlLink.Items.Add(New ListItem(_dt.Rows(0)("To_Site"), _dt.Rows(0)("To_Site_ID")))
    '                Me.ddlSite.Items.Add(New ListItem(_dt.Rows(0)("From_Site"), _dt.Rows(0)("From_Site_ID")))
    '            Else
    '                Me.ddlSite.SelectedValue = _dt.Rows(0)("From_Site_ID")
    '            End If

    '            Me.ddlNature.SelectedValue = _dt.Rows(0)("Nature_ID")

    '            'to generate Serial No to view in grid 
    '            _dt.Columns.Add("SNo")

    '            For a As Integer = 0 To _dt.Rows.Count - 1
    '                _dt.Rows(a)("SNo") = a + 1
    '            Next
    '        Else
    '            btnAddItem.Visible = True
    '            txtPHFRef.Enabled = True
    '            ddlServiceID.Enabled = True
    '            Me.ddlSite.Enabled = True
    '            Me.ddlLink.Enabled = True
    '            Me.ddlNature.Enabled = True

    '            If Not Me.txtPHFRef.Text.Trim.Length > 11 Then ' if not new PHF 
    '                fillddlSite()
    '            End If

    '            If txtPHFRef.Text.Trim = "0" Then
    '                ddlRFTypeID.Enabled = True
    '                ddlRequiredID.Enabled = True
    '            End If
    '        End If

    '        dgMRRDetail.DataSource = _dt
    '        dgMRRDetail.DataMember = _dt.TableName
    '        dgMRRDetail.DataBind()

    '        'If _dt.Rows.Count = 0 Then ' to show Site & Link from PHF.
    '        '    Me.PHFRefChanged()
    '        'End If

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    Finally

    '    End Try
    'End Sub

    Private Sub fillDGMRRDetail2()
        Dim _dt As DataTable
        'If Me.txtReceivedBy.Text.Length > 0 Then
        _dt = _cls.QueryTable("select i.Transaction_ID, d.Description Document_Name from issue_master i,inventory_setup_form_master d where i.Document_ID = d.Form_ID and i.External_Ref_No1='" & txtTransactionID.Text & "'")
        'NEW
        '_dt = _cls.QueryTable("select i.Transaction_ID, d.Description Document_Name from issue_master i,SECURITY_FORMS d where i.Document_ID = d.Form_ID and i.External_Ref_No1='" & txtTransactionID.Text & "'")

        If _dt.Rows.Count > 0 Then
            dgMRRDetail2.DataSource = _dt
            dgMRRDetail2.DataMember = _dt.TableName
            dgMRRDetail2.DataBind()

        End If
        'End If
    End Sub

    Private Sub txtClear()
        txtTransactionID.Text = ""
        ' ddlPHFRef.SelectedIndex = 0
        txtPHFRef.Text = "0"
        ddlRequiredID.SelectedIndex = 0
        ddlRFTypeID.SelectedIndex = 0
        Me.txtServiceID.Text = ""
        ddlPurposeID.SelectedIndex = 0
        txtRemarks.Text = ""
        '  ddlSendTo.SelectedIndex = 0
        txtSendingReason.Text = ""
        txtCheckedDate.Text = ""
        txtApprovedDate.Text = ""
        txtReceivedDate.Text = ""
        ' ViewState("RecFound") <>  "1"
        setDefaults()

        ' dgMRRDetail.ShowFooter = True
        'dgMRRDetail.EditItemIndex = -1
        'dgMRRDetail.DataSource = Nothing
        'dgMRRDetail.DataBind()

    End Sub

    Private Function SaveItemRecord() As Boolean
        Dim _RetVal, _ReturnValue() As String
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try

            If Not Session(Me.txtTransactionID.Text & "MRR") Is Nothing Then
                ' Verify whther Item detail exists
                'fetch data from Grid controls

                For Each row As GridViewRow In Me.gvItemDetail.Rows
                    If Not IsRowValid(row) Then
                        Return False
                        Exit Function
                    End If
                Next

                '_myCnn.Open()
                '_myTrans = _myCnn.BeginTransaction

                'First delete all items from DB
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
                For Each row As DataRow In dt.Rows
                    param.Clear()
                    paramValues.Clear()
                    param.Add("Transaction_ID")
                    paramValues.Add(Me.txtTransactionID.Text)
                    param.Add("Item_ID")
                    paramValues.Add(row("Item_ID"))
                    param.Add("Quantity")
                    paramValues.Add(row("Quantity"))
                    param.Add("Nature_ID")
                    paramValues.Add(row("Nature_ID"))
                    param.Add("From_Site_ID")
                    paramValues.Add(row("From_Site_ID"))
                    param.Add("To_Site_ID")
                    paramValues.Add(row("To_Site_ID"))

                    _RetVal = _cls.InsertSP(_myCnn, _myTrans, "SP_MRR_ITEM_DETAIL_INSERT", param, paramValues)
                    _ReturnValue = _RetVal.Split(";")

                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                        _myTrans.Rollback()
                        Return False
                    End If
                Next

                ' _myTrans.Commit()
                Return True
            End If

        Catch ex As Exception
            Me.lblerror.Text = ex.ToString
        Finally
            '_myCnn.Close()
        End Try
    End Function

#End Region

#Region " Events "
    'OLD Page LOAD
    'Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    '    Dim i As Integer
    '    _cls = New clsSetup
    '    _myCnn = New SqlConnection(Connections.Inventory)
    '    Dim _myTable As DataTable = Nothing
    '    Me.btnBack.Attributes.Add("onClick", "NavigatePage()")
    '    Try
    '        ViewState("QueryString") = Convert.ToString(Request.QueryString("TransactionId"))

    '        If Not Page.IsPostBack Then
    '            'ViewState("UserID") = User.Identity.Name
    '            Session("UserName") = User.Identity.Name
    '            Dim blnLogin As Boolean = False
    '            If Session("InventoryUserRights") Is Nothing Then
    '                'FROM MASTER SETUP
    '                Dim userBO As New LoginBusinessObject()
    '                Dim rst As Result = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Inventory)
    '                If rst.IsSuccessful Then
    '                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
    '                        Session("InventoryUserRights") = rst.ResultSet.Tables(0)
    '                        _myTable = CType(Session("InventoryUserRights"), DataTable)
    '                        blnLogin = True
    '                    Else
    '                        blnLogin = False
    '                    End If
    '                End If
    '            Else
    '                blnLogin = True
    '                _myTable = CType(Session("InventoryUserRights"), DataTable)
    '            End If
    '            If Session("InventoryUserRightsAlternate") Is Nothing Then
    '                'FROM Sales_Form_Automation
    '                Dim userBO As New LoginBusinessObject()
    '                Dim rst As Result = userBO.GetUserRightsAlternate(HttpContext.Current.User.Identity.Name, Modules.Inventory)
    '                If rst.IsSuccessful Then
    '                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
    '                        Session("InventoryUserRightsAlternate") = rst.ResultSet.Tables(0)
    '                        _myTable = CType(Session("InventoryUserRightsAlternate"), DataTable)
    '                        blnLogin = True
    '                    Else
    '                        blnLogin = False
    '                    End If
    '                End If
    '            Else
    '                blnLogin = True
    '                _myTable = CType(Session("InventoryUserRightsAlternate"), DataTable)
    '            End If
    '            If Not blnLogin Then
    '                Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
    '                Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
    '                Exit Sub
    '            End If
    '            setInputEnabled(False)
    '            If ViewState("QueryString") = "" Then
    '                '  Response.Write("<Script Language=JavaScript>alert('Please make sure to clean-up or re-use your working/pending MRRs lying for nothing, before generating a new MRR. If there is any problem, please contact to MIS.')</Script>")
    '                'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('Please make sure to clean-up or re-use your working/pending MRRs lying for nothing, before generating a new MRR. If there is any problem, please contact to MIS.')", True)
    '                'Exit Sub
    '                AppUtility.setConfig()
    '                If HttpContext.Current.Session("DSFinancialDate") Is Nothing = False Then
    '                    Dim _dtTemp As DataTable = CType(HttpContext.Current.Session("DSFinancialDate"), DataTable)
    '                    If System.DateTime.Today.ToShortDateString() > CDate(_dtTemp.Rows(0)("End_Date")) Then
    '                        Response.Write("<Script Language=JavaScript>alert('New transaction is not allowed, because financial year has already end! Please start new financial year balance process.')</Script>")
    '                        Response.Write("<Script Language=JavaScript>window.location.href='../default.aspx'</Script>")
    '                    End If
    '                Else
    '                    Response.Write("<Script Language=JavaScript>window.location.href='../default.aspx'</Script>")
    '                End If

    '                btnReset.Visible = True
    '                txtClear()
    '                ViewState("RecFound") = "0"

    '                For i = 0 To _myTable.Rows.Count - 1
    '                    If _myTable.Rows(i)("Name") = "MRR.aspx" And _myTable.Rows(i)("Group_Type_ID") = "1" Then   '' 1=Prepared By
    '                        'checking MRR Form having Prepared by rights
    '                        ViewState("FormID") = _myTable.Rows(i)("Form_ID")
    '                        setDefaults()
    '                        setInputEnabled(True)
    '                        ddlRFTypeID.Enabled = False
    '                        ddlRequiredID.Enabled = False
    '                        ' fillDDL()
    '                        ' ddlSendTo.Items.Insert(0, New ListItem(txtPreparedBy.Text, User.Identity.Name))
    '                        Exit For
    '                    End If
    '                Next
    '            Else
    '                txtTransactionID.Text = ViewState("QueryString")
    '                txtTransactionID.ReadOnly = True
    '                ddlSendTo.Enabled = True
    '                btnSave.Visible = True
    '                btnReset.Visible = False
    '                Dim _dt As DataTable

    '                For i = 0 To _myTable.Rows.Count - 1
    '                    If _myTable.Rows(i)("Name") = "MRR.aspx" Then
    '                        ViewState("FormID") = _myTable.Rows(i)("Form_ID")
    '                        'fillDDL()
    '                        _dt = fillData()

    '                        'Me.ddlSendTo.Items.Insert(0, New ListItem("-- Select --", ""))

    '                        If txtReceivedBy.Text.Trim.Length > 0 And chkReceivedByApproved.Checked Then
    '                            ddlSendTo.Enabled = False
    '                            btnSave.Visible = False
    '                            Exit For
    '                        End If

    '                        ''Input allowed only in Pending Transactions
    '                        If ViewState("SentTo") <> User.Identity.Name Then
    '                            Exit For
    '                        End If

    '                        If _myTable.Rows(i)("Group_Type_ID") = "1" And txtPreparedBy.ToolTip = Session("UserName") Then    '' 1=Prepared By

    '                            If txtApprovedBy.Text = "" And txtReceivedBy.Text = "" Then   '' 1=Prepared By
    '                                setInputEnabled(True)
    '                            End If
    '                            'Exit For

    '                        ElseIf _myTable.Rows(i)("Group_Type_ID") = "2" Then                           '' 2=Checked By
    '                            If txtCheckedBy.Text = "" Then
    '                                txtCheckedBy.Text = Session("UserName")
    '                                txtCheckedBy.ToolTip = Session("UserName")
    '                                txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
    '                                setInputEnabled(True)
    '                                chkCheckedByApproved.Enabled = True
    '                            End If
    '                            'Exit For

    '                        ElseIf _myTable.Rows(i)("Group_Type_ID") = 3 Then '' 3=Approved By (Approved By)
    '                            If txtApprovedBy.Text = "" Then
    '                                txtApprovedBy.Text = Session("UserName")
    '                                txtApprovedBy.ToolTip = Session("UserName")
    '                                txtApprovedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
    '                                setInputEnabled(True)
    '                                chkApprovedByApproved.Enabled = True
    '                            End If
    '                            'Exit For

    '                        ElseIf _myTable.Rows(i)("Group_Type_ID") = 5 Then '' 5=View
    '                            'ddlSendTo.Enabled = False
    '                            'btnSave.Visible = False
    '                            'Exit For

    '                        ElseIf _myTable.Rows(i)("Group_Type_ID") = 6 Then '' 6=Verified By MRR 
    '                            If txtVerifiedBy.Text = "" Then
    '                                txtVerifiedBy.Text = Session("UserName")
    '                                txtVerifiedBy.ToolTip = Session("UserName")
    '                                txtVerifiedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
    '                                chkVerifiedByApproved.Enabled = True
    '                            End If
    '                            '"Exit For" not required, because Inventory will verify and receive both

    '                            If Me.txtReceivedBy.Text.Trim.Length > 0 Then
    '                                Exit For
    '                            End If

    '                        ElseIf _myTable.Rows(i)("Group_Type_ID") = 4 Then '' 4=Received By MRR (Received By)
    '                            If txtReceivedBy.Text = "" Then
    '                                txtReceivedBy.Text = Session("UserName")
    '                                txtReceivedBy.ToolTip = Session("UserName")
    '                                txtReceivedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
    '                                chkReceivedByApproved.Enabled = True
    '                                'Else
    '                                '    ddlSendTo.Enabled = False
    '                                '    btnSave.Visible = False
    '                                '    Exit For
    '                            End If

    '                            If Me.txtVerifiedBy.Text.Trim.Length > 0 Then
    '                                Exit For
    '                            End If
    '                        End If
    '                    End If
    '                Next

    '                Me.fillGVMRRItem(_dt) ' to be filled after setting InputEnabled
    '            End If

    '            'If i = _myTable.Rows.Count Then
    '            '    Response.Write("<Script Language=JavaScript>alert('Access restricted!')</Script>")
    '            '    Response.Write("<Script Language=JavaScript>window.location.href='default.aspx'</Script>")
    '            '    'Web.UI.ScriptManager.RegisterStartupScript(updatepanel1, Me.GetType(), "click", "window.location.href='default.aspx'", True) 'for no Rights= (Checkedby & Approvedby & nothing)
    '            'End If
    '        End If

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim _myTable As DataTable = Nothing
        'Me.btnBack.Attributes.Add("onClick", "NavigatePage()")
        Try
            _cls = New clsSetup
            objMRR = New MRR_Detail
            _myCnn = New SqlConnection(Connections.INVENTORY)
            ViewState("QueryString") = Convert.ToString(Request.QueryString("TransactionId"))

            If Not Page.IsPostBack Then
                'ViewState("UserID") = User.Identity.Name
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
                'If Session("InventoryUserRightsAlternate") Is Nothing Then
                '    'FROM Sales_Form_Automation
                '    Dim userBO As New LoginBusinessObject()
                '    Dim rst As Result = userBO.GetUserRightsAlternate(HttpContext.Current.User.Identity.Name, Modules.Inventory)
                '    If rst.IsSuccessful Then
                '        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                '            Session("InventoryUserRightsAlternate") = rst.ResultSet.Tables(0)
                '            _myTable = CType(Session("InventoryUserRightsAlternate"), DataTable)
                '            blnLogin = True
                '        Else
                '            blnLogin = False
                '        End If
                '    End If
                'Else
                '    blnLogin = True
                '    _myTable = CType(Session("InventoryUserRightsAlternate"), DataTable)
                'End If
                If Not blnLogin Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If
                setInputEnabled(False)
                If ViewState("QueryString") = "" Then
                    '  Response.Write("<Script Language=JavaScript>alert('Please make sure to clean-up or re-use your working/pending MRRs lying for nothing, before generating a new MRR. If there is any problem, please contact to MIS.')</Script>")
                    'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('Please make sure to clean-up or re-use your working/pending MRRs lying for nothing, before generating a new MRR. If there is any problem, please contact to MIS.')", True)
                    'Exit Sub
                    AppUtility.setConfig()
                    If HttpContext.Current.Session("DSFinancialDate") Is Nothing = False Then
                        Dim _dtTemp As DataTable = CType(HttpContext.Current.Session("DSFinancialDate"), DataTable)
                        If System.DateTime.Today.ToShortDateString() > CDate(_dtTemp.Rows(0)("End_Date")) Then
                            Response.Write("<Script Language=JavaScript>alert('New transaction is not allowed, because financial year has already end! Please start new financial year balance process.')</Script>")
                            Response.Write("<Script Language=JavaScript>window.location.href='../default.aspx'</Script>")
                        End If
                    Else
                        Response.Write("<Script Language=JavaScript>window.location.href='../default.aspx'</Script>")
                    End If

                    'btnReset.Visible = True
                    txtClear()
                    ViewState("RecFound") = "0"
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), MRRFormID, "CanPrepare") Then
                        setDefaults()
                        setInputEnabled(True)
                        ddlRFTypeID.Enabled = False
                        ddlRequiredID.Enabled = False
                        'for default data
                        PHFRefChanged()

                    End If
                Else
                    txtTransactionID.Text = ViewState("QueryString")
                    txtTransactionID.ReadOnly = True

                    ddlSendTo.Enabled = True
                    btnSave.Visible = True
                    'btnReset.Visible = False
                    Dim _dt As DataTable
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), MRRFormID) Then
                        Dim rows() As DataRow
                        rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + MRRFormID.ToString())
                        _dt = fillData()
                        'If txtReceivedBy.Text.Trim.Length > 0 And chkReceivedByApproved.Checked Then
                        '    ddlSendTo.Enabled = False
                        '    btnSave.Visible = False
                        'End If

                        ''Input allowed only in Pending Transactions
                        If ViewState("SentTo") <> User.Identity.Name Then
                            setInputEnabled(False)
                            Me.fillGVMRRItem(_dt)
                            Exit Sub
                        End If

                        If UtilityMethods.IsRightAllowed(rows(0), "CanPrepare") And txtPreparedBy.ToolTip = Session("UserName") Then    '' 1=Prepared By

                            If txtApprovedBy.Text = "" And txtReceivedBy.Text = "" Then   '' 1=Prepared By
                                setInputEnabled(True)
                            End If
                        End If
                        If UtilityMethods.IsRightAllowed(rows(0), "CanCheck") Then                           '' 2=Checked By
                            If txtCheckedBy.Text = "" Then
                                txtCheckedBy.Text = Session("UserName")
                                txtCheckedBy.ToolTip = Session("UserName")
                                txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                                If txtReceivedBy.Text = "" Then
                                    setInputEnabled(True)
                                End If
                                chkCheckedByApproved.Enabled = True
                            End If
                        End If
                        If UtilityMethods.IsRightAllowed(rows(0), "CanApprove2") Then '' 3=Approved By (Approved By)
                            If txtApprovedBy.Text = "" Then
                                txtApprovedBy.Text = Session("UserName")
                                txtApprovedBy.ToolTip = Session("UserName")
                                txtApprovedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                                If txtReceivedBy.Text = "" Then
                                    setInputEnabled(True)
                                End If

                                chkApprovedByApproved.Enabled = True
                            End If
                        End If
                        'If UtilityMethods.IsRightAllowed(rows(0), "CanView") Then '' 5=View
                        '    'ddlSendTo.Enabled = False
                        '    'btnSave.Visible = False
                        'End If
                        If UtilityMethods.IsRightAllowed(rows(0), "CanApprove1") Then '' 6=Verified By MRR 
                            If txtVerifiedBy.Text = "" Then
                                txtVerifiedBy.Text = Session("UserName")
                                txtVerifiedBy.ToolTip = Session("UserName")
                                txtVerifiedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                                chkVerifiedByApproved.Enabled = True
                            End If
                            '"Exit For" not required, because Inventory will verify and receive both

                            'If Me.txtReceivedBy.Text.Trim.Length > 0 Then

                            'End If
                        End If
                        If UtilityMethods.IsRightAllowed(rows(0), "CanReceive") Then '' 4=Received By MRR (Received By)
                            If txtReceivedBy.Text = "" Then
                                txtReceivedBy.Text = Session("UserName")
                                txtReceivedBy.ToolTip = Session("UserName")
                                txtReceivedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                                chkReceivedByApproved.Enabled = True
                                'Else
                                '    ddlSendTo.Enabled = False
                                '    btnSave.Visible = False
                                '    Exit For
                            End If

                            'If Me.txtVerifiedBy.Text.Trim.Length > 0 Then

                            'End If
                        End If
                    End If

                    ' fillddlItemID()
                    Me.fillGVMRRItem(_dt) ' to be filled after setting InputEnabled

                End If

                'If i = _myTable.Rows.Count Then
                '    Response.Write("<Script Language=JavaScript>alert('Access restricted!')</Script>")
                '    Response.Write("<Script Language=JavaScript>window.location.href='default.aspx'</Script>")
                '    'Web.UI.ScriptManager.RegisterStartupScript(updatepanel1, Me.GetType(), "click", "window.location.href='default.aspx'", True) 'for no Rights= (Checkedby & Approvedby & nothing)
                'End If
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnAddItem_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddItem.Click
        Dim _ReturnValue(), _MRDate(), _RetVal, _ActivityType, _SendingReasons As String
        Dim _myTable As DataTable
        Try
            rfvTransactionID.Enabled = False
            rfvPHFRef.Enabled = True
            rfvMRRDate.Enabled = True
            rfvMRDate.Enabled = True
            revMRRDate.Enabled = True
            revMRDate.Enabled = True
            rfvRFTypeID.Enabled = True
            rfvRequiredID.Enabled = True
            rfvPreparedBy.Enabled = True
            rfvPreparedDate.Enabled = True
            revPreparedDate.Enabled = True
            rfvPurposeID.Enabled = True
            rfvServiceID.Enabled = True
            rfvSendTo.Enabled = True
            Me.rfvSite.Enabled = True
            If Me.txtPHFRef.Text = "0" Then
                Me.rfvLink.Enabled = False
            Else
                Me.rfvLink.Enabled = True
            End If


            Page.Validate()
            If Page.IsValid = True Then
                _MRDate = txtMRDate.Text.Split("/")
                _MRDate(0) = _MRDate(2) & "-" & _MRDate(1) & "-" & _MRDate(0)

                If ViewState("RecFound") = "0" Then
                    Me.txtRemarks.Text = Me.txtRemarks.Text.Replace("'", "''")
                    Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
                    Me.txtSendingReason.Text = Me.txtSendingReason.Text.Replace("'", "''")

                    _myTable = _cls.QueryTable("Select (Max(Right(Year(Start_Date), 2))+ Right(Year(Max(End_Date)), 2)) Year From SETUP_FINANCIAL_YEAR_MASTER")
                    Dim strYear As String = _myTable.Rows(0)(0)

                    '_myTable = _cls.QueryTable("Select SUBSTRING(CONVERT(VARCHAR,10001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,5,4)) END)),2,4) Transaction_ID From MRR_Master where left(Transaction_ID, 4) = '" & strYear & "'")
                    _myTable = _cls.QueryTable("Select SUBSTRING(CONVERT(VARCHAR,100001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,8,5)) END)),2,5) Transaction_ID From MRR_Master where SUBSTRING(Transaction_ID, 4, 4) = '" & strYear & "'")

                    If _myTable.Rows.Count > 0 Then
                        'txtTransactionID.Text = strYear & _myTable.Rows(0)("Transaction_ID")
                        txtTransactionID.Text = "MRR" & strYear & _myTable.Rows(0)("Transaction_ID")
                        txtTransactionID.ReadOnly = True
                    End If

                    _SendingReasons = Me.txtSendingReason.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)

                    _RetVal = _cls.Insert("Insert Into MRR_master (Transaction_ID,External_Ref_No1,MRR_Date,Material_Required_Date,Required_For_ID,Required_For_Type,Purpose_ID,Service_ID,Remarks, Make_ID, Make_Date,Sent_To,Sent_By,Sending_Reason,PH_Link_Detail_ID,Job_Code,Projection_Code) Values ('" & txtTransactionID.Text.Trim.ToUpper & "', '" & txtPHFRef.Text.Trim.ToUpper & "',getdate() ,'" & _MRDate(0) & "', '" & ddlRequiredID.SelectedValue & "', '" & ddlRFTypeID.SelectedValue & "', '" & ddlPurposeID.SelectedValue & "', '" & Me.hdnServiceCode.Value & "', '" & txtRemarks.Text & "', '" & User.Identity.Name & "', getdate(), '" & ddlSendTo.SelectedValue.ToLower & "','" & User.Identity.Name & "','" & _SendingReasons & "','" & IIf(Me.txtPHFRef.Text.Trim.Length > 11, Me.ddlLink.SelectedValue, 0) & "','" & Me.txtJobCode.Text.Trim & "','" & Me.txtProjectionCode.Text.Trim & "')")
                    _ReturnValue = _RetVal.Split(";")

                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                        Exit Sub
                    Else
                        _ActivityType = "Insert"
                        'saving User Activity Log
                        _RetVal = _cls.Insert("Insert Into inventory_Setup_user_Activity_Detail (User_ID,Form_ID,Activity_Type,Activity_Date,Transaction_ID) values ('" & User.Identity.Name & "', '" & ViewState("FormID") & "','" & _ActivityType & "', getdate(), '" & txtTransactionID.Text.Trim.ToUpper & "')")
                        _ReturnValue = _RetVal.Split(";")

                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                        Else
                            lblerror.Text = ""
                        End If

                        ViewState("RecFound") = "1"
                    End If
                End If

                'AutoFillItem()
                'fillDGMRRDetail()
                Me.fillGVItem()
                'fillDGMRRDetail2()
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub
    
    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _MRDate(), _RetVal, _ActivityType, _SendingReasons As String
        Dim _insert As Boolean = False
        '_myCnn = New SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings("SQLConnectionStringInventory").ConnectionString)
        Try
            rfvTransactionID.Enabled = True

            rfvPHFRef.Enabled = True
            rfvMRRDate.Enabled = True
            rfvMRDate.Enabled = True
            revMRRDate.Enabled = True
            revMRDate.Enabled = True
            rfvRFTypeID.Enabled = True
            rfvRequiredID.Enabled = True
            rfvPreparedBy.Enabled = True
            rfvPreparedDate.Enabled = True
            revPreparedDate.Enabled = True
            rfvPurposeID.Enabled = True
            rfvServiceID.Enabled = True
            rfvSendTo.Enabled = True
            Me.rfvSite.Enabled = True
            If Me.txtPHFRef.Text = "0" Then
                Me.rfvLink.Enabled = False
            Else
                Me.rfvLink.Enabled = True
            End If

            Page.Validate()
            If Page.IsValid = True Then
                _MRDate = txtMRDate.Text.Split("/")
                _MRDate(0) = _MRDate(2) & "-" & _MRDate(1) & "-" & _MRDate(0)

                'If ViewState("RecFound") = "0" Then
                '    _myDs = _cls.Query("Select (Max(Right(Year(Start_Date), 2)), Right(Year(Max(End_Date)), 2)) Year From System_Setup")
                '    Dim strYear As String = _myDs.Tables(0).Rows(0)(0)
                '    _myDs = _cls.Query("Select SUBSTRING(CONVERT(VARCHAR,10001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,5,4)) END)),2,4) Transaction_ID From MRR_Master where left(Transaction_ID, 4) = '" & strYear & "'")

                '    If _myDs.Tables(0).Rows.Count > 0 Then
                '        txtTransactionID.Text = strYear & _myDs.Tables(0).Rows(0)("Transaction_ID")
                '        txtTransactionID.ReadOnly = True
                '    End If

                '    _RetVal = _cls.Insert("Insert Into MRR_master (Transaction_ID,External_Ref_No1,MRR_Date,Material_Required_Date,Required_For_ID,Required_For_Type,Purpose_ID,Service_ID,Remarks, Make_ID, Make_Date,Sent_To,Sent_By,Sending_Reason) Values ('" & txtTransactionID.Text & "', '" & ddlPHFRef.SelectedValue & "',getdate() ,'" & _MRDate(0) & "', '" & ddlRequiredID.SelectedValue & "', '" & ddlRFTypeID.SelectedValue & "', '" & ddlPurposeID.SelectedValue & "', '" & ddlServiceID.SelectedValue & "', '" & txtRemarks.Text & "', '" & ViewState("UserID") & "', getdate(), '" & ddlSendTo.SelectedValue & "','" & ViewState("UserID") & "','" & txtSendingReason.Text & "')")
                '    _ReturnValue = _RetVal.Split(";")

                '    If _ReturnValue(0) = "0" Then
                '        lblerror.Text = _ReturnValue(1)
                '    Else
                '        _ActivityType = "Insert"
                '        'saving User Activity Log
                '        _RetVal = _cls.Insert("Insert Into Setup_user_Activity_Detail (User_ID,Form_ID,Activity_Type,Activity_Date,Transaction_ID) values ('" & ViewState("UserID") & "', '" & ViewState("FormID") & "','" & _ActivityType & "', getdate(), '" & txtTransactionID.Text & "')")
                '        _ReturnValue = _RetVal.Split(";")

                '        If _ReturnValue(0) = "0" Then
                '            lblerror.Text = _ReturnValue(1)
                '        Else
                '            lblerror.Text = ""
                '        End If

                '        ViewState("RecFound") = "1"
                '        fillDGMRRDetail()
                '        fillDGMRRDetail2()
                '    End If

                If ViewState("RecFound") = "1" Then
                    _myCnn.Open()
                    _myTrans = _myCnn.BeginTransaction

                    Me.txtRemarks.Text = Me.txtRemarks.Text.Replace("'", "''")
                    Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
                    Me.txtSendingReason.Text = Me.txtSendingReason.Text.Replace("'", "''")

                    _SendingReasons = Me.txtSendingReason.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)

                    If txtPreparedBy.ToolTip = Session("UserName") Then
                        If Not Session(Me.txtTransactionID.Text & "MRR") Is Nothing Then
                            If SaveItemRecord() = False Then
                                'If item not saved in DB
                                Exit Sub
                            End If
                        End If

                        _RetVal = _cls.Insert(_myCnn, _myTrans, "update MRR_master set External_Ref_No1='" & txtPHFRef.Text.Trim.ToUpper & "',Required_For_Type='" & ddlRFTypeID.SelectedValue & "',Required_For_ID='" & ddlRequiredID.SelectedValue & "',Purpose_ID='" & ddlPurposeID.SelectedValue & "',Material_Required_Date='" & _MRDate(0) & "',Remarks='" & txtRemarks.Text & "',Service_ID ='" & CType(hdnServiceCode.Value, Int64) & "', Edit_By='" & User.Identity.Name & "', Edit_Date= getdate(), Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "',PH_Link_Detail_ID='" & IIf(Me.txtPHFRef.Text.Trim.Length > 11, Me.ddlLink.SelectedValue, 0) & "',Job_Code='" & Me.txtJobCode.Text.Trim & "',Projection_Code='" & Me.txtProjectionCode.Text.Trim & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                        _ActivityType = "Edit"
                        _insert = True
                    End If

                    If txtCheckedBy.ToolTip = Session("UserName") Then

                        If Me.chkCheckedByApproved.Enabled = True And Me.chkApprovedByApproved.Checked = False Then
                            If Not Session(Me.txtTransactionID.Text & "MRR") Is Nothing Then
                                If SaveItemRecord() = False Then
                                    'If item not saved in DB
                                    Exit Sub
                                End If
                            End If

                            If Me.chkCheckedByApproved.Checked = True Then
                                _RetVal = _cls.Insert(_myCnn, _myTrans, "update MRR_master set External_Ref_No1='" & txtPHFRef.Text.Trim.ToUpper & "',Required_For_Type='" & ddlRFTypeID.SelectedValue & "',Required_For_ID='" & ddlRequiredID.SelectedValue & "',Purpose_ID='" & ddlPurposeID.SelectedValue & "',Material_Required_Date='" & _MRDate(0) & "',Remarks='" & txtRemarks.Text & "',Service_ID ='" & CType(hdnServiceCode.Value, Int64) & "', Edit_By='" & User.Identity.Name & "', Edit_Date= getdate(), Checked_By='" & User.Identity.Name & "',Checked_Date=getdate(), Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "',PH_Link_Detail_ID='" & IIf(Me.txtPHFRef.Text.Trim.Length > 11, Me.ddlLink.SelectedValue, 0) & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                                _insert = True
                                _ActivityType = "CheckedBy"
                            End If
                        End If

                    ElseIf txtApprovedBy.ToolTip = Session("UserName") Then
                        If Me.chkApprovedByApproved.Enabled = True And Me.chkReceivedByApproved.Checked = False Then
                            If Not Session(Me.txtTransactionID.Text & "MRR") Is Nothing Then
                                If SaveItemRecord() = False Then
                                    'If item not saved in DB
                                    Exit Sub
                                End If
                            End If

                            If chkApprovedByApproved.Checked = True Then
                                _RetVal = _cls.Insert(_myCnn, _myTrans, "update MRR_master set External_Ref_No1='" & txtPHFRef.Text.Trim.ToUpper & "',Required_For_Type='" & ddlRFTypeID.SelectedValue & "',Required_For_ID='" & ddlRequiredID.SelectedValue & "',Purpose_ID='" & ddlPurposeID.SelectedValue & "',Material_Required_Date='" & _MRDate(0) & "',Remarks='" & txtRemarks.Text & "',Service_ID='" & CType(hdnServiceCode.Value, Int64) & "', Edit_By='" & User.Identity.Name & "', Edit_Date= getdate(), Approved_By='" & User.Identity.Name & "',Approved_Date=getdate(), Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "',PH_Link_Detail_ID='" & IIf(Me.txtPHFRef.Text.Trim.Length > 11, Me.ddlLink.SelectedValue, 0) & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                                _insert = True
                                _ActivityType = "ApprovedBy"
                            End If
                        End If

                    ElseIf chkVerifiedByApproved.Checked = True And txtVerifiedBy.ToolTip = Session("UserName") And Me.chkVerifiedByApproved.Enabled = True Then
                        _RetVal = _cls.Insert(_myCnn, _myTrans, "update MRR_master set Verified_By='" & User.Identity.Name & "',Verified_Date= getdate(), Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                        _insert = True
                        _ActivityType = "VerifiedBy"
                    End If

                    If chkReceivedByApproved.Checked = True And txtReceivedBy.ToolTip = Session("UserName") And Me.chkReceivedByApproved.Enabled = True Then
                        _RetVal = _cls.Insert(_myCnn, _myTrans, "update MRR_master set Received_By='" & User.Identity.Name & "',Received_Date= getdate(), Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                        _insert = True
                        _ActivityType = "ReceivedBy"
                        ''sendMail() ' because pending count at home page does not show Received MRRs that's why email is needed for Inventory
                    End If

                    If _insert = False Then
                        'it will run if a user has viewonly rights 
                        _RetVal = _cls.Insert(_myCnn, _myTrans, "update MRR_master set Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                    End If

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                        _myTrans.Rollback()
                    Else
                        _myTrans.Commit()

                        Session(Me.txtTransactionID.Text & "MRR") = Nothing
                        Session("LinkDS" & Me.txtPHFRef.Text) = Nothing
                        Session("DTItem") = Nothing
                        Session("ServiceByCategory") = Nothing
                        'Session("ItemsByCategory") = Nothing
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                        Alert.Show(_ReturnValue(1))

                        If _insert = True Then
                            'saving User Activity Log
                            _RetVal = _cls.Insert("Insert Into inventory_Setup_user_Activity_Detail (User_ID,Form_ID,Activity_Type,Activity_Date,Transaction_ID) values ('" & User.Identity.Name & "', '" & ViewState("FormID") & "','" & _ActivityType & "', getdate(), '" & txtTransactionID.Text.Trim.ToUpper & "')")
                            _ReturnValue = _RetVal.Split(";")

                            If _ReturnValue(0) = "0" Then
                                lblerror.Text = _ReturnValue(1)
                            Else
                                lblerror.Text = ""
                            End If
                        End If

                        If ViewState("QueryString") = "" Then
                            'Response.Write("<Script Language=JavaScript>window.location.href='default.aspx'</Script>")
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, System.Guid.NewGuid().ToString(), "window.location.href='mrrlist.aspx'", True)
                            '    sendMail()
                        Else
                            'Response.Write("<Script Language=JavaScript>window.location.href='transactionstatus.aspx?update=1'</Script>")
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, System.Guid.NewGuid().ToString(), "window.location.href='mrrlist.aspx'", True)
                            '   sendMail()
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
        'Dim revItemQuantity As RegularExpressionValidator = CType(row.FindControl("revItemQuantityEdit"), RegularExpressionValidator)
        ' revItemQuantity.Enabled = True
        rfvItemQuantity.Enabled = True

        Page.Validate()
        If Page.IsValid = True Then

            If Me.txtPHFRef.Text.Trim.Length > 11 Then ' for New PHF
                If CType(txtItemQuantity.Text.Trim, Double) > CType(row.Cells(6).Text.Trim, Double) Then
                    Me.lblerror.Text = "The item's quantity at S.No." & row.Cells(1).Text & " is greater than PHF's quantity!"
                    Return False
                End If
            End If

            'set data into row
            dr(0)("SNO") = row.Cells(1).Text
            'dr(0)("UniqueID") = row.Cells(2).Text  ' to be generated in db
            'dr(0)("Item_ID") = row.Cells(3).Text
            'dr(0)("Item_Name") = row.Cells(4).Text
            dr(0)("Quantity") = CDbl(txtItemQuantity.Text.Trim)
            'dr(0)("Nature_ID") = ddlNature.SelectedValue
            'dr(0)("Site_ID") = row.Cells(8).Text
            'dr(0)("Site_Name") = row.Cells(9).Text

            Return True
        End If

        Return False
    End Function

    'Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
    '    fillData()
    'End Sub

    Private Function fillData() As DataTable
        Dim _myDS As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            Me.rfvTransactionID.Enabled = True
            Me.rfvNature.Enabled = False

            Page.Validate()
            If Page.IsValid = True Then
                '_myTable = _cls.QueryTable("select r.external_ref_No1,convert(varchar,r.MRR_Date,103) 'MRR_Date' ,convert(varchar,r.Material_Required_Date,103) 'MR_Date' ,r.Required_For_Type,r.Required_For_ID,r.Service_ID,r.Purpose_ID,r.Remarks,r.PH_Link_Detail_ID,(SEPM1.First_Name + ' ' + ISNULL(NULLIF(SEPM1.Middle_Name, '') + ' ', '') + '' + SEPM1.Last_Name) 'Make_Name',r.Make_ID,convert(varchar,r.Make_Date,103) Make_Date,r.Sending_Reason,(SEPM2.First_Name + ' ' + ISNULL(NULLIF(SEPM2.Middle_Name, '') + ' ', '') + '' + SEPM2.Last_Name) 'Received_Name',r.Received_By,convert(varchar,r.Received_Date,103) Received_Date,(SEPM3.First_Name + ' ' + ISNULL(NULLIF(SEPM3.Middle_Name, '') + ' ', '') + '' + SEPM3.Last_Name) 'Checked_Name',r.Checked_By,convert(varchar,r.Checked_Date,103) Checked_Date,(SEPM4.First_Name + ' ' + ISNULL(NULLIF(SEPM4.Middle_Name, '') + ' ', '') + '' + SEPM4.Last_Name) 'Approved_Name',r.Approved_By,convert(varchar,r.Approved_Date,103) Approved_Date,r.Sent_To,(SEPM5.First_Name + ' ' + ISNULL(NULLIF(SEPM5.Middle_Name, '') + ' ', '') + '' + SEPM5.Last_Name) 'Verified_Name',r.Verified_By,convert(varchar,r.Verified_Date,103) Verified_Date from MRR_master r Left Outer Join mastersetup.dbo.setup_employee_personal_master SEPM1 On SEPM1.User_ID=r.Make_ID Left Outer Join mastersetup.dbo.setup_employee_personal_master SEPM2 On SEPM2.User_ID=r.Received_By Left Outer Join mastersetup.dbo.setup_employee_personal_master SEPM3 on SEPM3.User_ID=r.Checked_By Left Outer Join mastersetup.dbo.setup_employee_personal_master SEPM4 On SEPM4.User_ID=r.Approved_By Left Outer Join mastersetup.dbo.setup_employee_personal_master SEPM5 On SEPM5.User_ID=r.Verified_By where r.Transaction_id='" & txtTransactionID.Text.Trim & "'")

                param.Add("Transaction_ID")
                paramValues.Add(Me.txtTransactionID.Text.Trim)

                _myDS = _cls.FillDataSet("SP_MRR_GET_DATA", param, paramValues)

                If _myDS.Tables(0).Rows.Count > 0 Then
                    txtMRRDate.Text = String.Format("{0:dd/MM/yyyy}", _myDS.Tables(0).Rows(0)("MRR_Date"))
                    txtMRDate.Text = String.Format("{0:dd/MM/yyyy}", _myDS.Tables(0).Rows(0)("MR_Date"))
                    If _myDS.Tables(0).Rows(0)("Make_ID") <> "" Then
                        txtPreparedBy.Text = IIf(_myDS.Tables(0).Rows(0).IsNull("Make_Name"), _myDS.Tables(0).Rows(0)("Make_ID"), _myDS.Tables(0).Rows(0)("Make_Name"))
                        txtPreparedBy.ToolTip = _myDS.Tables(0).Rows(0)("Make_ID").ToString.ToLower()
                    End If

                    txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy}", _myDS.Tables(0).Rows(0)("Make_Date"))
                    txtRemarks.Text = _myDS.Tables(0).Rows(0)("Remarks")
                    txtPHFRef.Text = IIf(_myDS.Tables(0).Rows(0).IsNull("External_Ref_No1"), 0, _myDS.Tables(0).Rows(0)("External_Ref_No1"))
                    txtJobCode.Text = IIf(_myDS.Tables(0).Rows(0).IsNull("Job_Code"), "", _myDS.Tables(0).Rows(0)("Job_Code"))
                    txtProjectionCode.Text = IIf(_myDS.Tables(0).Rows(0).IsNull("Projection_Code"), "", _myDS.Tables(0).Rows(0)("Projection_Code"))
                    Me.fillDDL() 'should be after PHF value set

                    ddlRFTypeID.SelectedValue = IIf(_myDS.Tables(0).Rows(0).IsNull("Required_For_Type"), "C", _myDS.Tables(0).Rows(0)("Required_For_Type"))
                    txtSendingReason.Text = IIf(_myDS.Tables(0).Rows(0).IsNull("Sending_Reason"), "", _myDS.Tables(0).Rows(0)("Sending_Reason"))

                    Me.txtServiceID.Text = (_myDS.Tables(0).Rows(0)("Service_Name"))
                    Me.hdnServiceCode.Value = (_myDS.Tables(0).Rows(0)("Service_ID"))

                    If Me.txtPHFRef.Text.Trim.Length > 11 Then
                        ddlPurposeID.Items.Insert(0, New ListItem(_myDS.Tables(0).Rows(0)("Purpose_Name"), _myDS.Tables(0).Rows(0)("Purpose_ID")))

                        Me.ddlLink.Items.Clear()
                        Me.ddlLink.Items.Insert(0, New ListItem(_myDS.Tables(0).Rows(0)("Link_Site_Name"), _myDS.Tables(0).Rows(0)("PH_Link_Detail_ID")))

                        Me.ddlSite.Items.Clear()
                        Me.ddlSite.Items.Insert(0, New ListItem(CType(_myDS.Tables(0).Rows(0)("Link_Site_Name"), String).Substring(_myDS.Tables(0).Rows(0)("Link_Site_Name").IndexOf("-") + 4), _myDS.Tables(0).Rows(0)("To_Site_ID")))
                        Me.ddlSite.Items.Insert(0, New ListItem(CType(_myDS.Tables(0).Rows(0)("Link_Site_Name"), String).Substring(0, _myDS.Tables(0).Rows(0)("Link_Site_Name").IndexOf("-")), _myDS.Tables(0).Rows(0)("From_Site_ID")))
                        '_tempRow("Site_Name") = linkRow(0)("Link_Site_Name").Substring(linkRow(0)("Link_Site_Name").IndexOf("-") + 4)  'SiteName(1)
                    Else
                        Me.ddlPurposeID.SelectedValue = _myDS.Tables(0).Rows(0)("Purpose_ID")
                    End If

                    'ddlSendTo.Items.Insert(0, New ListItem(txtPreparedBy.Text, _myTable.Rows(0)("Make_ID")))

                    If _myDS.Tables(0).Rows(0)("Checked_By") <> "" Then
                        txtCheckedBy.Text = IIf(_myDS.Tables(0).Rows(0).IsNull("Checked_Name"), _myDS.Tables(0).Rows(0)("Checked_By"), _myDS.Tables(0).Rows(0)("Checked_Name"))
                        txtCheckedBy.ToolTip = _myDS.Tables(0).Rows(0)("Checked_By")
                        txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy}", _myDS.Tables(0).Rows(0)("Checked_Date"))
                        chkCheckedByApproved.Checked = True
                    End If

                    If _myDS.Tables(0).Rows(0)("Approved_By") <> "" Then
                        txtApprovedBy.Text = IIf(_myDS.Tables(0).Rows(0).IsNull("Approved_Name"), _myDS.Tables(0).Rows(0)("Approved_By"), _myDS.Tables(0).Rows(0)("Approved_Name"))
                        txtApprovedBy.ToolTip = _myDS.Tables(0).Rows(0)("Approved_By")
                        txtApprovedDate.Text = String.Format("{0:dd/MM/yyyy}", _myDS.Tables(0).Rows(0)("Approved_Date"))
                        chkApprovedByApproved.Checked = True
                    End If

                    If _myDS.Tables(0).Rows(0)("Verified_By") <> "" Then
                        txtVerifiedBy.Text = IIf(_myDS.Tables(0).Rows(0).IsNull("Verified_Name"), _myDS.Tables(0).Rows(0)("Verified_By"), _myDS.Tables(0).Rows(0)("Verified_Name"))
                        txtVerifiedBy.ToolTip = _myDS.Tables(0).Rows(0)("Verified_By")
                        txtVerifiedDate.Text = String.Format("{0:dd/MM/yyyy}", _myDS.Tables(0).Rows(0)("Verified_Date"))
                        chkVerifiedByApproved.Checked = True
                    End If

                    If _myDS.Tables(0).Rows(0)("Received_By") <> "" Then
                        txtReceivedBy.Text = IIf(_myDS.Tables(0).Rows(0).IsNull("Received_Name"), _myDS.Tables(0).Rows(0)("Received_By"), _myDS.Tables(0).Rows(0)("Received_Name"))
                        txtReceivedBy.ToolTip = _myDS.Tables(0).Rows(0)("Received_By")
                        txtReceivedDate.Text = String.Format("{0:dd/MM/yyyy}", _myDS.Tables(0).Rows(0)("Received_Date"))
                        chkReceivedByApproved.Checked = True
                    End If

                    Dim _myRequiredID As Integer ' used due to _myDs value changed
                    _myRequiredID = IIf(_myDS.Tables(0).Rows(0).IsNull("Required_For_ID"), "", _myDS.Tables(0).Rows(0)("Required_For_ID"))
                    ViewState("SentTo") = IIf(_myDS.Tables(0).Rows(0).IsNull("Sent_To"), "", _myDS.Tables(0).Rows(0)("Sent_To"))

                    fillddlRequiredID(ddlRFTypeID.SelectedValue, _myRequiredID)

                    If txtPHFRef.Text.Trim = "0" Then
                        Me.ddlLink.Visible = False
                        Me.rfvLink.Enabled = False
                        Me.lbtnPHLinkDetailID.Visible = False
                        ddlRFTypeID.Enabled = True
                        ddlRequiredID.Enabled = True
                        If ddlSite.Items.Count = 0 Then
                            RequiredIDChanged()
                        End If
                    Else
                        ddlRFTypeID.Enabled = False
                        ddlRequiredID.Enabled = False
                        Me.ddlLink.Visible = True
                        Me.rfvLink.Enabled = True
                        Me.lbtnPHLinkDetailID.Visible = True
                    End If

                    ViewState("RecFound") = "1"
                    txtTransactionID.ReadOnly = True
                    'RequiredIDChanged()
                    'fillDGMRRDetail()

                    'Me.fillGVMRRItem(_myDS.Tables(1))

                    'If txtApprovedBy.Text <> "" Then
                    'b/o Issue Note can be done after MRR Approvedby
                    fillDGMRRDetail2()

                    Return _myDS.Tables(1)
                    'End If
                Else
                    'ClientScript.RegisterStartupScript(Me.GetType, "alert6", "alert('The record does not exist!')", True)
                    Alert.Show("The record does not exist!")
                    'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('The record does not exist!')", True)
                    '    txtClear()
                End If
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Function

    'Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
    '    txtClear()
    'End Sub

    Private Sub ddlRFTypeID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlRFTypeID.SelectedIndexChanged
        fillddlRequiredID(ddlRFTypeID.SelectedValue, "")
        RequiredIDChanged()
    End Sub

    'Private Sub dgMRRDetail_ItemCommand(ByVal source As System.Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgMRRDetail.ItemCommand
    '    Dim _RetVal, _ReturnValue(), _LinkID As String
    '    Dim ddlItem As DropDownList
    '    'Dim ddlItem, ddlNature, ddlFromSite, ddlToSite As DropDownList
    '    Dim txtQuantity As TextBox
    '    Dim _dt As DataTable
    '    Dim rfvItem, rfvQuantity As RequiredFieldValidator
    '    'Dim rfvItem, rfvQuantity, rfvFromSite, rfvToSite As RequiredFieldValidator
    '    Dim revQuantity As RegularExpressionValidator
    '    Dim _row() As DataRow
    '    Dim i As Integer = 0
    '    Try

    '        If Me.txtPHFRef.Text.Trim.Length > 11 Then
    '            If Me.ddlSite.SelectedIndex = 0 Then
    '                _LinkID = Me.ddlSite.Items(1).Value
    '            Else
    '                _LinkID = Me.ddlSite.Items(0).Value
    '            End If

    '        Else ' old PHF
    '            _LinkID = Me.ddlLink.SelectedValue
    '        End If

    '        Select Case e.CommandName
    '            Case "Insert"
    '                'Read in the values of the TextBoxes
    '                ddlItem = e.Item.FindControl("Add_Item")
    '                'ddlNature = e.Item.FindControl("Add_Nature")
    '                'ddlFromSite = e.Item.FindControl("Add_FromSite")
    '                'ddlToSite = e.Item.FindControl("Add_ToSite")
    '                txtQuantity = e.Item.FindControl("Add_Quantity")

    '                rfvItem = e.Item.FindControl("rfvItem")
    '                rfvItem.Enabled = True
    '                rfvQuantity = e.Item.FindControl("rfvQuantity")
    '                rfvQuantity.Enabled = True
    '                revQuantity = e.Item.FindControl("revQuantity")
    '                revQuantity.Enabled = True

    '                'rfvFromSite = e.Item.FindControl("rfvFromSite")
    '                'rfvFromSite.Enabled = True
    '                'rfvToSite = e.Item.FindControl("rfvToSite")
    '                'rfvToSite.Enabled = True

    '                Page.Validate()
    '                If Page.IsValid = True Then
    '                    If txtQuantity.Text > 0 Then
    '                        lblerror.Text = ""
    '                    Else
    '                        lblerror.Text = "Quantity must be greater than 0."
    '                        Exit Sub
    '                    End If
    '                    ''
    '                    _dt = Session("MRRDetail")

    '                    ' to check the ITEM is already entered in the same MRR for same site & link
    '                    _row = _dt.Select("Item_ID='" & ddlItem.SelectedValue & "' And From_Site_ID=" & Me.ddlSite.SelectedValue & " And To_Site_ID=" & _LinkID)

    '                    If _row.Length = 1 Then
    '                        ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('Error: The item is already entered in this transaction!')", True)
    '                    End If

    '                    'For i = 0 To _dt.Rows.Count - 1
    '                    '    '' to check the ITEM is already entered in the same MRR for same site & link
    '                    '    If _dt.Rows(i)("Item_ID") = ddlItem.SelectedValue And _dt.Rows(i)("From_Site_ID") = Me.ddlSite.SelectedValue And _dt.Rows(i)("To_Site_ID") = _LinkID Then
    '                    '        'error
    '                    '        ' Response.Write("<Script Language=JavaScript>alert('Error: Item is already entered in this transaction!')</Script>")
    '                    '        ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('Error: The item is already entered in this transaction!')", True)
    '                    '        Exit For
    '                    '    End If
    '                    'Next

    '                    If _dt.Rows.Count < 1 Or _row.Length = 0 Then
    '                        _RetVal = _cls.Insert("INSERT INTO MRR_Detail1 (Transaction_ID, Item_ID,Quantity,Nature_ID,From_Site_ID,To_Site_ID) VALUES ('" & txtTransactionID.Text.Trim.ToUpper & "', '" & ddlItem.SelectedValue & "', '" & txtQuantity.Text.Trim & "', '" & Me.ddlNature.SelectedValue & "', '" & Me.ddlSite.SelectedValue & "', '" & _LinkID & "')")
    '                        _ReturnValue = _RetVal.Split(";")

    '                        If _ReturnValue(0) = "0" Then
    '                            lblerror.Text = _ReturnValue(1)
    '                        Else
    '                            'Rebind the DataGrid
    '                            dgMRRDetail.EditItemIndex = -1
    '                            fillDGMRRDetail() 'BindData()
    '                        End If
    '                    End If
    '                End If

    '            Case "Update"
    '                'ddlItem = e.Item.FindControl("Edit_Item")
    '                'ddlNature = e.Item.FindControl("Edit_Nature")
    '                'ddlFromSite = e.Item.FindControl("Edit_FromSite")
    '                'ddlToSite = e.Item.FindControl("Edit_ToSite")
    '                txtQuantity = e.Item.FindControl("Edit_Quantity")

    '                'rfvItem = e.Item.FindControl("rfvItemEdit")
    '                'rfvItem.Enabled = True
    '                rfvQuantity = e.Item.FindControl("rfvQuantityEdit")
    '                rfvQuantity.Enabled = True
    '                revQuantity = e.Item.FindControl("revQuantityEdit")
    '                revQuantity.Enabled = True
    '                'rfvFromSite = e.Item.FindControl("rfvFromSiteEdit")
    '                'rfvFromSite.Enabled = True
    '                'rfvToSite = e.Item.FindControl("rfvToSiteEdit")
    '                'rfvToSite.Enabled = True

    '                Page.Validate()
    '                If Page.IsValid = True Then
    '                    If txtQuantity.Text > 0 Then
    '                        lblerror.Text = ""
    '                    Else
    '                        lblerror.Text = "Quantity must be greater than 0."
    '                        Exit Sub
    '                    End If

    '                    _dt = Session("MRRDetail")

    '                    'For i = 0 To _dt.Rows.Count - 1
    '                    '    '' to check the ITEM is already entered in the same MRR for same site & link
    '                    '    If _dt.Rows(i)("Item_ID") = ddlItem.SelectedValue And _dt.Rows(i)("From_Site_ID") = Me.ddlSite.SelectedValue And _dt.Rows(i)("To_Site_ID") = Me.ddlLink.SelectedValue Then
    '                    '        If _dt.Rows(i)("UniqueID") <> ViewState("ItemUniqueID") Then
    '                    '            'error
    '                    '            ' Response.Write("<Script Language=JavaScript>alert('Error: Item is already entered in this transaction!')</Script>")
    '                    '            ClientScript.RegisterStartupScript(Me.GetType, "alert2", "alert('Error: Item is already entered in this transaction!')", True)
    '                    '            Exit For
    '                    '        End If
    '                    '    End If
    '                    'Next

    '                    'If _dt.Rows.Count < 1 Or i = _dt.Rows.Count Then ' No need of this check
    '                    '_RetVal = _cls.Insert("update MRR_detail1 set Item_ID = '" & ddlItem.SelectedValue & "', Quantity ='" & txtQuantity.Text.Trim & "', From_Site_ID ='" & Me.ddlSite.SelectedValue & "', To_Site_ID ='" & Me.ddlLink.SelectedValue & "', Nature_ID ='" & Me.ddlNature.SelectedValue & "' where ID = '" & ViewState("ItemUniqueID") & "'")

    '                    _RetVal = _cls.Insert("update MRR_detail1 set Quantity ='" & txtQuantity.Text.Trim & "', From_Site_ID ='" & Me.ddlSite.SelectedValue & "', To_Site_ID ='" & _LinkID & "', Nature_ID ='" & Me.ddlNature.SelectedValue & "' where ID = '" & ViewState("ItemUniqueID") & "'")
    '                    _ReturnValue = _RetVal.Split(";")

    '                    If _ReturnValue(0) = "0" Then
    '                        lblerror.Text = _ReturnValue(1)
    '                    Else
    '                        'Rebind the DataGrid
    '                        dgMRRDetail.ShowFooter = True
    '                        dgMRRDetail.EditItemIndex = -1
    '                        fillDGMRRDetail() 'BindData()
    '                    End If
    '                    'End If
    '                End If

    '            Case "Cancel"
    '                dgMRRDetail.ShowFooter = True
    '                dgMRRDetail.EditItemIndex = -1
    '                fillDGMRRDetail()

    '            Case "Edit"

    '                '     lblerror.Text = CType(e.Item.FindControl("ItID"), HiddenField).Value
    '                '    lblerror.Text = lblerror.Text & CType(e.Item.FindControl("ItName"), HiddenField).Value
    '                ViewState("ItemUniqueID") = CType(dgMRRDetail.DataKeys(e.Item.ItemIndex), Integer)
    '                dgMRRDetail.ShowFooter = False
    '                dgMRRDetail.EditItemIndex = e.Item.ItemIndex
    '                fillDGMRRDetail()

    '            Case "Delete"
    '                ViewState("ItemUniqueID") = CType(dgMRRDetail.DataKeys(e.Item.ItemIndex), Integer)
    '                _RetVal = _cls.Insert("Delete From MRR_detail1 where ID = '" & ViewState("ItemUniqueID") & "'")
    '                _ReturnValue = _RetVal.Split(";")

    '                If _ReturnValue(0) = "0" Then
    '                    lblerror.Text = _ReturnValue(1)
    '                Else
    '                    'Response.Write("<Script Language=JavaScript>alert('The record has been deleted permanently.')</Script>")
    '                    ClientScript.RegisterStartupScript(Me.GetType, "alert3", "alert('The record has been deleted permanently!')", True)
    '                End If

    '                dgMRRDetail.ShowFooter = True
    '                dgMRRDetail.EditItemIndex = -1
    '                fillDGMRRDetail()
    '        End Select

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub

    Private Sub dgMRRDetail2_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgMRRDetail2.ItemCommand
        Dim _FormID As LinkButton
        Dim _IssueRef As String
        Try
            _IssueRef = CType(dgMRRDetail2.DataKeys(e.Item.ItemIndex), String)
            _FormID = e.Item.FindControl("btnDocument")

            'Response.Write("<Script Language=JavaScript>window.open('issue.aspx?TransactionID=" & _IssueRef & "&FormID=" & _FormID.Text & "')</Script>")
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.open('issue.aspx?TransactionID=" & _IssueRef & "&FormID=" & _FormID.Text & "')", True)

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    'Private Sub btnBack_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBack.Click
    '    ' Response.Write("<Script Language=JavaScript>window.location.href ='javascript:history.go(-1)' </Script>")
    'End Sub

    Private Sub ddlRequiredID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlRequiredID.SelectedIndexChanged
        RequiredIDChanged()
    End Sub

    Private Sub RequiredIDChanged()
        fillddlSite()

        If ViewState("RecFound") = "1" Then
            'fillDGMRRDetail()
            fillGVItem()
        End If
    End Sub

    Private Sub lbtnPHFRef_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbtnPHFRef.Click
        'ViewState("click") = ViewState("click") + 1

        If Me.txtPHFRef.Text.Trim.Length > 11 Then 'if new PHF
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString(), "window.open('../../PMS/Transactions/ProjectHandover.aspx?OperationMode=Edit&PHTransactionID=" & Me.txtPHFRef.Text & "&UserID=" & User.Identity.Name & "')", True)
            'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel20, Me.GetType(), "click", "window.open('ProjectHandover.aspx?OperationMode=Edit&ProjectHandoverID=" & ViewState("PHID") & "')", True)
        Else ' if Old PHF
            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString(), "window.open('https://" & Request.Url.Host & "/phforminprocess.jsp?PHFRef=" & txtPHFRef.Text & "')", True)
        End If
    End Sub

    Private Sub lbtnPHLinkDetailID_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbtnPHLinkDetailID.Click
        'ViewState("click") = ViewState("click") + 1
        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString(), "window.open('../../PMS/Transactions/ProjectHandoverLinkDetail.aspx?OperationMode=Edit&PHLinkDetailID=" & Me.ddlLink.SelectedValue & "&PHTransactionID=" & Me.txtPHFRef.Text & "&UserID=" & User.Identity.Name & "')", True)
        'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel454, Me.GetType(), "click1", "window.open('ProjectHandoverLinkDetail.aspx?OperationMode=Edit&PHLinkDetailID=" & Me.ddlLinkDetailID.SelectedValue & "&PHTransactionID=" & Me.txtPHTransactionID.Text & "')", True)
    End Sub

    Protected Sub txtPHFRef_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPHFRef.TextChanged
        PHFRefChanged()
    End Sub

    Private Sub PHFRefChanged()
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _dt As DataTable
        Dim _ds As DataSet
        Try
            Me.lblerror.Text = ""
            Me.ddlRequiredID.Items.Clear()
            Me.ddlSite.Items.Clear()
            Me.ddlLink.Items.Clear()
            Me.ddlRFTypeID.Enabled = False
            Me.ddlRequiredID.Enabled = False
            Me.chkAutoFillItem.Enabled = True
            '  Me.gvItemDetail.ShowFooter = True
            Me.lbtnPHLinkDetailID.Visible = True
            ddlLink.Visible = True
            Me.rfvLink.Enabled = True

            If txtPHFRef.Text.Trim = "0" Then ' Select or Not Applicable'
                fillDDL()
                Me.ddlLink.AutoPostBack = False
                Me.ddlRFTypeID.Enabled = True
                Me.ddlRequiredID.Enabled = True
                Me.lbtnPHLinkDetailID.Visible = False
                ddlLink.Visible = False
                Me.rfvLink.Enabled = False

            ElseIf txtPHFRef.Text.Trim.Length > 11 Then ' for New PHF
                Me.chkAutoFillItem.Enabled = False
                Me.ddlLink.AutoPostBack = True
                '     Me.gvItemDetail.ShowFooter = False

                param.Add("Transaction_ID")
                paramValues.Add(txtPHFRef.Text.Trim)

                _ds = _cls.FillDataSet("SP_PROJECT_HANDOVER_GET_STARTUP_DATA", param, paramValues)

                If _ds.Tables(0).Rows.Count > 0 Then
                    If _ds.Tables(0).Rows(0)("Status_ID") = 3 Then
                        'error if the PHF is cancelled
                        lblerror.Text = "The " & Me.txtPHFRef.Text & " is cancelled!"
                        Me.txtPHFRef.Text = ""
                        Exit Sub
                    End If

                    'If _ds.Tables(0).Rows(0)("Purpose_ID") = 3 Or _ds.Tables(0).Rows(0)("Purpose_ID") = 1 Or _ds.Tables(0).Rows(0)("Purpose_ID") = 7 Or _ds.Tables(0).Rows(0)("Purpose_ID") = 12 Or _ds.Tables(0).Rows(0)("Purpose_ID") = 6 Or _ds.Tables(0).Rows(0)("Purpose_ID") = 21 Or _ds.Tables(0).Rows(0)("Purpose_ID") = 11 Then ' Trouble shooting
                    If _ds.Tables(0).Rows(0).IsNull("Approved3_By_ID") And _ds.Tables(0).Rows(0).IsNull("Approved5_By_ID") And _ds.Tables(0).Rows(0).IsNull("Approved6_By_ID") And _ds.Tables(0).Rows(0).IsNull("Approved13_By_ID") And _ds.Tables(0).Rows(0).IsNull("Approved1_By_ID") Then
                        Me.lblerror.Text = "The " & Me.txtPHFRef.Text & " is not yet Approved 1/3/5/6/13!"
                        Me.txtPHFRef.Text = ""
                        Exit Sub
                    End If
                    'Else 'other than above purposes 
                    '    If _ds.Tables(0).Rows(0).IsNull("Approved11_By_ID") Then
                    '        Me.lblerror.Text = "The " & Me.txtPHFRef.Text & " is not yet Approved 11!"
                    '        Me.txtPHFRef.Text = ""
                    '        Exit Sub
                    '    End If
                    'End If


                    If _ds.Tables(1).Rows.Count = 0 Then
                        'error No service available 
                        Me.lblerror.Visible = True
                        Me.lblerror.Text = "No Service data found for " & Me.txtPHFRef.Text & "; Causes the PHF isn't Approved finally OR it's cancelled OR No Service is entered in the PHF!"
                        Me.txtPHFRef.Text = ""
                        Exit Sub
                    End If

                    If _ds.Tables(2).Rows.Count = 0 Then
                        'error No Link available 
                        Me.lblerror.Visible = True
                        Me.lblerror.Text = "No Link data found for " & Me.txtPHFRef.Text & "; Causes Link detail is Not Approved by OPS/OPT/NOC OR Link detail is cancelled OR No Link detail is entered in the PHF!"
                        Me.txtPHFRef.Text = ""
                        Exit Sub
                    End If

                    Me.lblerror.Text = ""
                    Me.fillDDL()
                    Me.ddlRFTypeID.SelectedValue = "C"
                    Me.ddlRequiredID.Items.Clear()
                    Me.ddlRequiredID.Items.Insert(0, New ListItem(_ds.Tables(0).Rows(0)("Customer_Name"), _ds.Tables(0).Rows(0)("Customer_ID")))

                    Me.ddlPurposeID.Items.Clear()
                    Me.ddlPurposeID.Items.Insert(0, New ListItem(_ds.Tables(0).Rows(0)("Purpose_Name"), _ds.Tables(0).Rows(0)("Purpose_ID")))
                    'Me.fillddlServiceID(_ds.Tables(1), False)
                    Me.txtServiceID.Text = _ds.Tables(1).Rows(0)("Name")
                    Me.hdnServiceCode.Value = _ds.Tables(1).Rows(0)("ID")

                    Session("LinkDS" & Me.txtPHFRef.Text) = _ds
                    fillddlLink()
                    LinkChanged()
                Else
                    lblerror.Text = "No PHF data found for " & Me.txtPHFRef.Text & "!"
                    Me.txtPHFRef.Text = ""
                    Exit Sub
                End If

            ElseIf txtPHFRef.Text.Trim.Length > 0 Then  'for Old PHF
                Me.ddlLink.AutoPostBack = False

                _dt = _cls.QueryTable("select CP.CustomerID ID,CP.CustomerName Name from CustomerProfile CP Inner Join FormAutomation.dbo.PHFormNSG1 P On CP.CustomerName = P.CustomerName Where P.PHFID='" & txtPHFRef.Text.Trim & "' AND P.Status NOT IN ('Cancelled') AND ((P.ApprovedBy5 NOT IN ('') OR (P.Purpose = 'Trouble Shooting' AND (P.ApprovedBy7 NOT IN ('') OR P.ApprovedBy9 NOT IN ('') OR P.ApprovedBy8 NOT IN ('')))))")

                If _dt.Rows.Count > 0 Then
                    fillDDL()
                    ddlRFTypeID.SelectedValue = "C"
                    ddlRequiredID.Items.Clear()
                    ddlRequiredID.Items.Insert(0, New ListItem(_dt.Rows(0)("Name"), _dt.Rows(0)("ID")))
                    RequiredIDChanged()
                Else
                    lblerror.Text = "The entered PHF ID must be active and approved by CEO or approved by OPS/OPT/NOC in case of trouble shooting!"
                    Exit Sub
                End If
            Else
                lblerror.Text = "Invalid PHF Ref. " & Me.txtPHFRef.Text & "!"
                Me.txtPHFRef.Text = ""
                Exit Sub
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Protected Sub fillddlLink()
        If Me.txtPHFRef.Text.Trim.Length > 11 Then ' for New PHF
            Dim _dv As DataView
            Dim serviceRow() As DataRow = CType(Session("LinkDS" & Me.txtPHFRef.Text), DataSet).Tables(1).Select("ID=" & Me.hdnServiceCode.Value)
            _dv = CType(Session("LinkDS" & Me.txtPHFRef.Text), DataSet).Tables(2).DefaultView
            _dv.RowFilter = "PH_Service_Detail_ID =" & serviceRow(0)("PH_Service_Detail_ID")

            Me.ddlLink.DataSource = _dv
            Me.ddlLink.DataTextField = "Link_Site_Name"
            Me.ddlLink.DataValueField = "PH_Link_Detail_ID"
            Me.ddlLink.DataBind()
            ' Me.ddlLink.Items.Insert(0, New ListItem(" --- Select ---", "0"))

            Me.ddlSite.Items.Clear()
            'Else
            '    If Not Me.ckbAllItems.Checked = True Then
            '        Session("DTItem") = Nothing

            '        If ViewState("RecFound") = "1" Then
            '            fillGVItem()
            '            '     fillDGMRRDetail()
            '        End If
            '    End If

        End If
    End Sub

    Protected Sub ddlLink_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlLink.SelectedIndexChanged
        LinkChanged()
    End Sub

    Private Sub LinkChanged()

        'If Me.ddlLink.SelectedIndex = 0 Then ' if select 'Select' then do nothing
        '    Exit Sub
        'End If

        If Me.txtPHFRef.Text.Trim.Length > 11 Then ' for New PHF
            Dim _dt As New DataTable
            Dim _tempRow As DataRow

            _dt.Columns.Add(New DataColumn("Site_ID", (22).GetType()))
            _dt.Columns.Add(New DataColumn("Site_name", "".GetType()))

            Dim linkRow() As DataRow = CType(Session("LinkDS" & Me.txtPHFRef.Text), DataSet).Tables(2).Select("PH_Link_Detail_ID=" & Me.ddlLink.SelectedValue)

            _tempRow = _dt.NewRow
            _tempRow("Site_ID") = linkRow(0)("From_Site_ID")
            _tempRow("Site_Name") = linkRow(0)("Link_Site_Name").Substring(0, linkRow(0)("Link_Site_Name").IndexOf("-")) 'SiteName(0)
            _dt.Rows.InsertAt(_tempRow, 1)

            _tempRow = _dt.NewRow
            _tempRow("Site_ID") = linkRow(0)("To_Site_ID")
            _tempRow("Site_Name") = linkRow(0)("Link_Site_Name").Substring(linkRow(0)("Link_Site_Name").IndexOf("-") + 4)  'SiteName(1)
            _dt.Rows.InsertAt(_tempRow, 1)

            Me.ddlSite.DataSource = _dt
            Me.ddlSite.DataTextField = "Site_Name"
            Me.ddlSite.DataValueField = "Site_ID"
            Me.ddlSite.DataBind()

        End If
    End Sub

    Protected Sub gvItemDetail_DataBound(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvItemDetail.DataBound
        If Me.gvItemDetail.Rows.Count > 0 And Me.gvItemDetail.Columns(0).Visible = True Then
            btnDeleteItem.Visible = True
        Else
            btnDeleteItem.Visible = False
        End If
        If txtPHFRef.Text.Trim = "0" Or String.IsNullOrEmpty(txtPHFRef.Text) Then
            Me.gvItemDetail.Columns(12).Visible = False
        Else
            Me.gvItemDetail.Columns(12).Visible = True
        End If
    End Sub

    Protected Sub gvItemDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvItemDetail.RowCommand
        Dim dt As DataTable
        Dim index As Integer = 0

        If e.CommandName.Equals("Add") Then
            Dim txtItem As TextBox = DirectCast(Me.gvItemDetail.FooterRow.FindControl("txtitem"), TextBox)
            Dim hdnItem As HiddenField = DirectCast(Me.gvItemDetail.FooterRow.FindControl("hdnItemCode"), HiddenField)
            'Dim ddlItem As DropDownList = DirectCast(Me.gvItemDetail.FooterRow.FindControl("ddlItemAdd"), DropDownList)
            Dim rfvItem As RequiredFieldValidator = DirectCast(Me.gvItemDetail.FooterRow.FindControl("rfvItemAdd"), RequiredFieldValidator)
            rfvItem.Enabled = True

            Dim txtItemQuantity As TextBox = DirectCast(Me.gvItemDetail.FooterRow.FindControl("txtItemQuantityAdd"), TextBox)
            Dim rfvItemQuantity As RequiredFieldValidator = DirectCast(Me.gvItemDetail.FooterRow.FindControl("rfvItemQuantityAdd"), RequiredFieldValidator)
            '  Dim revItemQuantity As RegularExpressionValidator = DirectCast(Me.gvItemDetail.FooterRow.FindControl("revItemQuantityAdd"), RegularExpressionValidator)
            ' revItemQuantity.Enabled = True
            rfvItemQuantity.Enabled = True

            If IsItemValid(hdnItem.Value) = False Then
                Me.lblerror.Text = "The item does not exist in the inventory!"
                Exit Sub
            End If

            Page.Validate()
            If Page.IsValid = True Then
                dt = CType(Session(Me.txtTransactionID.Text & "MRR"), DataTable)
                Dim dr As DataRow = dt.NewRow()
                'set data into row

                If dt.Rows.Count = 0 Then
                    dr("SNO") = 1
                Else
                    dr("SNO") = dt.Rows(dt.Rows.Count - 1)("SNO") + 1
                End If
                dr("UniqueID") = 0
                dr("Item_ID") = hdnItem.Value
                dr("Item_Name") = txtItem.Text.Trim
                dr("Quantity") = CDbl(txtItemQuantity.Text.Trim)
                dr("Nature_ID") = ddlNature.SelectedValue
                dr("Nature") = ddlNature.SelectedItem.ToString
                dr("From_Site_ID") = ddlSite.SelectedValue
                dr("From_Site_Name") = ddlSite.SelectedItem.ToString

                If Me.txtPHFRef.Text.Trim.Length > 11 Then ' for New PHF
                    If Me.ddlSite.SelectedIndex = 0 Then
                        dr("To_Site_ID") = Me.ddlSite.Items(1).Value
                        dr("To_Site_Name") = Me.ddlSite.Items(1).Text
                    Else
                        dr("To_Site_ID") = Me.ddlSite.Items(0).Value
                        dr("To_Site_Name") = Me.ddlSite.Items(0).Text
                    End If
                Else
                    dr("To_Site_ID") = Me.ddlLink.SelectedValue
                    dr("To_Site_Name") = Me.ddlLink.SelectedItem.ToString
                End If

                'add row into dt
                dt.Rows.Add(dr)
                dt.AcceptChanges()

                Session(Me.txtTransactionID.Text & "MRR") = dt

                Me.gvItemDetail.DataSource = dt
                Me.gvItemDetail.Columns(3).Visible = True
                Me.gvItemDetail.Columns(6).Visible = True
                Me.gvItemDetail.Columns(7).Visible = True
                Me.gvItemDetail.Columns(9).Visible = True
                Me.gvItemDetail.Columns(11).Visible = True
                Me.gvItemDetail.DataBind()
                Me.gvItemDetail.Columns(3).Visible = False
                Me.gvItemDetail.Columns(6).Visible = False
                Me.gvItemDetail.Columns(7).Visible = False
                Me.gvItemDetail.Columns(9).Visible = False
                Me.gvItemDetail.Columns(11).Visible = False

                If dt.Rows.Count > 0 Then
                    Me.txtPHFRef.Enabled = False
                    Me.ddlRFTypeID.Enabled = False
                    Me.ddlRequiredID.Enabled = False
                    'Me.ddlServiceID.Enabled = False
                    Me.txtServiceID.ReadOnly = True
                    Me.ddlSite.Enabled = False
                    Me.ddlLink.Enabled = False
                    Me.ddlNature.Enabled = False
                    Me.btnAddItem.Visible = False
                    Me.chkAutoFillItem.Enabled = False
                    Me.txtTransactionID.ReadOnly = True
                End If
            End If
        End If

    End Sub

    'Protected Sub gvItemDetail_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvItemDetail.RowDeleting
    '    Dim dt As DataTable

    '    dt = Session(Me.txtTransactionID.Text & "MRR")
    '    dt.Rows(e.RowIndex).Delete() 'Find(SNO).Delete()
    '    dt.AcceptChanges()

    '    Session(Me.txtTransactionID.Text & "MRR") = dt

    '    'If dt.Rows.Count = 0 Then
    '    '    Me.gvItemDetail.Rows(0).Visible = False
    '    '    Me.gvItemDetail.Rows(0).Controls.Clear()
    '    '    Me.gvItemDetail.Rows(0).Cells.Clear()
    '    'Else
    '    Me.gvItemDetail.DataSource = dt
    '    Me.gvItemDetail.Columns(3).Visible = True
    '    Me.gvItemDetail.Columns(6).Visible = True
    '    Me.gvItemDetail.Columns(7).Visible = True
    '    Me.gvItemDetail.Columns(9).Visible = True
    '    Me.gvItemDetail.Columns(11).Visible = True
    '    Me.gvItemDetail.DataBind()
    '    Me.gvItemDetail.Columns(3).Visible = False
    '    Me.gvItemDetail.Columns(6).Visible = False
    '    Me.gvItemDetail.Columns(7).Visible = False
    '    Me.gvItemDetail.Columns(9).Visible = False
    '    Me.gvItemDetail.Columns(11).Visible = False
    '    'End If

    '    If dt.Rows.Count = 0 Then
    '        Me.txtPHFRef.Enabled = True
    '        Me.ddlRFTypeID.Enabled = False
    '        Me.ddlRequiredID.Enabled = False
    '        Me.ddlServiceID.Enabled = True
    '        Me.ddlSite.Enabled = True
    '        Me.ddlLink.Enabled = True
    '        Me.ddlNature.Enabled = True
    '        Me.btnAddItem.Visible = True
    '        Me.chkAutoFillItem.Enabled = True
    '        Me.txtTransactionID.ReadOnly = True
    '    End If
    'End Sub

    Protected Sub btnDeleteItems_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDeleteItem.Click
        Dim dt As DataTable = Session(Me.txtTransactionID.Text & "MRR")
        Dim idx As Integer = 0

        For Each row As GridViewRow In Me.gvItemDetail.Rows
            Dim chkDelete As CheckBox = CType(row.FindControl("chkDeleteItem"), CheckBox)
            If chkDelete.Checked = True Then
                dt.Rows(row.RowIndex + idx).Delete()
                dt.AcceptChanges()
                idx -= 1
            End If
        Next


        Session(Me.txtTransactionID.Text & "MRR") = dt

        Me.gvItemDetail.DataSource = dt
        Me.gvItemDetail.Columns(3).Visible = True
        Me.gvItemDetail.Columns(6).Visible = True
        Me.gvItemDetail.Columns(7).Visible = True
        Me.gvItemDetail.Columns(9).Visible = True
        Me.gvItemDetail.Columns(11).Visible = True
        Me.gvItemDetail.DataBind()
        Me.gvItemDetail.Columns(3).Visible = False
        Me.gvItemDetail.Columns(6).Visible = False
        Me.gvItemDetail.Columns(7).Visible = False
        Me.gvItemDetail.Columns(9).Visible = False
        Me.gvItemDetail.Columns(11).Visible = False

        If dt.Rows.Count = 0 Then
            Me.txtPHFRef.Enabled = True
            Me.ddlRFTypeID.Enabled = True
            Me.ddlRequiredID.Enabled = True
            'Me.ddlServiceID.Enabled = True
            Me.txtServiceID.ReadOnly = False
            Me.ddlSite.Enabled = True
            Me.ddlLink.Enabled = True
            Me.ddlNature.Enabled = True
            Me.btnAddItem.Visible = True
            Me.chkAutoFillItem.Enabled = True
            Me.txtTransactionID.ReadOnly = True
        End If
    End Sub

    Public Sub txtitem_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim footerIndex As Integer = Me.gvItemDetail.Controls(0).Controls.Count - 1
            Dim hdnItemCode As HiddenField
            Dim lblMeasurementUnit As Label
            hdnItemCode = CType(Me.gvItemDetail.Controls(0).Controls(footerIndex).FindControl("hdnItemCode"), HiddenField)
            lblMeasurementUnit = CType(Me.gvItemDetail.Controls(0).Controls(footerIndex).FindControl("lblMeasurementUnit"), Label)
            Dim ItemID As String = CType(sender, TextBox).Text.Substring(CType(sender, TextBox).Text.IndexOf("-- ") + 2).Trim

            If ItemID <> "" Then
                If IsItemValid(ItemID) Then
                    hdnItemCode.Value = ItemID.Trim.ToUpper
                    Dim _ds As DataSet = objMRR.GetItemData(ItemID.Trim.ToUpper)
                    If _ds IsNot Nothing Then
                        lblMeasurementUnit.Text = _ds.Tables(0).Rows(0)("Measurement_Type")
                    End If

                    Me.lblerror.Text = ""
                Else
                    Me.lblerror.Text = "The item does not exist in the inventory!"
                    hdnItemCode.Value = "000"
                    Exit Sub
                End If
            End If

            'If IsItemValid(Item, ItemID) Then
            '    '    If txtIssueRef.Text.Trim.ToUpper.StartsWith("ISS") Then
            '    '        _objDataDetail.ItemPriceByIssueRef(Me.txtIssueRef.Text.Trim.ToUpper, ItemID, price)
            '    '    End If
            '    hdnItemCode.Value = ItemID
            '    '    txtUnitPrice.Text = String.Format("{0:F2}", price)
            '    '    Me.lblerror.Text = ""
            'Else
            '    Me.lblerror.Text = "The item does not exist in the inventory!"
            '    Exit Sub
            'End If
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
        'Dim dr As DataRow
        'If foundRows.Length <= 0 Then
        '    Return False
        'Else
        '    dr = foundRows(0)
        '    ItemID = dr.Item("Item_ID")
        '    ' hdn()
        '    Return True
        'End If
    End Function

    <WebMethod()> _
    <Script.Services.ScriptMethod()> _
  Public Shared Function GetItemList( _
  ByVal prefixText As String, _
  ByVal count As Integer) As String()
        Dim dt As DataTable
        Dim dv As DataView

        Dim suggestions As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("DTItem")

        If dt Is Nothing Then
            Dim _obj As New MRR_Detail
            dt = _obj.GetItemAllData().Tables(0)
            HttpContext.Current.Session("DTItem") = dt
        End If

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = "Item_Name like  '%" & prefixText & "%' OR Item_ID Like '%" & prefixText & "%'"
            dv.Sort = "Item_Name Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Item_Name") + " ---  " + dvr.Item("Item_ID"), dvr.Item("Item_ID")))
                    indx += 1
                End If
            Next
        End If
        Return suggestions.ToArray()
    End Function

    <WebMethod()> _
   <Script.Services.ScriptMethod()> _
Public Shared Function GetServiceList( _
ByVal prefixText As String, _
ByVal count As Integer) As String()
        Dim dt As DataTable
        Dim dv As DataView
        Dim suggestionss As List(Of String) = New List(Of String)
        dt = HttpContext.Current.Session("ServiceByCategory")

        If Not dt Is Nothing Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = "Name like  '%" & prefixText & "%' OR Cost_Centre_Code Like '%" & prefixText & "%'"
            dv.Sort = "Name Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then
                    suggestionss.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Name") + "  ---  " + dvr.Item("Cost_Centre_Code"), dvr.Item("Service_ID")))
                    indx += 1
                End If

            Next
        End If
        Return suggestionss.ToArray()
    End Function

    Protected Sub txtServiceID_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtServiceID.TextChanged
        Try

            Dim Service As String = CType(sender, TextBox).Text.Substring(0, CType(sender, TextBox).Text.IndexOf(" -")).Trim()

            If Service <> "" Then
                If IsServiceValid(Service) Then
                    Me.lblerror.Text = ""
                    fillddlLink() 'in case of PHF
                Else
                    Me.lblerror.Text = "The Service/Cost Centre does not exist in the inventory!"
                    Me.hdnServiceCode.Value = "000"
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            Me.lblerror.Text = ex.ToString
        End Try

    End Sub

    Function IsServiceValid(ByVal Service As String) As Boolean
        Dim dt As DataTable
        dt = HttpContext.Current.Session("ServiceByCategory")

        Dim foundRows As DataRow() = dt.Select("Name like '" & Service & "%'", "", DataViewRowState.OriginalRows)

        If foundRows.Length <= 0 Then
            Return False
        Else
            Me.hdnServiceCode.Value = foundRows(0)("Service_ID")
            Return True
        End If
    End Function

#End Region
End Class
