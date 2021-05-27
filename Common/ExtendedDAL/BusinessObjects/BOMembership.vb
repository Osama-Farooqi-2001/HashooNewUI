Imports System
Imports System.Data
Imports Modules.Common.dsMembershipProfiles
Imports Modules.Common.dsMembershipProfilesTableAdapters
Imports System.Web
Imports System.Security.Cryptography
Imports System.Text

Public Class BOMembership
    Private _EmployeeAdapter As TA_SETUP_EMPLOYEE_PERSONAL_MASTER = Nothing
    Protected ReadOnly Property EmployeeAdapter(ByVal CompanyID As Integer) As TA_SETUP_EMPLOYEE_PERSONAL_MASTER
        Get
            If _EmployeeAdapter Is Nothing Then
                _EmployeeAdapter = New TA_SETUP_EMPLOYEE_PERSONAL_MASTER
                Dim objCompany As New BOCompany
                Dim dr As VIEW_MEMBERSHIP_COMPANYRow
                dr = objCompany.GetCompanyByID(CompanyID)
                _EmployeeAdapter.Connection.ConnectionString = dr.ConnectionString
            End If
            Return _EmployeeAdapter
        End Get
    End Property
    Protected ReadOnly Property EmployeeAdapter() As TA_SETUP_EMPLOYEE_PERSONAL_MASTER
        Get
            If _EmployeeAdapter Is Nothing Then
                _EmployeeAdapter = New TA_SETUP_EMPLOYEE_PERSONAL_MASTER
            End If
            Return _EmployeeAdapter
        End Get
    End Property
#Region "ODSPAGING METHODS OF Employee Personal Master"
    <System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, True)> _
    Function GetEmployeeAccounts(ByVal startRowIndex As Integer, ByVal maximumRows As Integer, ByVal CompanyID As Integer, ByVal FullName As String, ByVal User_ID As String, ByVal Employee_ID As String, ByVal AccountStatus As Short, ByVal IsActive As Object, ByRef Total As Integer) As SETUP_EMPLOYEE_PERSONAL_MASTERDataTable
        ''Zubaid User managment 
        Dim totrow As Integer
        Dim dt As SETUP_EMPLOYEE_PERSONAL_MASTERDataTable
        dt = EmployeeAdapter(CompanyID).GetEmployeePersonalMasterUserAccount(FullName, User_ID, IIf(String.IsNullOrEmpty(Employee_ID), Nothing, CInt(Employee_ID)), AccountStatus, IsActive, CInt(startRowIndex / maximumRows) + 1, maximumRows, totrow)


        'ListView1.Sort(sortExpression, SortDirection.Descending)


        'Dim dt1 As New DataTable
        'Dim dv As New DataView

        'ConvertDataTableToStronglyTypedDataTable(dt, dt1)

        'dv = dt1.DefaultView
        'dv.Sort = "User_ID DESC"
        'dt1 = dv.ToTable()



        'dt.DefaultView.Sort = "Employee_ID DESC"
        'DataTable(sort = dt.tota)

        Total = totrow
        HttpContext.Current.Items("EArowCount") = totrow


        Return dt
    End Function
    Public Shared Sub ConvertDataTableToStronglyTypedDataTable(dtSource As DataTable, dtTarget As DataTable)
        For Each row As DataRow In dtSource.Rows
            dtTarget.ImportRow(row)
        Next
    End Sub

    Function GetEmployeeAccountsCount(ByVal startRowIndex As Integer, ByVal maximumRows As Integer, ByVal CompanyID As Integer, ByVal FullName As String, ByVal User_ID As String, ByVal Employee_ID As Integer, ByVal AccountStatus As Short, ByVal IsActive As Boolean, ByRef Total As Integer) As Integer
        Total = CType(HttpContext.Current.Items("EArowCount"), Integer)
        Return Total
    End Function

    Function UpdateMembership(ByVal CompanyID As Integer, ByVal Employee_ID As Integer, ByVal User_ID As String, ByVal Password As Object, ByVal Email As String, ByVal IsActive As Boolean, ByVal IsExternalLoginAllowed As Boolean) As Boolean
        Dim hashedBytes As Byte()
        If Not Password Is Nothing Then
            Dim md5Hasher As New MD5CryptoServiceProvider()
            Dim encoder As New UTF8Encoding()
            hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(Password))
        Else
            hashedBytes = Nothing
        End If
        EmployeeAdapter(CompanyID).UpdateEmployeeMembership(User_ID, hashedBytes, HttpContext.Current.User.Identity.Name, Email, IsActive, IsExternalLoginAllowed, Employee_ID)
    End Function

    Function ChangeEmployeePassword(ByVal User_ID As String, ByVal Password As Object, ByVal OldPassword As String) As Boolean
        Dim hashedBytes As Byte()
        Dim md5Hasher As New MD5CryptoServiceProvider()
        Dim encoder As New UTF8Encoding()
        hashedBytes = md5Hasher.ComputeHash(encoder.GetBytes(Password))
        EmployeeAdapter.ChangeEmployeePassword(OldPassword, hashedBytes, HttpContext.Current.User.Identity.Name, User_ID)

    End Function
#End Region


End Class
