Imports Modules.Common
Imports Security.SecurityBOL
Imports System.Data
Imports System.Data.SqlClient

Partial Class SetupRole
    Inherits System.Web.UI.Page

#Region "Declarations"
    Private RoleBO As RoleBusinessObject
    Dim FormID As Integer = 63
    Dim ModuleType As String
#End Region

#Region "Procudure"

    Private Sub fillddlModule()
        Dim rst As Result = RoleBO.GetModuleData()

        If rst.IsSuccessful Then
            Me.ddlModule.DataSource = rst.ResultSet.Tables(0)
            Me.ddlModule.DataTextField = "Module_Name"
            Me.ddlModule.DataValueField = "Module_ID"
            Me.ddlModule.DataBind()

            Me.ddlModuleView.DataSource = rst.ResultSet.Tables(0)
            Me.ddlModuleView.DataTextField = "Module_Name"
            Me.ddlModuleView.DataValueField = "Module_ID"
            Me.ddlModuleView.DataBind()

            Me.lblError.Text = ""
        Else
            Me.lblError.Text = rst.Message
        End If

    End Sub

    Public Sub fillGVRole()
        Dim rst As Result = RoleBO.GetRoleData(Me.ddlModuleView.SelectedValue)

        If rst.IsSuccessful Then
            Me.gvRole.Visible = True
            Me.gvRole.DataSource = rst.ResultSet.Tables(0)
            Me.gvRole.DataBind()

            Me.lblError.Text = ""
        Else
            Me.lblError.Text = rst.Message
        End If

    End Sub

    Private Sub ClearFields()
        Me.txtRoleID.Text = ""
        Me.txtRoleName.Text = ""
        Me.txtDescription.Text = ""
        Me.ddlModule.SelectedIndex = 0
        Me.lblError.Text = ""
        Me.chkIsActive.Checked = True

        Me.rfvRoleID.Enabled = False
        Me.revRoleID.Enabled = False
        Me.rfvRoleName.Enabled = False
        Me.rfvDescription.Enabled = False
        Me.rfvModule.Enabled = False
    End Sub

#End Region

#Region "Events"
    'Protected Sub Page_PreInit(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.PreInit
    '    ModuleType = Request.QueryString("m")
    '    If ModuleType Is Nothing Then
    '        ModuleType = "procurement"
    '    End If
    '    Me.MasterPageFile = UtilityMethods.GetModuleMasterPage(ModuleType)
    'End Sub
    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        RoleBO = New RoleBusinessObject
        Master.FindControl("MenuPlaceHolder").Visible = True

        If Not Page.IsPostBack Then
            Session("UserName") = User.Identity.Name
            ' If Session("HomeUserRights") Is Nothing Then
            Dim userBO As New LoginBusinessObject()
            Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.Security)
            If rst.IsSuccessful Then
                If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                    Session("HomeUserRights") = rst.ResultSet.Tables(0)
                    'Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                Else
                    Alert.Show("You aren't allowed to access the page!")
                    Response.Redirect("../default.aspx", True)
                End If
            End If
            'End If

            If UtilityMethods.IsRightAllowed(Session("HomeUserRights"), FormID, "CanPrepare") = False Then
                Me.btnSave.Enabled = False

                If UtilityMethods.IsRightAllowed(Session("HomeUserRights"), FormID, "CanView") = False Then
                    Alert.Show("You aren't allowed to access the page!")
                    Response.Redirect("../default.aspx", True)
                End If
            Else
                Me.btnSave.Enabled = True
            End If

            Me.ClearFields()
            Me.fillddlModule()
        End If

    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim rst As Result

        If Me.txtRoleID.Text = "" Then
            'insert record
            Me.rfvRoleID.Enabled = False
            Me.revRoleID.Enabled = False
            Me.rfvRoleName.Enabled = True
            Me.rfvDescription.Enabled = True
            Me.rfvModule.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then
                RoleBO.RoleName = Me.txtRoleName.Text
                RoleBO.Description = Me.txtDescription.Text
                RoleBO.ModuleID = Me.ddlModule.SelectedValue
                RoleBO.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)
                RoleBO.PreparedByID = User.Identity.Name
                RoleBO.PreparedDate = DateTime.Now

                rst = RoleBO.InsertRoleRecord()

                If rst.IsSuccessful Then                    
                    ClearFields()
                    Me.lblError.Text = "Record has been saved successfully."
                    Me.fillGVRole()
                Else
                    Me.lblError.Text = "No Record Inserted, Roles Already Exist."
                End If
            End If

        ElseIf Not Me.txtRoleID.Text = "" Then
            ' update record
            Me.rfvRoleID.Enabled = True
            Me.revRoleID.Enabled = True
            Me.rfvRoleName.Enabled = True
            Me.rfvDescription.Enabled = True
            Me.rfvModule.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then
                RoleBO.RoleID = Me.txtRoleID.Text
                RoleBO.RoleName = Me.txtRoleName.Text
                RoleBO.Description = Me.txtDescription.Text
                RoleBO.ModuleID = Me.ddlModule.SelectedValue
                RoleBO.IsActive = IIf(Me.chkIsActive.Checked = True, 1, 0)
                RoleBO.ModifiedByID = User.Identity.Name
                RoleBO.ModifiedDate = DateTime.Now

                rst = RoleBO.UpdateRoleRecord()

                If rst.IsSuccessful Then                                        
                    Me.lblError.Text = "Record has been saved successfully."
                    ClearFields()
                    Me.fillGVRole()
                Else
                    Me.lblError.Text = "No Record Updated, Roles Already Exist."
                End If
            End If
        End If
    End Sub

    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.Click
        ClearFields()
    End Sub

    Protected Sub btnView_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnView.Click
        fillGVRole()
    End Sub

    Protected Sub gvRole_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvRole.SelectedIndexChanged
        Dim row As GridViewRow = gvRole.SelectedRow

        Me.txtRoleID.Text = row.Cells(1).Text
        Me.txtRoleName.Text = row.Cells(2).Text
        Me.txtDescription.Text = row.Cells(3).Text
        Me.ddlModule.SelectedValue = row.Cells(4).Text
        Me.chkIsActive.Checked = IIf(row.Cells(8).Text = "Yes", True, False)

    End Sub

#End Region

End Class
