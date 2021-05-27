Imports System.Data.SqlClient
Imports Modules.Common

Public Class CommercialInvoiceDuplicateDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedure"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_COMMERCIAL_INVOICE_DUPLICATE_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function GetCommercialInvoiceDuplicateData(ByVal CommercialInvoiceDuplicateID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Commercial_Invoice_Duplicate_Detail_ID", SqlDbType.BigInt).Value = CommercialInvoiceDuplicateID
            rst = objDataBase.FillDataSet("SP_COMMERCIAL_INVOICE_DUPLICATE_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertCommercialInvoiceDuplicateDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_COMMERCIAL_INVOICE_DUPLICATE_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateCommercialInvoiceDuplicateDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_COMMERCIAL_INVOICE_DUPLICATE_DETAIL_UPDATE", objCommand, False)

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

#End Region

End Class
