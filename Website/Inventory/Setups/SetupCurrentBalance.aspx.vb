Imports System.Data
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports Security.SecurityBOL
'it will run when IMS is being implemented first time
'then run SetupFinancialYearProcess.aspx

Partial Class WebInventory_SetupCurrentBalance
    Inherits System.Web.UI.Page

#Region " Declaration "
    Dim _objData As Current_Balance_Setup
    Dim _objDataDetail As Current_Balance_Detail_Setup
    Dim objCategoryDetail As Category_Detail
    Dim FormID As Integer = 174
#End Region

#Region " Procedure "

    Private Sub LoadData()
        Try
            GridView1.DataSource = _objData.SelectAllRecord(ddlItemFind.SelectedValue)
            GridView1.Columns(5).Visible = True
            GridView1.Columns(7).Visible = True
            GridView1.DataBind()
            GridView1.Columns(5).Visible = False
            GridView1.Columns(7).Visible = False

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub


    Private Sub fillddlCategoryID()
        Dim rst As Result = objCategoryDetail.GetCategoryData(0)
        If rst.IsSuccessful = True Then
            Me.ddlItemCategory.Items.Clear()
            Dim index As Integer = 0
            For Each dr As DataRow In rst.ResultSet.Tables(1).Rows
                Dim name As String = dr.Item("CategoryData").ToString.Split("|")(1)
                If dr.Item("CategoryData").ToString.Split("|")(2).Trim <> String.Empty Then
                    name = String.Concat(name, " [", dr.Item("Category_Code"), "]")
                    Me.ddlItemCategory.Items.Add(New ListItem(name, dr.Item("Category_ID")))
                    Me.ddlCategoryFind.Items.Add(New ListItem(name, dr.Item("Category_ID")))
                    'Me.ddlCategoryID.Items(index).Attributes.Add("Style", "background-color:#DCECF9;Border-bottom:solid 1px #000;")
                Else
                    Me.ddlItemCategory.Items.Add(New ListItem(name, dr.Item("Category_ID")))
                    Me.ddlCategoryFind.Items.Add(New ListItem(name, dr.Item("Category_ID")))
                End If
                index += 1
            Next

            Me.ddlItemCategory.Items.Insert(0, New ListItem(" --Select-- ", ""))
            Me.ddlCategoryFind.Items.Insert(0, New ListItem("-- All --", ""))
        Else
            lblerror.Text = rst.Message
        End If
    End Sub
    Private Sub fillDDL()
        Try
            Dim _myDS As DataSet
            _myDS = _objData.GetStartupData()

            fillddlNature(_myDS.Tables(0))
            fillddlWarehouse(_myDS.Tables(1))
            'fillddlItemCategory(_myDS.Tables(2))
            fillddlCategoryID()
            fillddlStatus()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlStatus()
        Dim _ds As New DataSet
        Try
            _ds.ReadXml(Request.PhysicalApplicationPath & "inventory\xml\ItemStatus.xml")

            Me.ddlStatus.DataSource = _ds
            Me.ddlStatus.DataTextField = "Name"
            Me.ddlStatus.DataValueField = "ID"
            Me.ddlStatus.DataBind()


        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    'Private Sub fillddlItemCategory(ByVal _dt As DataTable)
    '    'Dim _dt As DataTable
    '    Try
    '        '   _dt = _objData.SelectItemCategoryRecord()

    '        Me.ddlItemCategory.DataSource = _dt
    '        Me.ddlItemCategory.DataTextField = "Category_Name"
    '        Me.ddlItemCategory.DataValueField = "Category_ID"
    '        Me.ddlItemCategory.DataBind()
    '        Me.ddlItemCategory.Items.Insert(0, New ListItem("-- Select --", ""))

    '        Me.ddlCategoryFind.DataSource = _dt
    '        Me.ddlCategoryFind.DataTextField = "Category_Name"
    '        Me.ddlCategoryFind.DataValueField = "Category_ID"
    '        Me.ddlCategoryFind.DataBind()
    '        Me.ddlCategoryFind.Items.Insert(0, New ListItem("-- Select --", ""))

    '    Catch ex As Exception
    '        lblerror.Text = ex.ToString
    '    End Try
    'End Sub

    Private Sub fillddlItem()
        Dim _dt As DataTable
        Try
            _dt = _objData.SelectItemRecord(ddlItemCategory.SelectedValue)

            Me.ddlItem.DataSource = _dt
            Me.ddlItem.DataTextField = "Name"
            Me.ddlItem.DataValueField = "Item_ID"
            Me.ddlItem.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlItemFind()
        Dim _dt As DataTable
        Try
            _dt = _objData.SelectItemRecord(ddlCategoryFind.SelectedValue)

            Me.ddlItemFind.DataSource = _dt
            Me.ddlItemFind.DataTextField = "Name"
            Me.ddlItemFind.DataValueField = "Item_ID"
            Me.ddlItemFind.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlWarehouse(ByVal _dt As DataTable)
        Try
            Me.ddlWarehouse.DataSource = _dt '_objData.SelectWarehouseRecord()
            Me.ddlWarehouse.DataTextField = "Warehouse_Name"
            Me.ddlWarehouse.DataValueField = "Warehouse_ID"
            Me.ddlWarehouse.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlNature(ByVal _dt As DataTable)
        Try
            Me.ddlNature.DataSource = _dt '_objData.SelectNatureRecord()
            Me.ddlNature.DataTextField = "Nature"
            Me.ddlNature.DataValueField = "Nature_ID"
            Me.ddlNature.DataBind()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Protected Function GetMDYDate(ByVal dt As String) As DateTime
        Dim sp() As String = dt.Split("/")
        Return DateTime.Parse(sp(1) + "/" + sp(0) + "/" + sp(2))
    End Function

    Private Sub fillDataGrid()
        Dim _myTable As DataTable
        Try
            _myTable = _objDataDetail.SelectAllRecord(IIf(Me.txtCurrentBalanceID.Text.Trim = "", 0, Me.txtCurrentBalanceID.Text.Trim))

            ''to generate Serial No to view in grid 
            '_myTable.Columns.Add("SNo")

            'For a As Integer = 0 To _myTable.Rows.Count - 1
            '    _myTable.Rows(a)("SNo") = a + 1
            'Next

            Me.DataGrid1.DataSource = _myTable
            Me.DataGrid1.DataBind()
            Me.DataGrid1.ShowFooter = True
            Me.btnAddSerialNo.Visible = False

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Private Sub ClearFields()
        Me.txtCurrentBalanceID.Text = ""
        Me.txtBalanceQuantity.Text = "0"
        Me.lblerror.Text = ""
        Me.ddlItem.Items.Clear()
        Me.GridView1.DataSource = Nothing
        Me.GridView1.DataBind()


        Me.txtBalanceDate.Text = ""

        Me.ddlItemCategory.Enabled = True

        rfvCurrentBalanceID.Enabled = False
        revCurrentBalanceID.Enabled = False
        rfvBalanceQuantity.Enabled = False
        ' revBalanceQuantity.Enabled = False
        rfvItemCategory.Enabled = False
        rfvItem.Enabled = False
        rfvWarehouse.Enabled = False
        rfvStatus.Enabled = False
        rfvNature.Enabled = False
        Me.btnAddSerialNo.Visible = False
        Me.DataGrid1.DataSource = Nothing
        Me.DataGrid1.DataBind()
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
            _objData = New Current_Balance_Setup
            _objDataDetail = New Current_Balance_Detail_Setup
            objCategoryDetail = New Category_Detail
            rfvCurrentBalanceID.Enabled = False
            revCurrentBalanceID.Enabled = False
            rfvBalanceQuantity.Enabled = False
            'revBalanceQuantity.Enabled = False
            rfvItemCategory.Enabled = False
            rfvItem.Enabled = False
            rfvWarehouse.Enabled = False
            rfvStatus.Enabled = False
            rfvNature.Enabled = False

            If Not Page.IsPostBack Then
                Session("UserName") = User.Identity.Name
                Dim blnLogin As Boolean = False
                If Session("InventoryUserRights") Is Nothing Then
                    'FROM MASTER SETUP
                    Dim userBO As New LoginBusinessObject()
                    Dim rst As Result = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Common.Modules.Security)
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
                If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), FormID, "CanPrepare") = False Then
                    Me.btnSave.Enabled = False
                    If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), FormID, "CanView") = False Then
                        Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                        Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                        Exit Sub
                    End If
                Else
                    Me.btnSave.Enabled = True
                End If

                fillDDL()
                'fillddlStatus()
                'fillddlNature()
                'fillddlWarehouse()
                'fillddlItemCategory()
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            If Me.txtCurrentBalanceID.Text = "" Then
                InsertRecord()

            ElseIf Not Me.txtCurrentBalanceID.Text = "" Then
                rfvCurrentBalanceID.Enabled = True
                revCurrentBalanceID.Enabled = True
                rfvBalanceQuantity.Enabled = True
                ' revBalanceQuantity.Enabled = True
                'rfvItemCategory.Enabled = True
                rfvItem.Enabled = True
                rfvWarehouse.Enabled = True
                rfvStatus.Enabled = True
                rfvNature.Enabled = True
                rfvBalanceDate.Enabled = True

                Page.Validate()

                If Page.IsValid = True Then
                    _objData.CurrentBalanceID = Me.txtCurrentBalanceID.Text
                    _objData.BalanceQuantity = Me.txtBalanceQuantity.Text
                    _objData.ItemID = Me.ddlItem.SelectedValue
                    _objData.WarehouseID = Me.ddlWarehouse.SelectedValue
                    _objData.NatureID = Me.ddlNature.SelectedValue
                    _objData.StatusID = Me.ddlStatus.SelectedValue
                    _objData.BalanceDate = GetMDYDate(Me.txtBalanceDate.Text.Trim)
                    _objData.ModifiedByID = User.Identity.Name
                    _objData.ModifiedDate = DateTime.Now
                    _objData.UnitPrice = txtUnitPrice.Text

                    _RetVal = _objData.UpdateRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                    Else
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                        ClearFields()
                        LoadData()
                    End If
                End If
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try

    End Sub

    Protected Sub InsertRecord()
        Dim _ReturnValue(), _RetVal As String
        Try
            If Me.txtCurrentBalanceID.Text = "" Then
                rfvBalanceQuantity.Enabled = True
                'revBalanceQuantity.Enabled = True
                rfvItemCategory.Enabled = True
                rfvItem.Enabled = True
                rfvWarehouse.Enabled = True
                rfvStatus.Enabled = True
                rfvNature.Enabled = True
                rfvBalanceDate.Enabled = True

                Page.Validate()

                If Page.IsValid = True Then
                    _objData.BalanceQuantity = Me.txtBalanceQuantity.Text
                    _objData.ItemID = Me.ddlItem.SelectedValue
                    _objData.WarehouseID = Me.ddlWarehouse.SelectedValue
                    _objData.NatureID = Me.ddlNature.SelectedValue
                    _objData.StatusID = Me.ddlStatus.SelectedValue
                    _objData.BalanceDate = GetMDYDate(Me.txtBalanceDate.Text.Trim)
                    _objData.UnitPrice = txtUnitPrice.Text

                    _objData.CreatedByID = User.Identity.Name
                    _objData.CreatedDate = DateTime.Now
                    _RetVal = _objData.InsertRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblerror.Text = _ReturnValue(1)
                    Else
                        ScriptManager.RegisterStartupScript(Me.Page, Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                        '  Me.btnAddSerialNo.Visible = True
                        ClearFields()
                    End If
                End If
            End If

        Catch ex As Exception
            lblerror.Text = ex.ToString
        Finally

        End Try

    End Sub

    Protected Sub ddlItemCategory_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlItemCategory.SelectedIndexChanged
        fillddlItem()
    End Sub

    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.Click
        ClearFields()
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles GridView1.SelectedIndexChanged
        Try
            Dim row As GridViewRow = GridView1.SelectedRow
            Me.txtCurrentBalanceID.Text = row.Cells(1).Text
            Me.ddlItemCategory.Enabled = False
            Me.ddlItem.Items.Clear()
            Me.ddlItem.Items.Insert(0, New ListItem(row.Cells(3).Text, row.Cells(2).Text))

            Me.txtBalanceQuantity.Text = row.Cells(4).Text
            Me.txtBalanceDate.Text = row.Cells(5).Text
            Me.ddlWarehouse.SelectedValue = row.Cells(6).Text
            Me.ddlNature.SelectedValue = row.Cells(8).Text
            'Me.ddlStatus.SelectedValue = row.Cells(10).Text
            Me.ddlStatus.SelectedValue = ddlStatus.Items.FindByText(row.Cells(10).Text).Value
            fillDataGrid()

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try

    End Sub

    Protected Sub btnFind_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        LoadData()
    End Sub

    Protected Sub ddlCategoryFind_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlCategoryFind.SelectedIndexChanged
        fillddlItemFind()
    End Sub

    Protected Sub btnAddSerialNo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddSerialNo.Click
        fillDataGrid()
    End Sub

    Protected Sub DataGrid1_ItemCommand(ByVal source As Object, ByVal e As System.Web.UI.WebControls.DataGridCommandEventArgs) Handles DataGrid1.ItemCommand
        Dim _RetVal, _ReturnValue() As String
        Dim txtSerialNo As TextBox

        Try
            Select Case e.CommandName
                Case "Insert"
                    txtSerialNo = e.Item.FindControl("Add_SerialNo")

                    Page.Validate()
                    If Page.IsValid = True Then

                        _objDataDetail.CurrentBalanceID = Me.txtCurrentBalanceID.Text.Trim
                        _objDataDetail.ItemID = Me.ddlItem.SelectedValue
                        _objDataDetail.Quantity = 1
                        _objDataDetail.SerialNo = txtSerialNo.Text.Trim

                        _RetVal = _objDataDetail.InsertRecord()

                        _ReturnValue = _RetVal.Split(";")
                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                            Exit Sub
                        Else
                            'Rebind the DataGrid
                            Me.DataGrid1.EditItemIndex = -1
                            fillDataGrid() 'BindData()
                        End If
                    End If

                Case "Update"
                    txtSerialNo = e.Item.FindControl("Edit_SerialNo")

                    Page.Validate()
                    If Page.IsValid = True Then
                        _objDataDetail.CurrentBalanceDetail1ID = ViewState("CurrentBalanceDetailID")
                        _objDataDetail.CurrentBalanceID = Me.txtCurrentBalanceID.Text.Trim
                        _objDataDetail.ItemID = Me.ddlItem.SelectedValue
                        _objDataDetail.Quantity = 1
                        _objDataDetail.SerialNo = txtSerialNo.Text.Trim

                        _RetVal = _objDataDetail.UpdateRecord()
                        _ReturnValue = _RetVal.Split(";")

                        If _ReturnValue(0) = "0" Then
                            lblerror.Text = _ReturnValue(1)
                        Else
                            'Rebind the DataGrid
                            Me.DataGrid1.ShowFooter = True
                            Me.DataGrid1.EditItemIndex = -1
                            fillDataGrid() 'BindData()
                        End If
                    End If

                Case "Cancel"
                    Me.DataGrid1.ShowFooter = True
                    Me.DataGrid1.EditItemIndex = -1
                    fillDataGrid()

                Case "Edit"
                    ViewState("CurrentBalanceDetailID") = CType(Me.DataGrid1.DataKeys(e.Item.ItemIndex), Integer)
                    Me.DataGrid1.ShowFooter = False
                    Me.DataGrid1.EditItemIndex = e.Item.ItemIndex
                    fillDataGrid()

                Case "Delete"
                    'ViewState("CARDetailID") = CType(dgCARDetail.DataKeys(e.Item.ItemIndex), Integer)

                    '_objDataDetail.CARDetail1ID = ViewState("CARDetailID")
                    '_RetVal = _objDataDetail.DeleteRecord()
                    '_ReturnValue = _RetVal.Split(";")

                    'If _ReturnValue(0) = "0" Then
                    '    lblerror.Text = _ReturnValue(1)
                    'Else
                    '    ' Response.Write("<Script Language=JavaScript>alert('The record has been deleted permanently.')</Script>")
                    '    ClientScript.RegisterStartupScript(Me.GetType, "alert3", "alert('The record has been deleted permanently!')", True)
                    'End If

                    'dgCARDetail.ShowFooter = True
                    'dgCARDetail.EditItemIndex = -1
                    'filldgCARDetail()

            End Select

        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try

    End Sub

#End Region

End Class
