Imports System.Data.SqlClient
Imports Modules.Common

Public Class PollingQuestionnaireDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedure"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetPQReportStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_POLLING_QUESTIONNAIRE_RESULT_REPORT_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function InsertMasterRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_POLLING_QUESTIONNAIRE_MASTER_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertChoiceDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_POLLING_QUESTIONNAIRE_CHOICE_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteChoiceDetail(ByVal PQID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Polling_Questionnaire_ID", SqlDbType.BigInt).Value = PQID
            rst = objDataBase.ExecuteNonQuery("SP_POLLING_QUESTIONNAIRE_CHOICE_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateMasterRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_POLLING_QUESTIONNAIRE_MASTER_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertResultRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_POLLING_QUESTIONNAIRE_RESULT_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetPQData(ByVal PQID As Long, ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Polling_Questionnaire_ID", SqlDbType.BigInt).Value = PQID
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = UserID
            rst = objDataBase.FillDataSet("SP_POLLING_QUESTIONNAIRE_MASTER_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetPQList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _PQID As String, ByVal _Question As String, ByVal _FromDate As String, ByVal _ToDate As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status
            objCommand.Parameters.Add("@Polling_Questionnaire_ID", SqlDbType.BigInt).Value = IIf(_PQID = "", DBNull.Value, _PQID)
            objCommand.Parameters.Add("@Question", SqlDbType.VarChar).Value = IIf(_Question = "", DBNull.Value, _Question)
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate

            rst = objDataBase.FillDataSet("SP_POLLING_QUESTIONNAIRE_LIST_DATA", objCommand, _strRecord, _maxRecord, "POLLING_QUESTIONNAIRE_MASTER")
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetPQResultReport(ByVal _PQID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Polling_Questionnaire_ID", SqlDbType.BigInt).Value = IIf(_PQID = "", DBNull.Value, _PQID)

            rst = objDataBase.FillDataSet("SP_POLLING_QUESTIONNAIRE_RESULT_GET_REPORT", objCommand, 0, 100, "POLLING_QUESTIONNAIRE_MASTER")
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetPQResultDetailReport(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _PQID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Polling_Questionnaire_ID", SqlDbType.BigInt).Value = IIf(_PQID = "", DBNull.Value, _PQID)

            rst = objDataBase.FillDataSet("SP_POLLING_QUESTIONNAIRE_RESULT_DETAIL_GET_REPORT", objCommand, _strRecord, _maxRecord, "POLLING_QUESTIONNAIRE_CHOICE_DETAIL")
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetConnection() As SqlConnection
        Return objDataBase.Connection
    End Function

#End Region
End Class
