Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.Reporting
Imports CrystalDecisions.CrystalReports
Imports Modules.Common
Imports Security.SecurityBOL
Imports Invoicing.InvoicingBOL
Imports System.Data
Imports Security.SecurityDAL
Imports System.IO


Partial Class SalesTaxInvoiceReport
    Inherits System.Web.UI.Page

    Dim rptDocument As New ReportDocument

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
        ConfigureCrystalReports()
    End Sub

    Private Sub ConfigureCrystalReports()
        Try
            Dim rst As Result
            Dim Logo1 = ""
            Dim reportPath As String = Server.MapPath("SalesTaxInvoiceReport.rpt")
            rptDocument = New ReportDocument()
            rptDocument.Load(reportPath)

            Dim strSalesTaxInvoiceId As String

            strSalesTaxInvoiceId = Request.QueryString("SalesTaxInvoiceID")


            Dim STIBO As New SalesTaxInvoiceBusinessObject()
            Dim objCompany As New Invoicing.InvoicingBOL.SalesTaxInvoiceBusinessObject
            rst = objCompany.Company_Footer(UserProfileInfo.GetProfile.CompanyName)

            Dim dtFooter As System.Data.DataTable
            If rst.IsSuccessful Then
                dtFooter = rst.ResultSet.Tables(0)
                If dtFooter.Rows.Count > 0 Then
                    If Not String.IsNullOrEmpty(dtFooter.Rows(0)("Logo1")) Then
                        If (File.Exists(Server.MapPath(ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & dtFooter.Rows(0)("Logo1")))) Then
                            Logo1 = ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & dtFooter.Rows(0)("Logo1")
                        Else
                            Logo1 = ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & "default.png"
                        End If
                    Else
                        Logo1 = ConfigurationManager.AppSettings("SupplierLogoImage").ToString() & "default.png"
                    End If

                    ''FooterText = dtFooter.Rows(0)("FooterText")
                    Logo1 = IIf(dtFooter.Rows(0).IsNull("Logo1"), "", dtFooter.Rows(0)("Logo1"))
                    ''Logo2 = IIf(dtFooter.Rows(0).IsNull("Logo2"), "", dtFooter.Rows(0)("Logo2"))
                    'Me.lblerror.Text = ""
                Else
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Company Name in profile is mismatched!"
                    Exit Sub
                End If
            End If
            ''Dim rst As Result = STIBO.GetSTIReport(Session("STIFromTransactionID"), Session("STIToTransactionID"))
            rst = STIBO.GetSTIReport(strSalesTaxInvoiceId, strSalesTaxInvoiceId)

            If rst.IsSuccessful Then
                If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "No data found!"
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                End If

                rst.ResultSet.Tables(0).TableName = "SP_SALES_TAX_INVOICE_MASTER_GET_REPORT"
                rst.ResultSet.Tables(1).TableName = "SP_SALES_TAX_INVOICE_SOURCE_DETAIL_GET_REPORT"
                rst.ResultSet.Tables(2).TableName = "SP_SALES_TAX_INVOICE_ITEM_DETAIL_GET_REPORT"
                rst.ResultSet.Tables(3).TableName = "SP_SALES_TAX_INVOICE_PAYMENT_TERMS_DETAIL_GET_REPORT"

                Dim dt As New dsSalesTaxInvoiceReport.SUPPLIER_LOGODataTable
                'dsRECEIPTReport.SUPPLIER_LOGODataTable()
                Dim row As dsSalesTaxInvoiceReport.SUPPLIER_LOGORow = dt.NewRow
                ''dsRECEIPTReport.SUPPLIER_LOGORow()
                'row("FooterText") = FooterText
                Dim logoimage As Byte() = Nothing
                Dim check As Boolean = LogoExists(Logo1, logoimage)
                If check Then
                    row("LOGO1") = logoimage
                Else
                    row.SetLOGO1Null()
                End If
                'If LogoExists(Logo1, logoimage) Then
                '    row("LOGO1") = logoimage
                'Else
                '    row.SetLOGO1Null()
                'End If
                'logoimage = Nothing

                dt.Rows.Add(row)
                dt.AcceptChanges()
                rst.ResultSet.Tables.Add(dt)
                rst.ResultSet.Tables(4).TableName = "SUPPLIER_LOGO"
                rst.ResultSet.AcceptChanges()

                Dim myParams As ParameterFields = New ParameterFields()
                'Start of Set Parameter
                Dim myParam As ParameterField = New ParameterField()
                Dim myDiscreteValue As ParameterDiscreteValue = New ParameterDiscreteValue()
                myParam.ParameterFieldName = "Supplier_ID"
                myDiscreteValue.Value = GetSupplierID(Request.QueryString("SalesTaxInvoiceID"))
                myParam.CurrentValues.Add(myDiscreteValue)
                myParams.Add(myParam)
                'End of Set Parameter

                CRVReport.ParameterFieldInfo = myParams
                rptDocument.SetDataSource(rst.ResultSet)
                Me.CRVReport.ReportSource = rptDocument

                'Dim pfs As ParameterFields = Me.CRVReport.ParameterFieldInfo
                'Dim pdv, pdvINote As New ParameterDiscreteValue
                'Dim InvoiceNote As String = Session("STIInvoiceNote")
                'pdv.Value = InvoiceNote
                'Dim pf As ParameterField = pfs("InvoiceNote")
                'pf.CurrentValues.Add(pdv)

                ' Me.CRVReport.DisplayGroupTree = False
                CRVReport.ToolPanelView = CrystalDecisions.Web.ToolPanelViewType.None
                'Me.CRVReport.GroupTreeStyle.Dispose()



                Me.lblerror.Text = ""
            Else
                Me.lblerror.Visible = True
                Me.lblerror.Text = rst.Message
            End If

        Catch ex As Exception
            Me.lblerror.Text = ex.ToString
        End Try
    End Sub

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Me.rptDocument.Close()
        Me.rptDocument.Dispose()
    End Sub

    Private Function GetSupplierID(ByVal Transaction_ID As String) As String
        Dim Supplier_ID As String
        Dim ds As DataSet
        Dim cls As clsSetup
        cls = New clsSetup
        ds = cls.Query("select Customer_ID from SALES_TAX_INVOICE_MASTER where Sales_Tax_Invoice_ID = '" & Transaction_ID & "'")
        Supplier_ID = ds.Tables(0).Rows(0)(0).ToString()
        Return Supplier_ID
    End Function

    Function LogoExists(ByVal Logofile As String, ByRef LogoImage As Byte()) As Boolean
        If Logofile = String.Empty Then
            Return False
        Else
            If My.Computer.FileSystem.FileExists(Server.MapPath(String.Concat("~/", Logofile))) Then
                Dim fs As New FileStream(Server.MapPath(String.Concat("~/", Logofile)), FileMode.Open, FileAccess.Read)
                Dim br As New BinaryReader(fs)
                LogoImage = br.ReadBytes(br.BaseStream.Length)

                br = Nothing
                fs.Close()
                fs = Nothing
            Else
                Return False
            End If
        End If
        Return True
    End Function
End Class
