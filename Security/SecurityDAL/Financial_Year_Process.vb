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
            _SQL.Append("select distinct Balance_Date, Property_ID from Financial_Year_Balance")
            _SQL.Append(")select Convert(varchar,year(FYM.Start_Date))+'-'+Convert(varchar,year(FYM.End_Date)) as Title,FYM.Start_Date,FYM.End_Date,D.Balance_Date, SBM.Branch_Name, D.Property_ID from [SETUP_FINANCIAL_YEAR_MASTER] FYM ")
            _SQL.Append("LEFT OUTER JOIN BalData D on FYM.Start_Date=D.Balance_Date ")
            _SQL.Append("LEFT JOIN SETUP_BRANCH_MASTER SBM on SBM.Branch_ID=D.Property_ID")
            tempDataTable = objDataBase.QueryTable(_SQL.ToString)
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectFinancialYearBalancePriceRecord(ByVal Balance_Date As Date, ByVal Property_ID As Integer) As DataTable
        Dim tempDataTable As New DataTable
        Try
            Dim _sql As New StringBuilder("")
            _sql.Append("With Data as (")
            _sql.Append("select Item_ID,Sum(Balance_Quantity)as BalanceQuantity,MAX(Unit_Price) as Unit_Price from financial_year_balance  ")
            _sql.Append("where Balance_Date='" & Balance_Date & "' ")
            _sql.Append("AND Property_ID='" & Property_ID & "'")
            _sql.Append("Group BY Item_ID")
            _sql.Append(")Select ROW_NUMBER() OVER(ORDER BY Name) AS SNO,Isnull(IM.Name,'') AS [Name],D.Item_ID,D.BalanceQuantity,D.Unit_Price from Data D  ")
            _sql.Append("LEFT OUTER JOIN inventory_setup_item_master IM on D.Item_ID=IM.Item_ID")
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

    'Public Function TransferBalance(ByVal _UserID As String, ByVal _BalanceDate As DateTime) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = objDataBase.QueryTable(_Query)
    '        Return tempDataTable

    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try

    'End Function

#End Region

End Class
