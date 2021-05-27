Imports System.Data.SqlClient
Imports Modules.Common

Public Class EmployeeStateDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"
    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Leaving_State_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@Joining_Date", SqlDbType.DateTime).Value = data(2)
            objCommand.Parameters.Add("@Leaving_Date", SqlDbType.DateTime).Value = IIf(data(3) = Nothing, DBNull.Value, data(3))

            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(5)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(6)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_EMPLOYEE_STATE_MASTER_INSERT", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Employee_State_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@Leaving_State_ID", SqlDbType.BigInt).Value = data(2)
            objCommand.Parameters.Add("@Joining_Date", SqlDbType.DateTime).Value = data(3)
            objCommand.Parameters.Add("@Leaving_Date", SqlDbType.DateTime).Value = IIf(data(4) = Nothing, DBNull.Value, data(4))

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(6)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(7)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_EMPLOYEE_STATE_MASTER_UPDATE", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectEmployeeRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Employee_ID,First_Name + ' ' + ISNULL(NULLIF (Middle_Name, '') + ' ', '') + '' + Last_Name 'Employee_Name' from Setup_Employee_Personal_Master order by 2")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectLeavingStateRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Leaving_State_ID,Leaving_State_Name from Setup_Leaving_State_Master order by 2")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            If _strFilter.Trim.Length > 0 Then
                _strFilter = " and SESM.Employee_ID = '" & _strFilter & "'"
            End If

            tempDataTable = objDataBase.GetTableByQuery("select Employee_State_ID,SESM.Employee_ID ,SEPM1.First_Name + ' ' + ISNULL(NULLIF (SEPM1.Middle_Name, '') + ' ', '') + '' + SEPM1.Last_Name 'Employee_Name',convert(varchar,Joining_Date,103) 'Joining_Date',convert(varchar,Leaving_Date,103) 'Leaving_Date',SESM.Leaving_State_ID,SLSM.Leaving_State_Name,(CASE WHEN SESM.IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_Employee_Personal_Master SEPM1,Setup_Employee_State_Master SESM LEFT OUTER JOIN Setup_Leaving_State_Master SLSM ON SESM.Leaving_State_ID=SLSM.Leaving_State_ID where SESM.Employee_ID=SEPM1.Employee_ID " & _strFilter & " order by 1")

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_EMPLOYEE_REPORT_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetEmployeeStateReportList(ByVal _EmpID As String, ByVal _EmpName As String, ByVal _UserID As String, ByVal _DepartmentID As String, ByVal _BranchID As String, ByVal _EmpStatus As String, ByVal _EmpLevel As String, ByVal _Supervisor As String, ByVal _IsActive As String, ByVal _fromDate As String, ByVal _toDate As String, ByVal _StayPeriod As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = IIf(_EmpID = "", DBNull.Value, _EmpID)
            objCommand.Parameters.Add("@Employee_Name", SqlDbType.VarChar).Value = IIf(_EmpName = "", DBNull.Value, _EmpName)
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = IIf(_UserID = "", DBNull.Value, _UserID)
            objCommand.Parameters.Add("@Department_ID", SqlDbType.BigInt).Value = IIf(_DepartmentID = "", DBNull.Value, _DepartmentID)
            objCommand.Parameters.Add("@Branch_ID", SqlDbType.BigInt).Value = IIf(_BranchID = "", DBNull.Value, _BranchID)
            objCommand.Parameters.Add("@Employment_Status_ID", SqlDbType.BigInt).Value = IIf(_EmpStatus = "", DBNull.Value, _EmpStatus)
            objCommand.Parameters.Add("@Employment_Level_ID", SqlDbType.VarChar).Value = IIf(_EmpLevel = "", DBNull.Value, _EmpLevel)
            objCommand.Parameters.Add("@Root_Employee_ID", SqlDbType.BigInt).Value = IIf(_Supervisor = "", DBNull.Value, _Supervisor)
            objCommand.Parameters.Add("@Is_Active", SqlDbType.Bit).Value = IIf(_IsActive = "0", DBNull.Value, _IsActive)
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _fromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate
            objCommand.Parameters.Add("@Stay_Period", SqlDbType.VarChar).Value = IIf(_StayPeriod = "", DBNull.Value, _StayPeriod)

            rst = objDataBase.FillDataSet("SP_EMPLOYEE_STATE_REPORT_GET_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function
#End Region
End Class

