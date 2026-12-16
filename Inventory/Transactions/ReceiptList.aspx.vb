Imports System.Data
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports System.Web.Services
Imports System.IO

Partial Class ReceiptList
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Private TSBO As TransactionStatusBusinessObject
    Private Const pageSize As Integer = 20
    Dim ReceiptListID As Integer = 162
    Dim ReceiptFormID As Integer = 163
#End Region

#Region " Procedure "

    Private Sub fillDDL()
        Try
            fillddlOriginType()
            fillddlOriginID("0")

            fillddlFormID()
            fillddlWarehouseID()

            fillddlPreparedByID()
            ' fillddlPurposeID()
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlFormID()
        Dim _myTable As DataTable
        Try
            'lblForm.Visible = True
            ddlFormID.Visible = True

            _myTable = _cls.QueryTable("select f.Form_id , f.name 'Name' from inventory_setup_Form_master f where f.Type=(Select Form_Type_ID from inventory_Setup_Form_Type_Master where Type_Name= 'Receipt') order by 2")

            ddlFormID.DataSource = _myTable
            ddlFormID.DataMember = _myTable.TableName
            ddlFormID.DataTextField = "Name"
            ddlFormID.DataValueField = "Form_ID"
            ddlFormID.DataBind()
            Me.ddlFormID.Items.Insert(0, New ListItem("All", "0"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlOriginType()
        Dim _myTable As DataTable
        Try
            ' lblOrigin.Visible = True
            ddlOriginType.Visible = True
            AppUtility.setConfig()
            _myTable = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Tables(0)

            ddlOriginType.DataSource = _myTable
            ddlOriginType.DataMember = _myTable.TableName
            ddlOriginType.DataTextField = "Name"
            ddlOriginType.DataValueField = "id"
            ddlOriginType.DataBind()
            Me.ddlOriginType.Items.Insert(0, New ListItem("All", "0"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlOriginID(ByVal _OriginTypeID As String)
        Dim _dt As DataTable
        Try
            Select Case _OriginTypeID
                Case "E"
                    ' _dt = _cls.QueryTable("select CustomerID id,CustomerName Name from customerprofile  order by 2")
                    _dt = _cls.QueryTable(" SELECT EMP.Employee_ID id, CASE WHEN EMP.Middle_Name IS NULL  THEN EMP.First_Name +  ' ' + EMP.Last_Name + ' ('+ Convert(varchar,EMP.Employee_ID) + ')'  ELSE EMP.First_Name +  ' ' + EMP.Middle_Name + ' ' + EMP.Last_Name + ' ('+ Convert(varchar,EMP.Employee_ID) + ')'   END AS name from SETUP_EMPLOYEE_PERSONAL_MASTER AS EMP order by 2")

                Case "S"
                    _dt = _cls.QueryTable("select Supplier_ID id,supplier_Name name from setup_supplier_master  order by 2")

                Case "D"
                    _dt = _cls.QueryTable("select department_ID id,Name name from setup_department_master  order by 2")

                Case "B"
                    _dt = _cls.QueryTable("select Branch_ID id,Branch_Name name from setup_Branch_master  order by 2")

                Case "W"
                    _dt = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master order by 2")
            End Select

            If _OriginTypeID = "0" Then
                ddlOriginID.Items.Clear()
            Else

                ddlOriginID.DataSource = _dt
                ddlOriginID.DataMember = _dt.TableName
                ddlOriginID.DataTextField = "name"
                ddlOriginID.DataValueField = "ID"
                ddlOriginID.DataBind()
                Me.ddlOriginID.Items.Insert(0, New ListItem("All", "0"))

            End If
            'ddlSite.Items.Clear()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlStatus()
        Dim _dsTemp As New DataSet
        Try
            If Session("DSTransactionStatus") Is Nothing Then
                _dsTemp.ReadXml(Request.PhysicalApplicationPath & "Inventory\xml\TransactionStatus.xml")
                '_dsTemp = CreateDataSetRow(_dsTemp, 0, "All")
                Session("DSTransactionStatus") = _dsTemp
            End If

            _dsTemp = CType(Session("DSTransactionStatus"), DataSet)
            ddlStatus.DataSource = _dsTemp.Tables(0)
            ddlStatus.DataMember = _dsTemp.Tables(0).TableName
            ddlStatus.DataTextField = "Name"
            ddlStatus.DataValueField = "ID"
            ddlStatus.DataBind()
            Me.ddlStatus.Items.Insert(0, New ListItem("All", 0))
            Me.ddlStatus.SelectedValue = 1

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlPreparedByID()
        Dim _myTable As DataTable

        Dim sql As New StringBuilder("")
        sql.Append("select distinct Make_ID, ")
        sql.Append("[Make_Name]= (Select First_Name + ' ' +Last_Name as EMP_NAME FROM [SETUP_EMPLOYEE_PERSONAL_MASTER] SEPM ")
        sql.Append("WHERE [USER_ID] =RM.[Make_ID]) from  dbo.receipt_master RM  ")
        '    _myTable = _cls.QueryTable(sql.ToString)

        Try
            _myTable = _cls.QueryTable(sql.ToString())

            ddlPreperedBy.DataSource = _myTable
            ''ddlPreparedBy.DataMember = _myTable.TableName
            ddlPreperedBy.DataTextField = "Make_Name"
            ddlPreperedBy.DataValueField = "Make_ID"
            ddlPreperedBy.DataBind()
            ddlPreperedBy.Items.Insert(0, New ListItem("All", "0"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub


    Private Sub fillddlWarehouseID()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master order by 2")

            ddlWarehouseID.DataSource = _myTable
            ddlWarehouseID.DataMember = _myTable.TableName
            ddlWarehouseID.DataTextField = "Name"
            ddlWarehouseID.DataValueField = "id"
            ddlWarehouseID.DataBind()
            Me.ddlWarehouseID.Items.Insert(0, New ListItem("All", "0"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    'Private Sub fillddlPurposeID()
    '    Dim _myTable As DataTable
    '    Try
    '        _myTable = _cls.QueryTable("select purpose_id 'ID',Name from setup_Purpose_master order by 2")

    '        ddlPurposeID.DataSource = _myTable
    '        ddlPurposeID.DataTextField = "Name"
    '        ddlPurposeID.DataValueField = "Id"
    '        ddlPurposeID.DataBind()
    '        Me.ddlPurposeID.Items.Insert(0, New ListItem("< All >", "0"))

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub

    Private Sub fillddlSite()
        'Dim _myTable As DataTable
        'Try
        '    _myTable = _cls.QueryTable("select S.Site_ID,(S.Site_Name+' '+C.City_Name) 'Site_Name' from setup_Site_master S,setup_City_Master C where S.City_ID=C.City_ID And S.Main_Type='" & ddlOriginType.SelectedValue & "' and S.Main_ID='" & ddlOriginID.SelectedValue & "' order by Site_Name ")

        '    ddlSite.DataSource = _myTable
        '    ddlSite.DataMember = _myTable.TableName
        '    ddlSite.DataTextField = "Site_Name"
        '    ddlSite.DataValueField = "Site_ID"
        '    ddlSite.DataBind()
        '    Me.ddlSite.Items.Insert(0, New ListItem("< All >", "0"))

        'Catch ex As Exception
        '    lblerror.Text = ex.ToString
        'End Try
    End Sub

    Private Sub fillGridView1(ByVal Status As String)
        Dim _myDs As DataSet
        Dim _SqlWhere, _checkColumn, _SqlTable As String
        _checkColumn = ""
        _SqlWhere = ""
        _SqlTable = ""
        Try




            btnFirst.Visible = True
            btnPrevious.Visible = True
            btnNext.Visible = True
            btnLast.Visible = True
            lblCurrentPage.Visible = True
            lbltotalPages.Visible = True
            lblPageText1.Visible = True
            lblPageText2.Visible = True

            Session("startRowIndex") = ViewState("startRowIndex")
            Session("currentPageNumber") = ViewState("currentPageNumber")

            'If Status = 1 Then     ' Working
            '    _SqlWhere = " = '' "
            'ElseIf Status = "2" Then     '' Pending & Working
            '    _SqlWhere = " = '' and Sent_To = '" & User.Identity.Name & "'"
            'ElseIf Status = "3" Then  '' Finished
            '    _SqlWhere = " <> '' "
            'End If

            'If Status > 0 And Status <= 3 Then _checkColumn = " And Checked_By "
            '_SqlWhere = _checkColumn & _SqlWhere

            'If Status >= 0 And Status <= 3 Then
            '    _SqlWhere = _SqlWhere & " And r.Is_Active=1"
            'ElseIf Status = 4 Then '  cancelled
            '    _SqlWhere = _SqlWhere & " And r.Is_Active=0"
            'End If

            'If txtTransactionID.Text.Trim.Length > 0 Then _SqlWhere = _SqlWhere & " And r.Transaction_ID='" & txtTransactionID.Text & "'"
            'If ddlOriginType.SelectedValue <> "0" And ddlOriginType.SelectedValue <> "" Then _SqlWhere = _SqlWhere & " And Origin_Type='" & ddlOriginType.SelectedValue & "'"
            'If ddlOriginID.SelectedValue <> "0" And ddlOriginID.SelectedValue <> "" Then _SqlWhere = _SqlWhere & " And Origin_ID='" & ddlOriginID.SelectedValue & "'"

            'If ddlSite.SelectedValue <> "0" And ddlSite.SelectedValue <> "" Then
            '    _SqlTable = " , Receipt_Detail sd "
            '    _SqlWhere = _SqlWhere & " And r.Transaction_ID=sd.Transaction_ID And From_Site_ID='" & ddlSite.SelectedValue & "'"
            'End If

            'If txtPORef.Text.Trim.Length > 0 Then _SqlWhere = _SqlWhere & " And Source_Ref_No='" & txtPORef.Text & "'"
            'If txtPHFRef.Text.Trim.Length > 0 Then _SqlWhere = _SqlWhere & " And External_Ref_No1='" & txtPHFRef.Text.Trim & "'"
            'If txtLinkID.Text.Trim.Length > 0 Then _SqlWhere = _SqlWhere & " And PH_Link_Detail_ID='" & txtLinkID.Text.Trim & "'"
            'If ddlFormID.SelectedValue > "0" Then _SqlWhere = _SqlWhere & " And Document_ID='" & ddlFormID.SelectedValue & "'"
            'If ddlWarehouseID.SelectedValue > "0" Then _SqlWhere = _SqlWhere & " And Warehouse_ID='" & ddlWarehouseID.SelectedValue & "'"
            'If txtIssuePHFRef.Text.Trim.Length > 0 Then _SqlWhere = _SqlWhere & " And Source_Ref_No IN (select Transaction_ID from Issue_Master i Where i.External_Ref_No2='" & txtIssuePHFRef.Text.Trim & "') "

            '_myDs = _cls.QueryPartial("select r.Transaction_ID 'Transaction ID',convert(varchar,r.Receipt_Date,103) 'Date',D.Description 'Document',r.Origin_Type,Cast(r.Origin_ID as CHAR) ID ,r.External_Ref_No1 'PHFRef',(u3.First_Name + ' ' + ISNULL(NULLIF(u3.Middle_Name, '') + ' ', '') + '' + u3.Last_Name) 'Prepared By',(u1.First_Name + ' ' + ISNULL(NULLIF(u1.Middle_Name, '') + ' ', '') + '' + u1.Last_Name) 'Sent By',(u2.First_Name + ' ' + ISNULL(NULLIF(u2.Middle_Name, '') + ' ', '') + '' + u2.Last_Name) 'Sent To' from receipt_master r ,inventory_setup_form_master d,setup_employee_personal_master u1, setup_employee_personal_master u2, setup_employee_personal_master u3 " & _SqlTable & "  where (r.Make_ID=u3.User_ID) and  (d.Form_ID=R.Document_ID) and (r.Sent_By=u1.User_ID) and (r.Sent_To=u2.User_ID) " & _SqlWhere & " order by r.Transaction_ID desc ; select count(*) from Receipt_Master r " & _SqlTable & " where r.Transaction_ID is not null " & _SqlWhere & " order by 1", ViewState("startRowIndex"), pageSize, "Receipt_Master")

            Dim rst As Result
            Dim FromDate As Nullable(Of Date)
            Dim ToDate As Nullable(Of Date)
            Dim OriginID As Nullable(Of Int64), From_Site_ID As Nullable(Of Int64), PH_Link_Detail_ID As Nullable(Of Int64), Service_ID As Nullable(Of Int64), Purpose_ID As Nullable(Of Int64), Document_ID As Nullable(Of Int64), Warehouse_ID As Nullable(Of Int64), Purchase_Type_ID As Nullable(Of Int32), PurchaseBy As Nullable(Of Int64)
            '  Dim InspectionNo As String
            If ddlOriginID.SelectedValue <> "0" And ddlOriginID.SelectedValue <> "" Then
                OriginID = CType(ddlOriginID.SelectedValue, Int64)
            Else
                OriginID = Nothing
            End If
            'If ddlSite.SelectedValue <> "0" And ddlSite.SelectedValue <> "" Then
            '    From_Site_ID = CType(ddlSite.SelectedValue, Int64)
            'Else
            '    From_Site_ID = Nothing
            'End If

            'If IsNumeric(Me.txtLinkID.Text.Trim) Then
            '    PH_Link_Detail_ID = CType(Me.txtLinkID.Text, Int64)
            'Else
            PH_Link_Detail_ID = Nothing
            'End If

            If ddlFormID.SelectedValue > 0 Then
                Document_ID = CType(ddlFormID.SelectedValue, Int64)
            Else
                Document_ID = Nothing
            End If

            If Me.ddlWarehouseID.SelectedValue <> "0" And ddlWarehouseID.SelectedValue <> "" Then
                Warehouse_ID = CType(ddlWarehouseID.SelectedValue, Int64)
            Else
                Warehouse_ID = Nothing
            End If


            'If ddlPurposeID.SelectedValue > 0 Then
            '    Purpose_ID = CType(ddlPurposeID.SelectedValue, Int64)
            'Else
            '    Purpose_ID = Nothing
            'End If

            'If ddlPurchaseType.SelectedValue > 0 Then
            '    Purchase_Type_ID = CType(ddlPurchaseType.SelectedValue, Integer)
            'Else
            '    Purchase_Type_ID = Nothing
            'End If

            'If ddlPurchasedBy.SelectedValue <> String.Empty Then
            '    PurchaseBy = CType(ddlPurchasedBy.SelectedValue, Integer)
            'Else
            '    PurchaseBy = Nothing
            'End If


            If (txtFromDate.Text <> "" And txtFromDate.Text.Length = 10) And (txtToDate.Text <> "" And txtToDate.Text.Length = 10) Then
                FromDate = DateTime.ParseExact(txtFromDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
                ToDate = DateTime.ParseExact(txtToDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
            ElseIf txtFromDate.Text <> "" And txtFromDate.Text.Length = 10 Then
                FromDate = DateTime.ParseExact(txtFromDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("MM/dd/yyyy")
                ToDate = Nothing
            ElseIf txtToDate.Text <> "" And txtToDate.Text.Length = 10 Then
                FromDate = Nothing
                ToDate = DateTime.ParseExact(txtToDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
            End If

            If Me.txtItem.Text.Length > 0 Then
                hdnitemCode.Value = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
            End If


            ''rst = Me.TSBO.GetReceiptTransactionData(IIf(String.IsNullOrEmpty(Me.txtAmrID.Text.Trim), Nothing, Me.txtAmrID.Text.Trim), Status, Me.txtTransactionID.Text.Trim, Me.ddlOriginType.SelectedValue, OriginID, From_Site_ID, "", PH_Link_Detail_ID, Document_ID, Warehouse_ID, Me.txtInspectionReportNo.Text.Trim, Me.txtPORef.Text.Trim, User.Identity.Name, Me.hdnitemCode.Value, FromDate, ToDate, ViewState("startRowIndex"), pageSize, "Receipt_Master")

            rst = Me.TSBO.GetReceiptTransactionData(IIf(String.IsNullOrEmpty(Me.txtCRCCode.Text.Trim), Nothing, Me.txtCRCCode.Text.Trim), Status, Me.txtTransactionID.Text.Trim, Me.ddlOriginType.SelectedValue, OriginID, From_Site_ID, "", ddlPreperedBy.SelectedValue, Document_ID, Warehouse_ID, Me.txtPORef.Text.Trim, User.Identity.Name, Me.hdnitemCode.Value, FromDate, ToDate, ViewState("startRowIndex"), pageSize, "Receipt_Master")

            _myDs = rst.ResultSet

            ViewState("TotalRows") = _myDs.Tables(1).Rows(0)(0)
            _myDs.Tables(1).Rows.Clear()

            If ViewState("currentPageNumber") = 0 Then
                ViewState("currentPageNumber") = 1
            End If

            'For i As Integer = 0 To _myDs.Tables(0).Rows.Count - 1
            '    If ViewState("currentPageNumber") = 0 Then
            '        ViewState("currentPageNumber") = 1
            '    End If

            '    Select Case _myDs.Tables(0).Rows(i)(3)
            '        Case "C"
            '            _myTable = _cls.QueryTable("select CustomerID id,CustomerName Name from customerprofile where CustomerID='" & _myDs.Tables(0).Rows(i)(4) & "'")

            '        Case "S"
            '            _myTable = _cls.QueryTable("select Supplier_ID id,supplier_Name name from setup_supplier_master where Supplier_ID='" & _myDs.Tables(0).Rows(i)(4) & "'")

            '        Case "D"
            '            _myTable = _cls.QueryTable("select department_ID id,Name name from setup_department_master where Department_ID='" & _myDs.Tables(0).Rows(i)(4) & "'")

            '        Case "W"
            '            _myTable = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master where Warehouse_ID='" & _myDs.Tables(0).Rows(i)(4) & "'")

            '    End Select

            '    _myDs.Tables(0).Rows(i)(4) = _myTable.Rows(0)(1) ' ID to Name

            'Next

            _myDs.Tables(0).Columns.RemoveAt(5)  ' remove Origin Type column
            Session("GVTransaction") = _myDs

            GridView1.DataSource = _myDs.Tables(0)
            GridView1.DataBind()

            setPages()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

            _myDs = Nothing
        End Try
    End Sub

    'Private Sub fillddlPurchaseType()
    '    Dim _myTable As DataTable
    '    Try

    '        _myTable = _cls.QueryTable("Select Purchase_Type_Id, Purchase_Type_Name from setup_Purchase_Type_Master Order By 2")
    '        Me.ddlPurchaseType.DataSource = _myTable
    '        Me.ddlPurchaseType.DataMember = _myTable.TableName
    '        Me.ddlPurchaseType.DataTextField = "Purchase_Type_Name"
    '        Me.ddlPurchaseType.DataValueField = "Purchase_Type_ID"
    '        Me.ddlPurchaseType.Items.Insert(0, New ListItem("< All >", "0"))
    '        Me.ddlPurchaseType.DataBind()
    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub

    'Private Sub fillddlPurchasedBy()
    '    Dim _myTable As DataTable
    '    Try

    '        _myTable = _cls.QueryTable("select Employee_ID,First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name as Employee_Name from setup_employee_personal_master where IsActive=1 ORDER BY First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name")
    '        Me.ddlPurchasedBy.DataSource = _myTable
    '        Me.ddlPurchasedBy.DataMember = _myTable.TableName
    '        Me.ddlPurchasedBy.DataTextField = "Employee_Name"
    '        Me.ddlPurchasedBy.DataValueField = "Employee_ID"
    '        Me.ddlPurchasedBy.Items.Insert(0, New ListItem("< All >", ""))
    '        Me.ddlPurchasedBy.DataBind()
    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try

    'End Sub


#End Region

#Region " Events "
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim i As Integer = 0
        _cls = New clsSetup
        TSBO = New TransactionStatusBusinessObject

        Try
            If Not Page.IsPostBack Then
                'If (Session("UserName") Is Nothing Or Session("AuthToken") Is Nothing Or Request.Cookies("AuthToken") Is Nothing) Then
                '    Response.Redirect("/Default.aspx")
                'End If

                'If Not (Session("AuthToken").ToString().Equals(Request.Cookies("AuthToken").Value)) Then
                '    Response.Redirect("/Default.aspx")
                'End If

                Session("UserName") = User.Identity.Name
                Dim blnLogin As Boolean = False
                If Session("InventoryUserRights") Is Nothing Then
                    'FROM MASTER SETUP
                    Dim userBO As New LoginBusinessObject()
                    ''Dim rst As Result = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Inventory)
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
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If
                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), ReceiptListID, "CanView") = False Then
                    Response.Write("<Script Language=JavaScript>alert('You aren't allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../Default.aspx'</Script>")
                    Exit Sub
                End If
                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), ReceiptFormID, "CanPrepare") Then
                    Me.btnCreate.Enabled = True
                Else
                    Me.btnCreate.Enabled = False
                End If

                fillddlStatus()
                fillDDL()
                'fillddlPurchasedBy()
                'fillddlPurchaseType()
                ViewState("startRowIndex") = 0
                ViewState("currentPageNumber") = 0

                If (Request.QueryString("Status") = "Completed") Then '' Request.QueryString("PreparedBy") = 1 And 
                    ddlStatus.SelectedItem.Selected = False
                    ddlStatus.Items.FindByText("Delivered").Selected = True
                    ddlStatus.Enabled = False
                    If ddlStatus.Items.IndexOf(ddlStatus.Items.FindByValue(User.Identity.Name)) Then
                        ddlPreperedBy.SelectedValue = User.Identity.Name
                    End If

                ElseIf Request.QueryString("Status") = "NextLevelAction" Then
                    ddlStatus.SelectedItem.Selected = False
                    ddlStatus.Items.FindByText("Pending Next Level Action").Selected = True
                    ddlStatus.Enabled = False
                    If ddlStatus.Items.IndexOf(ddlStatus.Items.FindByValue(User.Identity.Name)) Then
                        ddlPreperedBy.SelectedValue = User.Identity.Name
                    End If
                End If

                ''Commit by Zubaid
                'If Request.QueryString("Status") = "NextLevelAction" Then
                '    ddlStatus.SelectedValue = 5
                'End If

                fillGridView1(ddlStatus.SelectedValue)
            End If

        Catch ex As Exception
            lblerror.Text = lblerror.Text & ex.ToString
        End Try
    End Sub

    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click
        Try

            ViewState("startRowIndex") = 0
            ViewState("currentPageNumber") = 0

            fillGridView1(ddlStatus.SelectedValue)

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub ddlOriginType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlOriginType.SelectedIndexChanged
        fillddlOriginID(ddlOriginType.SelectedValue)
    End Sub

    'Private Sub ddlOriginID_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlOriginID.SelectedIndexChanged
    '    'fillddlSite()
    'End Sub

    Protected Sub ChangePage(ByVal sender As Object, ByVal e As CommandEventArgs)
        Dim _dtTemp As DataTable = CType(Session("GVTransaction"), DataSet).Tables(0)

        Select Case e.CommandName

            Case "First"
                ViewState("currentPageNumber") = 1
                ViewState("startRowIndex") = 0

            Case "Previous"
                ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) - 1
                ViewState("startRowIndex") = CType(ViewState("startRowIndex"), Integer) - pageSize

            Case "Next"
                ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) + 1
                ViewState("startRowIndex") = CType(ViewState("startRowIndex"), Integer) + pageSize

            Case "Last"
                ViewState("startRowIndex") = pageSize * (lbltotalPages.Text - 1)
                ViewState("currentPageNumber") = lbltotalPages.Text
        End Select

        fillGridView1(ddlStatus.SelectedValue)
    End Sub

    Private Function CalculateTotalPages(ByVal totalrows As Double) As Integer
        Return (Math.Ceiling(totalrows / pageSize))
    End Function

    Private Sub setPages()
        lbltotalPages.Text = ""
        lblCurrentPage.Text = ""
        Try
            lbltotalPages.Text = CalculateTotalPages(ViewState("TotalRows")).ToString()
            lblCurrentPage.Text = IIf(ViewState("currentPageNumber") Is Nothing, "0", ViewState("currentPageNumber").ToString())

            If lblCurrentPage.Text = 0 Or lbltotalPages.Text = 0 Then
                Me.btnPrevious.Enabled = False
                Me.btnFirst.Enabled = False
                Me.btnNext.Enabled = False
                Me.btnLast.Enabled = False
            Else
                If ViewState("currentPageNumber") = 1 Then
                    Me.btnPrevious.Enabled = False
                    Me.btnFirst.Enabled = False

                    If Integer.Parse(lbltotalPages.Text) > 0 Then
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

                If ViewState("currentPageNumber") = Integer.Parse(lbltotalPages.Text) Then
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

    Protected Sub btnCreate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCreate.Click
        Response.Redirect("receipt.aspx", True)
    End Sub

    Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibtnExport.Click
        'GridViewExportUtil.Export("ReceiptListReport.xls", Me.GridView1)
        Try
            Dim Status As String = ddlStatus.SelectedValue
            Dim _myDs As DataSet
            'If Status = 1 Then     ' Working
            '    _SqlWhere = " = '' "
            'ElseIf Status = "2" Then     '' Pending & Working
            '    _SqlWhere = " = '' and Sent_To = '" & User.Identity.Name & "'"
            'ElseIf Status = "3" Then  '' Finished
            '    _SqlWhere = " <> '' "
            'End If

            'If Status > 0 And Status <= 3 Then _checkColumn = " And Checked_By "
            '_SqlWhere = _checkColumn & _SqlWhere

            'If Status >= 0 And Status <= 3 Then
            '    _SqlWhere = _SqlWhere & " And r.Is_Active=1"
            'ElseIf Status = 4 Then '  cancelled
            '    _SqlWhere = _SqlWhere & " And r.Is_Active=0"
            'End If

            'If txtTransactionID.Text.Trim.Length > 0 Then _SqlWhere = _SqlWhere & " And r.Transaction_ID='" & txtTransactionID.Text & "'"
            'If ddlOriginType.SelectedValue <> "0" And ddlOriginType.SelectedValue <> "" Then _SqlWhere = _SqlWhere & " And Origin_Type='" & ddlOriginType.SelectedValue & "'"
            'If ddlOriginID.SelectedValue <> "0" And ddlOriginID.SelectedValue <> "" Then _SqlWhere = _SqlWhere & " And Origin_ID='" & ddlOriginID.SelectedValue & "'"

            'If ddlSite.SelectedValue <> "0" And ddlSite.SelectedValue <> "" Then
            '    _SqlTable = " , Receipt_Detail sd "
            '    _SqlWhere = _SqlWhere & " And r.Transaction_ID=sd.Transaction_ID And From_Site_ID='" & ddlSite.SelectedValue & "'"
            'End If

            'If txtPORef.Text.Trim.Length > 0 Then _SqlWhere = _SqlWhere & " And Source_Ref_No='" & txtPORef.Text & "'"
            'If txtPHFRef.Text.Trim.Length > 0 Then _SqlWhere = _SqlWhere & " And External_Ref_No1='" & txtPHFRef.Text.Trim & "'"
            'If txtLinkID.Text.Trim.Length > 0 Then _SqlWhere = _SqlWhere & " And PH_Link_Detail_ID='" & txtLinkID.Text.Trim & "'"
            'If ddlFormID.SelectedValue > "0" Then _SqlWhere = _SqlWhere & " And Document_ID='" & ddlFormID.SelectedValue & "'"
            'If ddlWarehouseID.SelectedValue > "0" Then _SqlWhere = _SqlWhere & " And Warehouse_ID='" & ddlWarehouseID.SelectedValue & "'"
            'If txtIssuePHFRef.Text.Trim.Length > 0 Then _SqlWhere = _SqlWhere & " And Source_Ref_No IN (select Transaction_ID from Issue_Master i Where i.External_Ref_No2='" & txtIssuePHFRef.Text.Trim & "') "

            '_myDs = _cls.QueryPartial("select r.Transaction_ID 'Transaction ID',convert(varchar,r.Receipt_Date,103) 'Date',D.Description 'Document',r.Origin_Type,Cast(r.Origin_ID as CHAR) ID ,r.External_Ref_No1 'PHFRef',(u3.First_Name + ' ' + ISNULL(NULLIF(u3.Middle_Name, '') + ' ', '') + '' + u3.Last_Name) 'Prepared By',(u1.First_Name + ' ' + ISNULL(NULLIF(u1.Middle_Name, '') + ' ', '') + '' + u1.Last_Name) 'Sent By',(u2.First_Name + ' ' + ISNULL(NULLIF(u2.Middle_Name, '') + ' ', '') + '' + u2.Last_Name) 'Sent To' from receipt_master r ,inventory_setup_form_master d,setup_employee_personal_master u1, setup_employee_personal_master u2, setup_employee_personal_master u3 " & _SqlTable & "  where (r.Make_ID=u3.User_ID) and  (d.Form_ID=R.Document_ID) and (r.Sent_By=u1.User_ID) and (r.Sent_To=u2.User_ID) " & _SqlWhere & " order by r.Transaction_ID desc ; select count(*) from Receipt_Master r " & _SqlTable & " where r.Transaction_ID is not null " & _SqlWhere & " order by 1", ViewState("startRowIndex"), pageSize, "Receipt_Master")

            Dim rst As Result
            Dim FromDate As Nullable(Of Date)
            Dim ToDate As Nullable(Of Date)
            Dim OriginID As Nullable(Of Int64), From_Site_ID As Nullable(Of Int64), PH_Link_Detail_ID As Nullable(Of Int64), Service_ID As Nullable(Of Int64), Purpose_ID As Nullable(Of Int64), Document_ID As Nullable(Of Int64), Warehouse_ID As Nullable(Of Int64), Purchase_Type_ID As Nullable(Of Int32), PurchaseBy As Nullable(Of Int64)
            '  Dim InspectionNo As String
            If ddlOriginID.SelectedValue <> "0" And ddlOriginID.SelectedValue <> "" Then
                OriginID = CType(ddlOriginID.SelectedValue, Int64)
            Else
                OriginID = Nothing
            End If
            'If ddlSite.SelectedValue <> "0" And ddlSite.SelectedValue <> "" Then
            '    From_Site_ID = CType(ddlSite.SelectedValue, Int64)
            'Else
            '    From_Site_ID = Nothing
            'End If

            'If IsNumeric(Me.txtLinkID.Text.Trim) Then
            '    PH_Link_Detail_ID = CType(Me.txtLinkID.Text, Int64)
            'Else
            PH_Link_Detail_ID = Nothing
            'End If

            If ddlFormID.SelectedValue > 0 Then
                Document_ID = CType(ddlFormID.SelectedValue, Int64)
            Else
                Document_ID = Nothing
            End If

            If Me.ddlWarehouseID.SelectedValue <> "0" And ddlWarehouseID.SelectedValue <> "" Then
                Warehouse_ID = CType(ddlWarehouseID.SelectedValue, Int64)
            Else
                Warehouse_ID = Nothing
            End If


            'If ddlPurposeID.SelectedValue > 0 Then
            '    Purpose_ID = CType(ddlPurposeID.SelectedValue, Int64)
            'Else
            '    Purpose_ID = Nothing
            'End If

            'If ddlPurchaseType.SelectedValue > 0 Then
            '    Purchase_Type_ID = CType(ddlPurchaseType.SelectedValue, Integer)
            'Else
            '    Purchase_Type_ID = Nothing
            'End If

            'If ddlPurchasedBy.SelectedValue <> String.Empty Then
            '    PurchaseBy = CType(ddlPurchasedBy.SelectedValue, Integer)
            'Else
            '    PurchaseBy = Nothing
            'End If


            If (txtFromDate.Text <> "" And txtFromDate.Text.Length = 10) And (txtToDate.Text <> "" And txtToDate.Text.Length = 10) Then
                FromDate = DateTime.ParseExact(txtFromDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
                ToDate = DateTime.ParseExact(txtToDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
            ElseIf txtFromDate.Text <> "" And txtFromDate.Text.Length = 10 Then
                FromDate = DateTime.ParseExact(txtFromDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture).ToString("MM/dd/yyyy")
                ToDate = Nothing
            ElseIf txtToDate.Text <> "" And txtToDate.Text.Length = 10 Then
                FromDate = Nothing
                ToDate = DateTime.ParseExact(txtToDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
            End If

            If Me.txtItem.Text.Length > 0 Then
                hdnitemCode.Value = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
            End If


            ''rst = Me.TSBO.GetReceiptTransactionData(IIf(String.IsNullOrEmpty(Me.txtAmrID.Text.Trim), Nothing, Me.txtAmrID.Text.Trim), Status, Me.txtTransactionID.Text.Trim, Me.ddlOriginType.SelectedValue, OriginID, From_Site_ID, "", PH_Link_Detail_ID, Document_ID, Warehouse_ID, Me.txtInspectionReportNo.Text.Trim, Me.txtPORef.Text.Trim, User.Identity.Name, Me.hdnitemCode.Value, FromDate, ToDate, ViewState("startRowIndex"), pageSize, "Receipt_Master")
            Dim dt As DataTable = New DataTable()
            rst = Me.TSBO.GetReceiptTransactionDataExcel(IIf(String.IsNullOrEmpty(Me.txtCRCCode.Text.Trim), Nothing, Me.txtCRCCode.Text.Trim), Status, Me.txtTransactionID.Text.Trim, Me.ddlOriginType.SelectedValue, OriginID, From_Site_ID, "", ddlPreperedBy.SelectedValue, Document_ID, Warehouse_ID, Me.txtPORef.Text.Trim, User.Identity.Name, Me.hdnitemCode.Value, FromDate, ToDate, "Receipt_Master")

            _myDs = rst.ResultSet

            If _myDs.Tables(0).Rows.Count > 0 Then
                If rst.ResultSet.Tables.Count = 0 Then
                    Return
                End If
                dt = rst.ResultSet.Tables(0)
                If dt.Rows.Count = 0 AndAlso dt IsNot Nothing Then
                    Return
                End If
                ' if (gvList.Rows.Count == 0) return;

                Response.Clear()
                Response.ClearHeaders()
                Response.ClearContent()
                Response.Charset = Encoding.UTF8.WebName
                Response.AddHeader("content-disposition", String.Format("attachment; filename={0}", "ReceiptListReport.xls"))
                Response.AddHeader("Content-Type", "application/Excel")
                Response.ContentType = "application/vnd.xlsx"
                Using sw As New StringWriter()
                    Using htw As New HtmlTextWriter(sw)
                        ' instantiate a datagrid
                        Dim dg As New DataGrid()
                        dg.DataSource = dt
                        dg.DataBind()
                        dg.RenderControl(htw)
                        Response.Write(sw.ToString())
                        dg.Dispose()
                        dt.Dispose()
                        Response.[End]()
                    End Using
                End Using
                Me.lblerror.Text = ""
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally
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
        dt = HttpContext.Current.Session("ItemsByCategory")

        If dt Is Nothing Then
            Dim _obj As New Receipt_Detail
            dt = _obj.GetItemMasterData("All").Tables(0)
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
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Name") + "    ---    " + dvr.Item("Item_ID"), dvr.Item("Item_ID")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function


    <WebMethod()> _
<Script.Services.ScriptMethod()> _
    Public Shared Function GetCRCCodeList( _
ByVal prefixText As String, _
ByVal count As Integer) As String()

        Dim dt2 As DataTable
        Dim dv As DataView
        Dim suggestions As List(Of String) = New List(Of String)
        dt2 = HttpContext.Current.Session("CRCCodeList")

        ''If dt2 Is Nothing Then
        Dim _obj As New Receipt_Detail
        dt2 = _obj.GetCRCCodeListData(System.Web.HttpContext.Current.User.Identity.Name).Tables(0)
        HttpContext.Current.Session("CRCCodeList") = dt2
        ''End If

        If Not dt2 Is Nothing Then
            dv = dt2.Copy.DefaultView
            dv.RowFilter = "CRC_No like  '%" & prefixText & "%' OR CRC_No Like '%" & prefixText & "%'"
            dv.Sort = "CRC_No Asc"

            Dim c As String = prefixText.First()
            Dim Num As Double
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv

                If indx <= count Then

                    ''suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("CRC_No") + "    ---    " + dvr.Item("CRC_No"), dvr.Item("CRC_No")))

                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("CRC_No"), dvr.Item("CRC_No")))


                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function

    Protected Sub lbtnRoutingTransactionID_Command(sender As Object, e As CommandEventArgs)
        Dim _transactionID As String = e.CommandArgument.ToString()
        Session("RoutingReceiptTransactionID") = _transactionID
        ScriptManager.RegisterClientScriptBlock(Me.Page, GetType(Page), "click", "window.open('Receipt.aspx?OperationMode=Edit' ,'_blank')", True)
    End Sub

#End Region
End Class
