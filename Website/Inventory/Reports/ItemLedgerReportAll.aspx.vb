Imports System.Data
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports System.Web.Services

Partial Class ItemLedgerReportAll
    Inherits System.Web.UI.Page

#Region " Declaration "
    Private _cls As clsSetup
    Private _objDataDetail As Issue_Detail
    Private Const pageSize As Integer = 20
    Private FormID As Integer = 176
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
            Me.ddlStatus.Items.Insert(0, New ListItem("-- Select --", ""))
            Me.ddlStatus.SelectedValue = "O"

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
            _myTable = _cls.QueryTable("select Item_Nature_ID as Nature_id,Item_Nature as Nature from setup_Item_Nature_master order by 2")

            ddlNature.DataSource = _myTable
            ddlNature.DataMember = _myTable.TableName
            ddlNature.DataTextField = "Nature"
            ddlNature.DataValueField = "Nature_id"
            ddlNature.DataBind()
            Me.ddlNature.Items.Insert(0, New ListItem("-- Select --", ""))
            Me.ddlNature.SelectedValue = 1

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
            Me.ddlWarehouse.Items.Insert(0, New ListItem("-- Select --", ""))
            Me.ddlWarehouse.SelectedValue = 1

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
        _cls = New clsSetup
        _objDataDetail = New Issue_Detail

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
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub btnView_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnView.Click
        Dim item, itemtext, itemto, itemtotext As String
        If Me.txtItem.Text.Length > 0 Then
            item = Me.txtItem.Text.Substring(Me.txtItem.Text.IndexOf("-- ") + 2).Trim
            itemtext = Me.txtItem.Text.Substring(0, Me.txtItem.Text.IndexOf("--- ")).Trim
        Else
            item = String.Empty
            itemtext = String.Empty
        End If
        If Me.txtItemTo.Text.Length > 0 Then
            itemto = Me.txtItemTo.Text.Substring(Me.txtItemTo.Text.IndexOf("-- ") + 2).Trim
            itemtotext = Me.txtItemTo.Text.Substring(0, Me.txtItemTo.Text.IndexOf("--- ")).Trim
        Else
            itemto = String.Empty
            itemtotext = String.Empty
        End If

        Dim querystring As String
        querystring = String.Format("?status={0}&statustext={1}&nature={2}&naturetext={3}&warehouse={4}&warehousetext={5}&fromdate={6}&todate={7}&itemfrom={8}&itemfromtext={9}&itemto={10}&itemtotext={11}",
                                    ddlStatus.SelectedValue,
                                    ddlStatus.SelectedItem.Text,
                                    ddlNature.SelectedValue,
                                    ddlNature.SelectedItem.Text,
                                    ddlWarehouse.SelectedValue,
                                    ddlWarehouse.SelectedItem.Text,
                                    txtFromDate.Text,
                                    txtToDate.Text,
                                    item,
                                    itemtext,
                                    itemto,
                                    itemtotext
                                    )
        ScriptManager.RegisterClientScriptBlock(Me.Page, Me.GetType, New Guid().ToString, "window.open('ItemLedgerReportAllPrint.aspx" & querystring & "', null,'left=0,top=0,status=no,height=700,width=810,menubar=no,scrollbars=yes,toolbar=no')", True)
    End Sub

    Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibtnExport.Click
        'GridViewExportUtil.Export("ItemCurrentBalanceStatusReportAll.xls", Me.GridView1)
    End Sub

#End Region

End Class
