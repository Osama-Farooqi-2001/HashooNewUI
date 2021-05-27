Imports Modules.Common
Imports Security.SecurityBOL
Imports System.Data
Imports System.Data.SqlClient
Imports Invoicing.InvoicingBOL

Partial Class SalesTaxInvoiceReportParam
    Inherits System.Web.UI.Page

#Region "Declaration"
    Dim SalesTaxInvoiceReportID As Integer = 120
    Private SalesTaxInvoiceBO As SalesTaxInvoiceBusinessObject
#End Region

#Region "Events"

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        SalesTaxInvoiceBO = New SalesTaxInvoiceBusinessObject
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
            If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), SalesTaxInvoiceReportID, "CanView") = False Then
                Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
            End If

            Me.txtInvoiceNote.Text = "The below supplies are charged to sales tax at Zero rate under SRO 549 (1) / 2008 Date June 11, 2008; therefore, you are requested to please do not withhold any Sales Tax."

        End If
    End Sub

    Protected Sub btnView_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnView.Click
        Dim rnd As New Random()

        Session("STIFromTransactionID") = Me.txtFromTransactionID.Text.Trim
        Session("STIToTransactionID") = IIf(Me.txtToTransactionID.Text.Trim = "", Me.txtFromTransactionID.Text.Trim, Me.txtToTransactionID.Text.Trim)
        Session("STIInvoiceNote") = Me.txtInvoiceNote.Text.Trim

        Web.UI.ScriptManager.RegisterStartupScript(UpdatePanel2, Me.GetType(), "click", "window.open('SalesTaxInvoiceReport.aspx','','resizable=yes,scrollbars,status=yes')", True)

    End Sub
#End Region
End Class
