Imports System.Data
Imports System.Data.Sql
Imports System.Data.SqlClient
Imports Modules.Common
Imports Microsoft.VisualBasic

Public Class Customer_Category_Setup

#Region " Declaration "
    Private _CustomerCategoryID As Long
    Private _CustomerCategoryName As String
    Private _CustomerCategoryDescription As String

    'Same in All Setups
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private objDataBase As New SqlDataAccessLayer(Connections.MASTER_SETUP)

#End Region

#Region "Property"

    Public Property CustomerCategoryID() As Long
        Get
            Return _CustomerCategoryID
        End Get
        Set(ByVal value As Long)
            _CustomerCategoryID = value
        End Set
    End Property

    Public Property CustomerCategoryName() As String
        Get
            Return _CustomerCategoryName
        End Get
        Set(ByVal value As String)
            _CustomerCategoryName = value
        End Set
    End Property

    Public Property CustomerCategoryDescription() As String
        Get
            Return _CustomerCategoryDescription
        End Get
        Set(ByVal value As String)
            _CustomerCategoryDescription = value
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

#End Region

#Region "Procedure"

    Public Function InsertRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Customer_Category_Name", SqlDbType.VarChar).Value = CustomerCategoryName
            objCommand.Parameters.Add("@Customer_Category_Description", SqlDbType.NText).Value = CustomerCategoryDescription
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = CreatedByID
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = CreatedDate
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = IsActive
            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_CUSTOMER_CATEGORY_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Customer_Category_ID", SqlDbType.BigInt).Value = CustomerCategoryID
            objCommand.Parameters.Add("@Customer_Category_Name", SqlDbType.VarChar).Value = CustomerCategoryName
            objCommand.Parameters.Add("@Customer_Category_Description", SqlDbType.NText).Value = CustomerCategoryDescription
            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = ModifiedByID
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = ModifiedDate
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = IsActive

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_CUSTOMER_CATEGORY_MASTER_Update", objCommand)
            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectAllRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select Customer_Category_ID,Customer_Category_Name,Customer_Category_Description ,(CASE WHEN IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_Customer_Category_Master order by 2")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region

End Class
