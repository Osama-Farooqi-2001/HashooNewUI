Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL

Public Class RoleBusinessObject

#Region "Declarations"

    Private RoleDO As New RoleDataObject(Connections.MASTER_SETUP)

    Private _RoleID As Integer
    Private _RoleName As String
    Private _Description As String
    Private _ModuleID As Integer
    Private _IsActive As Byte
    Private _PreparedByID As String
    Private _PreparedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _Form_ID As Integer
    Private _Can_View As Boolean
    Private _Can_Edit As Boolean
    Private _Can_Delete As Boolean
    Private _Form_Name As String
    Private _Can_Prepare_By As Boolean
    Private _Can_Check_By As Boolean
    Private _Can_Change_Status_By As Boolean
    Private _Can_Approve1_By As Boolean
    Private _Can_Approve2_By As Boolean
    Private _Can_Approve3_By As Boolean
    Private _Can_Approve4_By As Boolean
    Private _Can_Approve5_By As Boolean
    Private _Can_Approve6_By As Boolean
    Private _Can_Approve7_By As Boolean
    Private _Can_Approve8_By As Boolean
    Private _Can_Approve9_By As Boolean
    Private _Can_Approve10_By As Boolean
    Private _Can_Approve11_By As Boolean
    Private _Can_Receive_By As Boolean



#End Region

#Region "Property"

    Public Property RoleID() As Integer
        Get
            Return _RoleID
        End Get
        Set(ByVal value As Integer)
            _RoleID = value
        End Set
    End Property

    Public Property RoleName() As String
        Get
            Return _RoleName
        End Get
        Set(ByVal value As String)
            _RoleName = value
        End Set
    End Property

    Public Property ModuleID() As Integer
        Get
            Return _ModuleID
        End Get
        Set(ByVal value As Integer)
            _ModuleID = value
        End Set
    End Property

    Public Property Description() As String
        Get
            Return _Description
        End Get
        Set(ByVal value As String)
            _Description = value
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

    Public Property PreparedByID() As String
        Get
            Return _PreparedByID
        End Get
        Set(ByVal value As String)
            _PreparedByID = value
        End Set
    End Property

    Public Property PreparedDate() As Date
        Get
            Return _PreparedDate
        End Get
        Set(ByVal value As Date)
            _PreparedDate = value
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

    Public Property ModifiedByID() As String
        Get
            Return _ModifiedByID
        End Get
        Set(ByVal value As String)
            _ModifiedByID = value
        End Set
    End Property


#End Region

