Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL

Public Class VehicleTypeBusinessObject

#Region "Declarations"

    Private VehicleTypeDO As New VehicleTypeDataObject(Connections.MASTER_SETUP)

    Private _VehicleTypeID As Integer
    Private _VehicleTypeName As String
    Private _VehicleCharges As Double
    Private _TravelModeID As Integer
#End Region

#Region "Property"

    Public Property VehicleTypeID() As Integer
        Get
            Return _VehicleTypeID
        End Get
        Set(ByVal value As Integer)
            _VehicleTypeID = value
        End Set
    End Property

    Public Property VehicleTypeName() As String
        Get
            Return _VehicleTypeName
        End Get
        Set(ByVal value As String)
            _VehicleTypeName = value
        End Set
    End Property

    Public Property TravelModeID() As Integer
        Get
            Return _TravelModeID
        End Get
        Set(ByVal value As Integer)
            _TravelModeID = value
        End Set
    End Property

    Public Property VehicleCharges() As Double
        Get
            Return _VehicleCharges
        End Get
        Set(ByVal value As Double)
            _VehicleCharges = value
        End Set
    End Property

#End Region

#Region "Procedures"

    Public Function GetTravelModeData() As Result
        Return VehicleTypeDO.GetTravelModeData()
    End Function

    Public Function GetVehicleTypeData(ByVal TravelModeID As Integer) As Result
        Return VehicleTypeDO.GetVehicleTypeData(TravelModeID)
    End Function

    Public Function InsertVehicleTypeRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Vehicle_Type_Name", Me.VehicleTypeName))
        params.Add(New SqlParameter("@Vehicle_Charges", Me.VehicleCharges))
        params.Add(New SqlParameter("@Travel_Mode_ID", Me.TravelModeID))

        Return VehicleTypeDO.InsertVehicleTypeRecord(params)

    End Function

    Public Function UpdateVehicleTypeRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Vehicle_Type_ID", Me.VehicleTypeID))
        params.Add(New SqlParameter("@Vehicle_Type_Name", Me.VehicleTypeName))
        params.Add(New SqlParameter("@Vehicle_Charges", Me.VehicleCharges))
        params.Add(New SqlParameter("@Travel_Mode_ID", Me.TravelModeID))

        Return VehicleTypeDO.UpdateVehicleTypeRecord(params)

    End Function

#End Region

End Class
