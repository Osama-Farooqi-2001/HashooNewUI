Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL

Public Class OtherServiceBusinessObject

#Region "Declarations"

    Private OtherServiceDO As New OtherServicesDataObject(Connections.PMS)
    Private _OtherServiceID As Integer
    Private _OtherServiceName As String

#End Region

#Region "Property"

    Public Property OtherServiceID() As Integer
        Get
            Return _OtherServiceID
        End Get
        Set(ByVal value As Integer)
            _OtherServiceID = value
        End Set
    End Property

    Public Property OtherServiceName() As String
        Get
            Return _OtherServiceName
        End Get
        Set(ByVal value As String)
            _OtherServiceName = value
        End Set
    End Property

#End Region

#Region "Procedures"

    Public Function InsertOtherServices() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Other_Service_Name", Me.OtherServiceName))

        Return OtherServiceDO.InsertOtherServices(params)

    End Function

    Public Function UpdateOtherServices() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Other_Service_ID", Me.OtherServiceID))
        params.Add(New SqlParameter("@Other_Service_Name", Me._OtherServiceName))

        Return OtherServiceDO.UpdateOtherServices(params)

    End Function

    Public Function GetOtherServiceData() As Result
        Return OtherServiceDO.GetOtherServiceMasterData()
    End Function

#End Region
End Class
