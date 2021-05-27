Imports System
Imports System.Data
Imports System.Configuration
Imports System.Collections
Imports System.Web
Imports System.Web.Security


Partial Class GenerateUsers
    Inherits System.Web.UI.Page


   
    Function UpdateMembers(ByVal UserID As String, ByVal IsActive As Boolean) As Boolean
        Try

        
            Dim objUser As MembershipUser
            Dim objProfile As ProfileCommon
            objUser = Membership.GetUser(UserID)
            objProfile = Profile.GetProfile(UserID)
            With objUser
                .IsApproved = IsActive
                If .IsLockedOut Then
                    .UnlockUser()
                End If
            End With
            With objProfile
                .Member.IsActive = IsActive
                .Save()
            End With
            Membership.UpdateUser(objUser)
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Function CreateUser(ByVal UserID As String, ByVal Password As String, ByVal FullName As String, ByVal Email As String, ByVal CompanyID As Integer, ByVal IsActive As Boolean) As Boolean
        Dim newUser As MembershipUser = Nothing
        Try
            Dim myProfile As ProfileCommon
            Dim Status As MembershipCreateStatus
            Dim strRole As String = String.Empty
            newUser = Membership.CreateUser(UserID, Password, Email, Nothing, Nothing, IsActive, Status)
            If newUser Is Nothing Then
                'Error Registering User
                'Me.lblStatus.Text = GetErrorMessage(Status)
                'Me.lblStatus.ForeColor = System.Drawing.Color.Red
                Exit Function
            Else
                Roles.AddUserToRole(newUser.UserName, "EFinancial")
                Roles.AddUserToRole(newUser.UserName, "Procurement")
                Roles.AddUserToRole(newUser.UserName, "PMS")
                Roles.AddUserToRole(newUser.UserName, "Inventory")
                Roles.AddUserToRole(newUser.UserName, "Invoicing")
                Roles.AddUserToRole(newUser.UserName, "HRM")
                'Roles.AddUserToRole(newUser.UserName, "SAASAdmin")
                myProfile = CType(ProfileCommon.Create(newUser.UserName, True), ProfileCommon)
                'Default Membership Properties for All Users
                myProfile.Member.UserName = newUser.UserName
                myProfile.Member.RoleName = "EFinancial,Procurement,PMS,Inventory,Invoicing,HRM"
                myProfile.Member.IsActive = IsActive
                myProfile.Member.Email = Email
                'FOR ALL USERS
                myProfile.PersonalInfo.DisplayName = FullName
                myProfile.PersonalInfo.CompanyID = CompanyID
                myProfile.Save()
            End If
        Catch exM As MembershipCreateUserException
            Me.SDSProfile.DeleteParameters("UserName").DefaultValue = newUser.UserName
            Me.SDSProfile.Delete()
            Membership.DeleteUser(newUser.UserName, True)
        Catch exP As Exception
            Me.SDSProfile.DeleteParameters("UserName").DefaultValue = newUser.UserName
            Me.SDSProfile.Delete()
            Membership.DeleteUser(newUser.UserName, True)
        End Try
    End Function

    Protected Sub Sqldatasource1_Selected(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.SqlDataSourceStatusEventArgs) Handles Sqldatasource1.Selected
        Me.lblTotal.Text = e.Command.Parameters("@TOT").Value
    End Sub


    Protected Sub btnExecute_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnExecute.Click
        Dim dv As DataView
        dv = CType(Me.Sqldatasource1.Select(DataSourceSelectArguments.Empty), DataView)
        For Each dr As DataRowView In dv
            CreateUser(dr("User_ID"), dr("CNIC_No"), dr("FullName"), dr("Email"), 1, dr("IsActive"))
        Next
        Me.grdView1.DataBind()
    End Sub

    Protected Sub btnUpdateActivation_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdateActivation.Click
        Dim dv As DataView
        dv = CType(Me.Sqldatasource2.Select(DataSourceSelectArguments.Empty), DataView)
        Dim intError As Integer = 0
        For Each dr As DataRowView In dv
            If Not UpdateMembers(dr("User_ID"), dr("IsActive")) Then
                intError += 1
            End If
        Next
        Me.lblTotal.Text = String.Concat(intError.ToString, " Errors")
    End Sub
End Class
