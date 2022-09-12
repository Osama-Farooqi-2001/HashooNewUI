Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.Reporting
Imports CrystalDecisions.CrystalReports
Imports Modules.Common
Imports Procurement.ProcurementBOL
Imports System.IO

Partial Class PurchaseOrderReport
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
        Dim hideSupplierFields As Boolean = False

        Dim rst As Result
        Dim FooterText = "", Logo1 = "", Logo2 As String = ""
        Try

            Dim reportPath As String

            reportPath = Server.MapPath("PurchaseOrderReport3.rpt")
            rptDocument = New ReportDocument()
            rptDocument.Load(reportPath)

            Dim POID As String
            Dim forSP As String
            POID = Request.QueryString("POTransID")
            'for supplier
            forSP = Request.QueryString("forSP")
            If Not String.IsNullOrEmpty(forSP) And forSP = "1" Then
                hideSupplierFields = True
            End If


            Dim POBO As PurchaseOrderBusinessObject = New PurchaseOrderBusinessObject()
            Dim objCompany As New Procurement.ProcurementBOL.PurchaseOrderReportBusinessObject
            rst = objCompany.Company_Footer(UserProfileInfo.GetProfile.CompanyName)

            Dim dtFooter As System.Data.DataTable
            If rst.IsSuccessful Then
                dtFooter = rst.ResultSet.Tables(0)
                If dtFooter.Rows.Count > 0 Then
                    'FooterText = dtFooter.Rows(0)("FooterText")
                    Logo1 = IIf(dtFooter.Rows(0).IsNull("Logo1"), "", dtFooter.Rows(0)("Logo1"))
                    'Logo2 = IIf(dtFooter.Rows(0).IsNull("Logo2"), "", dtFooter.Rows(0)("Logo2"))
                    Me.lblerror.Text = ""
                Else
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Company Name in profile is mismatched!"
                    Exit Sub
                End If
            End If

            rst = POBO.GetPOReport(POID)

            If rst.IsSuccessful Then
                If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Error: The selected PO is invalid or cancelled!"
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                End If

                rst.ResultSet.Tables(0).TableName = "SP_PURCHASE_ORDER_MASTER_GET_REPORT"
                rst.ResultSet.Tables(1).TableName = "SP_PURCHASE_ORDER_SOURCE_DETAIL_GET_REPORT"
                rst.ResultSet.Tables(2).TableName = "SP_PURCHASE_ORDER_ITEM_DETAIL_GET_REPORT"
                rst.ResultSet.Tables(3).TableName = "SP_PURCHASE_ORDER_OUTSOURCE_SERVICE_DETAIL_GET_REPORT"
                rst.ResultSet.Tables(4).TableName = "SP_PURCHASE_ORDER_PAYMENT_TERMS_DETAIL_GET_REPORT"
                rst.ResultSet.Tables(5).TableName = "SP_PURCHASE_ORDER_PAYMENT_TERMS_GET_REPORT"
                rst.ResultSet.Tables(6).TableName = "SP_PURCHASE_ORDER_SPECIAL_PAYMENT_TERMS_GET_REPORT"

                Dim dt As New Procurement.ProcurementBOL.dsPOReport.BuyeLogoDataTable
                Dim row As dsPOReport.BuyeLogoRow = dt.NewRow

                Dim logoimage As Byte() = Nothing
                If LogoExists(Logo1, logoimage) Then
                    row("LOGO1") = logoimage
                Else
                    row.SetLogo1Null()
                End If

                dt.Rows.Add(row)
                dt.AcceptChanges()
                rst.ResultSet.Tables.Add(dt)
                rst.ResultSet.Tables(7).TableName = "BuyeLogo"
                rst.ResultSet.AcceptChanges()

                'Dim myParams As ParameterFields = New ParameterFields()
                ''Start of Set Parameter
                'Dim myParam As ParameterField = New ParameterField()
                'Dim myDiscreteValue As ParameterDiscreteValue = New ParameterDiscreteValue()
                'myParam.ParameterFieldName = "Company_Name"
                'myDiscreteValue.Value = UserProfileInfo.GetProfile.CompanyName
                'myParam.CurrentValues.Add(myDiscreteValue)
                'myParams.Add(myParam)
                ''End of Set Parameter

                'Me.CRVPOReport.ParameterFieldInfo = myParams


                'HA code to hide 2 field dynamically

                Dim myParams As ParameterFields = New ParameterFields()
                'Start of Set Parameter
                Dim myParam As ParameterField = New ParameterField()
                Dim myDiscreteValue As ParameterDiscreteValue = New ParameterDiscreteValue()
                myParam.ParameterFieldName = "hideSupplierFields"
                myDiscreteValue.Value = hideSupplierFields
                myParam.CurrentValues.Add(myDiscreteValue)
                myParams.Add(myParam)
                'End of Set Parameter

                Me.CRVPOReport.ParameterFieldInfo = myParams


                rptDocument.SetDataSource(rst.ResultSet)
                Me.CRVPOReport.ReportSource = rptDocument
                '  CRVPOReport.DataBind()
                CRVPOReport.ToolPanelView = CrystalDecisions.Web.ToolPanelViewType.None

                ''CRVPOReport.RefreshReport()
                Me.lblerror.Text = ""
            Else
                Me.lblerror.Text = rst.Message
                Me.lblerror.Visible = True
            End If

        Catch ex As Exception
            Me.lblerror.Text = ex.ToString
        End Try
    End Sub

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

    Protected Sub Page_Unload(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Unload
        Me.rptDocument.Close()
        Me.rptDocument.Dispose()
    End Sub

End Class
