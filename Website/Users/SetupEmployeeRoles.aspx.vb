Imports Modules.Common
Imports Security.SecurityBOL
Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Script.Services
Imports System.Web.Services

Partial Class SetupEmployeeRoles
    Inherits System.Web.UI.Page

#Region "Declarations"
    Private RoleBO As RoleBusinessObject
    Private FormID As Integer = 65
    Dim ModuleType As String
#End Region

#Region "Procedure"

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

    Private Sub fillddlProperty()

        Dim rst As Result = RoleBO.GetPropertyData(AppUtility.SelectedCompanyID)

        If rst.IsSuccessful Then
            Me.ddlProperty.DataSource = rst.ResultSet.Tables(0)
            Me.ddlProperty.DataValueField = "Branch_ID"
            Me.ddlProperty.DataTextField = "Branch_Name"
            Me.ddlProperty.DataBind()
            Me.ddlProperty.Items.Insert(0, New ListItem("-- All --", -1))
            Me.lblError.Text = ""
        Else
            Me.lblError.Text = rst.Message
        End If

    End Sub

    Private Sub fillddlDepartment()

        Dim rst As Result = RoleBO.GetDepartmentData()

        If rst.IsSuccessful Then
            Me.ddlDepartment.DataSource = rst.ResultSet.Tables(0)
            Me.ddlDepartment.DataValueField = "Department_ID"
            Me.ddlDepartment.DataTextField = "Name"
            Me.ddlDepartment.DataBind()
            Me.ddlDepartment.Items.Insert(0, New ListItem("-- All --", -1))
            Me.lblError.Text = ""
        Else
            Me.lblError.Text = rst.Message
        End If

    End Sub

    Private Sub fillddlRoles()

        Dim rst As Result = RoleBO.GetRoleData(Me.ddlModule.SelectedValue)

        If rst.IsSuccessful Then
            If (ddlUserType.SelectedValue = "E" And ddlRoles.SelectedValue <> "0") Or (ddlUserType.SelectedValue = "E" And ddlRoles.SelectedValue = "0") Then

                Me.ddlRoles.DataSource = rst.ResultSet.Tables(2)

            ElseIf (ddlUserType.SelectedValue = "S" And ddlRoles.SelectedValue <> "0") Or (ddlUserType.SelectedValue = "S" And ddlRoles.SelectedValue = "0") Then
                Me.ddlRoles.DataSource = rst.ResultSet.Tables(1)
            ElseIf ddlRoles.SelectedValue = "0" Or ddlRoles.SelectedValue = "" Then
                Me.ddlRoles.DataSource = rst.ResultSet.Tables(0)
            End If

            Me.ddlRoles.DataValueField = "Role_ID"
            Me.ddlRoles.DataTextField = "Role_Name"
            Me.ddlRoles.DataBind()
            Me.ddlRoles.Items.Insert(0, New ListItem("-- Select --", 0))

            Me.lblError.Text = ""
        Else
            Me.lblError.Text = rst.Message
        End If

    End Sub

    Private Sub fillGVEmployeeData()

        Dim rst As Result = RoleBO.GetEmployeeData(Me.ddlRoles.SelectedValue, ddlUserType.SelectedValue)

        If ddlUserType.SelectedValue = "E" Then

            Employee.Visible = True
            Me.gvSupplier.Visible = False
            Me.btnView.Visible = False

            Me.fillddlRoles()
            If ddlRoles.SelectedValue = "0" Then
                fillddlRoles()
            End If

            If rst.IsSuccessful Then
                If rst.ResultSet.Tables.Count > 0 Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Dim GetRoleRIght As String = rst.ResultSet.Tables(0).Rows(0)("UserList").ToString
                        Me.gvEmployee.Visible = False
                        Me.gvEmployee.DataSource = Nothing 'rst.ResultSet.Tables(0)
                        Me.gvEmployee.DataBind()
                        Me.TextBox1.Text = ""
                        If GetRoleRIght <> Nothing Then
                            TextBox1.Text = GetRoleRIght
                        End If

                        Me.lblError.Text = ""
                    End If
                End If
                Me.lblError.Text = rst.Message
            End If

        ElseIf ddlUserType.SelectedValue = "S" Then

            Employee.Visible = False
            Me.btnView.Visible = False

            If ddlRoles.SelectedValue = "0" Then

                fillddlRoles()
                Me.gvEmployee.Visible = False
                Me.btnView.Visible = True
                Me.gvSupplier.Visible = False

            Else

                fillddlRoles()
                Me.gvEmployee.Visible = False
                Me.btnView.Visible = True
                Me.gvSupplier.Visible = False

            End If

        Else

            Employee.Visible = False
            Me.gvEmployee.Visible = False
            Me.gvSupplier.Visible = False
            Me.btnView.Visible = False
            fillddlRoles()
            fillddlModule()

        End If

    End Sub

    Private Sub EnableDisable(ByVal Value As Boolean)
        Me.btnSave.Visible = Value
        Me.btnReset.Visible = Value
        Me.gvEmployee.Enabled = Value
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
            Session("UserName") = User.Identity.Name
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

            If UtilityMethods.IsRightAllowed(Session("HomeUserRights"), FormID, "CanPrepare") = False Then
                EnableDisable(False)
                If UtilityMethods.IsRightAllowed(Session("HomeUserRights"), FormID, "CanView") = False Then
                    Alert.Show("You aren't allowed to access the page!")
                    Response.Redirect("../default.aspx", True)
                End If
            Else
                EnableDisable(True)
            End If
            fillddlDepartment()
            fillddlProperty()
            fillddlModule()
            fillddlRoles()
            Dim rstEmployee As Result = RoleBO.GetEmployeeData()
            HttpContext.Current.Session("Employee") = rstEmployee.ResultSet.Tables(0)
        End If
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim params As New ArrayList
            Dim Users = TextBox1.Text
            If ddlUserType.SelectedValue = "0" Then
                lblError.Text = "Type is required."
            ElseIf ddlRoles.SelectedValue = "0" Then
                lblError.Text = "Role is required."
             

            Else
                Dim rst As Result = RoleBO.InsertEmployeeRolesbyEmployee(ddlRoles.SelectedValue, Users, ddlUserType.SelectedValue, User.Identity.Name)
                If rst.IsSuccessful Then
                    Me.lblError.Text = "Record has been saved successfully."
                    Me.gvEmployee.Visible = False
                    Me.gvSupplier.Visible = False
                    Me.Employee.Visible = False
                    Me.ddlUserType.SelectedValue = "0"
                    Me.ddlRoles.SelectedValue = "0"
                Else
                    Me.lblError.Text = rst.Message
                End If
            End If
        Catch ex As Exception
            Me.lblError.Text = Convert.ToString(ex.InnerException)
        End Try

    End Sub

    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.Click

        Me.gvEmployee.Visible = False
        Me.gvSupplier.Visible = False
        Me.Employee.Visible = False
        Me.ddlUserType.SelectedValue = "0"
        Me.ddlRoles.SelectedValue = "0"
        lblError.Text = String.Empty
    End Sub

    Protected Sub btnView_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnView.Click
        Try

            Dim rst As Result = RoleBO.GetEmployeeData(Me.ddlRoles.SelectedValue, ddlUserType.SelectedValue)
            Me.gvSupplier.Visible = True
            Me.gvSupplier.DataSource = rst.ResultSet.Tables(0)
            Me.gvSupplier.DataBind()

        Catch ex As Exception
            Me.lblError.Text = Convert.ToString(ex.InnerException)
        End Try

    End Sub

    Protected Sub ddlModule_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlModule.SelectedIndexChanged
        Me.fillddlRoles()
        Me.gvEmployee.DataSource = Nothing
        Me.gvEmployee.DataBind()
    End Sub

    Protected Sub ddlRoles_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlRoles.SelectedIndexChanged
        Me.gvEmployee.DataSource = Nothing
        Me.gvEmployee.DataBind()
    End Sub

    Protected Sub ddlUserType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlUserType.SelectedIndexChanged
        Me.fillGVEmployeeData()
        Me.txtUser.Text = String.Empty
    End Sub

    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)
        If (ddlUserType.SelectedValue = "0") Then
            lblError.Text = "Type is required."
        ElseIf (ddlRoles.SelectedValue = "0") Then
            lblError.Text = "Role is required."
        Else
            Dim rst As Result = RoleBO.GetSearchData(txtUser.Text, Convert.ToInt32(ddlDepartment.SelectedValue), Convert.ToInt32(ddlProperty.SelectedValue), Convert.ToInt32(ddlRoles.SelectedValue))
            If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                Me.gvEmployee.DataSource = rst.ResultSet.Tables(0)
                Me.gvEmployee.DataBind()

                Dim GetRoleRIght As String = rst.ResultSet.Tables(0).Rows(0)("UserList").ToString
                Me.gvEmployee.Visible = True
                Me.TextBox1.Text = ""
                If GetRoleRIght <> Nothing Then
                    TextBox1.Text = GetRoleRIght
                End If
                lblError.Text = ""
                Me.gvEmployee.DataBind()
            Else
                gvEmployee.DataSource = Nothing
                Me.gvEmployee.DataBind()
            End If
        End If

    End Sub

#End Region

#Region "Web Methods"

    <System.Web.Script.Services.ScriptMethod>
    <System.Web.Services.WebMethod>
    Public Shared Function GetEmployeeList(ByVal prefixText As String, ByVal count As Integer) As String()
        Dim dt As DataTable
        dt = Nothing

        Dim dv As DataView
        dv = Nothing
        Dim suggestions As List(Of String) = New List(Of String)

        dt = CType(HttpContext.Current.Session("Employee"), DataTable)

        If (Not (dt) Is Nothing) Then

            dv = dt.Copy().DefaultView
            dv.RowFilter = "UserName like '%" + prefixText + "%' "
            dv.Sort = "UserName Asc"

            Dim c As String = prefixText
            Dim Num As Double = 0
            Dim isNum As Boolean = Double.TryParse(c, Num)
            Dim index As Integer = 0

            For Each dvr As DataRowView In dv

                If (index <= count) Then
                    suggestions.Add(AjaxControlToolkit.AutoCompleteExtender.CreateAutoCompleteItem(dvr("User_ID").ToString + " | " + dvr("UserName").ToString, dvr("User_ID").ToString()))
                    index = (index + 1)
                End If

            Next
        End If

        Return suggestions.ToArray

    End Function

#End Region

End Class
