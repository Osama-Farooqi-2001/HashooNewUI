Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL
Imports System.Web.Services

Partial Class WebInventory_ItemBalanceHistoryReport
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Private _objDataDetail As Issue_Detail
    Private Const pageSize As Integer = 50
    Dim FormID As Integer = 176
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
        Dim _myDs As New DataSet
        Dim _Count, _BalanceQty As Integer
        Dim _FromDate() As String = Nothing, _ToDate() As String = Nothing, _SqlWhere As String = ""
        Dim _dsStatus As New DataSet
        Try
            ViewState("sumRecPageQuantity") = 0
            ViewState("sumIssPageQuantity") = 0
            ViewState("sumCBPageQuantity") = 0

            'ViewState("sumRecPageUnitPrice") = 0
            ViewState("sumRecPageTotPrice") = 0

            'ViewState("sumIssPageUnitPrice") = 0
            ViewState("sumIssPageTotPrice") = 0

            'ViewState("sumCBPageUnitPrice") = 0
            ViewState("sumCBPageTotPrice") = 0

            Me.lblRecTotalQuantity.Text = 0
            Me.lblIssTotalQuantity.Text = 0
            btnFirst.Visible = True
            btnPrevious.Visible = True
            btnNext.Visible = True
            btnLast.Visible = True
            lblCurrentPage.Visible = True
            lbltotalPages.Visible = True
            lblPageText1.Visible = True
            lblPageText2.Visible = True

            'If txtItem.Text <> "" Then _SqlWhere = _SqlWhere & " And C.Item_ID='" & Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("- ") + 1).Trim & "'"
            If Me.txtItem.Text.Length > 0 Then
                hdnitemCode.Value = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
                _SqlWhere = _SqlWhere & " And C.Item_ID='" & Me.hdnitemCode.Value & "'"
            End If

            If ddlStatus.SelectedValue > "0" Then _SqlWhere = _SqlWhere & " And C.Status_ID='" & Me.ddlStatus.SelectedValue & "'"
            If ddlNature.SelectedValue > 0 Then _SqlWhere = _SqlWhere & " And C.Nature_ID ='" & Me.ddlNature.SelectedValue & "'"
            If ddlWarehouse.SelectedValue > 0 Then _SqlWhere = _SqlWhere & " And C.Warehouse_ID='" & Me.ddlWarehouse.SelectedValue & "'"

            'If Me.txtFromDate.Text.Length = 10 Then
            _FromDate = Me.txtFromDate.Text.Split("/")
            _FromDate(0) = _FromDate(2) & "-" & _FromDate(1) & "-" & _FromDate(0)
            _ToDate = Me.txtToDate.Text.Split("/")
            _ToDate(0) = _ToDate(2) & "-" & _ToDate(1) & "-" & _ToDate(0)
            _SqlWhere = _SqlWhere & " And C.Created_Date Between '" & _FromDate(0) & " 00:00:00' And '" & _ToDate(0) & " 23:59:59'"
            'End If

            '_myDs = _cls.QueryPartial("SELECT C.Current_Balance_ID, C.Created_Date 'Balance_Date', C.Item_ID, I.Name 'Item_Name',CASE WHEN CBD.Serial_No IS NULL THEN '' ELSE CBD.Serial_No END 'Serial_No',C.Receive_Quantity,C.Issue_Quantity,C.Balance_Quantity,CASE WHEN C.Receive_Quantity = 0 THEN '' ELSE C.Transaction_ID END 'Receive_Transaction', CASE WHEN C.Issue_Quantity = 0 THEN '' ELSE C.Transaction_ID END 'Issue_Transaction',W.Warehouse_Name 'Warehouse', N.Nature ,C.Status_ID FROM inventory_setup_item_master I, setup_nature_master N,setup_warehouse_master W,Current_Balance C Left Outer join Current_Balance_Detail1 CBD ON C.Current_Balance_ID=CBD.Current_Balance_ID where C.Item_ID = I.Item_ID and C.Nature_ID = N.Nature_ID and C.Warehouse_ID = W.Warehouse_ID " & _SqlWhere & " ORDER BY C.Created_Date,C.Warehouse_ID,C.Nature_ID,C.Status_ID; SELECT count(*), Sum(C.Receive_Quantity) 'SumRecQty', Sum(C.Issue_Quantity) 'SumIssQty' FROM Current_Balance C where C.Item_ID is not null " & _SqlWhere & " ORDER BY 1", ViewState("startRowIndex"), pageSize, "Current_Balance")
            '_myDs = _cls.QueryPartial("SELECT C.Current_Balance_ID, C.Created_Date 'Balance_Date', C.Item_ID, I.Name 'Item_Name',CASE WHEN CBD.Serial_No IS NULL THEN '' ELSE CBD.Serial_No END 'Serial_No',C.Receive_Quantity,C.Issue_Quantity,C.Balance_Quantity,(Select Top 1 Unit_Price From dbo.Receipt_detail where transaction_id = C.Transaction_ID And item_id = C.Item_ID) 'Rec_Unit_Price', (Select Top 1 UnitPrice From dbo.issue_detail where transaction_id = C.Transaction_ID And item_id = C.Item_ID ) 'Iss_Unit_Price', Round(dbo.[GET_AVG_UNIT_PRICE](C.Item_ID,C.Created_Date,C.Warehouse_ID,C.Created_Date),2) As 'CB_Unit_Price', CASE WHEN C.Receive_Quantity = 0 THEN '' ELSE C.Transaction_ID END 'Receive_Transaction', CASE WHEN C.Issue_Quantity = 0 THEN '' ELSE C.Transaction_ID END 'Issue_Transaction',W.Warehouse_Name 'Warehouse', N.Nature ,C.Status_ID FROM inventory_setup_item_master I, setup_nature_master N,setup_warehouse_master W,Current_Balance C Left Outer join Current_Balance_Detail1 CBD ON C.Current_Balance_ID=CBD.Current_Balance_ID where C.Item_ID = I.Item_ID and C.Nature_ID = N.Nature_ID and C.Warehouse_ID = W.Warehouse_ID " & _SqlWhere & " ORDER BY C.Created_Date,C.Warehouse_ID,C.Nature_ID,C.Status_ID; SELECT count(*), Sum(C.Receive_Quantity) 'SumRecQty', Sum(C.Issue_Quantity) 'SumIssQty' FROM Current_Balance C where C.Item_ID is not null " & _SqlWhere & " ORDER BY 1", ViewState("startRowIndex"), pageSize, "Current_Balance")
            _myDs = _cls.QueryPartial("SELECT C.Current_Balance_ID, C.Created_Date 'Balance_Date', C.Item_ID, I.Name 'Item_Name',CASE WHEN CBD.Serial_No IS NULL THEN '' ELSE CBD.Serial_No END 'Serial_No',C.Receive_Quantity,C.Issue_Quantity,C.Balance_Quantity,(Select Top 1 Unit_Price From dbo.Receipt_detail where transaction_id = C.Transaction_ID And item_id = C.Item_ID) 'Rec_Unit_Price', (Select Top 1 UnitPrice From dbo.issue_detail where transaction_id = C.Transaction_ID And item_id = C.Item_ID ) 'Iss_Unit_Price', Round(dbo.[GET_AVG_UNIT_PRICE](C.Item_ID,C.Created_Date,C.Warehouse_ID,C.Created_Date),2) As 'CB_Unit_Price', CASE WHEN C.Receive_Quantity = 0 THEN '' ELSE C.Transaction_ID END 'Receive_Transaction', CASE WHEN C.Issue_Quantity = 0 THEN '' ELSE C.Transaction_ID END 'Issue_Transaction',W.Warehouse_Name 'Warehouse', N.Nature ,C.Status_ID FROM inventory_setup_item_master I, setup_nature_master N,setup_warehouse_master W,Current_Balance C Left Outer join Current_Balance_Detail1 CBD ON C.Current_Balance_ID=CBD.Current_Balance_ID where C.Item_ID = I.Item_ID and C.Nature_ID = N.Nature_ID and C.Warehouse_ID = W.Warehouse_ID " & _SqlWhere & " ORDER BY C.Created_Date,C.Warehouse_ID,C.Nature_ID,C.Status_ID; SELECT @@ROWCOUNT as Total", ViewState("startRowIndex"), pageSize, "Current_Balance")

            If _myDs.Tables(0).Rows.Count > 0 Then
                ViewState("TotalRows") = _myDs.Tables(1).Rows(0)(0)
                Me.lblRecTotalQuantity.Text = _myDs.Tables(0).Compute("Sum(Receive_Quantity)", "") 'String.Format("{0:0.##}", _myDs.Tables(1).Rows(0)(1))
                Me.lblIssTotalQuantity.Text = _myDs.Tables(0).Compute("Sum(Issue_Quantity)", "") 'String.Format("{0:0.##}", _myDs.Tables(1).Rows(0)(2))
                _myDs.Tables(1).Rows.Clear()

                'to generate Serial No to view in grid 
                _myDs.Tables(0).Columns.Add("SNo")

                _Count = CType(ViewState("startRowIndex"), Integer) + 1
                _BalanceQty = CType(_myDs.Tables(0).Rows(0)("Balance_Quantity"), Double)

                For i As Integer = 0 To _myDs.Tables(0).Rows.Count - 1
                    _myDs.Tables(0).Rows(i)("SNo") = _Count
                    _Count += 1

                    If i > 0 Then
                        'for Serial No. items
                        If _myDs.Tables(0).Rows(i)("Current_Balance_ID") = _myDs.Tables(0).Rows(i - 1)("Current_Balance_ID") Then
                            _myDs.Tables(0).Rows(i)("Receive_Quantity") = DBNull.Value
                            _myDs.Tables(0).Rows(i)("Issue_Quantity") = DBNull.Value
                            _myDs.Tables(0).Rows(i)("Balance_Quantity") = DBNull.Value
                            _myDs.Tables(0).Rows(i)("Receive_Transaction") = DBNull.Value
                            _myDs.Tables(0).Rows(i)("Issue_Transaction") = DBNull.Value
                            _myDs.Tables(0).Rows(i)("Warehouse") = DBNull.Value
                            _myDs.Tables(0).Rows(i)("Nature") = DBNull.Value
                            _myDs.Tables(0).Rows(i)("Status_ID") = DBNull.Value
                            '  Else
                            ' _BalanceQty = _BalanceQty + _myDs.Tables(0).Rows(i)("Receive_Quantity") - _myDs.Tables(0).Rows(i)("Issue_Quantity")
                            ' _myDs.Tables(0).Rows(i)("Balance_Quantity") = _BalanceQty
                        End If
                    End If

                    ViewState("sumRecPageQuantity") = ViewState("sumRecPageQuantity") + IIf(_myDs.Tables(0).Rows(i).IsNull("Receive_Quantity"), 0, _myDs.Tables(0).Rows(i)("Receive_Quantity"))
                    ViewState("sumIssPageQuantity") = ViewState("sumIssPageQuantity") + IIf(_myDs.Tables(0).Rows(i).IsNull("Issue_Quantity"), 0, _myDs.Tables(0).Rows(i)("Issue_Quantity"))
                    ViewState("sumCBPageQuantity") = ViewState("sumCBPageQuantity") + IIf(_myDs.Tables(0).Rows(i).IsNull("Balance_Quantity"), 0, _myDs.Tables(0).Rows(i)("Balance_Quantity"))

                    'ViewState("sumRecPageUnitPrice") = ViewState("sumRecPageUnitPrice") + IIf(_myDs.Tables(0).Rows(i).IsNull("Rec_Unit_Price"), 0, _myDs.Tables(0).Rows(i)("Rec_Unit_Price"))
                    ViewState("sumRecPageTotPrice") = ViewState("sumRecPageTotPrice") + (IIf(_myDs.Tables(0).Rows(i).IsNull("Rec_Unit_Price"), 0, _myDs.Tables(0).Rows(i)("Rec_Unit_Price")) * IIf(_myDs.Tables(0).Rows(i).IsNull("Balance_Quantity"), 0, _myDs.Tables(0).Rows(i)("Balance_Quantity")))

                    'ViewState("sumIssPageUnitPrice") = ViewState("sumIssPageUnitPrice") + IIf(_myDs.Tables(0).Rows(i).IsNull("Iss_Unit_Price"), 0, _myDs.Tables(0).Rows(i)("Iss_Unit_Price"))
                    ViewState("sumIssPageTotPrice") = ViewState("sumIssPageTotPrice") + (IIf(_myDs.Tables(0).Rows(i).IsNull("Issue_Quantity"), 0, _myDs.Tables(0).Rows(i)("Issue_Quantity")) * IIf(_myDs.Tables(0).Rows(i).IsNull("Iss_Unit_Price"), 0, _myDs.Tables(0).Rows(i)("Iss_Unit_Price")))

                    'ViewState("sumCBPageUnitPrice") = ViewState("sumCBPageUnitPrice") + IIf(_myDs.Tables(0).Rows(i).IsNull("CB_Unit_Price"), 0, _myDs.Tables(0).Rows(i)("CB_Unit_Price"))
                    ViewState("sumCBPageTotPrice") = ViewState("sumCBPageTotPrice") + (IIf(_myDs.Tables(0).Rows(i).IsNull("Balance_Quantity"), 0, _myDs.Tables(0).Rows(i)("Balance_Quantity")) * IIf(_myDs.Tables(0).Rows(i).IsNull("CB_Unit_Price"), 0, _myDs.Tables(0).Rows(i)("CB_Unit_Price")))

                Next i

                If ViewState("currentPageNumber") = 0 Then
                    ViewState("currentPageNumber") = 1
                End If
            End If

            '    Session("GVItemStatus") = _myDs.Tables(0)
            GridView1.DataSource = _myDs.Tables(0)
            GridView1.DataBind()

            setPages()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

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
        Dim i As Integer = 0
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

                fillddlItemStatus()
                fillddlNature()
                fillddlWarehouse()
                fillddlItemIDs()

                ViewState("startRowIndex") = 0
                ViewState("currentPageNumber") = 0

            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnView_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnView.Click
        ViewState("startRowIndex") = 0
        ViewState("currentPageNumber") = 0

        Page.Validate()
        If Page.IsValid = True Then
            fillGridView1()
        End If

    End Sub

    Protected Sub GridView1_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles GridView1.Sorting
        Try
            Dim _myDv As DataView = CType(Session("GVItemStatus"), DataTable).DefaultView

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

        fillGridView1()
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
            Me.lblerror.Text = ex.ToString
        End Try
    End Sub

    Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibtnExport.Click
        GridViewExportUtil.Export("ItemBalanceHistoryReport.xls", Me.GridView1)
    End Sub

#End Region

End Class
