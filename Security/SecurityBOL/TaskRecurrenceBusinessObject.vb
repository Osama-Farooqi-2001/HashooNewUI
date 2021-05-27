Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL

Public Class TaskRecurrenceBusinessObject

#Region "Declarations"

    Private TaskRecurrenceDO As New TaskRecurrenceDataObject(Connections.MASTER_SETUP)
    Private saBO As New SystemActivityBusinessObject()

    Private _TaskRecurrenceID As Long
    Private _TransactionID As String
    Private _InitialDate As Date
    Private _RecurrenceDurationTypeID As Integer
    Private _RecurrenceDuration As Integer
    Private _RecurrenceStartDate As Date
    Private _RecurrenceEndDate As Date
    Private _CustomerID As Long
    Private _Description As String
    Private _StatusID As Integer
    Private _PreparedByID As String
    Private _PreparedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date

#End Region

#Region "Property Master"

    Public Property TaskRecurrenceID() As Long
        Get
            Return _TaskRecurrenceID
        End Get
        Set(ByVal value As Long)
            _TaskRecurrenceID = value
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

    Public Property InitialDate() As Date
        Get
            Return _InitialDate
        End Get
        Set(ByVal value As Date)
            _InitialDate = value
        End Set
    End Property

    Public Property RecurrenceDurationTypeID() As Integer
        Get
            Return _RecurrenceDurationTypeID
        End Get
        Set(ByVal value As Integer)
            _RecurrenceDurationTypeID = value
        End Set
    End Property

    Public Property RecurrenceDuration() As Integer
        Get
            Return _RecurrenceDuration
        End Get
        Set(ByVal value As Integer)
            _RecurrenceDuration = value
        End Set
    End Property

    Public Property RecurrenceStartDate() As Date
        Get
            Return _RecurrenceStartDate
        End Get
        Set(ByVal value As Date)
            _RecurrenceStartDate = value
        End Set
    End Property

    Public Property RecurrenceEndDate() As Date
        Get
            Return _RecurrenceEndDate
        End Get
        Set(ByVal value As Date)
            _RecurrenceEndDate = value
        End Set
    End Property

    Public Property CustomerID() As Long
        Get
            Return _CustomerID
        End Get
        Set(ByVal value As Long)
            _CustomerID = value
        End Set
    End Property

    Public Property Description() As String
        Get
            Return _Description
        End Get
        Set(ByVal value As String)
            _Description = value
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

#End Region

