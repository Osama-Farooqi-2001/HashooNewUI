Imports System.Data
Imports System.Data.Sql
Imports System.Data.SqlClient
Imports Modules.Common
Imports Security.SecurityBOL

Partial Class FiscalYearSetup
    Inherits System.Web.UI.Page

#Region "Declaration"
    Dim dTable As New DataTable
    Dim _objFiscalYear As FiscalYearBusinessObject
    Dim FormID As Integer = 27
#End Region

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        _objFiscalYear = New FiscalYearBusinessObject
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

            LoadData()
            LoadNewFinancialYear()
        End If
    End Sub

    Public Sub LoadData()
        Me.grdFiscalYearSetup.DataSource = _objFiscalYear.SelectAllRecord()
        Me.grdFiscalYearSetup.DataBind()
    End Sub

    Public Sub LoadNewFinancialYear()
        Dim dt As DataTable = _objFiscalYear.SelectNewFiscalYearRecord
        If dt.Rows.Count > 0 Then
            Me.txtStartDate.Text = CDate(dt(0)("Start_Date")).ToString("dd/MM/yyyy")
            Me.txtEndDate.Text = CDate(dt(0)("End_Date")).ToString("dd/MM/yyyy")
            txtTitle.text = dt(0)("title")
        End If
    End Sub
   
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click

        Dim startDate As Date = DateTime.ParseExact(Me.txtStartDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
        Dim endDate As Date = DateTime.ParseExact(Me.txtEndDate.Text, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture)
        If Now < startDate Then
            Me.lblError.Text = "Error: Start date must be equal or greater than current date!"
            Exit Sub
        End If
        If startDate >= endDate Then
            Me.lblError.Text = "Error: Start date must be less than End date!"
            Exit Sub
        End If

        For Each Row As GridViewRow In grdFiscalYearSetup.Rows
            If Row.Cells(2).Text.Trim = Me.txtStartDate.text Then
                Me.lblError.text = "Error: This Financial year is already exist!"
                Exit Sub
            End If
        Next
        _objFiscalYear.StartDate = startDate
        _objFiscalYear.EndDate = endDate
        _objFiscalYear.Title = Me.txtTitle.text
        _objFiscalYear.CreatedByID = User.Identity.Name
        _objFiscalYear.CreatedDate = Now
        _objFiscalYear.IsActive = True
        _objFiscalYear.UpdateRecord()
        LoadData()
        'LoadNewFinancialYear()
        Alert.Show(String.Concat("Final year ", Me.txtTitle.text, " setup successfully!"))
    End Sub
End Class
