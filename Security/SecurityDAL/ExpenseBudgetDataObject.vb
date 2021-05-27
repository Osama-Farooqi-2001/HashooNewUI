Imports System.Data.SqlClient
Imports Modules.Common

Public Class ExpenseBudgetDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function GetStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_EXPENSE_BUDGET_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetListStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_EXPENSE_BUDGET_LIST_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetExpenseBudgetData(ByVal BEID As Long, ByVal FormID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Expense_Budget_ID", SqlDbType.BigInt).Value = BEID
            objCommand.Parameters.Add("@FormID", SqlDbType.BigInt).Value = FormID
            rst = objDataBase.FillDataSet("SP_EXPENSE_BUDGET_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_EXPENSE_BUDGET_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_EXPENSE_BUDGET_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectAllRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.GetTableBySp("SP_AMOUNT_APPROVAL_AUTHORITY_LIST_DATA")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectAllFormRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.GetTableBySp("SP_AMOUNT_APPROVAL_AUTHORITY_FORM_DATA")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectAllApprovalRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.GetTableBySp("SP_AMOUNT_APPROVAL_AUTHORITY_APPROVAL_DATA")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectAllUserRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.GetTableBySp("SP_AMOUNT_APPROVAL_AUTHORITY_USER_DATA")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetAmountApproval(ByVal params As ArrayList) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            rst = objDataBase.FillDataSet("SP_GET_AMOUNT_APPROVAL_AUTHORITY", objCommand, False)
            Return rst
        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetEBList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _FormID As String, ByVal _Status As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _TransactionStatus As String, ByVal _UserID As String, ByVal _PreparedByID As String, ByVal _DepartmentID As String, ByVal _BranchID As String, ByVal _DeptDetailID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status
            objCommand.Parameters.Add("@FormID", SqlDbType.VarChar).Value = _FormID
            objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = IIf(_SentTo = "", DBNull.Value, _SentTo)
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@TransactionStatusID", SqlDbType.BigInt).Value = IIf(_TransactionStatus = "", DBNull.Value, _TransactionStatus)
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID
            objCommand.Parameters.Add("@Prepared_By_ID", SqlDbType.VarChar).Value = IIf(_PreparedByID = "", DBNull.Value, _PreparedByID)
            objCommand.Parameters.Add("@Department_ID", SqlDbType.VarChar).Value = IIf(_DepartmentID = "", DBNull.Value, _DepartmentID)
            objCommand.Parameters.Add("@Branch_ID", SqlDbType.VarChar).Value = IIf(_BranchID = "", DBNull.Value, _BranchID)
            objCommand.Parameters.Add("@Department_Detail_ID", SqlDbType.VarChar).Value = IIf(_DeptDetailID = "", DBNull.Value, _DeptDetailID)

            rst = objDataBase.FillDataSet("SP_EXPENSE_BUDGET_LIST_DATA", objCommand, _strRecord, _maxRecord, "Expense_Budget")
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
