Imports Modules.Common
Imports Security.SecurityBOL
Imports System.Data
Imports System.Data.SqlClient

Partial Class SetupRolesRights
    Inherits System.Web.UI.Page

#Region "Declarations"
    Private RoleBO As RoleBusinessObject
    Private FormID As Integer = 64
    Dim ModuleType As String
#End Region

#Region "Procedures"

    Private Sub fillddlModule()
        Dim rst As Result = RoleBO.GetModuleData()

        If rst.IsSuccessful Then
            Me.ddlModule.DataSource = rst.ResultSet.Tables(0)
            Me.ddlModule.DataValueField = "Module_ID"
            Me.ddlModule.DataTextField = "Module_Name"
            Me.ddlModule.DataBind()
            Me.lblError.Text = ""
        Else
            Me.lblError.Text = rst.Message
        End If

    End Sub

    Private Sub fillddlRoles()
        Dim rst As Result = RoleBO.GetRoleData(Me.ddlModule.SelectedValue)

        If rst.IsSuccessful Then
            Me.ddlRoles.DataSource = rst.ResultSet.Tables(0)
            Me.ddlRoles.DataValueField = "Role_ID"
            Me.ddlRoles.DataTextField = "Role_Name"
            Me.ddlRoles.DataBind()
            Me.ddlRoles.Items.Insert(0, New ListItem("-- Select --", 0))

            Me.lblError.Text = ""
        Else
            Me.lblError.Text = rst.Message
        End If

    End Sub

    Public Sub fillGVFormRoleRights()
        Dim rst As Result = RoleBO.GetRoleRights(ddlRoles.SelectedValue, ddlModule.SelectedValue)

        If rst.IsSuccessful Then
            Me.gvRoleRights.Visible = True
            Me.gvRoleRights.DataSource = rst.ResultSet.Tables(0)
            Me.gvRoleRights.DataBind()
            Session("RoleRights") = rst.ResultSet.Tables(0)
        End If
    End Sub
#End Region

#Region "Events"
   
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
            Me.btnSave.Visible = False
            Session("UserName") = User.Identity.Name
            ' If Session("HomeUserRights") Is Nothing Then
            Dim userBO As New LoginBusinessObject()
            Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.Security)
            If rst.IsSuccessful Then
                If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                    Session("HomeUserRights") = rst.ResultSet.Tables(0)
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

            fillddlModule()
            fillddlRoles()
            'fillGVFormRoleRights()
        End If
    End Sub

    Protected Sub ddlModule_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlModule.SelectedIndexChanged
        Me.fillddlRoles()
        Me.gvRoleRights.DataSource = Nothing
        Me.gvRoleRights.DataBind()
    End Sub

    Protected Sub ddlRoles_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlRoles.SelectedIndexChanged
        Me.fillGVFormRoleRights()
        Me.btnSave.Visible = True
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim strRoleID As String
        Dim strFormID As String
        Dim dt As DataTable = Session("RoleRights")

        For Each row As GridViewRow In Me.gvRoleRights.Rows
            strRoleID = row.Cells(0).Text
            strFormID = row.Cells(1).Text

            Dim dr() As DataRow = dt.Select("Role_Id=" + strRoleID + " AND Form_ID=" + strFormID)
            If dr.Length > 0 Then
                dr(0)("Role_ID") = strRoleID
                dr(0)("Form_ID") = strFormID
                dr(0)("Can_View") = CType(row.FindControl("chkView"), CheckBox).Checked
                dr(0)("Can_Prepare_By") = CType(row.FindControl("chkPrepareBy"), CheckBox).Checked
                dr(0)("Can_Edit") = CType(row.FindControl("chkEdit"), CheckBox).Checked
                dr(0)("Can_Delete") = CType(row.FindControl("chkDelete"), CheckBox).Checked
                dr(0)("Can_Check_By") = CType(row.FindControl("ckhCheckBy"), CheckBox).Checked
                dr(0)("Can_Change_Status_By") = CType(row.FindControl("chkChangeStatusBy"), CheckBox).Checked
                dr(0)("Can_Approve1_By") = CType(row.FindControl("chkApprove1By"), CheckBox).Checked
                dr(0)("Can_Approve2_By") = CType(row.FindControl("chkApprove2By"), CheckBox).Checked
                dr(0)("Can_Approve3_By") = CType(row.FindControl("chkApprove3By"), CheckBox).Checked
                dr(0)("Can_Approve4_By") = CType(row.FindControl("chkApprove4By"), CheckBox).Checked
                dr(0)("Can_Approve5_By") = CType(row.FindControl("chkApprove5By"), CheckBox).Checked
                dr(0)("Can_Approve6_By") = CType(row.FindControl("chkApprove6By"), CheckBox).Checked
                dr(0)("Can_Approve7_By") = CType(row.FindControl("chkApprove7By"), CheckBox).Checked
                dr(0)("Can_Approve8_By") = CType(row.FindControl("chkApprove8By"), CheckBox).Checked
                dr(0)("Can_Approve9_By") = CType(row.FindControl("chkApprove9By"), CheckBox).Checked
                dr(0)("Can_Approve10_By") = CType(row.FindControl("chkApprove10By"), CheckBox).Checked
                dr(0)("Can_Approve11_By") = CType(row.FindControl("chkApprove11By"), CheckBox).Checked
                dr(0)("Can_Approve12_By") = CType(row.FindControl("chkApprove12By"), CheckBox).Checked
                dr(0)("Can_Approve13_By") = CType(row.FindControl("chkApprove13By"), CheckBox).Checked
                dr(0)("Can_Receive_By") = CType(row.FindControl("chkReceiveBy"), CheckBox).Checked
            End If
        Next

        Dim rst As Result = RoleBO.InsertFormsRoleRights(ddlRoles.SelectedValue, dt, User.Identity.Name)

        If rst.IsSuccessful             
            Me.lblError.Text = "Record has been saved successfully."
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            Return
        End If
    End Sub

#End Region

End Class