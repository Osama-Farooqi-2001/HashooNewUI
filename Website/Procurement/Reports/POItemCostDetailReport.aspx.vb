Imports Modules.Common
Imports Security.SecurityBOL
Imports Procurement.ProcurementBOL
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Services

Partial Class POItemCostDetailReport
    Inherits System.Web.UI.Page

#Region "Declaration"

    Dim POItemCostDetailReportID As Integer = 101
    Private POBO As PurchaseOrderBusinessObject
    Private MPRBO As MaterialProcurementRequestBusinessObject
    Private Const pageSize As Integer = 20
    Dim Item_Id As String

#End Region

#Region "Procedure"

    Public Sub LoadData()
        Dim rst As Result = POBO.GetPOCostHistoryReportStartUpData()

        If rst.IsSuccessful Then

            Item_Id = Request.QueryString("Item_ID").ToString

            HttpContext.Current.Session("Supplier") = rst.ResultSet.Tables(0)
            HttpContext.Current.Session("TransactionId") = rst.ResultSet.Tables(1)
            txtItem.Text = Item_Id.ToString
            Me.lblerror.Text = ""
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
            Return
        End If
    End Sub

    Public Sub fillGVList(ByVal Item_ID As String)

        Dim _itemID As String = ""

        If Me.txtItem.Text <> "" Then

            _itemID = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("| ") + 1).Trim

        End If

        If Me.txtItem.Text <> "" Or txtPOTransactionID.Text <> "" Or Me.txtSupplier.Text.Trim <> "" Then

            Me.gvList.DataSource = Nothing
            Me.gvList.DataBind()

            Dim rst As Result = POBO.GetPOItemCostDetailReport(_itemID, Me.txtPOTransactionID.Text.Trim, Me.txtSupplier.Text.Trim)

            If rst.IsSuccessful Then

                If ddlReportType.SelectedValue = 1 Then ''And rst.ResultSet.Tables(0).Rows.Count > 0 Then

                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then

                        Me.gvList.Visible = True
                        Me.gvList.DataSource = rst.ResultSet.Tables(0)
                        Me.gvList.DataBind()

                    End If

                End If

                Me.lblerror.Visible = False
                Me.lblerror.Text = ""
            Else
                Me.lblerror.Visible = True
                Me.lblerror.Text = rst.Message
            End If
        Else
            gvList.DataSource = Nothing
            gvList.DataBind()

        End If

    End Sub

    <System.Web.Script.Services.ScriptMethod(), _
       System.Web.Services.WebMethod()> _
    Public Shared Function GetSupplierList(ByVal prefixText As String, ByVal count As Integer) As String()

        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As List(Of String) = New List(Of String)

        dt = CType(HttpContext.Current.Session("Supplier"), DataTable)

        If (Not (dt) Is Nothing) Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = ("Supplier_Name LIKE '%" + (prefixText + "%' "))
            dv.Sort = "Supplier_Name ASC"
            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv
                If (indx <= count) Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Supplier_ID").ToString + " | " + dvr("Supplier_Name").ToString, dvr("Supplier_Name").ToString))
                    indx = (indx + 1)
                End If

            Next
        End If

        Return suggestions.ToArray

    End Function

    <System.Web.Script.Services.ScriptMethod(), _
       System.Web.Services.WebMethod()> _
    Public Shared Function GetPOList(ByVal prefixText As String, ByVal count As Integer) As String()

        Dim dt As DataTable = Nothing
        Dim dv As DataView = Nothing
        Dim suggestions As List(Of String) = New List(Of String)

        dt = CType(HttpContext.Current.Session("TransactionId"), DataTable)

        If (Not (dt) Is Nothing) Then
            dv = dt.Copy.DefaultView
            dv.RowFilter = ("Transaction_ID LIKE '%" + (prefixText + "%' "))
            dv.Sort = "Transaction_ID ASC"
            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim indx As Integer = 0
            For Each dvr As DataRowView In dv
                If (indx <= count) Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("Transaction_ID").ToString, dvr("Transaction_ID").ToString))
                    indx = (indx + 1)
                End If

            Next
        End If

        Return suggestions.ToArray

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
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr.Item("Name") + " | " + dvr.Item("Item_ID"), dvr.Item("Item_ID")))
                    indx += 1
                End If

            Next
        End If
        Return suggestions.ToArray()
    End Function

    Function fillddlItemIDs() As DataTable
        ' calling in datagrid
        If Session("Items") Is Nothing Or Session("ItemsByCategory") Is Nothing Then
            Dim _myTable As DataTable
            _myTable = CType(MPRBO.GetItemMasterData("ALL"), DataSet).Tables(0)
            Session("Items") = _myTable
            Session("ItemsByCategory") = _myTable
        End If
        Return Session("Items")
    End Function
#End Region

