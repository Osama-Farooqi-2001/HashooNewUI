Imports System.Data.SqlClient
Imports Modules.Common

Public Class PaymentAdviceDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedure"
    '----------------------- Form's Methods
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetConnection() As SqlConnection
        Return objDataBase.Connection
    End Function

    Public Function GetStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_PAYMENT_ADVICE_MASTER_STARTUP_DATA", objCommand)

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
            rst = objDataBase.ExecuteScalar("SP_PAYMENT_ADVICE_MASTER_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertPaymentAdvicePODetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_PAYMENT_ADVICE_PO_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetPAData(ByVal PAID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Payment_Advice_ID", SqlDbType.BigInt).Value = PAID
            rst = objDataBase.FillDataSet("SP_PAYMENT_ADVICE_MASTER_GET_DATA", objCommand)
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
            rst = objDataBase.ExecuteScalar("SP_PAYMENT_ADVICE_MASTER_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeletePaymentADvicePODetail(ByVal PaymentAdviceID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Payment_Advice_ID", SqlDbType.BigInt).Value = PaymentAdviceID
            rst = objDataBase.ExecuteNonQuery("SP_PAYMENT_ADVICE_PO_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetPAData(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            rst = objDataBase.FillDataSet("SP_PAYMENT_ADVICE_MASTER_GET_DATA_BY_TRANSACTION", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    

    Public Function GetPOMasterData() As DataSet
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            'param.Add("Status")
            'paramValues.Add(status)
            rst = objDataBase.FillDataSet("SP_PAYMENT_ADVICE_GET_PO_ALL_DATA", param, paramValues)

            Return rst.ResultSet

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst.ResultSet

        End Try

    End Function

    Public Function Get_PO_Data(ByVal params As ArrayList) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            rst = objDataBase.FillDataSet("SP_PAYMENT_ADVICE_GET_PO_DATA_BY_TRANSACTION_ID", objCommand, False)
            Return rst
        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    '----------------------- List Methods
    Public Function GetPaymentAdviceList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _FormID As String, ByVal _Status As String, ByVal _SATransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _UserID As String, ByVal _POTransactionID As String, ByVal _Supplier As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status
            '' objCommand.Parameters.Add("@FormID", SqlDbType.VarChar).Value = _FormID
            If _SATransactionID.Trim = String.Empty Then
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = DBNull.Value
            Else
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = _SATransactionID
            End If

            objCommand.Parameters.Add("@PO_Transaction_ID", SqlDbType.VarChar).Value = IIf(_POTransactionID = "", DBNull.Value, _POTransactionID)
            objCommand.Parameters.Add("@Supplier", SqlDbType.VarChar).Value = _Supplier

            objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = IIf(_SentTo = "", DBNull.Value, _SentTo)
            objCommand.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = _ToDate
            ''objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID

            rst = objDataBase.FillDataSet("SP_PAYMENT_ADVICE_LIST_DATA", objCommand, _strRecord, _maxRecord, "PAYMENT_ADVICE_MASTER")
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

#End Region
End Class

'Public Function GetPOMasterData() As DataSet
'    Dim rst As New Result
'    Dim param As New ArrayList
'    Dim paramValues As New ArrayList
'    Try
'        'param.Add("Status")
'        'paramValues.Add(status)
'        rst = objDataBase.FillDataSet("SP_GET_Purchase_Order_Transaction_ID_List", param, paramValues)

'        Return rst.ResultSet

'    Catch ex As Exception
'        rst.IsSuccessful = False
'        rst.Message = ex.Message
'        Return rst.ResultSet

'    End Try

'End Function

'Public Function GetPOAmount(ByVal params As ArrayList) As Result
'    Dim rst As Result
'    Dim objCommand As New SqlCommand
'    Try
'        Dim param As Object
'        For Each param In params
'            objCommand.Parameters.Add(param)
'        Next
'        rst = objDataBase.FillDataSet("GET_PO_AMOUNT_BY_TRANSACTION_ID", objCommand, False)
'        Return rst
'    Catch ex As Exception
'        ex.ToString()
'    Finally
'        objCommand = Nothing
'    End Try
'End Function

'Public Function GetPayAmount(ByVal params As ArrayList) As Result
'    Dim rst As Result
'    Dim objCommand As New SqlCommand
'    Try
'        Dim param As Object
'        For Each param In params
'            objCommand.Parameters.Add(param)
'        Next
'        rst = objDataBase.FillDataSet("GET_PA_PAY_AMOUNT_BY_PO_TRANSACTION_ID", objCommand, False)
'        Return rst
'    Catch ex As Exception
'        ex.ToString()
'    Finally
'        objCommand = Nothing
'    End Try
'End Function
'Public Function GetDetailStartUpData() As Result
'    Dim rst As New Result
'    Dim objCommand As New SqlCommand
'    Try
'        rst = objDataBase.FillDataSet("SP_MPR_DETAIL_STARTUP_DATA", objCommand)

'        Return rst

'    Catch ex As Exception
'        rst.IsSuccessful = False
'        rst.Message = ex.Message
'        Return rst

'    End Try

'End Function
