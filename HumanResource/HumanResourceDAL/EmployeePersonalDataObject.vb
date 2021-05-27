Imports Modules.Common
Imports System.Data.SqlClient

Public Class EmployeePersonalDataObject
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
            objCommand.Parameters.Add("@City_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@First_Name", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Middle_Name", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Last_Name", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Father_Name", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Date_of_Birth", SqlDbType.DateTime).Value = data(6)
            objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = data(7)
            objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = data(8)
            objCommand.Parameters.Add("@ID_Mark", SqlDbType.VarChar).Value = data(9)
            objCommand.Parameters.Add("@CNIC_No", SqlDbType.VarChar).Value = data(10)
            objCommand.Parameters.Add("@Passport_No", SqlDbType.VarChar).Value = data(11)
            objCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = data(12)
            objCommand.Parameters.Add("@Religion", SqlDbType.VarChar).Value = data(13)
            objCommand.Parameters.Add("@Disability", SqlDbType.VarChar).Value = data(14)
            objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = data(15)
            objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = data(16)
            objCommand.Parameters.Add("@Email", SqlDbType.VarChar).Value = data(17)
            objCommand.Parameters.Add("@Postal_Code", SqlDbType.VarChar).Value = data(18)
            objCommand.Parameters.Add("@Qualification", SqlDbType.VarChar).Value = data(19)
            objCommand.Parameters.Add("@NTN_No", SqlDbType.VarChar).Value = data(20)
            objCommand.Parameters.Add("@EOBI_No", SqlDbType.VarChar).Value = data(21)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(22)

            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(23)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(24)
            objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = data(25)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_EMPLOYEE_PERSONAL_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@City_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@First_Name", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Middle_Name", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Last_Name", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Father_Name", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Date_of_Birth", SqlDbType.DateTime).Value = data(6)
            objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = data(7)
            objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = data(8)
            objCommand.Parameters.Add("@ID_Mark", SqlDbType.VarChar).Value = data(9)
            objCommand.Parameters.Add("@CNIC_No", SqlDbType.VarChar).Value = data(10)
            objCommand.Parameters.Add("@Passport_No", SqlDbType.VarChar).Value = data(11)
            objCommand.Parameters.Add("@Gender", SqlDbType.VarChar).Value = data(12)
            objCommand.Parameters.Add("@Religion", SqlDbType.VarChar).Value = data(13)
            objCommand.Parameters.Add("@Disability", SqlDbType.VarChar).Value = data(14)
            objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = data(15)
            objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = data(16)
            objCommand.Parameters.Add("@Email", SqlDbType.VarChar).Value = data(17)
            objCommand.Parameters.Add("@Postal_Code", SqlDbType.VarChar).Value = data(18)
            objCommand.Parameters.Add("@Qualification", SqlDbType.VarChar).Value = data(19)
            objCommand.Parameters.Add("@NTN_No", SqlDbType.VarChar).Value = data(20)
            objCommand.Parameters.Add("@EOBI_No", SqlDbType.VarChar).Value = data(21)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(22)

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(23)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(24)
            objCommand.Parameters.Add("@IsActive", SqlDbType.Bit).Value = data(25)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_EMPLOYEE_PERSONAL_MASTER_UPDATE", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectCityRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select City_ID,City_Name from Setup_City_Master order by City_Name")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            If _strFilter.Trim.Length > 0 Then
                _strFilter = " where First_Name + ' ' + ISNULL(NULLIF (Middle_Name, '') + ' ', '') + '' + Last_Name Like '" & _strFilter & "%'"
            End If

            tempDataTable = objDataBase.GetTableByQuery("select Employee_ID ,First_Name,Middle_Name,Last_Name,Father_Name,convert(varchar,Date_of_Birth,103) 'Date_of_Birth',Address1,Address2,(Case When SEPM.City_ID Is Null Then 1 Else SEPM.City_ID End) 'City_ID',SCM.City_Name,Phone_No,Mobile_No,Postal_Code,Email,Qualification,CNIC_No,Passport_No,NTN_No,EOBI_No,ID_Mark,Religion,Gender,Disability,COA_ID,(CASE WHEN SEPM.IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_Employee_Personal_Master SEPM LEFT OUTER JOIN Setup_City_Master SCM ON SEPM.City_ID=SCM.City_ID " & _strFilter & " order by 1")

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

    Public Function GetEmployeeReportList(ByVal _EmpID As String, ByVal _EmpName As String, ByVal _UserID As String, ByVal _DepartmentID As String, ByVal _BranchID As String, ByVal _EmpStatus As String, ByVal _EmpLevel As String, ByVal _Supervisor As String, ByVal _IsActive As String, ByVal _SalExpression As String, ByVal _Salary As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = IIf(_EmpID = "", DBNull.Value, _EmpID)
            objCommand.Parameters.Add("@Employee_Name", SqlDbType.VarChar).Value = IIf(_EmpName = "", DBNull.Value, _EmpName)
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = IIf(_UserID = "", DBNull.Value, _UserID)
            objCommand.Parameters.Add("@Department_ID", SqlDbType.BigInt).Value = IIf(_DepartmentID = "", DBNull.Value, _DepartmentID)
            objCommand.Parameters.Add("@Branch_ID", SqlDbType.BigInt).Value = IIf(_BranchID = "", DBNull.Value, _BranchID)
            objCommand.Parameters.Add("@Employment_Status_ID", SqlDbType.BigInt).Value = IIf(_EmpStatus = "", DBNull.Value, _EmpStatus)
            objCommand.Parameters.Add("@Group_Level", SqlDbType.VarChar).Value = IIf(_EmpLevel = "", DBNull.Value, _EmpLevel)
            objCommand.Parameters.Add("@Root_Employee_ID", SqlDbType.BigInt).Value = IIf(_Supervisor = "", DBNull.Value, _Supervisor)
            objCommand.Parameters.Add("@Is_Active", SqlDbType.Bit).Value = IIf(_IsActive = "0", DBNull.Value, _IsActive)
            objCommand.Parameters.Add("@Gross_Salary_Amount", SqlDbType.Money).Value = IIf(_Salary = "", DBNull.Value, _Salary)
            objCommand.Parameters.Add("@Salary_Expression", SqlDbType.VarChar).Value = IIf(_SalExpression = "0", DBNull.Value, _SalExpression)

            rst = objDataBase.FillDataSet("SP_EMPLOYEE_REPORT_GET_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function GetCOA() As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("[GET_COA_By_Level]", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

#End Region
End Class

