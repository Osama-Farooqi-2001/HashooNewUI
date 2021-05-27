Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Inventory.InventoryBOL
Imports Comstar.Security.SecurityBOL

Partial Class WebInventory_SetupAssignServiceItem
    Inherits System.Web.UI.Page

#Region " Declaration "
    Dim _objData As Assign_Service_Item_Setup
    Dim FormID As Integer = 169
#End Region

#Region " Procedure "

    Private Sub LoadData()
        Try
            GridView1.DataSource = _objData.SelectAllRecord(ddlServiceFind.SelectedValue)
            GridView1.Columns(1).Visible = True
            GridView1.Columns(2).Visible = True
            GridView1.DataBind()
            GridView1.Columns(1).Visible = False
            GridView1.Columns(2).Visible = False

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlService()
        Dim _dt As DataTable
        Try
            _dt = _objData.SelectServiceRecord()
            ddlService.DataSource = _dt
            ddlService.DataTextField = "Name"
            ddlService.DataValueField = "Service_ID"
            ddlService.DataBind()

            ddlServiceFind.DataSource = _dt
            ddlServiceFind.DataTextField = "Name"
            ddlServiceFind.DataValueField = "Service_ID"
            ddlServiceFind.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlItemCategory()
        Try
            ddlItemCategory.DataSource = _objData.SelectItemCategoryRecord()
            ddlItemCategory.DataTextField = "Category_Name"
            ddlItemCategory.DataValueField = "Category_ID"
            ddlItemCategory.DataBind()
            ddlItemCategory.Items.Insert(0, New ListItem("-- Select --", ""))


        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlItem()
        Try
            lstBoxItem.DataSource = _objData.SelectItemRecord(ddlItemCategory.SelectedValue)
            lstBoxItem.DataTextField = "Name"
            lstBoxItem.DataValueField = "Item_ID"
            lstBoxItem.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub ClearFields()
        Me.txtAssignID.Text = ""
        'Me.ddlService.SelectedIndex = 0
        'Me.ddlItemCategory.SelectedIndex = 0
        Me.lstBoxItem.SelectedIndex = 0
        Me.chkIsPrimary.Checked = False
        Me.lblError.Text = ""
        ' Me.chkIsActive.Checked = False
        rfvAssignID.Enabled = False
        revAssignID.Enabled = False
        rfvService.Enabled = False
        rfvItemCategory.Enabled = False
        rfvItem.Enabled = False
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
            _objData = New Assign_Service_Item_Setup
            rfvAssignID.Enabled = False
            revAssignID.Enabled = False
            rfvService.Enabled = False
            rfvItemCategory.Enabled = False
            rfvItem.Enabled = False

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

                fillddlService()
                fillddlItemCategory()
            End If
        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            If Me.txtAssignID.Text = "" Then
                rfvService.Enabled = False
                rfvItemCategory.Enabled = False
                rfvItem.Enabled = False
                Page.Validate()

                If Page.IsValid = True Then
                    _objData.ServiceID = Me.ddlService.SelectedValue
                    _objData.ItemID = Me.lstBoxItem.SelectedValue
                    _objData.IsPrimary = IIf(Me.chkIsPrimary.Checked = True, 1, 0)
                    _objData.IsActive = 1

                    _objData.CreatedByID = User.Identity.Name
                    _objData.CreatedDate = DateTime.Now
                    _RetVal = _objData.InsertRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblError.Text = _ReturnValue(1)
                    Else
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                        Alert.Show(_ReturnValue(1))
                        ClearFields()
                        LoadData()
                    End If
                End If

            ElseIf Not Me.txtAssignID.Text = "" Then
                rfvAssignID.Enabled = True
                revAssignID.Enabled = True
                rfvService.Enabled = True
                rfvItemCategory.Enabled = True
                rfvItem.Enabled = True

                Page.Validate()
                If Page.IsValid = True Then
                    _objData.AssignID = Me.txtAssignID.Text
                    _objData.ServiceID = Me.ddlService.SelectedValue
                    _objData.ItemID = Me.lstBoxItem.SelectedValue
                    _objData.IsPrimary = IIf(Me.chkIsPrimary.Checked = True, 1, 0)
                    _objData.IsActive = 1

                    _objData.ModifiedByID = User.Identity.Name
                    _objData.ModifiedDate = DateTime.Now
                    _RetVal = _objData.UpdateRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then
                        lblError.Text = _ReturnValue(1)
                    Else
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                        Alert.Show(_ReturnValue(1))
                        ClearFields()
                        LoadData()
                    End If
                End If
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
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
            Me.txtAssignID.Text = row.Cells(1).Text
            Me.ddlService.SelectedValue = row.Cells(2).Text
            Me.ddlItemCategory.SelectedValue = row.Cells(3).Text
            fillddlItem()
            Me.lstBoxItem.SelectedValue = row.Cells(4).Text
            Me.chkIsPrimary.Checked = IIf(row.Cells(6).Text = "Yes", True, False)

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Protected Sub btnFind_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFind.Click
        LoadData()
    End Sub

#End Region

End Class
