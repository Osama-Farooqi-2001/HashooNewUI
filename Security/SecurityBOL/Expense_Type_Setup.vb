Imports System.Data
Imports System.Data.Sql
Imports System.Data.Sqlclient
Imports Microsoft.VisualBasic
Imports Modules.Common

Public Class Expense_Type_Setup

#Region " Declaration "
    Private _ExpenseTypeID As Long
    Private _ExpenseTypeName As String

    'Same in All Setups
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private objDataBase As New SqlDataAccessLayer(Connections.PMS)

#End Region

#Region "Property"

    Public Property ExpenseTypeID() As Long
        Get
            Return _ExpenseTypeID
        End Get
        Set(ByVal value As Long)
            _ExpenseTypeID = value
        End Set
    End Property

    Public Property ExpenseTypeName() As String
        Get
            Return _ExpenseTypeName
        End Get
        Set(ByVal value As String)
            _ExpenseTypeName = value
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
            objCommand.Parameters.Add("@Expense_Type_Name", SqlDbType.VarChar).Value = ExpenseTypeName
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = CreatedByID
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = CreatedDate
            objCommand.Parameters.Add("@Is_Active", SqlDbType.TinyInt).Value = IsActive
            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_CAR_EXPENSE_TYPE_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Expense_Type_ID", SqlDbType.BigInt).Value = ExpenseTypeID
            objCommand.Parameters.Add("@Expense_Type_Name", SqlDbType.VarChar).Value = ExpenseTypeName
            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = ModifiedByID
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = ModifiedDate
            objCommand.Parameters.Add("@Is_Active", SqlDbType.TinyInt).Value = IsActive

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_CAR_EXPENSE_TYPE_MASTER_UPDATE", objCommand)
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
            tempDataTable = objDataBase.QueryTable("select Expense_Type_ID,Expense_Type_Name,(CASE WHEN Is_Active = 1 THEN 'Yes' ELSE 'No' END) 'Is_Active' from Setup_CAR_expense_type_Master order by 2")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region

End Class
