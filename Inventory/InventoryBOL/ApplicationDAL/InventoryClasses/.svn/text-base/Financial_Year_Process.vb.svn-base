Imports System.Data
Imports System.Data.Sql
Imports System.Data.SqlClient
Imports Microsoft.VisualBasic
Imports System.Text

Public Class Financial_Year_Process

#Region " Declaration "
  
    Private objDataBase As New clsSetup()
#End Region

    

#Region "Procedure"

   

    Public Function SelectFinancialYearRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select top 1 * from SETUP_FINANCIAL_YEAR_MASTER order by start_date desc")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectFinancialYearBalanceStatusRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            Dim _SQL As New StringBuilder("")
            _SQL.Append("WITH BalDATA AS (")
            _SQL.Append("select distinct Balance_Date from Financial_Year_Balance")
            _SQL.Append(")select Convert(varchar,year(FYM.Start_Date))+'-'+Convert(varchar,year(FYM.End_Date)) as Title,FYM.Start_Date,FYM.End_Date,D.Balance_Date from [SETUP_FINANCIAL_YEAR_MASTER] FYM ")
            _SQL.Append("LEFT OUTER JOIN BalData D on FYM.Start_Date=D.Balance_Date")
            tempDataTable = objDataBase.QueryTable(_SQL.ToString)
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectFinancialYearBalancePriceRecord(ByVal Balance_Date As Date) As DataTable
        Dim tempDataTable As New DataTable
        Try
            Dim _sql As New StringBuilder("")
            _sql.Append("With Data as (")
            _sql.Append("select Item_ID,Sum(Balance_Quantity)as BalanceQuantity,MAX(Unit_Price) as Unit_Price  from financial_year_balance  ")
            _sql.Append("where Balance_Date='" & Balance_Date & "'")
            _sql.Append("Group BY Item_ID")
            _sql.Append(")Select ROW_NUMBER() OVER(ORDER BY Name)SNO,IM.Name,D.Item_ID,D.BalanceQuantity,D.Unit_Price from Data D  ")
            _sql.Append("JOIN inventory_setup_item_master IM on D.Item_ID=IM.Item_ID")
            tempDataTable = objDataBase.QueryTable(_sql.ToString)
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectTransactionRecord(ByVal _Query As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable(_Query)
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function


    Public Function GetAveragePriceSummary(ByVal Issue_Date As DateTime, ByVal Item_ID As String) As DataTable
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim dt As DataTable
        Try
            param.Add("Item_ID")
            paramValues.Add(Item_ID)
            param.Add("Issue_Date")
            paramValues.Add(Issue_Date)

            dt = objDataBase.FillResultDataSet("[SP_INVENTORY_ITEM_FINANCIAL_SUMMARY_GET]", param, paramValues).ResultSet.Tables(0)
            Return dt
        Catch exs As SqlException
            Return Nothing
        Catch ex As Exception
            Return Nothing
        Finally
            objCommand = Nothing
        End Try
    End Function

#End Region

End Class
