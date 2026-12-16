Imports System.Data
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
Imports System.Web.Services
Imports InventoryData.BLL

Partial Class ItemLedgerReport
    Inherits System.Web.UI.Page

#Region "Declaration"
    Private _cls As clsSetup
    Private _objDataDetail As Issue_Detail
    Private CBO As PurchaseRequestReportBAL
    Private Const pageSize As Integer = 20
    Private FormID As Integer = 247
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
            _myTable = _cls.QueryTable("select Item_Nature_id ,Item_Nature from SETUP_ITEM_NATURE_MASTER order by 2")

            ddlNature.DataSource = _myTable
            ddlNature.DataMember = _myTable.TableName
            ddlNature.DataTextField = "Item_Nature"
            ddlNature.DataValueField = "Item_Nature_id"
            ddlNature.DataBind()
            Me.ddlNature.Items.Insert(0, New ListItem("-- Select --", "1"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlProperty()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select Branch_ID ,Branch_Name from SETUP_BRANCH_MASTER WHERE 1=1 AND IsActive = 1 order by 2")

            ddlProperty.DataSource = _myTable
            ddlProperty.DataMember = _myTable.TableName
            ddlProperty.DataTextField = "Branch_Name"
            ddlProperty.DataValueField = "Branch_ID"
            ddlProperty.DataBind()
            Me.ddlProperty.Items.Insert(0, New ListItem("-- Select --", "-1"))

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlWarehouse()
        Dim _myTable As DataTable
        Try
            _myTable = _cls.QueryTable("select Warehouse_ID id,Warehouse_Name name from setup_warehouse_master WHERE 1 = 1 AND IsActive = 1 AND Branch_Id = (SELECT Branch_Id FROM SETUP_EMPLOYEE_PERSONAL_MASTER WHERE User_ID = '" + User.Identity.Name + "') order by 2")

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
                fillddlProperty()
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
        querystring = String.Format("?status={0}&statustext={1}&nature={2}&naturetext={3}&warehouse={4}&warehousetext={5}&fromdate={6}&todate={7}&itemfrom={8}&itemfromtext={9}&itemto={10}&itemtotext={11}&PropertyID={12}",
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
                                    itemtotext,
                                    ddlProperty.SelectedValue
                                    )
        ScriptManager.RegisterClientScriptBlock(Me.Page, Me.GetType, New Guid().ToString, "window.open('ItemLedgerReportPrint.aspx" & querystring & "', null,'left=0,top=0,status=no,height=700,width=810,menubar=no,scrollbars=yes,toolbar=no')", True)
    End Sub

    Protected Sub ibtnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles ibtnExport.Click
        'GridViewExportUtil.Export("ItemCurrentBalanceStatusReportAll.xls", Me.GridView1)
    End Sub

    Protected Sub ddlProperty_SelectedIndexChanged(sender As Object, e As EventArgs)

        Dim rstWarehouse As Result = CBO.GetWarehouseByPropertyID(Convert.ToInt32(ddlProperty.SelectedValue))
        ddlWarehouse.DataSource = rstWarehouse.ResultSet.Tables(0)
        ddlWarehouse.DataTextField = "Warehouse_Name"
        ddlWarehouse.DataValueField = "Warehouse_ID"
        ddlWarehouse.DataBind()
        ddlWarehouse.Items.Insert(0, New ListItem(" All ", "-1"))

    End Sub

#End Region

End Class

