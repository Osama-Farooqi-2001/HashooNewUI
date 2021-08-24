
Imports System.Data.SqlClient
Imports Security.SecurityDAL
Imports Modules.Common


Public Class SupplierBusinessObject
#Region "Declaration"
    Private _SupplierID As Long
    Private _CityID As Long
    Private _SupplierName As String
    Private _ContactPerson1 As String
    Private _ContactPerson2 As String
    Private _Address1 As String
    Private _Address2 As String
    Private _Address3 As String
    Private _BusinessNature As String
    Private _Email As String
    Private _SalesTaxNo As String
    Private _NTRNo As String
    Private _CNICNo As String
    Private _TaxExempt As Byte
    Private _TaxExemptCertificateNo As String
    Private _TaxExemptExpiryDate As Date?
    Private _SupplierType As String
    Private _URL As String
    Private _PhoneNo As String
    Private _MobileNo As String
    Private _FaxNo As String
    Private _COAID As String
    Private _PostalCode As String
    Private _Designation As String
    Private _SupplierCode As String
    Private _UserID As String

    Private _Registration_Status_ID As Long
    Private _Vendor_Category_ID As Long
    Private _Vendor_Type_ID As Long

    'Same in All Setups
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte
    Private _SupplierLogo As String
    Private _Companies As String
    Private _ValidityDate As Date?
    Private _CreditTermID As Integer?
    Private _BusinessNatureID As Integer?
    '----------------Business Logic----------------
    Private supplierDO As New SupplierDataObject(Connections.MASTER_SETUP)

#End Region

#Region "Property"

    Public Property SupplierID() As Long
        Get
            Return _SupplierID
        End Get
        Set(ByVal value As Long)
            _SupplierID = value
        End Set
    End Property

    Public Property CityID() As Long
        Get
            Return _CityID
        End Get
        Set(ByVal value As Long)
            _CityID = value
        End Set
    End Property

    Public Property SupplierName() As String
        Get
            Return _SupplierName
        End Get
        Set(ByVal value As String)
            _SupplierName = value
        End Set
    End Property

    Public Property ContactPerson1() As String
        Get
            Return _ContactPerson1
        End Get
        Set(ByVal value As String)
            _ContactPerson1 = value
        End Set
    End Property

    Public Property ContactPerson2() As String
        Get
            Return _ContactPerson2
        End Get
        Set(ByVal value As String)
            _ContactPerson2 = value
        End Set
    End Property

    Public Property Address1() As String
        Get
            Return _Address1
        End Get
        Set(ByVal value As String)
            _Address1 = value
        End Set
    End Property

    Public Property Address2() As String
        Get
            Return _Address2
        End Get
        Set(ByVal value As String)
            _Address2 = value
        End Set
    End Property

    Public Property Address3() As String
        Get
            Return _Address3
        End Get
        Set(ByVal value As String)
            _Address3 = value
        End Set
    End Property

    Public Property BusinessNature() As String
        Get
            Return _BusinessNature
        End Get
        Set(ByVal value As String)
            _BusinessNature = value
        End Set
    End Property

    Public Property Email() As String
        Get
            Return _Email
        End Get
        Set(ByVal value As String)
            _Email = value
        End Set
    End Property

    Public Property SalesTaxNo() As String
        Get
            Return _SalesTaxNo
        End Get
        Set(ByVal value As String)
            _SalesTaxNo = value
        End Set
    End Property

    Public Property NTRNo() As String
        Get
            Return _NTRNo
        End Get
        Set(ByVal value As String)
            _NTRNo = value
        End Set
    End Property

    Public Property CNICNo() As String
        Get
            Return _CNICNo
        End Get
        Set(ByVal value As String)
            _CNICNo = value
        End Set
    End Property

    Public Property TaxExempt() As Byte
        Get
            Return _TaxExempt
        End Get
        Set(ByVal value As Byte)
            _TaxExempt = value
        End Set
    End Property

    Public Property TaxExemptCertificateNo() As String
        Get
            Return _TaxExemptCertificateNo
        End Get
        Set(ByVal value As String)
            _TaxExemptCertificateNo = value
        End Set
    End Property

    Public Property TaxExemptExpiryDate() As Date?
        Get
            Return _TaxExemptExpiryDate
        End Get
        Set(ByVal value As Date?)
            _TaxExemptExpiryDate = value
        End Set
    End Property

    Public Property SupplierType() As String
        Get
            Return _SupplierType
        End Get
        Set(ByVal value As String)
            _SupplierType = value
        End Set
    End Property

    Public Property URL() As String
        Get
            Return _URL
        End Get
        Set(ByVal value As String)
            _URL = value
        End Set
    End Property

    Public Property PhoneNo() As String
        Get
            Return _PhoneNo
        End Get
        Set(ByVal value As String)
            _PhoneNo = value
        End Set
    End Property

    Public Property MobileNo() As String
        Get
            Return _MobileNo
        End Get
        Set(ByVal value As String)
            _MobileNo = value
        End Set
    End Property

    Public Property FaxNo() As String
        Get
            Return _FaxNo
        End Get
        Set(ByVal value As String)
            _FaxNo = value
        End Set
    End Property

    Public Property COAID() As String
        Get
            Return _COAID
        End Get
        Set(ByVal value As String)
            _COAID = value
        End Set
    End Property


    Public Property PostalCode() As String
        Get
            Return _PostalCode
        End Get
        Set(ByVal value As String)
            _PostalCode = value
        End Set
    End Property

    Public Property Designation() As String
        Get
            Return _Designation
        End Get
        Set(ByVal value As String)
            _Designation = value
        End Set
    End Property

    Public Property SupplierCode() As String
        Get
            Return _SupplierCode
        End Get
        Set(ByVal value As String)
            _SupplierCode = value
        End Set
    End Property

    Public Property Registration_Status_ID() As Long
        Get
            Return _Registration_Status_ID
        End Get
        Set(ByVal value As Long)
            _Registration_Status_ID = value
        End Set
    End Property
    Public Property Vendor_Category_ID() As Long
        Get
            Return _Vendor_Category_ID
        End Get
        Set(ByVal value As Long)
            _Vendor_Category_ID = value
        End Set
    End Property
    Public Property Vendor_Type_ID() As Long
        Get
            Return _Vendor_Type_ID
        End Get
        Set(ByVal value As Long)
            _Vendor_Type_ID = value
        End Set
    End Property


    Public Property CreatedByID() As String
        Get
            Return _CreatedByID
        End Get
        Set(ByVal value As String)
            _CreatedByID = value
        End Set
    End Property

    Public Property CreatedDate() As Date
        Get
            Return _CreatedDate
        End Get
        Set(ByVal value As Date)
            _CreatedDate = value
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

    Public Property ModifiedDate() As Date
        Get
            Return _ModifiedDate
        End Get
        Set(ByVal value As Date)
            _ModifiedDate = value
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

    Public Property UserID() As String
        Get
            Return _UserID
        End Get
        Set(ByVal value As String)
            _UserID = value
        End Set
    End Property

    Public Property SupplierLogo() As String
        Get
            Return _SupplierLogo
        End Get
        Set(ByVal value As String)
            _SupplierLogo = value
        End Set
    End Property
    Public Property ValidityDate() As Date?
        Get
            Return _ValidityDate
        End Get
        Set(ByVal value As Date?)
            _ValidityDate = value
        End Set
    End Property

    Public Property CreditTermID() As Integer
        Get
            Return _CreditTermID
        End Get
        Set(ByVal value As Integer)
            _CreditTermID = value
        End Set
    End Property


    Public Property BusinessNatureID() As Integer
        Get
            Return _BusinessNatureID
        End Get
        Set(ByVal value As Integer)
            _BusinessNatureID = value
        End Set
    End Property


    Public Property Companies() As String
        Get
            Return _Companies
        End Get
        Set(ByVal value As String)
            _Companies = value
        End Set
    End Property

