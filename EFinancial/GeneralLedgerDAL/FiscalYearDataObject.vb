Imports System.Data.SqlClient
Imports Comstar.Modules.Common
Imports System.Text


Public Class FiscalYearDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedures"


    ''---------------------For Updating Record-----------------------
    Public Sub UpdateRecord(ByVal data As ArrayList)
        Dim objCommand As New SqlCommand

        objCommand.Parameters.Add("@Start_Date", SqlDbType.DateTime).Value = data(0)
        objCommand.Parameters.Add("@End_Date", SqlDbType.DateTime).Value = data(1)
        objCommand.Parameters.Add("@Title", SqlDbType.VarChar).Value = data(2)
        '------------------------------Same in All Setups------------------------------------
        objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(3)
        objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(4)
        objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(5)
        'objCommand.Parameters.Add("@Modified_by_Id", SqlDbType.VarChar).Value = data(6)
        'objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(7)

        objDataBase.UpdateBySpParameters("SP_SETUP_FINANCIAL_YEAR_MASTER_INSERT", objCommand)

    End Sub
    '---------------------Selecting All Record---------------------
    Public Function SelectAllRecord() As DataTable
        Dim tempTable As New DataTable
        tempTable = objDataBase.GetTableByQuery("select Financial_Year_Id , Title,Start_Date, End_Date from SETUP_FINANCIAL_YEAR_MASTER ORDER BY 1")
        Return tempTable
    End Function
 
    Public Function SelectNewFiscalYearRecord() As DataTable
        Dim tempTable As New DataTable
        Dim _Sql As New StringBuilder("")
        _Sql.Append("WITH DATA AS (SELECT TOP 1 Start_Date,End_Date From SETUP_FINANCIAL_YEAR_MASTER ORDER BY Start_Date Desc ")
        _Sql.Append(")SELECT DateAdd(year,1,Start_Date) AS Start_Date,DateAdd(year,1,End_Date) AS End_Date, ")
        _Sql.Append("convert(varchar,year(start_date)+1)+'-'+convert(varchar,year(end_date)+1) as Title ")
        _Sql.Append("From Data")
        tempTable = objDataBase.GetTableByQuery(_Sql.ToString)
        Return tempTable
    End Function


    'Public Sub UpdateByTable(ByVal dTable As DataTable)
    '    objDataBase.UpdateRecordByDs(dTable, "select * from setup_fiscal_Year_Master where Fiscal_Year_ID = 0")
    'End Sub
#End Region
End Class

