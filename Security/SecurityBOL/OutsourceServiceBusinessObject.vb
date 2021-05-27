Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL

Public Class OutsourceServiceBusinessObject

#Region "Declarations"

    Private OutsourceServiceDO As New OutsourceServiceDataObject(Connections.Procurement)
    Private _Outsource_Service_ID As Integer
    Private _Outsource_Service_Name As String
    Private _Expenditure_Type_ID As Integer

#End Region

#Region "Property"

    Public Property Outsource_Service_ID() As Integer
        Get
            Return _Outsource_Service_ID
        End Get
        Set(ByVal value As Integer)
            _Outsource_Service_ID = value
        End Set
    End Property

    Public Property Outsource_Service_Name() As String
        Get
            Return _Outsource_Service_Name
        End Get
        Set(ByVal value As String)
            _Outsource_Service_Name = value
        End Set
    End Property

    Public Property Expenditure_Type_ID() As Integer
        Get
            Return _Expenditure_Type_ID
        End Get
        Set(ByVal value As Integer)
            _Expenditure_Type_ID = value
        End Set
    End Property



#End Region

#Region "Procedures"

    Public Function InsertMasterRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Outsource_Service_Name", Me.Outsource_Service_Name))
        params.Add(New SqlParameter("@Expenditure_Type_ID", Me.Expenditure_Type_ID))

        Return OutsourceServiceDO.InsertMasterData(params)

    End Function

    Public Function UpdateMasterRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Outsource_Service_ID", Me.Outsource_Service_ID))
        params.Add(New SqlParameter("@Outsource_Service_Name", Me.Outsource_Service_Name))
        params.Add(New SqlParameter("@Expenditure_Type_ID", Me.Expenditure_Type_ID))

        Return OutsourceServiceDO.UpdateMasterData(params)

    End Function

    Public Function GetMasterData() As Result
        Return OutsourceServiceDO.GetMasterData()
    End Function


    Public Function GetOutSourceService(ByVal name As String) As Result

        Dim params As New ArrayList

        params.Add(New SqlParameter("@OutsourceService", name.ToLower()))

        Return OutsourceServiceDO.GetOutSourceService(params)
    End Function

#End Region

End Class
