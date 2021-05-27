Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL

Public Class PollingQuestionnaireBusinessObject

#Region "Declarations"
    Private PQDO As New PollingQuestionnaireDataObject(Connections.MASTER_SETUP)

    Private _PollingQuestionnaireID As Long
    Private _Question As String
    Private _Comment As String
    Private _DeadlineDate As Date

    Private _PreparedByID As String
    Private _PreparedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date

    ' Detail
    Private _PollingQuestionnaireChoiceDetailID As Long
    Private _Choice As String
    Private _UserID As String
    Private _PollingDate As Date

#End Region

#Region "Property"

    Public Property PollingQuestionnaireID() As Long
        Get
            Return _PollingQuestionnaireID
        End Get
        Set(ByVal value As Long)
            _PollingQuestionnaireID = value
        End Set
    End Property

    Public Property Question() As String
        Get
            Return _Question
        End Get
        Set(ByVal value As String)
            _Question = value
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

    Public Property DeadlineDate() As Date
        Get
            Return _DeadlineDate
        End Get
        Set(ByVal value As Date)
            _DeadlineDate = value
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

    Public Property PollingQuestionnaireChoiceDetailID() As Long
        Get
            Return _PollingQuestionnaireChoiceDetailID
        End Get
        Set(ByVal value As Long)
            _PollingQuestionnaireChoiceDetailID = value
        End Set
    End Property

    Public Property Choice() As String
        Get
            Return _Choice
        End Get
        Set(ByVal value As String)
            _Choice = value
        End Set
    End Property

    Public Property UserID() As String
        Get
            Return _UserID
        End Get
        Set(ByVal value As String)
            _UserID = value
        End Set
    End Property

    Public Property PollingDate() As Date
        Get
            Return _PollingDate
        End Get
        Set(ByVal value As Date)
            _PollingDate = value
        End Set
    End Property

#End Region

#Region "Procedure"

    Public Function GetPQReportStartUpData() As Result
        Return PQDO.GetPQReportStartUpData()
    End Function

    Public Function InsertRecord(ByVal dtChoiceDetail As DataTable, ByVal userID As String, ByVal PQFormID As Integer) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = PQDO.GetConnection()
        Try

            params.Add(New SqlParameter("@Question", Me.Question))
            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Deadline_Date", Me.DeadlineDate))
            params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
            params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst As Result = PQDO.InsertMasterRecord(params, trans)

            If rst.IsSuccessful Then
                Dim rst2 As Result
                Dim detailParams As ArrayList
                Dim dr As DataRow

                For Each dr In dtChoiceDetail.Rows
                    If Not dr(0) Is System.DBNull.Value Then
                        detailParams = Me.GetChoiceDetailParams(rst.Identity, dr)
                        rst2 = PQDO.InsertChoiceDetailRecord(detailParams, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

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

    Public Function UpdateRecord(ByVal dtChoiceDetail As DataTable, ByVal userID As String, ByVal PQFormID As Integer) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = PQDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Polling_Questionnaire_ID", Me.PollingQuestionnaireID))
            params.Add(New SqlParameter("@Question", Me.Question))
            params.Add(New SqlParameter("@Comment", Me.Comment))
            params.Add(New SqlParameter("@Deadline_Date", Me.DeadlineDate))

            If Not Me.ModifiedByID = Nothing And Me.ModifiedByID <> "" Then
                params.Add(New SqlParameter("@Modified_By_ID", Me.ModifiedByID))
                params.Add(New SqlParameter("@Modified_Date", DateTime.Now))
            End If

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()

            Dim rst As Result = PQDO.UpdateMasterRecord(params, trans)

            If rst.IsSuccessful Then
                Dim rst2 As Result
                Dim detailParams As ArrayList
                Dim dr As DataRow

                rst2 = PQDO.DeleteChoiceDetail(Me.PollingQuestionnaireID, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst2
                End If

                For Each dr In dtChoiceDetail.Rows
                    If Not dr(0) Is System.DBNull.Value Then
                        detailParams = Me.GetChoiceDetailParams(Me.PollingQuestionnaireID, dr)
                        rst2 = PQDO.InsertChoiceDetailRecord(detailParams, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next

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

    Private Function GetChoiceDetailParams(ByVal PQID As Long, ByVal dr As DataRow) As ArrayList
        Dim params As New ArrayList
        params.Add(New SqlParameter("@Polling_Questionnaire_ID", PQID))
        params.Add(New SqlParameter("@Choice", dr("Choice")))

        Return params
    End Function

    Public Function InsertResultRecord() As Result
        Dim params As New ArrayList
        params.Add(New SqlParameter("@Polling_Questionnaire_ID", Me.PollingQuestionnaireID))
        params.Add(New SqlParameter("@Polling_Questionnaire_Choice_Detail_ID", Me.PollingQuestionnaireChoiceDetailID))
        params.Add(New SqlParameter("@User_ID", Me.UserID))
        params.Add(New SqlParameter("@Polling_Date", Me.PollingDate))

        Return PQDO.InsertResultRecord(params)

    End Function

    Public Function GetPQData(ByVal PQID As Long, ByVal UserID As String) As Result
        Return PQDO.GetPQData(PQID, UserID)
    End Function

    Public Function GetPQList(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _Status As String, ByVal _PQID As String, ByVal _Question As String, ByVal _FromDate As String, ByVal _ToDate As String) As Result
        Return PQDO.GetPQList(_strRecord, _maxRecord, _Status, _PQID, _Question, _FromDate, _ToDate)
    End Function

    Public Function GetPQResultReport(ByVal _PQID As String) As Result
        Return PQDO.GetPQResultReport(_PQID)
    End Function

    Public Function GetPQResultDetailReport(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _PQID As String) As Result
        Return PQDO.GetPQResultDetailReport(_strRecord, _maxRecord, _PQID)
    End Function

#End Region
End Class
