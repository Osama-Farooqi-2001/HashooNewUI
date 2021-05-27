Imports System.Data.SqlClient
Imports Modules.Common

Public Class ChartOfAccountBalanceDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function GetCOALevelData(ByVal _RootCOAID As String, ByVal _COALevel As Integer) As DataTable
        Dim tempDataTable As New DataTable
        Dim sql As String

        If _RootCOAID = "" Then
            sql = "select COA_ID, COA_NAME from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL =" & _COALevel
        Else
            sql = "select COA_ID, COA_NAME from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL =" & _COALevel & " And Root_COA_ID = '" & _RootCOAID & "'"
        End If

        tempDataTable = objDataBase.GetTableByQuery(sql)
        Return tempDataTable

    End Function

    Public Function GetStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_FINANCIAL_YEAR_MASTER_GET", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetFifthLevelAccountsBalance(ByVal fiscalYearID As Integer, ByVal COA_ID As String, ByVal Root_COA_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Fiscal_Year_ID", SqlDbType.Int).Value = fiscalYearID
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = COA_ID
            objCommand.Parameters.Add("@Root_COA_ID", SqlDbType.VarChar).Value = Root_COA_ID
            rst = objDataBase.FillDataSet("SP_FISCAl_YEAR_BALANCE_MASTER_GET_ACCOUNTS", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetTotalDebitCredit(ByVal fiscalYearID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Fiscal_Year_ID", SqlDbType.Int).Value = fiscalYearID
            rst = objDataBase.FillDataSet("[SP_FISCAl_YEAR_BALANCE_MASTER_GET_TOTAL_DRCR]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SaveMasterRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("[SP_FISCAl_YEAR_BALANCE_MASTER_SAVE]", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetConnection() As SqlConnection
        Return objDataBase.Connection
    End Function

    Public Function GetBalanceDate(ByVal _Fiscal_Year_ID As String) As DataTable
        Dim tempDataTable As New DataTable
        Dim sql As String

        sql = "select top 1 Balance_Date from FISCAl_YEAR_BALANCE_MASTER where Balance_Date between (select top 1 Start_Date from SETUP_FINANCIAL_YEAR_MASTER order by Financial_Year_ID desc) and (select top 1 End_Date from SETUP_FINANCIAL_YEAR_MASTER order by Financial_Year_ID desc)order by Balance_Date asc"


        tempDataTable = objDataBase.GetTableByQuery(sql)
        Return tempDataTable

    End Function

    'Public Function Get_COA_ID(ByVal _COAID As String, ByVal _ParentID As String, ByVal _Level As Integer) As DataTable

    '    Dim TempTable As New DataTable
    '    Dim _Id As String = ""
    '    Dim _Sql = " select top 1 COA_ID from CHART_OF_ACCOUNT_MASTER where COA_Level = " & _Level & " and Root_COA_ID = '" & _ParentID & "' Order by COA_ID Desc"
    '    'select COA_ID from setup_chart_of_account_Master where coa_level = 1 and root_COA_ID = '00-000-000-0000-0000' and  rownum <2 order by COA_ID desc
    '    TempTable = objDataBase.GetTableByQuery(_Sql)
    '    Return TempTable
    'End Function

    'Public Sub UpdateRecord(ByVal data As ArrayList)

    '    Dim objcommand As New System.Data.SqlClient.SqlCommand

    '    objcommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(0)
    '    objcommand.Parameters.Add("@Root_COA_ID", SqlDbType.VarChar).Value = data(1)
    '    objcommand.Parameters.Add("@COA_Name", SqlDbType.VarChar).Value = data(2)
    '    objcommand.Parameters.Add("@COA_Level", SqlDbType.Decimal).Value = data(3)
    '    'objcommand.Parameters.Add("@Opening_Balance", SqlDbType.Decimal).Value = data(4)
    '    'objcommand.Parameters.Add("@Debit_Amount", SqlDbType.Decimal).Value = data(5)
    '    'objcommand.Parameters.Add("@Credit_Amount", SqlDbType.Decimal).Value = data(6)
    '    '----------------------------------------------------------

    '    objcommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(7)
    '    objcommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(8)
    '    objcommand.Parameters.Add("@Modified_by_Id", SqlDbType.VarChar).Value = data(9)
    '    objcommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(10)
    '    objcommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(11)

    '    objDataBase.UpdateBySpParameters("SP_CHART_OF_ACCOUNT_MASTER_INSERT", objcommand)
    'End Sub

    'Public Function GetAllData() As DataTable
    '    Return objDataBase.GetTableByQuery("SELECT COA_ID,COA_NAME,COA_LEVEL,ROOT_COA_ID, OPENING_BALANCE,debit_amount,credit_amount  FROM CHART_OF_ACCOUNT_MASTER GROUP BY COA_ID,COA_NAME,COA_LEVEL,ROOT_COA_ID,OPENING_BALANCE,Debit_Amount,credit_Amount")
    'End Function

    ''-----------------------------This will GetData for Specific COA-----------------------------
    'Public Function GetDataByCOALevel_ParentNo(ByVal COA_Level As Long, ByVal Parent_number As Long) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,COA_ROOT_ID,OPENING_BALANCE from SETUP_CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL= " + COA_Level.ToString + " and ROOT_COA_ID =" + Parent_number.ToString
    '    Try
    '        tempDataTable = objDataBase.GetTableByQuery(sql)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function

    ''---------------------------This will bring only First Level Data----------------------------
    'Public Function GetFirstLevelData() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID ,  COA_LEVEL from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 1 "
    '    Try
    '        tempDataTable = objDataBase.GetTableByQuery(sql)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    ''---------------------------This will Bring Second Level Data--------------------------------
    'Public Function GetSecondLevelData() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID  from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 2 "
    '    Try
    '        tempDataTable = objDataBase.GetTableByQuery(sql)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    'Public Function GetSecondLevelDataByParentID(ByVal _ParentID As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID  from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 2 AND ROOT_COA_ID = '" & _ParentID & "' and IsActive=1"
    '    Try
    '        tempDataTable = objDataBase.GetTableByQuery(sql)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    ''---------------------------This will Bring Third Level Data---------------------------------
    'Public Function GetThirdLevelData() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 3 "
    '    Try
    '        tempDataTable = objDataBase.GetTableByQuery(sql)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    'Public Function GetThirdLevelDataByParentID(ByVal _ParentID As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID  from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 3 AND ROOT_COA_ID = '" & _ParentID & "'"
    '    Try
    '        tempDataTable = objDataBase.GetTableByQuery(sql)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    ''---------------------------This will Bring Fourth Level Data--------------------------------
    'Public Function GetFourthLevelData() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID  from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 4 "
    '    Try
    '        tempDataTable = objDataBase.GetTableByQuery(sql)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    'Public Function GetFourthLevelDataByParentID(ByVal _ParentID As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID  from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 4 AND ROOT_COA_ID = '" & _ParentID & "' and IsActive=1"
    '    Try
    '        tempDataTable = objDataBase.GetTableByQuery(sql)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    ''---------------------------This will Bring Fifth Level Data---------------------------------
    'Public Function GetFifthLevelData() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID  from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 5 "
    '    Try
    '        tempDataTable = objDataBase.GetTableByQuery(sql)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function
    'Public Function GetFifthLevelDataByParentID(ByVal _ParentId As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 5 AND ROOT_COA_ID = '" & _ParentId & "' and IsActive=1"
    '    Try
    '        tempDataTable = objDataBase.GetTableByQuery(sql)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function

    'Public Function GetDataByQuery(ByVal sql1 As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = sql1
    '    Try
    '        tempDataTable = objDataBase.GetTableByQuery(sql)
    '        Return tempDataTable
    '    Catch ex As Exception
    '        tempDataTable = Nothing
    '    End Try
    'End Function

    'Public Function GetAllCOAValues() As DataTable
    '    Dim tTable As New DataTable
    '    Return objDataBase.GetTableByQuery("SELECT COA_ID,COA_NAME,COA_LEVEL,OPENING_BALANCE,DEBIT_AMOUNT,CREDIT_AMOUNT  FROM CHART_OF_ACCOUNT_MASTER Order BY COA_ID,ROOT_COA_id,COA_NAME,COA_LEVEL")
    'End Function

#End Region

End Class
