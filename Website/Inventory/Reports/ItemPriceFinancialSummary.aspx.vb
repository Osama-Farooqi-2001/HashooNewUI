Imports Modules.Common
Imports Security.SecurityBOL
Imports Procurement.ProcurementBOL
Imports Inventory.InventoryBOL
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Services

Partial Class Inventory_Reports_ItemPriceFinancialSummary
    Inherits System.Web.UI.Page

#Region "Declaration"
    Dim ItemPriceFormID As Integer = 184
    Private AMRBO As AdministrativeMaterialRequestBusinessObject
    Private _objData As Financial_Year_Process
#End Region

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        AMRBO = New AdministrativeMaterialRequestBusinessObject
        _objData = New Financial_Year_Process
        If Not Page.IsPostBack Then
            Session("UserName") = User.Identity.Name
            Session("Items") = Nothing
            Session("ItemsByCategory") = Nothing
            If Session("InventoryUserRights") Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.Procurement)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("InventoryUserRights") = rst.ResultSet.Tables(0)
                    Else
                        'Alert.Show("You aren't allowed to access the page!")
                        Response.Redirect("../default.aspx", True)
                    End If
                End If
            End If

            If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), ItemPriceFormID, "CanView") = False Then
                Response.Redirect("../default.aspx", True)
            End If
            LoadFinancialYearBalanceStatus()
            'FillCategories()
            fillddlItemID()
        End If
    End Sub

    Function fillddlItemID() As DataTable
        ' calling in datagrid
        If Session("Items") Is Nothing Or Session("ItemsByCategory") Is Nothing Then
            'Dim _myTable As DataTable
            '_myTable = AMRBO.GetItemMasterData("ALL").Tables(0)
            'Session("Items") = _myTable
            Session("Items") = Nothing
            'Session("ItemsByCategory") = _myTable
            Session("ItemsByCategory") = Nothing
        End If
        Return Session("Items")
    End Function

    'Public Sub FillCategories()
    '    Me.ddlCategoryAdd.DataSource = AMRBO.GetItemCategoryData().ResultSet.Tables(0)
    '    Me.ddlCategoryAdd.DataTextField = "Category_Name"
    '    Me.ddlCategoryAdd.DataValueField = "Category_ID"
    '    ddlCategoryAdd.DataBind()

    'End Sub

    Public Function FillddlCategoryItem(ByVal CategoryID As Long) As Result
        ' calling in case of Add
        Return AMRBO.GetItemData(CategoryID)
    End Function

    Protected Sub Add_ItemCategory_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim ddlItemCategory As DropDownList = CType(sender, DropDownList)
            Me.txtitem.Text = ""
            Me.hdnItemCode.Value = ""
            Dim dt As DataTable
            If ddlItemCategory.SelectedValue = "" Or ddlItemCategory.SelectedValue = "0" Then
                dt = fillddlItemID()
            Else
                Dim rst As Result = FillddlCategoryItem(ddlItemCategory.SelectedValue)
                dt = rst.ResultSet.Tables(0)
            End If
            Session("ItemsByCategory") = dt

        Catch ex As Exception
            Me.lblerror.Text = ex.ToString
        End Try
    End Sub

    'Function IsItemValid(ByVal ItemName As String, Optional ByRef ItemID As String = "") As Boolean
    '    Dim dt As DataTable
    '    dt = HttpContext.Current.Session("ItemsByCategory")
    '    'If dt Is Nothing Then
    '    '    'If Me.ddlCategoryAdd.SelectedValue = "" Then
    '    '    '    dt = fillddlItemID()
    '    '    'Else

    '    '    Dim rst As Result = FillddlCategoryItem(Me.ddlCategoryAdd.SelectedValue)
    '    '    dt = rst.ResultSet.Tables(0)
    '    'End If
    '    Session("ItemsByCategory") = dt
    '    'End If
    '    Dim foundRows As DataRow() = _
    '     dt.Select("Name='" & ItemName & "'", "", DataViewRowState.OriginalRows)
    '    Dim dr As DataRow
    '    If foundRows.Length <= 0 Then
    '        Return False
    '    Else
    '        dr = foundRows(0)
    '        ItemID = dr.Item("Item_ID")
    '        Return True
    '    End If
    'End Function

    'Public Sub txtitem_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    '    'Dim price As Double = 0
    '    'Dim Item As String = Me.txtitem.Text.Trim
    '    'Dim ItemID As String = ""
    '    'If Item <> "" Then
    '    '    If IsItemValid(Item, ItemID) Then
    '    '        hdnItemCode.Value = ItemID
    '    '        Me.lblerror.Text = ""
    '    '        Me.btnSubmit.Enabled = True
    '    '    Else
    '    '        Me.lblerror.Text = "The item does not exist in the inventory!"
    '    '        Me.btnSubmit.Enabled = False
    '    '        Exit Sub
    '    '    End If
    '    'End If


    'End Sub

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

    Sub LoadFinancialYearBalanceStatus()
        Dim dt As DataTable
        dt = _objData.SelectFinancialYearBalanceStatusRecord
        ddlFinancialYear.DataSource = dt
        ddlFinancialYear.DataTextField = "Title"
        ddlFinancialYear.DataValueField = "Start_Date"
        ddlFinancialYear.DataBind()
        ddlFinancialYear.SelectedIndex = ddlFinancialYear.Items.Count - 1
        ddlFinancialYear.Enabled = False
    End Sub
  
    Protected Sub btnSubmit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSubmit.Click
        Dim _itemID As String = ""
        If Me.txtItem.Text <> "" Then
            _itemID = (Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim & "'")
        End If
        If Not String.IsNullOrEmpty(Me.txtItem.Text) Then

            Me.gvAveragePrice.DataSource = _objData.GetAveragePriceSummary(CDate(Me.ddlFinancialYear.SelectedValue).ToString("MM/dd/yyyy"), _itemID)
            Me.gvAveragePrice.DataBind()

        End If

    End Sub

    Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibtnExport.Click
        GridViewExportUtil.Export("ItemPriceFinancialSummary.xls", Me.gvAveragePrice)
    End Sub

End Class