#Region "Procedures"

    Public Function GetModuleData() As Result
        Return RoleDO.GetModuleData()
    End Function

    Public Function GetEmployeeData() As Result
        Return RoleDO.GetEmployeeData()
    End Function

    Public Function GetPropertyData(ByVal CompanyId As Integer) As Result
        Return RoleDO.GetPropertyData(CompanyId)
    End Function

    Public Function GetDepartmentData() As Result
        Return RoleDO.GetDepartmentData()
    End Function

    Public Function GetRoleData() As Result
        Return RoleDO.GetRoleData()
    End Function

    Public Function GetRoleData(ByVal ModuleID As Integer) As Result
        Return RoleDO.GetRoleData(ModuleID)
    End Function

    Public Function GetSearchData(ByVal UserId As String, ByVal DepartmentId As Integer, ByVal PropertyId As Integer, ByVal RoleId As Integer) As Result
        Return RoleDO.GetSearchData(UserId, DepartmentId, PropertyId, RoleId)
    End Function

    Public Function InsertRoleRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Role_Name", Me.RoleName))
        params.Add(New SqlParameter("@Description", Me.Description))
        params.Add(New SqlParameter("@Module_ID", Me.ModuleID))
        params.Add(New SqlParameter("@Created_By_ID", Me.PreparedByID))
        params.Add(New SqlParameter("@Created_Date", Me.PreparedDate))
        params.Add(New SqlParameter("@IsActive", Me.IsActive))

        Return RoleDO.InsertRoleRecord(params)

    End Function

    Public Function UpdateRoleRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Role_ID", Me.RoleID))
        params.Add(New SqlParameter("@Role_Name", Me.RoleName))
        params.Add(New SqlParameter("@Description", Me.Description))
        params.Add(New SqlParameter("@Module_ID", Me.ModuleID))
        params.Add(New SqlParameter("@Modified_By_ID", Me.ModifiedByID))
        params.Add(New SqlParameter("@Modified_Date", DateTime.Now))
        params.Add(New SqlParameter("@IsActive", Me.IsActive))

        Return RoleDO.UpdateRoleRecord(params)

    End Function

    Public Function GetEmployeeData(ByVal _RoleID As Integer, ByVal _UserType As String) As Result
        Return RoleDO.GetEmployeeData(_RoleID, _UserType)
    End Function

    Public Function GetSupplierData(ByVal _UserType As String, ByVal Company_ID As String) As Result
        Return RoleDO.GetSupplierData(_UserType, Company_ID)
    End Function

    Public Function GetEmployeeDataByUserType(ByVal _UserType As String) As Result
        Return RoleDO.GetEmployeeData(_RoleID, _UserType)
    End Function

    Public Function InsertEmployeeRolesbyEmployee(ByVal RoleID As Integer, ByVal UserIDs As String, ByVal _UserType As String, ByVal LoginUserName As String) As Result
        Dim con As SqlConnection = RoleDO.GetConnection()
        Try
            con.Open()
            Dim rst2 As Result = Nothing
            Dim params As New ArrayList
            params.Add(New SqlParameter("@UserIDs", UserIDs))
            params.Add(New SqlParameter("@RoleID", RoleID))
            params.Add(New SqlParameter("@Modified_by_ID", LoginUserName))

            rst2 = RoleDO.InsertEmployeeRolesbyRoleID(params)
            params.Clear()
            Return rst2

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            con.Close()

        End Try

    End Function



    Public Function InsertEmployeeRoles(ByVal RoleID As Integer, ByVal UserIDArray As ArrayList, ByVal _UserType As String) As Result
        Dim con As SqlConnection = RoleDO.GetConnection()
        Try
            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst2 As Result = Nothing

            Dim rst As Result = RoleDO.DeleteEmployeeRoles(RoleID, trans, _UserType)
            If Not rst.IsSuccessful Then
                trans.Rollback()
                Return rst
            End If

            Dim UserID As String
            Dim params As New ArrayList

            For Each UserID In UserIDArray
                params.Add(New SqlParameter("@RoleID", RoleID))
                params.Add(New SqlParameter("@UserID", UserID))

                rst2 = RoleDO.InsertEmployeeRoles(params, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    Return rst2
                End If

                params.Clear()
            Next
            If Not rst2 Is Nothing Then
                If rst2.IsSuccessful Then
                    trans.Commit()
                    Return rst
                Else
                    trans.Rollback()
                    Return rst
                End If
            Else
                If rst.IsSuccessful Then
                    trans.Commit()
                    Return rst
                End If
            End If
        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Public Function InsertFormsRoleRights(ByVal RoleID As Integer, ByVal dt As DataTable, ByVal UserID As String) As Result
        Dim con As SqlConnection = RoleDO.GetConnection()
        Dim rst2 As Result
        Dim params As New ArrayList
        Dim dr As DataRow
        Try
            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()

            For Each dr In dt.Rows
                If UserID = Nothing Or UserID = String.Empty Then
                    params.Add(New SqlParameter("@User_ID", ""))
                Else
                    params.Add(New SqlParameter("@User_ID", UserID))
                End If

                params.Add(New SqlParameter("@Role_Id", dr("Role_Id")))
                params.Add(New SqlParameter("@Form_ID", dr("Form_ID")))
                params.Add(New SqlParameter("@Can_View", dr("Can_View")))
                params.Add(New SqlParameter("@Can_Edit", dr("Can_Edit")))
                params.Add(New SqlParameter("@Can_Delete", dr("Can_Delete")))
                params.Add(New SqlParameter("@Can_Prepare_By", dr("Can_Prepare_By")))
                params.Add(New SqlParameter("@Can_Check_By", dr("Can_Check_By")))
                params.Add(New SqlParameter("@Can_Change_Status_By", dr("Can_Change_Status_By")))
                params.Add(New SqlParameter("@Can_Approve1_By", dr("Can_Approve1_By")))
                params.Add(New SqlParameter("@Can_Approve2_By", dr("Can_Approve2_By")))
                params.Add(New SqlParameter("@Can_Approve3_By", dr("Can_Approve3_By")))
                params.Add(New SqlParameter("@Can_Approve4_By", dr("Can_Approve4_By")))
                params.Add(New SqlParameter("@Can_Approve5_By", dr("Can_Approve5_By")))
                params.Add(New SqlParameter("@Can_Approve6_By", dr("Can_Approve6_By")))
                params.Add(New SqlParameter("@Can_Approve7_By", dr("Can_Approve7_By")))
                params.Add(New SqlParameter("@Can_Approve8_By", dr("Can_Approve8_By")))
                params.Add(New SqlParameter("@Can_Approve9_By", dr("Can_Approve9_By")))
                params.Add(New SqlParameter("@Can_Approve10_By", dr("Can_Approve10_By")))
                params.Add(New SqlParameter("@Can_Approve11_By", dr("Can_Approve11_By")))
                params.Add(New SqlParameter("@Can_Approve12_By", dr("Can_Approve12_By")))
                params.Add(New SqlParameter("@Can_Approve13_By", dr("Can_Approve13_By")))
                params.Add(New SqlParameter("@Can_Receive_By", dr("Can_Receive_By")))

                rst2 = RoleDO.InsertFormsRoleRights(params, trans)

                If Not rst2.IsSuccessful Then
                    trans.Rollback()
                    Return rst2
                End If

                params.Clear()
            Next

            If rst2.IsSuccessful Then
                trans.Commit()
                Return rst2
            Else
                trans.Rollback()
                Return rst2
            End If

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            con.Close()
        End Try

    End Function

    Public Function GetRoleRights(ByVal RoleID As Integer, ByVal ModuleID As Integer) As Result
        Dim con As SqlConnection = RoleDO.GetConnection()
        con.Open()

        Dim trans As SqlTransaction = con.BeginTransaction()
        Dim rst As Result = RoleDO.GetRoleRights(RoleID, ModuleID, trans)

        Return rst

    End Function



    Public Function DeleteUserID(ByVal DelUserID As String) As Result

        Return RoleDO.DeleteUserID(DelUserID)

    End Function



#End Region
End Class
