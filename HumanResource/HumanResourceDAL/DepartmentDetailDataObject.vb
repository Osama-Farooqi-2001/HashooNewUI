Imports System.Data.SqlClient
Imports Modules.Common

Public Class DepartmentDetailDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function InsertRecord(ByVal data As ArrayList) As String

        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Branch_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Department_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@Contact_Person_ID1", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Contact_Person_ID2", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Extension_No", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = data(6)
            objCommand.Parameters.Add("@Fax_No", SqlDbType.VarChar).Value = data(7)
            objCommand.Parameters.Add("@Email", SqlDbType.VarChar).Value = data(8)
            objCommand.Parameters.Add("@URL", SqlDbType.VarChar).Value = data(9)

            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(10)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(11)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(12)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_Department_Detail_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Department_Detail_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Branch_ID", SqlDbType.BigInt).Value = data(1)
            objCommand.Parameters.Add("@Department_ID", SqlDbType.BigInt).Value = data(2)
            objCommand.Parameters.Add("@Contact_Person_ID1", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Contact_Person_ID2", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Extension_No", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = data(6)
            objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = data(7)
            objCommand.Parameters.Add("@Fax_No", SqlDbType.VarChar).Value = data(8)
            objCommand.Parameters.Add("@Email", SqlDbType.VarChar).Value = data(9)
            objCommand.Parameters.Add("@URL", SqlDbType.VarChar).Value = data(10)

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(11)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(12)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(13)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_Department_Detail_Update", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectDepartmentRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("Select Department_ID,Name 'Department_Name' from Setup_Department_Master where IsActive=1 order by Name")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectBranchRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = ObjDataBase.GetTableByQuery("Select Branch_ID,Branch_Name from Setup_Branch_Master where IsActive=1 order by Branch_Name")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectContactPersonRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select User_ID,(First_Name + ' ' + ISNULL(NULLIF (Middle_Name, '') + ' ', '') + '' + Last_Name) 'User_Name' from setup_employee_personal_master order by User_Name")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.GetTableByQuery("SELECT SDDM.Department_Detail_ID, SDDM.Department_ID, SDM.Name 'Department_Name', SDDM.Branch_ID, SBM.Branch_Name, SDDM.Contact_Person_ID1, UI1.First_Name + ' ' + ISNULL(NULLIF(UI1.Middle_Name, '') + ' ', '') + '' + UI1.Last_Name CPName1, SDDM.Contact_Person_ID2, UI2.First_Name + ' ' + ISNULL(NULLIF(UI2.Middle_Name, '') + ' ', '') + '' + UI2.Last_Name CPName2, SDDM.Extension_No, SDDM.Phone_No, SDDM.Mobile_No, SDDM.Fax_No, SDDM.Email, SDDM.URL,(CASE WHEN SDDM.IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive'  FROM Setup_Department_Detail SDDM, SETUP_BRANCH_MASTER SBM, setup_Department_master  SDM, setup_employee_personal_master UI1, setup_employee_personal_master UI2 WHERE SDDM.Department_ID = SDM.Department_ID AND SDDM.Branch_ID = SBM.Branch_ID AND SDDM.Contact_Person_ID1 = UI1.User_ID AND SDDM.Contact_Person_ID2 = UI2.User_ID ORDER BY Name")
            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function
#End Region
End Class
