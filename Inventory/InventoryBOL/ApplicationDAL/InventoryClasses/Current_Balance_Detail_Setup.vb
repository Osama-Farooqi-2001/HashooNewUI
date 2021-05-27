Imports System.Data
Imports System.Data.Sql
Imports System.Data.Sqlclient
Imports Microsoft.VisualBasic

Public Class Current_Balance_Detail_Setup

#Region " Declaration "
    Private _CurrentBalanceDetail1ID As Long
    Private _CurrentBalanceID As Long
    Private _ItemID As String
    Private _Quantity As Long
    Private _SerialNo As String

    Private objDataBase As New clsSetup()

#End Region

#Region "Property"

    Public Property CurrentBalanceDetail1ID() As Long
        Get
            Return _CurrentBalanceDetail1ID
        End Get
        Set(ByVal value As Long)
            _CurrentBalanceDetail1ID = value
        End Set
    End Property

    Public Property CurrentBalanceID() As Long
        Get
            Return _CurrentBalanceID
        End Get
        Set(ByVal value As Long)
            _CurrentBalanceID = value
        End Set
    End Property

    Public Property Quantity() As Long
        Get
            Return _Quantity
        End Get
        Set(ByVal value As Long)
            _Quantity = value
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

    Public Property SerialNo() As String
        Get
            Return _SerialNo
        End Get
        Set(ByVal value As String)
            _SerialNo = value
        End Set
    End Property

#End Region

#Region "Procedure"

    Public Function InsertRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Financial_Year_Balance_ID", SqlDbType.BigInt).Value = CurrentBalanceID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = ItemID
            objCommand.Parameters.Add("@Quantity", SqlDbType.Money).Value = Quantity
            objCommand.Parameters.Add("@Serial_No", SqlDbType.VarChar).Value = SerialNo
            _RetVal = objDataBase.ExecuteNonQuery("SP_Current_Balance_Detail1_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Financial_Year_Balance_Detail1_ID", SqlDbType.BigInt).Value = CurrentBalanceDetail1ID
            objCommand.Parameters.Add("@Financial_Year_Balance_ID", SqlDbType.BigInt).Value = CurrentBalanceID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = ItemID
            objCommand.Parameters.Add("@Quantity", SqlDbType.Money).Value = Quantity
            objCommand.Parameters.Add("@Serial_No", SqlDbType.VarChar).Value = SerialNo
            _RetVal = objDataBase.ExecuteNonQuery("SP_Current_Balance_Detail1_Update", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _FinancialYearBalanceID As Long) As DataTable
        Dim tempDataTable As New DataTable
        Try

            'tempDataTable = objDataBase.QueryTable("select CBD.Current_Balance_Detail1_ID,CBD.Current_Balance_ID,CBD.Serial_No from Current_Balance_Detail1 CBD where CBD.Current_Balance_ID=" & _CurrentBalanceID & " order by 3")
            tempDataTable = objDataBase.QueryTable("select ROW_NUMBER() OVER (ORDER BY CBD.Serial_No ) 'SNO', CBD.Financial_Year_Balance_Detail1_ID,CBD.Financial_Year_Balance_ID,CBD.Serial_No from FINANCIAL_YEAR_BALANCE_DETAIL1 CBD where CBD.Financial_Year_Balance_ID=" & _FinancialYearBalanceID & " order by CBD.Serial_No")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region

End Class