#Region "Procedure"

    Public Function InsertRecord(ByVal dtTaskRecurrenceSourceDetail As DataTable, ByVal userID As String, ByVal TaskRecurrenceFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = TaskRecurrenceDO.GetConnection()
        Try
            If Not Me.InitialDate = Nothing Then
                params.Add(New SqlParameter("@Initial_Date", Me.InitialDate))
            End If

            params.Add(New SqlParameter("@Recurrence_Duration_Type_ID", Me.RecurrenceDurationTypeID))
            params.Add(New SqlParameter("@Recurrence_Duration", Me.RecurrenceDuration))
            params.Add(New SqlParameter("@Recurrence_Start_Date", Me.RecurrenceStartDate))
            params.Add(New SqlParameter("@Recurrence_End_Date", Me.RecurrenceEndDate))
            params.Add(New SqlParameter("@Customer_ID", Me.CustomerID))
            params.Add(New SqlParameter("@Description", Me.Description))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))
            params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
            params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst, rst2 As Result
            Dim TRID As Long
            rst = TaskRecurrenceDO.InsertMasterRecord(params, trans)
            TRID = rst.Identity

            If rst.IsSuccessful Then
                Dim detailParams, detailParams2 As ArrayList
                Dim dr As DataRow

                For Each dr In dtTaskRecurrenceSourceDetail.Rows
                    detailParams = Me.GetTaskRecurrenceSourceDetailParams(TRID, dr)
                    rst2 = TaskRecurrenceDO.InsertTaskRecurrenceSourceDetailRecord(detailParams, trans)

                    If Not rst2.IsSuccessful Then
                        trans.Rollback()
                        con.Close()
                        Return rst2
                    End If
                Next

                ''Adding Invoice Due Dates
                If Not Me.InitialDate = Nothing Then
                    detailParams2 = PopulateTaskRecurrenceNotificationDetail(TRID, Me.InitialDate, 0)
                    rst = TaskRecurrenceDO.InsertNotificationDate(detailParams2, trans)

                    If rst.IsSuccessful = False Then
                        trans.Rollback()
                        con.Close()
                        Return rst
                    End If
                End If

                Dim sDate As DateTime = Me.RecurrenceStartDate
                Dim eDate As DateTime = Me.RecurrenceEndDate
                Do
                    detailParams2 = PopulateTaskRecurrenceNotificationDetail(TRID, sDate, 0)
                    rst = TaskRecurrenceDO.InsertNotificationDate(detailParams2, trans)

                    If rst.IsSuccessful = False Then
                        trans.Rollback()
                        con.Close()
                        Return rst
                    End If

                    If Me.RecurrenceDurationTypeID = 1 Then
                        sDate = sDate.AddDays(Me.RecurrenceDuration)
                    Else
                        sDate = sDate.AddMonths(Me.RecurrenceDuration)
                    End If

                Loop While sDate <= eDate
            
                rst2 = saBO.InsertRecord(userID, TRID, TaskRecurrenceFormID, ActivityTypes.PREPARED, sentTo, sentComments)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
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

    Public Function UpdateRecord(ByVal dtTaskRecurrenceSourceDetail As DataTable, ByVal dtTaskRecurrenceNotificationDetail As DataTable, ByVal userID As String, ByVal TaskRecurrenceFormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = TaskRecurrenceDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Task_Recurrence_ID", Me.TaskRecurrenceID))
            params.Add(New SqlParameter("@Transaction_ID", Me.TransactionID))
            params.Add(New SqlParameter("@Initial_Date", Me.InitialDate))
            params.Add(New SqlParameter("@Recurrence_Duration_Type_ID", Me.RecurrenceDurationTypeID))
            params.Add(New SqlParameter("@Recurrence_Duration", Me.RecurrenceDuration))
            params.Add(New SqlParameter("@Recurrence_Start_Date", Me.RecurrenceStartDate))
            params.Add(New SqlParameter("@Recurrence_End_Date", Me.RecurrenceEndDate))
            params.Add(New SqlParameter("@Customer_ID", Me.CustomerID))
            params.Add(New SqlParameter("@Description", Me.Description))
            params.Add(New SqlParameter("@Status_ID", Me.StatusID))

            If Not Me.ModifiedByID = Nothing And Me.ModifiedByID <> "" Then
                params.Add(New SqlParameter("@Modified_By_ID", Me.ModifiedByID))
                params.Add(New SqlParameter("@Modified_Date", DateTime.Now))
            End If

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()

            Dim rst As Result = TaskRecurrenceDO.UpdateMasterRecord(params, trans)
            Dim rst2 As Result
            Dim detailParams, detailParams2 As ArrayList
            Dim dr, dr2 As DataRow
            Dim sDate, eDate As DateTime

            If rst.IsSuccessful Then
                rst2 = TaskRecurrenceDO.DeleteTaskRecurrenceSourceDetail(Me.TaskRecurrenceID, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                For Each dr In dtTaskRecurrenceSourceDetail.Rows
                    If Not dr(0) Is System.DBNull.Value Then
                        detailParams = Me.GetTaskRecurrenceSourceDetailParams(Me.TaskRecurrenceID, dr)
                        rst2 = TaskRecurrenceDO.InsertTaskRecurrenceSourceDetailRecord(detailParams, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

                '--------------------Saving Notification Detail
                'deleting old data
                rst2 = TaskRecurrenceDO.DeleteTaskRecurrenceNotificationDetail(Me.TaskRecurrenceID, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                If dtTaskRecurrenceNotificationDetail.Rows.Count = 0 Then
                    ''Adding Invoice Due Dates
                    If Not Me.InitialDate = Nothing Then
                        detailParams2 = PopulateTaskRecurrenceNotificationDetail(Me.TaskRecurrenceID, Me.InitialDate, 0)
                        rst = TaskRecurrenceDO.InsertNotificationDate(detailParams2, trans)

                        If rst.IsSuccessful = False Then
                            trans.Rollback()
                            con.Close()
                            Return rst
                        End If
                    End If

                    sDate = Me.RecurrenceStartDate
                    eDate = Me.RecurrenceEndDate
                    Do
                        detailParams2 = PopulateTaskRecurrenceNotificationDetail(Me.TaskRecurrenceID, sDate, 0)
                        rst = TaskRecurrenceDO.InsertNotificationDate(detailParams2, trans)

                        If rst.IsSuccessful = False Then
                            trans.Rollback()
                            con.Close()
                            Return rst
                        End If

                        If Me.RecurrenceDurationTypeID = 1 Then
                            sDate = sDate.AddDays(Me.RecurrenceDuration)
                        Else
                            sDate = sDate.AddMonths(Me.RecurrenceDuration)
                        End If

                    Loop While sDate <= eDate

                ElseIf dtTaskRecurrenceNotificationDetail.Rows.Count > 0 Then

                    For Each dr2 In dtTaskRecurrenceNotificationDetail.Rows
                        detailParams2 = Me.GetTaskRecurrenceNotificationDetailParams(Me.TaskRecurrenceID, dr2)
                        rst2 = TaskRecurrenceDO.InsertNotificationDate(detailParams2, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    Next

                    If dtTaskRecurrenceNotificationDetail.Compute("MAX(Notification_Date)", "") < Me.RecurrenceStartDate Then
                        sDate = Me.RecurrenceStartDate
                        eDate = Me.RecurrenceEndDate
                        Do
                            detailParams2 = PopulateTaskRecurrenceNotificationDetail(Me.TaskRecurrenceID, sDate, 0)
                            rst = TaskRecurrenceDO.InsertNotificationDate(detailParams2, trans)

                            If rst.IsSuccessful = False Then
                                trans.Rollback()
                                con.Close()
                                Return rst
                            End If

                            If Me.RecurrenceDurationTypeID = 1 Then
                                sDate = sDate.AddDays(Me.RecurrenceDuration)
                            Else
                                sDate = sDate.AddMonths(Me.RecurrenceDuration)
                            End If

                        Loop While sDate <= eDate

                    End If
                End If
                '-----------------------

                rst2 = ForwardByUserSelection(userID, Me.TaskRecurrenceID, TaskRecurrenceFormID, sentTo, sentComments)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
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

    Private Function GetTaskRecurrenceSourceDetailParams(ByVal TaskRecurrenceID As Long, ByVal dr As DataRow) As ArrayList
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Task_Recurrence_ID", TaskRecurrenceID))
        params.Add(New SqlParameter("@Source_Ref_No", dr("Source_Ref_No")))

        Return params
    End Function

    Private Function GetTaskRecurrenceNotificationDetailParams(ByVal TaskRecurrenceID As Long, ByVal dr As DataRow) As ArrayList
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Task_Recurrence_ID", TaskRecurrenceID))
        params.Add(New SqlParameter("@Notification_Date", dr("Notification_Date")))
        params.Add(New SqlParameter("@Is_Done", dr("Is_Done")))

        Return params
    End Function

    Private Function PopulateTaskRecurrenceNotificationDetail(ByVal TaskRecurrenceID As Long, ByVal NotificationDate As Date, ByVal IsDone As Byte) As ArrayList
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Task_Recurrence_ID", TaskRecurrenceID))
        params.Add(New SqlParameter("@Notification_Date", NotificationDate))
        params.Add(New SqlParameter("@Is_Done", IsDone))

        Return params
    End Function

    Public Function InsertForwardRecord(ByVal UserID As String, ByVal TaskRecurrenceID As Long, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(UserID, TaskRecurrenceID, FormID, ActivityTypes.FORWARDED, sentTo, sentComments)
    End Function

    Private Function ForwardByUserSelection(ByVal UserID As String, ByVal TaskRecurrenceID As Long, ByVal FormID As Integer, ByVal sentTo As String, ByVal sentComments As String) As Result
        Return saBO.InsertRecord(UserID, TaskRecurrenceID, FormID, ActivityTypes.UPDATED, sentTo, sentComments)
    End Function

    Public Function GetTaskRecurrenceData(ByVal Transaction_ID As String) As Result
        Return TaskRecurrenceDO.GetTaskRecurrenceData(Transaction_ID)
    End Function

    Public Function GetTaskRecurrenceData(ByVal TaskRecurrenceID As Long) As Result
        Return TaskRecurrenceDO.GetTaskRecurrenceData(TaskRecurrenceID)
    End Function

    Public Function GetTaskRecurrenceList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _TRTransactionID As String, ByVal _SourceRefID As String, ByVal _SentTo As String, ByVal _FromDate As String, ByVal _ToDate As String, ByVal _UserID As String) As Result
        Return TaskRecurrenceDO.GetTaskRecurrenceList(_strRecord, _maxRecord, _Status, _TRTransactionID, _SourceRefID, _SentTo, _FromDate, _ToDate, _UserID)
    End Function

    Public Function GetStartUpData() As Result
        Return TaskRecurrenceDO.GetStartUpData()
    End Function

    Public Function GetLinkIGRPurpose(ByVal CustomerID As Long) As Result
        Return TaskRecurrenceDO.GetLinkIGRPurpose(CustomerID)
    End Function

#End Region

End Class
