Imports System.Data
Imports System.Data.Sql
Imports System.Data.Sqlclient
Imports Microsoft.VisualBasic

Public Class Assign_Service_Item_Setup

#Region " Declaration "
    Private _AssignID As Long
    Private _ServiceID As Long
    Private _ItemID As String
    Private _IsPrimary As Byte

    'Same in All Setups
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private objDataBase As New clsSetup()

#End Region

#Region "Property"

    Public Property AssignID() As Long
        Get
            Return _AssignID
        End Get
        Set(ByVal value As Long)
            _AssignID = value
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

    Public Property ItemID() As String
        Get
            Return _ItemID
        End Get
        Set(ByVal value As String)
            _ItemID = value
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

    Public Property IsActive() As Byte
        Get
            Return _IsActive
        End Get
        Set(ByVal value As Byte)
            _IsActive = value
        End Set
    End Property

    Public Property IsPrimary() As Byte
        Get
            Return _IsPrimary
        End Get
        Set(ByVal value As Byte)
            _IsPrimary = value
        End Set
    End Property

#End Region

#Region "Procedure"

    Public Function InsertRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Service_ID", SqlDbType.BigInt).Value = ServiceID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = ItemID
            objCommand.Parameters.Add("@Is_Primary", SqlDbType.TinyInt).Value = IsPrimary
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = CreatedByID
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = CreatedDate
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = IsActive
            _RetVal = objDataBase.ExecuteNonQuery("SP_SETUP_ASSIGN_SERVICE_ITEM_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Assign_ID", SqlDbType.BigInt).Value = AssignID
            objCommand.Parameters.Add("@Service_ID", SqlDbType.BigInt).Value = ServiceID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = ItemID
            objCommand.Parameters.Add("@Is_Primary", SqlDbType.TinyInt).Value = IsPrimary
            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = ModifiedByID
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = ModifiedDate
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = IsActive

            _RetVal = objDataBase.ExecuteNonQuery("sp_Setup_assign_service_item_Master_Update", objCommand)
            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _ServiceID As Long) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select Assign_ID,Service_ID,SIM.Category_ID ,SASIM.Item_ID,SIM.Name,(CASE WHEN SASIM.Is_Primary = 1 THEN 'Yes' ELSE 'No' END) 'Is_Primary' from Setup_Assign_Service_Item_Master SASIM, Inventory_Setup_Item_Master SIM where SASIM.Item_ID=SIM.Item_ID And SASIM.Service_ID=" & _ServiceID & " order by Name")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectServiceRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select Service_ID,Name from Setup_Service_Master order by 2")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectItemCategoryRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select Category_ID,Category_Name from Setup_Category_Master order by 2")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectItemRecord(ByVal _CategoryID As Long) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select Item_ID,Name from Inventory_Setup_Item_Master where Category_ID=" & _CategoryID & " order by 2")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region

End Class
