Imports Modules.Common
Imports System.Data
Imports System.Data.SqlClient
Imports Invoicing.InvoicingBOL
Imports Security.SecurityBOL
Imports System.IO
Imports System.Collections
Imports System.Net
'Imports iTextSharp.text
'Imports iTextSharp.text.pdf
'Imports iTextSharp.text.html
'Imports iTextSharp.text.html.simpleparser
'Imports System.Text

Partial Class SalesTaxInvoiceItemTaxReport
    Inherits System.Web.UI.Page

#Region "Declaration"
    Dim SalesTaxInvoiceItemTaxReportID As Integer = 155
    Private SalesTaxInvoiceBO As SalesTaxInvoiceBusinessObject
#End Region

#Region "Procedure"

    Public Sub fillGVList()

        Dim sDate, eDate As String
        If Me.txtFromDate.Text.Trim() <> String.Empty Then
            Try
                sDate = DateTime.Parse(UtilityMethods.GetMDYFormat(Me.txtFromDate.Text))

            Catch ex As Exception
                Me.lblerror.Text = "Invalid From Date format!"
                Me.lblerror.Visible = True
                Return

            End Try
        End If
        If Me.txtToDate.Text.Trim() <> String.Empty Then
            Try
                eDate = DateTime.Parse(UtilityMethods.GetMDYFormat(Me.txtToDate.Text))
            Catch ex As Exception
                Me.lblerror.Text = "Invalid To Date format!"
                Me.lblerror.Visible = True
                Return
            End Try
        End If

        Dim rst As Result = SalesTaxInvoiceBO.GetSTIItemTaxReport(sDate, eDate)

        If rst.IsSuccessful Then
            If rst.ResultSet.Tables(0).Rows.Count > 0 Then

                Me.gvList.Visible = True
                Me.gvList.DataSource = rst.ResultSet.Tables(0)
                Me.gvList.DataBind()
                Me.lblerror.Text = ""
            Else
                Me.lblerror.Visible = True
                Me.gvList.Visible = False
                Me.lblerror.Text = "No Record Found!"
            End If
        Else
            Me.lblerror.Visible = True
            Me.lblerror.Text = rst.Message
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
            If UtilityMethods.IsRightAllowed(Session("InvoicingUserRights"), SalesTaxInvoiceItemTaxReportID, "CanView") = False Then
                Response.Write("<Script Language=JavaScript>alert('You are not allowed to access the page!')</Script>")
                Response.Write("<Script Language=JavaScript>parent.location.href='../default.aspx'</Script>")
            End If

        End If

    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Me.fillGVList()
    End Sub

    Protected Sub gvList_PreRender(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvList.PreRender
        GridViewDecorator.MergeRows(gvList, "1,2,3")
    End Sub

    Public Class GridViewDecorator
        Public Shared Sub MergeRows(ByVal gridView As GridView, ByVal colum As String)
            For rowIndex As Integer = gridView.Rows.Count - 2 To 0 Step -1
                Dim arr() As String = colum.Split(",")

                For i As Integer = 0 To arr.Length - 1
                    Dim row As GridViewRow = gridView.Rows(rowIndex)
                    Dim previousRow As GridViewRow = gridView.Rows(rowIndex + 1)

                    If row.Cells(i).Text = previousRow.Cells(i).Text Then
                        If row.Cells(1).Text = previousRow.Cells(1).Text Then

                            If previousRow.Cells(i).RowSpan < 2 Then
                                row.Cells(i).RowSpan = 2
                            Else
                                row.Cells(i).RowSpan = previousRow.Cells(i).RowSpan + 1
                            End If
                            previousRow.Cells(i).Visible = False
                        End If
                    End If
                Next
            Next
        End Sub
    End Class

    Protected Sub btnExport_Click(ByVal sender As Object, ByVal e As System.EventArgs)

        Response.AddHeader("content-disposition", "attachment;filename=FileName.xls")
        Response.Charset = String.Empty
        Response.ContentType = "application/vnd.xls"
        Dim sw As System.IO.StringWriter = New System.IO.StringWriter()
        Dim hw As System.Web.UI.HtmlTextWriter = New HtmlTextWriter(sw)
        gvList.RenderControl(hw)
        Response.Write(sw.ToString())
        Response.End()

        ''Response.ContentType = "application/pdf"
        ''Response.AddHeader("content-disposition", "attachment;filename=Countryllist.pdf")
        ''Response.Cache.SetCacheability(HttpCacheability.NoCache)
        ''Dim sw As New StringWriter()
        ''Dim hw As New HtmlTextWriter(sw)
        ''gvList.RenderControl(hw)
        ''Dim sr As New StringReader(sw.ToString())
        ''Dim pdfDoc As New Document(pageSize.A4, 10.0F, 10.0F, 10.0F, 0.0F)
        ''Dim htmlparser As New HTMLWorker(pdfDoc)
        ''PdfWriter.GetInstance(pdfDoc, Response.OutputStream)
        ''pdfDoc.Open()
        ''htmlparser.Parse(sr)
        ''pdfDoc.Close()
        ''Response.Write(pdfDoc)
        ''Response.[End]()

    End Sub

    Public Overrides Sub VerifyRenderingInServerForm(ByVal control As Control)
        ' Verifies that the control is rendered 
    End Sub

#End Region
End Class
