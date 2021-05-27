Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL

Public Class LaborBusinessObject

#Region "Declarations"

    Private LaborDO As New LaborDataObject(Connections.MASTER_SETUP)
    Private _LaborID As Integer
    Private _LaborName As String
    Private _LaborCharges As Double
    Private _TADACharges As Double

#End Region

#Region "Property"

    Public Property LaborID() As Integer
        Get
            Return _LaborID
        End Get
        Set(ByVal value As Integer)
            _LaborID = value
        End Set
    End Property

    Public Property LaborName() As String
        Get
            Return _LaborName
        End Get
        Set(ByVal value As String)
            _LaborName = value
        End Set
    End Property

    Public Property LaborCharges() As Double
        Get
            Return _LaborCharges
        End Get
        Set(ByVal value As Double)
            _LaborCharges = value
        End Set
    End Property

    Public Property TADACharges() As Double
        Get
            Return _TADACharges
        End Get
        Set(ByVal value As Double)
            _TADACharges = value
        End Set
    End Property
#End Region

#Region "Procedures"

    Public Function InsertLabor() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Labor_Name", Me.LaborName))
        params.Add(New SqlParameter("@Labor_Charges", Me.LaborCharges))
        params.Add(New SqlParameter("@TADA_Charges", Me.TADACharges))

        Return LaborDO.InsertlaborMasterData(params)

    End Function

    Public Function UpdateLabor() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Labor_ID", Me.LaborID))
        params.Add(New SqlParameter("@Labor_Name", Me.LaborName))
        params.Add(New SqlParameter("@Labor_Charges", Me.LaborCharges))
        params.Add(New SqlParameter("@TADA_Charges", Me.TADACharges))

        Return LaborDO.UpdatelaborMasterData(params)

    End Function

    Public Function GetLaborMasterData() As Result
        Return LaborDO.GetlaborMasterData()
    End Function

#End Region

End Class
