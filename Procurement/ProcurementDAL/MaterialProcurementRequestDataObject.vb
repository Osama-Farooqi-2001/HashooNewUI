Imports System.Data.SqlClient
Imports Modules.Common

Public Class MaterialProcurementRequestDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedure"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetPHFData(ByVal PHTransactionID As String) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Transaction_ID")
            paramValues.Add(PHTransactionID)

            rst = objDataBase.FillDataSet("SP_GET_PHF_DATA", param, paramValues)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_MPR_MASTER_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetDetailStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_MPR_DETAIL_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetMPRListStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_MPR_LIST_STARTUP_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetMPRList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _MPRTransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _TransactionStatus As String, ByVal _Customer As String, ByVal _SubDivision As String, ByVal _OutsourceServiceID As String, ByVal _UserID As String, ByVal _PHTransactionID As String, ByVal _Item As String, ByVal _POStatus As String, ByVal _POTransactionID As String, ByVal _PreparedByID As String, ByVal _DepartmentID As String, ByVal _ItemMode As String, ByVal _RequisitionTypeID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status
            objCommand.Parameters.Add("@MPR_Transaction_ID", SqlDbType.VarChar).Value = IIf(_MPRTransactionID = "", DBNull.Value, _MPRTransactionID)
            objCommand.Parameters.Add("@PH_Transaction_ID", SqlDbType.VarChar).Value = IIf(_PHTransactionID = "", DBNull.Value, _PHTransactionID)
            objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = IIf(_SentTo = "", DBNull.Value, _SentTo)
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@TransactionStatusID", SqlDbType.BigInt).Value = IIf(_TransactionStatus = "", DBNull.Value, _TransactionStatus)
            objCommand.Parameters.Add("@Customer", SqlDbType.VarChar).Value = IIf(_Customer = "", DBNull.Value, _Customer)
            objCommand.Parameters.Add("@Sub_Division_ID", SqlDbType.BigInt).Value = IIf(_SubDivision = "", DBNull.Value, _SubDivision)
            objCommand.Parameters.Add("@Outsource_Service_ID", SqlDbType.BigInt).Value = IIf(_OutsourceServiceID = "", DBNull.Value, _OutsourceServiceID)
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = IIf(_Item = "", DBNull.Value, _Item)
            objCommand.Parameters.Add("@PO_Status", SqlDbType.VarChar).Value = IIf(_POStatus = "", DBNull.Value, _POStatus)
            objCommand.Parameters.Add("@PO_Transaction_ID", SqlDbType.VarChar).Value = IIf(_POTransactionID = "", DBNull.Value, _POTransactionID)
            objCommand.Parameters.Add("@Prepared_By_ID", SqlDbType.VarChar).Value = IIf(_PreparedByID = "", DBNull.Value, _PreparedByID)
            objCommand.Parameters.Add("@Department_ID", SqlDbType.BigInt).Value = IIf(_DepartmentID = "", DBNull.Value, _DepartmentID)
            objCommand.Parameters.Add("@Item_Mode", SqlDbType.VarChar).Value = IIf(_ItemMode = "", DBNull.Value, _ItemMode)
            objCommand.Parameters.Add("@Requisition_Type_ID", SqlDbType.BigInt).Value = IIf(_RequisitionTypeID = "", DBNull.Value, _RequisitionTypeID)
            rst = objDataBase.FillDataSet("SP_MPR_LIST_DATA", objCommand, _strRecord, _maxRecord, "Material_Procurement_Request_Master")
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    'Public Function GetOutSourceServiceMasterData() As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        rst = objDataBase.FillDataSet("SP_GET_OUTSOURCE_SERVICE_MASTER_DATA", objCommand)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst
    '    End Try
    'End Function

    Public Function GetAttachmentDetailData(ByVal MPRID As Integer) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Material_Procurement_Request_ID")
            paramValues.Add(MPRID)
            rst = objDataBase.FillDataSet("SP_MPR_Attachment_DETAIL_DATA", param, paramValues)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function InsertAttachmentRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_MPR_ATTACHMENT_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateAttachmentRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_MPR_ATTACHMENT_DETAIL_UPDATE", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function DeleteAttachmentRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_MPR_ATTACHMENT_DETAIL_DELETE", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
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
            rst = objDataBase.ExecuteScalar("SP_MPR_MASTER_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertItemDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_MPR_ITEM_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertOutSourceServiceDetailRecord(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_MPR_OUTSOURCE_SERVICE_DETAIL_INSERT", objCommand, False)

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
            rst = objDataBase.ExecuteScalar("SP_MPR_MASTER_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteMPRItemDetail(ByVal MaterialProcurementRequestID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Material_Procurement_Request_ID", SqlDbType.BigInt).Value = MaterialProcurementRequestID
            rst = objDataBase.ExecuteNonQuery("SP_MPR_ITEM_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteMPROutSourceServiceDetail(ByVal MaterialProcurementRequestID As Long, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Material_Procurement_Request_ID", SqlDbType.BigInt).Value = MaterialProcurementRequestID
            rst = objDataBase.ExecuteNonQuery("SP_MPR_OUTSOURCE_SERVICE_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetItemData(ByVal CategoryID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Category_ID", SqlDbType.BigInt).Value = CategoryID
            rst = objDataBase.FillDataSet("SP_PROCUREMENT_GET_CATEGORY_ITEM_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetItemData(ByVal ItemID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = ItemID
            rst = objDataBase.FillDataSet("SP_GET_ITEM_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetMPRData(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            rst = objDataBase.FillDataSet("SP_MPR_MASTER_GET_DATA_BY_TRANSACTION", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetMPRData(ByVal MPRID As Long, ByVal PHTransID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Material_Procurement_Request_ID", SqlDbType.BigInt).Value = MPRID
            objCommand.Parameters.Add("@PH_Transaction_ID", SqlDbType.VarChar).Value = PHTransID
            rst = objDataBase.FillDataSet("SP_MPR_MASTER_GET_DATA", objCommand)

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

    Public Function GetReport(ByVal TransactionID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = TransactionID

            rst = objDataBase.FillDataSet("SP_MPR_MASTER_GET_REPORT", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetItemMasterData(ByVal status As String) As DataSet
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Status")
            paramValues.Add(Status)
            rst = objDataBase.FillDataSet("SP_GET_ITEM_ALL_DATA", param, paramValues)

            Return rst.ResultSet

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst.ResultSet

        End Try

    End Function

    Public Function GetSourcePHFItemDetailData(ByVal _PHFSourceTransactionID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@PHFSourceTransactionID", SqlDbType.VarChar).Value = _PHFSourceTransactionID

            rst = objDataBase.FillDataSet("SP_MATERIAL_PROCUREMENT_REQUEST_SOURCE_PHF_GET_ITEM_DATA", objCommand)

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
