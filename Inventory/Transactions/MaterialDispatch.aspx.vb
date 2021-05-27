Imports System.Data.SqlClient
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL
Imports System.Data
Imports System.Web.Services

Partial Class WebInventory_MaterialDispatch
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    'Private _myDs As DataSet
    Private _myCnn As SqlConnection
    Private _myTrans As SqlTransaction
    Dim MaterialDispatchFormID As Integer = 165
    Private _objDataDetail As MaterialDispatch_Detail
#End Region

#Region " Procedure "

    Private Sub setDefaults()
        txtPreparedBy.Text = Session("UserName")
        txtPreparedBy.ToolTip = Session("UserName")
        txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        txtMDDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
        txtTransactionID.ReadOnly = False
    End Sub

    Private Sub fillDDL()
        fillddlOriginType()
        fillddlIssueType()
        fillddlTransportationType()
        'fillddlIssueRef() '' must fill before following fillddl
        fillddlPurposeID()
    End Sub

    Private Sub setInputEnabled(ByVal _value As Boolean)
        'btnSearch.Visible = False
        '     ddlIssueRef.Enabled = _value
        ddlPurposeID.Enabled = _value
        ddlOriginTypeID.Enabled = _value
        ddlOriginID.Enabled = _value
        ddlIssueTypeID.Enabled = _value
        ddlIssueID.Enabled = _value
        ddlTransportationType.Enabled = _value
        dgMaterialDispatchDetail.Columns(0).Visible = _value
        dgMaterialDispatchDetail.Columns(1).Visible = _value
        dgMaterialDispatchDetail.ShowFooter = _value

        gvPOSourceDetail.Columns(0).Visible = _value
        gvPOSourceDetail.Columns(1).Visible = _value
        gvPOSourceDetail.ShowFooter = _value

        txtTransportationRef.Enabled = _value
        txtRemarks.Enabled = _value
        txtMDDate.Enabled = _value
        imgMDDate.Visible = _value
        txtPreparedBy.ReadOnly = True
        txtPreparedDate.ReadOnly = True
        txtReceivedBy.ReadOnly = True
        txtReceivedDate.ReadOnly = True
        txtCheckedBy.ReadOnly = True
        txtCheckedDate.ReadOnly = True
        chkReceivedByApproved.Enabled = False
        chkCheckedByApproved.Enabled = False
        lblerror.Text = ""

        ''''''
        revTransactionID.Enabled = False
        rfvTransactionID.Enabled = False
        revMDDate.Enabled = False
        rfvMDDate.Enabled = False
        rfvOriginTypeID.Enabled = False
        rfvOriginID.Enabled = False
        rfvIssueTypeID.Enabled = False
        rfvIssueID.Enabled = False
        rfvPurposeID.Enabled = False
        rfvPreparedBy.Enabled = False
        revPreparedDate.Enabled = False
        rfvPreparedDate.Enabled = False
        rfvSendTo.Enabled = False
        rfvTransportationType.Enabled = False
        rfvIssueRef.Enabled = False
        rfvTransportationRef.Enabled = False

    End Sub

    Private Sub sendMail()
        'Dim _Mail As New MailMessage
        'Try
        '    _Mail.From = Session("UserName") & " <" & ViewState("UserID") & "@comstar.com.pk>"
        '    _Mail.To = ddlSendTo.SelectedValue & "@comstar.com.pk"
        '    _Mail.BodyFormat = MailFormat.Html
        '    _Mail.Priority = MailPriority.Normal
        '    _Mail.Subject = "Material Dispatch No." & txtTransactionID.Text & " Arrived"
        '    _Mail.Body = "Material Dispatch Form Transaction No." & txtTransactionID.Text & " arrived into your account for necessary action." & "<br> Web site: <a href=http://cdns.comstar.com.pk> cdns.comstar.com.pk</a> <br><br><i>Note: This is a system generated email.</i>"
        '    SmtpMail.SmtpServer = "192.168.1.7"
        '    SmtpMail.Send(_Mail)
        '    '''
        '    ' 		 FileWriter fw = new FileWriter("c:/FormAutomation/eformsemaillogs.txt",true);

        '    '		 for(int i=0;i<emailmsg.length();++i)
        '    '		    fw.write(emailmsg.charAt(i));
        '    '		 fw.close();

        'Catch ex As Exception
        '    lblerror.Text = ex.ToString
        'End Try
    End Sub

    Private Sub fillddlSendTo()
        'Dim _tempRow As DataRow
        Try

            '_myTable = _cls.QueryTable("select (First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) User_Name, Lower(User_ID) 'User_ID' from setup_employee_personal_master where User_ID in (Select distinct User_ID from inventory_setup_assign_user_group where Group_ID in (Select distinct Group_ID from [inventory_setup_group_detail] where Group_Type_ID in (2,3) And Form_ID In (Select Form_ID from inventory_setup_form_master where Name='MaterialDispatch.aspx'))) order by 1")
            Dim _ds As DataSet = _objDataDetail.GetStartupData
            ddlSendTo.DataSource = _ds.Tables(0)
            ddlSendTo.DataMember = _ds.Tables(0).TableName
            ddlSendTo.DataTextField = "User_Name"
            ddlSendTo.DataValueField = "User_ID"
            ddlSendTo.DataBind()
            ddlSendTo.Items.Insert(0, New ListItem(txtPreparedBy.Text, User.Identity.Name))
            ddlSendTo.SelectedValue = User.Identity.Name
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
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

    Private Sub fillddlOriginType()
        Dim _myTable As DataTable
        AppUtility.setConfig()
        _myTable = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Tables(0)

        ddlOriginTypeID.DataSource = _myTable
        ddlOriginTypeID.DataMember = _myTable.TableName
        ddlOriginTypeID.DataTextField = "Name"
        ddlOriginTypeID.DataValueField = "id"
        ddlOriginTypeID.SelectedValue = "D"
        ddlOriginTypeID.DataBind()

    End Sub

    Private Sub fillddlOriginID(ByVal _OriginTypeID As String, ByVal _ID As String)
        Dim _dt As DataTable
        Dim _sqlWhere As String = ""

        Select Case _OriginTypeID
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

        ddlOriginID.DataSource = _dt
        ddlOriginID.DataTextField = "name"
        ddlOriginID.DataValueField = "ID"
        ddlOriginID.DataBind()
        Me.ddlOriginID.Items.Insert(0, New ListItem("-- Select --", ""))
        Me.ddlOriginID.SelectedIndex = 0

    End Sub

    Private Sub fillddlIssueType()
        Dim _myTable As DataTable

        AppUtility.setConfig()
        _myTable = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Tables(0)

        ddlIssueTypeID.DataSource = _myTable
        ddlIssueTypeID.DataTextField = "Name"
        ddlIssueTypeID.DataValueField = "id"
        ddlIssueTypeID.SelectedValue = "D"
        ddlIssueTypeID.DataBind()

    End Sub

    Private Sub fillddlIssueID(ByVal _IssueTypeID As String, ByVal _ID As String)
        Dim _dt As DataTable
        Dim _sqlWhere As String = ""

        Select Case _IssueTypeID
            Case "C"
                If _ID.Trim.Length > 0 Then _sqlWhere = " Where CustomerID='" & _ID & "'"
                _dt = _cls.QueryTable("select CustomerID id,CustomerName Name from customerprofile " & _sqlWhere & " order by 2")

            Case "S"
                If _ID.Trim.Length > 0 Then _sqlWhere = " Where Supplier_ID='" & _ID & "'"
                _dt = _cls.QueryTable("select Supplier_ID id,supplier_Name name from setup_supplier_master " & _sqlWhere & " order by 2")

            Case "D"
                If _ID.Trim.Length > 0 Then _sqlWhere = " Where department_ID='" & _ID & "'"
                _dt = _cls.QueryTable("select department_ID id,Name name from setup_department_master " & _sqlWhere & " order by 2")

            Case "W"
                If _ID.Trim.Length > 0 Then _sqlWhere = " Where Warehouse_ID='" & _ID & "'"
                _dt = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master " & _sqlWhere & " order by 2")
        End Select

        ddlIssueID.DataSource = _dt
        ddlIssueID.DataTextField = "name"
        ddlIssueID.DataValueField = "ID"
        ddlIssueID.DataBind()
        Me.ddlIssueID.Items.Insert(0, New ListItem("-- Select --", ""))
        Me.ddlIssueID.SelectedIndex = 0

    End Sub

    Public Function fillddlPurposeID() As DataTable
        Dim _myTable As DataTable

        _myTable = _cls.QueryTable("select purpose_id 'ID',Name from setup_Purpose_master order by 2")
        ddlPurposeID.DataSource = _myTable
        ddlPurposeID.DataMember = _myTable.TableName
        ddlPurposeID.DataTextField = "Name"
        ddlPurposeID.DataValueField = "ID"
        ddlPurposeID.DataBind()
        Me.ddlPurposeID.Items.Insert(0, New ListItem("-- Select --", ""))
        Me.ddlPurposeID.SelectedIndex = 0

        Return _myTable
    End Function

    Public Function fillddlDepartment() As DataTable
        If Session("dtDepartment") Is Nothing Then
            Dim _myTable As DataTable
            _myTable = _cls.QueryTable("select NULL 'Department_ID',' --Select--' 'Name' union Select Department_ID,Name From dbo.setup_department_master where IsActive=1 Order by Name")
            Session("dtDepartment") = _myTable
        End If

        Return CType(Session("dtDepartment"), DataTable)
    End Function

    Public Function fillddlSupplier() As DataTable
        If Session("dtSupplier") Is Nothing Then
            Dim _myTable As DataTable
            _myTable = _cls.QueryTable("select NULL 'Supplier_ID',' --Select--' 'Supplier_Name' union Select Supplier_ID,Supplier_Name From dbo.setup_supplier_master where IsActive=1 Order by 2")
            Session("dtSupplier") = _myTable
        End If

        Return CType(Session("dtSupplier"), DataTable)
    End Function

    Private Sub fillddlTransportationType()
        Dim _Ds As New DataSet
        If Session("DSTransportationType") Is Nothing Then
            _Ds.ReadXml(Request.PhysicalApplicationPath & "Inventory\xml\TransportationType.xml")
            Session("DSTransportationType") = _Ds
        End If

        _Ds = CType(Session("DSTransportationType"), DataSet)
        ddlTransportationType.DataSource = _Ds
        ddlTransportationType.DataMember = _Ds.Tables(0).TableName
        ddlTransportationType.DataTextField = "Name"
        ddlTransportationType.DataValueField = "id"
        ddlTransportationType.DataBind()
        Me.ddlTransportationType.Items.Insert(0, New ListItem("-- Select --", ""))
        Me.ddlTransportationType.SelectedIndex = 0

    End Sub

    'Function fillddlItemID() As DataTable
    '    If Session("Items") Is Nothing Then
    '        Dim _myTable As DataTable
    '        _myTable = _cls.QueryTable("select Item_ID,Name 'Item_Name' from inventory_setup_Item_master where Is_Active=1 order by 2")
    '        Session("Items") = _myTable
    '    End If

    '    Return Session("Items")
    'End Function

    Private Sub fillDGMaterialDispatchDetail()
        Dim _myTable As DataTable
        Try
            ViewState("DGUpdated") = ""
            dgMaterialDispatchDetail.Visible = True
            'dgMaterialDispatchDetail.ShowFooter = True
            'dgMaterialDispatchDetail.Columns(0).Visible = True
            'dgMaterialDispatchDetail.Columns(1).Visible = True

            _myTable = _cls.QueryTable("Select r.ID 'UniqueID', r.Item_ID,i.Name 'Item_Name',r.PO_Transaction_ID, r.MPR_Transaction_ID,r.Item_Description, r.Supplier_ID, SSM.Supplier_Name, r.Department_ID,SDM.Name 'Department_Name',r.Serial_No ,r.Quantity,i.Measurement_Type from Material_Dispatch_Detail r Left Outer Join inventory_setup_item_master i On i.Item_ID = r.item_ID Left Outer Join setup_department_master SDM On SDM.Department_ID = r.Department_ID Left Outer Join setup_supplier_master SSM On SSM.Supplier_ID = r.Supplier_ID  where r.Transaction_ID = '" & txtTransactionID.Text & "' order by i.Name,r.Serial_No")

            If _myTable.Rows.Count = 0 And Me.txtIssueRef.Text <> "0" And Me.txtIssueRef.Text <> "" Then
                _myTable = _cls.QueryTable("select S.ID 'UniqueID' ,S.Item_ID, I.Name 'Item_Name',S.Serial_No,S.Quantity,i.Measurement_Type,NULL As PO_Transaction_ID,NULL As MPR_Transaction_ID,NULL As Item_Description,NULL As Supplier_Name,NULL As Department_Name from inventory_setup_Item_master I,Issue_Detail S where I.Item_ID=S.Item_ID and S.Transaction_ID = '" & Me.txtIssueRef.Text.Trim & "'")
                ViewState("DGUpdated") = "yes"
            End If

            If _myTable.Rows.Count > 0 Then
                'to generate Serial No to view in grid 
                _myTable.Columns.Add("SNo")

                For a As Integer = 0 To _myTable.Rows.Count - 1
                    _myTable.Rows(a)("SNo") = a + 1
                Next

                Me.txtIssueRef.Enabled = False
                btnAddItem.Visible = False
                If Me.txtIssueRef.Text <> "0" And Me.txtIssueRef.Text <> "" Then
                    dgMaterialDispatchDetail.ShowFooter = False
                    dgMaterialDispatchDetail.Columns(0).Visible = False
                    dgMaterialDispatchDetail.Columns(1).Visible = False
                End If
            Else
                Me.txtIssueRef.Enabled = True
                btnAddItem.Visible = True
            End If

            dgMaterialDispatchDetail.DataSource = _myTable
            dgMaterialDispatchDetail.DataMember = _myTable.TableName
            dgMaterialDispatchDetail.DataBind()

            Dim dv As New DataView(_myTable)
            Dim dt, dtSource As New DataTable
            If _myTable.Rows(0)("PO_Transaction_ID") <> String.Empty Then
                dt = dv.ToTable(True, "PO_Transaction_ID")
            Else
                dt = dv.ToTable(True, "MPR_Transaction_ID")
            End If

            Session(txtTransactionID.Text & "SourceDetailTable") = CreateSourceDetailTable()
            dtSource = Session(txtTransactionID.Text & "SourceDetailTable")
            Dim i As Integer = 1
            For Each dr As DataRow In dt.Rows
                Dim drSource As DataRow = dtSource.NewRow()
                drSource("Source_Detail_ID") = i
                drSource("Source_Transaction_ID") = dr(0).ToString
                dtSource.Rows.Add(drSource)
                dtSource.AcceptChanges()
                i = i + 1
            Next
            Me.gvPOSourceDetail.DataSource = dtSource
            Me.gvPOSourceDetail.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub

    Private Sub fillDGMaterialDispatchDetailWithMPR(transIDs As String)
        Dim _myTable As DataTable
        Try
            ViewState("DGUpdated") = ""
            dgMaterialDispatchDetail.Visible = True
            'dgMaterialDispatchDetail.ShowFooter = True
            'dgMaterialDispatchDetail.Columns(0).Visible = True
            'dgMaterialDispatchDetail.Columns(1).Visible = True

            Dim query As New StringBuilder

            query.Append("Select Row_Number() Over (Order by r.Material_procurement_Request_Id) as UniqueID ")
            query.Append(",rd.Item_ID ")
            query.Append(",i.Name 'Item_Name' ")
            query.Append(",'' AS PO_Transaction_ID ")
            query.Append(",r.Transaction_ID AS MPR_Transaction_ID ")
            query.Append(",rd.Item_Description ")
            query.Append(",'' as Supplier_ID ")
            query.Append(",'' as Supplier_Name ")
            query.Append(",r.Department_ID ")
            query.Append(",SDM.Name 'Department_Name' ")
            query.Append(",'' as Serial_No ")
            query.Append(",rd.Quantity ")
            query.Append(",i.Measurement_Type ")
            query.Append("FROM Material_Procurement_Request_Master r ")
            query.Append("INNER JOIN Material_Procurement_Request_Item_Detail rd ON r.Material_Procurement_Request_Id = rd.Material_Procurement_Request_Id ")
            query.Append("LEFT OUTER JOIN inventory_setup_item_master i On i.Item_ID = rd.item_ID ")
            query.Append("Left Outer Join setup_department_master SDM On SDM.Department_ID = r.Department_ID ")
            query.Append("where r.transaction_Id IN (" & transIDs & ") ")

            _myTable = _cls.QueryTable(query.ToString)
            '_myTable = _cls.QueryTable("Select r.ID 'UniqueID', r.Item_ID,i.Name 'Item_Name',r.PO_Transaction_ID, r.MPR_Transaction_ID,r.Item_Description, r.Supplier_ID, SSM.Supplier_Name, r.Department_ID,SDM.Name 'Department_Name',r.Serial_No ,r.Quantity,i.Measurement_Type from Material_Dispatch_Detail r Left Outer Join inventory_setup_item_master i On i.Item_ID = r.item_ID Left Outer Join setup_department_master SDM On SDM.Department_ID = r.Department_ID Left Outer Join setup_supplier_master SSM On SSM.Supplier_ID = r.Supplier_ID  where r.Transaction_ID = '" & txtTransactionID.Text & "' order by i.Name,r.Serial_No")

            'If _myTable.Rows.Count = 0 And Me.txtIssueRef.Text <> "0" And Me.txtIssueRef.Text <> "" Then
            '    _myTable = _cls.QueryTable("select S.ID 'UniqueID' ,S.Item_ID, I.Name 'Item_Name',S.Serial_No,S.Quantity,i.Measurement_Type,NULL As PO_Transaction_ID,NULL As MPR_Transaction_ID,NULL As Item_Description,NULL As Supplier_Name,NULL As Department_Name from inventory_setup_Item_master I,Issue_Detail S where I.Item_ID=S.Item_ID and S.Transaction_ID = '" & Me.txtIssueRef.Text.Trim & "'")
            '    ViewState("DGUpdated") = "yes"
            'End If

            If _myTable.Rows.Count > 0 Then
                'to generate Serial No to view in grid 
                _myTable.Columns.Add("SNo")

                For a As Integer = 0 To _myTable.Rows.Count - 1
                    _myTable.Rows(a)("SNo") = a + 1
                Next

                Me.txtIssueRef.Enabled = False
                btnAddItem.Visible = False
                If Me.txtIssueRef.Text <> "0" And Me.txtIssueRef.Text <> "" Then
                    dgMaterialDispatchDetail.ShowFooter = False
                    dgMaterialDispatchDetail.Columns(0).Visible = False
                    dgMaterialDispatchDetail.Columns(1).Visible = False
                End If
            Else
                Me.txtIssueRef.Enabled = True
                btnAddItem.Visible = True
            End If

            dgMaterialDispatchDetail.DataSource = _myTable
            dgMaterialDispatchDetail.DataMember = _myTable.TableName
            dgMaterialDispatchDetail.DataBind()

            '' Insert Items into DB
            Dim _RetVal, _ReturnValue() As String
            '_RetVal = _cls.Insert("Delete From Material_Dispatch_detail where Transaction_ID = '" & txtTransactionID.Text & "'")
            For Each dr As DataRow In _myTable.Rows
                _RetVal = _cls.Insert("INSERT INTO Material_Dispatch_Detail (Transaction_ID,Item_ID,Quantity,Serial_No,PO_Transaction_ID,MPR_Transaction_ID,Item_Description,Supplier_ID,Department_ID) VALUES ('" & txtTransactionID.Text.Trim.ToUpper & "','" & dr("Item_ID").ToString.Trim & "', '" & dr("Quantity").ToString.Trim & "', '" & dr("Serial_No").ToString.Trim & "','" & dr("PO_Transaction_ID").ToString.Trim & "','" & dr("MPR_Transaction_ID").ToString.Trim & "','" & dr("Item_Description").ToString.Trim & "','" & dr("Supplier_ID").ToString.Trim & "','" & dr("Department_ID").ToString.Trim & "')")
                _ReturnValue = _RetVal.Split(";")

                If _ReturnValue(0) = "0" Then
                    lblerror.Text = _ReturnValue(1)
                Else
                    ' Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                End If
            Next

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub

    Private Sub fillDGMaterialDispatchDetailWithPO(transIDs As String)
        Dim _myTable As DataTable
        Try
            ViewState("DGUpdated") = ""
            dgMaterialDispatchDetail.Visible = True
            'dgMaterialDispatchDetail.ShowFooter = True
            'dgMaterialDispatchDetail.Columns(0).Visible = True
            'dgMaterialDispatchDetail.Columns(1).Visible = True

            Dim query As New StringBuilder


            query.Append("Select Row_Number() Over (Order by p.Purchase_Order_Id) as UniqueID ")
            query.Append(",pd.Item_ID ")
            query.Append(",i.Name 'Item_Name' ")
            query.Append(",p.Transaction_ID AS PO_Transaction_ID ")
            query.Append(",'' AS MPR_Transaction_ID ")
            query.Append(",pd.Item_Description ")
            query.Append(",p.Supplier_ID as Supplier_ID ")
            query.Append(",SSM.Supplier_Name as Supplier_Name ")
            query.Append(",'' AS Department_ID ")
            query.Append(",'' AS 'Department_Name' ")
            query.Append(",'' as Serial_No  ")
            query.Append(",pd.Quantity ")
            query.Append(",i.Measurement_Type  ")
            query.Append("FROM Purchase_Order_Master p ")
            query.Append("INNER JOIN Purchase_Order_Item_Detail pd ON p.Purchase_Order_Id = pd.Purchase_Order_Id ")
            query.Append("LEFT OUTER JOIN inventory_setup_item_master i On i.Item_ID = pd.item_ID  ")
            query.Append("Left Outer Join setup_supplier_master SSM On SSM.Supplier_ID = p.Supplier_ID   ")
            query.Append("where p.transaction_Id IN (" & transIDs & ") ")

            _myTable = _cls.QueryTable(query.ToString)
            '_myTable = _cls.QueryTable("Select r.ID 'UniqueID', r.Item_ID,i.Name 'Item_Name',r.PO_Transaction_ID, r.MPR_Transaction_ID,r.Item_Description, r.Supplier_ID, SSM.Supplier_Name, r.Department_ID,SDM.Name 'Department_Name',r.Serial_No ,r.Quantity,i.Measurement_Type from Material_Dispatch_Detail r Left Outer Join inventory_setup_item_master i On i.Item_ID = r.item_ID Left Outer Join setup_department_master SDM On SDM.Department_ID = r.Department_ID Left Outer Join setup_supplier_master SSM On SSM.Supplier_ID = r.Supplier_ID  where r.Transaction_ID = '" & txtTransactionID.Text & "' order by i.Name,r.Serial_No")

            'If _myTable.Rows.Count = 0 And Me.txtIssueRef.Text <> "0" And Me.txtIssueRef.Text <> "" Then
            '    _myTable = _cls.QueryTable("select S.ID 'UniqueID' ,S.Item_ID, I.Name 'Item_Name',S.Serial_No,S.Quantity,i.Measurement_Type,NULL As PO_Transaction_ID,NULL As MPR_Transaction_ID,NULL As Item_Description,NULL As Supplier_Name,NULL As Department_Name from inventory_setup_Item_master I,Issue_Detail S where I.Item_ID=S.Item_ID and S.Transaction_ID = '" & Me.txtIssueRef.Text.Trim & "'")
            '    ViewState("DGUpdated") = "yes"
            'End If

            If _myTable.Rows.Count > 0 Then
                'to generate Serial No to view in grid 
                _myTable.Columns.Add("SNo")

                For a As Integer = 0 To _myTable.Rows.Count - 1
                    _myTable.Rows(a)("SNo") = a + 1
                Next

                Me.txtIssueRef.Enabled = False
                btnAddItem.Visible = False
                If Me.txtIssueRef.Text <> "0" And Me.txtIssueRef.Text <> "" Then
                    dgMaterialDispatchDetail.ShowFooter = False
                    dgMaterialDispatchDetail.Columns(0).Visible = False
                    dgMaterialDispatchDetail.Columns(1).Visible = False
                End If
            Else
                Me.txtIssueRef.Enabled = True
                btnAddItem.Visible = True
            End If

            dgMaterialDispatchDetail.DataSource = _myTable
            dgMaterialDispatchDetail.DataMember = _myTable.TableName
            dgMaterialDispatchDetail.DataBind()

            '' Insert Items into DB
            Dim _RetVal, _ReturnValue() As String
            '_RetVal = _cls.Insert("Delete From Material_Dispatch_detail where Transaction_ID = '" & txtTransactionID.Text & "'")
            For Each dr As DataRow In _myTable.Rows
                _RetVal = _cls.Insert("INSERT INTO Material_Dispatch_Detail (Transaction_ID,Item_ID,Quantity,Serial_No,PO_Transaction_ID,MPR_Transaction_ID,Item_Description,Supplier_ID,Department_ID) VALUES ('" & txtTransactionID.Text.Trim.ToUpper & "','" & dr("Item_ID").ToString.Trim & "', '" & dr("Quantity").ToString.Trim & "', '" & dr("Serial_No").ToString.Trim & "','" & dr("PO_Transaction_ID").ToString.Trim & "','" & dr("MPR_Transaction_ID").ToString.Trim & "','" & dr("Item_Description").ToString.Trim & "','" & dr("Supplier_ID").ToString.Trim & "','" & dr("Department_ID").ToString.Trim & "')")
                _ReturnValue = _RetVal.Split(";")

                If _ReturnValue(0) = "0" Then
                    lblerror.Text = _ReturnValue(1)
                Else
                    ' Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                End If
            Next


        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub

    Private Sub txtClear()
        txtTransactionID.ReadOnly = True
        txtTransactionID.Text = ""
        Me.txtIssueRef.Text = "0"
        ddlOriginID.SelectedIndex = 0
        ddlOriginTypeID.SelectedValue = "D"
        ddlIssueID.SelectedIndex = 0
        ddlIssueTypeID.SelectedValue = "D"
        ddlPurposeID.SelectedIndex = 0
        ddlTransportationType.SelectedIndex = 0
        txtTransportationRef.Text = ""
        ddlSendTo.SelectedIndex = 0
        txtSendingReason.Text = ""
        txtCheckedDate.Text = ""
        txtReceivedDate.Text = ""
        txtRemarks.Text = ""

        setDefaults()

        '     dgMaterialDispatchDetail.ShowFooter = True
        '    dgMaterialDispatchDetail.EditItemIndex = -1
        dgMaterialDispatchDetail.DataSource = Nothing
        dgMaterialDispatchDetail.DataBind()
    End Sub

    Public Sub LoadSourceDetail(ByVal dtSourceDetail As DataTable)
        If dtSourceDetail Is Nothing Then
            dtSourceDetail = New DataTable
        End If
        Me.gvPOSourceDetail.Visible = True

        If dtSourceDetail.Rows.Count = 0 Then
            dtSourceDetail.Rows.Add(dtSourceDetail.NewRow()) '; // add empty row
            Me.gvPOSourceDetail.DataSource = dtSourceDetail
            Me.gvPOSourceDetail.DataBind()
            Me.gvPOSourceDetail.Rows(0).Visible = False
            Me.gvPOSourceDetail.Rows(0).Controls.Clear()
            Me.gvPOSourceDetail.Rows(0).Cells.Clear()
        Else
            Me.gvPOSourceDetail.DataSource = dtSourceDetail
            Me.gvPOSourceDetail.DataBind()
        End If

        ViewState("SourceDetailID") = dtSourceDetail.Rows(dtSourceDetail.Rows.Count - 1)("Source_Detail_ID")

        If ViewState("SourceDetailID").ToString() = "" Then
            ViewState("SourceDetailID") = 0
        End If
    End Sub

    Public Function CreateSourceDetailTable() As DataTable

        Dim dt As New DataTable
        dt.Columns.Add("Source_Detail_ID")
        dt.Columns.Add("Source_Transaction_ID")
        Return dt
    End Function

