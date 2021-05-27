Imports System.Data
Imports System.Data.Sql
Imports System.Data.Sqlclient
Imports Microsoft.VisualBasic
Imports Comstar.Modules.Common
Public Class Cash_Advance_Request_Detail1_OLD

#Region " Declaration "
    Private _CARDetail1ID As Long
    Private _TransactionID As String
    Private _SiteID As Long
    Private _ServiceID As Long

    Private objDataBase As New clsSetup(Connections.SALES_SURVEY)

#End Region

#Region "Property"

    Public Property CARDetail1ID() As Long
        Get
            Return _CARDetail1ID
        End Get
        Set(ByVal value As Long)
            _CARDetail1ID = value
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

    Public Property SiteID() As Long
        Get
            Return _SiteID
        End Get
        Set(ByVal value As Long)
            _SiteID = value
        End Set
    End Property

    Public Property ServiceID() As Long
        Get
            Return _ServiceID
        End Get
        Set(ByVal value As Long)
            _ServiceID = value
        End Set
    End Property

#End Region

#Region "Procedure"

    Public Function InsertRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = TransactionID
            objCommand.Parameters.Add("@Site_ID", SqlDbType.BigInt).Value = SiteID
            objCommand.Parameters.Add("@Service_ID", SqlDbType.BigInt).Value = ServiceID
            _RetVal = objDataBase.ExecuteNonQuery("sp_cash_advance_request_detail1_insert", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@CAR_Detail1_ID", SqlDbType.BigInt).Value = CARDetail1ID
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = TransactionID
            objCommand.Parameters.Add("@Site_ID", SqlDbType.BigInt).Value = SiteID
            objCommand.Parameters.Add("@Service_ID", SqlDbType.BigInt).Value = ServiceID

            _RetVal = objDataBase.ExecuteNonQuery("sp_cash_advance_request_detail1_update", objCommand)
            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function DeleteRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@CAR_Detail1_ID", SqlDbType.BigInt).Value = CARDetail1ID
            _RetVal = objDataBase.ExecuteNonQuery("sp_cash_advance_request_detail1_delete", objCommand)
            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectRecord(ByVal _TransactionID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select CAR_Detail1_ID,CARD.Site_ID,SSM.Site_Name+' '+SCM.City_Name 'Site_Name',CARD.Service_ID,SSEM.Name 'Service_Name' from cash_advance_request_detail1 CARD, setup_site_master SSM, setup_service_master SSEM,setup_city_master SCM where SCM.City_ID=SSM.City_ID And CARD.Site_ID=SSM.Site_ID And CARD.Service_ID=SSEM.Service_ID and CARD.Transaction_ID ='" & _TransactionID & "' order by Site_Name")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectServiceRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select Service_ID,Name 'Service_Name' from Setup_Service_Master order by 2")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectSiteRecord(ByVal _MainID As Long) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("Select s.Site_ID,s.Site_Name+' '+c.City_Name 'Site_Name' from setup_site_master s, setup_city_master c where s.City_ID=c.City_ID and s.Main_Type='C' and s.Main_ID=" & _MainID & " and s.IsActive=1 order by 2")

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region

End Class
