Imports Modules.Common
Imports Security.SecurityBOL
Imports System.Data
Imports System.Data.SqlClient

Partial Class SetupEmployeeCompanies
    Inherits System.Web.UI.Page

#Region "Declarations"
    Private RoleBO As RoleBusinessObject
    Private FormID As Integer = 312
    Dim ModuleType As String
#End Region

#Region "Procedure"

    Private Sub fillddlProperty(ByVal CompanyId As Integer)

        Dim rst As Result = RoleBO.GetPropertyData(CompanyId)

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

    Private Sub fillGVEmployeeData()

        Dim rstEmployee As Result = RoleBO.GetEmployeeData()
        HttpContext.Current.Session("Employee") = rstEmployee.ResultSet.Tables(0)

        Dim rstCompany As Result
        Dim CUBOCompany As New CompanyUserBusinessObject(ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString)
        rstCompany = CUBOCompany.GetUser(ddlCompany.SelectedValue)

        If ddlUserType.SelectedValue = "E" Then
            Employee.Visible = True
            Me.gvSupplier.Visible = False
            Me.btnView.Visible = False
            fillddlDepartment()
            fillddlProperty(Convert.ToInt32(ddlCompany.SelectedValue))
            'If ddlRoles.SelectedValue = "0" Then
            '    fillddlRoles()
            'End If
            If rstCompany.IsSuccessful Then
                If rstCompany.ResultSet.Tables.Count > 0 Then
                    If rstEmployee.ResultSet.Tables(0).Rows.Count > 0 Then
                        Me.gvUserName.DataSource = rstCompany.ResultSet.Tables(0)
                        Me.gvUserName.DataBind()
                        divAssign.Visible = True
                        btnReset.Visible = True
                        btnSave.Visible = True
                        TextBox1.Text = rstCompany.ResultSet.Tables(0).Rows(0)("UserList")
                    End If
                End If
                Me.lblError.Text = rstEmployee.Message
            End If
        ElseIf ddlUserType.SelectedValue = "S" Then

            Employee.Visible = False
            Me.btnView.Visible = False
            Me.gvUserName.Visible = False
            Me.btnView.Visible = True
            Me.gvSupplier.Visible = True

        Else

            Employee.Visible = False
            Me.gvUserName.Visible = False
            Me.gvSupplier.Visible = False
            Me.btnView.Visible = False

        End If

    End Sub

    Public Sub FillCompany()
        Dim rst As Result
        Dim CUBO As New CompanyUserBusinessObject(ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString)
        rst = CUBO.GetCompany(-1)
        If rst.IsSuccessful Then
            Me.ddlCompany.DataSource = rst.ResultSet.Tables(0)
            Me.ddlCompany.DataValueField = "CompanyID"
            Me.ddlCompany.DataTextField = "CompanyName"
            Me.ddlCompany.DataBind()

            Dim rstCompany As Result
            Dim CUBOCompany As New CompanyUserBusinessObject(ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString)
            rstCompany = CUBO.GetUser(ddlCompany.SelectedValue)
            If rstCompany.IsSuccessful Then
                Me.gvUserName.DataSource = rstCompany.ResultSet.Tables(0)
                Me.gvUserName.DataBind()
                divAssign.Visible = True
                btnReset.Visible = True
                btnSave.Visible = True
                TextBox1.Text = rstCompany.ResultSet.Tables(0).Rows(0)("UserList")
            End If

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
                Me.btnSave.Enabled = False
                If UtilityMethods.IsRightAllowed(Session("HomeUserRights"), FormID, "CanView") = False Then
                    Alert.Show("You aren't allowed to access the page!")
                    Response.Redirect("../default.aspx", True)
                End If
            Else
                Me.btnSave.Enabled = True
            End If
            FillCompany()
            gvUserName.Visible = False
        End If
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim strUserNames As String = String.Empty

        Dim params As New ArrayList

        Dim CUBO As New CompanyUserBusinessObject(ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString)
        Dim rst As Result = CUBO.InsertCompanyUser(TextBox1.Text, ddlCompany.SelectedValue, TextBox2.Text)

        If rst.IsSuccessful Then
            'Web.UI.ScriptManager.RegisterStartupScript(Me.UpdatePanel5, Me.GetType(), "click", "alert('The record has been saved successfully!')", True)            
            gvUserName.DataSource = Nothing
            gvUserName.DataBind()
            ''  ddlCompany.SelectedIndex = 0
            divAssign.Visible = False
            btnSave.Visible = False
            Employee.Visible = False
            btnReset.Visible = False
            ddlUserType.SelectedValue = "0"
            TextBox1.Text = ""
            TextBox2.Text = ""
            'Response.Write("<Script Language=JavaScript>alert('The record has been saved!')</Script>")
            Me.lblError.Text = "Record has been saved successfully."
        Else
            Me.lblError.Text = rst.Message
        End If
    End Sub
    Protected Sub btnReset_Click(sender As Object, e As System.EventArgs) Handles btnReset.Click
        gvUserName.DataSource = Nothing
        gvUserName.DataBind()
        ddlCompany.SelectedIndex = 0
        divAssign.Visible = False
        btnSave.Visible = False
        btnReset.Visible = False
        btnView.Visible = False
        ddlUserType.SelectedIndex = 0
        Employee.Visible = False
        TextBox1.Text = ""
        lblError.Text = String.Empty
        TextBox2.Text = ""
    End Sub
    Protected Sub ddlUserType_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlUserType.SelectedIndexChanged

        Dim rstEmployee As Result = RoleBO.GetEmployeeData()
        HttpContext.Current.Session("Employee") = rstEmployee.ResultSet.Tables(0)

        If ddlUserType.SelectedValue = "E" Then
            Employee.Visible = True
            Me.txtUser.Text = String.Empty
            Me.gvSupplier.Visible = False
            Me.btnSave.Visible = False
            Me.btnView.Visible = False
            fillddlDepartment()
            fillddlProperty(Convert.ToInt32(ddlCompany.SelectedValue))

        ElseIf ddlUserType.SelectedValue = "S" Then

            Employee.Visible = False
            Me.btnReset.Visible = True
            Me.btnSave.Visible = False
            Me.gvUserName.Visible = False
            Me.btnView.Visible = True
            Me.gvSupplier.Visible = False

        Else

            Employee.Visible = False
            Me.gvUserName.Visible = False
            Me.gvSupplier.Visible = False
            Me.btnView.Visible = False
            Me.btnSave.Visible = False
            Me.btnReset.Visible = False

        End If
    End Sub
    Protected Sub ddlCompany_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles ddlCompany.SelectedIndexChanged
        Dim rst As Result
        Dim CUBO As New CompanyUserBusinessObject(ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString)
        rst = CUBO.GetUser(ddlCompany.SelectedValue)
        If rst.IsSuccessful Then
            Me.gvUserName.DataSource = rst.ResultSet.Tables(0)
            Me.gvUserName.DataBind()
            divAssign.Visible = True
            btnReset.Visible = True
            btnSave.Visible = True
            TextBox1.Text = rst.ResultSet.Tables(0).Rows(1)("UserList")
        End If
        fillddlProperty(Convert.ToInt32(ddlCompany.SelectedValue))
    End Sub
    Protected Sub btnView_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnView.Click
        Try
            lblError.Text = String.Empty
            Dim rst As Result = RoleBO.GetSupplierData(ddlUserType.SelectedValue, ddlCompany.SelectedValue)
            Me.gvSupplier.Visible = True
            Me.btnReset.Visible = True
            Me.btnSave.Visible = True
            Me.gvUserName.Visible = False
            Me.gvSupplier.DataSource = rst.ResultSet.Tables(0)
            Me.gvSupplier.DataBind()
        Catch ex As Exception
            Me.lblError.Text = Convert.ToString(ex.InnerException)
        End Try

    End Sub
    Protected Sub btnSearch_Click(sender As Object, e As EventArgs)

        lblError.Text = String.Empty
        Dim rstCompany As Result
        Dim CUBOCompany As New CompanyUserBusinessObject(ConfigurationManager.ConnectionStrings("MembershipConnectionString").ConnectionString)
        rstCompany = CUBOCompany.GetUserSearchDataById(ddlCompany.SelectedValue, txtUser.Text, ddlProperty.SelectedValue, ddlDepartment.SelectedValue)
        If rstCompany.IsSuccessful Then
            If rstCompany.ResultSet.Tables(0).Rows.Count > 0 Then
                Me.gvUserName.DataSource = rstCompany.ResultSet.Tables(0)
                Me.gvUserName.DataBind()
                Me.gvUserName.Visible = True
                TextBox1.Text = rstCompany.ResultSet.Tables(0).Rows(0)("UserList")
                divAssign.Visible = True
                btnReset.Visible = True
                btnSave.Visible = True
            Else
                Me.gvUserName.EmptyDataText = "No Records Found."
                Me.gvUserName.EmptyDataText = True
                Me.gvUserName.Visible = False
                divAssign.Visible = False
                btnReset.Visible = False
                btnSave.Visible = False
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