#End Region
#Region " Events "
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        _objDataDetail = New MaterialDispatch_Detail
        _cls = New clsSetup
        Dim _myTable As DataTable = Nothing
        'Me.btnBack.Attributes.Add("onClick", "NavigatePage()")
        Try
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
                If Not blnLogin Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If

                setInputEnabled(False)
                If ViewState("QueryString") = "" Then
                    AppUtility.setConfig()
                    If HttpContext.Current.Session("DSFinancialDate") Is Nothing = False Then
                        Dim _dtTemp As DataTable = CType(HttpContext.Current.Session("DSFinancialDate"), DataTable)
                        If System.DateTime.Today.ToShortDateString() > CDate(_dtTemp.Rows(0)("End_Date")) Then
                            Response.Write("<Script Language=JavaScript>alert('New transaction is not allowed, because financial year has already ended! Please start new financial year balance process.')</Script>")
                            Response.Write("<Script Language=JavaScript>window.location.href='../default.aspx'</Script>")
                        End If
                    Else
                        Response.Write("<Script Language=JavaScript>window.location.href='../default.aspx'</Script>")
                        'Web.UI.ScriptManager.RegisterStartupScript(updatepanel1, Me.GetType(), "click", "window.location.href='default.aspx'", True)
                    End If

                    'btnReset.Visible = True
                    txtClear()
                    ViewState("RecFound") = "0"
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), MaterialDispatchFormID, "CanPrepare") Then
                        ViewState("FormID") = MaterialDispatchFormID
                        'ViewState("MakeID") = User.Identity.Name
                        setDefaults()
                        'ViewState("PreparedBy") = User.Identity.Name ' used in fillddlSendTo
                        setInputEnabled(True)
                        fillDDL()
                        fillddlOriginID(ddlOriginTypeID.SelectedValue, "")
                        fillddlIssueID(ddlOriginTypeID.SelectedValue, "")
                        fillddlSendTo()
                        Session("SourceDetailTable") = CreateSourceDetailTable()
                        Me.LoadSourceDetail(Session("SourceDetailTable"))
                    End If
                    'For i = 0 To _myTable.Rows.Count - 1
                    '    If _myTable.Rows(i)("Name") = "MaterialDispatch.aspx" And _myTable.Rows(i)("Group_Type_ID") = "1" Then   '' 1=Prepared By
                    '        'checking MD Form having Prepared by rights
                    '        ViewState("FormID") = _myTable.Rows(i)("Form_ID")
                    '        'ViewState("MakeID") = User.Identity.Name
                    '        setDefaults()
                    '        'ViewState("PreparedBy") = User.Identity.Name ' used in fillddlSendTo
                    '        setInputEnabled(True)
                    '        fillDDL()
                    '        fillddlOriginID(ddlOriginTypeID.SelectedValue, "")
                    '        fillddlIssueID(ddlOriginTypeID.SelectedValue, "")
                    '        fillddlSendTo()
                    '        Exit For
                    '    End If
                    'Next
                Else
                    txtTransactionID.Text = ViewState("QueryString")
                    txtTransactionID.ReadOnly = True
                    ddlSendTo.Enabled = True
                    btnSave.Visible = True
                    'btnReset.Visible = False
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), MaterialDispatchFormID) Then
                        Dim rows() As DataRow
                        rows = CType(Session("InventoryUserRights"), DataTable).Select("Form_ID=" + MaterialDispatchFormID.ToString())
                        fillDDL()
                        fillData()
                        'fillddlItemID()
                        fillddlSendTo()  ' first data come to textboxes then fill ddlsendto due to "txtpreparedby.text"
                        If ViewState("SentTo") <> User.Identity.Name Then
                            setInputEnabled(False)
                            Exit Sub
                        End If

                        If UtilityMethods.IsRightAllowed(rows(0), "CanPrepare") And txtPreparedBy.ToolTip = Session("UserName") Then    '' 1=Prepared By

                            If txtReceivedBy.Text = "" Then   '' 1=Prepared By
                                setInputEnabled(True)
                            Else
                                ddlSendTo.Enabled = False
                                btnSave.Visible = False
                            End If
                        End If
                        If UtilityMethods.IsRightAllowed(rows(0), "CanCheck") Then                           '' 2=Checked By
                            If txtCheckedBy.Text = "" Then
                                txtCheckedBy.Text = Session("UserName")
                                txtCheckedBy.ToolTip = Session("UserName")
                                txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                                setInputEnabled(True)
                                chkCheckedByApproved.Enabled = True
                            End If
                        End If
                        If UtilityMethods.IsRightAllowed(rows(0), "CanApprove1") Then '' 3=Approved By (Received By)
                            If txtReceivedBy.Text = "" Then
                                txtReceivedBy.Text = Session("UserName")
                                txtReceivedBy.ToolTip = Session("UserName")
                                txtReceivedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                                chkReceivedByApproved.Enabled = True
                            Else
                                ddlSendTo.Enabled = False
                                btnSave.Visible = False
                            End If
                        End If
                        'If UtilityMethods.IsRightAllowed(rows(0), "CanView") Then '' 5=View
                        '    'ddlSendTo.Enabled = False
                        '    'btnSave.Visible = False
                        '    'Exit For
                        'End If
                    End If
                    'For i = 0 To _myTable.Rows.Count - 1
                    '    If _myTable.Rows(i)("Name") = "MaterialDispatch.aspx" Then

                    '        ViewState("FormID") = _myTable.Rows(i)("Form_ID")
                    '        fillDDL()
                    '        fillData()
                    '        fillddlSendTo()  ' first data come to textboxes then fill ddlsendto due to "txtpreparedby.text"

                    '        If ViewState("SentTo") <> User.Identity.Name Then
                    '            Exit For
                    '        End If

                    '        If _myTable.Rows(i)("Group_Type_ID") = "1" And txtPreparedBy.ToolTip = Session("UserName") Then    '' 1=Prepared By

                    '            If txtReceivedBy.Text = "" Then   '' 1=Prepared By
                    '                setInputEnabled(True)
                    '            Else
                    '                ddlSendTo.Enabled = False
                    '                btnSave.Visible = False
                    '            End If
                    '            'Exit For

                    '        ElseIf _myTable.Rows(i)("Group_Type_ID") = "2" Then                           '' 2=Checked By
                    '            If txtCheckedBy.Text = "" Then
                    '                txtCheckedBy.Text = Session("UserName")
                    '                txtCheckedBy.ToolTip = Session("UserName")
                    '                txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                    '                setInputEnabled(True)
                    '                chkCheckedByApproved.Enabled = True
                    '            End If
                    '            'Exit For

                    '        ElseIf _myTable.Rows(i)("Group_Type_ID") = 3 Then '' 3=Approved By (Received By)
                    '            If txtReceivedBy.Text = "" Then
                    '                txtReceivedBy.Text = Session("UserName")
                    '                txtReceivedBy.ToolTip = Session("UserName")
                    '                txtReceivedDate.Text = String.Format("{0:dd/MM/yyyy}", Date.Today)
                    '                chkReceivedByApproved.Enabled = True
                    '            Else
                    '                ddlSendTo.Enabled = False
                    '                btnSave.Visible = False
                    '            End If
                    '            'Exit For

                    '        ElseIf _myTable.Rows(i)("Group_Type_ID") = 5 Then '' 5=View
                    '            'ddlSendTo.Enabled = False
                    '            'btnSave.Visible = False
                    '            'Exit For
                    '        End If
                    '    End If
                    'Next

                    'If txtReceivedBy.Text.Trim.Length > 0 And chkReceivedByApproved.Checked Then
                    '    ddlSendTo.Enabled = False
                    '    btnSave.Visible = False
                    'End If
                End If

                'If i = _myTable.Rows.Count Then
                'Response.Write("<Script Language=JavaScript>window.location.href='../default.aspx'</Script>")
                '    'Web.UI.ScriptManager.RegisterStartupScript(updatepanel1, Me.GetType(), "click", "window.location.href='default.aspx'", True) 'for no Rights= (Checkedby & Approvedby & nothing)
                'End If
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnAddItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddItem.Click
        Dim _myTable As DataTable
        Dim _ReturnValue(), _MDDate(), _RetVal, _ActivityType, _SendingReasons As String
        Try
            revTransactionID.Enabled = False
            rfvTransactionID.Enabled = False
            rfvMDDate.Enabled = True
            revMDDate.Enabled = True
            rfvOriginID.Enabled = True
            rfvOriginTypeID.Enabled = True
            rfvIssueID.Enabled = True
            rfvIssueTypeID.Enabled = True
            rfvIssueRef.Enabled = True
            rfvPreparedBy.Enabled = True
            rfvPreparedDate.Enabled = True
            revPreparedDate.Enabled = True
            rfvPurposeID.Enabled = True
            rfvTransportationType.Enabled = True
            rfvTransportationRef.Enabled = True
            rfvSendTo.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then

                _MDDate = txtMDDate.Text.Split("/")
                _MDDate(0) = _MDDate(2) & "-" & _MDDate(1) & "-" & _MDDate(0)

                If ViewState("RecFound") = "0" Then
                    Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
                    Me.txtSendingReason.Text = Me.txtSendingReason.Text.Replace("'", "''")

                    _myTable = _cls.QueryTable("Select (Max(Right(Year(Start_Date), 2))+ Right(Year(Max(End_Date)), 2)) Year From SETUP_FINANCIAL_YEAR_MASTER")
                    Dim strYear As String = _myTable.Rows(0)(0)

                    ' _myTable = _cls.QueryTable("Select SUBSTRING(CONVERT(VARCHAR,10001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,5,4)) END)),2,4) Transaction_ID From Material_Dispatch_Master where left(Transaction_ID, 4) = '" & strYear & "'")
                    _myTable = _cls.QueryTable("Select SUBSTRING(CONVERT(VARCHAR,100001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,8,5)) END)),2,5) Transaction_ID From Material_Dispatch_Master where SUBSTRING(Transaction_ID, 4, 4) = '" & strYear & "'")

                    If _myTable.Rows.Count > 0 Then
                        '    txtTransactionID.Text = strYear & _myTable.Rows(0)("Transaction_ID")
                        txtTransactionID.Text = "MDI" & strYear & _myTable.Rows(0)("Transaction_ID")
                        txtTransactionID.ReadOnly = True
                    End If

                    _SendingReasons = Me.txtSendingReason.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)

                    _RetVal = _cls.Insert("Insert Into Material_Dispatch_master (Transaction_ID,External_Ref_No,Dispatch_Date,Origin_Type,Origin_ID,Issue_Type,Issue_ID,Purpose_ID,Remarks,Source_Ref_No,Transportation_Type,Make_ID, Make_Date,Sent_To,Sent_By,Sending_Reason) Values ('" & txtTransactionID.Text.Trim.ToUpper & "', '" & txtTransportationRef.Text.Trim & "','" & _MDDate(0) & "', '" & ddlOriginTypeID.SelectedValue & "', '" & ddlOriginID.SelectedValue & "', '" & ddlIssueTypeID.SelectedValue & "', '" & ddlIssueID.SelectedValue & "', '" & ddlPurposeID.SelectedValue & "', '" & txtRemarks.Text & "', '" & txtIssueRef.Text.Trim.ToUpper & "', '" & ddlTransportationType.SelectedValue & "','" & User.Identity.Name & "', getdate(), '" & ddlSendTo.SelectedValue & "','" & User.Identity.Name & "','" & _SendingReasons & "')")

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                        Exit Sub
                    Else
                        _ActivityType = "Insert"

                        InsertSourceItems()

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
                Else
                    InsertSourceItems()
                End If
            
                'fillDGMaterialDispatchDetail()
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try

    End Sub

    Public Sub InsertSourceItems()
        ' Insert Source Items
        'Dim dt As DataTable = Session(txtTransactionID.Text.Trim + "SourceDetailTable")
        Dim dt As DataTable = Session("SourceDetailTable")
        Dim str, sourceTransactionID As String
        For r As Integer = 0 To dt.Rows.Count - 1
            str = IIf(IsDBNull(dt.Rows(r)("Source_Transaction_ID")), String.Empty, dt.Rows(r)("Source_Transaction_ID"))
            sourceTransactionID = sourceTransactionID & "'" & str & "',"
        Next
        If sourceTransactionID.Length > 0 Then
            sourceTransactionID = sourceTransactionID.Substring(0, sourceTransactionID.Length - 1)
        End If
        If gvPOSourceDetail.Rows.Count > 0 Then
            If dt.Rows(0)("Source_Transaction_ID").ToString.Trim.ToUpper.StartsWith("MPR") Then
                fillDGMaterialDispatchDetailWithMPR(sourceTransactionID)
            Else
                fillDGMaterialDispatchDetailWithPO(sourceTransactionID)
            End If
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _MDDate(), _RetVal, _ActivityType, _SendingReasons As String
        Dim _insert As Boolean = False
        _myCnn = New SqlConnection(UserProfileInfo.GetProfile.ConnectionString)
        'System.Configuration.ConfigurationManager.ConnectionStrings("SQLConnectionStringInventory").ConnectionString
        Try
            ''revTransactionID.Enabled = True
            rfvTransactionID.Enabled = True

            rfvMDDate.Enabled = True
            revMDDate.Enabled = True
            rfvOriginID.Enabled = True
            rfvOriginTypeID.Enabled = True
            rfvIssueID.Enabled = True
            rfvIssueTypeID.Enabled = True
            rfvIssueRef.Enabled = True
            rfvPreparedBy.Enabled = True
            rfvPreparedDate.Enabled = True
            revPreparedDate.Enabled = True
            rfvPurposeID.Enabled = True
            rfvTransportationType.Enabled = True
            rfvTransportationRef.Enabled = True
            rfvSendTo.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then
                _MDDate = txtMDDate.Text.Split("/")
                _MDDate(0) = _MDDate(2) & "-" & _MDDate(1) & "-" & _MDDate(0)

                If ViewState("RecFound") = "1" Then
                    _myCnn.Open()
                    _myTrans = _myCnn.BeginTransaction

                    Me.txtSendingReasonEdit.Text = Me.txtSendingReasonEdit.Text.Replace("'", "''")
                    Me.txtSendingReason.Text = Me.txtSendingReason.Text.Replace("'", "''")
                    _SendingReasons = Me.txtSendingReason.Text & Chr(13) & Me.txtSendingReasonEdit.Text & " " & Session("UserName") & " " & String.Format("{0:dd/MM/yyyy HH:mm}", Date.Now)

                    If txtPreparedBy.ToolTip = Session("UserName") Then
                        _RetVal = _cls.Insert(_myCnn, _myTrans, "update Material_Dispatch_master set External_Ref_No='" & txtTransportationRef.Text.Trim.ToUpper & "',Origin_Type='" & ddlOriginTypeID.SelectedValue & "',Origin_ID='" & ddlOriginID.SelectedValue & "',Issue_Type='" & ddlIssueTypeID.SelectedValue & "',Issue_ID='" & ddlIssueID.SelectedValue & "',Purpose_ID='" & ddlPurposeID.SelectedValue & "',Dispatch_Date='" & _MDDate(0) & "',Remarks='" & txtRemarks.Text & "',Transportation_Type='" & ddlTransportationType.SelectedValue & "',Source_Ref_No='" & txtIssueRef.Text.Trim.ToUpper & "', Edit_By='" & User.Identity.Name & "', Edit_Date= getdate(), Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                        _insert = True
                        _ActivityType = "Edit"
                        Application("DSMDMaster") = Nothing   ' used in TransactionStatus
                    End If

                    If chkCheckedByApproved.Checked = True And txtCheckedBy.ToolTip = Session("UserName") Then
                        _RetVal = _cls.Insert(_myCnn, _myTrans, "update Material_Dispatch_master set External_Ref_No='" & txtTransportationRef.Text.Trim.ToUpper & "',Origin_Type='" & ddlOriginTypeID.SelectedValue & "',Origin_ID='" & ddlOriginID.SelectedValue & "',Issue_Type='" & ddlIssueTypeID.SelectedValue & "',Issue_ID='" & ddlIssueID.SelectedValue & "',Purpose_ID='" & ddlPurposeID.SelectedValue & "',Dispatch_Date='" & _MDDate(0) & "',Remarks='" & txtRemarks.Text & "',Transportation_Type='" & ddlTransportationType.SelectedValue & "',Source_Ref_No='" & txtIssueRef.Text.Trim.ToUpper & "', Edit_By='" & User.Identity.Name & "', Edit_Date= getdate(), Checked_By='" & User.Identity.Name & "',Checked_Date=getdate(), Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                        _insert = True
                        _ActivityType = "CheckedBy"

                    ElseIf chkReceivedByApproved.Checked = True And txtReceivedBy.ToolTip = Session("UserName") Then
                        _RetVal = _cls.Insert(_myCnn, _myTrans, "update Material_Dispatch_master set Received_By='" & User.Identity.Name & "',Received_Date= getdate(),Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                        _insert = True
                        _ActivityType = "ReceivedBy"
                    End If

                    'it will run if a user has viewonly rights 
                    If _insert = False Then
                        _RetVal = _cls.Insert(_myCnn, _myTrans, "update Material_Dispatch_master set Sent_To='" & ddlSendTo.SelectedValue & "',Sent_By='" & User.Identity.Name & "',Sending_Reason='" & _SendingReasons & "' where Transaction_ID='" & txtTransactionID.Text.Trim & "'")
                    End If

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                        _myTrans.Rollback()
                    Else
                        _myTrans.Commit()
                        Session("Items") = Nothing
                        Session("dtDepartment") = Nothing
                        Session("dtSupplier") = Nothing

                        If (_ActivityType = "Edit" Or _ActivityType = "CheckedBy") And txtIssueRef.Text <> "0" And txtIssueRef.Text <> "" Then
                            If ViewState("DGUpdated") = "yes" Then
                                _RetVal = _cls.Insert("INSERT INTO Material_Dispatch_Detail (Transaction_ID, Item_ID,Quantity,Serial_No) select '" & txtTransactionID.Text.Trim.ToUpper & "', Item_ID,Quantity,Serial_No from Issue_detail where Transaction_ID='" & txtIssueRef.Text.Trim & "'")
                                _ReturnValue = _RetVal.Split(";")

                                If _ReturnValue(0) = "0" Then
                                    lblerror.Text = _ReturnValue(1)
                                    Exit Sub
                                End If
                            End If
                        End If

                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                        Alert.Show(_ReturnValue(1))
                        'Web.UI.ScriptManager.RegisterStartupScript(updatepanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                        'sendMail()

                        If _insert = True Then
                            'saving User Activity Log
                            _RetVal = _cls.Insert("Insert Into Setup_user_Activity_Detail (User_ID,Form_ID,Activity_Type,Activity_Date,Transaction_ID) values ('" & User.Identity.Name & "', '" & ViewState("FormID") & "','" & _ActivityType & "', getdate(), '" & txtTransactionID.Text.Trim.ToUpper & "')")
                            _ReturnValue = _RetVal.Split(";")

                            If _ReturnValue(0) = "0" Then
                                lblerror.Text = _ReturnValue(1)
                            Else
                                lblerror.Text = ""
                            End If
                        End If

                        If ViewState("QueryString") = "" Then
                            ' txtClear()
                            'Response.Write("<Script Language=JavaScript>window.location.href='default.aspx'</Script>")
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href='MaterialDispatchList.aspx'", True)
                            sendMail()
                        Else
                            'Response.Write("<Script Language=JavaScript>window.location.href='transactionstatus.aspx?update=1'</Script>")
                            ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "click1", "window.location.href='MaterialDispatchList.aspx'", True)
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
        Dim _OriginID, _IssueID As Integer
        Try
            ''revTransactionID.Enabled = True
            rfvTransactionID.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then


                _myTable = _cls.QueryTable("select r.external_ref_No,convert(varchar,r.Dispatch_Date,103) 'Dispatch_Date' ,r.Origin_Type,r.Origin_ID,r.Issue_Type,r.Issue_ID,r.Purpose_ID,r.Remarks,r.Source_Ref_No,r.Transportation_Type,(SEPM1.First_Name + ' ' + ISNULL(NULLIF(SEPM1.Middle_Name, '') + ' ', '') + '' + SEPM1.Last_Name) 'Make_Name',r.Make_ID,convert(varchar,r.Make_Date,103) Make_Date,r.Sending_Reason,(SEPM2.First_Name + ' ' + ISNULL(NULLIF(SEPM2.Middle_Name, '') + ' ', '') + '' + SEPM2.Last_Name) 'Received_Name',r.Received_By,convert(varchar,r.Received_Date,103) Received_Date,(SEPM3.First_Name + ' ' + ISNULL(NULLIF(SEPM3.Middle_Name, '') + ' ', '') + '' + SEPM3.Last_Name) 'Checked_Name',r.Checked_By,convert(varchar,r.Checked_Date,103) Checked_Date,r.Sent_To from Material_Dispatch_master r Left Outer Join setup_employee_personal_master SEPM1 On SEPM1.User_ID=r.Make_ID Left Outer Join setup_employee_personal_master SEPM2 On SEPM2.User_ID=r.Received_By left Outer Join setup_employee_personal_master SEPM3 On SEPM3.User_ID=r.Checked_By where r.Transaction_id='" & txtTransactionID.Text & "'")

                If _myTable.Rows.Count > 0 Then

                    txtMDDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Dispatch_Date"))
                    If _myTable.Rows(0)("Make_ID") <> "" Then
                        txtPreparedBy.Text = IIf(_myTable.Rows(0).IsNull("Make_Name"), _myTable.Rows(0)("Make_ID"), _myTable.Rows(0)("Make_Name"))
                        txtPreparedBy.ToolTip = _myTable.Rows(0)("Make_ID").ToString.ToLower()
                        'ViewState("MakeID") = _myTable.Rows(0)("Make_ID")
                        txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Make_Date"))
                    End If

                    txtPreparedDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Make_Date"))
                    txtRemarks.Text = _myTable.Rows(0)("Remarks")
                    txtTransportationRef.Text = _myTable.Rows(0)("External_Ref_No")
                    Me.txtIssueRef.Text = IIf(_myTable.Rows(0).IsNull("Source_Ref_No"), "", _myTable.Rows(0)("Source_Ref_No"))
                    ddlOriginTypeID.SelectedValue = IIf(_myTable.Rows(0).IsNull("Origin_Type"), "W", _myTable.Rows(0)("Origin_Type"))
                    ddlIssueTypeID.SelectedValue = IIf(_myTable.Rows(0).IsNull("issue_Type"), "W", _myTable.Rows(0)("issue_Type"))
                    ddlPurposeID.SelectedValue = IIf(_myTable.Rows(0).IsNull("Purpose_ID"), 1, _myTable.Rows(0)("Purpose_ID"))
                    ddlTransportationType.SelectedValue = IIf(_myTable.Rows(0).IsNull("Transportation_Type"), "C", _myTable.Rows(0)("Transportation_Type"))
                    txtSendingReason.Text = IIf(_myTable.Rows(0).IsNull("Sending_Reason"), "", _myTable.Rows(0)("Sending_Reason"))

                    'If ddlIssueRef.SelectedValue = "" Then
                    '    ' it's required when SOURCE ref no not exist in ddlIssueRef
                    '    ddlIssueRef.Items.Add(_myDs.Tables(0).Rows(0)("Source_Ref_No"))
                    '    ddlIssueRef.SelectedValue = _myDs.Tables(0).Rows(0)("Source_Ref_No")
                    'End If

                    If _myTable.Rows(0)("Checked_By") <> "" Then
                        txtCheckedBy.Text = IIf(_myTable.Rows(0).IsNull("Checked_Name"), _myTable.Rows(0)("Checked_By"), _myTable.Rows(0)("Checked_Name"))
                        txtCheckedBy.ToolTip = _myTable.Rows(0)("Checked_By")
                        txtCheckedDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Checked_Date"))
                        chkCheckedByApproved.Checked = True
                    End If

                    If _myTable.Rows(0)("Received_By") <> "" Then
                        txtReceivedBy.Text = IIf(_myTable.Rows(0).IsNull("Received_Name"), _myTable.Rows(0)("Received_By"), _myTable.Rows(0)("Received_Name"))
                        txtReceivedBy.ToolTip = _myTable.Rows(0)("Received_By")
                        txtReceivedDate.Text = String.Format("{0:dd/MM/yyyy}", _myTable.Rows(0)("Received_Date"))
                        chkReceivedByApproved.Checked = True
                    End If

                    ViewState("SentTo") = IIf(_myTable.Rows(0).IsNull("Sent_To"), "", _myTable.Rows(0)("Sent_To"))
                    _OriginID = IIf(_myTable.Rows(0).IsNull("Origin_ID"), "", _myTable.Rows(0)("Origin_ID"))
                    _IssueID = IIf(_myTable.Rows(0).IsNull("Issue_ID"), "", _myTable.Rows(0)("Issue_ID"))

                    fillddlOriginID(ddlOriginTypeID.SelectedValue, _OriginID)
                    ddlOriginID.SelectedValue = _OriginID
                    fillddlIssueID(ddlIssueTypeID.SelectedValue, _IssueID)
                    ddlIssueID.SelectedValue = _IssueID

                    ViewState("RecFound") = "1"
                    ' _ID = txtTransactionID.Text
                    txtTransactionID.ReadOnly = True
                    fillDGMaterialDispatchDetail()
                    'Me.LoadSourceDetail(Session(txtTransactionID.Text.Trim + "SourceDetailTable"))
                Else
                    'ClientScript.RegisterStartupScript(Me.GetType, "alert6", "alert('The record does not exist!')", True)
                    Alert.Show("The record does not exist!")
                    'Web.UI.ScriptManager.RegisterStartupScript(updatepanel1, Me.GetType(), "alert", "alert('The record does not exist!')", True)
                    ' txtClear()
                End If
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

            '_myds = nothing
        End Try
    End Sub

    'Private Sub btnReset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReset.Click
    '    txtClear()
    'End Sub

    Private Sub ddlOriginTypeID_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlOriginTypeID.SelectedIndexChanged
        fillddlOriginID(ddlOriginTypeID.SelectedValue, "")
    End Sub

    Private Sub ddlIssueTypeID_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlIssueTypeID.SelectedIndexChanged
        fillddlIssueID(ddlIssueTypeID.SelectedValue, "")
    End Sub

    Private Sub dgMaterialDispatchDetail_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles dgMaterialDispatchDetail.ItemCommand
        Dim _RetVal, _ReturnValue() As String
        Dim hdItemCode As HiddenField
        Dim txtItem, txtQuantity, txtSerialNo, txtPO_Transaction_ID, txtMPR_Transaction_ID, txtItem_Description As TextBox
        Dim ddlDepartment, ddlSupplier As DropDownList
        Dim rfvQuantity As RequiredFieldValidator

        Try
            Select Case e.CommandName
                Case "Insert"
                    'Read in the values of the TextBoxes
                    txtMPR_Transaction_ID = e.Item.FindControl("txtMPR_Transaction_ID")
                    txtPO_Transaction_ID = e.Item.FindControl("txtPO_Transaction_ID")
                    txtItem = e.Item.FindControl("txtitem")
                    hdItemCode = e.Item.FindControl("hdnitemCode")
                    txtItem_Description = e.Item.FindControl("txtItem_Description")
                    txtSerialNo = e.Item.FindControl("Add_SerialNo")
                    txtQuantity = e.Item.FindControl("Add_Quantity")
                    ddlSupplier = e.Item.FindControl("ddlSupplierID")
                    ddlDepartment = e.Item.FindControl("ddlDepartmentID")
                    'rfvItem = e.Item.FindControl("rfvItem")
                    'rfvItem.Enabled = True
                    rfvQuantity = e.Item.FindControl("rfvQuantity")
                    rfvQuantity.Enabled = True

                    If IsItemValid(hdItemCode.Value) = False Then
                        Me.lblerror.Text = "The item does not exist in the inventory!"
                        Exit Sub
                    End If

                    Page.Validate()
                    If Page.IsValid = True Then
                        If txtQuantity.Text > 0 Then
                            lblerror.Text = ""
                        Else
                            lblerror.Text = "Quantity must be greater than 0!"
                            Exit Sub
                        End If

                        _RetVal = _cls.Insert("INSERT INTO Material_Dispatch_Detail (Transaction_ID,Item_ID,Quantity,Serial_No,PO_Transaction_ID,MPR_Transaction_ID,Item_Description,Supplier_ID,Department_ID) VALUES ('" & txtTransactionID.Text.Trim.ToUpper & "','" & hdItemCode.Value & "', '" & txtQuantity.Text.Trim & "', '" & txtSerialNo.Text.Trim & "','" & txtPO_Transaction_ID.Text.Trim & "','" & txtMPR_Transaction_ID.Text.Trim & "','" & txtItem_Description.Text.Trim & "','" & ddlSupplier.SelectedValue & "','" & ddlDepartment.SelectedValue & "')")
                        _ReturnValue = _RetVal.Split(";")

                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                        Else
                            ' Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                        End If

                        'Rebind the DataGrid
                        dgMaterialDispatchDetail.EditItemIndex = -1
                        fillDGMaterialDispatchDetail() 'BindData()
                    End If

                    'Case "Update"
                    '    txtItem = e.Item.FindControl("Edit_Item")
                    '    txtQuantity = e.Item.FindControl("Edit_Quantity")
                    '    txtSerialNo = e.Item.FindControl("Edit_SerialNo")

                    '    rfvItem = e.Item.FindControl("rfvItemEdit")
                    '    rfvItem.Enabled = True
                    '    rfvQuantity = e.Item.FindControl("rfvQuantityEdit")
                    '    rfvQuantity.Enabled = True
                    '    revQuantity = e.Item.FindControl("revQuantityEdit")
                    '    revQuantity.Enabled = True

                    '    Page.Validate()
                    '    If Page.IsValid = True Then
                    '        If txtQuantity.Text > 0 Then
                    '            lblerror.Text = ""
                    '        Else
                    '            lblerror.Text = "Quantity must be greater than 0."
                    '            Exit Sub
                    '        End If

                    '        _RetVal = _cls.Insert("update Material_Dispatch_detail set Item_ID = '" & hdnitemCode.Value & "', Quantity = '" & txtQuantity.Text.Trim & "', Serial_No = '" & txtSerialNo.Text.Trim & "',PO_Transaction_ID='" & txtPO_Transaction_ID.Text & "',MPR_Transaction_ID='" & txtMPR_Transaction_ID.Text & "',Item_Description='" & txtItem_Description.Text & "',Supplier_ID= '" & ddlSupplier.SelectedValue & "',Department_ID= '" & ddlDepartment.SelectedValue & "' where ID = '" & ViewState("ItemUniqueID") & "'")
                    '        _ReturnValue = _RetVal.Split(";")

                    '        If _ReturnValue(0) = "0" Then
                    '            lblerror.Text = _ReturnValue(1)
                    '        Else
                    '            'Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel1, Me.GetType(), "alert", "alert('" & _ReturnValue(1) & "')", True)
                    '        End If
                    '        'Rebind the DataGrid
                    '        dgMaterialDispatchDetail.ShowFooter = True
                    '        dgMaterialDispatchDetail.EditItemIndex = -1
                    '        fillDGMaterialDispatchDetail() 'BindData()
                    '    End If

                Case "Cancel"
                    dgMaterialDispatchDetail.ShowFooter = True
                    dgMaterialDispatchDetail.EditItemIndex = -1
                    fillDGMaterialDispatchDetail() 'BindData()

                    'Case "Edit"
                    '    ViewState("ItemUniqueID") = CType(dgMaterialDispatchDetail.DataKeys(e.Item.ItemIndex), String)
                    '    dgMaterialDispatchDetail.ShowFooter = False
                    '    dgMaterialDispatchDetail.EditItemIndex = e.Item.ItemIndex
                    '    fillDGMaterialDispatchDetail()

                Case "Delete"
                    ViewState("ItemUniqueID") = CType(dgMaterialDispatchDetail.DataKeys(e.Item.ItemIndex), String)

                    _RetVal = _cls.Insert("Delete From Material_Dispatch_detail where ID = '" & ViewState("ItemUniqueID") & "'")
                    _ReturnValue = _RetVal.Split(";")

                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                    Else
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('The record has been deleted successfully!')", True)
                        Alert.Show("The record has been deleted successfully!")
                        'Web.UI.ScriptManager.RegisterStartupScript(updatepanel1, Me.GetType(), "alert", "alert('The record has been deleted successfully.')", True)
                    End If

                    dgMaterialDispatchDetail.ShowFooter = True
                    dgMaterialDispatchDetail.EditItemIndex = -1
                    fillDGMaterialDispatchDetail()
            End Select
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnDeleteItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDeleteItem.Click
        Dim _RetVal, _ReturnValue() As String
        Try
            _RetVal = _cls.Insert("Delete From Material_Dispatch_detail where Transaction_ID= '" & txtTransactionID.Text.Trim & "'")
            _ReturnValue = _RetVal.Split(";")

            If _ReturnValue(0) = "0" Then
                lblerror.Text = _ReturnValue(1)
            Else
                'Response.Write("<Script Language=JavaScript>alert('The items have been deleted successfully.')</Script>")
                'ClientScript.RegisterStartupScript(Me.GetType, "alert6", "alert('The items have been deleted successfully!')", True)
                Alert.Show("The items have been deleted successfully!")
            End If

            Me.txtIssueRef.Enabled = True
            btnAddItem.Visible = True
            'ddlIssueRef.SelectedIndex = 0
            dgMaterialDispatchDetail.Visible = False

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    'Private Sub btnBack_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnBack.Click
    '    'Response.Write("<Script Language=JavaScript>window.location.href ='javascript:history.go(-1)' </Script>")
    '    '  Web.UI.ScriptManager.RegisterStartupScript(updatepanel1, Me.GetType(), "click", "window.location.href ='javascript:history.go(-1)'", True)
    'End Sub

    Private Sub lbtnIssueRef_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbtnIssueRef.Click
        Dim _IssueText As String = Me.txtIssueRef.Text.Trim ' ddlIssueRef.SelectedItem.Text.Split("-")
        'Response.Write("<Script Language=JavaScript>window.open('issue.aspx?TransactionID=" & ddlIssueRef.SelectedValue & "&FormID=" & _IssueText(1) & "')</Script>")
        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString(), "window.open('issue.aspx?TransactionID=" & Me.txtIssueRef.Text.Trim & "&FormID=" & _IssueText(1) & "')", True)
    End Sub

    Protected Sub dgMaterialDispatchDetail_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles dgMaterialDispatchDetail.Load
        If Me.dgMaterialDispatchDetail.Items.Count > 0 And Me.dgMaterialDispatchDetail.Columns(0).Visible = True Then
            btnDeleteItem.Visible = True
        Else
            btnDeleteItem.Visible = False
        End If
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
            Dim _obj As New MaterialDispatch_Detail
            dt = _obj.GetItemMasterData("").Tables(0)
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

    Public Sub txtitem_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim footerIndex As Integer = Me.dgMaterialDispatchDetail.Controls(0).Controls.Count - 1
            Dim hdnItemCode As HiddenField
            Dim lblMeasurementUnit As Label = CType(Me.dgMaterialDispatchDetail.Controls(0).Controls(footerIndex).FindControl("lblMeasurementUnit"), Label)
            hdnItemCode = CType(Me.dgMaterialDispatchDetail.Controls(0).Controls(footerIndex).FindControl("hdnItemCode"), HiddenField)

            Dim ItemID As String = CType(sender, TextBox).Text.Substring(CType(sender, TextBox).Text.IndexOf("-- ") + 2).Trim

            If ItemID <> "" Then
                If IsItemValid(ItemID) Then
                    hdnItemCode.Value = ItemID.Trim.ToUpper
                    Dim ds As DataSet = _objDataDetail.GetItemData(ItemID.Trim.ToUpper)
                    If ds IsNot Nothing Then
                        lblMeasurementUnit.Text = ds.Tables(0).Rows(0)("Measurement_Type")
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

    Protected Sub gvPOSourceDetail_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvPOSourceDetail.RowCommand

        If e.CommandName.Equals("Add") Then
            'hdnPOSD.Value = True
            Dim txtSourceTransactionID As TextBox = DirectCast(Me.gvPOSourceDetail.FooterRow.FindControl("txtSourceTransactionIDAdd"), TextBox)
            Dim rfvSourceTransactionID As RequiredFieldValidator = DirectCast(Me.gvPOSourceDetail.FooterRow.FindControl("rfvSourceTransactionIDAdd"), RequiredFieldValidator)
            rfvSourceTransactionID.Enabled = True

            Page.Validate()
            If Page.IsValid Then

                Dim dt As DataTable = Session("SourceDetailTable")
                If dt.Rows.Count > 0 And Not String.IsNullOrEmpty(dt.Rows(0)(1).ToString) Then
                    If Not txtSourceTransactionID.Text.StartsWith(dt.Rows(0)(1).ToString.Substring(0, 3)) Then
                        lblerror.Text = "All Source Detail ID's type must be similar to first ID."
                        Return
                    Else
                        lblerror.Text = String.Empty
                    End If
                End If

                If Me.gvPOSourceDetail.Rows(0).Visible = False Then
                    dt.Rows.Clear()
                End If

                Dim dr As DataRow = dt.NewRow()

                dr("Source_Detail_ID") = ViewState("SourceDetailID") + 1
                dr("Source_Transaction_ID") = txtSourceTransactionID.Text.Trim

                dt.Rows.Add(dr)
                dt.AcceptChanges()

                ViewState("SourceDetailID") = ViewState("SourceDetailID") + 1
                Session(txtTransactionID.Text.Trim + "SourceDetailTable") = dt

                Me.gvPOSourceDetail.DataSource = dt
                Me.gvPOSourceDetail.DataBind()
            End If
            End If
    End Sub

    Protected Sub gvPOSourceDetail_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvPOSourceDetail.RowEditing
        Dim dt As DataTable = Session("SourceDetailTable")
        Me.gvPOSourceDetail.ShowFooter = False
        Me.gvPOSourceDetail.EditIndex = e.NewEditIndex
        Me.LoadSourceDetail(dt)
    End Sub

    Protected Sub gvPOSourceDetail_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles gvPOSourceDetail.RowUpdating
        'hdnPOSD.Value = True
        Dim txtSourceTransactionID As TextBox = DirectCast(Me.gvPOSourceDetail.Rows(e.RowIndex).FindControl("txtSourceTransactionIDEdit"), TextBox)
        Dim rfvSourceTransactionID As RequiredFieldValidator = DirectCast(Me.gvPOSourceDetail.Rows(e.RowIndex).FindControl("rfvSourceTransactionIDEdit"), RequiredFieldValidator)
        rfvSourceTransactionID.Enabled = True

        Page.Validate()
        If Page.IsValid Then
            ViewState("Selected_SourceDetailID") = Me.gvPOSourceDetail.DataKeys(e.RowIndex).Values(0).ToString()

            Dim dt As DataTable = Session("SourceDetailTable")
            Dim dr() As DataRow = dt.Select("Source_Detail_ID=" + ViewState("Selected_SourceDetailID"))

            dr(0)("Source_Detail_ID") = ViewState("Selected_SourceDetailID")
            dr(0)("Source_Transaction_ID") = txtSourceTransactionID.Text.Trim

            dt.AcceptChanges()

            Session(txtTransactionID.Text.Trim + "SourceDetailTable") = dt
            Me.gvPOSourceDetail.ShowFooter = True
            Me.gvPOSourceDetail.EditIndex = -1
            Me.gvPOSourceDetail.DataSource = dt
            Me.gvPOSourceDetail.DataBind()

        End If
    End Sub

    Protected Sub gvPOSourceDetail_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles gvPOSourceDetail.RowCancelingEdit
        Me.gvPOSourceDetail.ShowFooter = True
        Me.gvPOSourceDetail.EditIndex = -1

        Me.gvPOSourceDetail.DataSource = Session("SourceDetailTable")
        Me.gvPOSourceDetail.DataBind()
    End Sub

    Protected Sub gvPOSourceDetail_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvPOSourceDetail.RowDeleting
        'hdnPOSD.Value = True
        'ViewState("Selected_MPRItemDetailID") = Me.gvItemDetail.DataKeys(e.RowIndex).Values(0).ToString()

        Dim dt As DataTable = Session("SourceDetailTable")
        'Dim dr() As DataRow = dt.Select("MPR_Item_Detail_ID=" & ViewState("Selected_MPRItemDetailID"))

        dt.Rows(e.RowIndex).Delete()
        dt.AcceptChanges()

        Session(txtTransactionID.Text.Trim + "SourceDetailTable") = dt
        Me.LoadSourceDetail(dt)

    End Sub



    'Protected Sub ddlIssueRef_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlIssueRef.SelectedIndexChanged
    '    Try
    '        If ddlIssueRef.SelectedValue = "-- More --" Then
    '            fillddlIssueRef()
    '        End If

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub

#End Region
End Class
