Imports System.Data.SqlClient
Imports Modules.Common

Public Class AmountApprovalAuthorityDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"
    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@FormID", SqlDbType.Int).Value = data(0)
            objCommand.Parameters.Add("@ApprovalID", SqlDbType.Int).Value = data(1)
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Amount", SqlDbType.Decimal).Value = data(3)
            objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@PreparedDate", SqlDbType.VarChar).Value = data(5)
            _RetVal = objDataBase.UpdateBySpParameters("SP_AMOUNT_APPROVAL_AUTHORITY_INSERT", objCommand)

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
            objCommand.Parameters.Add("@AmountApprovalAuthorityID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@FormID", SqlDbType.Int).Value = data(1)
            objCommand.Parameters.Add("@ApprovalID", SqlDbType.Int).Value = data(2)
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Amount", SqlDbType.Decimal).Value = data(4)
            objCommand.Parameters.Add("@ModifiedByID", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@ModifiedDate", SqlDbType.VarChar).Value = data(6)
            _RetVal = objDataBase.UpdateBySpParameters("SP_AMOUNT_APPROVAL_AUTHORITY_UPDATE", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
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

#End Region
End Class
