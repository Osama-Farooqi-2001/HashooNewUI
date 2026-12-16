Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL
Imports System.Web.Services

Partial Class Inventory_Reports_ItemCurrentBalanceStatusReportAll
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Private _objDataDetail As Issue_Detail
    Private Const pageSize As Integer = 20
    Private FormID As Integer = 179
#End Region

#Region " Procedure "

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
            lblerror.Text = ex.ToString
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

    Private Sub fillddlNature()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select Nature_id ,Nature from setup_Nature_master order by 2")

            ddlNature.DataSource = _myTable
            ddlNature.DataMember = _myTable.TableName
            ddlNature.DataTextField = "Nature"
            ddlNature.DataValueField = "Nature_id"
            ddlNature.DataBind()
            Me.ddlNature.Items.Insert(0, New ListItem("< All >", 0))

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

    Private Sub fillGridView1()
        Dim _myDs As DataSet
        Dim TotPrice As Double
        Dim _Count As Integer
        Dim _BalanceDate() As String = Nothing, _SqlWhere As String = ""
        Dim _dsStatus As New DataSet
        Try
            ' If Show Summary Only checked
            If chkSummaryOnly.Checked Then
                Dim strQuery As New StringBuilder()

                strQuery.Append("SELECT Category_ID,Category_Code,Category_Name, SUM(Quantity*UnitPrice) AS 'Total' ")
                strQuery.Append("FROM(SELECT SCM.Category_ID,SCM.Category_Code ,SCM.Category_Name, C.Item_ID, ")
                strQuery.Append("CASE WHEN CBD.Serial_No IS NULL THEN C.Balance_Quantity ELSE 1 END AS 'Quantity', ")
                ''strQuery.Append("CASE WHEN CBD.Serial_No IS NULL THEN dbo.GET_ITEM_OB_QUANTITY_NEW(" & Me.hdnitemCode.Value & "," & Me.ddlNature.SelectedValue & "," & ddlStatus.SelectedValue & "," & ddlWarehouse.SelectedValue & ") ELSE 1 END AS 'Quantity', ")
                strQuery.Append("Round(dbo.[GET_AVG_UNIT_PRICE](C.Item_ID,getdate(),C.Warehouse_ID,getdate()),2) AS 'UnitPrice' ")
                strQuery.Append("FROM Current_Balance C ")
                ''strQuery.Append("Left Outer join Current_Balance_Detail1 CBD ON C.Current_Balance_ID=CBD.Current_Balance_ID   ")
                strQuery.Append("Left Outer join Inventory_Setup_Item_Master ISIM ON C.Item_ID = ISIM.Item_ID ")
                strQuery.Append("Left Outer join Setup_Category_Master SCM ON SCM.Category_ID = ISIM.Category_ID ")
                strQuery.Append("where SCM.Category_ID IN (SELECT Category_ID FROM dbo.GET_ITEM_CATEGORY_ALL(" & ddlRootCategoryID.SelectedValue & ")) ")
                ''strQuery.Append("and C.Current_Balance_ID in (Select max(CB.Current_Balance_ID)  ")
                strQuery.Append("from Current_Balance CB, inventory_Setup_Item_Master SIM  ")
                strQuery.Append("where(CB.Item_ID = SIM.Item_ID) ")
                strQuery.Append("group by CB.Item_ID,CB.Nature_ID,CB.Warehouse_ID,CB.Status_ID)  ")
                strQuery.Append(") CatTot ")
                strQuery.Append("Group By Category_ID, Category_Name, Category_Code ")
                strQuery.Append(" Order by Category_Code")

                Dim _myDsCategorywise As DataSet
                _myDsCategorywise = _cls.Query(strQuery.ToString())

                ViewState("sumCatTotalPrice") = _myDsCategorywise.Tables(0).Compute("Sum(Total)", "")
                GridViewSummary.DataSource = _myDsCategorywise.Tables(0)
                GridViewSummary.DataBind()
                GridView1.Visible = False
                GridViewSummary.Visible = True
                Exit Sub
            Else
                GridView1.Visible = True
                GridViewSummary.Visible = False
            End If
            '--------------------------------------------------------------------------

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
            _myDs = _cls.Query("SELECT C.Current_Balance_ID, C.Item_ID, I.Name 'Item_Name',CASE WHEN CBD.Serial_No IS NULL THEN '' ELSE CBD.Serial_No END 'Serial_No',CASE WHEN CBD.Serial_No IS NULL THEN C.Balance_Quantity ELSE 1 END 'Balance_Quantity',I.Measurement_Type, C.Status_ID, N.Nature, W.Warehouse_Name 'Warehouse',C.Transaction_ID, CONVERT(varchar,C.Created_Date, 103) 'Balance_Date', 0 as Unit_Price  FROM inventory_setup_item_master I, setup_nature_master N,setup_warehouse_master W,Current_Balance C Left Outer join Current_Balance_Detail1 CBD ON C.Current_Balance_ID=CBD.Current_Balance_ID  where C.Item_ID = I.Item_ID and C.Nature_ID = N.Nature_ID and C.Warehouse_ID = W.Warehouse_ID and C.Current_Balance_ID in (Select max(CB.Current_Balance_ID) from Current_Balance CB, inventory_Setup_Item_Master SIM where CB.Item_ID=SIM.Item_ID " & _SqlWhere & " group by CB.Item_ID,CB.Nature_ID,CB.Warehouse_ID,CB.Status_ID) ORDER BY I.Name")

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
            GridView1.DataSource = _myDs.Tables(0)
            GridView1.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlRootCategoryID()

        Dim rst As Result = _objDataDetail.GetCategoryData(0)

        If rst.IsSuccessful = True Then
            'Session("SetupCategoryMaster") = rst.ResultSet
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
                ViewState("UserID") = User.Identity.Name

                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), FormID, "CanView") = False Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If

                fillddlRootCategoryID()
                fillddlItemStatus()
                fillddlNature()
                fillddlWarehouse()
                fillddlItemIDs()

                ViewState("startRowIndex") = 0
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnView_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnView.Click
        ViewState("startRowIndex") = 0
        fillGridView1()
    End Sub

    Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibtnExport.Click
        GridViewExportUtil.Export("ItemCurrentBalanceStatusReportAll.xls", Me.GridView1)
    End Sub

    'Protected Sub GridView1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GridView1.PageIndexChanging
    '    GridView1.PageIndex = e.NewPageIndex
    '    GridView1.DataSource = CType(ViewState("GVItemStatus"), DataTable)
    '    GridView1.DataBind()
    'End Sub

    'Protected Sub GridView1_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles GridView1.RowCancelingEdit
    '    Try
    '        ViewState("ItemUniqueID") = 0
    '        lblError.Text = ""
    '        GridView1.EditIndex = -1
    '        fillGridView1()
    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    Finally

    '    End Try
    'End Sub

    'Protected Sub GridView1_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles GridView1.RowEditing
    '    Try
    '        ViewState("ItemUniqueID") = GridView1.DataKeys(e.NewEditIndex).Value
    '        GridView1.ShowFooter = False
    '        GridView1.EditIndex = e.NewEditIndex
    '        fillGridView1(ddlStatus.SelectedValue)

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    Finally

    '    End Try
    'End Sub

    'Protected Sub GridView1_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles GridView1.RowUpdating
    '    Dim ddlPHFRef As DropDownList
    '    Dim _UserID, _RetVal, _ReturnValue() As String
    '    Try
    '        ddlPHFRef = GridView1.Rows(e.RowIndex).FindControl("Edit_PHFRef")

    '        Page.Validate()
    '        If Page.IsValid = True Then
    '            ''_cls = New clsSetup
    '            If ddlPHFRef.SelectedValue = "" Or ddlPHFRef.SelectedValue Is Nothing Then
    '                _UserID = ""
    '            Else
    '                _UserID = ViewState("UserID")
    '            End If
    '            _RetVal = _cls.Insert("update Current_Balance set External_Ref_No = '" & ddlPHFRef.SelectedValue & "',Make_ID='" & _UserID & "',Make_Date= getdate() where ID = '" & ViewState("ItemUniqueID") & "'")

    '            _ReturnValue = _RetVal.Split(";")
    '            If _ReturnValue(0) = "0" Then
    '                lblerror.Text = _ReturnValue(1)
    '            Else
    '                lblerror.Text = ""
    '                ViewState("ItemUniqueID") = 0
    '                GridView1.EditIndex = -1
    '                fillGridView1(ddlStatus.SelectedValue)
    '                ' fillDGItemStatus(ddlItem.SelectedValue, ddlStatus.SelectedValue, ddlNature.SelectedValue, ddlWarehouse.SelectedValue, ddlTransactionID.SelectedValue)
    '            End If
    '        End If

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    Finally

    '    End Try
    'End Sub

    'Protected Sub GridView1_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles GridView1.Sorting
    '    Try
    '        Dim _myDv As DataView = CType(Session("GVItemStatus"), DataTable).DefaultView

    '        If _myDv.ApplyDefaultSort = True Then _myDv.Sort = e.SortExpression & " ASC" Else _myDv.Sort = e.SortExpression & " DESC"
    '        _myDv.ApplyDefaultSort = Not _myDv.ApplyDefaultSort
    '        GridView1.DataSource = _myDv
    '        GridView1.DataBind()

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    Finally

    '    End Try
    'End Sub

    'Protected Sub ddlTransactionID_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTransactionID.SelectedIndexChanged
    '    Try
    '        If ddlTransactionID.SelectedValue = "-- More --" Then
    '            fillddlTransactionID()
    '        End If

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub

#End Region

End Class
