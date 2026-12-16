Imports System.Data
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports System.Web.Services

Partial Class WebInventory_FinancialYearBalanceReport
    Inherits System.Web.UI.Page

#Region "Declaration"
    Private _cls As clsSetup
    Private _objDataDetail As Issue_Detail
    Dim FormID As Integer = 177
#End Region

#Region "Procedure"
    Private Sub fillDGBalance()
        'Dim _myTable As DataTable
        Dim Start_Date As String
        Dim Root_Category As Integer

        Dim Result As DataSet
        Try
            GridView1.Visible = True

            If (Me.txtStartDate.Text <> "" And Me.txtStartDate.Text.Length = 10) Then
                Start_Date = Convert.ToDateTime(UtilityMethods.GetMDYFormat(Me.txtStartDate.Text.Trim)).ToString()
            Else
                Start_Date = String.Empty
            End If

            If Me.txtItem.Text.Length > 0 Then
                hdnitemCode.Value = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("---") + 3).Trim()
            Else
                hdnitemCode.Value = "-1"
            End If

            'If Me.ddlRootCategoryID.SelectedValue > 0 Then
            Root_Category = ddlRootCategoryID.SelectedValue
            'End If

            ''_myTable = _cls.QueryTable("SELECT r.Financial_Year_Balance_ID 'ID',r.Item_ID 'Item ID', i.Name, CASE WHEN FD.Serial_No IS NULL THEN '' ELSE FD.Serial_No END 'Serial No.', CONVERT(varchar, CASE WHEN FD.Serial_No IS NULL THEN Convert(varchar,r.Balance_Quantity,102) ELSE 1 END) + ' ' + i.Measurement_Type 'Balance Quantity', N.Nature,r.Status_ID 'Status', w.Warehouse_Name 'Warehouse' FROM inventory_setup_item_master i, setup_warehouse_master w,setup_nature_master N,Financial_Year_Balance r Left Outer Join Financial_Year_Balance_Detail1 fd on r.Financial_Year_Balance_ID=fd.Financial_Year_Balance_ID Where r.Warehouse_ID = w.Warehouse_ID And r.Nature_ID = N.Nature_ID And r.Item_ID = i.Item_ID and (r.Item_ID = '" & Me.hdnitemCode.Value & "') AND (CONVERT(varchar, r.Balance_Date, 103) = '" & txtStartDate.Text & "')")
            '_myTable = _cls.QueryTable("SELECT r.Financial_Year_Balance_ID 'ID',r.Item_ID, i.Name, CASE WHEN FD.Serial_No IS NULL THEN '' ELSE FD.Serial_No END 'Serial_No', CASE WHEN FD.Serial_No IS NULL THEN round(r.Balance_Quantity,2) ELSE 1 END 'Quantity',round(IsNull(r.Unit_Price,0),2) 'Unit_Price',i.Measurement_Type ,(CASE WHEN FD.Serial_No IS NULL THEN round(r.Balance_Quantity,2) ELSE 1 END) * Round(IsNull(r.Unit_Price,0),2) As 'Total_Price', N.Nature,r.Status_ID, w.Warehouse_Name FROM inventory_setup_item_master i, setup_warehouse_master w,setup_nature_master N,Financial_Year_Balance r Left Outer Join Financial_Year_Balance_Detail1 fd on r.Financial_Year_Balance_ID=fd.Financial_Year_Balance_ID Where r.Warehouse_ID = w.Warehouse_ID And r.Nature_ID = N.Nature_ID And r.Item_ID = i.Item_ID " & _SqlWhere & " Order by r.Item_ID")
            ''   End If
            Result = _objDataDetail.GetFinancialYearReport(Start_Date, hdnitemCode.Value, Root_Category, ddlProperty.SelectedValue)
            ViewState("GVBalance") = Result.Tables(0)
            ViewState("sumTotalPrice") = Result.Tables(0).Compute("Sum(Total_Price)", "")
            GridView1.DataSource = Result.Tables(0)
            GridView1.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub

    Private Sub fillddlPropertyID()

        Dim rst As Result = _objDataDetail.GetProperty(User.Identity.Name)
        ddlProperty.DataSource = rst.ResultSet.Tables(0)
        ddlProperty.DataValueField = "Branch_ID"
        ddlProperty.DataTextField = "Branch_Name"
        ddlProperty.DataBind()
        ddlProperty.Items.Insert(0, New ListItem("All", "-1"))
        ddlProperty.SelectedValue = rst.ResultSet.Tables(1).Rows(0)("Branch_ID").ToString()

    End Sub

    Private Sub fillddlRootCategoryID()

        Dim rst As Result = _objDataDetail.GetCategoryData(0)

        If rst.IsSuccessful = True Then
            'Session("SetupCategoryMaster") = rst.ResultSet
            Me.ddlRootCategoryID.Items.Clear()
            Me.ddlRootCategoryID.Items.Add(New ListItem("< All >", "-1"))

            If ddlRootCategoryID.SelectedIndex <> -1 Then
                For Each dr As DataRow In rst.ResultSet.Tables(0).Rows
                    Dim name As String = dr.Item("CategoryData").ToString.Split("|")(1)
                    If dr.Item("CategoryData").ToString.Split("|")(2).Trim <> String.Empty Then
                        name = String.Concat(name, " [", dr.Item("Category_Code"), "]")
                    End If
                    Dim S As String = New String("-", CStr((dr.Item("Depth") - 1) * 6))
                    Me.ddlRootCategoryID.Items.Add(New ListItem(String.Concat(S, Chr(187), " ", name), dr.Item("Category_ID")))

                Next
            End If
        Else
            Me.lblerror.Text = rst.Message
        End If
    End Sub

    Function fillddlItemIDs() As DataTable
        ' calling in datagrid
        If Session("ItemsByCategory") Is Nothing Then
            Dim _myTable As DataTable
            _myTable = CType(_objDataDetail.GetItemMasterData("ALL"), DataSet).Tables(0)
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

#Region "Events"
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
                    Dim rst As Result = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Common.Modules.Inventory)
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
                'If UtilityMethods.IsRightAllowed(Session("InventoryUserRightsAlternate"), "FinancialYearBalanceReport.aspx", 5) = False Then
                '    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                '    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                '    Exit Sub
                'End If
                ' setDefaults()
                fillddlItemIDs()
                fillddlRootCategoryID()
                fillddlPropertyID()
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnSubmit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        fillDGBalance()
    End Sub

    Protected Sub GridView1_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles GridView1.PageIndexChanging
        GridView1.PageIndex = e.NewPageIndex
        GridView1.DataSource = CType(ViewState("GVBalance"), DataTable)
        GridView1.DataBind()
    End Sub

    Protected Sub GridView1_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles GridView1.Sorting
        Try
            Dim _myDv As DataView = CType(ViewState("GVBalance"), DataTable).DefaultView

            If _myDv.ApplyDefaultSort = True Then _myDv.Sort = e.SortExpression & " ASC" Else _myDv.Sort = e.SortExpression & " DESC"
            _myDv.ApplyDefaultSort = Not _myDv.ApplyDefaultSort
            GridView1.DataSource = _myDv
            GridView1.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try
    End Sub

    Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibtnExport.Click
        GridViewExportUtil.Export("FinancialYearBalanceReport.xls", Me.GridView1)
    End Sub
#End Region

End Class
