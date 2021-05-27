Imports Modules.Common
Imports System.Data
Imports System.Data.SqlClient
Imports Procurement.ProcurementBOL
Imports Security.SecurityBOL

Imports Security.SecurityDAL

Partial Class SetupOutsourceService
    Inherits System.Web.UI.Page

#Region "Declarations"
    Private OutsourceServiceBO As OutsourceServiceBusinessObject
    Private _cls As clsSetup
    Dim FormID As Integer = 66
#End Region

#Region "Procedure"

    Public Sub fillGV()
        Dim rst As Result = OutsourceServiceBO.GetMasterData()

        If rst.IsSuccessful Then
            Me.gv.Visible = True
            Me.gv.DataSource = rst.ResultSet.Tables(0)
            Me.gv.Columns(3).Visible = False

            Me.gv.DataBind()

            Me.lblError.Text = ""
        Else
            Me.lblError.Text = rst.Message
        End If

    End Sub

    Private Sub fillddlExpenditureType()
        Dim _myTable As DataTable
        _cls = New clsSetup
        _myTable = _cls.QueryTable("SELECT Expenditure_Type_ID, Expenditure_Type_Name FROM SETUP_Expenditure_Type ORDER BY Expenditure_Type_Name")

        Me.ddlExpenditureType.DataSource = _myTable
        Me.ddlExpenditureType.DataTextField = "Expenditure_Type_Name"
        Me.ddlExpenditureType.DataValueField = "Expenditure_Type_ID"
        Me.ddlExpenditureType.DataBind()

    End Sub

    Private Sub ClearFields()
        Me.txtOutsourceServiceID.Text = ""
        Me.txtOutsourceServiceName.Text = ""
        Me.lblError.Text = ""

        Me.rfvOutsourceServiceID.Enabled = False
        Me.revOutsourceServiceID.Enabled = False
        Me.rfvOutsourceServiceName.Enabled = False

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

        'Master.FindControl("MenuPlaceHolder").Visible = True
        OutsourceServiceBO = New OutsourceServiceBusinessObject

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

            fillddlExpenditureType()
            ClearFields()
            fillGV()
        End If
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim rst As Result
        Try

            If Me.txtOutsourceServiceID.Text = "" Then
                'insert record
                Me.rfvOutsourceServiceName.Enabled = True
                Me.rfvOutsourceServiceID.Enabled = False
                Me.revOutsourceServiceID.Enabled = False

                Page.Validate()
                If Page.IsValid = True Then

                    Dim _dt As Result
                    '_dt = _cls.QueryTable("select Outsource_Service_Name from SETUP_OUTSOURCE_SERVICE_MASTER where lower(Outsource_Service_Name) = '" & Me.txtOutsourceServiceName.Text & "'")
                    'If (_dt.Rows.Count > 0) Then
                    '    lblError.Text = "Outsource Service already exists!"
                    '    Exit Sub
                    'End If

                    _dt = OutsourceServiceBO.GetOutSourceService(txtOutsourceServiceName.Text)
                    If (_dt.ResultSet().Tables(0).Rows.Count > 0) Then
                        lblError.Text = "Outsource Service already exists!"
                        Exit Sub
                    End If

                    OutsourceServiceBO.Outsource_Service_Name = Me.txtOutsourceServiceName.Text
                    OutsourceServiceBO.Expenditure_Type_ID = ddlExpenditureType.SelectedValue
                    rst = OutsourceServiceBO.InsertMasterRecord()

                    If rst.IsSuccessful Then
                        Web.UI.ScriptManager.RegisterStartupScript(Me.UpdatePanel5, Me.GetType(), "click", "alert('The record has been saved successfully!')", True)
                        Me.lblError.Text = ""
                        Me.ClearFields()
                        Me.fillGV()
                    Else
                        Me.lblError.Visible = True
                        Me.lblError.Text = rst.Message
                    End If
                End If

            ElseIf Not Me.txtOutsourceServiceID.Text = "" Then
                ' update record

                Me.rfvOutsourceServiceName.Enabled = True
                Me.rfvOutsourceServiceID.Enabled = True
                Me.revOutsourceServiceID.Enabled = True

                Page.Validate()
                If Page.IsValid = True Then
                    OutsourceServiceBO.Outsource_Service_ID = Me.txtOutsourceServiceID.Text
                    OutsourceServiceBO.Outsource_Service_Name = Me.txtOutsourceServiceName.Text
                    OutsourceServiceBO.Expenditure_Type_ID = ddlExpenditureType.SelectedValue
                    rst = OutsourceServiceBO.UpdateMasterRecord()

                    If rst.IsSuccessful Then
                        'Response.Write("<Script Language=JavaScript>alert('The record has been saved!')</Script>")
                        Web.UI.ScriptManager.RegisterStartupScript(Me.UpdatePanel5, Me.GetType(), "click", "alert('The record has been saved successfully!')", True)

                        Me.lblError.Text = ""
                        Me.ClearFields()
                        Me.fillGV()
                    Else
                        Me.lblError.Visible = True
                        Me.lblError.Text = rst.Message
                    End If
                End If
            End If
        Catch ex As Exception
            Me.lblError.Visible = True
            Me.lblError.Text = ex.ToString
        End Try

    End Sub

    Protected Sub gv_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gv.SelectedIndexChanged

        Dim row As GridViewRow = gv.SelectedRow
        Me.txtOutsourceServiceID.Text = row.Cells(1).Text
        Me.txtOutsourceServiceName.Text = row.Cells(2).Text
        ''Me.gv.Columns(3).Visible = True
        ''Me.ddlExpenditureType.SelectedValue = row.Cells(3).Text
        ''Me.gv.Columns(3).Visible = False
        Me.ddlExpenditureType.SelectedItem.Text = row.Cells(4).Text

    End Sub

    Protected Sub btnReset_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReset.Click
        Me.ClearFields()
    End Sub

#End Region

End Class
