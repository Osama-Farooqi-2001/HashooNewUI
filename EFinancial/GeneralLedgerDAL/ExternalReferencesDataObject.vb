Imports System.Data.SqlClient
Imports Modules.Common

Public Class ExternalReferencesDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function GetPHFPurposesAndCustomers() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("[SP_EXTERNAL_REF_GET_PHF_PURPOSE]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetFiscalYears() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("[SP_FINANCIAL_YEAR_MASTER_GET]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetPreparedByAuthorities(ByVal formID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Form_ID", SqlDbType.BigInt).Value = formID

            rst = objDataBase.FillDataSet("SP_EXTERNAL_REF_GET_PREPARED_BY_AUTHORITIES", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetExternalReferenceRecords(ByVal externalReferenceType As String, ByVal idSearchTerm As String, ByVal searchTerm As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@EXTERNAL_REF_TYPE", SqlDbType.VarChar).Value = externalReferenceType
            objCommand.Parameters.Add("@SEARCH_TERM", SqlDbType.VarChar).Value = searchTerm
            If idSearchTerm.Trim() = String.Empty Then
                objCommand.Parameters.Add("@ID_SEARCH_TERM", SqlDbType.VarChar).Value = DBNull.Value
            Else
                objCommand.Parameters.Add("@ID_SEARCH_TERM", SqlDbType.VarChar).Value = idSearchTerm

            End If
            rst = objDataBase.FillDataSet("SP_EXTERNAL_REF_GET", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetVoucherSummary(ByVal fiscalYearID As Integer, ByVal voucherType As String, ByVal startDate As String, ByVal endDate As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand

        Try
            objCommand.Parameters.Add("@Voucher_Type", SqlDbType.VarChar).Value = voucherType
            objCommand.Parameters.Add("@Financial_Year_ID", SqlDbType.BigInt).Value = fiscalYearID
            If startDate.Trim() = String.Empty Then
                objCommand.Parameters.Add("@START_DATE", SqlDbType.VarChar).Value = DBNull.Value
            Else

                objCommand.Parameters.Add("@START_DATE", SqlDbType.DateTime).Value = startDate

            End If
            If endDate.Trim() = String.Empty Then
                objCommand.Parameters.Add("@End_DATE", SqlDbType.VarChar).Value = DBNull.Value
            Else

                objCommand.Parameters.Add("@End_DATE", SqlDbType.DateTime).Value = endDate

            End If
            objCommand.CommandTimeout = 200
            rst = objDataBase.FillDataSet("[SP_VOUCHER_MASTER_GET_VOUCHER_SUMMARY]", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetBillsPayableVoucherDetail(ByVal billPayableVoucherID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Bills_Payable_Voucher_ID", SqlDbType.BigInt).Value = billPayableVoucherID

            rst = objDataBase.FillDataSet("SP_BILLS_PAYABLE_VOUCHER_MASTER_GET_INVOICE_DETAIL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetPendingCounts(ByVal userid As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@USER_ID", SqlDbType.VarChar).Value = userid
            rst = objDataBase.FillDataSet("SP_ALL_VOUCHER_MASTER_GET_COUNT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetMaxVoucherDate(ByVal fiscalYearID As Integer, ByVal voucherType As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Voucher_Type", SqlDbType.VarChar).Value = voucherType
            objCommand.Parameters.Add("@Financial_Year_ID", SqlDbType.BigInt).Value = fiscalYearID

            rst = objDataBase.FillDataSet("[SP_ALL_VOUCHER_MASTER_GET_LAST_DATE]", objCommand)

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
