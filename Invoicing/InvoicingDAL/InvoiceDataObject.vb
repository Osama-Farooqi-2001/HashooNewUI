Imports System.Data.SqlClient
Imports Modules.Common
Imports System.Text

Public Class InvoiceDataObject
#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedure"
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetInvoiceAgingData(ByVal DaySpan As Integer, ByVal DaySpanLimit As Integer, ByVal InvoiceType As String, ByVal COA_ID As String, ByVal EndDate As DateTime) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@DAYSPAN", SqlDbType.Int).Value = DaySpan
            objCommand.Parameters.Add("@DAYSPAN_LIMIT", SqlDbType.Int).Value = DaySpanLimit
            objCommand.Parameters.Add("@TYPE", SqlDbType.VarChar).Value = InvoiceType
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = COA_ID
            objCommand.Parameters.Add("@END_DATE", SqlDbType.VarChar).Value = EndDate
            '' rst = objDataBase.FillDataSet("[SP_INVOICE_AgingData_GET]", objCommand)
            rst = objDataBase.FillDataSet("[SP_INVOICE_AgingData_GET_2]", objCommand)

            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function GetInvoiceAgingSummaryData(ByVal DaySpan As Integer, ByVal DaySpanLimit As Integer, ByVal InvoiceType As String, ByVal EndDate As DateTime) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@DAYSPAN", SqlDbType.Int).Value = DaySpan
            objCommand.Parameters.Add("@DAYSPAN_LIMIT", SqlDbType.Int).Value = DaySpanLimit
            objCommand.Parameters.Add("@TYPE", SqlDbType.VarChar).Value = InvoiceType
            '' objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = COA_ID
            objCommand.Parameters.Add("@END_DATE", SqlDbType.VarChar).Value = EndDate
            '' rst = objDataBase.FillDataSet("[SP_INVOICE_AgingData_GET]", objCommand)
            rst = objDataBase.FillDataSet("[SP_INVOICE_AgingData_GET_3]", objCommand)

            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function GetCOAList(ByVal Prefix As String) As Result
        Dim rst As New Result
        Try
            Dim _SQL As New StringBuilder("")
            _SQL.Append("select COA_Name,CASE WHEN COA_Level=5 THEN COA_ID ELSE SUBSTRING(COA_ID, 1,[dbo].[CharIndexWithOccurance]('-',COA_ID+'-',COA_Level))  END as COA_ID_Prefix from chart_of_account_master WHERE COA_Name LIKE '%").Append(Prefix).Append("%' ORDER BY COA_NAME,COA_ID")
            rst.ResultSet = objDataBase.FillDataSet(_SQL.ToString)
            rst.IsSuccessful = True
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function
    Public Function FindCOA(ByVal COA_Name As String) As Result
        Dim rst As New Result
        Try
            Dim _SQL As New StringBuilder("")
            _SQL.Append("select COA_Name,CASE WHEN COA_Level=5 THEN COA_ID ELSE SUBSTRING(COA_ID, 1,[dbo].[CharIndexWithOccurance]('-',COA_ID+'-',COA_Level))  END as COA_ID from chart_of_account_master WHERE COA_Name = '").Append(COA_Name).Append("'")
            rst.ResultSet = objDataBase.FillDataSet(_SQL.ToString)
            rst.IsSuccessful = True
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function
    Public Function GetInvoiceAgingAdvanceData(ByVal COA_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = COA_ID
            rst = objDataBase.FillDataSet("[SP_INVOICE_AgingAdvanceData_GET]", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function
    Public Function GetUnreconciledTransactions(ByVal COA_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = COA_ID
            rst = objDataBase.FillDataSet("[SP_INVOICE_Unreconciled_GET]", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function
    Public Function GetCustomerCOAData() As Result
        Dim rst As New Result
        Try
            Dim _SQL As New StringBuilder("")
            _SQL.Append("select CP.CustomerName,CP.COA_ID from customerprofile CP JOIN CHART_OF_ACCOUNT_MASTER COAM ON CP.COA_ID=COAM.COA_ID and CP.IsActive=1 ORDER BY CP.CustomerName")
            rst.ResultSet = objDataBase.FillDataSet(_SQL.ToString)
            rst.IsSuccessful = True
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function
    Public Function GetJVInvoices() As Result
        Dim rst As New Result
        Try
            Dim _SQL As New StringBuilder("")
            _SQL.Append("select COA_ID,External_Ref_ID2 as Transaction_ID,SUM(Amount) AS Amount from journal_voucher_detail JVD JOIN Journal_Voucher_Master JVM ON JVD.Journal_Voucher_ID=JVM.Journal_Voucher_ID and JVM.Is_Cancelled=0 and JVM.Transaction_Date>=dbo.get_Manual_aging_date() where JVD.Entry_Type='DR' and upper(left(isnull(JVD.External_Ref_ID2,''),3)) in ('SRI','STI','COI') GROUP BY COA_ID,External_Ref_ID2 UNION ALL select COA_ID,Invoice_No as Transaction_ID,Invoice_Amount as Amount from setup_invoice_aging_report_import")
            rst.ResultSet = objDataBase.FillDataSet(_SQL.ToString)
            rst.IsSuccessful = True
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetManualAgingData() As Result
        Dim rst As New Result
        Try
            Dim _SQL As New StringBuilder("")
            _SQL.Append("select *,dateadd(dd,Payment_Due_Duration,Invoice_Date)as Due_Date from setup_invoice_aging_report_import")
            rst.ResultSet = objDataBase.FillDataSet(_SQL.ToString)
            rst.IsSuccessful = True
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function



    Public Function ImportManualAging(ByVal ImportedData As DataTable, ByRef strMsg As String) As Boolean
        Try

            objDataBase.UpdateByQuery("delete from setup_invoice_aging_report_import")
            Dim strSql As New StringBuilder("")
            Dim idx As Integer = 0
            For Each dr As DataRow In ImportedData.Rows
                strSql = New StringBuilder("")
                strSql.Append("INSERT INTO setup_invoice_aging_report_import(Invoice_No,COA_ID,Invoice_Date,Payment_Due_Duration,Invoice_Amount) VALUES(")
                strSql.Append("'").Append(dr.Item(2)).Append("',")
                strSql.Append("'").Append(dr.Item(1)).Append("',")
                strSql.Append("'").Append(dr.Item(3)).Append("',")
                strSql.Append("'").Append(DateDiff(DateInterval.Day, CDate(dr.Item(3)), CDate(dr.Item(4)))).Append("',")
                strSql.Append("'").Append(CDbl(dr.Item(5))).Append("')")
                objDataBase.UpdateByQuery(strSql.ToString)
                idx += 1
            Next
          
            strMsg = String.Format("{0} rows inserted successfully!", idx)
        Catch exs As SqlException
            strMsg = exs.Message
            Return False
        Catch ex As Exception
            strMsg = ex.Message
            Return False
        End Try
        Return True
    End Function
    Public Function UpdateRVInvoice(ByVal Invoices As String, ByVal RV_Detail_ID As Int64) As Boolean
        Try
            Dim _SQL As New StringBuilder("")
            _SQL.Append("Update receipt_voucher_detail Set Source_Ref_No1='").Append(Invoices).Append("' ")
            _SQL.Append("where RV_Detail_ID=").Append(RV_Detail_ID)
            Return objDataBase.UpdateByQuery(_SQL.ToString)
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Function UpdateJVInvoice(ByVal Invoices As String, ByVal JV_Detail_ID As Int64) As Boolean
        Try
            Dim _SQL As New StringBuilder("")
            _SQL.Append("Update journal_voucher_detail Set External_Ref_ID2='").Append(Invoices).Append("' ")
            _SQL.Append("where JV_Detail_ID=").Append(JV_Detail_ID)
            Return objDataBase.UpdateByQuery(_SQL.ToString)
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Function GetInCompleteInvoiceData(ByVal Type As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Type", SqlDbType.VarChar).Value = Type
            rst = objDataBase.FillDataSet("[SP_INVOICE_INCOMPLETE_GET]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
#End Region


End Class

