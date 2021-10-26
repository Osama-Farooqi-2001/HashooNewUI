Imports System.Data
Imports System.Data.Sql
Imports System.Data.SqlClient
Imports Microsoft.VisualBasic
Imports Modules.Common
Imports System.Text
Imports Procurement.ProcurementBOL

Public Class MonthlyClosing

#Region " Declaration "
    
    Private objDataBase As New clsSetup()
    Private objData As SqlDataAccessLayer
    Private _cls As clsSetup
    Private saBO As New SystemActivityBusinessObject()

    Dim objTransaction As New TransactionStatusBusinessObject

#End Region

#Region "Inventory Monthly Closing"

    Public Function MonthlyClosingStartupData(ByVal UserName As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = UserName

            rst = objDataBase.FillDataSet("SP_MONTHLY_CLOSING_INVENTORY_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function InsertMonthlyClosingRecord(ByVal Warehouse_ID As Integer, ByVal BalanceDate As DateTime, ByVal Property_ID As Integer, ByVal Closing_By_ID As Integer) As Result

        Dim RetVal As Result
        Dim params As New ArrayList
        Try
            params.Add(New SqlParameter("@Warehouse_id", Warehouse_ID))
            params.Add(New SqlParameter("@BalanceDate", BalanceDate))
            params.Add(New SqlParameter("@Property_ID", Property_ID))
            params.Add(New SqlParameter("@Closing_By_ID", Closing_By_ID))


            RetVal = InsertMonthlyClosingMasterRecord(params)

            Return RetVal

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function InsertCLosingBalanceintoTable(ByVal Warehouse_ID As Integer, ByVal BalanceDate As DateTime, ByVal Property_ID As Integer, ByVal Closing_By_ID As Integer, ByVal Is_Closed As Boolean) As Result
        Dim RetVal As Result
        Dim params As New ArrayList
        Try
            params.Add(New SqlParameter("@Warehouse_id", Warehouse_ID))
            params.Add(New SqlParameter("@BalanceDate", BalanceDate))
            params.Add(New SqlParameter("@Property_ID", Property_ID))
            params.Add(New SqlParameter("@Created_by_ID", Closing_By_ID))
            params.Add(New SqlParameter("@Is_Closed", Is_Closed))

            RetVal = InsertCLosingBalanceintoTable(params)

            Return RetVal

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function InsertMonthlyClosingMasterRecord(ByVal params As ArrayList) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_MONTHLY_STOCK_DETAIL_BY_PROPERTY", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function MONTHCHECKBYUSERDETAIL(ByVal BalanceDate As DateTime, ByVal Property_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@Date")
            paramValues.Add(BalanceDate)
            param.Add("@Property_ID")
            paramValues.Add(Property_ID)
            rst = objDataBase.FillResultDataSet("SP_MONTH_CHECK_BY_USER_DETAIL", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function CHECKCLOSINGSTORESTATUS(ByVal BalanceDate As DateTime, ByVal Warehouse_id As Integer, ByVal Property_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@BalanceDate")
            paramValues.Add(BalanceDate)
            param.Add("@Warehouse_id")
            paramValues.Add(Warehouse_id)
            param.Add("@Property_ID")
            paramValues.Add(Property_ID)
            rst = objDataBase.FillResultDataSet("SP_CHECK_CLOSING_STORE_STATUS", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertCLosingBalanceintoTable(ByVal params As ArrayList) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("INSERT_MONTHLY_STOCK_CLOSING_BALANCE_DETAIL_BY_PROPERTY", objCommand, False)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function ClosingGrid(ByVal BalanceDate As DateTime, ByVal Property_ID As Integer, ByVal Warehouse_id As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@BalanceDate", SqlDbType.DateTime).Value = BalanceDate
            objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID
            objCommand.Parameters.Add("@Warehouse_id", SqlDbType.Int).Value = Warehouse_id
            rst = objDataBase.FillDataSet("SP_CHECK_RN_IN_CHECKED_BY_CHECKING", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function ClosingGridExcel(ByVal BalanceDate As String, ByVal Property_ID As Integer, ByVal Warehouse_id As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@BalanceDate", SqlDbType.VarChar).Value = BalanceDate
            objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID
            objCommand.Parameters.Add("@Warehouse_id", SqlDbType.Int).Value = Warehouse_id
            rst = objDataBase.FillDataSet("SP_CHECK_RN_IN_CHECKED_BY_CHECKING_EXCEL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function UpdateDateTime(ByVal BalanceDate As String, ByVal Property_ID As Integer, ByVal Warehouse_id As Integer, ByVal ClosingByID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@BalanceDate", SqlDbType.VarChar).Value = BalanceDate
            objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID
            objCommand.Parameters.Add("@Warehouse_id", SqlDbType.Int).Value = Warehouse_id
            objCommand.Parameters.Add("@Closing_By_ID", SqlDbType.Int).Value = ClosingByID
            rst = objDataBase.FillDataSet("SP_UPDATE_MONTH_CLOSING_DATE_TIME", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

#End Region

End Class
