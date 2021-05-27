Imports System.Data
Imports System.Data.Sql
Imports System.Data.Sqlclient
Imports Microsoft.VisualBasic

Public Class Current_Balance_Setup

#Region " Declaration "
    Private _CurrentBalanceID As Long
    Private _ItemID As String
    Private _BalanceQuantity As Double
    Private _WarehouseID As Long
    Private _NatureID As Long
    Private _StatusID As String
    Private _BalanceDate As Date

    Private _UnitPrice As Double

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date

    Private objDataBase As New clsSetup()

#End Region

#Region "Property"

    Public Property CurrentBalanceID() As Long
        Get
            Return _CurrentBalanceID
        End Get
        Set(ByVal value As Long)
            _CurrentBalanceID = value
        End Set
    End Property

    Public Property BalanceQuantity() As Double
        Get
            Return _BalanceQuantity
        End Get
        Set(ByVal value As Double)
            _BalanceQuantity = value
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

    Public Property WarehouseID() As Long
        Get
            Return _WarehouseID
        End Get
        Set(ByVal value As Long)
            _WarehouseID = value
        End Set
    End Property

    Public Property NatureID() As Long
        Get
            Return _NatureID
        End Get
        Set(ByVal value As Long)
            _NatureID = value
        End Set
    End Property

    Public Property StatusID() As String
        Get
            Return _StatusID
        End Get
        Set(ByVal value As String)
            _StatusID = value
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

    Public Property BalanceDate() As Date
        Get
            Return _BalanceDate
        End Get
        Set(ByVal value As Date)
            _BalanceDate = value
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

    Public Property UnitPrice() As Double
        Get
            Return _UnitPrice
        End Get
        Set(ByVal value As Double)
            _UnitPrice = value
        End Set
    End Property

#End Region

#Region "Procedure"

    Public Function InsertRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = ItemID
            objCommand.Parameters.Add("@Balance_Quantity", SqlDbType.Money).Value = BalanceQuantity
            'objCommand.Parameters.Add("@Receive_Quantity", SqlDbType.Money).Value = 0
            'objCommand.Parameters.Add("@Issue_Quantity", SqlDbType.Money).Value = 0
            'objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = ""
            objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = WarehouseID
            objCommand.Parameters.Add("@Nature_ID", SqlDbType.BigInt).Value = NatureID
            objCommand.Parameters.Add("@Status_ID", SqlDbType.Char).Value = StatusID
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = CreatedByID
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = CreatedDate
            objCommand.Parameters.Add("@Balance_Date", SqlDbType.DateTime).Value = BalanceDate
            objCommand.Parameters.Add("@Unit_Price", SqlDbType.Money).Value = UnitPrice

            _RetVal = objDataBase.ExecuteNonQuery("SP_current_balance_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Current_Balance_ID", SqlDbType.BigInt).Value = CurrentBalanceID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = ItemID
            objCommand.Parameters.Add("@Balance_Quantity", SqlDbType.Money).Value = BalanceQuantity
            'objCommand.Parameters.Add("@Receive_Quantity", SqlDbType.Money).Value = 0
            'objCommand.Parameters.Add("@Issue_Quantity", SqlDbType.Money).Value = 0
            'objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = ""
            objCommand.Parameters.Add("@Warehouse_ID", SqlDbType.BigInt).Value = WarehouseID
            objCommand.Parameters.Add("@Nature_ID", SqlDbType.BigInt).Value = NatureID
            objCommand.Parameters.Add("@Status_ID", SqlDbType.Char).Value = StatusID
            objCommand.Parameters.Add("@Balance_Date", SqlDbType.DateTime).Value = BalanceDate
            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = ModifiedByID
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = ModifiedDate
            objCommand.Parameters.Add("@Unit_Price", SqlDbType.Money).Value = UnitPrice

            _RetVal = objDataBase.ExecuteNonQuery("sp_current_balance_Update", objCommand)
            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _ItemID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("Select FYB.Financial_Year_Balance_ID, FYB.Item_ID,SIM.Name 'Item_Name',Convert(varchar,FYB.Balance_Quantity,102) Balance_Quantity, FYB.Balance_Date,FYB.Warehouse_ID,SWM.Warehouse_Name,FYB.Item_Nature_ID,SNM.Item_Nature,(Case FYB.Status_ID When 'O' Then 'Approved' When 'F' Then 'Rejected' When 'R' Then 'Inspection' When 'N' Then 'Inspection' End) Status_ID From FINANCIAL_YEAR_BALANCE FYB Inner Join inventory_Setup_Item_Master SIM On FYB.Item_ID = SIM.Item_ID Inner Join Setup_Warehouse_Master SWM On FYB.Warehouse_ID = SWM.Warehouse_ID Inner Join Setup_Item_Nature_Master SNM  On FYB.Item_Nature_ID = SNM.Item_Nature_ID Where FYB.Item_ID= '" & _ItemID & "' order by 3")
            'tempDataTable = objDataBase.QueryTable("select CB.Current_Balance_ID,CB.Item_ID,SIM.Name 'Item_Name',Convert(varchar,CB.Balance_Quantity,102) Balance_Quantity,CB.Warehouse_ID,SWM.Warehouse_Name,CB.Nature_ID,SNM.Nature,CB.Status_ID from Current_Balance CB, inventory_Setup_Item_Master SIM,Setup_Warehouse_Master SWM,Setup_Nature_Master SNM where CB.Item_ID=SIM.Item_ID And CB.Warehouse_ID=SWM.Warehouse_ID And CB.Nature_ID=SNM.Nature_ID And CB.Item_ID= '" & _ItemID & "' order by 3")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function GetStartUpData() As DataSet
        Try
            Dim ds As New DataSet

            ds = objDataBase.Query("select Item_Nature_ID 'Nature_ID',Item_Nature 'Nature' from Setup_Item_nature_Master order by 2; select Warehouse_ID,Warehouse_Name from Setup_Warehouse_Master order by 2; select Category_ID,Category_Name from Setup_Category_Master order by 2 ")
            Return ds

        Catch ex As Exception
           ex.ToString()
        End Try

    End Function

    'Public Function SelectNatureRecord() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = objDataBase.QueryTable("select Item_Nature_ID 'Nature_ID',Item_Nature 'Nature' from Setup_Item_nature_Master order by 2")
    '        Return tempDataTable

    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try

    'End Function

    'Public Function SelectWarehouseRecord() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = objDataBase.QueryTable("select Warehouse_ID,Warehouse_Name from Setup_Warehouse_Master order by 2")
    '        Return tempDataTable

    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try

    'End Function

    'Public Function SelectItemCategoryRecord() As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        tempDataTable = objDataBase.QueryTable("select Category_ID,Category_Name from Setup_Category_Master order by 2")
    '        Return tempDataTable

    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try

    'End Function

    Public Function SelectItemRecord(ByVal _CategoryID As Long) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select Item_ID,Name from inventory_Setup_Item_Master where Category_ID=" & _CategoryID & " order by 2")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region

End Class
