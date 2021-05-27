Imports Modules.Common
'Imports .PMS.PMSBOL
Imports Security.SecurityBOL
Imports System.Data
Imports System.Data.SqlClient

Partial Class SetupOtherService
    Inherits System.Web.UI.Page

#Region "Declarations"
    Private OtherServiceBO As OtherServiceBusinessObject
    Private FormID As Integer = 66
#End Region

#Region "Procedures"

    Public Sub fillGVOtherServiesList()
        Dim rst As Result = OtherServiceBO.GetOtherServiceData()

        If rst.IsSuccessful Then
            Me.gv.Visible = True
            Me.gv.DataSource = rst.ResultSet.Tables(0)
            Me.gv.DataBind()

            Me.lblError.Text = ""
        Else
            Me.lblError.Text = rst.Message
        End If

    End Sub

    Private Sub ClearFields()
        Me.txtOtherServiceID.Text = ""
        Me.txtOtherServiceName.Text = ""
        Me.lblError.Text = ""

        Me.rfvOtherServiceID.Enabled = False
        Me.revOtherServiceID.Enabled = False
        Me.rfvOtherServiceName.Enabled = False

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
        OtherServiceBO = New OtherServiceBusinessObject

        If Not Page.IsPostBack Then
            Session("UserName") = User.Identity.Name
            If Session("SecurityUserRights") Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.GeneralLedger)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("SecurityUserRights") = rst.ResultSet.Tables(0)
                        Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                    Else
                        Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                        Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                        Exit Sub
                    End If
                End If
            End If
            If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), FormID, "CanPrepare") = False Then
                Me.btnSave.Enabled = False

                If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), FormID, "CanView") = False Then
                    Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                    Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                    Exit Sub
                End If
            Else
                Me.btnSave.Enabled = True
            End If

            Me.ClearFields()
            Me.fillGVOtherServiesList()
        End If
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim rst As Result

        If Me.txtOtherServiceID.Text = "" Then
            'insert record
            Me.rfvOtherServiceID.Enabled = False
            Me.revOtherServiceID.Enabled = False
            Me.rfvOtherServiceName.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then
                OtherServiceBO.OtherServicename = Me.txtOtherServiceName.Text

                rst = OtherServiceBO.InsertOtherServices()

                If rst.IsSuccessful Then
                    'Response.Write("<Script Language=JavaScript>alert('The record has been saved!')</Script>")
                    Alert.Show("The record has been saved!")
                    Me.ClearFields()
                    Me.lblError.Text = ""
                    Me.fillGVOtherServiesList()
                Else
                    Me.lblError.Visible = True
                    Me.lblError.Text = rst.Message
                End If
            End If

        ElseIf Not Me.txtOtherServiceID.Text = "" Then
            ' update record
            Me.rfvOtherServiceID.Enabled = True
            Me.revOtherServiceID.Enabled = True
            Me.rfvOtherServiceName.Enabled = True

            Page.Validate()
            If Page.IsValid = True Then
                OtherServiceBO.OtherServiceID = Me.txtOtherServiceID.Text
                OtherServiceBO.OtherServicename = Me.txtOtherServiceName.Text
                rst = OtherServiceBO.UpdateOtherServices()

                If rst.IsSuccessful Then
                    'Response.Write("<Script Language=JavaScript>alert('The record has been saved!')</Script>")
                    Alert.Show("The record has been saved!")
                    Me.ClearFields()
                    Me.lblError.Text = ""
                    Me.fillGVOtherServiesList()
                Else
                    Me.lblError.Visible = True
                    Me.lblError.Text = rst.Message
                End If
            End If
        End If
    End Sub

    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.Click
        Me.ClearFields()
    End Sub

    Protected Sub gv_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gv.SelectedIndexChanged
        Dim row As GridViewRow = gv.SelectedRow
        Me.txtOtherServiceID.Text = row.Cells(1).Text
        Me.txtOtherServiceName.Text = row.Cells(2).Text
    End Sub

#End Region
End Class
