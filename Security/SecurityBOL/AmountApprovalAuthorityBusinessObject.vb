Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL

Public Class AmountApprovalAuthorityBusinessObject
#Region "Declaration"
    Private AmountApprovalAuthorityDO As New AmountApprovalAuthorityDataObject(Connections.SECURITY)
    Private _AmountApprovalAuthorityID As Long
    Private _FormID As Long
    Private _ApprovalID As Long
    Private _UserID As String
    Private _Amount As Decimal

    Private _PreparedByID As String
    Private _PreparedDate As DateTime
    Private _ModifiedByID As String
    Private _ModifiedDate As DateTime
#End Region

#Region "Property"

    Public Property AmountApprovalAuthorityID As Long
        Get
            Return _AmountApprovalAuthorityID
        End Get
        Set(ByVal value As Long)
            _AmountApprovalAuthorityID = value
        End Set
    End Property

    Public Property FormID As Long
        Get
            Return _FormID
        End Get
        Set(ByVal value As Long)
            _FormID = value
        End Set
    End Property

    Public Property ApprovalID As Integer
        Get
            Return _ApprovalID
        End Get
        Set(ByVal value As Integer)
            _ApprovalID = value
        End Set
    End Property

    Public Property UserID As String
        Get
            Return _UserID
        End Get
        Set(ByVal value As String)
            _UserID = value
        End Set
    End Property

    Public Property Amount As Decimal
        Get
            Return _Amount
        End Get
        Set(ByVal value As Decimal)
            _Amount = value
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

    Public Property PreparedDate() As DateTime
        Get
            Return _PreparedDate
        End Get
        Set(ByVal value As DateTime)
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

    Public Property ModifiedDate() As DateTime
        Get
            Return _ModifiedDate
        End Get
        Set(ByVal value As DateTime)
            _ModifiedDate = value
        End Set
    End Property

#End Region

#Region "Procedure"

    Public Function InsertRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            data.Add(FormID)
            data.Add(ApprovalID)
            data.Add(UserID)
            data.Add(Amount)
            data.Add(PreparedByID)
            data.Add(PreparedDate)

            _RetVal = AmountApprovalAuthorityDO.InsertRecord(data)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            data.Add(AmountApprovalAuthorityID)
            data.Add(FormID)
            data.Add(ApprovalID)
            data.Add(UserID)
            data.Add(Amount)
            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            _RetVal = AmountApprovalAuthorityDO.UpdateRecord(data)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectAllFormRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = AmountApprovalAuthorityDO.SelectAllFormRecord()
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectAllApprovalRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = AmountApprovalAuthorityDO.SelectAllApprovalRecord()
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectAllUserRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = AmountApprovalAuthorityDO.SelectAllUserRecord()
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectAllRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = AmountApprovalAuthorityDO.SelectAllRecord()
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetAmountApproval(FormID As Integer, ApprovalID As Integer, UserID As String) As Result
        Dim params As New ArrayList
        params.Add(New SqlParameter("@FormID", FormID))
        params.Add(New SqlParameter("@ApprovalID", ApprovalID))
        params.Add(New SqlParameter("@UserID", UserID))

        Try
            Return AmountApprovalAuthorityDO.GetAmountApproval(params)
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region
End Class
