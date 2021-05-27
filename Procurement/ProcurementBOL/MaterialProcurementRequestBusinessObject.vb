Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Procurement.ProcurementDAL

Public Class MaterialProcurementRequestBusinessObject

#Region "Declarations"
    Private MPRDO As New MaterialProcurementRequestDataObject(Connections.Procurement)
    Private saBO As New SystemActivityBusinessObject()
    Private _MaterialProcurementRequestID As Long
    Private _TransactionID As String
    Private _TransactionDate As Date
    Private _MaterialRequiredDate As Date
    Private _PHTransactionID As String
    Private _CustomerID As Integer
    Private _PurposeID As Integer
    Private _SubDivisionID As Integer
    Private _Comment As String
    Private _StatusID As Integer
    Private _DepartmentID As Integer
    Private _RequisitionTypeID As Integer
    Private _JobCode As String

    Private _PreparedByID As String
    Private _PreparedDate As Date
    Private _PreparedComment As String
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _StatusChangedByID As String
    Private _StatusChangedDate As Date
    Private _Approved1ByID As String
    Private _Approved1Date As Date
    Private _Approved1Comment As String
    Private _IsApproved1Approved As Boolean
    Private _Approved2ByID As String
    Private _Approved2Date As Date
    Private _Approved2Comment As String
    Private _IsApproved2Approved As Boolean
    Private _Approved3ByID As String
    Private _Approved3Date As Date
    Private _Approved3Comment As String
    Private _IsApproved3Approved As Boolean
    Private _Approved4ByID As String
    Private _Approved4Date As Date
    Private _Approved4Comment As String
    Private _IsApproved4Approved As Boolean
    Private _Approved5ByID As String
    Private _Approved5Date As Date
    Private _Approved5Comment As String
    Private _IsApproved5Approved As Boolean
    Private _ReceivedByID As String
    Private _ReceivedDate As Date
    Private _ReceivedComment As String
    Private _IsReceivedApproved As Boolean

    ''-- Attachment Declarations
    Private _MPRAttachmentDetailID As Long
    Private _MPRAttachmentTypeID As Long
    Private _Attachment As String
    Private _AttachmentRefNo As String

    ''-- ItemDetail Declarations
    Private _ItemID As String
    Private _ItemDescription As String
    Private _ItemMode As String
    Private _ItemQuantity As Long
    Private _NatureID As Integer
    Private _ItemSiteID As Integer
    Private _Remarks As String

    ''-- Outsource Service Detail Declarations
    Private _OutsourceServiceID As Long
    Private _ServiceQuantity As Long
    Private _ServiceSiteID As Integer

#End Region

