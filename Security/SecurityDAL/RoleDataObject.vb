Imports System.Data.SqlClient
Imports Modules.Common

Public Class RoleDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedures"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

    Public Function GetSupplierData(ByVal _UserType As String, ByVal Company_ID As String) As Result

        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@UserType", SqlDbType.VarChar).Value = _UserType
            objCommand.Parameters.Add("@Company_ID", SqlDbType.Int).Value = Convert.ToInt32(Company_ID)
            rst = objDataBase.FillDataSet("SP_SETUP_SUPPLIER_MASTER_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetEmployeeData() As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_SETUP_GET_EMPLOYEEDATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetModuleData() As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_MASTERSETUP_SETUP_MODULE_MASTER_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetPropertyData(ByVal CompanyId As Integer) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@CompanyId", SqlDbType.Int).Value = CompanyId
            rst = objDataBase.FillDataSet("SP_GET_PROPERTY_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetDepartmentData() As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_GET_DEPARTMENTS", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetRoleData() As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_SETUP_ROLE_MASTER_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetSearchData(ByVal UserId As String, ByVal DepartmentId As Integer, ByVal PropertyId As Integer, ByVal RoleId As Integer) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = UserId
            objCommand.Parameters.Add("@DepartmentId", SqlDbType.Int).Value = DepartmentId
            objCommand.Parameters.Add("@PropertyId", SqlDbType.Int).Value = PropertyId
            objCommand.Parameters.Add("@RoleId", SqlDbType.Int).Value = RoleId
            rst = objDataBase.FillDataSet("SP_GET_ROLEASSESSMENT_SEARCH_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function GetRoleData(ByVal ModuleID As Integer) As Result
        Dim rst As Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Module_ID")
            paramValues.Add(ModuleID)
            'param.Add("@Type_Selected")
            'paramValues.Add(SelectedValuetype)

            rst = objDataBase.FillDataSet("SP_SETUP_ROLE_MASTER_GET_DATA", param, paramValues)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function InsertRoleRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_SETUP_ROLE_MASTER_INSERT", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRoleRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_SETUP_ROLE_MASTER_UPDATE", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetEmployeeDataByUserType(ByVal _UserType As String) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand

        Try            
            objCommand.Parameters.Add("@UserType", SqlDbType.VarChar).Value = _UserType
            rst = objDataBase.FillDataSet("SP_SETUP_EMPLOYEE_MASTER_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetEmployeeData(ByVal _RoleID As Integer, ByVal _UserType As String) As Result
        Dim rst As Result
        Dim objCommand As New SqlCommand

        Try
            objCommand.Parameters.Add("@Role_ID", SqlDbType.BigInt).Value = _RoleID
            objCommand.Parameters.Add("@UserType", SqlDbType.VarChar).Value = _UserType
            rst = objDataBase.FillDataSet("SP_SETUP_EMPLOYEE_MASTER_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertEmployeeRolesbyRoleID(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As Object
        Try
            
            For Each param In params
                objCommand.Parameters.Add(param)
            Next


            rst = objDataBase.ExecuteScalar("SP_EMPLOYEE_ROLES_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertEmployeeRoles(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As Object
        Try
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_EMPLOYEE_ROLES_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function DeleteEmployeeRoles(ByVal roleID As Integer, ByVal trans As SqlTransaction, ByVal _UserType As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Role_ID", SqlDbType.BigInt).Value = roleID
            objCommand.Parameters.Add("@UserType", SqlDbType.VarChar).Value = _UserType
            rst = objDataBase.ExecuteNonQuery("SP_EMPLOYEE_ROLES_DELETE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetRoleRights(ByVal roleID As Integer, ByVal ModuleID As Integer, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Transaction = trans
            objCommand.Parameters.Add("@Role_ID", SqlDbType.BigInt).Value = roleID
            objCommand.Parameters.Add("@Module_ID", SqlDbType.BigInt).Value = ModuleID

            rst = objDataBase.FillDataSet("SP_SETUP_FORMS_MASTER_GET_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function InsertFormsRoleRights(ByVal params As ArrayList, ByVal trans As SqlTransaction) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As Object
        Try

            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            objCommand.Transaction = trans
            rst = objDataBase.ExecuteScalar("SP_FORMS_ROLE_RIGHTS_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetConnection() As SqlConnection
        Return objDataBase.Connection
    End Function



    Public Function DeleteUserID(ByVal UserID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@UserName", SqlDbType.VarChar).Value = UserID
            rst = objDataBase.ExecuteNonQuery("DeleteEmployee", objCommand, False)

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
