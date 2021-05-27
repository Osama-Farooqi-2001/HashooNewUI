Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL

Public Class TravelModeBusinessObject

#Region "Declarations"

    Private TravelModeDO As New TravelModeDataObject(Connections.MASTER_SETUP)
    Private _TravelModeID As Integer
    Private _TravelModeName As String

#End Region

#Region "Property"


    Public Property TravelModeID() As Integer
        Get
            Return _TravelModeID
        End Get
        Set(ByVal value As Integer)
            _TravelModeID = value
        End Set
    End Property

    Public Property TravelModeName() As String
        Get
            Return _TravelModeName
        End Get
        Set(ByVal value As String)
            _TravelModeName = value
        End Set
    End Property

#End Region

#Region "Procedures"

    Public Function InsertTravelMode() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Travel_Mode_Name", Me.TravelModeName))

        Return TravelModeDO.InsertTravelModeMasterData(params)

    End Function

    Public Function UpdateTravelMode() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Travel_Mode_ID", Me.TravelModeID))
        params.Add(New SqlParameter("@Travel_Mode_Name", Me.TravelModeName))

        Return TravelModeDO.UpdateTravelModeMasterData(params)

    End Function

    Public Function GetTravelModeMasterData() As Result
        Return TravelModeDO.GetTravelModeMasterData()
    End Function

#End Region
End Class
