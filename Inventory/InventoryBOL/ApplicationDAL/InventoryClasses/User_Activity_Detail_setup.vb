Imports System.Data
Imports System.Data.Sql
Imports System.Data.Sqlclient
Imports Microsoft.VisualBasic
Imports Modules.Common
Public Class User_Activity_Detail_setup

#Region " Declaration "
    Private _ActivityID As Long
    Private _UserID As String
    Private _FormID As Long
    Private _ActivityType As String
    Private _ActivityDate As Date
    Private _TransactionID As String
    Private _SentTo As String

    Private objDataBase As New clsSetup(Connections.SALES_SURVEY)

#End Region

#Region "Property"

    Public Property ActivityID() As Long
        Get
            Return _ActivityID
        End Get
        Set(ByVal value As Long)
            _ActivityID = value
        End Set
    End Property

    Public Property FormID() As Long
        Get
            Return _FormID
        End Get
        Set(ByVal value As Long)
            _FormID = value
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

    Public Property ActivityType() As String
        Get
            Return _ActivityType
        End Get
        Set(ByVal value As String)
            _ActivityType = value
        End Set
    End Property

    Public Property ActivityDate() As Date
        Get
            Return _ActivityDate
        End Get
        Set(ByVal value As Date)
            _ActivityDate = value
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

    Public Property SentTo() As String
        Get
            Return _SentTo
        End Get
        Set(ByVal value As String)
            _SentTo = value
        End Set
    End Property

#End Region

#Region "Procedure"

    Public Function InsertRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = UserID
            objCommand.Parameters.Add("@Form_ID", SqlDbType.BigInt).Value = FormID
            objCommand.Parameters.Add("@Activity_Date", SqlDbType.DateTime).Value = ActivityDate
            objCommand.Parameters.Add("@Activity_Type", SqlDbType.VarChar).Value = ActivityType
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = TransactionID
            objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = SentTo
            _RetVal = objDataBase.ExecuteNonQuery("SP_SETUP_user_activity_detail_INSERT", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    'Public Function UpdateRecord() As String
    '    Dim _RetVal As String
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@Activity_ID", SqlDbType.BigInt).Value = ActivityID
    '        objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = UserID
    '        objCommand.Parameters.Add("@Form_ID", SqlDbType.BigInt).Value = FormID
    '        objCommand.Parameters.Add("@Activity_Date", SqlDbType.DateTime).Value = ActivityDate
    '        objCommand.Parameters.Add("@Activity_Type", SqlDbType.VarChar).Value = ActivityType
    '        objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = TransactionID
    '        objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = SentTo
    '        _RetVal = objDataBase.ExecuteNonQuery("SP_SETUP_user_activity_detail_update", objCommand)

    '        Return _RetVal

    '    Catch ex As Exception
    '        ex.ToString()
    '    Finally
    '        objCommand = Nothing
    '    End Try

    'End Function

    Public Function SelectRecord(ByVal _FormID As String, ByVal _TransactionID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select SUAD.Activity_ID,SUAD.User_ID, SEPM1.First_Name+' '+SEPM1.Last_Name 'Sent_By_Name',SUAD.Sent_To,SEPM2.First_Name+' '+SEPM2.Last_Name 'Sent_To_Name',convert(varchar,SUAD.Activity_Date,0) 'Activity_Date2' from Setup_user_activity_detail SUAD, setup_employee_personal_master SEPM1, setup_employee_personal_master SEPM2 where SUAD.User_ID=SEPM1.User_ID and SUAD.Sent_To=SEPM2.User_ID and SUAD.Form_ID='" & _FormID & "' and SUAD.Transaction_ID='" & _TransactionID & "' order by SUAD.Activity_Date")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    'Public Function SelectAllRecord() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = objDataBase.QueryTable("select Activity_ID,User_ID,Form_ID,Activity_Type,Activity_Date,Transaction_ID,Sent_To from Setup_user_activity_detail ")
    '        Return tempDataTable

    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try

    'End Function

#End Region

End Class