#Region "Property MPRMaster"

    Public Property MaterialProcurementRequestID() As Long
        Get
            Return _MaterialProcurementRequestID
        End Get
        Set(ByVal value As Long)
            _MaterialProcurementRequestID = value
        End Set
    End Property

    Public Property TransactionID() As String
        Get
            Return _TransactionID
        End Get
        Set(ByVal value As String)
            _TransactionID = value
        End Set
    End Property

    Public Property TransactionDate() As Date
        Get
            Return _TransactionDate
        End Get
        Set(ByVal value As Date)
            _TransactionDate = value
        End Set
    End Property

    Public Property MaterialRequiredDate() As Date
        Get
            Return _MaterialRequiredDate
        End Get
        Set(ByVal value As Date)
            _MaterialRequiredDate = value
        End Set
    End Property

    Public Property PHTransactionID() As String
        Get
            Return _PHTransactionID
        End Get
        Set(ByVal value As String)
            _PHTransactionID = value
        End Set
    End Property

    Public Property CustomerID() As Integer
        Get
            Return _CustomerID
        End Get
        Set(ByVal value As Integer)
            _CustomerID = value
        End Set
    End Property

    Public Property PurposeID() As Integer
        Get
            Return _PurposeID
        End Get
        Set(ByVal value As Integer)
            _PurposeID = value
        End Set
    End Property

    Public Property SubDivisionID() As Integer
        Get
            Return _SubDivisionID
        End Get
        Set(ByVal value As Integer)
            _SubDivisionID = value
        End Set
    End Property

    Public Property Comment() As String
        Get
            Return _Comment
        End Get
        Set(ByVal value As String)
            _Comment = value
        End Set
    End Property

    Public Property StatusID() As Integer
        Get
            Return _StatusID
        End Get
        Set(ByVal value As Integer)
            _StatusID = value
        End Set
    End Property

    Public Property PreparedByID() As String
        Get
            Return _PreparedByID
        End Get
        Set(ByVal value As String)
            _PreparedByID = value
        End Set
    End Property

    Public Property PreparedDate() As Date
        Get
            Return _PreparedDate
        End Get
        Set(ByVal value As Date)
            _PreparedDate = value
        End Set
    End Property

    Public Property PreparedComment() As String
        Get
            Return _PreparedComment
        End Get
        Set(ByVal value As String)
            _PreparedComment = value
        End Set
    End Property

    Public Property ModifiedByID() As String
        Get
            Return _ModifiedByID
        End Get
        Set(ByVal value As String)
            _ModifiedByID = value
        End Set
    End Property

    Public Property ModifiedDate() As Date
        Get
            Return _ModifiedDate
        End Get
        Set(ByVal value As Date)
            _ModifiedDate = value
        End Set
    End Property

    Public Property StatusChangedByID() As String
        Get
            Return _StatusChangedByID
        End Get
        Set(ByVal value As String)
            _StatusChangedByID = value
        End Set
    End Property

    Public Property StatusChangedDate() As Date
        Get
            Return _StatusChangedDate
        End Get
        Set(ByVal value As Date)
            _StatusChangedDate = value
        End Set
    End Property

    Public Property Approved1ByID() As String
        Get
            Return _Approved1ByID
        End Get
        Set(ByVal value As String)
            _Approved1ByID = value
        End Set
    End Property

    Public Property Approved1Date() As Date
        Get
            Return _Approved1Date
        End Get
        Set(ByVal value As Date)
            _Approved1Date = value
        End Set
    End Property

    Public Property Approved1Comment() As String
        Get
            Return _Approved1Comment
        End Get
        Set(ByVal value As String)
            _Approved1Comment = value
        End Set
    End Property

    Public Property IsApproved1Approved() As Boolean
        Get
            Return Me._IsApproved1Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved1Approved = value
        End Set
    End Property

    Public Property Approved2ByID() As String
        Get
            Return _Approved2ByID
        End Get
        Set(ByVal value As String)
            _Approved2ByID = value
        End Set
    End Property

    Public Property Approved2Date() As Date
        Get
            Return _Approved2Date
        End Get
        Set(ByVal value As Date)
            _Approved2Date = value
        End Set
    End Property

    Public Property Approved2Comment() As String
        Get
            Return _Approved2Comment
        End Get
        Set(ByVal value As String)
            _Approved2Comment = value
        End Set
    End Property

    Public Property IsApproved2Approved() As Boolean
        Get
            Return Me._IsApproved2Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved2Approved = value
        End Set
    End Property

    Public Property Approved3ByID() As String
        Get
            Return _Approved3ByID
        End Get
        Set(ByVal value As String)
            _Approved3ByID = value
        End Set
    End Property

    Public Property Approved3Date() As Date
        Get
            Return _Approved3Date
        End Get
        Set(ByVal value As Date)
            _Approved3Date = value
        End Set
    End Property

    Public Property Approved3Comment() As String
        Get
            Return _Approved3Comment
        End Get
        Set(ByVal value As String)
            _Approved3Comment = value
        End Set
    End Property

    Public Property IsApproved3Approved() As Boolean
        Get
            Return Me._IsApproved3Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved3Approved = value
        End Set
    End Property

    Public Property Approved4ByID() As String
        Get
            Return _Approved4ByID
        End Get
        Set(ByVal value As String)
            _Approved4ByID = value
        End Set
    End Property

    Public Property Approved4Date() As Date
        Get
            Return _Approved4Date
        End Get
        Set(ByVal value As Date)
            _Approved4Date = value
        End Set
    End Property

    Public Property Approved4Comment() As String
        Get
            Return _Approved4Comment
        End Get
        Set(ByVal value As String)
            _Approved4Comment = value
        End Set
    End Property

    Public Property IsApproved4Approved() As Boolean
        Get
            Return Me._IsApproved4Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved4Approved = value
        End Set
    End Property

    Public Property Approved5ByID() As String
        Get
            Return _Approved5ByID
        End Get
        Set(ByVal value As String)
            _Approved5ByID = value
        End Set
    End Property

    Public Property Approved5Date() As Date
        Get
            Return _Approved5Date
        End Get
        Set(ByVal value As Date)
            _Approved5Date = value
        End Set
    End Property

    Public Property Approved5Comment() As String
        Get
            Return _Approved5Comment
        End Get
        Set(ByVal value As String)
            _Approved5Comment = value
        End Set
    End Property

    Public Property IsApproved5Approved() As Boolean
        Get
            Return Me._IsApproved5Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved5Approved = value
        End Set
    End Property

    Public Property ReceivedByID() As String
        Get
            Return _ReceivedByID
        End Get
        Set(ByVal value As String)
            _ReceivedByID = value
        End Set
    End Property

    Public Property ReceivedDate() As Date
        Get
            Return _ReceivedDate
        End Get
        Set(ByVal value As Date)
            _ReceivedDate = value
        End Set
    End Property

    Public Property ReceivedComment() As String
        Get
            Return _ReceivedComment
        End Get
        Set(ByVal value As String)
            _ReceivedComment = value
        End Set
    End Property

    Public Property DepartmentID() As Integer
        Get
            Return _DepartmentID

        End Get
        Set(ByVal value As Integer)
            _DepartmentID = value
        End Set
    End Property

    Public Property RequisitionTypeID() As Integer
        Get
            Return _RequisitionTypeID

        End Get
        Set(ByVal value As Integer)
            _RequisitionTypeID = value
        End Set
    End Property
    Public Property JobCode() As String
        Get
            Return _JobCode
        End Get
        Set(ByVal value As String)
            _JobCode = value
        End Set
    End Property

    Public Property IsReceivedApproved() As Boolean
        Get
            Return Me._IsReceivedApproved
        End Get
        Set(ByVal value As Boolean)
            _IsReceivedApproved = value
        End Set
    End Property

