Imports Modules.Common
Imports Security.SecurityBOL
Imports System.Data
Imports System.Data.SqlClient
Imports Invoicing.InvoicingBOL

Partial Class UserActivityReport
    Inherits System.Web.UI.Page

#Region "Declaration"
    Dim UserActivityReportID As Integer = 107
    Private Const pageSize As Integer = 20

#End Region

#Region "Procedure"

    Public Sub LoadStartupData()

        ''Dim rst As Result = UserActivityReportBO.GetUserActivityStartUpData()

        ''If rst.IsSuccessful Then

        ''    Me.ddlUserID.DataSource = rst.ResultSet.Tables(0)
        ''    Me.ddlUserID.DataTextField = "User_ID"
        ''    Me.ddlUserID.DataBind()
        ''    Me.ddlUserID.Items.Insert(0, New ListItem("All", ""))

        ''    Me.ddlActivityType.DataSource = rst.ResultSet.Tables(1)
        ''    Me.ddlActivityType.DataTextField = "Activity_Type"
        ''    Me.ddlActivityType.DataBind()
        ''    Me.ddlActivityType.Items.Insert(0, New ListItem("All", ""))

        ''    Me.ddlForms.DataSource = rst.ResultSet.Tables(2)
        ''    Me.ddlForms.DataValueField = "Form_ID"
        ''    Me.ddlForms.DataTextField = "Form_Name"
        ''    Me.ddlForms.DataBind()


        ''    Me.lblerror.Visible = False
        ''    Me.lblerror.Text = ""
        ''Else
        ''    Me.lblerror.Visible = True
        ''    Me.lblerror.Text = rst.Message
        ''    Return
        ''End If
    End Sub

    Public Sub fillGVList()

        ''Dim sDate, eDate As String
        ''If Me.txtFromDate.Text.Trim() <> String.Empty Then
        ''    Try
        ''        sDate = DateTime.Parse(UtilityMethods.GetMDYFormat(Me.txtFromDate.Text))

        ''    Catch ex As Exception
        ''        Me.lblerror.Text = "Invalid From Date format!"
        ''        Me.lblerror.Visible = True
        ''        Return

        ''    End Try
        ''End If
        ''If Me.txtToDate.Text.Trim() <> String.Empty Then
        ''    Try
        ''        eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(Me.txtToDate.Text))
        ''    Catch ex As Exception
        ''        Me.lblerror.Text = "Invalid To Date format!"
        ''        Me.lblerror.Visible = True
        ''        Return
        ''    End Try
        ''End If
        ''Me.lblerror.Visible = True

        ''Page.Validate()
        ''If Page.IsValid Then

        ''    Dim rst As Result = UserActivityReportBO.GetUserActivityReport(ViewState("startRowIndex"), pageSize, Me.ddlUserID.SelectedItem.ToString, Me.ddlActivityType.SelectedItem.ToString, Me.txtTransactionID.Text.Trim, Me.ddlForms.SelectedValue, sDate, eDate)

        ''    If rst.IsSuccessful Then
        ''        btnFirst.Visible = True
        ''        btnPrevious.Visible = True
        ''        btnNext.Visible = True
        ''        btnLast.Visible = True
        ''        lblCurrentPage.Visible = True
        ''        lbltotalPages.Visible = True
        ''        lblPageText1.Visible = True
        ''        lblPageText2.Visible = True

        ''        ViewState("TotalRows") = rst.ResultSet.Tables(1).Rows(0)(0)
        ''        rst.ResultSet.Tables(1).Rows.Clear()

        ''        If ViewState("currentPageNumber") = 0 Then
        ''            ViewState("currentPageNumber") = 1
        ''        End If
        ''        setPages()

        ''        Me.gvList.Visible = True
        ''        Me.gvList.DataSource = rst.ResultSet.Tables(0)
        ''        Me.gvList.DataBind()

        ''        Me.lblerror.Visible = False
        ''        Me.lblerror.Text = ""
        ''    Else
        ''        Me.lblerror.Visible = True
        ''        Me.lblerror.Text = rst.Message
        ''    End If

        ''End If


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


        If Not Page.IsPostBack Then



            Session("UserName") = User.Identity.Name
            If Session("InvoicingUserRights") Is Nothing Then
                Dim userBO As New LoginBusinessObject()
                Dim rst As Result = userBO.GetUserRights(User.Identity.Name, Modules.Common.Modules.Invoicing)
                If rst.IsSuccessful Then
                    If rst.ResultSet.Tables(0).Rows.Count > 0 Then
                        Session("InvoicingUserRights") = rst.ResultSet.Tables(0)
                        Session("UserName") = rst.ResultSet.Tables(1).Rows(0)(0)
                    Else
                        Alert.Show("You aren't allowed to access the page!")
                        Response.Redirect("../default.aspx", True)
                    End If
                End If
            End If
            'If Application("DSFinancialDateWSS") Is Nothing = False Then
            '    Dim _dtTemp As DataTable = CType(Application("DSFinancialDateWSS"), DataTable)
            '    If System.DateTime.Today.ToShortDateString() > CDate(_dtTemp.Rows(0)("End_Date")) Then
            '        Response.Write("<Script Language=JavaScript>alert('New transaction is not allowed, because financial year has already ended! Please contact Administrator to setup new fiscal year.')</Script>")
            '        Response.Write("<Script Language=JavaScript>window.location.href='/PMS/default.aspx'</Script>")
            '    End If
            'Else
            '    Response.Write("<Script Language=JavaScript>alert('No record found of Financial Year Date in System Setup!')</Script>")
            '    Response.Write("<Script Language=JavaScript>window.location.href='/PMS/default.aspx'</Script>")
            'End If

            If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), UserActivityReportID, "CanView") = False Then
                Response.Write("<Script Language=JavaScript>alert('You aren't allowed to access the page!')</Script>")
                Response.Write("<Script Language=JavaScript>parent.location.href='../Default.aspx'</Script>")
            End If

            ''If UtilityMethods.IsRightAllowed(Session("UserRights"), PHFormID, "CanPrepare") Then
            ''    Me.btnCreatePH.Enabled = True
            ''    Me.btnCreateLink.Enabled = True
            ''Else
            ''    Me.btnCreatePH.Enabled = False
            ''    Me.btnCreateLink.Enabled = False
            ''End If

            ViewState("startRowIndex") = 0
            ViewState("currentPageNumber") = 0

            Me.LoadStartupData()
            '' Me.fillGVPHList()

        End If
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        ViewState("startRowIndex") = 0
        ViewState("currentPageNumber") = 0

        Me.fillGVList()

    End Sub

    Protected Sub ChangePage(ByVal sender As Object, ByVal e As CommandEventArgs)

        Select Case e.CommandName

            Case "First"
                ViewState("currentPageNumber") = 1
                ViewState("startRowIndex") = 0

            Case "Previous"
                ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) - 1
                ViewState("startRowIndex") = CType(ViewState("startRowIndex"), Integer) - pageSize

            Case "Next"
                ViewState("currentPageNumber") = Int32.Parse(lblCurrentPage.Text) + 1
                ViewState("startRowIndex") = CType(ViewState("startRowIndex"), Integer) + pageSize

            Case "Last"
                ViewState("startRowIndex") = pageSize * (lbltotalPages.Text - 1)
                ViewState("currentPageNumber") = lbltotalPages.Text
        End Select

        ''   Me.fillGVPHList()

    End Sub

    Private Function CalculateTotalPages(ByVal totalrows As Double) As Integer
        Return (Math.Ceiling(totalrows / pageSize))
    End Function

    Private Sub setPages()
        lbltotalPages.Text = ""
        lblCurrentPage.Text = ""
        Try
            lbltotalPages.Text = CalculateTotalPages(ViewState("TotalRows")).ToString()
            lblCurrentPage.Text = IIf(ViewState("currentPageNumber") Is Nothing, "0", ViewState("currentPageNumber").ToString())

            If lblCurrentPage.Text = 0 Or lbltotalPages.Text = 0 Then
                Me.btnPrevious.Enabled = False
                Me.btnFirst.Enabled = False
                Me.btnNext.Enabled = False
                Me.btnLast.Enabled = False
            Else
                If ViewState("currentPageNumber") = 1 Then
                    Me.btnPrevious.Enabled = False
                    Me.btnFirst.Enabled = False

                    If Integer.Parse(lbltotalPages.Text) > 0 Then
                        Me.btnNext.Enabled = True
                        Me.btnLast.Enabled = True
                    Else
                        Me.btnNext.Enabled = False
                        Me.btnLast.Enabled = False
                    End If
                Else
                    btnPrevious.Enabled = True
                    btnFirst.Enabled = True

                End If

                If ViewState("currentPageNumber") = Integer.Parse(lbltotalPages.Text) Then
                    btnNext.Enabled = False
                    btnLast.Enabled = False
                Else
                    btnNext.Enabled = True
                    btnLast.Enabled = True
                End If
            End If
        Catch ex As Exception
            lblerror.Text = ex.ToString
        End Try
    End Sub

#End Region

End Class
