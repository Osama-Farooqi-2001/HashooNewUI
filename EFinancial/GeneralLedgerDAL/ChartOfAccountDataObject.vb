Imports System.Data.SqlClient
Imports Modules.Common

Public Class ChartOfAccountDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function GetAccountsNotesInformation() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try


            objCommand.CommandTimeout = 200
            rst = objDataBase.FillDataSet("[SP_CHART_OF_ACCOUNT_MASTER_GET_ACCOUNTS_NOTES_INFOMATION]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetAccountsInformation(ByVal startDate As String, ByVal EndDate As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@End_Date", SqlDbType.DateTime).Value = EndDate

            objCommand.Parameters.Add("@Start_Date", SqlDbType.DateTime).Value = startDate
            objCommand.CommandTimeout = 200
            rst = objDataBase.FillDataSet("[SP_CHART_OF_ACCOUNT_MASTER_GET_ACCOUNTS_INFOMATION]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetLinkedNotesInAccount(ByVal _COA_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = _COA_ID
            'objCommand.CommandTimeout = 200
            rst = objDataBase.FillDataSet("[SP_CHART_OF_ACCOUNT_MASTER_LINK_NOTES_RELATION_GET]", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SetOperatingNotesInAccount(ByVal _Accounts As String, ByVal _Action As String, ByVal _Note_ID As String, ByVal _CNote_ID As String, ByVal _UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@Accounts", SqlDbType.VarChar).Value = _Accounts
            objCommand.Parameters.Add("@Action", SqlDbType.VarChar).Value = _Action
            If Not _Note_ID.Trim() = String.Empty Then
                objCommand.Parameters.Add("@Note_ID", SqlDbType.VarChar).Value = _Note_ID
            Else
                objCommand.Parameters.Add("@Note_ID", SqlDbType.VarChar).Value = DBNull.Value
            End If
            If Not _CNote_ID.Trim() = String.Empty Then
                objCommand.Parameters.Add("@CNote_ID", SqlDbType.VarChar).Value = _CNote_ID
            Else
                objCommand.Parameters.Add("@CNote_ID", SqlDbType.VarChar).Value = DBNull.Value
            End If



            objCommand.Parameters.Add("@Modified_By_ID", SqlDbType.VarChar).Value = _UserID
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = DateTime.Now

            rst = objDataBase.ExecuteScalar("[SP_CHART_OF_ACCOUNT_MASTER_LINK_OPERATING_NOTE]", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Sub InsertRecord(ByVal data As ArrayList)

        Dim objcommand As New System.Data.SqlClient.SqlCommand

        objcommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(0)
        objcommand.Parameters.Add("@Root_COA_ID", SqlDbType.VarChar).Value = data(1)
        objcommand.Parameters.Add("@COA_Name", SqlDbType.VarChar).Value = data(2)
        objcommand.Parameters.Add("@COA_Level", SqlDbType.Decimal).Value = data(3)
        objcommand.Parameters.Add("@Note_ID", SqlDbType.VarChar).Value = IIf(data(4) = "", DBNull.Value, data(4))
        objcommand.Parameters.Add("@Fiscal_Year_ID", SqlDbType.Int).Value = IIf(data(5) = "", DBNull.Value, data(5))

        'objcommand.Parameters.Add("@Opening_Balance", SqlDbType.Decimal).Value = data(4)
        'objcommand.Parameters.Add("@Debit_Amount", SqlDbType.Decimal).Value = data(5)
        'objcommand.Parameters.Add("@Credit_Amount", SqlDbType.Decimal).Value = data(6)

        objcommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(6)
        objcommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(7)
        objcommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(8)

        objDataBase.UpdateBySpParameters("SP_CHART_OF_ACCOUNT_MASTER_INSERT", objcommand)

    End Sub

    Public Sub UpdateRecord(ByVal data As ArrayList)
        Dim objcommand As New System.Data.SqlClient.SqlCommand

        objcommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(0)
        objcommand.Parameters.Add("@COA_Name", SqlDbType.VarChar).Value = data(1)
        objcommand.Parameters.Add("@Modified_By_ID", SqlDbType.VarChar).Value = data(2)
        objcommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(3)

        objDataBase.UpdateBySpParameters("SP_CHART_OF_ACCOUNT_MASTER_UPDATE", objcommand)
    End Sub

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

    Public Function GetCOALevelData(ByVal _RootCOAID As String, ByVal _COALevel As Integer) As DataTable
        Dim tempDataTable As New DataTable
        Dim sql As String

        If _RootCOAID = "" Then
            sql = "select COA_ID, COA_NAME, Note_ID from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL =" & _COALevel
        Else
            sql = "select COA_ID, COA_NAME, Note_ID from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL =" & _COALevel & " And Root_COA_ID = '" & _RootCOAID & "'"
        End If

        tempDataTable = objDataBase.GetTableByQuery(sql)
        Return tempDataTable

    End Function

    Public Function GetCOALevelDataWithNodeCheck(ByVal _RootCOAID As String, ByVal _COALevel As Integer) As DataTable
        Dim tempDataTable As New DataTable
        Dim sql As String

        If _RootCOAID = "" Then
            sql = "select COA_ID, COA_NAME, Note_ID,COA_ID+'|'+CASE WHEN Note_ID is NULL and CNote_ID is NULL THEN '0' ELSE '1' END as COA_IDNode from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL =" & _COALevel
        Else
            sql = "select COA_ID, COA_NAME, Note_ID,COA_ID+'|'+CASE WHEN Note_ID is NULL and CNote_ID is NULL THEN '0' ELSE '1' END as COA_IDNode from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL =" & _COALevel & " And Root_COA_ID = '" & _RootCOAID & "'"
        End If

        tempDataTable = objDataBase.GetTableByQuery(sql)
        Return tempDataTable

    End Function

    Public Function Get_COA_ID(ByVal _COAID As String, ByVal _ParentID As String, ByVal _Level As Integer) As DataTable

        Dim TempTable As New DataTable
        Dim _Id As String = ""
        Dim _Sql = " select top 1 COA_ID from CHART_OF_ACCOUNT_MASTER where COA_Level = " & _Level & " and Root_COA_ID = '" & _ParentID & "' Order by COA_ID Desc"
        'select COA_ID from setup_chart_of_account_Master where coa_level = 1 and root_COA_ID = '00-000-000-0000-0000' and  rownum <2 order by COA_ID desc
        TempTable = objDataBase.GetTableByQuery(_Sql)

        Return TempTable
    End Function

    Public Function GetDataByQuery(ByVal sql1 As String) As DataTable
        Dim tempDataTable As New DataTable
        Dim sql As String

        sql = sql1

        tempDataTable = objDataBase.GetTableByQuery(sql)
        Return tempDataTable

    End Function

    Public Function SelectAllRecord(ByVal _COAID As String) As DataTable
        Dim _SqlWhere As String = ""
        Dim tempDataTable As DataTable

        If Not _COAID = "" Then
            _SqlWhere = " Where COAM1.COA_ID Like '" & _COAID & "%'"
        End If

        tempDataTable = objDataBase.GetTableByQuery("select COAM1.ID,COAM1.COA_ID,COAM1.COA_Name,COAM1.COA_Level,COAM1.Root_COA_ID,COAM2.COA_Name 'Root_COA_Name',CONM1.Note_Name,CONM2.Note_Name 'CNote_Name' from CHART_OF_ACCOUNT_MASTER COAM1 Left Outer Join CHART_OF_ACCOUNT_MASTER COAM2 On COAM1.Root_COA_ID=COAM2.COA_ID Left Outer Join CHART_OF_NOTES_MASTER CONM1 On COAM1.Note_ID = CONM1.Note_ID Left Outer Join CHART_OF_NOTES_MASTER CONM2 On COAM1.CNote_ID=CONM2.Note_ID " & _SqlWhere & " order by COAM1.COA_ID")

        Return tempDataTable
    End Function

    Public Function GetCOA() As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("[GET_COA_By_Level]", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    '---------------------------This will bring only First Level Data----------------------------
    'Public Function GetFirstLevelData() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    'sql = "select COA_ID, COA_NAME ,ROOT_COA_ID, COA_LEVEL from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 1 "
    '    sql = "select COA_ID, COA_NAME from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 1 "

    '    tempDataTable = objDataBase.GetTableByQuery(sql)
    '    Return tempDataTable

    'End Function

    ''---------------------------This will Bring Second Level Data--------------------------------
    'Public Function GetSecondLevelData() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID  from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 2 "
    '    tempDataTable = objDataBase.GetTableByQuery(sql)
    '    Return tempDataTable

    'End Function

    'Public Function GetSecondLevelDataByParentID(ByVal _ParentID As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID  from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 2 AND ROOT_COA_ID = '" & _ParentID & "' and IsActive=1"

    '    tempDataTable = objDataBase.GetTableByQuery(sql)
    '    Return tempDataTable

    'End Function

    ''---------------------------This will Bring Third Level Data---------------------------------
    'Public Function GetThirdLevelData() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 3 "

    '    tempDataTable = objDataBase.GetTableByQuery(sql)
    '    Return tempDataTable

    'End Function

    'Public Function GetThirdLevelDataByParentID(ByVal _ParentID As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID  from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 3 AND ROOT_COA_ID = '" & _ParentID & "'"

    '    tempDataTable = objDataBase.GetTableByQuery(sql)
    '    Return tempDataTable

    'End Function

    ''---------------------------This will Bring Fourth Level Data--------------------------------
    'Public Function GetFourthLevelData() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID  from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 4 "

    '    tempDataTable = objDataBase.GetTableByQuery(sql)
    '    Return tempDataTable

    'End Function

    'Public Function GetFourthLevelDataByParentID(ByVal _ParentID As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID  from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 4 AND ROOT_COA_ID = '" & _ParentID & "' and IsActive=1"

    '    tempDataTable = objDataBase.GetTableByQuery(sql)
    '    Return tempDataTable
    'End Function

    ''---------------------------This will Bring Fifth Level Data---------------------------------
    'Public Function GetFifthLevelData() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID  from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 5 "

    '    tempDataTable = objDataBase.GetTableByQuery(sql)
    '    Return tempDataTable

    'End Function

    'Public Function GetFifthLevelDataByParentID(ByVal _ParentId As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,ROOT_COA_ID from CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL = 5 AND ROOT_COA_ID = '" & _ParentId & "' and IsActive=1"

    '    tempDataTable = objDataBase.GetTableByQuery(sql)
    '    Return tempDataTable

    'End Function

    'Public Function GetAllData() As DataTable
    '    Return objDataBase.GetTableByQuery("SELECT COA_ID,COA_NAME,COA_LEVEL,ROOT_COA_ID, OPENING_BALANCE,debit_amount,credit_amount  FROM CHART_OF_ACCOUNT_MASTER GROUP BY COA_ID,COA_NAME,COA_LEVEL,ROOT_COA_ID,OPENING_BALANCE,Debit_Amount,credit_Amount")
    'End Function

    '-----------------------------This will GetData for Specific COA-----------------------------
    'Public Function GetDataByCOALevel_ParentNo(ByVal COA_Level As Long, ByVal Parent_number As Long) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Dim sql As String

    '    sql = "select COA_ID , COA_NAME ,COA_ROOT_ID,OPENING_BALANCE from SETUP_CHART_OF_ACCOUNT_MASTER WHERE COA_LEVEL= " + COA_Level.ToString + " and ROOT_COA_ID =" + Parent_number.ToString
    '    tempDataTable = objDataBase.GetTableByQuery(sql)

    '    Return tempDataTable

    'End Function

    'Public Function GetAllCOAValues() As DataTable
    '    Dim tTable As New DataTable
    '    Return objDataBase.GetTableByQuery("SELECT COA_ID,COA_NAME,COA_LEVEL,OPENING_BALANCE,DEBIT_AMOUNT,CREDIT_AMOUNT  FROM CHART_OF_ACCOUNT_MASTER Order BY COA_ID,ROOT_COA_id,COA_NAME,COA_LEVEL")
    'End Function

#End Region

End Class