#End Region

#Region "Property Attachment"

    Public Property MPRAttachmentDetailID() As Long
        Get
            Return _MPRAttachmentDetailID
        End Get
        Set(ByVal value As Long)
            _MPRAttachmentDetailID = value
        End Set
    End Property

    Public Property MPRAttachmentTypeID() As Long
        Get
            Return _MPRAttachmentTypeID
        End Get
        Set(ByVal value As Long)
            _MPRAttachmentTypeID = value
        End Set
    End Property

    Public Property Attachment() As String
        Get
            Return _Attachment
        End Get
        Set(ByVal value As String)
            _Attachment = value
        End Set
    End Property

    Public Property AttachmentRefNo() As String
        Get
            Return _AttachmentRefNo
        End Get
        Set(ByVal value As String)
            _AttachmentRefNo = value
        End Set
    End Property

#End Region

#Region "Property Detail"

    Public Property ItemID() As String
        Get
            Return _ItemID
        End Get
        Set(ByVal value As String)
            _ItemID = value
        End Set
    End Property

    Public Property ItemDescription() As String
        Get
            Return _ItemDescription
        End Get
        Set(ByVal value As String)
            _ItemDescription = value
        End Set
    End Property
    Public Property ItemMode() As String
        Get
            Return _ItemMode
        End Get
        Set(ByVal value As String)
            _ItemMode = value
        End Set
    End Property

    Public Property ItemQuantity() As Long
        Get
            Return _ItemQuantity
        End Get
        Set(ByVal value As Long)
            _ItemQuantity = value
        End Set
    End Property

    Public Property NatureID() As Integer
        Get
            Return _NatureID
        End Get
        Set(ByVal value As Integer)
            _NatureID = value
        End Set
    End Property

    Public Property ItemSiteID() As Integer
        Get
            Return _ItemSiteID
        End Get
        Set(ByVal value As Integer)
            _ItemSiteID = value
        End Set
    End Property

    Public Property Remarks() As String
        Get
            Return _Remarks
        End Get
        Set(ByVal value As String)
            _Remarks = value
        End Set
    End Property

    Public Property OutsourceServiceID() As Long
        Get
            Return _OutsourceServiceID
        End Get
        Set(ByVal value As Long)
            _OutsourceServiceID = value
        End Set
    End Property

    Public Property ServiceQuantity() As Long
        Get
            Return _ServiceQuantity
        End Get
        Set(ByVal value As Long)
            _ServiceQuantity = value
        End Set
    End Property

    Public Property ServiceSiteID() As Integer
        Get
            Return _ServiceSiteID
        End Get
        Set(ByVal value As Integer)
            _ServiceSiteID = value
        End Set
    End Property

