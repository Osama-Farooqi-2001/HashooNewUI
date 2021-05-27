Imports System.Data.SqlClient
Imports Modules.Common

Public Class ChartOfNotesDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Sub InsertRecord(ByVal data As ArrayList)
        Dim objcommand As New System.Data.SqlClient.SqlCommand

        objcommand.Parameters.Add("@Note_ID", SqlDbType.VarChar).Value = data(0)
        objcommand.Parameters.Add("@Root_Note_ID", SqlDbType.VarChar).Value = data(1)
        objcommand.Parameters.Add("@Note_Name", SqlDbType.VarChar).Value = data(2)
        objcommand.Parameters.Add("@Note_Level", SqlDbType.Decimal).Value = data(3)
        objcommand.Parameters.Add("@Report_Type", SqlDbType.Int).Value = data(4)
        objcommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(5)
        objcommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(6)
        objcommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(7)

        objDataBase.UpdateBySpParameters("SP_CHART_OF_Notes_MASTER_INSERT", objcommand)

    End Sub

    Public Function GetNotesReport(ByVal Note_ID As String, ByVal FinancialYearID As Int16, ByVal ReportDate As String, ByVal NoteLevel As Int16, ByVal ReportType As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Note_ID", SqlDbType.VarChar).Value = Note_ID
            objCommand.Parameters.Add("@Financial_Year_ID", SqlDbType.BigInt).Value = FinancialYearID
            objCommand.Parameters.Add("@Report_Date", SqlDbType.DateTime).Value = ReportDate
            objCommand.Parameters.Add("@NoteLevel", SqlDbType.BigInt).Value = NoteLevel
            objCommand.Parameters.Add("@Report_Type", SqlDbType.BigInt).Value = ReportType

            rst = objDataBase.FillDataSet("[SP_GENERAL_LEDGER_GET_NOTES_REPORTS]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SaveNotesData(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("[SP_CHART_OF_NOTES_MASTER_UPDATE_NOTES_DATA]", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SaveNotesProvisionData(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As Object
        Try
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("[SP_NOTES_PROVISION_MASTER_SAVE]", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetNotesData(ByVal note_ID As String, ByVal reportType As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Note_ID", SqlDbType.VarChar).Value = note_ID
            objCommand.Parameters.Add("@Report_Type", SqlDbType.Int).Value = reportType

            rst = objDataBase.FillDataSet("[SP_CHART_OF_NOTES_MASTER_GET_NOTES_DATA]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetNotesProvisionData(ByVal note_ID As String, ByVal provisionMonth As DateTime) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Note_ID", SqlDbType.VarChar).Value = note_ID
            objCommand.Parameters.Add("@Provision_Month", SqlDbType.DateTime).Value = provisionMonth

            rst = objDataBase.FillDataSet("SP_NOTES_PROVISION_MASTER_GET_PROVISION_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetOperatingNotes(ByVal _ReportType As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Report_Type", SqlDbType.BigInt).Value = _ReportType

            rst = objDataBase.FillDataSet("[SP_CHART_OF_NOTES_MASTER_GET_OPERATING_NOTES]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetCONLevelData(ByVal _RootnoteID As String, ByVal _NoteLevel As Integer, ByVal _ReportType As Integer) As DataTable
        Dim tempDataTable As New DataTable
        Dim sql As String

        If _RootnoteID = "" Then
            sql = "select Note_ID, Note_NAME from CHART_OF_NOTES_MASTER  WHERE Note_LEVEL =" & _NoteLevel & " AND Report_Type = " & _ReportType & " Order by 2 "
        Else
            sql = "select Note_ID, Note_NAME from CHART_OF_NOTES_MASTER  WHERE Note_LEVEL =" & _NoteLevel & " And Root_Note_ID = '" & _RootnoteID & "'" & " AND Report_Type = " & _ReportType & " Order by 2 "
        End If

        tempDataTable = objDataBase.GetTableByQuery(sql)
        Return tempDataTable

    End Function

    Public Function Get_Note_ID(ByVal _NoteID As String, ByVal _ParentID As String, ByVal _Level As Integer) As DataTable
        Dim TempTable As New DataTable
        Dim _Id As String = ""
        Dim _Sql = " select top 1 Note_ID from CHART_OF_NOTES_MASTER where Note_Level = " & _Level & " and Root_Note_ID = '" & _ParentID & "' Order by Note_ID Desc"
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

    Public Function SelectAllRecord(ByVal _NoteID As String) As DataTable
        Dim _SqlWhere As String = ""
        Dim tempDataTable As DataTable

        If Not _NoteID = "" Then
            _SqlWhere = " Where COAM1.Note_ID Like '" & _NoteID & "%'"
        End If

        tempDataTable = objDataBase.GetTableByQuery("select COAM1.ID,COAM1.Note_ID,COAM1.Note_Name,COAM1.Note_Level,COAM1.Root_Note_ID,COAM2.Note_Name 'Root_Note_Name' from CHART_OF_NOTES_MASTER COAM1 Left Outer Join CHART_OF_NOTES_MASTER COAM2 On COAM1.Root_NOte_ID=COAM2.NOte_ID " & _SqlWhere & " order by COAM1.NOte_ID")

        Return tempDataTable
    End Function

    Public Function GetConnection() As SqlConnection
        Return objDataBase.Connection
    End Function

#End Region

End Class