#End Region

#Region "Procedure"

    Public Function InsertRecord(ByVal dtDeliveryLocation As DataTable, ByVal dtDistributor As DataTable) As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            data.Add(SupplierName)
            data.Add(ContactPerson1)
            data.Add(ContactPerson2)
            data.Add(Designation)
            data.Add(CNICNo)
            data.Add(Address1)
            data.Add(Address2)
            data.Add(Address3)
            data.Add(CityID)
            data.Add(PhoneNo)
            data.Add(MobileNo)
            data.Add(FaxNo)
            data.Add(PostalCode)
            data.Add(Email)
            data.Add(URL)
            data.Add(BusinessNature)
            data.Add(SalesTaxNo)
            data.Add(NTRNo)
            data.Add(SupplierType)
            data.Add(TaxExempt)
            data.Add(TaxExemptCertificateNo)
            data.Add(TaxExemptExpiryDate)
            data.Add(COAID)
            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)
            data.Add(SupplierCode)
            data.Add(UserID)
            data.Add(Registration_Status_ID)
            data.Add(Vendor_Category_ID)
            data.Add(Vendor_Type_ID)
            data.Add(SupplierLogo)
            data.Add(Companies)
            data.Add(ValidityDate)
            data.Add(CreditTermID)
            data.Add(BusinessNatureID)
            If dtDeliveryLocation.Rows(0)(5).ToString() = "" Then
                dtDeliveryLocation.Rows.Clear()
                dtDeliveryLocation.AcceptChanges()
            End If
            _RetVal = supplierDO.InsertRecord(data, dtDeliveryLocation, dtDistributor)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRecord(ByVal dtDeliveryLocation As DataTable, ByVal dtDistributor As DataTable) As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            data.Add(SupplierID)
            data.Add(SupplierName)
            data.Add(ContactPerson1)
            data.Add(ContactPerson2)
            data.Add(Designation)
            data.Add(CNICNo)
            data.Add(Address1)
            data.Add(Address2)
            data.Add(Address3)
            data.Add(CityID)
            data.Add(PhoneNo)
            data.Add(MobileNo)
            data.Add(FaxNo)
            data.Add(PostalCode)
            data.Add(Email)
            data.Add(URL)
            data.Add(BusinessNature)
            data.Add(SalesTaxNo)
            data.Add(NTRNo)
            data.Add(SupplierType)
            data.Add(TaxExempt)
            data.Add(TaxExemptCertificateNo)
            data.Add(TaxExemptExpiryDate)
            data.Add(COAID)

            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)
            data.Add(SupplierCode)
            data.Add(UserID)
            data.Add(Registration_Status_ID)
            data.Add(Vendor_Category_ID)
            data.Add(Vendor_Type_ID)
            data.Add(SupplierLogo)
            data.Add(Companies)
            data.Add(ValidityDate)
            data.Add(CreditTermID)
            data.Add(BusinessNatureID)
            If dtDeliveryLocation.Rows(0)(5).ToString() = "" Then
                dtDeliveryLocation.Rows.Clear()
                dtDeliveryLocation.AcceptChanges()
            End If

            _RetVal = supplierDO.UpdateRecord(data, dtDeliveryLocation, dtDistributor)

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
            tempDataTable = supplierDO.SelectCityRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function CheckCatalogProvince(ByVal SupplierID As Integer, ByVal ProvinceID As Integer) As Result
        Return supplierDO.CheckCatalogProvince(SupplierID, ProvinceID)
    End Function

    Public Function SelectAllRecord(ByVal StartRowIndex As Integer, ByVal Form_ID As Integer, ByVal _strFilter As String, ByVal _SupplierGroupID As String) As Result
        Dim tempDataTable As New Result
        Try
            tempDataTable = supplierDO.SelectAllRecord(StartRowIndex, Form_ID, _strFilter, _SupplierGroupID)


            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function
    Public Function GetSupplierDetail(ByVal SupplierID As Long) As Result
        Return supplierDO.GetSupplierDetail(SupplierID)
    End Function

    Public Function GetDistributorDetail(ByVal Supplier_ID As Long) As Result
        Return supplierDO.GetDistributorDetail(Supplier_ID)
    End Function

    Public Function GET_SELECTED_DISTRIBUTOR_LIST(ByVal DistributorsIDs As String, ByVal Supplier_ID As String) As Result
        Return supplierDO.GET_SELECTED_DISTRIBUTOR_LIST(DistributorsIDs, Supplier_ID)
    End Function

    Public Function getSupplier(ByVal StartRowIndex As Integer, ByVal Form_ID As Integer, ByVal _SupplierName As String, ByVal _SupplierGroupID As String) As Result
        Dim tempDataTable As New Result
        Try

            tempDataTable = supplierDO.SelectAllRecord(StartRowIndex, Form_ID, _SupplierName, _SupplierGroupID)

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function
    Public Function getSupplier(ByVal _SupplierName As String) As Result
        Dim tempDataTable As New Result
        Try
            tempDataTable = supplierDO.getSupplier(_SupplierName)


            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function
    Public Function GetBranchID(ByVal _BranchName As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = supplierDO.GetBranchID(_BranchName)

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetDeptID(ByVal _DeptName As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = supplierDO.GetDeptID(_DeptName)

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetDeptDetailID(ByVal _DeptID As Long, ByVal _BranchID As Long) As Result
        Dim tempDataTable As New DataTable
        Dim ds As New DataSet
        Dim rst As New Result

        Try
            'tempDataTable = supplierDO.GetDeptDetailID(_DeptID, _BranchID)

            'ds = tempDataTable.DataSet
            'rst.ResultSet = ds
            'Return rst

            Return supplierDO.GetDeptDetailID(_DeptID, _BranchID)


        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetStartupData() As Result
        Return supplierDO.GetStartupData()
    End Function

    Public Function SelectCompanyRecord(Mode As Integer, Users As String) As Result
        Try
            Return supplierDO.SelectCompanyRecord(Mode, Users)
        Catch ex As Exception

        End Try

    End Function
    Public Function SelectCreditTermRecord() As Result
        Try
            Return supplierDO.SelectCreditTermRecord()
        Catch ex As Exception

        End Try

    End Function

    Public Function GetSelectBusinessnatureSetup() As Result
        Try
            Return supplierDO.GetSelectBusinessnatureSetup()
        Catch ex As Exception

        End Try

    End Function
#End Region
End Class