#End Region

#Region "Procedure"

    'Public Function GetOutSourceServiceMasterData() As Result
    '    Return MPRDO.GetOutSourceServiceMasterData()
    'End Function

    Public Function GetStartUpData() As Result
        '' Comments
        Return MPRDO.GetStartUpData()
    End Function

    Public Function GetDetailStartUpData() As Result
        Return MPRDO.GetDetailStartUpData()
    End Function

    Public Function GetPHFData(ByVal PHTransactionID As String) As Result
        Return MPRDO.GetPHFData(PHTransactionID)
    End Function

    Public Function GetItemData(ByVal CategoryID As Long) As Result
        Return MPRDO.GetItemData(CategoryID)
    End Function

    Public Function GetItemData(ByVal ItemID As String) As Result
        Return MPRDO.GetItemData(ItemID)
    End Function

    Public Function GetMPRListStartUpData() As Result
        Return MPRDO.GetMPRListStartUpData()
    End Function

    Public Function GetMPRList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _MPRTransactionID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _TransactionStatus As String, ByVal _Customer As String, ByVal _SubDivision As String, ByVal _OutsourceServiceID As String, ByVal _UserID As String, ByVal _PHTransactionID As String, ByVal _Item As String, ByVal _POStatus As String, ByVal _POTransactionID As String, ByVal _PreparedByID As String, ByVal _DepartmentID As String, ByVal _ItemMode As String, ByVal _RequisitionTypeID As String) As Result
        Return MPRDO.GetMPRList(_strRecord, _maxRecord, _Status, _MPRTransactionID, _SentTo, _FromDate, _ToDate, _TransactionStatus, _Customer, _SubDivision, _OutsourceServiceID, _UserID, _PHTransactionID, _Item, _POStatus, _POTransactionID, _PreparedByID, _DepartmentID, _ItemMode, _RequisitionTypeID)
    End Function

    Public Function GetAttachmentDetailData(ByVal MPRID As Integer) As Result
        Return MPRDO.GetAttachmentDetailData(MPRID)
    End Function

    Public Function InsertAttachmentRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Material_Procurement_Request_ID", Me.MaterialProcurementRequestID))
        params.Add(New SqlParameter("@MPR_Attachment_Type_ID", Me.MPRAttachmentTypeID))
        params.Add(New SqlParameter("@Attachment", Me.Attachment))
        params.Add(New SqlParameter("@Attachment_Ref_No", Me.AttachmentRefNo))
        params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))

        Return MPRDO.InsertAttachmentRecord(params)

    End Function

    Public Function UpdateAttachmentRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@MPR_Attachment_Detail_ID", Me.MPRAttachmentDetailID))
        params.Add(New SqlParameter("@Material_Procurement_Request_ID", Me.MaterialProcurementRequestID))
        params.Add(New SqlParameter("@Attachment_Ref_No", Me.AttachmentRefNo))

        Return MPRDO.UpdateAttachmentRecord(params)

    End Function

    Public Function DeleteAttachmentRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@MPR_Attachment_Detail_ID", Me.MPRAttachmentDetailID))

        Return MPRDO.DeleteAttachmentRecord(params)

    End Function

    Public Function InsertRecord(ByVal dtMPRItemDetail As DataTable, ByVal dtOutsourceServiceDetail As DataTable, ByVal userID As String, ByVal MPRFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = MPRDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Material_Required_Date", Me.MaterialRequiredDate))
            params.Add(New SqlParameter("@PH_Transaction_ID", Me.PHTransactionID))
            If Not Me.CustomerID = Nothing Then
                params.Add(New SqlParameter("@Customer_ID", Me.CustomerID))
            End If
            If Not Me.PurposeID = Nothing Then
                params.Add(New SqlParameter("@Purpose_ID", Me.PurposeID))
            End If
            If Not Me.SubDivisionID = Nothing Then
                params.Add(New SqlParameter("@Sub_Division_ID", Me.SubDivisionID))
            End If

            params.Add(New SqlParameter("@Job_Code", Me.JobCode))

            If Not Me.DepartmentID = Nothing Then
                params.Add(New SqlParameter("@Department_ID", Me._DepartmentID))
            End If

            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))

            params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
            params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))
            params.Add(New SqlParameter("@Prepared_Comment", Me.PreparedComment))

            If Not Me.RequisitionTypeID = Nothing Then
                params.Add(New SqlParameter("@Requisition_Type_ID", Me._RequisitionTypeID))
            End If

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst As Result = MPRDO.InsertMasterRecord(params, trans)

            If rst.IsSuccessful Then
                Dim rst2, rst3 As Result
                Dim detailParams, detailParams2 As ArrayList
                Dim dr, dr2 As DataRow

                For Each dr In dtMPRItemDetail.Rows
                    If Not dr(1) Is System.DBNull.Value Then
                        detailParams = Me.GetDetailParams(rst.Identity, dr)
                        rst2 = MPRDO.InsertItemDetailRecord(detailParams, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                For Each dr2 In dtOutsourceServiceDetail.Rows
                    If Not dr2(1) Is System.DBNull.Value Then
                        detailParams2 = Me.GetDetailParams1(rst.Identity, dr2)
                        rst3 = MPRDO.InsertOutSourceServiceDetailRecord(detailParams2, trans)

                        If Not rst3.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst3
                        End If
                    End If
                Next

                rst3 = saBO.InsertRecord(userID, rst.Identity, MPRFormID, ActivityTypes.PREPARED, sentTo, sentComments, "E")

                If Not rst3.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst3
                End If

                trans.Commit()
                con.Close()
                Return rst
            Else
                trans.Rollback()
                con.Close()
                Return rst
            End If

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            con.Close()
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Private Function GetDetailParams(ByVal MPRID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList
        'params.Add(New SqlParameter("@MPR_Item_Detail_ID", MPRItemDetailID))
        params.Add(New SqlParameter("@Material_Procurement_Request_ID", MPRID))
        params.Add(New SqlParameter("@Item_ID", dr("Item_ID")))
        params.Add(New SqlParameter("@Item_Description", dr("Item_Description")))
        params.Add(New SqlParameter("@Quantity", dr("Quantity")))
        params.Add(New SqlParameter("@Remarks", dr("Remarks")))
        params.Add(New SqlParameter("@Nature_ID", dr("Nature_ID")))
        params.Add(New SqlParameter("@Site_ID", dr("Site_ID")))

        Return params
    End Function

    Private Function GetDetailParams1(ByVal MPRID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList

        params.Add(New SqlParameter("@Material_Procurement_Request_ID", MPRID))
        params.Add(New SqlParameter("@Outsource_Service_ID", dr("Outsource_Service_ID")))
        params.Add(New SqlParameter("@Service_Description", dr("Service_Description")))
        params.Add(New SqlParameter("@Quantity", dr("Quantity")))
        params.Add(New SqlParameter("@Site_ID", dr("Site_ID")))

        Return params
    End Function

    Public Function UpdateRecord(ByVal dtMPRItemDetail As DataTable, ByVal dtOurSourceServiceDetail As DataTable, ByVal userID As String, ByVal MPRFormID As Integer, ByVal sentTo As String, ByVal sentComments As String, ByVal hdnMPRID As String, ByVal hdnMPRSD As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = MPRDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Material_Procurement_Request_ID", Me.MaterialProcurementRequestID))
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Transaction_Date", Me.TransactionDate))
            params.Add(New SqlParameter("@Material_Required_Date", Me.MaterialRequiredDate))
            params.Add(New SqlParameter("@PH_Transaction_ID", Me.PHTransactionID))

            If Not Me.CustomerID = Nothing Then
                params.Add(New SqlParameter("@Customer_ID", Me.CustomerID))
            End If
            If Not Me.PurposeID = Nothing Then
                params.Add(New SqlParameter("@Purpose_ID", Me.PurposeID))
            End If
            If Not Me.SubDivisionID = Nothing Then
                params.Add(New SqlParameter("@Sub_Division_ID", Me.SubDivisionID))
            End If

            params.Add(New SqlParameter("@Job_Code", Me.JobCode))

            If Not Me.DepartmentID = Nothing Then
                params.Add(New SqlParameter("@Department_ID", Me._DepartmentID))
            End If

            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))

            If Not Me.ModifiedByID = Nothing And Me.ModifiedByID <> "" Then
                params.Add(New SqlParameter("@Modified_By_ID", Me.ModifiedByID))
                params.Add(New SqlParameter("@Modified_Date", DateTime.Now))
            End If

            If Not Me.StatusChangedByID = Nothing And Me.StatusChangedByID <> "" Then
                params.Add(New SqlParameter("@Status_Changed_By_ID", Me.StatusChangedByID))
                params.Add(New SqlParameter("@Status_Changed_Date", Me.StatusChangedDate))
            End If

            If Me.IsApproved1Approved Then
                params.Add(New SqlParameter("@Approved1_By_ID", Me.Approved1ByID))
                params.Add(New SqlParameter("@Approved1_Date", Me.Approved1Date))
                params.Add(New SqlParameter("@Approved1_Comment", Me.Approved1Comment))
            End If

            If Me.IsApproved2Approved Then
                params.Add(New SqlParameter("@Approved2_By_ID", Me.Approved2ByID))
                params.Add(New SqlParameter("@Approved2_Date", Me.Approved2Date))
                params.Add(New SqlParameter("@Approved2_Comment", Me.Approved2Comment))
            End If

            If Me.IsApproved3Approved Then
                params.Add(New SqlParameter("@Approved3_By_ID", Me.Approved3ByID))
                params.Add(New SqlParameter("@Approved3_Date", Me.Approved3Date))
                params.Add(New SqlParameter("@Approved3_Comment", Me.Approved3Comment))
            End If

            If Me.IsApproved4Approved Then
                params.Add(New SqlParameter("@Approved4_By_ID", Me.Approved4ByID))
                params.Add(New SqlParameter("@Approved4_Date", Me.Approved4Date))
                params.Add(New SqlParameter("@Approved4_Comment", Me.Approved4Comment))
            End If

            If Me.IsApproved5Approved Then
                params.Add(New SqlParameter("@Approved5_By_ID", Me.Approved5ByID))
                params.Add(New SqlParameter("@Approved5_Date", Me.Approved5Date))
                params.Add(New SqlParameter("@Approved5_Comment", Me.Approved5Comment))
            End If

            If Me.IsReceivedApproved Then
                params.Add(New SqlParameter("@Received_By_ID", Me.ReceivedByID))
                params.Add(New SqlParameter("@Received_Date", Me.ReceivedDate))
                params.Add(New SqlParameter("@Received_Comment", Me.ReceivedComment))
            End If

            If Not Me.RequisitionTypeID = Nothing Then
                params.Add(New SqlParameter("@Requisition_Type_ID", Me._RequisitionTypeID))
            End If

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()

            Dim rst As Result = MPRDO.UpdateMasterRecord(params, trans)

            If rst.IsSuccessful Then
                If Me.IsApproved3Approved = False Then


                    Dim rst2, rst3 As Result
                    Dim detailParams, detailParams2 As ArrayList
                    Dim dr, dr2 As DataRow

                    If hdnMPRID = "True" Then
                        rst2 = MPRDO.DeleteMPRItemDetail(Me.MaterialProcurementRequestID, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If

                        For Each dr In dtMPRItemDetail.Rows
                            If Not dr(1) Is System.DBNull.Value Then 'needed to check when null data in row
                                detailParams = Me.GetDetailParams(Me.MaterialProcurementRequestID, dr)
                                rst2 = MPRDO.InsertItemDetailRecord(detailParams, trans)

                                If Not rst2.IsSuccessful Then
                                    trans.Rollback()
                                    con.Close()
                                    Return rst2
                                End If
                            End If
                        Next
                    End If
                    If hdnMPRSD = "True" Then
                        rst3 = MPRDO.DeleteMPROutSourceServiceDetail(Me.MaterialProcurementRequestID, trans)

                        If Not rst3.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst3
                        End If

                        For Each dr2 In dtOurSourceServiceDetail.Rows
                            If Not dr2(1) Is System.DBNull.Value Then 'needed to check when null data in row
                                detailParams2 = Me.GetDetailParams1(Me.MaterialProcurementRequestID, dr2)
                                rst3 = MPRDO.InsertOutSourceServiceDetailRecord(detailParams2, trans)

                                If Not rst3.IsSuccessful Then
                                    trans.Rollback()
                                    con.Close()
                                    Return rst3
                                End If
                            End If
                        Next
                    End If
                End If
                rst = ForwardByUserSelection(userID, Me.MaterialProcurementRequestID, MPRFormID, sentTo, sentComments)

                If Not rst.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst
                End If

                trans.Commit()
                con.Close()
                Return rst
            Else
                trans.Rollback()
                con.Close()
                Return rst
            End If

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            con.Close()
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Private Function ForwardByUserSelection(ByVal UserID As String, ByVal MPRID As Long, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        If Me.IsReceivedApproved And Me.ReceivedByID = UserID Then
            Return saBO.InsertRecord(Me.ReceivedByID, MPRID, FormID, ActivityTypes.RECEIVED, sentTo, sentComments, "E")
        End If

        If Me.IsApproved5Approved And Me.Approved5ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved5ByID, MPRID, FormID, ActivityTypes.APPROVED5, sentTo, sentComments, "E")
        End If

        If Me.IsApproved3Approved And Me.Approved3ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved3ByID, MPRID, FormID, ActivityTypes.APPROVED3, sentTo, sentComments, "E")
        End If

        If Me.IsApproved4Approved And Me.Approved4ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved4ByID, MPRID, FormID, ActivityTypes.APPROVED4, sentTo, sentComments, "E")
        End If

        If Me.IsApproved2Approved And Me.Approved2ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved2ByID, MPRID, FormID, ActivityTypes.APPROVED2, sentTo, sentComments, "E")
        End If

        If Me.IsApproved1Approved And Me.Approved1ByID = UserID Then
            Return saBO.InsertRecord(Me.Approved1ByID, MPRID, FormID, ActivityTypes.APPROVED1, sentTo, sentComments, "E")
        End If

        'end else for all, modify and status changed
        Return saBO.InsertRecord(UserID, MPRID, FormID, ActivityTypes.UPDATED, sentTo, sentComments, "E")

    End Function

    Public Function InsertForwardRecord(ByVal userID As String, ByVal TransID As Integer, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(userID, TransID, FormID, ActivityTypes.FORWARDED, sentTo, sentComments, "E")
    End Function

    Public Function GetMPRData(ByVal Transaction_ID As String) As Result
        Return MPRDO.GetMPRData(Transaction_ID)
    End Function

    Public Function GetMPRData(ByVal MPRID As Long, ByVal PHTransID As String) As Result
        Return MPRDO.GetMPRData(MPRID, PHTransID)
    End Function

    Public Function GetReport(ByVal TransactionID As String) As Result
        Return MPRDO.GetReport(TransactionID)
    End Function

    Public Function GetItemMasterData(ByVal status As String) As DataSet
        Return MPRDO.GetItemMasterData(status)
    End Function


    Public Function GetSourcePHFItemDetailData(ByVal _PHFSourceTransactionID As String) As Result
        Return MPRDO.GetSourcePHFItemDetailData(_PHFSourceTransactionID)
    End Function

#End Region
End Class
