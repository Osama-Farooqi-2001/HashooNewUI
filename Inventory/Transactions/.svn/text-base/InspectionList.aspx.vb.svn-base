Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL
Imports System.Web.Services

Partial Class WebInventory_InspectionList
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Private TSBO As TransactionStatusBusinessObject
    Private Const pageSize As Integer = 20
    Dim InspectionListID As Integer = 193
    Dim InspectionFormID As Integer = 192
#End Region

#Region "Procedures"

    Private Sub fillddlStatus()
        Dim _dsTemp As New DataSet
        Try
            If Session("DSTransactionStatus") Is Nothing Then
                _dsTemp.ReadXml(Request.PhysicalApplicationPath & "Inventory\xml\TransactionStatus.xml")
                Session("DSTransactionStatus") = _dsTemp
            End If
            _dsTemp = CType(Session("DSTransactionStatus"), DataSet)
            ddlStatus.DataSource = _dsTemp.Tables(0)
            ddlStatus.DataTextField = "Name"
            ddlStatus.DataValueField = "ID"
            ddlStatus.DataBind()
            Me.ddlStatus.Items.Insert(0, New ListItem("< All >", 0))
            Me.ddlStatus.SelectedValue = 2

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    'Private Sub fillddlItemStatus()
    '    Dim _ds As New DataSet
    '    Try
    '        If Session("InspectionStatus") Is Nothing Then
    '            _ds.ReadXml(Request.PhysicalApplicationPath & "Inventory\xml\InspectionStatus.xml")
    '            Session("InspectionStatus") = _ds
    '        End If
    '        _ds = CType(Session("InspectionStatus"), DataSet)
    '        ddlItemStatus.DataSource = _ds.Tables(0)
    '        ddlItemStatus.DataMember = _ds.Tables(0).TableName
    '        ddlItemStatus.DataTextField = "Name"
    '        ddlItemStatus.DataValueField = "ID"
    '        ddlItemStatus.DataBind()
    '        Me.ddlStatus.Items.Insert(0, New ListItem("< All >", 0))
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
        Try
            If Not Page.IsPostBack Then
                Me.gvInspection.DataSourceID = ""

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
                If Not blnLogin Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If
                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), InspectionListID, "CanView") = False Then
                    Response.Write("<Script Language=JavaScript>alert('You aren't allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../Default.aspx'</Script>")
                    Exit Sub
                End If

                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), InspectionFormID, "CanPrepare") Then
                    Me.btnCreate.Enabled = True
                Else
                    Me.btnCreate.Enabled = False
                End If

                fillddlStatus()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Protected Sub btnCreate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCreate.Click
        Response.Redirect("InspectionReport.aspx", True)
    End Sub

    Private Sub btnView_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnView.Click
        Try
            'gvInspection.PageIndex = 0
            If Me.txtItem.Text.Length > 0 Then
                hdnitemCode.Value = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("- ") + 1).Trim
            End If

            Me.gvInspection.DataSourceID = "ODSInspection"

            Me.gvInspection.DataBind()
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Protected Sub ODSInspection_Selecting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.ObjectDataSourceSelectingEventArgs) Handles ODSInspection.Selecting
        If Not String.IsNullOrEmpty(Me.txtFromDate.Text) Then
            Dim FromDate As Date = DateTime.ParseExact(Me.txtFromDate.Text.Trim, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
            e.InputParameters("FromDate") = FromDate
        Else
            e.InputParameters("FromDate") = Nothing
        End If
        If Not String.IsNullOrEmpty(Me.txtToDate.Text) Then
            Dim ToDate As Date = DateTime.ParseExact(Me.txtToDate.Text.Trim, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
            e.InputParameters("ToDate") = ToDate
        Else
            e.InputParameters("ToDate") = Nothing
        End If
        e.InputParameters("UserName") = User.Identity.Name
    End Sub

    Protected Sub gvInspection_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvInspection.RowDataBound
        If e.Row.RowType = DataControlRowType.DataRow Then
            If e.Row.Cells(4).Text = "0" Then
                e.Row.Cells(4).Text = ""
            End If
            If e.Row.Cells(5).Text = "0" Then
                e.Row.Cells(5).Text = ""
            End If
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
        dt = HttpContext.Current.Session("ItemsByCategory")

        If dt Is Nothing Then
            Dim _obj As New Inspection_Detail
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

#End Region
End Class