#Region "Events"

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        POBO = New PurchaseOrderBusinessObject
        MPRBO = New MaterialProcurementRequestBusinessObject

        fillddlItemIDs()
        Master.FindControl("MenuPlaceHolder").Visible = True
        If Not Page.IsPostBack Then

            Session("UserName") = User.Identity.Name
            If Session("UserRights") Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRightsNew(User.Identity.Name)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("UserRights") = rst.ResultSet.Tables(0)
                        Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                    Else
                        Alert.Show("You aren't allowed to access the page!")
                        Response.Redirect("../default.aspx", True)
                    End If
                End If
            End If

            If UtilityMethods.IsRightAllowed(Session("UserRights"), POItemCostDetailReportID, "CanView") = False Then
                Response.Redirect("../default.aspx", True)
            End If

            ''ViewState("startRowIndex") = 0
            ''ViewState("currentPageNumber") = 0

            Me.LoadData()
            Me.fillGVList(Item_Id)
        End If

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        'ViewState("startRowIndex") = 0
        'ViewState("currentPageNumber") = 0

        Me.fillGVList(Item_Id)
    End Sub

    ''Protected Sub ChangePage(ByVal sender As Object, ByVal e As CommandEventArgs)

    ''    Select Case e.CommandName

    ''        Case "First"
    ''            ViewState("currentPageNumber") = 1
    ''            ViewState("startRowIndex") = 0

    ''        Case "Previous"
    ''            ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) - 1
    ''            ViewState("startRowIndex") = CType(ViewState("startRowIndex"), Integer) - pageSize

    ''        Case "Next"
    ''            ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) + 1
    ''            ViewState("startRowIndex") = CType(ViewState("startRowIndex"), Integer) + pageSize

    ''        Case "Last"
    ''            ViewState("startRowIndex") = pageSize * (lbltotalPages.Text - 1)
    ''            ViewState("currentPageNumber") = lbltotalPages.Text
    ''    End Select

    ''    Me.fillGVList()

    ''End Sub

    ''Private Function CalculateTotalPages(ByVal totalrows As Double) As Integer
    ''    Return (Math.Ceiling(totalrows / pageSize))
    ''End Function

    ''Private Sub setPages()
    ''    lbltotalPages.Text = ""
    ''    lblCurrentPage.Text = ""
    ''    Try
    ''        lbltotalPages.Text = CalculateTotalPages(ViewState("TotalRows")).ToString()
    ''        lblCurrentPage.Text = IIf(ViewState("currentPageNumber") Is Nothing, "0", ViewState("currentPageNumber").ToString())

    ''        If lblCurrentPage.Text = 0 Or lbltotalPages.Text = 0 Then
    ''            Me.btnPrevious.Enabled = False
    ''            Me.btnFirst.Enabled = False
    ''            Me.btnNext.Enabled = False
    ''            Me.btnLast.Enabled = False
    ''        Else
    ''            If ViewState("currentPageNumber") = 1 Then
    ''                Me.btnPrevious.Enabled = False
    ''                Me.btnFirst.Enabled = False

    ''                If Integer.Parse(lbltotalPages.Text) > 0 Then
    ''                    Me.btnNext.Enabled = True
    ''                    Me.btnLast.Enabled = True
    ''                Else
    ''                    Me.btnNext.Enabled = False
    ''                    Me.btnLast.Enabled = False
    ''                End If
    ''            Else
    ''                btnPrevious.Enabled = True
    ''                btnFirst.Enabled = True

    ''            End If

    ''            If ViewState("currentPageNumber") = Integer.Parse(lbltotalPages.Text) Then
    ''                btnNext.Enabled = False
    ''                btnLast.Enabled = False
    ''            Else
    ''                btnNext.Enabled = True
    ''                btnLast.Enabled = True
    ''            End If
    ''        End If
    ''    Catch ex As Exception
    ''        lblerror.Text = ex.ToString
    ''    End Try
    ''End Sub

    Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibtnExport.Click
        GridViewExportUtil.Export("POPriceHistoryReport.xls", Me.gvList)
    End Sub

    'Protected Sub ddlItemCategory_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs)
    '    If Me.ddlItemCategory.SelectedValue <> "" Then

    '        Dim rst As Result = POBO.GetItemData(ddlItemCategory.SelectedValue)

    '        If rst.IsSuccessful Then
    '            Me.ddlItem.DataSource = rst.ResultSet.Tables(0)
    '            Me.ddlItem.DataTextField = "Name"
    '            Me.ddlItem.DataValueField = "Item_ID"
    '            Me.ddlItem.DataBind()
    '            Me.ddlItem.Items.Insert(0, New ListItem("-- Select --", ""))
    '        End If
    '    Else
    '        Me.ddlItem.Items.Clear()
    '        Me.ddlItem.Items.Insert(0, New ListItem("-- Select --", ""))
    '    End If

    'End Sub

#End Region

End Class
