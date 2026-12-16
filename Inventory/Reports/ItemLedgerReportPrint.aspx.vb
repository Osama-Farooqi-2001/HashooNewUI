Imports System.Data
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.Reporting
Imports CrystalDecisions.CrystalReports
Imports Modules.Common

Imports System.IO
Imports Security.SecurityDAL
Imports Inventory.InventoryBOL
Partial Class Inventory_Reports_ItemLedgerReportPrint
    Inherits System.Web.UI.Page

    Dim rptDocument As New ReportDocument
    Private _cls As Inventory.InventoryBOL.clsSetup

    Protected Sub Page_Init(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Init
        If Not User.Identity.IsAuthenticated Then
            FormsAuthentication.RedirectToLoginPage()
            Response.End()
        End If
        ConfigureCrystalReports()
    End Sub

    Private Sub ConfigureCrystalReports()
        Dim _myDs As New DataSet
        Dim _dsStatus As New DataSet
        Dim _fromDate() As String = Nothing
        Dim _toDate() As String = Nothing

        Dim status, statustext, nature, naturetext, warehouse, warehousetext, fromdate, todate, itemfrom, itemfromtext, itemto, itemtotext, Property_ID As String
        status = Request("status")
        statustext = Request("statustext")

        nature = Request("nature")
        naturetext = Request("naturetext")

        warehouse = Request("warehouse")
        warehousetext = Request("warehousetext")

        fromdate = Request("fromdate")
        todate = Request("todate")

        itemfrom = Request("itemfrom")
        itemfromtext = Request("itemfromtext")

        itemto = Request("itemto")
        itemtotext = Request("itemtotext")

        Property_ID = Request("PropertyID")

        If String.IsNullOrEmpty(itemto.Trim) Then
            itemto = itemfrom
            itemtotext = itemfromtext
        End If

        If fromdate.Length = 10 Then
            _fromDate = fromdate.Split("/")
            _fromDate(0) = _fromDate(2) & "-" & _fromDate(1) & "-" & _fromDate(0)
        End If
        If todate.Length = 10 Then
            _toDate = todate.Split("/")
            _toDate(0) = _toDate(2) & "-" & _toDate(1) & "-" & _toDate(0)
        End If


        Dim FooterText = "", Logo1 = "", Logo2 As String = ""
        Try
            Dim reportPath As String = Server.MapPath("ItemLedgerReportPrint.rpt")
            Dim rst As Result
            rptDocument = New ReportDocument()
            rptDocument.Load(reportPath)
            Dim objCompany As New HumanResource.HumanResourceBOL.CompanyBusinessObject
            rst = objCompany.Company_Footer(UserProfileInfo.GetProfile.CompanyName)

            Dim dtFooter As System.Data.DataTable
            If rst.IsSuccessful Then
                dtFooter = rst.ResultSet.Tables(0)
                'If dtFooter.Rows.Count > 0 Then
                '    FooterText = dtFooter.Rows(0)("FooterText")
                '    Logo1 = IIf(dtFooter.Rows(0).IsNull("Logo1"), "", dtFooter.Rows(0)("Logo1"))
                '    Logo2 = IIf(dtFooter.Rows(0).IsNull("Logo2"), "", dtFooter.Rows(0)("Logo2"))
                '    Me.lblerror.Text = ""
                'Else
                '    Me.lblerror.Visible = True
                '    Me.lblerror.Text = "Company Name in profile is mismatched!"
                '    Exit Sub
                'End If
            End If
            Dim result As Result
            Dim param As New ArrayList
            Dim paramValues As New ArrayList
            param.Add("ItemIdFrom")
            paramValues.Add(itemfrom)
            param.Add("ItemIdTo")
            paramValues.Add(itemto)
            param.Add("NatureId")
            paramValues.Add(nature)
            param.Add("StatusId")
            paramValues.Add(status)
            param.Add("WarehouseId")
            paramValues.Add(warehouse)
            param.Add("DateFrom")
            paramValues.Add(_fromDate(0))
            param.Add("DateTo")
            paramValues.Add(_toDate(0))
            param.Add("PropertyID")
            paramValues.Add(Property_ID)

            _cls = New Inventory.InventoryBOL.clsSetup
            rst = _cls.FillResultDataSet("SP_ITEM_LEDGER_REPORT_Test", param, paramValues)

            If rst.IsSuccessful Then
                If rst.ResultSet.Tables(0).Rows.Count = 0 Then
                    Me.lblerror.Visible = True
                    Me.lblerror.Text = "No Record Found!"
                    Exit Sub
                Else
                    Me.lblerror.Text = ""
                End If

                rst.ResultSet.Tables(0).TableName = "SP_ITEM_LEDGER_REPORT_Test"
                ''Dim dt As New dsLedgerReportA.COMPANY_LOGODataTable
                ''Dim dt As New dsLedgerReportA.SP_ITEM_LEDGER_REPORT_NEWDataTable
                'Dim row As dsLedgerReportA.SP_ITEM_LEDGER_REPORT_NEWRow = dt.NewRow
                '' row("FooterText") = FooterText
                Dim logoimage As Byte() = Nothing
                'If LogoExists(Logo1, logoimage) Then
                '    row("Logo1") = logoimage
                'Else
                '    row.SetLOGO1Null()
                'End If
                'logoimage = Nothing

                'If LogoExists(Logo2, logoimage) Then
                '    row("Logo2") = logoimage
                'Else
                '    row.SetLOGO2Null()
                'End If

                'dt.Rows.Add(row)
                'dt.AcceptChanges()
                ''  rst.ResultSet.Tables.Add(dt)
                '' rst.ResultSet.Tables(1).TableName = "COMPANY_LOGO"
                ''   rst.ResultSet.AcceptChanges()

                '''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
                Dim myParams As ParameterFields = New ParameterFields()
                ''Start of Set Parameter
                'Dim myParam As ParameterField = New ParameterField()
                'Dim myDiscreteValue As ParameterDiscreteValue = New ParameterDiscreteValue()
                'myParam.ParameterFieldName = "CompanyName"
                'myDiscreteValue.Value = UserProfileInfo.GetProfile.CompanyName
                'myParam.CurrentValues.Add(myDiscreteValue)
                'myParams.Add(myParam)

                Dim myParam1 As ParameterField = New ParameterField()
                Dim myDiscreteValue1 As ParameterDiscreteValue = New ParameterDiscreteValue()
                myParam1.ParameterFieldName = "DateFrom"
                myDiscreteValue1.Value = fromdate
                myParam1.CurrentValues.Add(myDiscreteValue1)
                myParams.Add(myParam1)

                Dim myParam2 As ParameterField = New ParameterField()
                Dim myDiscreteValue2 As ParameterDiscreteValue = New ParameterDiscreteValue()

                myParam2.ParameterFieldName = "DateTo"
                myDiscreteValue2.Value = todate
                myParam2.CurrentValues.Add(myDiscreteValue2)
                myParams.Add(myParam2)

                Dim myParam3 As ParameterField = New ParameterField()
                Dim myDiscreteValue3 As ParameterDiscreteValue = New ParameterDiscreteValue()

                'myParam3.ParameterFieldName = "Item"
                'myDiscreteValue3.Value = itemtext
                'myParam3.CurrentValues.Add(myDiscreteValue3)
                'myParams.Add(myParam3)

                ''itemtext = Request("itemtext")

                Dim myParam4 As ParameterField = New ParameterField()
                Dim myDiscreteValue4 As ParameterDiscreteValue = New ParameterDiscreteValue()

                myParam4.ParameterFieldName = "Nature"
                myDiscreteValue4.Value = naturetext
                myParam4.CurrentValues.Add(myDiscreteValue4)
                myParams.Add(myParam4)

                Dim myParam5 As ParameterField = New ParameterField()
                Dim myDiscreteValue5 As ParameterDiscreteValue = New ParameterDiscreteValue()

                myParam5.ParameterFieldName = "Warehouse"
                myDiscreteValue5.Value = warehousetext
                myParam5.CurrentValues.Add(myDiscreteValue5)
                myParams.Add(myParam5)

                Dim myParam6 As ParameterField = New ParameterField()
                Dim myDiscreteValue6 As ParameterDiscreteValue = New ParameterDiscreteValue()
                myParam6.ParameterFieldName = "Status"
                myDiscreteValue6.Value = statustext
                myParam6.CurrentValues.Add(myDiscreteValue6)
                myParams.Add(myParam6)

                ''End of Set Parameter

                ItemLedgerReport.ParameterFieldInfo = myParams

                rptDocument.SetDataSource(rst.ResultSet)
                Me.ItemLedgerReport.ReportSource = rptDocument

                ItemLedgerReport.DataBind()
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
