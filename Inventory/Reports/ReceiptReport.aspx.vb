Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.Reporting
Imports CrystalDecisions.CrystalReports
Imports Comstar.Modules.Common
Imports Comstar.Security.SecurityBOL
Imports Comstar.Inventory.InventoryBOL
Imports System.IO

Partial Class Inventory_Reports_ReceiptReport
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
        Dim FooterText = "", Logo1 = "", Logo2 As String = ""
        Try

            Dim reportPath As String = Server.MapPath("ReceiptReport.rpt")
            Dim rst As Result
            rptDocument = New ReportDocument()
            rptDocument.Load(reportPath)
            Dim ReceiptBO As Receipt_Detail = New Receipt_Detail()
            Dim objCompany As New Comstar.HumanResource.HumanResourceBOL.CompanyBusinessObject
            rst = objCompany.Company_Footer(UserProfileInfo.GetProfile.CompanyName)

            Dim dtFooter As System.Data.DataTable
            If rst.IsSuccessful Then
                dtFooter = rst.ResultSet.Tables(0)
                If dtFooter.Rows.Count > 0 Then
                    FooterText = dtFooter.Rows(0)("FooterText")
                    Logo1 = IIf(dtFooter.Rows(0).IsNull("Logo1"), "", dtFooter.Rows(0)("Logo1"))
                    Logo2 = IIf(dtFooter.Rows(0).IsNull("Logo2"), "", dtFooter.Rows(0)("Logo2"))
                    Me.lblerror.Text = ""
                Else
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Company Name in profile is mismatched!"
                    Exit Sub
                End If
            End If
            rst = ReceiptBO.GetReport(Request.QueryString("RSSTransID"))
            If rst.IsSuccessful Then
                If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "Error: The selected Receipt is invalid or cancelled!"
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                End If

                rst.ResultSet.Tables(0).TableName = "SP_RECEIPT_MASTER_GET_REPORT"
                rst.ResultSet.Tables(1).TableName = "SP_RECEIPT_ITEM_DETAIL_GET_REPORT"
                Dim dt As New dsPOReport.COMPANY_LOGODataTable
                Dim row As dsPOReport.COMPANY_LOGORow = dt.NewRow
                row("FooterText") = FooterText
                Dim logoimage As Byte() = Nothing
                If LogoExists(Logo1, logoimage) Then
                    row("Logo1") = logoimage
                Else
                    row.SetLOGO1Null()
                End If
                logoimage = Nothing

                If LogoExists(Logo2, logoimage) Then
                    row("Logo2") = logoimage
                Else
                    row.SetLOGO2Null()
                End If

                dt.Rows.Add(row)
                dt.AcceptChanges()
                rst.ResultSet.Tables.Add(dt)
                rst.ResultSet.Tables(2).TableName = "COMPANY_LOGO"
                rst.ResultSet.AcceptChanges()

                Dim myParams As ParameterFields = New ParameterFields()
                'Start of Set Parameter
                Dim myParam As ParameterField = New ParameterField()
                Dim myDiscreteValue As ParameterDiscreteValue = New ParameterDiscreteValue()
                myParam.ParameterFieldName = "CompanyName"
                myDiscreteValue.Value = UserProfileInfo.GetProfile.CompanyName
                myParam.CurrentValues.Add(myDiscreteValue)
                myParams.Add(myParam)
                'End of Set Parameter

                CRVReport.ParameterFieldInfo = myParams

                rptDocument.SetDataSource(rst.ResultSet)
                Me.CRVReport.ReportSource = rptDocument
                Me.CRVReport.DisplayGroupTree = False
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
