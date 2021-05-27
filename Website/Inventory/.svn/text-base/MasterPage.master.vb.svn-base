Imports System.Xml
Imports System.Drawing
Imports System.Data
Imports Comstar.Modules.Common
Imports Comstar.Security.SecurityBOL
Partial Class Inventory_MasterPage
    Inherits System.Web.UI.MasterPage

    Protected Sub LoginStatus_LoggingOut(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.LoginCancelEventArgs)
        Dim currentuser As MembershipUser = Membership.GetUser(Context.User.Identity.Name)
        currentuser.Comment = String.Empty
        Membership.UpdateUser(currentuser)
        Dim LogoutBO As New LogoutBusinessObject(UtilityMethods.GetConnectionStringByUserID(Context.User.Identity.Name))
        LogoutBO.UserID = Context.User.Identity.Name
        LogoutBO.LogoutDate = Now
        Dim rst As Result = LogoutBO.UpdateUserLogDetailRecord()
        Session.Clear()
        Session.Abandon()
        Session.RemoveAll()
    End Sub

    Protected Sub LoggedInMenu_MenuItemDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.MenuEventArgs)
        Dim bookmark As String = e.Item.NavigateUrl.Substring(e.Item.NavigateUrl.LastIndexOf("/") + 1)
        If e.Item.NavigateUrl.Substring(e.Item.NavigateUrl.LastIndexOf("/") + 1).StartsWith("#") Then
            e.Item.NavigateUrl = String.Concat(Request.Url.AbsoluteUri, bookmark)
        End If

        Dim myMenu As Menu = CType(sender, Menu)
        Dim blmRemoveRole As Boolean = False
        Dim formid As Object
        formid = CType(e.Item.DataItem, System.Web.SiteMapNode).Item("formid")
        If Not formid Is Nothing Then
            If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), CInt(formid), "CanView") = False Then
                blmRemoveRole = True
            End If
            If blmRemoveRole Then
                If e.Item.Parent Is Nothing Then
                    myMenu.Items.Remove(e.Item)
                Else
                    e.Item.Parent.ChildItems.Remove(e.Item)
                End If
            End If
        End If

        'Dim bookmark As String = e.Item.NavigateUrl.Substring(e.Item.NavigateUrl.LastIndexOf("/") + 1)
        'If e.Item.NavigateUrl.Substring(e.Item.NavigateUrl.LastIndexOf("/") + 1).StartsWith("#") Then
        '    e.Item.NavigateUrl = String.Concat(Request.Url.AbsoluteUri, bookmark)
        'End If
        'Dim myMenu As Menu = CType(sender, Menu)
        'Dim blmRemoveRole As Boolean = False
        'Dim formid As Object
        'Dim formname As String = String.Empty
        'formid = CType(e.Item.DataItem, System.Web.SiteMapNode).Item("formid")
        'If Not formid Is Nothing Then
        '    Select Case formid
        '        Case ""
        '            'Find in AlterNate
        '            formname = bookmark
        '            If UtilityMethods.IsRightAllowed(Session("InventoryUserRightsAlternate"), bookmark) = False Then
        '                blmRemoveRole = True
        '            End If
        '        Case Else
        '            If UtilityMethods.IsRightAllowed(Session("InventoryUserRights"), CInt(formid)) = False Then
        '                blmRemoveRole = True
        '            End If
        '    End Select
        '    If blmRemoveRole Then
        '        If e.Item.Parent Is Nothing Then
        '            myMenu.Items.Remove(e.Item)
        '        Else
        '            e.Item.Parent.ChildItems.Remove(e.Item)
        '        End If
        '    End If
        'End If

    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then

                Me.Page.Title = "..:: Enterprise Application System ::.."
                If Session("InventoryUserRights") Is Nothing Then
                    'FROM MASTER SETUP
                    Dim userBO As New LoginBusinessObject()
                    Dim rst As Result = userBO.GetUserRights(HttpContext.Current.User.Identity.Name, Modules.Inventory)
                    If rst.IsSuccessful Then
                        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                            Session("InventoryUserRights") = rst.ResultSet.Tables(0)
                        End If
                    End If
                End If
                If Session("InventoryUserRightsAlternate") Is Nothing Then
                    'FROM Sales_Form_Automation
                    Dim userBO As New LoginBusinessObject()
                    Dim rst As Result = userBO.GetUserRightsAlternate(HttpContext.Current.User.Identity.Name, Modules.Inventory)
                    If rst.IsSuccessful Then
                        If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                            Session("InventoryUserRightsAlternate") = rst.ResultSet.Tables(0)
                        End If
                    End If
                End If
                If Not LoginView2 Is Nothing Then
                    CType(LoginView2.FindControl("lblCompanyName"), Label).Text = UserProfileInfo.GetProfile.CompanyName
                End If
            End If

           



        Catch ex As Exception
            Response.Write(ex.ToString)
        End Try
    End Sub
End Class

