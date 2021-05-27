Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL
Imports System.Web.Services

Partial Class WebInventory_ItemHistoryReportAll
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Private _objDataDetail As Issue_Detail
    Private Const pageSize As Integer = 30
    Dim FormID As Integer = 178
#End Region

#Region " Procedure "

    Private Sub fillDDL()
        Try
            'fillddlItem()
            fillddlWarehouse()
            AppUtility.setConfig()
            fillddlOriginType()
            fillddlOriginID("0")
            Me.fillddlPurpose()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    'Private Sub fillddlItem()
    '    Dim _myTable As DataTable
    '    Try
    '        _myTable = _cls.QueryTable("select Item_ID ID,Name from inventory_setup_Item_master order by 2")

    '        ddlItemID.DataSource = _myTable
    '        ddlItemID.DataMember = _myTable.TableName
    '        ddlItemID.DataTextField = "Name"
    '        ddlItemID.DataValueField = "ID"
    '        ddlItemID.DataBind()

    '        Me.ddlItemID.Items.Insert(0, New ListItem("< All >", "0"))

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub

    Private Sub fillddlFormID()
        Dim _myTable As DataTable
        Try
            'lblForm.Visible = True
            ddlFormID.Visible = True

            _myTable = _cls.QueryTable("select f.Form_id , f.name 'Name' from inventory_setup_Form_master f where f.Type=(Select Form_Type_ID from inventory_Setup_Form_Type_Master where Type_Name= '" & Me.ddlTransaction.SelectedItem.ToString & "') order by 2")

            ddlFormID.DataSource = _myTable
            ddlFormID.DataMember = _myTable.TableName
            ddlFormID.DataTextField = "Name"
            ddlFormID.DataValueField = "Form_ID"
            ddlFormID.DataBind()
            Me.ddlFormID.Items.Insert(0, New ListItem("< All >", "0"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlWarehouse()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master order by 2")

            ddlWarehouse.DataSource = _myTable
            ddlWarehouse.DataMember = _myTable.TableName
            ddlWarehouse.DataTextField = "Name"
            ddlWarehouse.DataValueField = "id"
            ddlWarehouse.DataBind()
            Me.ddlWarehouse.Items.Insert(0, New ListItem("< All >", 0))

        Catch ex As Exception
            lblerror.Text = ex.ToString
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

    Function fillddlItemIDs() As DataTable
        ' calling in datagrid
        If Session("ItemsByCategory") Is Nothing Then
            Dim _myTable As DataTable
            _myTable = CType(_objDataDetail.GetItemMasterData("ALL"), DataSet).Tables(0)
            Session("ItemsByCategory") = _myTable
        End If
        Return Session("ItemsByCategory")
    End Function

    'Private Function getDSOriginType() As DataSet
    '    Dim _ds As New DataSet
    '    Try
    '        _ds.ReadXml(Request.PhysicalApplicationPath & "inventory\xml\OriginType.xml")
    '        Return _ds

    '    Catch ex As Exception
    '        Response.Write(ex.ToString)
    '        Return Nothing
    '    End Try
    'End Function
    'Private Sub setDSApplication()
    '    If Application("DSOriginType") Is Nothing Then
    '        Application("DSOriginType") = getDSOriginType()
    '    End If
    '    If Application("DSFinancialDate") Is Nothing Then
    '        Application("DSFinancialDate") = getDSFinancialDate()
    '    End If
    'End Sub
    'Private Function getDSFinancialDate() As DataTable
    '    Dim _myTable As DataTable
    '    Try
    '        _myTable = _cls.QueryTable("select top 1 convert(varchar,Start_Date,101) 'Start_Date', convert(varchar,End_Date,101) 'End_Date'  from SETUP_FINANCIAL_YEAR_MASTER order by start_date desc")
    '        Return _myTable

    '    Catch ex As Exception
    '        Response.Write(ex.ToString)
    '        Return Nothing
    '    End Try
    'End Function

    Private Sub fillddlOriginType()
        Dim _myTable As DataTable
        Try
            'lblOrigin.Visible = True
            ddlOriginType.Visible = True
            _myTable = CType(HttpContext.Current.Session("DSOriginType"), DataSet).Tables(0)

            ddlOriginType.DataSource = _myTable
            ddlOriginType.DataMember = _myTable.TableName
            ddlOriginType.DataTextField = "Name"
            ddlOriginType.DataValueField = "id"
            ddlOriginType.DataBind()
            Me.ddlOriginType.Items.Insert(0, New ListItem("< All >", "0"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try

    End Sub

    Private Sub fillddlOriginID(ByVal _OriginTypeID As String)
        Dim _myTable As DataTable
        Try
            Select Case _OriginTypeID
                Case "C"
                    _myTable = _cls.QueryTable("select CustomerID id,CustomerName Name from customerprofile order by 2")

                Case "S"
                    _myTable = _cls.QueryTable("select Supplier_ID id,supplier_Name name from setup_supplier_master order by 2")

                Case "D"
                    _myTable = _cls.QueryTable("select department_ID id,Name name from setup_department_master order by 2")

                Case "W"
                    _myTable = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master  order by 2")

            End Select

            If _OriginTypeID = "0" Then
                ddlOriginID.Items.Clear()
            Else
                ddlOriginID.DataSource = _myTable
                ddlOriginID.DataMember = _myTable.TableName
                ddlOriginID.DataTextField = "name"
                ddlOriginID.DataValueField = "ID"
                ddlOriginID.DataBind()
            End If
            Me.ddlOriginID.Items.Insert(0, New ListItem("< All >", "0"))

            ddlSite.Items.Clear()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlTransaction()
        'Transaction Type : MRR, MD , Receipt , Issue
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select * from inventory_setup_form_master where Type='2' and Name like '%Issue%' or Name like '%Receipt%' order by 2")  ' FormType=2=Transaction

            ddlTransaction.DataSource = _myTable
            ddlTransaction.DataMember = _myTable.TableName
            ddlTransaction.DataTextField = "Description"
            ddlTransaction.DataValueField = "Form_ID"
            ddlTransaction.DataBind()
            Me.ddlTransaction.Items.Insert(0, New ListItem("< All >", "0"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlSite()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select S.Site_ID,(S.Site_Name+' '+C.City_Name) 'Site_Name' from setup_Site_master S,setup_City_Master C where S.City_ID=C.City_ID And S.Main_Type='" & ddlOriginType.SelectedValue & "' and S.Main_ID='" & ddlOriginID.SelectedValue & "' order by Site_Name ")

            ddlSite.DataSource = _myTable
            ddlSite.DataMember = _myTable.TableName
            ddlSite.DataTextField = "Site_Name"
            ddlSite.DataValueField = "Site_ID"
            ddlSite.DataBind()
            Me.ddlSite.Items.Insert(0, New ListItem("< All >", "0"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlPurpose()
        Dim _myTable As DataTable

        _myTable = _cls.QueryTable("select purpose_id 'ID',Name from setup_Purpose_master order by 2")

        Me.ddlPurpose.DataSource = _myTable
        Me.ddlPurpose.DataTextField = "Name"
        Me.ddlPurpose.DataValueField = "Id"
        Me.ddlPurpose.DataBind()
        Me.ddlPurpose.Items.Insert(0, New ListItem("< All >", "0"))

    End Sub

    Private Sub fillddlRootCategoryID()
        Dim rst As Result = _objDataDetail.GetCategoryData(0)

        If rst.IsSuccessful = True Then
            Me.ddlRootCategoryID.Items.Clear()
            Me.ddlRootCategoryID.Items.Add(New ListItem("< All >", "0"))

            For Each dr As DataRow In rst.ResultSet.Tables(0).Rows
                Dim name As String = dr.Item("CategoryData").ToString.Split("|")(1)
                If dr.Item("CategoryData").ToString.Split("|")(2).Trim <> String.Empty Then
                    name = String.Concat(name, " [", dr.Item("Category_Code"), "]")
                End If
                Dim S As String = New String("-", CStr((dr.Item("Depth") - 1) * 6))
                Me.ddlRootCategoryID.Items.Add(New ListItem(String.Concat(S, Chr(187), " ", name), dr.Item("Category_ID")))

            Next
        Else
            Me.lblerror.Text = rst.Message
        End If
    End Sub

    Private Sub fillGridView1()
        Dim _myDs As DataSet
        'Dim _myTable As DataTable
        Dim _SqlWhereRec = "", _SqlWhereIss = "", _FromDate(), _ToDate() As String
        Dim _myDv As DataView
        Try
            btnFirst.Visible = False
            btnPrevious.Visible = False
            btnNext.Visible = False
            btnLast.Visible = False
            lblCurrentPage.Visible = False
            lbltotalPages.Visible = False
            lblPageText1.Visible = False
            lblPageText2.Visible = False

            If ddlOriginType.SelectedValue <> "0" And ddlOriginType.SelectedValue <> "" Then
                _SqlWhereRec = _SqlWhereRec & " and origin_type='" & ddlOriginType.SelectedValue & "'"
                _SqlWhereIss = _SqlWhereIss & " And Issue_Type='" & ddlOriginType.SelectedValue & "'"
            End If

            If ddlOriginID.SelectedValue <> "0" And ddlOriginID.SelectedValue <> "" Then
                _SqlWhereRec = _SqlWhereRec & " and origin_id='" & ddlOriginID.SelectedValue & "'"
                _SqlWhereIss = _SqlWhereIss & " And Issue_ID='" & ddlOriginID.SelectedValue & "'"
            End If

            If ddlSite.SelectedValue <> "0" And ddlSite.SelectedValue <> "" Then
                _SqlWhereRec = _SqlWhereRec & " and rd.from_site_id='" & ddlSite.SelectedValue & "'"
                _SqlWhereIss = _SqlWhereIss & " And sd.From_Site_ID='" & ddlSite.SelectedValue & "'"
            End If

            If Me.ddlWarehouse.SelectedValue <> "0" And Me.ddlWarehouse.SelectedValue <> "" Then
                _SqlWhereRec = _SqlWhereRec & " and r.Warehouse_ID='" & Me.ddlWarehouse.SelectedValue & "'"
                _SqlWhereIss = _SqlWhereIss & " And r.Warehouse_ID='" & Me.ddlWarehouse.SelectedValue & "'"
            End If

            If txtPHFRef.Text.Trim.Length > 0 Then
                _SqlWhereRec = _SqlWhereRec & " and external_ref_no1='" & txtPHFRef.Text & "'"
                _SqlWhereIss = _SqlWhereIss & " And External_Ref_No2='" & txtPHFRef.Text & "'"
            End If

            If ddlFormID.SelectedValue > "0" Then
                _SqlWhereRec = _SqlWhereRec & " and document_id='" & ddlFormID.SelectedValue & "'"
                _SqlWhereIss = _SqlWhereIss & " And Document_ID='" & ddlFormID.SelectedValue & "'"
            End If

            If txtMRRRef.Text.Trim.Length > 0 Then
                _SqlWhereIss = _SqlWhereIss & " And External_Ref_No1='" & txtMRRRef.Text & "'"
            End If

            'If txtItem.Text <> "" Then
            '    _SqlWhereRec = _SqlWhereRec & " and rd.item_id='" & Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("- ") + 1).Trim & "'"
            '    _SqlWhereIss = _SqlWhereIss & " And sd.Item_ID='" & Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("- ") + 1).Trim & "'"
            'End If
            If Me.txtItem.Text.Length > 0 Then
                hdnitemCode.Value = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
                _SqlWhereRec = _SqlWhereRec & " And rd.Item_ID='" & Me.hdnitemCode.Value & "'"
                _SqlWhereIss = _SqlWhereIss & " And sd.Item_ID='" & Me.hdnitemCode.Value & "'"
            End If

            If txtSerialNo.Text <> "" Then
                _SqlWhereRec = _SqlWhereRec & " and rd.serial_no='" & txtSerialNo.Text & "'"
                _SqlWhereIss = _SqlWhereIss & " And sd.Serial_No='" & txtSerialNo.Text & "'"
            End If

            If (txtFromDate.Text <> "" And txtFromDate.Text.Length = 10) And (txtToDate.Text <> "" And txtToDate.Text.Length = 10) Then
                _FromDate = txtFromDate.Text.Split("/")
                _FromDate(0) = _FromDate(2) & "-" & _FromDate(1) & "-" & _FromDate(0)
                _ToDate = txtToDate.Text.Split("/")
                _ToDate(0) = _ToDate(2) & "-" & _ToDate(1) & "-" & _ToDate(0)
                _SqlWhereRec = _SqlWhereRec & " And Receipt_Date between '" & _FromDate(0) & "' And '" & _ToDate(0) & "'"
                _SqlWhereIss = _SqlWhereIss & " And Issue_Date between '" & _FromDate(0) & "' And '" & _ToDate(0) & "'"

            ElseIf txtFromDate.Text <> "" And txtFromDate.Text.Length = 10 Then
                _FromDate = txtFromDate.Text.Split("/")
                _FromDate(0) = _FromDate(2) & "-" & _FromDate(1) & "-" & _FromDate(0)
                _SqlWhereRec = _SqlWhereRec & " And Receipt_Date >= '" & _FromDate(0) & "'"
                _SqlWhereIss = _SqlWhereIss & " And Issue_Date >= '" & _FromDate(0) & "'"

            ElseIf txtToDate.Text <> "" And txtToDate.Text.Length = 10 Then
                _ToDate = txtToDate.Text.Split("/")
                _ToDate(0) = _ToDate(2) & "-" & _ToDate(1) & "-" & _ToDate(0)
                _SqlWhereRec = _SqlWhereRec & " And Receipt_Date <= '" & _ToDate(0) & "'"
                _SqlWhereIss = _SqlWhereIss & " And Issue_Date <= '" & _ToDate(0) & "'"
            End If

            If ddlRootCategoryID.SelectedValue > 0 Then
                _SqlWhereRec = _SqlWhereRec & " AND rd.ITEM_ID IN (SELECT ITEM_ID FROM inventory_setup_item_master WHERE Category_ID IN (SELECT Category_ID FROM dbo.GET_ITEM_CATEGORY_ALL(" & ddlRootCategoryID.SelectedValue & ")))"
                _SqlWhereIss = _SqlWhereIss & " AND sd.ITEM_ID IN (SELECT ITEM_ID FROM inventory_setup_item_master WHERE Category_ID IN (SELECT Category_ID FROM dbo.GET_ITEM_CATEGORY_ALL(" & ddlRootCategoryID.SelectedValue & ")))"
            End If

            Select Case ddlTransaction.SelectedItem.ToString
                Case "Receipt"
                    '_myDs = _cls.Query("Select r.Transaction_ID 'Rec_Transaction_ID', '' Iss_Transaction_ID ,convert(varchar,r.Receipt_Date,103) 'Date',D.Description 'Document',r.Origin_Type,Cast(r.Origin_ID as CHAR) ID,s.Site_Name 'From_Site_Name',i.Name 'Item_Name',rd.Serial_No,rd.Quantity 'Rec_Quantity', '' Iss_Quantity,rd.ID,r.Receipt_Date 'Date2',rd.Unit_Price,(rd.Quantity*rd.Unit_Price) As 'Total_Price' from receipt_master r Left Outer Join receipt_detail rd on rd.Transaction_ID= r.Transaction_ID ,inventory_setup_form_master d, setup_site_Master s,inventory_setup_item_master i where rd.Item_ID=i.Item_ID And s.Site_ID=rd.From_Site_ID And (d.Form_ID=R.Document_ID) " & _SqlWhereRec & " order by r.Receipt_date ; select count(*) from Receipt_Master r, receipt_detail rd, setup_site_Master s, inventory_setup_item_master i where rd.Item_ID=i.Item_ID And s.Site_ID=rd.From_Site_ID and rd.Transaction_ID= r.Transaction_ID " & _SqlWhereRec & " order by 1")
                    _myDs = _cls.Query("Select r.Transaction_ID 'Rec_Transaction_ID', '' Iss_Transaction_ID ,convert(varchar,ISNULL(r.Checked_Date,r.Receipt_Date),103) 'Date',D.Description 'Document',dbo.GET_CUSTOMER_NAME(r.Origin_Type,r.Origin_ID) AS ID,s.Site_Name 'From_Site_Name',i.Name 'Item_Name',rd.Serial_No,rd.Quantity 'Rec_Quantity', '' Iss_Quantity,rd.ID,r.Receipt_Date 'Date2',rd.Unit_Price,(rd.Quantity*rd.Unit_Price) As 'Total_Price' from receipt_master r Left Outer Join receipt_detail rd on rd.Transaction_ID= r.Transaction_ID ,inventory_setup_form_master d, setup_site_Master s,inventory_setup_item_master i where rd.Item_ID=i.Item_ID And s.Site_ID=rd.From_Site_ID And (d.Form_ID=R.Document_ID) " & _SqlWhereRec & " order by r.Receipt_date ;SELECT @@ROWCOUNT as Total")
                    ViewState("TotalRows") = _myDs.Tables(1).Rows(0)(0)
                    _myDs.Tables(1).Rows.Clear()

                Case "Issue"
                    If Me.ddlPurpose.SelectedValue > "0" Then
                        _SqlWhereIss = _SqlWhereIss & " And Purpose_ID='" & Me.ddlPurpose.SelectedValue & "'"
                    End If

                    '_myDs = _cls.Query("Select '' Rec_Transaction_ID, r.Transaction_ID 'Iss_Transaction_ID',convert(varchar,r.Issue_Date,103) 'Date',D.Description 'Document',r.Issue_Type,Cast(r.Issue_ID as CHAR) ID,s.Site_Name 'From_Site_Name',i.Name 'Item_Name',sd.Serial_No,'' Rec_Quantity, sd.Quantity 'Iss_Quantity',sd.ID,r.Issue_Date 'Date2',sd.UnitPrice 'Unit_Price',(sd.Quantity*sd.UnitPrice) As 'Total_Price' from issue_master r Left Outer Join issue_detail sd on sd.Transaction_ID= r.Transaction_ID ,inventory_setup_form_master d, setup_site_Master s,inventory_setup_item_master i where sd.Item_ID=i.Item_ID And s.Site_ID=sd.From_Site_ID And (d.Form_ID=R.Document_ID) " & _SqlWhereIss & " order by r.Issue_Date  ; select count(*) from Issue_Master r, Issue_detail sd, setup_site_Master s, inventory_setup_item_master i where sd.Item_ID=i.Item_ID And s.Site_ID=sd.From_Site_ID and sd.Transaction_ID= r.Transaction_ID " & _SqlWhereIss & " order by 1")
                    _myDs = _cls.Query("Select '' Rec_Transaction_ID, r.Transaction_ID 'Iss_Transaction_ID',convert(varchar,ISNULL(r.Checked_Date,r.Issue_Date),103) 'Date',D.Description 'Document',dbo.GET_CUSTOMER_NAME(r.Issue_Type,r.Issue_ID) AS ID,s.Site_Name 'From_Site_Name',i.Name 'Item_Name',sd.Serial_No,'' Rec_Quantity, sd.Quantity 'Iss_Quantity',sd.ID,r.Issue_Date 'Date2',sd.UnitPrice 'Unit_Price',(sd.Quantity*sd.UnitPrice) As 'Total_Price' from issue_master r Left Outer Join issue_detail sd on sd.Transaction_ID= r.Transaction_ID ,inventory_setup_form_master d, setup_site_Master s,inventory_setup_item_master i where sd.Item_ID=i.Item_ID And s.Site_ID=sd.From_Site_ID And (d.Form_ID=R.Document_ID) " & _SqlWhereIss & " order by r.Issue_Date  ; SELECT @@ROWCOUNT as Total")
                    ViewState("TotalRows") = _myDs.Tables(1).Rows(0)(0)
                    _myDs.Tables(1).Rows.Clear()

                Case "< All >"
                    '_myDs = _cls.Query("Select r.Transaction_ID 'Rec_Transaction_ID', '' Iss_Transaction_ID ,convert(varchar,r.Receipt_Date,103) 'Date',D.Description 'Document',r.Origin_Type,Cast(r.Origin_ID as CHAR) ID,s.Site_Name 'From_Site_Name',i.Name 'Item_Name',rd.Serial_No,rd.Quantity 'Rec_Quantity', '' Iss_Quantity,rd.ID,r.Receipt_Date 'Date2',rd.Unit_Price,(rd.Quantity*rd.Unit_Price) As 'Total_Price' from receipt_master r Left Outer Join receipt_detail rd on rd.Transaction_ID= r.Transaction_ID ,inventory_setup_form_master d, setup_site_Master s,inventory_setup_item_master i where rd.Item_ID=i.Item_ID And s.Site_ID=rd.From_Site_ID And (d.Form_ID=R.Document_ID) " & _SqlWhereRec & " union Select '' Rec_Transaction_ID, r.Transaction_ID 'Iss_Transaction_ID',convert(varchar,r.Issue_Date,103) 'Date',D.Description 'Document',r.Issue_Type,Cast(r.Issue_ID as CHAR) ID,s.Site_Name 'From_Site_Name',i.Name 'Item_Name',sd.Serial_No,'' Rec_Quantity, sd.Quantity 'Iss_Quantity',sd.ID,r.Issue_Date 'Date2',sd.UnitPrice 'Unit_Price',(sd.Quantity*sd.UnitPrice) As 'Total_Price'  from issue_master r Left Outer Join issue_detail sd on sd.Transaction_ID= r.Transaction_ID ,inventory_setup_form_master d, setup_site_Master s,inventory_setup_item_master i where sd.Item_ID=i.Item_ID And s.Site_ID=sd.From_Site_ID " & _SqlWhereIss & " And (d.Form_ID=R.Document_ID) order by Date2 ; select count(*),'0' from Receipt_Master r, receipt_detail rd, setup_site_Master s, inventory_setup_item_master i where rd.Item_ID=i.Item_ID And rd.Transaction_ID= r.Transaction_ID And s.Site_ID=rd.From_Site_ID " & _SqlWhereRec & " union select count(*),'' from Issue_Master s, Issue_detail sd, setup_site_Master sm, inventory_setup_item_master i2 where sd.Item_ID=i2.Item_ID And sd.Transaction_ID= s.Transaction_ID " & _SqlWhereIss & " and sm.Site_ID=sd.From_Site_ID")
                    '_myDs = _cls.Query("Select r.Transaction_ID 'Rec_Transaction_ID', '' Iss_Transaction_ID ,convert(varchar,r.Receipt_Date,103) 'Date',D.Description 'Document',r.Origin_Type,Cast(r.Origin_ID as CHAR) ID,s.Site_Name 'From_Site_Name',i.Name 'Item_Name',rd.Serial_No,rd.Quantity 'Rec_Quantity', '' Iss_Quantity,rd.ID,r.Receipt_Date 'Date2' from receipt_master r Left Outer Join receipt_detail rd on rd.Transaction_ID= r.Transaction_ID ,setup_form_master d, setup_site_Master s,setup_item_master i where rd.Item_ID=i.Item_ID And s.Site_ID=rd.From_Site_ID And (d.Form_ID=R.Document_ID) " & _SqlWhereRec & " limit " & ViewState("startRowIndex") & "," & pageSize & " union Select '' Rec_Transaction_ID, r.Transaction_ID 'Iss_Transaction_ID',convert(varchar,r.Issue_Date,103) 'Date',D.Description 'Document',r.Issue_Type,Cast(r.Issue_ID as CHAR) ID,s.Site_Name 'From_Site_Name',i.Name 'Item_Name',sd.Serial_No,'' Rec_Quantity, sd.Quantity 'Iss_Quantity',sd.ID,r.Issue_Date 'Date2' from issue_master r Left Outer Join issue_detail sd on sd.Transaction_ID= r.Transaction_ID ,setup_form_master d, setup_site_Master s,setup_item_master i where sd.Item_ID=i.Item_ID And s.Site_ID=sd.From_Site_ID " & _SqlWhereIss & " And (d.Form_ID=R.Document_ID) limit " & ViewState("startRowIndex") & "," & pageSize & " ; select count(*) from Receipt_Master r, receipt_detail rd, setup_site_Master s, setup_item_master i where rd.Item_ID=i.Item_ID And rd.Transaction_ID= r.Transaction_ID And s.Site_ID=rd.From_Site_ID " & _SqlWhereRec & " union select count(*) from Issue_Master s, Issue_detail sd, setup_site_Master sm, setup_item_master i2 where sd.Item_ID=i2.Item_ID And sd.Transaction_ID= s.Transaction_ID " & _SqlWhereIss & " and sm.Site_ID=sd.From_Site_ID")
                    _myDs = _cls.Query("Select r.Transaction_ID 'Rec_Transaction_ID', '' Iss_Transaction_ID ,convert(varchar,ISNULL(r.Checked_Date,r.Receipt_Date),103) 'Date',D.Description 'Document',dbo.GET_CUSTOMER_NAME(r.Origin_Type,r.Origin_ID) AS ID,s.Site_Name 'From_Site_Name',i.Name 'Item_Name',rd.Serial_No,rd.Quantity 'Rec_Quantity', '' Iss_Quantity,rd.ID,r.Receipt_Date 'Date2',rd.Unit_Price,(rd.Quantity*rd.Unit_Price) As 'Total_Price', ISNULL(r.Checked_Date,r.Receipt_Date) 'Checked_Date2' from receipt_master r Left Outer Join receipt_detail rd on rd.Transaction_ID= r.Transaction_ID ,inventory_setup_form_master d, setup_site_Master s,inventory_setup_item_master i where rd.Item_ID=i.Item_ID And s.Site_ID=rd.From_Site_ID And (d.Form_ID=R.Document_ID) " & _SqlWhereRec & " union Select '' Rec_Transaction_ID, r.Transaction_ID 'Iss_Transaction_ID',convert(varchar,ISNULL(r.Checked_Date,r.Issue_Date),103) 'Date',D.Description 'Document',dbo.GET_CUSTOMER_NAME(r.Issue_Type,r.Issue_ID) AS ID,s.Site_Name 'From_Site_Name',i.Name 'Item_Name',sd.Serial_No,'' Rec_Quantity, sd.Quantity 'Iss_Quantity',sd.ID,r.Issue_Date 'Date2',sd.UnitPrice 'Unit_Price',(sd.Quantity*sd.UnitPrice) As 'Total_Price', ISNULL(r.Checked_Date,r.Issue_Date) 'Checked_Date2'  from issue_master r Left Outer Join issue_detail sd on sd.Transaction_ID= r.Transaction_ID ,inventory_setup_form_master d, setup_site_Master s,inventory_setup_item_master i where sd.Item_ID=i.Item_ID And s.Site_ID=sd.From_Site_ID " & _SqlWhereIss & " And (d.Form_ID=R.Document_ID) order by Checked_Date2 ; SELECT @@ROWCOUNT as Total")

                    'If _myDs.Tables(1).Rows.Count > 1 Then
                    ViewState("TotalRows") = _myDs.Tables(1).Rows(0)(0) '+ _myDs.Tables(1).Rows(1)(0)
                    lblerror.Text = "Total Records fetched:" & _myDs.Tables(1).Rows(0)(0) '+ _myDs.Tables(1).Rows(1)(0)

                    'ElseIf _myDs.Tables(1).Rows.Count = 1 Then
                    'ViewState("TotalRows") = _myDs.Tables(1).Rows(0)(0)
                    'lblerror.Text = _myDs.Tables(1).Rows(0)(0)
                    'End If

                    _myDs.Tables(1).Rows.Clear()
            End Select

            'For i As Integer = 0 To _myDs.Tables(0).Rows.Count - 1
            '    Select Case _myDs.Tables(0).Rows(i)(4)
            '        Case "C"
            '            _myTable = _cls.QueryTable("select CustomerID id,CustomerName Name from customerprofile where CustomerID='" & _myDs.Tables(0).Rows(i)(5) & "'")

            '        Case "S"
            '            _myTable = _cls.QueryTable("select Supplier_ID id,supplier_Name name from setup_supplier_master where Supplier_ID='" & _myDs.Tables(0).Rows(i)(5) & "'")

            '        Case "D"
            '            _myTable = _cls.QueryTable("select department_ID id,Name name from setup_department_master where Department_ID='" & _myDs.Tables(0).Rows(i)(5) & "'")

            '        Case "W"
            '            _myTable = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master where Warehouse_ID='" & _myDs.Tables(0).Rows(i)(5) & "'")

            '    End Select

            '    _myDs.Tables(0).Rows(i)(5) = _myTable.Rows(0)(1) ' ID to Name

            '    'For c As Integer = 0 To _dsTemp.Tables(0).Rows.Count - 1
            '    '    If IIf(_dsTemp.Tables(0).Rows(c).IsNull("ID"), 0, _dsTemp.Tables(0).Rows(c)("ID")) = _myDs.Tables(0).Rows(i)(5) Then
            '    '        _myDs.Tables(0).Rows(i)(5) = _dsTemp.Tables(0).Rows(c)(1) ' ID to Name
            '    '        Exit For
            '    '    End If
            '    'Next
            'Next

            '_myDs.Tables(0).Columns.RemoveAt(4)  ' remove Origin Type column
            _myDv = _myDs.Tables(0).DefaultView
            _myDv.Sort = "Date2"  ' seperate date2 is required to sort at original date format
            ViewState("sumTotalPrice") = _myDs.Tables(0).Compute("Sum(Total_Price)", "")

            GridView1.DataSource = _myDv
            GridView1.DataBind()

            setPages()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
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
        Dim i As Integer = 0
        _objDataDetail = New Issue_Detail
        _cls = New clsSetup
        Try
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
                            blnLogin = True
                        Else
                            blnLogin = False
                        End If
                    End If
                Else
                    blnLogin = True
                End If
                'If Session("InventoryUserRightsAlternate") Is Nothing Then
                '    'FROM Sales_Form_Automation
                '    Dim userBO As New LoginBusinessObject()
                '    Dim rst As Result = userBO.GetUserRightsAlternate(HttpContext.Current.User.Identity.Name, Modules.Inventory)
                '    If rst.IsSuccessful Then
                '        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                '            Session("InventoryUserRightsAlternate") = rst.ResultSet.Tables(0)
                '            blnLogin = True
                '        Else
                '            blnLogin = False
                '        End If
                '    End If
                'Else
                '    blnLogin = True
                'End If
                If blnLogin = False Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If
                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), FormID, "CanView") = False Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If
                'If UtilityMethods.IsRightAllowed(Session("InventoryUserRightsAlternate"), "ItemTransactionHistoryReportAll.aspx", 5) = False Then
                '    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                '    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                '    Exit Sub
                'End If
                fillddlTransaction()
                fillDDL()
                fillddlItemIDs()
                fillddlRootCategoryID()

                '_myTable = CType(Session("FormAuthorityDetail"), DataTable) '' set in default.aspx.vb

                'For i = 0 To _myTable.Rows.Count - 1
                '    If _myTable.Rows(i)("Name") = "ItemTransactionHistoryReportAll.aspx" And _myTable.Rows(i)("Group_Type_ID") = "5" Then   '' 5=View
                '        fillddlTransaction()
                '        fillDDL()
                '        Exit For
                '    End If
                'Next

                'If _myTable.Rows.Count < 1 Or i = _myTable.Rows.Count Then
                '    Response.Write("<Script Language=JavaScript>alert('Access restricted or your session has expired!')</Script>")
                '    Response.Write("<Script Language=JavaScript>parent.location.href='/MasterWeb/logout.aspx'</Script>")
                'End If

                ViewState("startRowIndex") = 0
                ViewState("currentPageNumber") = 0

            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click
        Try
            ViewState("startRowIndex") = 0
            ViewState("currentPageNumber") = 0

            fillGridView1()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    'Private Sub ddlMRRRef_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlMRRRef.SelectedIndexChanged
    '    Try
    '        If ddlMRRRef.SelectedValue = "-- More --" Then
    '            fillddlMRRRef()
    '        End If

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub

    Private Sub ddlOriginType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlOriginType.SelectedIndexChanged
        fillddlOriginID(ddlOriginType.SelectedValue)
    End Sub

    Private Sub ddlOriginID_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ddlOriginID.SelectedIndexChanged
        fillddlSite()
    End Sub

    Private Sub ddlTransaction_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTransaction.SelectedIndexChanged
        Me.txtMRRRef.Enabled = True
        If ddlTransaction.SelectedValue = "" Then
            ddlFormID.Items.Clear()
        Else
            fillddlFormID()
        End If

        If ddlTransaction.SelectedItem.ToString = "Receipt" Then txtMRRRef.Enabled = False

    End Sub

    'Protected Sub GridView1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GridView1.PageIndexChanging
    '    GridView1.PageIndex = e.NewPageIndex
    '    GridView1.DataSource = CType(ViewState("GVItemHistory"), DataTable)
    '    GridView1.DataBind()
    'End Sub

    Protected Sub GridView1_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles GridView1.Sorting
        Try
            Dim _myDv As DataView = CType(Session("GVItemHistory"), DataTable).DefaultView
            '   _myDv.Sort = "Date2"  ' seperate date2 is required to sort at original date format

            If _myDv.ApplyDefaultSort = True Then _myDv.Sort = e.SortExpression & " ASC" Else _myDv.Sort = e.SortExpression & " DESC"
            _myDv.ApplyDefaultSort = Not _myDv.ApplyDefaultSort
            GridView1.DataSource = _myDv
            GridView1.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub

    Protected Sub ChangePage(ByVal sender As Object, ByVal e As CommandEventArgs)

        'Select Case e.CommandName

        '    Case "First"
        '        ViewState("currentPageNumber") = 1
        '        ViewState("startRowIndex") = 0

        '    Case "Previous"
        '        ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) - 1
        '        ViewState("startRowIndex") = CType(ViewState("startRowIndex"), Integer) - pageSize

        '    Case "Next"
        '        ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) + 1
        '        ViewState("startRowIndex") = CType(ViewState("startRowIndex"), Integer) + pageSize

        '    Case "Last"
        '        ViewState("startRowIndex") = pageSize * (lbltotalPages.Text - 1)
        '        ViewState("currentPageNumber") = lbltotalPages.Text

        'End Select

        'fillGridView1()
    End Sub

    Private Function CalculateTotalPages(ByVal totalrows As Double) As Integer
        'Return (Math.Ceiling(totalrows / pageSize))
    End Function

    Private Sub setPages()
        'lbltotalPages.Text = ""
        'lblCurrentPage.Text = ""
        'Try
        '    lbltotalPages.Text = CalculateTotalPages(ViewState("TotalRows")).ToString()
        '    lblCurrentPage.Text = IIf(ViewState("currentPageNumber") Is Nothing, "0", ViewState("currentPageNumber").ToString())

        '    If lblCurrentPage.Text = 0 Or lbltotalPages.Text = 0 Then
        '        Me.btnPrevious.Enabled = False
        '        Me.btnFirst.Enabled = False
        '        Me.btnNext.Enabled = False
        '        Me.btnLast.Enabled = False
        '    Else
        '        If ViewState("currentPageNumber") = 1 Then
        '            Me.btnPrevious.Enabled = False
        '            Me.btnFirst.Enabled = False

        '            If Integer.Parse(lbltotalPages.Text) > 0 Then
        '                Me.btnNext.Enabled = True
        '                Me.btnLast.Enabled = True
        '            Else
        '                Me.btnNext.Enabled = False
        '                Me.btnLast.Enabled = False
        '            End If
        '        Else
        '            btnPrevious.Enabled = True
        '            btnFirst.Enabled = True

        '        End If

        '        If ViewState("currentPageNumber") = Integer.Parse(lbltotalPages.Text) Then
        '            btnNext.Enabled = False
        '            btnLast.Enabled = False
        '        Else
        '            btnNext.Enabled = True
        '            btnLast.Enabled = True
        '        End If
        '    End If
        'Catch ex As Exception

        'End Try
    End Sub

    Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibtnExport.Click
        GridViewExportUtil.Export("ItemTransactionHistoryReportAll.xls", Me.GridView1)
    End Sub
#End Region

End Class
