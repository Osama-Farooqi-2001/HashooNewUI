Imports System.Data.SqlClient
Imports HumanResource.HumanResourceDAL
Imports Modules.Common

Public Class SubDivisionBusinessObject

#Region "Declaration"
    Private _SubDivisionID As Integer
    Private _DepartmentID As Integer
    Private _SubDivisionName As String
    Private _IsActive As Byte
    Private _CreatedByID As String
    Private _CreatedDate As Date

    Dim SDDO As New SubDivisionDataObject(Connections.MASTER_SETUP)
#End Region

#Region "Property"
    Public Property SubDivisionID() As Integer
        Get
            Return _SubDivisionID
        End Get
        Set(ByVal value As Integer)
            _SubDivisionID = value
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

    Public Property SubDivisionName() As String
        Get
            Return _SubDivisionName
        End Get
        Set(ByVal value As String)
            _SubDivisionName = value
        End Set
    End Property

    Public Property CreatedByID() As String
        Get
            Return _CreatedByID
        End Get
        Set(ByVal value As String)
            _CreatedByID = value
        End Set
    End Property

    Public Property CreatedDate() As Date
        Get
            Return _CreatedDate
        End Get
        Set(ByVal value As Date)
            _CreatedDate = value
        End Set
    End Property

    Public Property IsActive() As Byte
        Get
            Return _IsActive
        End Get
        Set(ByVal value As Byte)
            _IsActive = value
        End Set
    End Property

#End Region

#Region "Procedure"

    Public Function InsertRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Sub_Division_Name", Me.SubDivisionName))
        params.Add(New SqlParameter("@Department_ID", Me.DepartmentID))
        params.Add(New SqlParameter("@Created_By_ID", Me.CreatedByID))
        params.Add(New SqlParameter("@Created_Date", Me.CreatedDate))
        params.Add(New SqlParameter("@Is_Active", Me.IsActive))

        Return SDDO.InsertRecord(params)

    End Function

    Public Function UpdateRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Sub_Division_ID", Me.SubDivisionID))
        params.Add(New SqlParameter("@Sub_Division_Name", Me.SubDivisionName))
        params.Add(New SqlParameter("@Department_ID", Me.DepartmentID))
        params.Add(New SqlParameter("@Created_By_ID", Me.CreatedByID))
        params.Add(New SqlParameter("@Created_Date", Me.CreatedDate))
        params.Add(New SqlParameter("@Is_Active", Me.IsActive))

        Return SDDO.UpdateRecord(params)
    End Function

    Public Function GetStartupData() As Result
        Return SDDO.GetStartupData()
    End Function

    Public Function GetData() As Result
        Return SDDO.GetData()
    End Function

#End Region

End Class
