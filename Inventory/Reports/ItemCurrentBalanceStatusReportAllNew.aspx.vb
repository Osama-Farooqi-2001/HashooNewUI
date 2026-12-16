Imports System.Data
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports System.Web.Services
Imports InventoryData.BLL

Partial Class ItemCurrentBalanceStatusReportAllNew
    Inherits System.Web.UI.Page

#Region "Declaration"
    Private _cls As clsSetup
    Private _objDataDetail As Issue_Detail
    Private CBO As PurchaseRequestReportBAL
    Private Const pageSize As Integer = 20
    Private FormID As Integer = 179
#End Region

#Region "Procedure"

    Private Sub fillddlItemStatus()
        Dim _ds As New DataSet
        Try
            _ds.ReadXml(Request.PhysicalApplicationPath & "Inventory\xml\ItemStatus.xml")

            ddlStatus.DataSource = _ds
            ddlStatus.DataMember = _ds.Tables(0).TableName
            ddlStatus.DataTextField = "Name"
            ddlStatus.DataValueField = "ID"
            ddlStatus.DataBind()
            Me.ddlStatus.Items.Insert(0, New ListItem("< All >", "0"))

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Function fillddlItemIDs() As DataTable
        ' calling in datagrid
        If Session("ItemsByCategory") Is Nothing Then
            Dim _myTable As DataTable
            _myTable = _objDataDetail.GetItemMasterData("ALL").Tables(0)
            Session("ItemsByCategory") = _myTable
        End If
        Return Session("ItemsByCategory")
    End Function

    Private Sub fillddlProperty()
        ' calling in datagrid
        Dim _myTable As DataTable
        Dim rst As Result
        _myTable = _objDataDetail.GetProperty(User.Identity.Name).ResultSet.Tables(0)
        rst = _objDataDetail.GetProperty(User.Identity.Name)
        ddlProperty.DataSource = _myTable
        ddlProperty.DataMember = _myTable.TableName
        ddlProperty.DataTextField = "Branch_Name"
        ddlProperty.DataValueField = "Branch_ID"
        ddlProperty.DataBind()
        Me.ddlProperty.Items.Insert(0, New ListItem("All", "-1"))
        Me.ddlProperty.SelectedValue = rst.ResultSet.Tables(1).Rows(0)("Branch_Id")
    End Sub

    Private Sub fillddlExpType()
        ' calling in datagrid
        Dim _myTable As DataTable
        _myTable = _objDataDetail.GetExpType().ResultSet.Tables(0)

        ddlExpType.DataSource = _myTable
        ddlExpType.DataMember = _myTable.TableName
        ddlExpType.DataTextField = "Expenditure_Type_Name"
        ddlExpType.DataValueField = "Expenditure_Type_ID"
        ddlExpType.DataBind()
        Me.ddlExpType.Items.Insert(0, New ListItem("All", "-1"))
    End Sub

    <WebMethod()>
    <Script.Services.ScriptMethod()>
    Public Shared Function GetItemList(
   ByVal prefixText As String,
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

    Private Sub fillddlNature()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select Item_Nature_id ,Item_Nature from setup_item_Nature_master order by 2")

            ddlNature.DataSource = _myTable
            ddlNature.DataMember = _myTable.TableName
            ddlNature.DataTextField = "Item_Nature"
            ddlNature.DataValueField = "Item_Nature_id"
            ddlNature.DataBind()
            Me.ddlNature.Items.Insert(0, New ListItem("< All >", 0))

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlWarehouse()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master WHERE 1=1 AND IsActive = 1 AND Branch_Id = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = '" + User.Identity.Name + "') order by 2")

            ddlWarehouse.DataSource = _myTable
            ddlWarehouse.DataMember = _myTable.TableName
            ddlWarehouse.DataTextField = "Name"
            ddlWarehouse.DataValueField = "id"
            ddlWarehouse.DataBind()
            Me.ddlWarehouse.Items.Insert(0, New ListItem("All", 0))

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillGridView1()
        Dim _myDs As DataSet
        Dim TotPrice As Double
        Dim _Count As Integer
        Dim _BalanceDate() As String = Nothing, _SqlWhere As String = ""
        Dim _dsStatus As New DataSet
        Try
            ' If Show Summary Only checked

            '' recent comment
            'If chkSummaryOnly.Checked Then
            '    Dim strQuery As New StringBuilder()
            '    strQuery.Append("SELECT Category_ID,Category_Code,Category_Name, SUM(Quantity*UnitPrice) AS 'Total' ")
            '    strQuery.Append("FROM(SELECT SCM.Category_ID,SCM.Category_Code ,SCM.Category_Name, C.Item_ID, ")
            '    strQuery.Append("CASE WHEN CBD.Serial_No IS NULL THEN C.Balance_Quantity ELSE 1 END AS 'Quantity', ")
            '    strQuery.Append("Round(dbo.[GET_AVG_UNIT_PRICE](C.Item_ID,getdate(),C.Warehouse_ID,getdate()),2) AS 'UnitPrice' ")
            '    strQuery.Append("FROM Current_Balance C ")
            '    strQuery.Append("Left Outer join Current_Balance_Detail1 CBD ON C.Current_Balance_ID=CBD.Current_Balance_ID   ")
            '    strQuery.Append("Left Outer join Inventory_Setup_Item_Master ISIM ON C.Item_ID = ISIM.Item_ID ")
            '    strQuery.Append("Left Outer join Setup_Category_Master SCM ON SCM.Category_ID = ISIM.Category_ID ")
            '    strQuery.Append("where SCM.Category_ID IN (SELECT Category_ID FROM dbo.GET_ITEM_CATEGORY_ALL(" & ddlRootCategoryID.SelectedValue & ")) ")
            '    strQuery.Append("and C.Current_Balance_ID in (Select max(CB.Current_Balance_ID)  ")
            '    strQuery.Append("from Current_Balance CB, inventory_Setup_Item_Master SIM  ")
            '    strQuery.Append("where(CB.Item_ID = SIM.Item_ID) ")
            '    strQuery.Append("group by CB.Item_ID,CB.Item_Nature_ID,CB.Warehouse_ID,CB.Status_ID)  ")
            '    strQuery.Append(") CatTot ")
            '    strQuery.Append("Group By Category_ID, Category_Name, Category_Code ")
            '    strQuery.Append(" Order by Category_Code")

            '    ' Dim _myDsCategorywise As DataSet
            '    '_myDsCategorywise = _cls.Query(strQuery.ToString())

            '    'ViewState("sumCatTotalPrice") = _myDsCategorywise.Tables(0).Compute("Sum(Total)", "")
            '    'GridViewSummary.DataSource = _myDsCategorywise.Tables(0)
            '    'GridViewSummary.DataBind()
            '    'GridView1.Visible = False
            '    'GridViewSummary.Visible = True
            '    Exit Sub
            'Else
            '    'GridView1.Visible = True
            '    'GridViewSummary.Visible = False
            'End If
            '--------------------------------------------------------------------------
            '' recent comment

            ViewState("sumPageQuantity") = 0
            ' lblTotalQuantity.Text = 0

            'If txtItem.Text <> "" Then _SqlWhere = _SqlWhere & " And CB.Item_ID='" & Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("- ") + 1).Trim & "'"
            If Me.txtItem.Text.Length > 0 Then
                hdnitemCode.Value = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
                _SqlWhere = _SqlWhere & " And CB.Item_ID='" & Me.hdnitemCode.Value & "'"
            End If

            If ddlStatus.SelectedValue > "0" Then _SqlWhere = _SqlWhere & " And CB.Status_ID='" & Me.ddlStatus.SelectedValue & "'"
            If ddlNature.SelectedValue > 0 Then _SqlWhere = _SqlWhere & " And CB.Nature_ID ='" & Me.ddlNature.SelectedValue & "'"
            If ddlWarehouse.SelectedValue > 0 Then _SqlWhere = _SqlWhere & " And CB.Warehouse_ID='" & Me.ddlWarehouse.SelectedValue & "'"
            'If ddlRootCategoryID.SelectedValue > 0 Then _SqlWhere = _SqlWhere & " AND CB.ITEM_ID IN (SELECT ITEM_ID FROM inventory_setup_item_master WHERE Category_ID = " & ddlRootCategoryID.SelectedValue & ")"
            If ddlRootCategoryID.SelectedValue > 0 Then _SqlWhere = _SqlWhere & " AND CB.ITEM_ID IN (SELECT ITEM_ID FROM inventory_setup_item_master WHERE Category_ID IN (SELECT Category_ID FROM dbo.GET_ITEM_CATEGORY_ALL(" & ddlRootCategoryID.SelectedValue & ")))"
            '_SqlWhere = _SqlWhere & " And CB.Balance_Quantity>0 "

            If Me.txtBalanceDate.Text.Length = 10 Then
                _BalanceDate = Me.txtBalanceDate.Text.Split("/")
                _BalanceDate(0) = _BalanceDate(2) & "-" & _BalanceDate(1) & "-" & _BalanceDate(0)
                _SqlWhere = _SqlWhere & " And CB.Created_Date <= '" & _BalanceDate(0) & " 23:59:00'"
            End If

            '_myDs = _cls.QueryPartial("SELECT C.Current_Balance_ID, C.Item_ID, I.Name 'Item_Name',CASE WHEN CBD.Serial_No IS NULL THEN '' ELSE CBD.Serial_No END 'Serial_No',CASE WHEN CBD.Serial_No IS NULL THEN C.Balance_Quantity ELSE 1 END 'Balance_Quantity',I.Measurement_Type, C.Status_ID, N.Nature, W.Warehouse_Name 'Warehouse',C.Transaction_ID, Case When rd.Transaction_ID is Null  Then '' Else rd.Transaction_ID End 'Receipt_Transaction', rm.Origin_Type, Cast(rm.Origin_ID as CHAR) Origin_ID, CONVERT(varchar,C.Created_Date, 103) 'Balance_Date' FROM inventory_setup_item_master I, setup_nature_master N,setup_warehouse_master W,Current_Balance C Left Outer join Current_Balance_Detail1 CBD ON C.Current_Balance_ID=CBD.Current_Balance_ID Left Outer Join Receipt_Detail rd on rd.Item_ID=C.Item_ID and rd.ID= (Select Max(ID) from Receipt_Master rm, Receipt_Detail rd1 where rd1.Item_ID=c.Item_ID and rd1.Serial_No=Case When CBD.Serial_No Is Null Then '' Else CBD.Serial_No End and rd1.Nature_ID=C.Nature_ID and rd1.Status=C.Status_ID and rd1.Transaction_ID=rm.Transaction_ID and rm.Warehouse_ID=C.Warehouse_ID) Left Outer Join Receipt_Master rm on rm.Transaction_ID=rd.Transaction_ID where C.Item_ID = I.Item_ID and C.Nature_ID = N.Nature_ID and C.Warehouse_ID = W.Warehouse_ID and C.Current_Balance_ID in (Select max(CB.Current_Balance_ID) from Current_Balance CB, inventory_Setup_Item_Master SIM where CB.Item_ID=SIM.Item_ID " & _SqlWhere & " group by CB.Item_ID,CB.Nature_ID,CB.Warehouse_ID,CB.Status_ID) ORDER BY I.Name; SELECT count(*), Sum(CASE WHEN CBD.Serial_No IS NULL THEN C.Balance_Quantity ELSE 1 END) FROM Current_Balance C Left Outer join Current_Balance_Detail1 CBD ON C.Current_Balance_ID=CBD.Current_Balance_ID where C.Current_Balance_ID in (Select max(CB.Current_Balance_ID) from Current_Balance CB, inventory_Setup_Item_Master SIM where CB.Item_ID=SIM.Item_ID " & _SqlWhere & " group by CB.Item_ID,CB.Nature_ID,CB.Warehouse_ID,CB.Status_ID)", ViewState("startRowIndex"), pageSize, "Current_Balance")
            _myDs = _cls.Query("SELECT C.Current_Balance_ID, C.Item_ID, I.Name 'Item_Name',CASE WHEN CBD.Serial_No IS NULL THEN '' ELSE CBD.Serial_No END 'Serial_No',CASE WHEN CBD.Serial_No IS NULL THEN C.Balance_Quantity ELSE 1 END 'Balance_Quantity',I.Measurement_Type, C.Status_ID, N.Nature, W.Warehouse_Name 'Warehouse',C.Transaction_ID, CONVERT(varchar,C.Created_Date, 103) 'Balance_Date', Round(dbo.[GET_AVG_UNIT_PRICE](C.Item_ID,getdate(),C.Warehouse_ID,getdate()),2) as Unit_Price FROM inventory_setup_item_master I, setup_nature_master N,setup_warehouse_master W,Current_Balance C Left Outer join Current_Balance_Detail1 CBD ON C.Current_Balance_ID=CBD.Current_Balance_ID  where C.Item_ID = I.Item_ID and C.Nature_ID = N.Nature_ID and C.Warehouse_ID = W.Warehouse_ID and C.Current_Balance_ID in (Select max(CB.Current_Balance_ID) from Current_Balance CB, inventory_Setup_Item_Master SIM where CB.Item_ID=SIM.Item_ID " & _SqlWhere & " group by CB.Item_ID,CB.Nature_ID,CB.Warehouse_ID,CB.Status_ID) ORDER BY C.Item_ID")

            If _myDs.Tables(0).Rows.Count > 0 Then
                If Me.chkNonZeroQuantity.Checked Then
                    _myDs.Tables(0).DefaultView.RowFilter = " Balance_Quantity <> 0"
                End If

                'to generate Serial No to view in grid 
                _myDs.Tables(0).Columns.Add("SNo")

                _Count = CType(ViewState("startRowIndex"), Integer) + 1
                For i As Integer = 0 To _myDs.Tables(0).Rows.Count - 1
                    _myDs.Tables(0).Rows(i)("SNo") = _Count
                    _Count += 1
                    TotPrice = TotPrice + (_myDs.Tables(0).Rows(i)("Balance_Quantity") * _myDs.Tables(0).Rows(i)("Unit_Price"))
                Next i
            End If

            ViewState("sumPageQuantity") = _myDs.Tables(0).Compute("Sum(Balance_Quantity)", "")
            ViewState("sumTotalPrice") = TotPrice
            'GridView1.DataSource = _myDs.Tables(0)
            'GridView1.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlRootCategoryID()

        Dim rst As Result = _objDataDetail.GetCategoryData(0)

        If rst.IsSuccessful = True Then
            Me.ddlRootCategoryID.Items.Clear()
            Me.ddlRootCategoryID.Items.Add(New ListItem("All", "0"))

            For Each dr As DataRow In rst.ResultSet.Tables(0).Rows
                Dim name As String = dr.Item("CategoryData").ToString.Split("|")(1)
                If dr.Item("CategoryData").ToString.Split("|")(2).Trim <> String.Empty Then
                    name = String.Concat(name, " [", dr.Item("Category_Code"), "]")
                End If
                Dim S As String = New String("-", CStr((dr.Item("Depth") - 1) * 6))
                Me.ddlRootCategoryID.Items.Add(New ListItem(String.Concat(S, Chr(187), " ", name), dr.Item("Category_ID")))

            Next
        Else
            Me.lblError.Text = rst.Message
        End If
    End Sub

    'Private Sub fillddlPriority()
    '    Dim _dsTemp As New DataSet
    '    Try
    '        If Session("DSItemPriority") Is Nothing Then
    '            _dsTemp.ReadXml(Request.PhysicalApplicationPath & "Inventory\xml\ItemPriority.xml")
    '            '_dsTemp = CreateDataSetRow(_dsTemp, 0, "< All >")
    '            Session("DSItemPriority") = _dsTemp
    '        End If

    '        _dsTemp = CType(Session("DSItemPriority"), DataSet)
    '        ddlPriority.DataSource = _dsTemp.Tables(0)
    '        ddlPriority.DataMember = _dsTemp.Tables(0).TableName
    '        ddlPriority.DataTextField = "Type"
    '        ddlPriority.DataValueField = "ID"
    '        ddlPriority.DataBind()
    '        Me.ddlPriority.Items.Insert(0, New ListItem("< All >", ""))

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub

