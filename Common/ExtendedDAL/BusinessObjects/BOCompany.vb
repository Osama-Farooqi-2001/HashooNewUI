Imports System
Imports System.Data
Imports Modules.Common.dsMembershipProfiles
Imports Modules.Common.dsMembershipProfilesTableAdapters

Public Class BOCompany
    Private _CompanyViewAdapter As TA_VIEW_MEMBERSHIP_COMPANY = Nothing
    Protected ReadOnly Property CompanyViewAdapter() As TA_VIEW_MEMBERSHIP_COMPANY
        Get
            If _CompanyViewAdapter Is Nothing Then
                _CompanyViewAdapter = New TA_VIEW_MEMBERSHIP_COMPANY()
                ' EXPLICIT CONNECTION STRING INITIALIZATION
                '_CompanyViewAdapter.Connection.ConnectionString = ProfileInfo.GetProfile.ConnectionString
            End If
            Return _CompanyViewAdapter
        End Get
    End Property
    <System.ComponentModel.DataObjectMethodAttribute(System.ComponentModel.DataObjectMethodType.Select, True)> _
    Function GetCompanies() As VIEW_MEMBERSHIP_COMPANYDataTable
        Return CompanyViewAdapter.GetAllCompanies()
    End Function

    Public Function GetCompanyByID(ByVal CompanyID As Integer) As VIEW_MEMBERSHIP_COMPANYRow
        Return CompanyViewAdapter.getCompanyByID(CompanyID).Rows(0)
    End Function

    Public Function GetCompanyByUser(ByVal UserName As String) As VIEW_MEMBERSHIP_COMPANYRow
        Return CompanyViewAdapter.GetCompanyPinCode(UserName).Rows(0)
    End Function

End Class
