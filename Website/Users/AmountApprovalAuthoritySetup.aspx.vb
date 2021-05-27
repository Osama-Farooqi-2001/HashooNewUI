Imports System.Data
Imports Modules.Common
Imports Security.SecurityBOL

Partial Class AmountApprovalAuthoritySetup
    Inherits System.Web.UI.Page

#Region " Declaration "
    Dim _objData As AmountApprovalAuthorityBusinessObject
    Dim FormID As Integer = 197

#End Region

#Region " Procedure "

    Private Sub LoadData()
        Try
            _objData = New AmountApprovalAuthorityBusinessObject
            Dim dt As DataTable = _objData.SelectAllRecord()
            gvAmountApproval.DataSource = dt
            gvAmountApproval.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlForm()
        Try
            ddlForm.DataSource = _objData.SelectAllFormRecord()
            ddlForm.DataTextField = "Form_Name"
            ddlForm.DataValueField = "Form_ID"
            ddlForm.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlApproval()
        Try
            ddlApproval.DataSource = _objData.SelectAllApprovalRecord()
            ddlApproval.DataTextField = "Approval_Name"
            ddlApproval.DataValueField = "Approval_ID"
            ddlApproval.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub fillddlUser()
        Try
            ddlUser.DataSource = _objData.SelectAllUserRecord()
            ddlUser.DataTextField = "User_Name"
            ddlUser.DataValueField = "User_ID"
            ddlUser.DataBind()

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Private Sub ClearFields()
        Me.txtAmountApprovalAuthorityID.Text = ""
        Me.ddlForm.SelectedIndex = 0
        Me.ddlApproval.SelectedIndex = 0
        Me.ddlUser.SelectedIndex = 0
        Me.txtAmount.Text = "0"
        Me.gvAmountApproval.SelectedIndex = -1

        rfvAmount.Enabled = False
        rfvApprval.Enabled = False
        rfvForm.Enabled = False
        rfvUser.Enabled = False
        revAmount.Enabled = False
        cmpAmount.Enabled = False
    End Sub

#End Region

#Region " Events "

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            _objData = New AmountApprovalAuthorityBusinessObject
            rfvAmount.Enabled = False
            rfvApprval.Enabled = False
            rfvForm.Enabled = False
            rfvUser.Enabled = False
            revAmount.Enabled = False
            cmpAmount.Enabled = False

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

                fillddlForm()
                fillddlApproval()
                fillddlUser()
                LoadData()
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim _ReturnValue(), _RetVal As String
        Try
            If Me.txtAmountApprovalAuthorityID.Text = "" Then
                rfvAmount.Enabled = True
                rfvApprval.Enabled = True
                rfvForm.Enabled = True
                rfvUser.Enabled = True
                revAmount.Enabled = True
                cmpAmount.Enabled = True

                Page.Validate()
                If Page.IsValid = True Then
                    _objData.FormID = Me.ddlForm.SelectedValue
                    _objData.ApprovalID = Me.ddlApproval.SelectedValue
                    _objData.UserID = Me.ddlUser.SelectedValue
                    _objData.Amount = Me.txtAmount.Text

                    _objData.PreparedByID = User.Identity.Name
                    _objData.PreparedDate = DateTime.Now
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
            ElseIf Not Me.txtAmountApprovalAuthorityID.Text = "" Then
                rfvAmount.Enabled = True
                rfvApprval.Enabled = True
                rfvForm.Enabled = True
                rfvUser.Enabled = True
                revAmount.Enabled = True
                cmpAmount.Enabled = True

                Page.Validate()
                If Page.IsValid = True Then

                    _objData.AmountApprovalAuthorityID = txtAmountApprovalAuthorityID.Text
                    _objData.FormID = Me.ddlForm.SelectedValue
                    _objData.ApprovalID = Me.ddlApproval.SelectedValue
                    _objData.UserID = Me.ddlUser.SelectedValue
                    _objData.Amount = Me.txtAmount.Text

                    _objData.ModifiedByID = User.Identity.Name
                    _objData.ModifiedDate = DateTime.Now
                    _RetVal = _objData.UpdateRecord()

                    _ReturnValue = _RetVal.Split(";")
                    If _ReturnValue(0) = "0" Then

                        lblError.Text = _ReturnValue(1)
                    Else
                        'ClientScript.RegisterStartupScript(Me.GetType, "alert1", "alert('" & _ReturnValue(1) & "')", True)
                        LoadData()
                        Alert.Show(_ReturnValue(1))
                        ClearFields()
                    End If
                End If
            End If

        Catch ex As Exception
            lblError.Text = ex.ToString
        Finally

        End Try

    End Sub

    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.Click
        ClearFields()
    End Sub

    Protected Sub GridView1_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvAmountApproval.SelectedIndexChanged
        Dim row As GridViewRow = gvAmountApproval.SelectedRow
        Try
            Me.txtAmountApprovalAuthorityID.Text = row.Cells(1).Text
            Me.ddlForm.SelectedValue = row.Cells(2).Text
            Me.ddlApproval.SelectedValue = row.Cells(4).Text
            Me.ddlUser.SelectedValue = row.Cells(5).Text
            txtAmount.Text = Convert.ToDecimal(row.Cells(7).Text).ToString("##,##0.00")
        Catch ex As Exception
            lblError.Text = ex.ToString
        End Try
    End Sub

#End Region

End Class
