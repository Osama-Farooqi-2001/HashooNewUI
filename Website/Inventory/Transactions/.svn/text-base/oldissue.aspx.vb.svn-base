Imports System.Data.SqlClient
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL
Imports System.Data
'Imports System.Web.Mail
'Imports System.Net.Mail.MailMessage


Partial Class Inventory_Transactions_oldissue
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _myDs As DataSet
    Private _myCnn As SqlConnection
    Private _myTrans As SqlTransaction
    Private _cls As clsSetup
    Private _objDataDetail As Issue_Detail
    Dim IssueFormID As Integer = 161
#End Region



#Region " Procedure "

    Private Sub setDefaults()
        '   ddlMRRRef.Enabled = True
        txtPreparedBy.Text = Session("UserName")
        txtPreparedBy.ToolTip = Session("UserName")
        txtCheckedBy.Text = Session("UserName")
        txtCheckedBy.ToolTip = Session("UserName")
        txtIssueDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        txtPreparedDate.Text() = String.Format("{0:dd/MM/yyyy}", Date.Today)
        txtCheckedDate.Text() = String.Format("{0:dd/MM/yyyy}", Date.Today)
        txtTransactionID.ReadOnly = False
    End Sub

    Private Sub fillDDL()
        _myDs = _cls.Query("select Service_ID ID , Name from setup_Service_master order by 2 ; select purpose_id 'ID',Name from setup_Purpose_master order by 2 ; SELECT Form_ID, Name From INVENTORY_setup_form_master WHERE (Type = 5) and Form_ID in (select Form_ID from INVENTORY_setup_group_detail where Group_ID IN (Select Group_ID from INVENTORY_setup_assign_user_group where User_ID='" & User.Identity.Name & "')) ; select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master order by 2 ")

        fillddlServiceID()
        fillddlPurposeID()
        fillddlDocumentID()
        fillddlWarehouseID()
        fillDDLSendTo()
        fillddlIssueType()

    End Sub

    Private Sub setInputEnabled(ByVal _value As Boolean)
        ddlDocumentID.Enabled = _value
        ddlWarehouseID.Enabled = _value
        dgIssueDetail.Columns(0).Visible = _value
        dgIssueDetail.Columns(1).Visible = _value
        dgIssueDetail.ShowFooter = _value

        txtIssueDate.Enabled = _value
        txtPreparedBy.ReadOnly = True
        txtPreparedDate.ReadOnly = True
        txtReceivedBy.ReadOnly = True
        txtReceivedDate.ReadOnly = True
        txtCheckedBy.ReadOnly = True
        txtCheckedDate.ReadOnly = True
        chkReceivedByApproved.Enabled = False
        chkCheckedByApproved.Enabled = True
        lblerror.Text = ""

        '''''
        revIssueDate.Enabled = False
        revTransactionID.Enabled = False
        revPreparedDate.Enabled = False
        rfvPreparedDate.Enabled = False
        rfvSendTo.Enabled = False
        rfvDocumentID.Enabled = False
        rfvMRRRef.Enabled = False
        rfvIssueID.Enabled = False
        rfvIssueTypeID.Enabled = False
        rfvIssueDate.Enabled = False
        rfvPHFRef.Enabled = False
        rfvTransactionID.Enabled = False
        rfvWarehouseID.Enabled = False
        rfvPreparedBy.Enabled = False
        rfvSendTo.Enabled = False
        rfvPurposeID.Enabled = False
        rfvServiceID.Enabled = False
        rfvReceiptRef.Enabled = False

    End Sub

    Private Sub sendMail()
        'Dim _Mail As New MailMessage
        'Try
        '    _Mail.From = Session("UserID") & "@comstar.com.pk"
        '    _Mail.To = ddlSendTo.SelectedValue & "@comstar.com.pk"
        '    _Mail.BodyFormat = MailFormat.Html
        '    _Mail.Priority = MailPriority.Normal
        '    _Mail.Subject = "Old Issue No. " & txtTransactionID.Text & " Arrived"
        '    _Mail.Body = "Issue Form Transaction No." & txtTransactionID.Text & " arrived into your account for necessary action." & "<br> Web site: <a href=http://cdns.comstar.com.pk> cdns.comstar.com.pk</a> <br><br><i>Note: This is a system generated email.</i>"
        '    SmtpMail.SmtpServer = "192.168.1.7"
        '    SmtpMail.Send(_Mail)  ' no need to send mail b/o Prepared by & Checked By will be same of OLD ISSUE

        'Catch ex As Exception
        '    lblerror.Text = ex.ToString
        'End Try
    End Sub

    Private Sub fillddlIssueType()

        Dim _myTable As DataTable
        Try
            AppUtility.setConfig()
            _myTable = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Tables(0)
            ddlIssueTypeID.DataSource = _myTable
            ddlIssueTypeID.DataMember = _myTable.TableName
            ddlIssueTypeID.DataTextField = "Name"
            ddlIssueTypeID.DataValueField = "id"
            ddlIssueTypeID.SelectedValue = "C"
            ddlIssueTypeID.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlIssueID(ByVal _IssueTypeID As String, ByVal _ID As String)
        Dim _dt As DataTable
        Dim _sqlWhere As String = ""
        Try
            Select Case _IssueTypeID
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

            ddlIssueID.DataSource = _dt
            ddlIssueID.DataMember = _dt.TableName
            ddlIssueID.DataTextField = "Name"
            ddlIssueID.DataValueField = "ID"
            ddlIssueID.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlDocumentID()
        Try
            ddlDocumentID.DataSource = _myDs.Tables(2)
            ddlDocumentID.DataMember = _myDs.Tables(2).TableName
            ddlDocumentID.DataTextField = "Name"
            ddlDocumentID.DataValueField = "Form_id"
            '    ddlDocumentID.SelectedIndex = 0
            ddlDocumentID.DataBind()
            DocumentIDChanged()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlWarehouseID()
        Try
            ddlWarehouseID.DataSource = _myDs.Tables(3)
            ddlWarehouseID.DataMember = _myDs.Tables(3).TableName
            ddlWarehouseID.DataTextField = "Name"
            ddlWarehouseID.DataValueField = "id"
            ddlWarehouseID.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlPurposeID()
        Try
            ddlPurposeID.DataSource = _myDs.Tables(1)
            ddlPurposeID.DataMember = _myDs.Tables(1).TableName
            ddlPurposeID.DataTextField = "Name"
            ddlPurposeID.DataValueField = "Id"
            ddlPurposeID.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlServiceID()
        Try

            ddlServiceID.DataSource = _myDs.Tables(0)
            ddlServiceID.DataMember = _myDs.Tables(0).TableName
            ddlServiceID.DataTextField = "Name"
            ddlServiceID.DataValueField = "ID"
            ddlServiceID.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillDDLSendTo()
        Dim _listItem As New ListItem
        Try
            ddlSendTo.Items.Clear()
            ddlSendTo.Items.Insert(0, New ListItem(txtPreparedBy.Text, User.Identity.Name))
            ddlSendTo.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillDGIssueDetail()
        ' Dim _ds, _dsStatus As DataSet
        Dim _myTable As DataTable
        Try
            dgIssueDetail.Visible = True
            _myTable = _cls.QueryTable("Select r.ID 'UniqueID' , r.Item_ID,i.Name 'Item Name' ,r.Serial_No,r.Quantity,i.Measurement_Type,r.Nature_ID,N.Nature 'Nature',r.Type,r.Status 'Status',r.Status 'Status_ID',From_Site_ID,To_Site_ID,(s1.Site_Name+' '+c1.City_Name) 'From_Site',(s2.Site_Name+' '+c2.City_Name) 'To_Site' from issue_Detail r,INVENTORY_setup_item_master i,setup_Nature_Master N,setup_site_master s1,setup_site_master s2, setup_City_Master C1,setup_City_Master C2 where s1.City_ID=c1.City_ID and s2.City_ID=c2.City_ID and (r.From_Site_ID=s1.Site_ID and r.To_Site_ID=s2.Site_ID) and r.Nature_ID=N.Nature_ID and r.Item_ID = i.Item_ID and r.Transaction_ID ='" & txtTransactionID.Text & "' order by i.Name,r.Serial_No")

            ddlIssueTypeID.Enabled = False
            If _myTable.Rows.Count > 0 Then
                txtMRRRef.Enabled = False
                ddlIssueID.Enabled = False
                txtPHFRef.Enabled = False
                ddlPurposeID.Enabled = False
                ddlServiceID.Enabled = False
                ddlWarehouseID.Enabled = False
                btnAddItem.Visible = False

                'to generate Serial No to view in grid 
                _myTable.Columns.Add("SNo")

                For a As Integer = 0 To _myTable.Rows.Count - 1
                    _myTable.Rows(a)("SNo") = a + 1
                Next

            Else
                btnAddItem.Visible = True
                txtMRRRef.Enabled = True
                ddlWarehouseID.Enabled = True
                If txtMRRRef.Text.Trim = "0" Then
                    ddlIssueID.Enabled = True
                    txtPHFRef.Enabled = True
                    ddlPurposeID.Enabled = True
                    ddlServiceID.Enabled = True
                End If
            End If

            dgIssueDetail.DataSource = _myTable
            dgIssueDetail.DataMember = _myTable.TableName
            dgIssueDetail.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Function fillddlItemStatus() As DataTable
        Try
            If Session("ItemStatus") Is Nothing Then
                Dim _ds As New DataSet
                _ds.ReadXml(Request.PhysicalApplicationPath & "Inventory\xml\ItemStatus.xml")

                Session("ItemStatus") = _ds
            End If

            Return CType(Session("ItemStatus"), DataSet).Tables(0)

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Function

    Function fillddlItemID() As DataTable
        ' calling in datagrid
        Dim _myTable As DataTable
        Try
            If txtMRRRef.Text.Trim = "0" Then
                '' show all items
                If Session("Items") Is Nothing Then
                    _myTable = _cls.QueryTable("select Item_ID ID,Name from INVENTORY_setup_Item_master order by 2")
                    Session("Items") = _myTable
                End If
                _myTable = Session("Items")

            Else
                'show only MRR items
                If Session("DSMRRDetail1") Is Nothing Then
                    _myTable = _cls.QueryTable("select distinct M.Item_ID 'ID',I.Name from MRR_Detail1 m,INVENTORY_setup_item_master i where M.Item_ID=I.Item_ID And M.Transaction_ID='" & txtMRRRef.Text.Trim & "' Order by i.Name")
                    Session("DSMRRDetail1") = _myTable
                End If
                _myTable = CType(Session("DSMRRDetail1"), DataTable)
            End If

            Return _myTable
        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Function

    Function fillddlSite(ByVal _SiteID As String) As DataTable
        Dim _myTable As DataTable
        Try
            If txtMRRRef.Text.Trim = "0" Then
                '' show all items

                If Session(Me.txtTransactionID.Text & "DTSite") Is Nothing Then
                    _myTable = _cls.QueryTable("Select s.Site_ID,s.Site_Name+' '+c.City_Name 'Site_Name' from setup_site_master s, setup_city_master c where s.City_ID=c.City_ID and s.Main_Type='" & ddlIssueTypeID.SelectedValue & "' and s.Main_ID='" & ddlIssueID.SelectedValue & "' order by 2")

                    Session(Me.txtTransactionID.Text & "DTSite") = _myTable
                End If

                _myTable = Session(Me.txtTransactionID.Text & "DTSite")

            Else
                'show only MRR's sites

                If _SiteID = "From_Site_ID" Then
                    If Session(Me.txtTransactionID.Text & "DTFromSite") Is Nothing Then
                        _myTable = _cls.QueryTable("select DISTINCT S.Site_ID,(S.Site_Name+' '+C.City_Name) 'Site_Name' from setup_Site_master S,setup_City_Master C where S.City_ID=C.City_ID And S.Site_ID IN (select " & _SiteID & " from MRR_Detail1 where Transaction_ID='" & Me.txtMRRRef.Text.Trim & "') order by 2")

                        Session(Me.txtTransactionID.Text & "DTFromSite") = _myTable
                    End If
                    _myTable = Session(Me.txtTransactionID.Text & "DTFromSite")

                ElseIf _SiteID = "To_Site_ID" Then
                    If Session(Me.txtTransactionID.Text & "DTToSite") Is Nothing Then
                        _myTable = _cls.QueryTable("select DISTINCT S.Site_ID,(S.Site_Name+' '+C.City_Name) 'Site_Name' from setup_Site_master S,setup_City_Master C where S.City_ID=C.City_ID And S.Site_ID IN (select " & _SiteID & " from MRR_Detail1 where Transaction_ID='" & Me.txtMRRRef.Text.Trim & "') order by 2")

                        Session(Me.txtTransactionID.Text & "DTToSite") = _myTable
                    End If
                    _myTable = Session(Me.txtTransactionID.Text & "DTToSite")

                End If
            End If

            Return _myTable

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Function

    Function fillddlNatureID() As DataTable
        ' calling in datagrid
        Dim _myTable As DataTable
        Try

            If Session("DSNature") Is Nothing Then
                _myTable = _cls.QueryTable("select D.Nature_ID,N.Nature from setup_form_detail D,setup_Nature_master N where D.Nature_ID = N.Nature_ID and D.Form_ID='" & ddlDocumentID.SelectedValue & "' order by 2")

                Session("DSNature") = _myTable
            End If

            Return CType(Session("DSNature"), DataTable)

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Function

    Function fillddlItemType() As DataTable

        If Session("ItemType") Is Nothing Then
            Dim _dt As New DataTable
            Dim _row As DataRow
            _dt.Columns.Add("Type_ID")
            _dt.Columns.Add("Type")

            _row = _dt.NewRow
            _row("Type_ID") = "I"
            _row("Type") = "Imported"
            _dt.Rows.InsertAt(_row, 0)

            _row = _dt.NewRow
            _row("Type_ID") = "L"
            _row("Type") = "Local"
            _dt.Rows.InsertAt(_row, 0)

            Session("ItemType") = _dt
        End If

        Return CType(Session("ItemType"), DataTable)

    End Function

    Private Sub txtClear()
        txtTransactionID.ReadOnly = False
        txtTransactionID.Text = ""
        ddlDocumentID.SelectedIndex = 0
        txtMRRRef.Text = ""
        txtReceiptRef.Text = ""
        txtPHFRef.Text = ""
        ddlIssueID.SelectedIndex = 0
        ddlIssueTypeID.SelectedValue = "C"
        ddlWarehouseID.SelectedIndex = 0
        ddlServiceID.SelectedIndex = 0
        ddlPurposeID.SelectedIndex = 0
        ddlSendTo.SelectedIndex = 0
        txtSendingReason.Text = ""
        txtCheckedDate.Text = ""
        lblerror.Text = ""
        'ViewState("RecFound") <>  "1"

        rfvReceiptRef.Enabled = False
        rfvMRRRef.Enabled = False
        setDefaults()

        dgIssueDetail.ShowFooter = True
        dgIssueDetail.EditItemIndex = -1
        dgIssueDetail.DataSource = Nothing
        dgIssueDetail.DataBind()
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
        _cls = New clsSetup
        _objDataDetail = New Issue_Detail
        Dim i As Integer
        Dim _myTable As DataTable = Nothing
        Me.btnBack.Attributes.Add("onClick", "NavigatePage()")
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
                    _myTable = CType(Session("InventoryUserRights"), DataTable)
                    blnLogin = True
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
                '    _myTable = CType(Session("InventoryUserRightsAlternate"), DataTable)
                '    blnLogin = True
                'End If
                If blnLogin = False Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If

                'setInputEnabled(False)
                'If ViewState("QueryString") = "" Then
                '    If HttpContext.Current.Session("DSFinancialDate") Is Nothing = False Then
                '        Dim _dtTemp As DataTable = CType(HttpContext.Current.Session("DSFinancialDate"), DataTable)
                '        If System.DateTime.Today.ToShortDateString() > CDate(_dtTemp.Rows(0)("End_Date")) Then
                '            Response.Write("<Script Language=JavaScript>alert('New transaction is not allowed, because financial year has already end! Please start new financial year balance process.')</Script>")
                '            Response.Write("<Script Language=JavaScript>window.location.href='../default.aspx'</Script>")
                '        End If
                '    Else
                '        Response.Write("<Script Language=JavaScript>window.location.href='../default.aspx'</Script>")
                '    End If

                '    btnReset.Visible = True
                '    txtClear()
                '    ViewState("RecFound") = "0"

                '    For i = 0 To _myTable.Rows.Count - 1
                '        If _myTable.Rows(i)("Type") = "Issue" And _myTable.Rows(i)("Group_Type_ID") = "1" Then   '' 1=Prepared By
                '            'checking any one Issue Form having Prepared by rights
                '            'ViewState("FormID") = _ds.Tables(0).Rows(i)("Form_ID")
                '            setDefaults()
                '            setInputEnabled(True)
                '            Me.txtMRRRef.Enabled = True
                '            fillDDL()
                '            ddlIssueTypeID.Enabled = False
                '            ddlIssueID.Enabled = False
                '            ' ddlSendTo.Items.Insert(0, New ListItem(txtPreparedBy.Text, User.Identity.Name))
                '            ddlSendTo.selectedvalue = User.Identity.Name
                '            Exit For
                '        End If
                '    Next
                'Else
                '    txtTransactionID.Text = ViewState("QueryString")
                '    txtTransactionID.ReadOnly = True
                '    ddlSendTo.Enabled = True
                '    btnSave.Visible = True
                '    btnReset.Visible = False

                '    For i = 0 To _myTable.Rows.Count - 1
                '        If _myTable.Rows(i)("Description") = Convert.ToString(Request.QueryString("FormId")) Then
                '            'checking Form Description 
                '            'ViewState("FormID") = _ds.Tables(0).Rows(i)("Form_ID")
                '            fillDDL()
                '            fillData()
                '            ddlSendTo.selectedvalue = User.Identity.Name
                '            ''Input allowed only in Pending Transactions
                '            If ViewState("SentTo") <> User.Identity.Name Then
                '                Exit For
                '            End If

                '            If _myTable.Rows(i)("Group_Type_ID") = "1" And txtPreparedBy.ToolTip = Session("UserName") Then
                '                If txtCheckedBy.Text = "" Then   '' 1=Prepared By
                '                    setInputEnabled(True)
                '                    'Else
                '                    '    ddlSendTo.Enabled = False
                '                    '    btnSave.Visible = False
                '                End If
                '                ' Exit For

                '            ElseIf _myTable.Rows(i)("Group_Type_ID") = "2" Then                           '' 2=Checked By
                '                If txtCheckedBy.Text = "" Then
                '                    txtCheckedBy.Text = Session("UserName")
                '                    txtCheckedBy.ToolTip = Session("UserName")
                '                    txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                '                    chkCheckedByApproved.Enabled = True
                '                    'Else
                '                    '    ddlSendTo.Enabled = False
                '                    '    btnSave.Visible = False
                '                End If
                '                'Exit For

                '            ElseIf _myTable.Rows(i)("Group_Type_ID") = "3" Then '' 3=Approved By (Received By)
                '                If txtReceivedBy.Text = "" Then
                '                    txtReceivedBy.Text = Session("UserName")
                '                    txtReceivedBy.ToolTip = Session("UserName")
                '                    txtReceivedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                '                    chkReceivedByApproved.Enabled = True
                '                End If
                '                'Exit For

                '            ElseIf _myTable.Rows(i)("Group_Type_ID") = "5" Then '' 5=View
                '                'ddlSendTo.Enabled = False
                '                'btnSave.Visible = False
                '                'Exit For
                '            End If
                '        End If
                '    Next

                'If txtCheckedBy.Text.Trim.Length > 0 And chkCheckedByApproved.Checked Then
                '    ddlSendTo.Enabled = False
                '    btnSave.Visible = False
                'End If
                'End If

                setInputEnabled(False)
                If ViewState("QueryString") = "" Then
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

                    btnReset.Visible = True
                    txtClear()
                    ViewState("RecFound") = "0"
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), IssueFormID, "CanPrepare") Then
                        setDefaults()
                        setInputEnabled(True)
                        Me.txtMRRRef.Enabled = True
                        fillDDL()
                        ddlIssueTypeID.Enabled = False
                        ddlIssueID.Enabled = False
                        Me.ddlSendTo.SelectedValue = User.Identity.Name
                    End If

                Else
                    txtTransactionID.Text = ViewState("QueryString")
                    txtTransactionID.ReadOnly = True
                    ddlSendTo.Enabled = True
                    btnSave.Visible = True
                    btnReset.Visible = False

                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), IssueFormID) Then
                        Dim rows() As DataRow
                        rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + IssueFormID.ToString())
                        fillDDL()
                        Me.ddlSendTo.SelectedValue = User.Identity.Name
                        fillData()
                        ''Input allowed only in Pending Transactions
                        If ViewState("SentTo") <> User.Identity.Name Then
                            setInputEnabled(False)
                            Exit Sub
                        End If

                        If UtilityMethods.IsRightAllowed(rows(0), "CanPrepare") And txtPreparedBy.ToolTip = Session("UserName") Then
                            '
                            If txtCheckedBy.Text = "" Then   '' 1=Prepared By
                                setInputEnabled(True)
                                'Else
                                '    ddlSendTo.Enabled = False
                                '    btnSave.Visible = False
                            End If
                        End If
                        If UtilityMethods.IsRightAllowed(rows(0), "CanCheck") Then                           '' 2=Checked By
                            If txtCheckedBy.Text = "" Then
                                txtCheckedBy.Text = Session("UserName")
                                txtCheckedBy.ToolTip = Session("UserName")
                                txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                                setInputEnabled(True)
                                chkCheckedByApproved.Enabled = True
                                'Else
                                '    ddlSendTo.Enabled = False
                                '    btnSave.Visible = False
                            End If
                        End If
                        If UtilityMethods.IsRightAllowed(rows(0), "CanApprove1") Then '' 3=Approved By (Received By)
                            If txtReceivedBy.Text = "" Then
                                txtReceivedBy.Text = Session("UserName")
                                txtReceivedBy.ToolTip = Session("UserName")
                                txtReceivedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                                chkReceivedByApproved.Enabled = True
                            End If
                        End If
                        'If UtilityMethods.IsRightAllowed(rows(0), "CanView") Then '' 5=View
                        '    'ddlSendTo.Enabled = True
                        '    'btnSave.Visible = True
                        '    'Exit For
                        'End If

                    End If

                    'If i = _myTable.Rows.Count Then
                    '    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, System.Guid.NewGuid().ToString(), "<Script Language=JavaScript>window.location.href='../default.aspx'</Script>", False)
                    '    'Response.Write("<Script Language=JavaScript>window.location.href='default.aspx'</Script>")
                    '    'Web.UI.ScriptManager.RegisterStartupScript(updatepanel1, Me.GetType(), "click", "window.location.href='default.aspx'", True) 'for Rights= (Checkedby & Approvedby & nothing)
                    'End If
                End If
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try

    End Sub

    Private Sub btnAddItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddItem.Click
        Dim _ReturnValue(), _issDate(), _RetVal, _ActivityType As String
        Dim _myTable As DataTable
        Try
            revTransactionID.Enabled = False
            rfvTransactionID.Enabled = False
            rfvDocumentID.Enabled = True
            rfvIssueDate.Enabled = True
            revIssueDate.Enabled = True
            rfvWarehouseID.Enabled = True
            rfvIssueTypeID.Enabled = True
            rfvIssueID.Enabled = True
            rfvPreparedBy.Enabled = True
            rfvPreparedDate.Enabled = True
            revPreparedDate.Enabled = True
            rfvPurposeID.Enabled = True
            rfvServiceID.Enabled = True
            rfvMRRRef.Enabled = True
            rfvPHFRef.Enabled = True
            rfvSendTo.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then
                _issDate = txtIssueDate.Text.Split("/")
                _issDate(0) = _issDate(2) & "-" & _issDate(1) & "-" & _issDate(0)

                If ViewState("RecFound") = "0" Then
                    Me.txtSendingReason.Text = Me.txtSendingReason.Text.Replace("'", "''")

                    _myTable = _cls.QueryTable("Select (Max(Right(Year(Start_Date), 2))+ Right(Year(Max(End_Date)), 2)) Year from SETUP_FINANCIAL_YEAR_MASTER")
                    Dim strYear As String = _myTable.Rows(0)(0)

                    '_myTable = _cls.QueryTable("Select SUBSTRING(CONVERT(VARCHAR,10001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,5,4)) END)),2,4) Transaction_ID From Issue_Master where left(Transaction_ID, 4) = '" & strYear & "'")
                    _myTable = _cls.QueryTable("Select SUBSTRING(CONVERT(VARCHAR,100001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,8,5)) END)),2,5) Transaction_ID From Issue_Master where SUBSTRING(Transaction_ID, 4, 4) = '" & strYear & "'")

                    If _myTable.Rows.Count > 0 Then
                        '   txtTransactionID.Text = strYear & _myTable.Rows(0)("Transaction_ID")
                        txtTransactionID.Text = "ISS" & strYear & _myTable.Rows(0)("Transaction_ID")
                        txtTransactionID.ReadOnly = True
                    End If

                    _RetVal = _cls.Insert("Insert Into Issue_master (Transaction_ID,Source_Ref_No,External_Ref_No1,External_Ref_No2,Issue_Date,Document_ID,Issue_Type,Issue_ID,Warehouse_ID,Purpose_ID,Service_ID, Make_ID, Make_Date,Sent_To,Sent_By,Sending_Reason) Values ('" & txtTransactionID.Text.Trim.ToUpper & "', '" & Me.txtReceiptRef.Text.Trim.ToUpper & "', '" & Me.txtMRRRef.Text.Trim.ToUpper & "', '" & Me.txtPHFRef.Text.Trim.ToUpper & "', '" & _issDate(0) & "', '" & ddlDocumentID.SelectedValue & "', '" & ddlIssueTypeID.SelectedValue & "', '" & ddlIssueID.SelectedValue & "', '" & ddlWarehouseID.SelectedValue & "', '" & ddlPurposeID.SelectedValue & "', '" & ddlServiceID.SelectedValue & "', '" & User.Identity.Name & "', getdate(), '" & ddlSendTo.SelectedValue & "','" & User.Identity.Name & "','" & txtSendingReason.Text & "')")

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                        Exit Sub
                    Else
                        _ActivityType = "Insert"
                        'saving User Activity Log
                        _RetVal = _cls.Insert("Insert Into INVENTORY_Setup_user_Activity_Detail (User_ID,Form_ID,Activity_Type,Activity_Date,Transaction_ID) values ('" & User.Identity.Name & "', '" & ddlDocumentID.SelectedValue & "','" & _ActivityType & "', getdate(), '" & txtTransactionID.Text.Trim.ToUpper & "')")
                        _ReturnValue = _RetVal.Split(";")

                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                        Else
                            lblerror.Text = ""
                        End If
                        ViewState("RecFound") = "1"
                    End If
                End If
                fillDGIssueDetail()
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _insert As Boolean = False
        Dim _myTable As DataTable
        Dim _ReturnValue(), _issDate(), _RetVal, _ActivityType As String
        _myCnn = New SqlConnection(Connections.INVENTORY)
        Try
            'revTransactionID.Enabled = True
            rfvTransactionID.Enabled = True
            rfvDocumentID.Enabled = True
            rfvIssueDate.Enabled = True
            revIssueDate.Enabled = True
            rfvWarehouseID.Enabled = True
            rfvIssueTypeID.Enabled = True
            rfvIssueID.Enabled = True
            rfvPreparedBy.Enabled = True
            rfvPreparedDate.Enabled = True
            revPreparedDate.Enabled = True
            rfvPurposeID.Enabled = True
            rfvServiceID.Enabled = True
            rfvMRRRef.Enabled = True
            rfvPHFRef.Enabled = True
            rfvSendTo.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then

                _issDate = txtIssueDate.Text.Split("/")
                _issDate(0) = _issDate(2) & "-" & _issDate(1) & "-" & _issDate(0)

                If ViewState("RecFound") = "1" Then
                    _myCnn.Open()
                    _myTrans = _myCnn.BeginTransaction
                    Me.txtSendingReason.Text = Me.txtSendingReason.Text.Replace("'", "''")

                    If txtPreparedBy.ToolTip = Session("UserName") Then
                        _RetVal = _cls.Insert(_myCnn, _myTrans, "update Issue_master set Source_Ref_No='" & Me.txtReceiptRef.Text.Trim.ToUpper & "',External_Ref_No1='" & Me.txtMRRRef.Text.Trim.ToUpper & "',External_Ref_No2='" & Me.txtPHFRef.Text.Trim.ToUpper & "',Issue_Date='" & _issDate(0) & "',Document_ID='" & ddlDocumentID.SelectedValue & "',Issue_Type='" & ddlIssueTypeID.SelectedValue & "',Issue_ID='" & ddlIssueID.SelectedValue & "',Warehouse_ID='" & ddlWarehouseID.SelectedValue & "',Purpose_ID='" & ddlPurposeID.SelectedValue & "',Service_ID='" & ddlServiceID.SelectedValue & "', Edit_By='" & User.Identity.Name & "', Edit_Date= getdate(),Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & txtSendingReason.Text & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                        _insert = True
                        _ActivityType = "Edit"
                    End If

                    If chkReceivedByApproved.Checked = True And txtReceivedBy.ToolTip = Session("UserName") Then
                        _RetVal = _cls.Insert(_myCnn, _myTrans, "update issue_master set Received_By='" & User.Identity.Name & "',Received_Date= getdate(),Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & txtSendingReason.Text & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                        _insert = True
                        _ActivityType = "ReceivedBy"

                    ElseIf chkCheckedByApproved.Checked = True And txtCheckedBy.ToolTip = Session("UserName") Then
                        'Fetch data of Issue Detail to save into Current Balance & get matched data from Current Balance
                        _myTable = _cls.QueryTable(_myCnn, _myTrans, "Select Count(0) from issue_detail Where Transaction_ID = '" & txtTransactionID.Text.Trim & "'")

                        If _myTable.Rows(0)(0) = 0 Then
                            Me.lblerror.Text = "Error: No item available in this transaction!"
                            'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('Error: The item is not available in this transaction!')", True)
                            'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('Error: The item is not available in this transaction!')", True)
                            _insert = False
                            Exit Sub
                        Else
                            _RetVal = _cls.Insert(_myCnn, _myTrans, "update issue_master set Source_Ref_No='" & txtReceiptRef.Text.Trim.ToUpper & "',External_Ref_No1='" & txtMRRRef.Text.Trim.ToUpper & "',External_Ref_No2='" & txtPHFRef.Text.Trim.ToUpper & "',Issue_Date='" & _issDate(0) & "',Document_ID='" & ddlDocumentID.SelectedValue & "',Issue_Type='" & ddlIssueTypeID.SelectedValue & "',Issue_ID='" & ddlIssueID.SelectedValue & "',Warehouse_ID='" & ddlWarehouseID.SelectedValue & "',Purpose_ID='" & ddlPurposeID.SelectedValue & "',Service_ID='" & ddlServiceID.SelectedValue & "', Edit_By='" & User.Identity.Name & "', Edit_Date= getdate(),Checked_By='" & User.Identity.Name & "',Checked_Date=getdate(),Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & txtSendingReason.Text & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                            _insert = True
                            _ActivityType = "CheckedBy"
                        End If
                    End If

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                        _myTrans.Rollback()
                    Else
                        _myTrans.Commit()
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, System.Guid.NewGuid().ToString(), "alert('" & _ReturnValue(1) & "')", True)
                        'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                        ' sendMail()

                        If _insert = True Then
                            'saving User Activity Log
                            _RetVal = _cls.Insert("Insert Into INVENTORY_Setup_user_Activity_Detail (User_ID,Form_ID,Activity_Type,Activity_Date,Transaction_ID) values ('" & User.Identity.Name & "', '" & ddlDocumentID.SelectedValue & "','" & _ActivityType & "', getdate(), '" & txtTransactionID.Text.Trim.ToUpper & "')")
                            _ReturnValue = _RetVal.Split(";")

                            If _ReturnValue(0) = "0" Then
                                lblerror.Text = _ReturnValue(1)
                            Else
                                lblerror.Text = ""
                            End If
                        End If

                        '' if prepared by then blank form otherwise go back to transaction status
                        If ViewState("QueryString") = "" Then
                            'Response.Write("<Script Language=JavaScript>window.location.href='default.aspx'</Script>")
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, System.Guid.NewGuid().ToString(), "window.location.href='issuelist.aspx'", True)
                            ' sendMail()
                        Else
                            'Response.Write("<Script Language=JavaScript>window.location.href='transactionstatus.aspx?update=1'</Script>")
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, System.Guid.NewGuid().ToString(), "window.location.href='issuelist.aspx'", True)
                            'sendMail()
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

    'Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
    '    fillData()
    'End Sub

    Private Sub fillData()
        Dim _myTable As DataTable
        Try
            'revTransactionID.Enabled = True
            rfvTransactionID.Enabled = True
            Page.Validate()
            If Page.IsValid = True Then

                _myTable = _cls.QueryTable("select r.Source_Ref_No,r.external_ref_No1,r.external_ref_No2 ,convert(varchar,r.Issue_Date,103) 'Issue_Date' ,r.Document_ID,r.Issue_Type,r.Issue_ID,r.Warehouse_ID,r.Service_ID,r.Purpose_ID,(SEPM1.First_Name + ' ' + ISNULL(NULLIF(SEPM1.Middle_Name, '') + ' ', '') + '' + SEPM1.Last_Name) 'Make_Name',r.Make_ID,convert(varchar,r.Make_Date,103) Make_Date,r.Sending_Reason,(SEPM2.First_Name + ' ' + ISNULL(NULLIF(SEPM2.Middle_Name, '') + ' ', '') + '' + SEPM2.Last_Name) 'Received_Name',r.Received_By,convert(varchar,r.Received_Date,103) Received_Date,(SEPM3.First_Name + ' ' + ISNULL(NULLIF(SEPM3.Middle_Name, '') + ' ', '') + '' + SEPM3.Last_Name) 'Checked_Name',r.Checked_By,convert(varchar,r.Checked_Date,103) Checked_Date,r.Sent_To from Issue_master r Left Outer Join setup_employee_personal_master SEPM1 On SEPM1.User_ID=r.Make_ID Left Outer Join setup_employee_personal_master SEPM2 On SEPM2.User_ID=r.Received_By Left Outer Join setup_employee_personal_master SEPM3 On SEPM3.User_ID=r.Checked_By where r.Transaction_id='" & txtTransactionID.Text.Trim & "'")

                If _myTable.Rows.Count > 0 Then
                    ddlDocumentID.SelectedValue = IIf(_myTable.Rows(0).IsNull("document_ID"), 1, _myTable.Rows(0)("document_ID"))
                    txtIssueDate.Text = _myTable.Rows(0)("Issue_Date")

                    If _myTable.Rows(0)("Make_ID") <> "" Then
                        txtPreparedBy.Text = IIf(_myTable.Rows(0).IsNull("Make_Name"), _myTable.Rows(0)("Make_ID"), _myTable.Rows(0)("Make_Name"))
                        txtPreparedDate.Text = _myTable.Rows(0)("Make_Date")
                        txtPreparedBy.ToolTip = _myTable.Rows(0)("Make_Date")
                    End If

                    If _myTable.Rows(0)("Received_By") <> "" Then
                        txtReceivedBy.Text = IIf(_myTable.Rows(0).IsNull("Received_Name"), _myTable.Rows(0)("Received_By"), _myTable.Rows(0)("Received_Name"))
                        txtReceivedDate.Text = _myTable.Rows(0)("Received_Date")
                        txtReceivedDate.ToolTip = _myTable.Rows(0)("Received_Date")
                        chkReceivedByApproved.Checked = True
                    End If

                    If _myTable.Rows(0)("Checked_By") <> "" Then
                        txtCheckedBy.Text = IIf(_myTable.Rows(0).IsNull("Checked_Name"), _myTable.Rows(0)("Checked_By"), _myTable.Rows(0)("Checked_Name"))
                        txtCheckedBy.ToolTip = IIf(_myTable.Rows(0).IsNull("Checked_Name"), _myTable.Rows(0)("Checked_By"), _myTable.Rows(0)("Checked_Name"))
                        txtCheckedDate.Text = _myTable.Rows(0)("Checked_Date")
                        chkCheckedByApproved.Checked = True
                    End If

                    txtSendingReason.Text = IIf(_myTable.Rows(0).IsNull("Sending_Reason"), "", _myTable.Rows(0)("Sending_Reason"))
                    ddlWarehouseID.SelectedValue = IIf(_myTable.Rows(0).IsNull("warehouse_id"), "", _myTable.Rows(0)("warehouse_id"))
                    txtReceiptRef.Text = IIf(_myTable.Rows(0).IsNull("Source_Ref_No"), "", _myTable.Rows(0)("Source_Ref_No"))
                    txtMRRRef.Text = IIf(_myTable.Rows(0).IsNull("External_Ref_No1"), 0, _myTable.Rows(0)("External_Ref_No1"))
                    txtPHFRef.Text = IIf(_myTable.Rows(0).IsNull("External_Ref_No2"), 0, _myTable.Rows(0)("External_Ref_No2"))
                    ddlIssueTypeID.SelectedValue = IIf(_myTable.Rows(0).IsNull("Issue_Type"), "C", _myTable.Rows(0)("Issue_Type"))
                    ddlServiceID.SelectedValue = IIf(_myTable.Rows(0).IsNull("Service_ID"), 1, _myTable.Rows(0)("Service_ID"))
                    ddlPurposeID.SelectedValue = IIf(_myTable.Rows(0).IsNull("Purpose_ID"), 1, _myTable.Rows(0)("Purpose_ID"))
                    ViewState("SentTo") = IIf(_myTable.Rows(0).IsNull("Sent_To"), "", _myTable.Rows(0)("Sent_To"))

                    ddlSendTo.Items.Insert(0, New ListItem(txtPreparedBy.Text, _myTable.Rows(0)("Make_ID")))

                    'If ddlMRRRef.SelectedValue = "" Then
                    '    ' it's required when external ref no not exist in DDLMRRREF 
                    '    ddlMRRRef.Items.Add(_myDs.Tables(0).Rows(0)("External_Ref_No1"))
                    '    ddlMRRRef.SelectedValue = _myDs.Tables(0).Rows(0)("External_Ref_No1")
                    'End If

                    'If ddlPHFRef.SelectedValue = 0 Then
                    '    ' it's required when external ref no not exist in DDLphfREF 
                    '    ddlPHFRef.Items.Add(_myDs.Tables(0).Rows(0)("External_Ref_No2"))
                    '    ddlPHFRef.SelectedValue = _myDs.Tables(0).Rows(0)("External_Ref_No2")
                    'End If

                    'If ddlReceiptRef.SelectedValue = "" Then
                    '    ' it's required when SOURCE ref no not exist in ddlReceiptRef 
                    '    ddlReceiptRef.Items.Add(_myDs.Tables(0).Rows(0)("Source_Ref_No"))
                    '    ddlReceiptRef.SelectedValue = _myDs.Tables(0).Rows(0)("Source_Ref_No")
                    'End If

                    Dim _myIssueID As Integer ' used due to _myDs value changed
                    _myIssueID = IIf(_myTable.Rows(0).IsNull("Issue_ID"), "", _myTable.Rows(0)("Issue_ID"))

                    fillddlIssueID(ddlIssueTypeID.SelectedValue, _myIssueID)

                    ddlIssueTypeID.Enabled = False
                    If txtMRRRef.Text.Trim = "0" Then
                        ddlIssueID.Enabled = True
                        txtPHFRef.Enabled = True
                        ddlServiceID.Enabled = True
                        ddlPurposeID.Enabled = True
                    Else
                        ddlIssueID.Enabled = False
                        txtPHFRef.Enabled = False
                        ddlServiceID.Enabled = False
                        ddlPurposeID.Enabled = False
                    End If

                    DocumentIDChanged()
                    ViewState("RecFound") = "1"
                    txtTransactionID.ReadOnly = True
                    fillDGIssueDetail()
                Else

                    ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, System.Guid.NewGuid().ToString(), "alert('The record does not exist!')", True)
                    'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('The record does not exist!')", True)
                    '   txtClear()
                End If
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub

    Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
        txtClear()
    End Sub

    Private Sub ddlIssueTypeID_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlIssueTypeID.SelectedIndexChanged
        fillddlIssueID(ddlIssueTypeID.SelectedValue, "")
        IssueIDChanged()
    End Sub

    Private Sub dgIssueDetail_ItemCommand(ByVal source As System.Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgIssueDetail.ItemCommand
        Dim _RetVal, _ReturnValue() As String
        Dim ddlItem, ddlType, ddlNature, ddlStatus, ddlFromSite, ddlToSite As DropDownList
        Dim txtSerialNo, txtQuantity As TextBox
        Dim rfvItem, rfvQuantity, rfvFromSite, rfvToSite As RequiredFieldValidator
        Dim revQuantity As RegularExpressionValidator
        Dim _myTable As DataTable
        '_myCnn = New SqlConnection(System.Configuration.ConfigurationManager.AppSettings("SQLConnectionStringInventory"))

        Try
            Select Case e.CommandName
                Case "Insert"
                    'Read in the values of the TextBoxes
                    ddlItem = e.Item.FindControl("Add_Item")
                    ddlNature = e.Item.FindControl("Add_Nature")
                    ddlStatus = e.Item.FindControl("Add_Status")
                    ddlFromSite = e.Item.FindControl("Add_FromSite")
                    ddlToSite = e.Item.FindControl("Add_ToSite")
                    txtSerialNo = e.Item.FindControl("Add_SerialNo")
                    txtQuantity = e.Item.FindControl("Add_Quantity")
                    ddlType = e.Item.FindControl("Add_Type")

                    rfvItem = e.Item.FindControl("rfvItem")
                    rfvItem.Enabled = True
                    rfvQuantity = e.Item.FindControl("rfvQuantity")
                    rfvQuantity.Enabled = True
                    rfvFromSite = e.Item.FindControl("rfvFromSite")
                    rfvFromSite.Enabled = True
                    rfvToSite = e.Item.FindControl("rfvToSite")
                    rfvToSite.Enabled = True
                    revQuantity = e.Item.FindControl("revQuantity")
                    revQuantity.Enabled = True

                    Page.Validate()
                    If Page.IsValid = True Then
                        If txtQuantity.Text > 0 Then
                            lblerror.Text = ""
                        Else
                            lblerror.Text = "Quantity must be greater than 0."
                            Exit Sub
                        End If

                        If txtSerialNo.Text.Trim.Length > 0 Then
                            txtQuantity.Text = 1 ' it's because Serial No. item must have 1 quantity

                            ' to check already exist Serial No. in same Issue Transaction
                            _myTable = _objDataDetail.SelectCountRecord(Me.txtTransactionID.Text.Trim, ddlItem.SelectedValue, txtSerialNo.Text.Trim, 0)

                            If _myTable.Rows(0)(0) > 0 Then
                                Me.lblerror.Text = "Error: The item already exists in this transaction!"
                                Exit Sub
                            End If
                        End If

                        _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim.ToUpper
                        _objDataDetail.ItemID = ddlItem.SelectedValue
                        _objDataDetail.SerialNo = txtSerialNo.Text.Trim
                        _objDataDetail.Quantity = txtQuantity.Text.Trim
                        _objDataDetail.FromSiteID = ddlFromSite.SelectedValue
                        _objDataDetail.ToSiteID = ddlToSite.SelectedValue
                        _objDataDetail.NatureID = ddlNature.SelectedValue
                        _objDataDetail.Status = ddlStatus.SelectedValue
                        _objDataDetail.ItemType = ddlType.SelectedValue

                        _RetVal = _objDataDetail.InsertDetailRecord()

                        _ReturnValue = _RetVal.Split(";")
                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                            Exit Sub
                        Else
                            Me.lblerror.Text = ""
                            Me.dgIssueDetail.EditItemIndex = -1
                            fillDGIssueDetail() 'BindData()
                        End If
                    End If


                Case "Update"
                    ddlItem = e.Item.FindControl("Edit_Item")
                    ddlNature = e.Item.FindControl("Edit_Nature")
                    ddlStatus = e.Item.FindControl("Edit_Status")
                    ddlFromSite = e.Item.FindControl("Edit_FromSite")
                    ddlToSite = e.Item.FindControl("Edit_ToSite")
                    txtSerialNo = e.Item.FindControl("Edit_SerialNo")
                    txtQuantity = e.Item.FindControl("Edit_Quantity")
                    ddlType = e.Item.FindControl("Add_Type")

                    rfvItem = e.Item.FindControl("rfvItemEdit")
                    rfvItem.Enabled = True
                    rfvQuantity = e.Item.FindControl("rfvQuantityEdit")
                    rfvQuantity.Enabled = True
                    rfvFromSite = e.Item.FindControl("rfvFromSiteEdit")
                    rfvFromSite.Enabled = True
                    rfvToSite = e.Item.FindControl("rfvToSiteEdit")
                    rfvToSite.Enabled = True
                    revQuantity = e.Item.FindControl("revQuantityEdit")
                    revQuantity.Enabled = True

                    Page.Validate()
                    If Page.IsValid = True Then
                        If txtQuantity.Text > 0 Then
                            lblerror.Text = ""
                        Else
                            lblerror.Text = "Quantity must be greater than 0."
                            Exit Sub
                        End If

                        If txtSerialNo.Text.Trim.Length > 0 Then
                            txtQuantity.Text = 1 ' it's because Serial No. item must have 1 quantity

                            ' to check already exist Serial No. in same Issue Transaction
                            _myTable = _objDataDetail.SelectCountRecord(Me.txtTransactionID.Text.Trim, ddlItem.SelectedValue, txtSerialNo.Text.Trim, CType(ViewState("ItemUniqueID"), Long))

                            If _myTable.Rows(0)(0) > 0 Then
                                Me.lblerror.Text = "Error: The item already exists in this transaction!"
                                Exit Sub
                            End If
                        End If

                        _objDataDetail.ID = CType(ViewState("ItemUniqueID"), Long)
                        _objDataDetail.TransactionID = Me.txtTransactionID.Text.Trim.ToUpper
                        _objDataDetail.ItemID = ddlItem.SelectedValue
                        _objDataDetail.SerialNo = txtSerialNo.Text.Trim
                        _objDataDetail.Quantity = txtQuantity.Text.Trim
                        _objDataDetail.FromSiteID = ddlFromSite.SelectedValue
                        _objDataDetail.ToSiteID = ddlToSite.SelectedValue
                        _objDataDetail.NatureID = ddlNature.SelectedValue
                        _objDataDetail.Status = ddlStatus.SelectedValue
                        _objDataDetail.ItemType = ddlType.SelectedValue

                        _RetVal = _objDataDetail.UpdateDetailRecord()

                        _ReturnValue = _RetVal.Split(";")
                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                            Exit Sub
                        Else
                            Me.lblerror.Text = ""
                            dgIssueDetail.ShowFooter = True
                            dgIssueDetail.EditItemIndex = -1
                            fillDGIssueDetail() 'BindData()
                        End If
                    End If

                Case "Cancel"
                    dgIssueDetail.ShowFooter = True
                    dgIssueDetail.EditItemIndex = -1
                    fillDGIssueDetail()

                Case "Edit"
                    ViewState("ItemUniqueID") = CType(dgIssueDetail.DataKeys(e.Item.ItemIndex), String)
                    dgIssueDetail.ShowFooter = False
                    dgIssueDetail.EditItemIndex = e.Item.ItemIndex
                    fillDGIssueDetail()

                Case "Delete"
                    ViewState("ItemUniqueID") = CType(dgIssueDetail.DataKeys(e.Item.ItemIndex), String)

                    '_RetVal = _cls.Insert("Delete From Issue_detail where ID = '" & ViewState("ItemUniqueID") & "'")

                    _objDataDetail.ID = CType(ViewState("ItemUniqueID"), Long)
                    _RetVal = _objDataDetail.DeleteDetailRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                    Else
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, System.Guid.NewGuid().ToString(), "alert('The record has been deleted!')", True)
                        'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('The record has been deleted successfully.')", True)
                    End If

                    dgIssueDetail.ShowFooter = True
                    dgIssueDetail.EditItemIndex = -1
                    fillDGIssueDetail()
            End Select

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Protected Sub txtMRRRef_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMRRRef.TextChanged
        MRRRefChanged()
    End Sub

    Private Sub MRRRefChanged()
        Dim _dt As DataTable
        Try
            lblerror.Text = ""
            ddlIssueID.Items.Clear()
            ddlIssueTypeID.Enabled = False
            ddlIssueID.Enabled = False
            txtPHFRef.Text = ""
            txtPHFRef.Enabled = False
            ddlPurposeID.Enabled = False
            ddlServiceID.Enabled = False
            Session(Me.txtTransactionID.Text & "DTSite") = Nothing
            Session(Me.txtTransactionID.Text & "DTFromSite") = Nothing
            Session(Me.txtTransactionID.Text & "DTToSite") = Nothing

            If txtMRRRef.Text.Trim = "0" Then ' Select or Not Applicable'
                'ddlIssueTypeID.SelectedValue = "D"
                ddlIssueTypeID.Enabled = True
                fillddlIssueID(ddlIssueTypeID.SelectedValue, "")
                ddlIssueID.Enabled = True
                txtPHFRef.Enabled = True
                ddlPurposeID.Enabled = True
                ddlServiceID.Enabled = True

            ElseIf txtMRRRef.Text.Trim.Length > 0 Then
                _dt = _cls.QueryTable("select Required_For_Type,Required_For_ID,External_Ref_No1,Purpose_ID,Service_ID from mrr_master m where m.Transaction_ID=" & txtMRRRef.Text.Trim & " And m.IsActive =1 AND (m.Received_By NOT IN ('') OR (m.Purpose_ID=3 AND (m.Checked_By Not In ('') OR m.Approved_By Not In (''))))")

                '_dt = _objDataDetail.GetMRRData(Me.txtMRRRef.Text.Trim).Tables(0)

                If _dt.Rows.Count > 0 Then
                    Session("DSMRRDetail1") = Nothing
                    ViewState("From_Site_ID") = Nothing
                    ViewState("To_Site_ID") = Nothing

                    ddlIssueTypeID.SelectedValue = _dt.Rows(0)("Required_For_Type")
                    fillddlIssueID(ddlIssueTypeID.SelectedValue, _dt.Rows(0)("Required_For_ID"))
                    IssueIDChanged()
                    txtPHFRef.Text = IIf(_dt.Rows(0).IsNull("External_Ref_No1"), 0, _dt.Rows(0)("External_Ref_No1"))
                    ddlPurposeID.SelectedValue = _dt.Rows(0)("Purpose_ID")
                    ddlServiceID.SelectedValue = _dt.Rows(0)("Service_ID")

                Else
                    lblerror.Text = "The entered MRR ID must be active and received by Inventory or approved by Engineering in case of trouble shooting!"
                    Exit Sub
                End If
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub ddlDocumentID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDocumentID.SelectedIndexChanged
        DocumentIDChanged()
    End Sub

    Private Sub DocumentIDChanged()
        Session("DSNature") = Nothing
    End Sub

    'Private Sub btnBack_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBack.Click
    '    ' Response.Write("<Script Language=JavaScript>window.location.href ='javascript:history.go(-1)' </Script>")
    'End Sub

    Private Sub ddlIssueID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlIssueID.SelectedIndexChanged
        IssueIDChanged()
    End Sub

    Private Sub IssueIDChanged()
        If ViewState("RecFound") = "1" Then
            fillDGIssueDetail()
        End If
    End Sub

#End Region



End Class
