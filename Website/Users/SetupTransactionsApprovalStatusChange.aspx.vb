Imports Modules.Common
Imports Security.SecurityBOL
Imports System.Data
Imports System.Data.SqlClient

Imports System.Data.SqlTypes

Partial Class SetupTransactionsApprovalStatusChange
    Inherits System.Web.UI.Page

#Region "Declarations"
    Public TASCBO As TransactionsApprovalStatusChangeBusinessObject
    Private FormID As Integer = 147
#End Region

#Region "Procedures"
    Public Sub fillGVForm()

        TASCBO.Prefix = txtTransactionID.Text.Trim.Substring(3, 2)
        ViewState("Prefix") = txtTransactionID.Text.Trim.Substring(3, 2)

        If (TASCBO.Prefix.Substring(0, 2) = "JV" And TASCBO.Prefix <> "JVR") Or TASCBO.Prefix.Substring(0, 2) = "PV" Or TASCBO.Prefix.Substring(0, 2) = "RV" Or TASCBO.Prefix = "BPV" Then

            TASCBO.Prefix = TASCBO.Prefix.Substring(0, 2)

            If IsPosted() Then
                Me.lblError.Visible = True
                Me.lblError.Text = "The Transaction is Posted, please enter un-posted transaction!"
                Exit Sub
            End If

        End If

        Dim rst As Result = TASCBO.GetTransactionsStatusData(Me.txtTransactionID.Text.Trim, TASCBO.Prefix, IIf(ViewState("IsApproveRigths") = False, User.Identity.Name, String.Empty))

        If rst.IsSuccessful Then
            If rst.ResultSet.Tables.Count = 0 Then
                Me.lblError.Visible = True
                Me.lblError.Text = rst.Message
                Return
            End If
            Me.lblError.Text = ""
            Session("TASCBO") = Me.TASCBO
            Me.LoadFormStatusData(rst)
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            Return
        End If
        Me.btnSave.Visible = True

    End Sub

    Protected Sub LoadFormStatusData(ByVal rst As Result)
        If rst.ResultSet.Tables(0).Rows.Count = 0 Then
            Me.lblError.Visible = True
            Me.lblError.Text = "The Transaction ID is invalid or may be approved finally and closed, so it can't be modified or it is not initiated by you!"
            Exit Sub
        End If

        Me.TASCBO = Session("TASCBO")

        If Not IsDBNull(rst.ResultSet.Tables(0).Rows(0)("Approved1_By_ID")) Then
            Me.TASCBO.StatusApproved1ByID = rst.ResultSet.Tables(0).Rows(0)("Approved1_By_ID")
            Me.TASCBO.StatusApproved1Date = rst.ResultSet.Tables(0).Rows(0)("Approved1_Date")
            rst.ResultSet.Tables(0).Rows(0)("Approved1_By_ID") = 1
        Else
            rst.ResultSet.Tables(0).Rows(0)("Approved1_By_ID") = 0
        End If

        If Not IsDBNull(rst.ResultSet.Tables(0).Rows(0)("Approved2_By_ID")) Then
            Me.TASCBO.StatusApproved2ByID = rst.ResultSet.Tables(0).Rows(0)("Approved2_By_ID")
            Me.TASCBO.StatusApproved2Date = rst.ResultSet.Tables(0).Rows(0)("Approved2_Date")
            rst.ResultSet.Tables(0).Rows(0)("Approved2_By_ID") = 1
        Else
            rst.ResultSet.Tables(0).Rows(0)("Approved2_By_ID") = 0
        End If

        If Not IsDBNull(rst.ResultSet.Tables(0).Rows(0)("Approved3_By_ID")) Then
            Me.TASCBO.StatusApproved3ByID = rst.ResultSet.Tables(0).Rows(0)("Approved3_By_ID")
            Me.TASCBO.StatusApproved3Date = rst.ResultSet.Tables(0).Rows(0)("Approved3_Date")
            rst.ResultSet.Tables(0).Rows(0)("Approved3_By_ID") = 1
        Else
            rst.ResultSet.Tables(0).Rows(0)("Approved3_By_ID") = 0
        End If

        If Not IsDBNull(rst.ResultSet.Tables(0).Rows(0)("Approved4_By_ID")) Then
            Me.TASCBO.StatusApproved4ByID = rst.ResultSet.Tables(0).Rows(0)("Approved4_By_ID")
            Me.TASCBO.StatusApproved4Date = rst.ResultSet.Tables(0).Rows(0)("Approved4_Date")
            rst.ResultSet.Tables(0).Rows(0)("Approved4_By_ID") = 1
        Else
            rst.ResultSet.Tables(0).Rows(0)("Approved4_By_ID") = 0
        End If

        If Not IsDBNull(rst.ResultSet.Tables(0).Rows(0)("Approved5_By_ID")) Then
            Me.TASCBO.StatusApproved5ByID = rst.ResultSet.Tables(0).Rows(0)("Approved5_By_ID")
            Me.TASCBO.StatusApproved5Date = rst.ResultSet.Tables(0).Rows(0)("Approved5_Date")
            rst.ResultSet.Tables(0).Rows(0)("Approved5_By_ID") = 1
        Else
            rst.ResultSet.Tables(0).Rows(0)("Approved5_By_ID") = 0
        End If

        If Not IsDBNull(rst.ResultSet.Tables(0).Rows(0)("Approved6_By_ID")) Then
            Me.TASCBO.StatusApproved6ByID = rst.ResultSet.Tables(0).Rows(0)("Approved6_By_ID")
            Me.TASCBO.StatusApproved6Date = rst.ResultSet.Tables(0).Rows(0)("Approved6_Date")
            rst.ResultSet.Tables(0).Rows(0)("Approved6_By_ID") = 1
        Else
            rst.ResultSet.Tables(0).Rows(0)("Approved6_By_ID") = 0
        End If

        If Not IsDBNull(rst.ResultSet.Tables(0).Rows(0)("Approved7_By_ID")) Then
            Me.TASCBO.StatusApproved7ByID = rst.ResultSet.Tables(0).Rows(0)("Approved7_By_ID")
            Me.TASCBO.StatusApproved7Date = rst.ResultSet.Tables(0).Rows(0)("Approved7_Date")
            rst.ResultSet.Tables(0).Rows(0)("Approved7_By_ID") = 1
        Else
            rst.ResultSet.Tables(0).Rows(0)("Approved7_By_ID") = 0
        End If

        'If Not IsDBNull(rst.ResultSet.Tables(0).Rows(0)("Is_Closed")) Then
        '    Me.TASCBO.IsClosed = rst.ResultSet.Tables(0).Rows(0)("Is_Closed")
        '    rst.ResultSet.Tables(0).Rows(0)("Is_Closed") = 1
        'Else
        '    rst.ResultSet.Tables(0).Rows(0)("Is_Closed") = 0
        'End If

        Me.gvForms.Visible = True
        Me.gvForms.DataSource = rst.ResultSet.Tables(0)
        Me.gvForms.DataBind()
        If ViewState("Prefix") = "PR" Or ViewState("Prefix") = "CR" Then
            gvForms.HeaderRow.Cells(2).Text = "Approval 1"
            gvForms.HeaderRow.Cells(3).Text = "Approval 2"
            gvForms.HeaderRow.Cells(4).Text = "Approval 3"
            gvForms.HeaderRow.Cells(5).Text = "Approval 4"
            gvForms.HeaderRow.Cells(6).Text = "Approval 5"
        Else
            gvForms.HeaderRow.Cells(2).Text = "Approval 1"
            gvForms.HeaderRow.Cells(3).Text = "Approval 2"
            gvForms.HeaderRow.Cells(4).Text = "Approval 3"
            gvForms.HeaderRow.Cells(5).Text = "Approval 4"
            gvForms.HeaderRow.Cells(6).Text = "Approval 5"
        End If

        Session("TASCBO") = Me.TASCBO

        For Each row As GridViewRow In Me.gvForms.Rows
            If rst.ResultSet.Tables(0).Rows(0)("Approved1_By_ID") = 0 Then
                CType(row.FindControl("chkApproved1ByID"), CheckBox).Enabled = False
            End If

            If rst.ResultSet.Tables(0).Rows(0)("Approved2_By_ID") = 0 Then
                CType(row.FindControl("chkApproved2ByID"), CheckBox).Enabled = False
            End If

            If rst.ResultSet.Tables(0).Rows(0)("Approved3_By_ID") = 0 Then
                CType(row.FindControl("chkApproved3ByID"), CheckBox).Enabled = False
            End If

            If rst.ResultSet.Tables(0).Rows(0)("Approved4_By_ID") = 0 Then
                CType(row.FindControl("chkApproved4ByID"), CheckBox).Enabled = False
            End If

            If rst.ResultSet.Tables(0).Rows(0)("Approved5_By_ID") = 0 Then
                CType(row.FindControl("chkApproved5ByID"), CheckBox).Enabled = False
            End If

            If rst.ResultSet.Tables(0).Rows(0)("Approved6_By_ID") = 0 Then
                CType(row.FindControl("chkApproved6ByID"), CheckBox).Enabled = False
            End If

            If rst.ResultSet.Tables(0).Rows(0)("Approved7_By_ID") = 0 Then
                CType(row.FindControl("chkApproved7ByID"), CheckBox).Enabled = False
            End If

        Next
    End Sub

    Protected Function IsPosted() As Boolean
        Dim rst As Result

        rst = TASCBO.GetPostStatus(Me.txtTransactionID.Text.Trim, ViewState("Prefix"))

        If rst.IsSuccessful Then
            Return rst.ResultSet.Tables(0).Rows(0)("Is_Posted")
            Exit Function
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            Return False
        End If

    End Function

    Private Sub clearFields()
        txtTransactionID.Text = ""
        txtComments.Text = ""
        Me.btnSave.Visible = False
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
        Master.FindControl("MenuPlaceHolder").Visible = True
        TASCBO = New TransactionsApprovalStatusChangeBusinessObject
        If Not Page.IsPostBack Then
            Me.btnSave.Visible = False
            Session("UserName") = User.Identity.Name
            Dim blnLogin As Boolean = False
            Dim userBO As New LoginBusinessObject()
            Dim rst As Result
            If Session("SecurityUserRights") Is Nothing Then
                rst = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.Security)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("SecurityUserRights") = rst.ResultSet.Tables(0)
                        blnLogin = True
                    Else
                        blnLogin = False
                    End If
                End If
            Else
                blnLogin = True
            End If
            If Not blnLogin Then
                Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
                Exit Sub
            End If

            If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), FormID, "CanPrepare") = False Then
                Me.btnSave.Enabled = False
                If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), FormID, "CanView") = False Then
                    Response.Redirect("../default.aspx", True)
                End If

            Else
                If UtilityMethods.IsRightAllowed(Session("SecurityUserRights"), FormID, "CanApprove1") = True Then
                    ViewState("IsApproveRigths") = True
                Else
                    ViewState("IsApproveRigths") = False
                End If
                Me.btnSave.Enabled = True
            End If

        End If
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        If txtTransactionID.Text.Trim.Length = 0 Then
            Exit Sub
        End If
        fillGVForm()

    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Me.TASCBO = Session("TASCBO")

        For Each row As GridViewRow In Me.gvForms.Rows
            Me.TASCBO.TransactionID = row.Cells(0).Text
            Me.TASCBO.User_ID = User.Identity.Name
            Me.TASCBO.Comment = txtComments.Text.Trim()

            If CType(row.FindControl("chkStatus"), CheckBox).Checked = False Then
                TASCBO.StatusID = 0

            ElseIf CType(row.FindControl("chkStatus"), CheckBox).Checked = True Then
                If ViewState("Prefix") = "RN" Or ViewState("Prefix") = "IN" Then
                    lblError.Text = "Receipt and Issue note cannot be re-activated."
                    Exit Sub
                Else
                    lblError.Text = ""
                    TASCBO.StatusID = 1
                End If

            End If

            If CType(row.FindControl("chkApproved1ByID"), CheckBox).Checked = False Then
                TASCBO.StatusApproved1ByID = ""
                TASCBO.StatusApproved1Date = Nothing
            End If

            If CType(row.FindControl("chkApproved2ByID"), CheckBox).Checked = False Then
                TASCBO.StatusApproved2ByID = ""
                TASCBO.StatusApproved2Date = Nothing
            End If

            If CType(row.FindControl("chkApproved3ByID"), CheckBox).Checked = False Then
                TASCBO.StatusApproved3ByID = ""
                TASCBO.StatusApproved3Date = Nothing
            End If

            If CType(row.FindControl("chkApproved4ByID"), CheckBox).Checked = False Then
                TASCBO.StatusApproved4ByID = ""
                TASCBO.StatusApproved4Date = Nothing
            End If

            If CType(row.FindControl("chkApproved5ByID"), CheckBox).Checked = False Then
                TASCBO.StatusApproved5ByID = ""
                TASCBO.StatusApproved5Date = Nothing
            End If

            If CType(row.FindControl("chkApproved6ByID"), CheckBox).Checked = False Then
                TASCBO.StatusApproved6ByID = ""
                TASCBO.StatusApproved6Date = Nothing
            End If

            If CType(row.FindControl("chkApproved7ByID"), CheckBox).Checked = False Then
                TASCBO.StatusApproved7ByID = ""
                TASCBO.StatusApproved7Date = Nothing
            End If

            If CType(row.FindControl("chkIsClosedByID"), CheckBox).Checked = False Then
                TASCBO.IsClosed = 0
            ElseIf CType(row.FindControl("chkIsClosedByID"), CheckBox).Checked = True Then
                TASCBO.IsClosed = 1
            End If

        Next

        Dim rst As Result = TASCBO.UpdateTransactionsStatusMaster()

        If rst.IsSuccessful Then
            Me.lblError.Text = "The record has been updated successfully."
            Me.gvForms.DataSource = Nothing
            Me.gvForms.DataBind()
            clearFields()
        Else
            Me.lblError.Visible = True
            Me.lblError.Text = rst.Message
            Return
        End If
    End Sub

#End Region

End Class