#End Region

#Region "Events"
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Private Sub Page_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        _cls = New clsSetup
        _objDataDetail = New Issue_Detail
        CBO = New PurchaseRequestReportBAL()

        Try
            If Not Page.IsPostBack Then
                Session("UserName") = User.Identity.Name
                Dim blnLogin As Boolean = False
                If Session("InventoryUserRights") Is Nothing Then
                    'FROM MASTER SETUP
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


                '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''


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

                ''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                If blnLogin = False Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../../default.aspx'</Script>")
                    Exit Sub
                End If
                ViewState("UserID") = User.Identity.Name

                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), FormID, "CanView") = False Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../../default.aspx'</Script>")
                    Exit Sub
                End If

                fillddlRootCategoryID()
                fillddlItemStatus()
                fillddlNature()
                fillddlWarehouse()
                fillddlItemIDs()
                fillddlExpType()
                fillddlProperty()

                ViewState("startRowIndex") = 0
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnView_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnView.Click
        '' ViewState("startRowIndex") = 0

        Dim item As String
        Dim itemtext As String
        If Me.txtItem.Text.Length > 0 Then
            item = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
            itemtext = Me.txtItem.Text.Substring(0, Me.txtItem.Text.IndexOf("-- ") - 3).Trim
        Else
            item = String.Empty
            itemtext = String.Empty
        End If

        Dim querystring As String
        'querystring = String.Format("?status={0}&statustext={1}&nature={2}&naturetext={3}&warehouse={4}&warehousetext={5}&balancedate={6}&item={7}&itemtext={8}&category={9}&categorytext={10}&summary={11}&nonzero={12}&showserialno={13}&priority={14}&unitpriceexp={15}&unitprice={16}",
        '                            ddlStatus.SelectedValue, ddlStatus.SelectedItem.Text, ddlNature.SelectedValue, ddlNature.SelectedItem.Text, ddlWarehouse.SelectedValue, ddlWarehouse.SelectedItem.Text, txtBalanceDate.Text, item, itemtext, ddlRootCategoryID.SelectedValue, ddlRootCategoryID.SelectedItem.Text, chkSummaryOnly.Checked, chkNonZeroQuantity.Checked, chkShowSerialNo.Checked, ddlUnitPriceExpression.SelectedValue, txtUnitPrice.Text.Trim)

        querystring = String.Format("?status={0}&statustext={1}&nature={2}&naturetext={3}&warehouse={4}&warehousetext={5}&balancedate={6}&item={7}&itemtext={8}&category={9}&categorytext={10}&summary={11}&nonzero={12}&showserialno={13}&unitpriceexp={14}&unitprice={15}&stock={16}&exptype={17}&stocktext={18}&exptypetext={19}&PropertyID={20}&Property={21}",
                                    ddlStatus.SelectedValue, ddlStatus.SelectedItem.Text, ddlNature.SelectedValue, ddlNature.SelectedItem.Text, ddlWarehouse.SelectedValue, ddlWarehouse.SelectedItem.Text, txtBalanceDate.Text, item, itemtext, ddlRootCategoryID.SelectedValue, ddlRootCategoryID.SelectedItem.Text, chkSummaryOnly.Checked, chkNonZeroQuantity.Checked, chkShowSerialNo.Checked, ddlUnitPriceExpression.SelectedValue, txtUnitPrice.Text.Trim, ddlStoreItems.SelectedValue.Trim(), ddlExpType.SelectedValue, ddlStoreItems.SelectedItem.ToString().Trim(), ddlExpType.SelectedItem.ToString().Trim(), ddlProperty.SelectedValue, ddlProperty.SelectedItem.Text)

        ''Page.Validate()
        ''If Page.IsValid Then
        'ViewState("Click") = IIf(ViewState("Click") = "", "0", ViewState("Click") + 1)
        'Dim temp = "window.open('ItemCurrentBalanceStatusReportAllPrintNew.aspx" & querystring & "', null,'left=0,top=0,status=no,height=700,width=810,menubar=no,scrollbars=yes,toolbar=no')"

        'Response.Redirect("ItemCurrentBalanceStatusReportAllPrint.aspx" & querystring)

        '' Old Script to load new popup page
        ScriptManager.RegisterClientScriptBlock(Me.Page, Me.GetType, New Guid().ToString, "window.open('ItemCurrentBalanceStatusReportAllPrintNew.aspx" & querystring & "', null,'left=0,top=0,status=no,height=700,width=810,menubar=no,scrollbars=yes,toolbar=no')", True)

        'ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString, "window.open('\'../Reports/StockinHandPrintReport.aspx" & querystring & "')", True)

        'ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString, "window.open('../Reports/StockinHandPrintReport.aspx" & querystring & "')", True)

        'ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString(), ("window.open(StockinHandPrintReport.aspx" + (querystring + "')")), True)

        'ScriptManager.RegisterClientScriptBlock(Me.Page, Me.GetType, New Guid().ToString(), "window.open('StockinHandPrintReport.aspx" & querystring & "', null,'left=0,top=0,status=no,height=800,width=910,menubar=no,scrollbars=yes,toolbar=no')", True)

        ''ScriptManager.RegisterClientScriptBlock(Me.Page, Me.GetType, New Guid().ToString, "window.open('deliveryNote.aspx?IssueType=" & ViewState("IssueType") & "&IssueID=" & ViewState("IssueID") & "&IssueDate=" & ViewState("IssueDate") & "&IssueRefNo=" & _IssueRef & "', null,'left=0,top=0,status=no,height=700,width=810,menubar=no,scrollbars=yes,toolbar=no')", True)
        ''End If
        'fillGridView1()
    End Sub

    Private Sub btnPrintView_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrintView.Click
        '' ViewState("startRowIndex") = 0

        Dim item As String
        Dim itemtext As String
        If Me.txtItem.Text.Length > 0 Then
            item = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
            itemtext = Me.txtItem.Text.Substring(0, Me.txtItem.Text.IndexOf("-- ") - 3).Trim
        Else
            item = String.Empty
            itemtext = String.Empty
        End If

        Dim querystring As String
        'querystring = String.Format("?status={0}&statustext={1}&nature={2}&naturetext={3}&warehouse={4}&warehousetext={5}&balancedate={6}&item={7}&itemtext={8}&category={9}&categorytext={10}&summary={11}&nonzero={12}&showserialno={13}&priority={14}&unitpriceexp={15}&unitprice={16}",
        '                            ddlStatus.SelectedValue, ddlStatus.SelectedItem.Text, ddlNature.SelectedValue, ddlNature.SelectedItem.Text, ddlWarehouse.SelectedValue, ddlWarehouse.SelectedItem.Text, txtBalanceDate.Text, item, itemtext, ddlRootCategoryID.SelectedValue, ddlRootCategoryID.SelectedItem.Text, chkSummaryOnly.Checked, chkNonZeroQuantity.Checked, chkShowSerialNo.Checked, ddlUnitPriceExpression.SelectedValue, txtUnitPrice.Text.Trim)

        querystring = String.Format("?status={0}&statustext={1}&nature={2}&naturetext={3}&warehouse={4}&warehousetext={5}&balancedate={6}&item={7}&itemtext={8}&category={9}&categorytext={10}&summary={11}&nonzero={12}&showserialno={13}&unitpriceexp={14}&unitprice={15}&stock={16}&exptype={17}&stocktext={18}&exptypetext={19}&PropertyID={20}&Property={21}",
                                    ddlStatus.SelectedValue, ddlStatus.SelectedItem.Text, ddlNature.SelectedValue, ddlNature.SelectedItem.Text, ddlWarehouse.SelectedValue, ddlWarehouse.SelectedItem.Text, txtBalanceDate.Text, item, itemtext, ddlRootCategoryID.SelectedValue, ddlRootCategoryID.SelectedItem.Text, chkSummaryOnly.Checked, chkNonZeroQuantity.Checked, chkShowSerialNo.Checked, ddlUnitPriceExpression.SelectedValue, txtUnitPrice.Text.Trim, ddlStoreItems.SelectedValue.Trim(), ddlExpType.SelectedValue, ddlStoreItems.SelectedItem.ToString().Trim(), ddlExpType.SelectedItem.ToString().Trim(), ddlProperty.SelectedValue, ddlProperty.SelectedItem.Text)

        ''Page.Validate()
        ''If Page.IsValid Then
        'ViewState("Click") = IIf(ViewState("Click") = "", "0", ViewState("Click") + 1)
        'Dim temp = "window.open('ItemCurrentBalanceStatusReportAllPrintNew.aspx" & querystring & "', null,'left=0,top=0,status=no,height=700,width=810,menubar=no,scrollbars=yes,toolbar=no')"

        'Response.Redirect("ItemCurrentBalanceStatusReportAllPrint.aspx" & querystring)

        '' Old Script to load new popup page
        'ScriptManager.RegisterClientScriptBlock(Me.Page, Me.GetType, New Guid().ToString, "window.open('ItemCurrentBalanceStatusReportAllPrintNew.aspx" & querystring & "', null,'left=0,top=0,status=no,height=700,width=810,menubar=no,scrollbars=yes,toolbar=no')", True)

        'ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString, "window.open('\'../Reports/StockinHandPrintReport.aspx" & querystring & "')", True)

        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString, "window.open('../Reports/StockinHandPrintReport.aspx" & querystring & "')", True)

        'ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, New Guid().ToString(), ("window.open(StockinHandPrintReport.aspx" + (querystring + "')")), True)

        'ScriptManager.RegisterClientScriptBlock(Me.Page, Me.GetType, New Guid().ToString(), "window.open('StockinHandPrintReport.aspx" & querystring & "', null,'left=0,top=0,status=no,height=800,width=910,menubar=no,scrollbars=yes,toolbar=no')", True)

        ''ScriptManager.RegisterClientScriptBlock(Me.Page, Me.GetType, New Guid().ToString, "window.open('deliveryNote.aspx?IssueType=" & ViewState("IssueType") & "&IssueID=" & ViewState("IssueID") & "&IssueDate=" & ViewState("IssueDate") & "&IssueRefNo=" & _IssueRef & "', null,'left=0,top=0,status=no,height=700,width=810,menubar=no,scrollbars=yes,toolbar=no')", True)
        ''End If
        'fillGridView1()
    End Sub

    'Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibtnExport.Click
    '    'GridViewExportUtil.Export("ItemCurrentBalanceStatusReportAll.xls", Me.GridView1)
    'End Sub

    Protected Sub ddlProperty_SelectedIndexChanged(sender As Object, e As EventArgs)

        Dim rstWarehouse As Result = CBO.GetWarehouseByPropertyID(Convert.ToInt32(ddlProperty.SelectedValue))
        ddlWarehouse.DataSource = rstWarehouse.ResultSet.Tables(0)
        ddlWarehouse.DataTextField = "Warehouse_Name"
        ddlWarehouse.DataValueField = "Warehouse_ID"
        ddlWarehouse.DataBind()
        Me.ddlWarehouse.Items.Insert(0, New ListItem(" All ", "-1"))

    End Sub

#End Region


End Class
