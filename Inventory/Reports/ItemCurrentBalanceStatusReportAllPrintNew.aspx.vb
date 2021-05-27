Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL


Partial Class ItemCurrentBalanceStatusReportAllPrintNew
    Inherits System.Web.UI.Page


#Region " Declaration "
    Private _cls As clsSetup
    Dim FormID As Integer = 179
    Dim summary As String
#End Region

#Region " Procedures "

    Private Sub fillGridView1()
        Dim _myDs As New DataSet
        Dim _dsStatus As New DataSet
        'Dim TotPrice As Double
        'Dim _Count As Integer
        Dim _BalanceDate() As String = Nothing
        Dim status, statustext, nature, naturetext, warehouse, warehousetext, balancedate, item, itemtext, category, categorytext, showserialno, nonzero, unitpriceexp, unitprice As String
        Try

            status = Request("status")
            statustext = Request("statustext")
            nature = Request("nature")
            naturetext = Request("naturetext")
            warehouse = Request("warehouse")
            warehousetext = Request("warehousetext")
            balancedate = Request("balancedate")
            item = Request("item")
            itemtext = Request("itemtext")
            category = Request("category")
            categorytext = Request("categorytext")
            summary = Request("summary")
            nonzero = Request("nonzero")
            showserialno = Request("showserialno")
            '' priority = Request("priority")
            unitpriceexp = Request("unitpriceexp")
            unitprice = Request("unitprice")


            lblCategory.Text = categorytext
            lblItems.Text = IIf(String.IsNullOrEmpty(itemtext), "< All >", itemtext)
            lblWarehouse.Text = warehousetext
            lblNature.Text = naturetext

            If balancedate.Length = 10 Then
                lblBalanceDate.Text = balancedate
                _BalanceDate = balancedate.Split("/")
                _BalanceDate(0) = _BalanceDate(2) & "-" & _BalanceDate(1) & "-" & _BalanceDate(0) & " 23:59:59"
                'AvgPriceDate = _BalanceDate(0)
            Else
                _BalanceDate = DateTime.Now.ToString.Split("*")
                lblBalanceDate.Text = DateTime.Now.ToString("dd/MM/yyyy")
                'AvgPriceDate = DateTime.Now
            End If

            Dim result As Result
            Dim param As New ArrayList
            Dim paramValues As New ArrayList

            'If Show Summary Only checked
            '' If summary.ToLower = "true" Or subsummary.ToLower = "true" Then
            'Dim strQuery As New StringBuilder()
            'strQuery.Append("SELECT * FROM (")
            'strQuery.Append("SELECT Category_ID,Category_Code,Category_Name, SUM(Quantity*UnitPrice) AS 'Total' ")
            'strQuery.Append("FROM(SELECT SCM.Category_ID,SCM.Category_Code ,SCM.Category_Name, C.Item_ID, ")
            'strQuery.Append("CASE WHEN CBD.Serial_No IS NULL THEN C.Balance_Quantity ELSE 1 END AS 'Quantity', ")
            'strQuery.Append("Round(dbo.[GET_AVG_UNIT_PRICE](C.Item_ID,'" & AvgPriceDate & "',C.Warehouse_ID,getdate()),4) AS 'UnitPrice' ")
            'strQuery.Append("FROM Current_Balance C ")
            'strQuery.Append("Left Outer join Current_Balance_Detail1 CBD ON C.Current_Balance_ID=CBD.Current_Balance_ID   ")
            'strQuery.Append("Left Outer join Inventory_Setup_Item_Master ISIM ON C.Item_ID = ISIM.Item_ID ")
            'strQuery.Append("Left Outer join Setup_Category_Master SCM ON SCM.Category_ID = ISIM.Category_ID ")
            'strQuery.Append("where SCM.Category_ID IN (SELECT Category_ID FROM dbo.GET_ITEM_CATEGORY_ALL(" & category & ")) ")
            'strQuery.Append("and C.Current_Balance_ID in (Select max(CB.Current_Balance_ID)  ")
            'strQuery.Append("from Current_Balance CB, inventory_Setup_Item_Master SIM  ")
            'strQuery.Append("where(CB.Item_ID = SIM.Item_ID) ")
            'If balancedate.Length = 10 Then
            '    strQuery.Append(" And CB.Created_Date <= '" & _BalanceDate(0) & "'")
            'End If

            'If warehouse <> 0 Then
            '    strQuery.Append(" And CB.Warehouse_ID = " & warehouse & "")
            'End If

            'strQuery.Append("group by CB.Item_ID,CB.Nature_ID,CB.Warehouse_ID,CB.Status_ID)  ")
            'strQuery.Append(") CatTot ")
            'strQuery.Append("Group By Category_ID, Category_Name, Category_Code ")
            ''strQuery.Append(" Order by Category_Code")
            'strQuery.Append("UNION ALL ")
            'strQuery.Append("SELECT Category_ID, Category_Code, Category_Name, 0 As Total ")
            'strQuery.Append("FROM Setup_Category_Master WHERE Category_Id = CASE " & category & " WHEN '0' THEN Category_Id Else " & category & " END AND Root_Category_ID = 0 ")
            'strQuery.Append("UNION ALL ")
            'strQuery.Append("SELECT Category_ID, Category_Code, Category_Name, 0 As Total ")
            'strQuery.Append("FROM Setup_Category_Master WHERE Category_ID IN (SELECT Root_Category_Id FROM Setup_Category_Master WHERE Category_Id = " & category & ") AND Root_Category_ID = 0 ")
            'strQuery.Append(") t ORDER BY t.Category_Code ")

            'Dim _myDsCategorywise As New DataSet
            '_myDsCategorywise = _cls.Query(strQuery.ToString())

            'ViewState("sumCatTotalPrice") = _myDsCategorywise.Tables(0).Compute("Sum(Total)", "")
            'If nonzero.ToLower = "true" Then
            '    '_myDsCategorywise.Tables(0).DefaultView.RowFilter = " Total <> 0 "
            'End If

            '    param.Add("CategoryId")
            '    paramValues.Add(category)
            '    param.Add("ItemId")
            '    paramValues.Add(item)
            '    param.Add("NatureId")
            '    paramValues.Add(nature)
            '    param.Add("StatusId")
            '    paramValues.Add(status)
            '    param.Add("WarehouseId")
            '    paramValues.Add(warehouse)
            '    param.Add("BalanceDate")
            '    paramValues.Add(_BalanceDate(0))
            '    param.Add("Priority")
            '    paramValues.Add(priority)
            '    param.Add("UnitPrice")
            '    paramValues.Add(unitprice)
            '    param.Add("@UnitPriceExpression")
            '    paramValues.Add(unitpriceexp)

            '    result = _cls.FillResultDataSet("SP_ITEM_CURRENT_BALANCE_CATEGORY_WISE_REPORT", param, paramValues)
            '    ViewState("sumCatTotalPrice") = result.ResultSet.Tables(0).Compute("Sum(Total)", "")

            '    GridViewSummary.DataSource = result.ResultSet.Tables(0)
            '    GridViewSummary.DataBind()
            '    GridView1.Visible = False
            '    GridViewSummary.Visible = True
            '    GridViewSummary.Columns(0).Visible = False
            '    Exit Sub
            'Else
            '    GridView1.Visible = True
            '    GridViewSummary.Visible = False
            'End If
            '--------------------------------------------------------------------------

            '' ViewState("sumPageQuantity") = 0
            ' lblTotalQuantity.Text = 0

            'If txtItem.Text <> "" Then _SqlWhere = _SqlWhere & " And CB.Item_ID='" & Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("- ") + 1).Trim & "'"
            ' ''If Me.txtItem.Text.Length > 0 Then
            ' ''    hdnitemCode.Value = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
            ' ''    _SqlWhere = _SqlWhere & " And CB.Item_ID='" & Me.hdnitemCode.Value & "'"
            ' ''End If

            ' ''If ddlStatus.SelectedValue > "0" Then _SqlWhere = _SqlWhere & " And CB.Status_ID='" & Me.ddlStatus.SelectedValue & "'"
            ' ''If ddlNature.SelectedValue > 0 Then _SqlWhere = _SqlWhere & " And CB.Nature_ID ='" & Me.ddlNature.SelectedValue & "'"
            ' ''If ddlWarehouse.SelectedValue > 0 Then _SqlWhere = _SqlWhere & " And CB.Warehouse_ID='" & Me.ddlWarehouse.SelectedValue & "'"
            '' ''If ddlRootCategoryID.SelectedValue > 0 Then _SqlWhere = _SqlWhere & " AND CB.ITEM_ID IN (SELECT ITEM_ID FROM inventory_setup_item_master WHERE Category_ID = " & ddlRootCategoryID.SelectedValue & ")"
            ' ''If ddlRootCategoryID.SelectedValue > 0 Then _SqlWhere = _SqlWhere & " AND CB.ITEM_ID IN (SELECT ITEM_ID FROM inventory_setup_item_master WHERE Category_ID IN (SELECT Category_ID FROM dbo.GET_ITEM_CATEGORY_ALL(" & ddlRootCategoryID.SelectedValue & ")))"
            '' ''_SqlWhere = _SqlWhere & " And CB.Balance_Quantity>0 "

            ' ''If Me.txtBalanceDate.Text.Length = 10 Then
            ' ''    _BalanceDate = Me.txtBalanceDate.Text.Split("/")
            ' ''    _BalanceDate(0) = _BalanceDate(2) & "-" & _BalanceDate(1) & "-" & _BalanceDate(0)
            ' ''    _SqlWhere = _SqlWhere & " And CB.Created_Date <= '" & _BalanceDate(0) & " 23:59:00'"
            ' ''End If

            '_myDs = _cls.QueryPartial("SELECT C.Current_Balance_ID, C.Item_ID, I.Name 'Item_Name',CASE WHEN CBD.Serial_No IS NULL THEN '' ELSE CBD.Serial_No END 'Serial_No',CASE WHEN CBD.Serial_No IS NULL THEN C.Balance_Quantity ELSE 1 END 'Balance_Quantity',I.Measurement_Type, C.Status_ID, N.Nature, W.Warehouse_Name 'Warehouse',C.Transaction_ID, Case When rd.Transaction_ID is Null  Then '' Else rd.Transaction_ID End 'Receipt_Transaction', rm.Origin_Type, Cast(rm.Origin_ID as CHAR) Origin_ID, CONVERT(varchar,C.Created_Date, 103) 'Balance_Date' FROM inventory_setup_item_master I, setup_nature_master N,setup_warehouse_master W,Current_Balance C Left Outer join Current_Balance_Detail1 CBD ON C.Current_Balance_ID=CBD.Current_Balance_ID Left Outer Join Receipt_Detail rd on rd.Item_ID=C.Item_ID and rd.ID= (Select Max(ID) from Receipt_Master rm, Receipt_Detail rd1 where rd1.Item_ID=c.Item_ID and rd1.Serial_No=Case When CBD.Serial_No Is Null Then '' Else CBD.Serial_No End and rd1.Nature_ID=C.Nature_ID and rd1.Status=C.Status_ID and rd1.Transaction_ID=rm.Transaction_ID and rm.Warehouse_ID=C.Warehouse_ID) Left Outer Join Receipt_Master rm on rm.Transaction_ID=rd.Transaction_ID where C.Item_ID = I.Item_ID and C.Nature_ID = N.Nature_ID and C.Warehouse_ID = W.Warehouse_ID and C.Current_Balance_ID in (Select max(CB.Current_Balance_ID) from Current_Balance CB, inventory_Setup_Item_Master SIM where CB.Item_ID=SIM.Item_ID " & _SqlWhere & " group by CB.Item_ID,CB.Nature_ID,CB.Warehouse_ID,CB.Status_ID) ORDER BY I.Name; SELECT count(*), Sum(CASE WHEN CBD.Serial_No IS NULL THEN C.Balance_Quantity ELSE 1 END) FROM Current_Balance C Left Outer join Current_Balance_Detail1 CBD ON C.Current_Balance_ID=CBD.Current_Balance_ID where C.Current_Balance_ID in (Select max(CB.Current_Balance_ID) from Current_Balance CB, inventory_Setup_Item_Master SIM where CB.Item_ID=SIM.Item_ID " & _SqlWhere & " group by CB.Item_ID,CB.Nature_ID,CB.Warehouse_ID,CB.Status_ID)", ViewState("startRowIndex"), pageSize, "Current_Balance")

            'Dim _SqlWhere As String = String.Empty
            'If Not String.IsNullOrEmpty(item) Then
            '    _SqlWhere = _SqlWhere & " And CB.Item_ID='" & item & "'"
            'End If

            'If status <> "0" Then _SqlWhere = _SqlWhere & " And CB.Status_ID='" & status & "'"
            'If nature <> "0" Then _SqlWhere = _SqlWhere & " And CB.Nature_ID ='" & nature & "'"
            'If warehouse <> "0" Then _SqlWhere = _SqlWhere & " And CB.Warehouse_ID='" & warehouse & "'"

            'If category <> "0" Then _SqlWhere = _SqlWhere & " AND CB.ITEM_ID IN (SELECT ITEM_ID FROM inventory_setup_item_master WHERE Category_ID IN (SELECT Category_ID FROM dbo.GET_ITEM_CATEGORY_ALL(" & category & ")))"

            'If balancedate.Length = 10 Then
            '    _BalanceDate = balancedate.Split("/")
            '    _BalanceDate(0) = _BalanceDate(2) & "-" & _BalanceDate(1) & "-" & _BalanceDate(0)
            '    _SqlWhere = _SqlWhere & " And CB.Created_Date <= '" & _BalanceDate(0) & " 23:59:59'"
            '    AvgPriceDate = _BalanceDate(0) + " 23:59:59"
            'Else
            '    AvgPriceDate = DateTime.Now
            'End If

            '_myDs = _cls.Query("SELECT C.Current_Balance_ID, C.Item_ID, I.Name 'Item_Name',CASE WHEN CBD.Serial_No IS NULL THEN '' ELSE CBD.Serial_No END 'Serial_No',CASE WHEN CBD.Serial_No IS NULL THEN C.Balance_Quantity ELSE 1 END 'Balance_Quantity',I.Measurement_Type, CASE C.Status_ID WHEN 'O' THEN 'Approved' WHEN 'R' THEN 'Inspection' WHEN 'F' THEN 'Rejected' END Status_ID, N.Nature, W.Warehouse_Name 'Warehouse',C.Transaction_ID, CONVERT(varchar,C.Created_Date, 103) 'Balance_Date', Round(dbo.[GET_AVG_UNIT_PRICE](C.Item_ID,'" & AvgPriceDate & "',C.Warehouse_ID,getdate()),4) as Unit_Price FROM inventory_setup_item_master I, setup_nature_master N,setup_warehouse_master W,Current_Balance C Left Outer join Current_Balance_Detail1 CBD ON C.Current_Balance_ID=CBD.Current_Balance_ID  where C.Item_ID = I.Item_ID and C.Nature_ID = N.Nature_ID and C.Warehouse_ID = W.Warehouse_ID and C.Current_Balance_ID in (Select max(CB.Current_Balance_ID) from Current_Balance CB, inventory_Setup_Item_Master SIM where CB.Item_ID=SIM.Item_ID " & _SqlWhere & "  group by CB.Item_ID,CB.Nature_ID,CB.Warehouse_ID,CB.Status_ID) ORDER BY C.Item_ID")
            ''_myDs = _cls.Query("SELECT C.Current_Balance_ID, C.Item_ID, I.Name 'Item_Name',CASE WHEN CBD.Serial_No IS NULL THEN '' ELSE CBD.Serial_No END 'Serial_No',CASE WHEN CBD.Serial_No IS NULL THEN C.Balance_Quantity ELSE 1 END 'Balance_Quantity',I.Measurement_Type, CASE C.Status_ID WHEN 'O' THEN 'Approved' WHEN 'R' THEN 'Inspection' WHEN 'F' THEN 'Rejected' END Status_ID, N.Nature, W.Warehouse_Name 'Warehouse',C.Transaction_ID, CONVERT(varchar,C.Created_Date, 103) 'Balance_Date', Round(dbo.[GET_AVG_UNIT_PRICE](C.Item_ID,getdate(),C.Warehouse_ID,getdate()),2) as Unit_Price FROM inventory_setup_item_master I, setup_nature_master N,setup_warehouse_master W,Current_Balance C Left Outer join Current_Balance_Detail1 CBD ON C.Current_Balance_ID=CBD.Current_Balance_ID  where C.Item_ID = I.Item_ID and C.Nature_ID = N.Nature_ID and C.Warehouse_ID = W.Warehouse_ID and C.Current_Balance_ID in (Select max(CB.Current_Balance_ID) from Current_Balance CB, inventory_Setup_Item_Master SIM where CB.Item_ID=SIM.Item_ID " & _SqlWhere & " group by CB.Item_ID,CB.Nature_ID,CB.Warehouse_ID,CB.Status_ID) ORDER BY C.Item_ID")

            'If _myDs.Tables(0).Rows.Count > 0 Then
            '    If nonzero.ToLower = True Then
            '        _myDs.Tables(0).DefaultView.RowFilter = " Balance_Quantity <> 0"
            '    End If

            '    'to generate Serial No to view in grid 
            '    _myDs.Tables(0).Columns.Add("SNo")

            '    _Count = CType(ViewState("startRowIndex"), Integer) + 1
            '    For i As Integer = 0 To _myDs.Tables(0).Rows.Count - 1
            '        _myDs.Tables(0).Rows(i)("SNo") = _Count
            '        _Count += 1
            '        TotPrice = TotPrice + (CType(_myDs.Tables(0).Rows(i)("Balance_Quantity"), Double) * CType(_myDs.Tables(0).Rows(i)("Unit_Price"), Double))
            '    Next i
            'End If

            'Dim result As Result
            'Dim param As New ArrayList
            'Dim paramValues As New ArrayList
            'param.Add("CategoryId")
            'paramValues.Add(category)
            param.Add("ItemId")
            paramValues.Add(item)
            param.Add("NatureId")
            paramValues.Add(nature)
            param.Add("StatusId")
            paramValues.Add(status)
            param.Add("WarehouseId")
            paramValues.Add(warehouse)
            param.Add("BalanceDate")
            paramValues.Add(_BalanceDate(0))
            'param.Add("Priority")
            'paramValues.Add(priority)
            'If unitprice <> "" Then
            '    param.Add("UnitPrice")
            '    paramValues.Add(unitprice)
            '    param.Add("@UnitPriceExpression")
            '    paramValues.Add(unitpriceexp)
            'End If

            If showserialno.ToLower = "true" Then

                result = _cls.FillResultDataSet("SP_ITEM_CURRENT_BALANCE_SERIALNO_REPORT", param, paramValues)

            Else

                result = _cls.FillResultDataSet("SP_ITEM_CURRENT_BALANCE_REPORT_NEW", param, paramValues)

            End If


            ''result = _cls.FillResultDataSet("SP_ITEM_CURRENT_BALANCE_REPORT_NEW", param, paramValues)

            If result.ResultSet.Tables(0).Rows.Count > 0 Then
                If nonzero.ToLower = True Then
                    result.ResultSet.Tables(0).DefaultView.RowFilter = " Balance_Quantity <> 0"
                End If
            End If

            ViewState("SumBalQty") = result.ResultSet.Tables(0).Compute("Sum(Balance_Quantity)", "")
            GridView1.DataSource = result.ResultSet.Tables(0)


            If showserialno.ToLower = "true" Then
                Me.GridView1.Columns(2).Visible = True
            Else
                Me.GridView1.Columns(2).Visible = False
            End If

            GridView1.DataBind()


        Catch ex As Exception
            lblerror.Text = ex.ToString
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
        Try
            _cls = New clsSetup
            If Not Page.IsPostBack Then
                'Session("UserName") = User.Identity.Name
                'Dim blnLogin As Boolean = False
                'If Session("InventoryUserRights") Is Nothing Then
                '    'FROM MASTER SETUP
                '    Dim userBO As New LoginBusinessObject()
                '    Dim rst As Result = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Inventory)
                '    If rst.IsSuccessful Then
                '        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                '            Session("InventoryUserRights") = rst.ResultSet.Tables(0)
                '            blnLogin = True
                '        Else
                '            blnLogin = False
                '        End If
                '    End If
                'Else
                '    blnLogin = True
                'End If
                'If blnLogin = False Then
                '    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                '    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                '    Exit Sub
                'End If
                'LoadLogos()
            End If
            btnPrint.Attributes.Add("onclick", "document.getElementById('btnPrint').style.visibility = 'hidden'; document.getElementById('btnClose').style.visibility = 'hidden'; window.print(); document.getElementById('btnPrint').style.visibility = 'visible'; document.getElementById('btnClose').style.visibility = 'visible'; return false; ")
            btnPrint.Attributes.Add("onclick", "window.print(); return false; ")
            'btnClose.Attributes.Add("onclick", "window.close();")
            ''fillData(Session("IssueRef")) 'Request("IssueRefNo"))
            fillGridView1()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Sub LoadLogos()
        Dim rst As Result
        Dim objCompany As New Comstar.HumanResource.HumanResourceBOL.CompanyBusinessObject
        rst = objCompany.Company_Footer(UserProfileInfo.GetProfile.CompanyName)
        Dim dtFooter As System.Data.DataTable
        Dim Logo1 = "", Logo2 As String = ""
        If rst.IsSuccessful Then
            dtFooter = rst.ResultSet.Tables(0)
            If dtFooter.Rows.Count > 0 Then
                'FooterText = dtFooter.Rows(0)("FooterText")
                Me.lblFooter.Text = dtFooter.Rows(0)("FooterText").ToString.Replace(Chr(13), "<br/>")
                Me.lblCompany.Text = UserProfileInfo.GetProfile.CompanyName
                Logo1 = dtFooter.Rows(0)("Logo1")
                Logo2 = dtFooter.Rows(0)("Logo2")
                If Not String.IsNullOrEmpty(Logo1) Then
                    imgLogo1.Visible = True
                    imgLogo1.ImageUrl = String.Concat("~/", Logo1)
                Else
                    imgLogo1.Visible = False
                End If
                If Not String.IsNullOrEmpty(Logo2) Then
                    imgLogo2.Visible = True
                    imgLogo2.ImageUrl = String.Concat("~/", Logo2)
                Else
                    imgLogo2.Visible = False
                End If

                Me.lblerror.Text = ""
            Else
                Me.lblerror.Visible = True
                Me.lblerror.Text = "Company name in profile is mismatched"
                Exit Sub
            End If
        End If
    End Sub

    Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibtnExport.Click
        If GridView1.Visible Then
            GridViewExportUtil.Export("ItemsStockReport.xls", Me.GridView1)
            'Else
            '    GridViewExportUtil.Export("StockSummaryReport.xls", Me.GridViewSummary)
        End If
    End Sub

    Protected Sub GridView1_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridView1.RowDataBound
        'Dim total As Decimal

        'If e.Row.RowType = DataControlRowType.DataRow Then
        '    Dim dr As DataRow = CType(e.Row.DataItem, DataRowView).Row
        '    total = dr("Balance_Quantity") * dr("Unit_Price")
        'End If

        'ViewState("sumTotalPrice") = ViewState("sumTotalPrice") + total

    End Sub
    'Public code As String
    'Public total As Decimal
    'Public subtotal As Decimal
    'Public rowindex As String
    'Public catRowIndex As String

    'Protected Sub GridViewSummary_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles GridViewSummary.RowDataBound

    '    If e.Row.RowType = DataControlRowType.DataRow Then
    '        Dim dr As DataRow = CType(e.Row.DataItem, DataRowView).Row
    '        If code = dr("Category_Code").ToString.Substring(0, 2) Then
    '            total += dr("total")
    '            subtotal += dr("total")
    '            CType(GridViewSummary.Rows(rowindex).FindControl("lblTotal"), Label).Text = total.ToString("###,#0.00")
    '            CType(GridViewSummary.Rows(catRowIndex).FindControl("lblTotal"), Label).Text = subtotal.ToString("###,#0.00")
    '            GridViewSummary.Rows(rowindex).BackColor = Drawing.Color.AliceBlue
    '        Else
    '            code = dr("Category_Code").ToString.Substring(0, 2)
    '            total = dr("total")
    '            rowindex = e.Row.RowIndex
    '            catRowIndex = e.Row.RowIndex
    '            subtotal = dr("total")
    '        End If

    '        If dr("Category_Code").ToString.Length = 2 Then
    '            e.Row.Font.Bold = True
    '        End If

    '        If Request("nonzero").ToLower = "true" And dr("total") = "0" And dr("Category_Code").ToString.Length > 2 Then
    '            e.Row.Visible = False
    '        End If

    '        If dr("Category_Code").ToString.Length > 2 Then
    '            e.Row.Cells(1).Text = "&nbsp;&nbsp;&nbsp;" + dr("Category_Code").ToString
    '            If summary.ToLower = "true" Then
    '                e.Row.Visible = False
    '            End If
    '        End If

    '    End If
    'End Sub

#End Region


End Class
