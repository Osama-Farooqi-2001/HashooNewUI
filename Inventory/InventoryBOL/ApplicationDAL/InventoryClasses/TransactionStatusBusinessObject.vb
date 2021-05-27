Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Inventory.InventoryBOL
Imports System.Web

Public Class TransactionStatusBusinessObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

    Public Sub New()
        objDataBase = New SqlDataAccessLayer(Connections.INVENTORY)
    End Sub

    'Public Function GetMRRTransactionData(ByVal Status As String, _
    '                                      ByVal Transaction_ID As String, _
    '                                      ByVal OriginType As String, _
    '                                      ByVal OriginID As Nullable(Of Int64), _
    '                                      ByVal External_Ref_No1 As String, _
    '                                      ByVal Purpose_ID As Nullable(Of Int64), _
    '                                      ByVal ItemIssueStatus As String, _
    '                                      ByVal UserName As String, _
    '                                      ByVal FromDate As Nullable(Of Date), _
    '                                      ByVal ToDate As Nullable(Of Date), _
    '                                      ByVal Item As String, _
    '                                      ByVal PreparedByID As String, _
    '                                      ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _srcTable As String) As Result
    Public Function GetMRRTransactionData(ByVal Status As String, _
                                      ByVal Transaction_ID As String, _
                                      ByVal OriginType As String, _
                                      ByVal OriginID As Nullable(Of Int64), _
                                      ByVal UserID As String, _
                                      ByVal SentTo As Long, _
                                      ByVal FromDate As Nullable(Of Date), _
                                      ByVal ToDate As Nullable(Of Date), _
                                      ByVal Item As String, _
                                      ByVal PreparedByID As String, _
                                      ByVal _strRecord As Integer, _
                                      ByVal _formID As Integer
                                      ) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            If Not String.IsNullOrEmpty(Transaction_ID) Then
                objCommand.Parameters.Add("@TransactionID", SqlDbType.VarChar).Value = Transaction_ID
            Else
                objCommand.Parameters.Add("@TransactionID", SqlDbType.VarChar).Value = "-1"
            End If
            objCommand.Parameters.Add("@OriginType", SqlDbType.VarChar).Value = OriginType
            ''objCommand.Parameters.Add("@External_Ref_No1", SqlDbType.VarChar).Value = External_Ref_No1
            ''objCommand.Parameters.Add("@ItemIssueStatus", SqlDbType.VarChar).Value = ItemIssueStatus
            'objCommand.Parameters.Add("@UserName", SqlDbType.VarChar).Value = UserName
            objCommand.Parameters.Add("@ItemID", SqlDbType.VarChar).Value = Item
            objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = PreparedByID

            If OriginID.HasValue Then
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = OriginID
            Else
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = UserID

            objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = SentTo

            If FromDate.HasValue Then
                objCommand.Parameters.Add("@From_Date", SqlDbType.SmallDateTime).Value = FromDate
            Else
                objCommand.Parameters.Add("@From_Date", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If
            If ToDate.HasValue Then
                objCommand.Parameters.Add("@To_Date", SqlDbType.SmallDateTime).Value = ToDate
            Else
                objCommand.Parameters.Add("@To_Date", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If

            objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = _strRecord

            objCommand.Parameters.Add("@Form_Id", SqlDbType.Int).Value = _formID

            rst = objDataBase.FillDataSet("SP_MRR_List_DATA", objCommand, False)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetIssueListWebMethodData(ByVal User_ID As String, Optional ByVal OriginType As String = "") As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@OriginType", SqlDbType.VarChar).Value = OriginType
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID
            rst = objDataBase.FillDataSet("SP_GET_ISSUE_REQUEST_ORIGIN_TYPE_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function


    Public Function GetGatePassListWebMethodData(Optional ByVal OriginType As String = "") As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@OriginType", SqlDbType.VarChar).Value = OriginType
            rst = objDataBase.FillDataSet("SP_GET_GATE_PASS_LIST_FILTERS_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetIssueListItemWebMethodData(Optional ByVal OriginType As String = "") As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@OriginType", SqlDbType.VarChar).Value = OriginType
            rst = objDataBase.FillDataSet("SP_ISSUE_LIST_ITEM_FILTERS_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function InsertReceiptSourceDetailRecord(ByVal params As ArrayList, ByVal con As SqlConnection) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.Connection = con
            'objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_RECEIPT_SOURCE_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteReceiptSourceDetail(ByVal ReceiptTransactionID As String, ByVal con As SqlConnection) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Connection = con
            'objCommand.Transaction = trans
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = ReceiptTransactionID
            rst = objDataBase.ExecuteNonQuery("SP_RECEIPT_SOURCE_DETAIL_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetPurchaseReturnTransactionDataExcel(ByVal Status As String, _
                                          ByVal Transaction_ID As String, _
                                          ByVal OriginType As String, _
                                          ByVal OriginID As Nullable(Of Int64), _
                                          ByVal From_Site_ID As Nullable(Of Int64), _
                                          ByVal External_Ref_No2 As String, _
                                          ByVal CRCCode As String, _
                                          ByVal Document_ID As Nullable(Of Int64), _
                                          ByVal Warehouse_ID As Nullable(Of Int64), _
                                          ByVal Service_ID As Nullable(Of Int64), _
                                          ByVal Purpose_ID As Nullable(Of Int64), _
                                          ByVal External_Ref_No1 As String, _
                                          ByVal UserName As String, _
                                          ByVal FromDate As Nullable(Of Date), _
                                          ByVal ToDate As Nullable(Of Date), _
                                          ByVal PreparedByID As String, _
                                          ByVal Projection_Code As String, _
                                          ByVal Item As String, _
                                          ByVal _srcTable As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@OriginType", SqlDbType.VarChar).Value = OriginType
            objCommand.Parameters.Add("@External_Ref_No2", SqlDbType.VarChar).Value = External_Ref_No2
            objCommand.Parameters.Add("@External_Ref_No1", SqlDbType.VarChar).Value = External_Ref_No1
            '' objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = PreparedByID
            objCommand.Parameters.Add("@Projection_Code", SqlDbType.VarChar).Value = Projection_Code
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item
            objCommand.Parameters.Add("@UserName", SqlDbType.VarChar).Value = UserName

            If OriginID.HasValue Then
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = OriginID
            Else
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If From_Site_ID.HasValue Then
                objCommand.Parameters.Add("@From_Site_ID", SqlDbType.BigInt).Value = From_Site_ID
            Else
                objCommand.Parameters.Add("@From_Site_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            objCommand.Parameters.Add("@CRCCode", SqlDbType.VarChar).Value = CRCCode

            If Warehouse_ID.HasValue Then
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = Warehouse_ID
            Else
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If Document_ID.HasValue Then
                objCommand.Parameters.Add("@Document_ID", SqlDbType.BigInt).Value = Document_ID
            Else
                objCommand.Parameters.Add("@Document_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If Service_ID.HasValue Then
                objCommand.Parameters.Add("@Service_ID", SqlDbType.BigInt).Value = Service_ID
            Else
                objCommand.Parameters.Add("@Service_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If Purpose_ID.HasValue Then
                objCommand.Parameters.Add("@Purpose_ID", SqlDbType.BigInt).Value = Purpose_ID
            Else
                objCommand.Parameters.Add("@Purpose_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If FromDate.HasValue Then
                objCommand.Parameters.Add("@FromDate", SqlDbType.SmallDateTime).Value = FromDate
            Else
                objCommand.Parameters.Add("@FromDate", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If
            If ToDate.HasValue Then
                objCommand.Parameters.Add("@ToDate", SqlDbType.SmallDateTime).Value = ToDate
            Else
                objCommand.Parameters.Add("@ToDate", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If

            objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = PreparedByID



            'rst = objDataBase.FillDataSet("SP_ISSUE_List_DATA", objCommand, _strRecord, _maxRecord, _srcTable)
            rst = objDataBase.FillDataSet("SP_PURCHASE_RETURN_LIST_DATA_EXCEL", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetISSUETransactionDataExcel(ByVal Status As String, _
                                          ByVal Transaction_ID As String, _
                                          ByVal OriginType As String, _
                                          ByVal OriginID As Nullable(Of Int64), _
                                          ByVal From_Site_ID As Nullable(Of Int64), _
                                          ByVal External_Ref_No2 As String, _
                                          ByVal CRCCode As String, _
                                          ByVal Document_ID As Nullable(Of Int64), _
                                          ByVal Warehouse_ID As Nullable(Of Int64), _
                                          ByVal Service_ID As Nullable(Of Int64), _
                                          ByVal Purpose_ID As Nullable(Of Int64), _
                                          ByVal External_Ref_No1 As String, _
                                          ByVal UserName As String, _
                                          ByVal FromDate As Nullable(Of Date), _
                                          ByVal ToDate As Nullable(Of Date), _
                                          ByVal PreparedByID As String, _
                                          ByVal Projection_Code As String, _
                                          ByVal Item As String, _
                                          ByVal _srcTable As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@OriginType", SqlDbType.VarChar).Value = OriginType
            objCommand.Parameters.Add("@External_Ref_No2", SqlDbType.VarChar).Value = External_Ref_No2
            objCommand.Parameters.Add("@External_Ref_No1", SqlDbType.VarChar).Value = External_Ref_No1
            '' objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = PreparedByID
            objCommand.Parameters.Add("@Projection_Code", SqlDbType.VarChar).Value = Projection_Code
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item
            objCommand.Parameters.Add("@UserName", SqlDbType.VarChar).Value = UserName

            If OriginID.HasValue Then
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = OriginID
            Else
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If From_Site_ID.HasValue Then
                objCommand.Parameters.Add("@From_Site_ID", SqlDbType.BigInt).Value = From_Site_ID
            Else
                objCommand.Parameters.Add("@From_Site_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            objCommand.Parameters.Add("@CRCCode", SqlDbType.VarChar).Value = CRCCode

            If Warehouse_ID.HasValue Then
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = Warehouse_ID
            Else
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If Document_ID.HasValue Then
                objCommand.Parameters.Add("@Document_ID", SqlDbType.BigInt).Value = Document_ID
            Else
                objCommand.Parameters.Add("@Document_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If Service_ID.HasValue Then
                objCommand.Parameters.Add("@Service_ID", SqlDbType.BigInt).Value = Service_ID
            Else
                objCommand.Parameters.Add("@Service_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If Purpose_ID.HasValue Then
                objCommand.Parameters.Add("@Purpose_ID", SqlDbType.BigInt).Value = Purpose_ID
            Else
                objCommand.Parameters.Add("@Purpose_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If FromDate.HasValue Then
                objCommand.Parameters.Add("@FromDate", SqlDbType.SmallDateTime).Value = FromDate
            Else
                objCommand.Parameters.Add("@FromDate", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If
            If ToDate.HasValue Then
                objCommand.Parameters.Add("@ToDate", SqlDbType.SmallDateTime).Value = ToDate
            Else
                objCommand.Parameters.Add("@ToDate", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If

            objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = PreparedByID



            'rst = objDataBase.FillDataSet("SP_ISSUE_List_DATA", objCommand, _strRecord, _maxRecord, _srcTable)
            rst = objDataBase.FillDataSet("SP_ISSUE_LIST_DATA_EXCEL", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
    Public Function GetISSUETransactionData(ByVal Status As String, _
                                          ByVal Transaction_ID As String, _
                                          ByVal OriginType As String, _
                                          ByVal OriginID As Nullable(Of Int64), _
                                          ByVal From_Site_ID As Nullable(Of Int64), _
                                          ByVal External_Ref_No2 As String, _
                                          ByVal CRCCode As String, _
                                          ByVal Document_ID As Nullable(Of Int64), _
                                          ByVal Warehouse_ID As Nullable(Of Int64), _
                                          ByVal Service_ID As Nullable(Of Int64), _
                                          ByVal Purpose_ID As Nullable(Of Int64), _
                                          ByVal External_Ref_No1 As String, _
                                          ByVal UserName As String, _
                                          ByVal FromDate As Nullable(Of Date), _
                                          ByVal ToDate As Nullable(Of Date), _
                                          ByVal PreparedByID As String, _
                                          ByVal Projection_Code As String, _
                                          ByVal Item As String, _
                                          ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _srcTable As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@startRowIndex", SqlDbType.VarChar).Value = _strRecord
            objCommand.Parameters.Add("@pageSize", SqlDbType.VarChar).Value = _maxRecord

            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@OriginType", SqlDbType.VarChar).Value = OriginType
            objCommand.Parameters.Add("@External_Ref_No2", SqlDbType.VarChar).Value = External_Ref_No2
            objCommand.Parameters.Add("@External_Ref_No1", SqlDbType.VarChar).Value = External_Ref_No1
            '' objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = PreparedByID
            objCommand.Parameters.Add("@Projection_Code", SqlDbType.VarChar).Value = Projection_Code
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item
            objCommand.Parameters.Add("@UserName", SqlDbType.VarChar).Value = UserName

            If OriginID.HasValue Then
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = OriginID
            Else
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If From_Site_ID.HasValue Then
                objCommand.Parameters.Add("@From_Site_ID", SqlDbType.BigInt).Value = From_Site_ID
            Else
                objCommand.Parameters.Add("@From_Site_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            objCommand.Parameters.Add("@CRCCode", SqlDbType.VarChar).Value = CRCCode

            If Warehouse_ID.HasValue Then
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = Warehouse_ID
            Else
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If Document_ID.HasValue Then
                objCommand.Parameters.Add("@Document_ID", SqlDbType.BigInt).Value = Document_ID
            Else
                objCommand.Parameters.Add("@Document_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If Service_ID.HasValue Then
                objCommand.Parameters.Add("@Service_ID", SqlDbType.BigInt).Value = Service_ID
            Else
                objCommand.Parameters.Add("@Service_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If Purpose_ID.HasValue Then
                objCommand.Parameters.Add("@Purpose_ID", SqlDbType.BigInt).Value = Purpose_ID
            Else
                objCommand.Parameters.Add("@Purpose_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If FromDate.HasValue Then
                objCommand.Parameters.Add("@FromDate", SqlDbType.SmallDateTime).Value = FromDate
            Else
                objCommand.Parameters.Add("@FromDate", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If
            If ToDate.HasValue Then
                objCommand.Parameters.Add("@ToDate", SqlDbType.SmallDateTime).Value = ToDate
            Else
                objCommand.Parameters.Add("@ToDate", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If

            objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = PreparedByID



            'rst = objDataBase.FillDataSet("SP_ISSUE_List_DATA", objCommand, _strRecord, _maxRecord, _srcTable)
            rst = objDataBase.FillDataSet("SP_ISSUE_List_DATA", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetPurchaseReturnTransactionData(ByVal Status As String, _
                                          ByVal Transaction_ID As String, _
                                          ByVal OriginType As String, _
                                          ByVal OriginID As Nullable(Of Int64), _
                                          ByVal From_Site_ID As Nullable(Of Int64), _
                                          ByVal External_Ref_No2 As String, _
                                          ByVal CRCCode As String, _
                                          ByVal Document_ID As Nullable(Of Int64), _
                                          ByVal Warehouse_ID As Nullable(Of Int64), _
                                          ByVal Service_ID As Nullable(Of Int64), _
                                          ByVal Purpose_ID As Nullable(Of Int64), _
                                          ByVal External_Ref_No1 As String, _
                                          ByVal UserName As String, _
                                          ByVal FromDate As Nullable(Of Date), _
                                          ByVal ToDate As Nullable(Of Date), _
                                          ByVal PreparedByID As String, _
                                          ByVal Projection_Code As String, _
                                          ByVal Item As String, _
                                          ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _srcTable As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@startRowIndex", SqlDbType.VarChar).Value = _strRecord
            objCommand.Parameters.Add("@pageSize", SqlDbType.VarChar).Value = _maxRecord

            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@OriginType", SqlDbType.VarChar).Value = OriginType
            objCommand.Parameters.Add("@External_Ref_No2", SqlDbType.VarChar).Value = External_Ref_No2
            objCommand.Parameters.Add("@External_Ref_No1", SqlDbType.VarChar).Value = External_Ref_No1
            '' objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = PreparedByID
            objCommand.Parameters.Add("@Projection_Code", SqlDbType.VarChar).Value = Projection_Code
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item
            objCommand.Parameters.Add("@UserName", SqlDbType.VarChar).Value = UserName

            If OriginID.HasValue Then
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = OriginID
            Else
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If From_Site_ID.HasValue Then
                objCommand.Parameters.Add("@From_Site_ID", SqlDbType.BigInt).Value = From_Site_ID
            Else
                objCommand.Parameters.Add("@From_Site_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            objCommand.Parameters.Add("@CRCCode", SqlDbType.VarChar).Value = CRCCode

            If Warehouse_ID.HasValue Then
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = Warehouse_ID
            Else
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If Document_ID.HasValue Then
                objCommand.Parameters.Add("@Document_ID", SqlDbType.BigInt).Value = Document_ID
            Else
                objCommand.Parameters.Add("@Document_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If Service_ID.HasValue Then
                objCommand.Parameters.Add("@Service_ID", SqlDbType.BigInt).Value = Service_ID
            Else
                objCommand.Parameters.Add("@Service_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If Purpose_ID.HasValue Then
                objCommand.Parameters.Add("@Purpose_ID", SqlDbType.BigInt).Value = Purpose_ID
            Else
                objCommand.Parameters.Add("@Purpose_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If FromDate.HasValue Then
                objCommand.Parameters.Add("@FromDate", SqlDbType.SmallDateTime).Value = FromDate
            Else
                objCommand.Parameters.Add("@FromDate", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If
            If ToDate.HasValue Then
                objCommand.Parameters.Add("@ToDate", SqlDbType.SmallDateTime).Value = ToDate
            Else
                objCommand.Parameters.Add("@ToDate", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If

            objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = PreparedByID



            'rst = objDataBase.FillDataSet("SP_ISSUE_List_DATA", objCommand, _strRecord, _maxRecord, _srcTable)
            rst = objDataBase.FillDataSet("SP_PURCHASE_RETURN_LIST_DATA", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetReceiptTransactionData(ByVal Status As String, _
                                          ByVal Transaction_ID As String, _
                                          ByVal OriginType As String, _
                                          ByVal OriginID As Integer, _
                                          ByVal From_Site_ID As Integer, _
                                          ByVal External_Ref_No1 As String, _
                                          ByVal PreparedByID As String, _
                                          ByVal Document_ID As String, _
                                          ByVal Warehouse_ID As Integer, _
                                          ByVal External_Ref_No2 As String, _
                                          ByVal UserName As String, _
                                          ByVal Item As String, _
                                          ByVal FromDate As String, _
                                          ByVal ToDate As String, _
                                          ByVal PO_ID As String,
                                          ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _srcTable As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@startRowIndex", SqlDbType.VarChar).Value = _strRecord
            objCommand.Parameters.Add("@pageSize", SqlDbType.VarChar).Value = _maxRecord

            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@OriginType", SqlDbType.VarChar).Value = OriginType
            'objCommand.Parameters.Add("@External_Ref_No1", SqlDbType.VarChar).Value = External_Ref_No1
            objCommand.Parameters.Add("@External_Ref_No1", SqlDbType.VarChar).Value = PO_ID
            ''objCommand.Parameters.Add("@Source_Ref_No", SqlDbType.VarChar).Value = Source_Ref_No
            objCommand.Parameters.Add("@External_Ref_No2", SqlDbType.VarChar).Value = External_Ref_No2
            objCommand.Parameters.Add("@UserName", SqlDbType.VarChar).Value = UserName
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item

            objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = PreparedByID

            If OriginID <> 0 Then
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = OriginID
            Else
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If From_Site_ID <> 0 Then
                objCommand.Parameters.Add("@From_Site_ID", SqlDbType.BigInt).Value = From_Site_ID
            Else
                objCommand.Parameters.Add("@From_Site_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            'If PH_Link_Detail_ID.HasValue Then
            '    objCommand.Parameters.Add("@PH_Link_Detail_ID", SqlDbType.BigInt).Value = PH_Link_Detail_ID
            'Else
            '    objCommand.Parameters.Add("@PH_Link_Detail_ID", SqlDbType.BigInt).Value = DBNull.Value
            'End If

            If Warehouse_ID <> 0 Then
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = Warehouse_ID
            Else
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If Document_ID <> Nothing And Document_ID <> "" Then
                objCommand.Parameters.Add("@Document_ID", SqlDbType.VarChar).Value = Document_ID
            Else
                objCommand.Parameters.Add("@Document_ID", SqlDbType.VarChar).Value = DBNull.Value
            End If

            'objCommand.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = FromDate

            'objCommand.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = ToDate

            If FromDate <> "" Then
                objCommand.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = FromDate
            Else
                objCommand.Parameters.Add("@FromDate", SqlDbType.VarChar).Value = DBNull.Value
            End If
            If ToDate <> "" Then
                objCommand.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = ToDate
            Else
                objCommand.Parameters.Add("@ToDate", SqlDbType.VarChar).Value = DBNull.Value
            End If

            If PO_ID <> "" Then
                objCommand.Parameters.Add("@PO_ID", SqlDbType.NVarChar).Value = PO_ID
            Else
                objCommand.Parameters.Add("@PO_ID", SqlDbType.NVarChar).Value = DBNull.Value
            End If

            'rst = objDataBase.FillDataSet("[SP_RECEIPT_List_DATA]", objCommand, _strRecord, _maxRecord, _srcTable)
            rst = objDataBase.FillDataSet("[SP_RECEIPT_List_DATA]", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetOrginTypeID(ByVal OriginTypeID As String, ByVal ID As String, ByVal Company_ID As Integer, ByVal Property_ID As Integer) As Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As Result
        Try
            param.Add("@OriginTypeID")
            paramValues.Add(OriginTypeID)
            param.Add("@ID")
            paramValues.Add(ID)

            param.Add("@Company_ID")
            paramValues.Add(Company_ID)

            param.Add("@Property_ID")
            paramValues.Add(Property_ID)


            _ds = objDataBase.FillDataSet("SP_GET_ORGIN_TYPE_ID", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetReceiptTransactionDataExcel(ByVal CRCCode As String, _
                                          ByVal Status As String, _
                                          ByVal Transaction_ID As String, _
                                          ByVal OriginType As String, _
                                          ByVal OriginID As Nullable(Of Int64), _
                                          ByVal From_Site_ID As Nullable(Of Int64), _
                                          ByVal External_Ref_No1 As String, _
                                          ByVal PreparedByID As String, _
                                          ByVal Document_ID As Nullable(Of Int64), _
                                          ByVal Warehouse_ID As Nullable(Of Int64), _
                                          ByVal External_Ref_No2 As String, _
                                          ByVal UserName As String, _
                                          ByVal Item As String, _
                                          ByVal FromDate As Nullable(Of Date), _
                                          ByVal ToDate As Nullable(Of Date), _
                                          ByVal _srcTable As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@CRCCode", SqlDbType.VarChar).Value = CRCCode
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@OriginType", SqlDbType.VarChar).Value = OriginType
            objCommand.Parameters.Add("@External_Ref_No1", SqlDbType.VarChar).Value = External_Ref_No1
            ''objCommand.Parameters.Add("@Source_Ref_No", SqlDbType.VarChar).Value = Source_Ref_No
            objCommand.Parameters.Add("@External_Ref_No2", SqlDbType.VarChar).Value = External_Ref_No2
            objCommand.Parameters.Add("@UserName", SqlDbType.VarChar).Value = UserName
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item


            objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = PreparedByID


            If OriginID.HasValue Then
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = OriginID
            Else
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If From_Site_ID.HasValue Then
                objCommand.Parameters.Add("@From_Site_ID", SqlDbType.BigInt).Value = From_Site_ID
            Else
                objCommand.Parameters.Add("@From_Site_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            'If PH_Link_Detail_ID.HasValue Then
            '    objCommand.Parameters.Add("@PH_Link_Detail_ID", SqlDbType.BigInt).Value = PH_Link_Detail_ID
            'Else
            '    objCommand.Parameters.Add("@PH_Link_Detail_ID", SqlDbType.BigInt).Value = DBNull.Value
            'End If

            If Warehouse_ID.HasValue Then
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = Warehouse_ID
            Else
                objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If Document_ID.HasValue Then
                objCommand.Parameters.Add("@Document_ID", SqlDbType.BigInt).Value = Document_ID
            Else
                objCommand.Parameters.Add("@Document_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            '  ByVal Purpose_ID As Nullable(Of Int64), _
            'If Purpose_ID.HasValue Then
            '    objCommand.Parameters.Add("@Purpose_ID", SqlDbType.BigInt).Value = Purpose_ID
            'Else
            '    objCommand.Parameters.Add("@Purpose_ID", SqlDbType.BigInt).Value = DBNull.Value
            'End If

            If FromDate.HasValue Then
                objCommand.Parameters.Add("@FromDate", SqlDbType.SmallDateTime).Value = FromDate
            Else
                objCommand.Parameters.Add("@FromDate", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If
            If ToDate.HasValue Then
                objCommand.Parameters.Add("@ToDate", SqlDbType.SmallDateTime).Value = ToDate
            Else
                objCommand.Parameters.Add("@ToDate", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If

            'rst = objDataBase.FillDataSet("[SP_RECEIPT_List_DATA]", objCommand, _strRecord, _maxRecord, _srcTable)
            rst = objDataBase.FillDataSet("[SP_RECEIPT_LIST_DATA_EXCEL]", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetMaterialDispatchTransactionData(ByVal Status As String, _
                                         ByVal Transaction_ID As String, _
                                         ByVal OriginType As String, _
                                         ByVal OriginID As Nullable(Of Int64), _
                                         ByVal Purpose_ID As Nullable(Of Int64), _
                                         ByVal Source_Ref_No As String, _
                                         ByVal UserName As String, _
                                         ByVal Item As String, _
                                         ByVal FromDate As Nullable(Of Date), _
                                         ByVal ToDate As Nullable(Of Date), _
                                         ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _srcTable As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@OriginType", SqlDbType.VarChar).Value = OriginType
            objCommand.Parameters.Add("@Source_Ref_No", SqlDbType.VarChar).Value = Source_Ref_No
            objCommand.Parameters.Add("@UserName", SqlDbType.VarChar).Value = UserName
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item

            If OriginID.HasValue Then
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = OriginID
            Else
                objCommand.Parameters.Add("@OriginID", SqlDbType.BigInt).Value = DBNull.Value
            End If


            If Purpose_ID.HasValue Then
                objCommand.Parameters.Add("@Purpose_ID", SqlDbType.BigInt).Value = Purpose_ID
            Else
                objCommand.Parameters.Add("@Purpose_ID", SqlDbType.BigInt).Value = DBNull.Value
            End If

            If FromDate.HasValue Then
                objCommand.Parameters.Add("@FromDate", SqlDbType.SmallDateTime).Value = FromDate
            Else
                objCommand.Parameters.Add("@FromDate", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If
            If ToDate.HasValue Then
                objCommand.Parameters.Add("@ToDate", SqlDbType.SmallDateTime).Value = ToDate
            Else
                objCommand.Parameters.Add("@ToDate", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If

            rst = objDataBase.FillDataSet("[SP_Material_Dispatch_List_DATA]", objCommand, _strRecord, _maxRecord, _srcTable)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    <System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, True)> _
    Function GetInspectionTransactionData(ByVal startRowIndex As Integer, ByVal maximumRows As Integer, _
                                        ByVal Status As String, _
                                        ByVal Transaction_ID As String, _
                                        ByVal UserName As String, _
                                        ByVal MPRTransactionID As String, _
                                        ByVal POTransactionID As String, _
                                        ByVal Item As String, _
                                        ByVal FromDate As Nullable(Of Date), _
                                        ByVal ToDate As Nullable(Of Date), _
                                        ByRef Total As Integer) As DataTable

        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@UserName", SqlDbType.VarChar).Value = UserName
            objCommand.Parameters.Add("@MPRTransactionID", SqlDbType.VarChar).Value = MPRTransactionID
            objCommand.Parameters.Add("@POTransactionID", SqlDbType.VarChar).Value = POTransactionID
            objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item

            If FromDate.HasValue Then
                objCommand.Parameters.Add("@FromDate", SqlDbType.SmallDateTime).Value = FromDate
            Else
                objCommand.Parameters.Add("@FromDate", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If
            If ToDate.HasValue Then
                objCommand.Parameters.Add("@ToDate", SqlDbType.SmallDateTime).Value = ToDate
            Else
                objCommand.Parameters.Add("@ToDate", SqlDbType.SmallDateTime).Value = DBNull.Value
            End If
            'objCommand.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = CInt(startRowIndex / maximumRows) + 1
            objCommand.Parameters.Add("@CurrentPage", SqlDbType.Int).Value = 0
            objCommand.Parameters.Add("@PageSize", SqlDbType.Int).Value = maximumRows
            objCommand.Parameters.Add("@RowsAffected", SqlDbType.Int).Direction = ParameterDirection.Output
            rst = objDataBase.FillDataSet("[SP_INSPECTION_List_DATA]", objCommand)
            Total = rst.ResultSet.Tables(0).Rows(0)(0)
            HttpContext.Current.Items("IRFrowCount") = Total

            Return rst.ResultSet.Tables(1)

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return Nothing
        Finally
            objCommand = Nothing
        End Try
    End Function

    Function GetInspectionTransactionDataCount(ByVal startRowIndex As Integer, ByVal maximumRows As Integer, _
                                          ByVal Status As String, _
                                          ByVal Transaction_ID As String, _
                                          ByVal UserName As String, _
                                          ByVal MPRTransactionID As String, _
                                          ByVal POTransactionID As String, _
                                          ByVal Item As String, _
                                          ByVal FromDate As Nullable(Of Date), _
                                          ByVal ToDate As Nullable(Of Date), _
                                          ByRef Total As Integer) As Integer
        Total = CType(HttpContext.Current.Items("IRFrowCount"), Integer)
        Return Total
    End Function

    Public Function GetReciptListBranch(ByVal EmployeeID) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = EmployeeID

            rst = objDataBase.FillDataSet("SP_GET_RECEIPT_LIST_BRANCH", objCommand, False)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

End Class
