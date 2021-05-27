Imports System.Data.SqlClient
Imports Comstar.Modules.Common

Public Class FinancialStatementDataObject

    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"
    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Note_ID", SqlDbType.VarChar).Value = data(0)
            objCommand.Parameters.Add("@Head", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Report_Type", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Sequence_No", SqlDbType.VarChar).Value = data(3)

            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(5)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(6)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_FINANCIAL_STATEMENT_MASTER_INSERT", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Financial_Statement_ID", SqlDbType.VarChar).Value = data(0)
            objCommand.Parameters.Add("@Note_ID", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Head", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Report_Type", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Sequence_No", SqlDbType.VarChar).Value = data(4)

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(6)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(7)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_FINANCIAL_STATEMENT_MASTER_UPDATE", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectAllRecord(ByVal Report_ID As Long) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.GetTableByQuery("select Financial_Statement_ID,Note_ID,RTM.Report_Type_Name,FSM.Report_Type_ID,Head,Sequence_No,(CASE WHEN Is_Active = 1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_Financial_Statement_Master FSM, SETUP_GENERAL_LEDGER_REPORT_TYPE_MASTER RTM where  RTM.Report_Type_ID=FSM.Report_Type_ID and FSM.Report_Type_ID =" & Report_ID & " order by 2")

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetNotes() As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("[SP_GET_Notes]", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetDetailStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_SETUP_FINANCIAL_STATEMENT_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function InsertFinancialStatementDetailRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Financial_Statement_ID", SqlDbType.VarChar).Value = data(0)
            objCommand.Parameters.Add("@Head_ID", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Formula_Symbol", SqlDbType.VarChar).Value = data(2)
            
            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_FINANCIAL_STATEMENT_DETAIL_INSERT", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetFinancialStatementDetailData(ByVal Note_ID As Long) As Result
        Dim rst As New Result()
        Dim param As New ArrayList()
        Dim paramValues As New ArrayList()
        Try
            param.Add("@Head_ID")
            paramValues.Add(Note_ID)

            rst = objDataBase.FillDataSet("SP_SETUP_FINANCIAL_STATEMENT_DETAIL_GET_DATA", param, paramValues)

            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function DeleteFinancialStatementDetailRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result()
        Dim objCommand As New SqlCommand()
        Try
            Dim param As Object = Nothing
            For Each param_loopVariable As Object In params
                param = param_loopVariable
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_FINANCIAL_STATEMENT_DETAIL_DELETE", objCommand, True)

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
