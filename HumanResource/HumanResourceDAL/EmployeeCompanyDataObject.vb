Imports Modules.Common
Imports System.Data.SqlClient

Public Class EmployeeCompanyDataObject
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
            objCommand.Parameters.Add("@Root_Employee_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@Designation", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Department_Detail_ID", SqlDbType.BigInt).Value = data(3)
            objCommand.Parameters.Add("@Group_Level", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Employment_Status_ID", SqlDbType.BigInt).Value = data(5)
            objCommand.Parameters.Add("@Effective_Date", SqlDbType.DateTime).Value = data(6)
            objCommand.Parameters.Add("@Shift", SqlDbType.VarChar).Value = data(7)
            objCommand.Parameters.Add("@Gross_Salary_Amount", SqlDbType.Money).Value = data(8)
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(9)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(10)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(11)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_EMPLOYEE_COMPANY_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Employee_Company_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@Root_Employee_ID", SqlDbType.BigInt).Value = data(2)
            objCommand.Parameters.Add("@Designation", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Department_Detail_ID", SqlDbType.BigInt).Value = data(4)
            objCommand.Parameters.Add("@Group_Level", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Employment_Status_ID", SqlDbType.BigInt).Value = data(6)
            objCommand.Parameters.Add("@Effective_Date", SqlDbType.DateTime).Value = data(7)
            objCommand.Parameters.Add("@Shift", SqlDbType.VarChar).Value = data(8)
            objCommand.Parameters.Add("@Gross_Salary_Amount", SqlDbType.Money).Value = data(9)
            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(10)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(11)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(12)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_EMPLOYEE_COMPANY_MASTER_UPDATE", objCommand)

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
            tempDataTable = objDataBase.GetTableByQuery("select Employee_ID,First_Name + ' ' + ISNULL(NULLIF (Middle_Name, '') + ' ', '') + '' + Last_Name 'Employee_Name' from Setup_Employee_Personal_Master where isactive=1 order by 2")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectDepartmentRecord() As DataTable
        Try
            Dim tempDataTable As DataTable
            tempDataTable = objDataBase.GetTableByQuery("select SDD.Department_Detail_ID,(SDM.Name+'--'+SBUM.Business_Unit_Name+'--'+SBM.Branch_Name) 'Department_Name' from Setup_Department_Detail SDD,Setup_Department_Master SDM, Setup_Business_Unit_Master SBUM, Setup_Branch_Master SBM where SDD.Department_ID=SDM.Department_ID and SDD.Branch_ID=SBM.Branch_ID And SDM.Business_Unit_ID=SBUM.Business_Unit_ID And SDD.IsActive=1 order by 1")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectEmploymentLevelRecord() As DataTable
        Try
            Dim tempDataTable As DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Group_Level from Setup_Employment_Level_Master where IsActive=1 order by 1")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectEmploymentStatusRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Employment_Status_ID,Employment_Status_Name from Setup_Employment_Status_Master where IsActive=1 order by 2")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            If _strFilter.Trim.Length > 0 Then
                _strFilter = " and SECM.Employee_ID = '" & _strFilter & "'"
            End If

            tempDataTable = objDataBase.GetTableByQuery("select Employee_Company_ID,SECM.Employee_ID ,SEPM1.First_Name + ' ' + ISNULL(NULLIF (SEPM1.Middle_Name, '') + ' ', '') + '' + SEPM1.Last_Name 'Employee_Name',Designation,SECM.Root_Employee_ID ,SEPM2.First_Name + ' ' + ISNULL(NULLIF (SEPM2.Middle_Name, '') + ' ', '') + '' + SEPM2.Last_Name 'Root_Employee_Name',SECM.Department_Detail_ID,(SDM.Name+'--'+SBUM.Business_Unit_Name+'--'+SBM.Branch_Name) 'Department_Name',Group_Level,Shift,SECM.Employment_Status_ID,SESM.Employment_Status_Name,SECM.Gross_Salary_Amount,convert(varchar,Effective_Date,103) 'Effective_Date',(CASE WHEN SECM.IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_Department_Master SDM,Setup_Department_Detail SDD,Setup_Employment_Status_Master SESM, Setup_Business_Unit_Master SBUM, Setup_Branch_Master SBM,Setup_Employee_Personal_Master SEPM1,Setup_Employee_Company_Master SECM LEFT OUTER JOIN Setup_Employee_Personal_Master SEPM2 ON SECM.Root_Employee_ID=SEPM2.Employee_ID where SECM.Employee_ID=SEPM1.Employee_ID and SECM.Department_Detail_ID=SDD.Department_Detail_ID and SDD.Department_ID=SDM.Department_ID and SECM.Employment_Status_ID=SESM.Employment_Status_ID And SDM.Business_Unit_ID=SBUM.Business_Unit_ID And SDD.Branch_ID=SBM.Branch_ID " & _strFilter & " order by Effective_Date")

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region

End Class

