
Imports System.Data.SqlClient
Imports Security.SecurityDAL
Imports Modules.Common


Public Class SupplierBusinessObject
#Region "Declaration"
    Private _SupplierRequestMasterID As Long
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
    Private _Branch_ID As Integer

    Private _PreparedByID As String
    Private _PreparedDate As Date
    Private _PreparedComment As String

    Private _StatusChangedByID As String
    Private _StatusChangedDate As Date

    Private _Approved1ByID As String
    Private _Approved1Date As Date
    Private _IsApproved1Approved As Boolean

    Private _IsDraftMode As Boolean
    Private _IsSaveMode As Boolean

    Private _Approved2ByID As String
    Private _Approved2Date As Date
    Private _IsApproved2Approved As Boolean

    Private _Approved3ByID As String
    Private _Approved3Date As Date
    Private _IsApproved3Approved As Boolean

    Private _Approved4ByID As String
    Private _Approved4Date As Date
    Private _IsApproved4Approved As Boolean

    Private _Approved5ByID As String
    Private _Approved5Date As Date
    Private _IsApproved5Approved As Boolean

    Private _Approved6ByID As String
    Private _Approved6Date As Date
    Private _IsApproved6Approved As Boolean

    Private _ApprovalSequence As Integer
    Private _TransactionDate As Date
    Private _TransactionID As String
    Private _Bank_ID As Integer
    Private _Branch_Name As String
    Private _Is_Last_Approval As Boolean
    Private _Last_Approved_Date As Date
    Private _Branch_Code As String
    Private _Account_Number As String
    Private _Branch_Address As String
    Private _Branch_Contact_No As String
    Private _IBAN As String
    Private _Jaggaer_Code As String
    Private _CountryCode As String
    Private _CountryId As Integer
    Private _SecondaryEmail As String
    Private _StateId As Integer
    Private _BranchCityId As Integer
    Private _RequestForProperty As String
    Private _SentTo As String

    'Same in All Setups
    Private _CreatedByID As String
    Private _ModifiedByID As String
    Private _IsActive As Byte
    Private _SupplierLogo As String
    Private _Companies As String
    Private _ValidityDate As Date?
    Private _CreditTermID As Integer?
    Private _BusinessNatureID As Integer?

    Private _SupplierOverGroupID As Integer?

    Private _NTN_Status As Integer?
    Private _STN_Status As Integer?

    Private _Property_ID As Integer?
    Private _Company_ID As Integer?

    Dim objSqlConnection As New SqlConnection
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
    Public Property SupplierRequestMasterID() As Long
        Get
            Return _SupplierRequestMasterID
        End Get
        Set(ByVal value As Long)
            _SupplierRequestMasterID = value
        End Set
    End Property
    Public Property TransactionID() As String
        Get
            Return _TransactionID
        End Get
        Set(ByVal value As String)
            _TransactionID = value
        End Set
    End Property

    Public Property SentToID() As String
        Get
            Return _SentTo
        End Get
        Set(ByVal value As String)
            _SentTo = value
        End Set
    End Property

    Public Property StateId() As Integer
        Get
            Return _StateId
        End Get
        Set(ByVal value As Integer)
            _StateId = value
        End Set
    End Property

    Public Property SecondaryEmail() As String
        Get
            Return _SecondaryEmail
        End Get
        Set(ByVal value As String)
            _SecondaryEmail = value
        End Set
    End Property

    Public Property CountryId() As Integer
        Get
            Return _CountryId
        End Get
        Set(ByVal value As Integer)
            _CountryId = value
        End Set
    End Property

    Public Property CountryCode() As String
        Get
            Return _CountryCode
        End Get
        Set(ByVal value As String)
            _CountryCode = value
        End Set
    End Property


    Public Property BranchId() As Integer
        Get
            Return _Branch_ID
        End Get
        Set(ByVal value As Integer)
            _Branch_ID = value
        End Set
    End Property

    Public Property BranchName() As String
        Get
            Return _Branch_Name
        End Get
        Set(ByVal value As String)
            _Branch_Name = value
        End Set
    End Property

    Public Property Is_Last_Approval() As Boolean
        Get
            Return _Is_Last_Approval
        End Get
        Set(ByVal value As Boolean)
            _Is_Last_Approval = value
        End Set
    End Property

    Public Property Branch_Code() As String
        Get
            Return _Branch_Code
        End Get
        Set(ByVal value As String)
            _Branch_Code = value
        End Set
    End Property

    Public Property BranchCityId() As Integer
        Get
            Return _BranchCityId
        End Get
        Set(ByVal value As Integer)
            _BranchCityId = value
        End Set
    End Property


    Public Property RequestForProperty() As String
        Get
            Return _RequestForProperty
        End Get
        Set(ByVal value As String)
            _RequestForProperty = value
        End Set
    End Property

    Public Property Account_Number() As String
        Get
            Return _Account_Number
        End Get
        Set(ByVal value As String)
            _Account_Number = value
        End Set
    End Property

    Public Property Branch_Address() As String
        Get
            Return _Branch_Address
        End Get
        Set(ByVal value As String)
            _Branch_Address = value
        End Set
    End Property

    Public Property Branch_Contact_No() As String
        Get
            Return _Branch_Contact_No
        End Get
        Set(ByVal value As String)
            _Branch_Contact_No = value
        End Set
    End Property

    Public Property IBAN() As String
        Get
            Return _IBAN
        End Get
        Set(ByVal value As String)
            _IBAN = value
        End Set
    End Property


    Public Property Last_Approved_Date() As Date
        Get
            Return _Last_Approved_Date
        End Get
        Set(ByVal value As Date)
            _Last_Approved_Date = value
        End Set
    End Property

    Public Property BankId() As Integer
        Get
            Return _Bank_ID
        End Get
        Set(ByVal value As Integer)
            _Bank_ID = value
        End Set
    End Property

    Public Property TransactionDate() As Date
        Get
            Return _TransactionDate
        End Get
        Set(ByVal value As Date)
            _TransactionDate = value
        End Set
    End Property

    Public Property Connection() As SqlConnection
        Get
            Return objSqlConnection
        End Get
        Set(ByVal value As SqlConnection)
            objSqlConnection = value
        End Set
    End Property

    Public Property ApprovalSequence As Integer
        Get
            Return _ApprovalSequence
        End Get
        Set(ByVal value As Integer)
            _ApprovalSequence = value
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

    Public Property Approved1ByID() As String
        Get
            Return _Approved1ByID
        End Get
        Set(ByVal value As String)
            _Approved1ByID = value
        End Set
    End Property

    Public Property Approved1Date() As Date
        Get
            Return _Approved1Date
        End Get
        Set(ByVal value As Date)
            _Approved1Date = value
        End Set
    End Property

    Public Property IsApproved1Approved() As Boolean
        Get
            Return Me._IsApproved1Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved1Approved = value
        End Set
    End Property

    Public Property Approved2ByID() As String
        Get
            Return _Approved2ByID
        End Get
        Set(ByVal value As String)
            _Approved2ByID = value
        End Set
    End Property

    Public Property Approved2Date() As Date
        Get
            Return _Approved2Date
        End Get
        Set(ByVal value As Date)
            _Approved2Date = value
        End Set
    End Property

    Public Property IsApproved2Approved() As Boolean
        Get
            Return Me._IsApproved2Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved2Approved = value
        End Set
    End Property

    Public Property Approved3ByID() As String
        Get
            Return _Approved3ByID
        End Get
        Set(ByVal value As String)
            _Approved3ByID = value
        End Set
    End Property

    Public Property Approved3Date() As Date
        Get
            Return _Approved3Date
        End Get
        Set(ByVal value As Date)
            _Approved3Date = value
        End Set
    End Property

    Public Property IsApproved3Approved() As Boolean
        Get
            Return Me._IsApproved3Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved3Approved = value
        End Set
    End Property

    Public Property Approved4ByID() As String
        Get
            Return _Approved4ByID
        End Get
        Set(ByVal value As String)
            _Approved4ByID = value
        End Set
    End Property

    Public Property Approved4Date() As Date
        Get
            Return _Approved4Date
        End Get
        Set(ByVal value As Date)
            _Approved4Date = value
        End Set
    End Property

    Public Property IsApproved4Approved() As Boolean
        Get
            Return Me._IsApproved4Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved4Approved = value
        End Set
    End Property

    Public Property Approved5ByID() As String
        Get
            Return _Approved5ByID
        End Get
        Set(ByVal value As String)
            _Approved5ByID = value
        End Set
    End Property

    Public Property Approved5Date() As Date
        Get
            Return _Approved5Date
        End Get
        Set(ByVal value As Date)
            _Approved5Date = value
        End Set
    End Property

    Public Property IsApproved5Approved() As Boolean
        Get
            Return Me._IsApproved5Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved5Approved = value
        End Set
    End Property

    Public Property Approved6ByID() As String
        Get
            Return _Approved6ByID
        End Get
        Set(ByVal value As String)
            _Approved6ByID = value
        End Set
    End Property

    Public Property Approved6Date() As Date
        Get
            Return _Approved6Date
        End Get
        Set(ByVal value As Date)
            _Approved6Date = value
        End Set
    End Property

    Public Property IsApproved6Approved() As Boolean
        Get
            Return Me._IsApproved6Approved
        End Get
        Set(ByVal value As Boolean)
            _IsApproved6Approved = value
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

    Public Property IsDraftMode() As Integer
        Get
            Return _IsDraftMode
        End Get
        Set(ByVal value As Integer)
            _IsDraftMode = value
        End Set
    End Property

    Public Property IsSaveMode() As Boolean
        Get
            Return _IsSaveMode
        End Get
        Set(ByVal value As Boolean)
            _IsSaveMode = value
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

    Public Property ModifiedByID() As String
        Get
            Return _ModifiedByID
        End Get
        Set(ByVal value As String)
            _ModifiedByID = value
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

    Public Property Jaggaer_Code() As String
        Get
            Return _Jaggaer_Code
        End Get
        Set(ByVal value As String)
            _Jaggaer_Code = value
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

    Public Property SupplierOverGroupID() As Integer
        Get
            Return _SupplierOverGroupID
        End Get
        Set(ByVal value As Integer)
            _SupplierOverGroupID = value
        End Set
    End Property
    Public Property NTN_Status() As Integer
        Get
            Return _NTN_Status
        End Get
        Set(ByVal value As Integer)
            _NTN_Status = value
        End Set
    End Property
    Public Property STN_Status() As Integer
        Get
            Return _STN_Status
        End Get
        Set(ByVal value As Integer)
            _STN_Status = value
        End Set
    End Property

    Public Property Property_ID() As Integer
        Get
            Return _Property_ID
        End Get
        Set(ByVal value As Integer)
            _Property_ID = value
        End Set
    End Property
    Public Property Company_ID() As Integer
        Get
            Return _Company_ID
        End Get
        Set(ByVal value As Integer)
            _Company_ID = value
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

    Public Function InsertRecord(ByVal dtDeliveryLocation As DataTable, ByVal dtDistributor As DataTable, ByVal dtAttachment As DataTable) As Result
        Dim data As New ArrayList
        Dim _RetVal As Result
        Dim objCommand As New SqlCommand
        Try

            data.Add(SupplierName) ''0

            data.Add(ContactPerson1) ''1

            data.Add(ContactPerson2) ''2

            data.Add(Designation) ''3

            data.Add(CNICNo) ''4

            data.Add(Address1) ''5

            data.Add(Address2) ''6

            data.Add(Address3) ''7

            data.Add(CityID) ''8

            data.Add(PhoneNo) ''9

            data.Add(MobileNo) ''10

            data.Add(FaxNo) ''11

            data.Add(PostalCode) ''12

            data.Add(Email) ''13

            data.Add(URL) ''14

            data.Add(BusinessNatureID) ''15

            data.Add(SalesTaxNo) ''16

            data.Add(NTRNo) ''17

            data.Add(SupplierType) ''18

            data.Add(TaxExempt) ''19

            data.Add(TaxExemptCertificateNo) ''20

            data.Add(TaxExemptExpiryDate) ''21

            data.Add(COAID) ''22

            data.Add(CreatedByID) ''23

            data.Add(IsActive) ''24

            data.Add(CountryCode) ''25

            data.Add(UserID) ''26

            data.Add(Registration_Status_ID) ''27

            data.Add(Vendor_Category_ID) ''28

            data.Add(Vendor_Type_ID) ''29

            data.Add(SupplierLogo) ''30

            data.Add(Companies) ''31

            data.Add(ValidityDate) ''32

            data.Add(CreditTermID) ''33

            data.Add(CountryId) ''34

            data.Add(BankId) ''35

            data.Add(StateId) ''36

            data.Add(Jaggaer_Code) ''37

            data.Add(CountryCode) ''38

            data.Add(SecondaryEmail) ''39

            data.Add(BranchName) ''40

            data.Add(Branch_Code) ''41

            data.Add(Account_Number) ''42

            data.Add(Branch_Contact_No) ''43

            data.Add(Branch_Address) ''44

            data.Add(BranchCityId) ''45

            data.Add(IsSaveMode) ''46

            data.Add(IBAN) ''47

            data.Add(IsDraftMode) ''48

            data.Add(SupplierOverGroupID) ''49

            data.Add(NTN_Status) ''50
            data.Add(STN_Status) ''51

            data.Add(Property_ID) ''52
            data.Add(Company_ID) ''53
            data.Add(RequestForProperty) ''54

            If dtDeliveryLocation.Rows(0)(5).ToString() = "" Then
                dtDeliveryLocation.Rows.Clear()
                dtDeliveryLocation.AcceptChanges()
            End If

            _RetVal = supplierDO.InsertRecord(data, dtDeliveryLocation, dtDistributor, dtAttachment)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRecord() As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = supplierDO.GetConnection()
        Try

            params.Add(New SqlParameter("@p_IsSaveMode", Me.IsSaveMode))

            params.Add(New SqlParameter("@p_TransactionID", Me.TransactionID))
            params.Add(New SqlParameter("@p_Supplier_Request_Master_ID", Me.SupplierRequestMasterID))

            If Not Me.ModifiedByID = Nothing And Me.ModifiedByID <> "" Then
                params.Add(New SqlParameter("@Modified_By_ID", Me.ModifiedByID))
            End If

            If Me.Approved1ByID <> String.Empty And Me.Approved1ByID <> "" Then
                params.Add(New SqlParameter("@p_Approved1ByID", Me.Approved1ByID))
                params.Add(New SqlParameter("@p_Approved1Date", Me.Approved1Date))
                params.Add(New SqlParameter("@p_IsApproved1Approved", Me.IsApproved1Approved))
            End If

            If Me.Approved2ByID <> String.Empty And Me.Approved2ByID <> "" Then
                params.Add(New SqlParameter("@p_Approved2ByID", Me.Approved2ByID))
                params.Add(New SqlParameter("@p_Approved2Date", Me.Approved2Date))
                params.Add(New SqlParameter("@p_IsApproved2Approved", Me.IsApproved2Approved))
            End If

            If Me.Approved3ByID <> String.Empty And Me.Approved3ByID <> "" Then
                params.Add(New SqlParameter("@p_Approved3ByID", Me.Approved3ByID))
                params.Add(New SqlParameter("@p_Approved3Date", Me.Approved3Date))
                params.Add(New SqlParameter("@p_IsApproved3Approved", Me.IsApproved3Approved))
            End If

            If Me.Approved4ByID <> String.Empty And Me.Approved4ByID <> "" Then
                params.Add(New SqlParameter("@p_Approved4ByID", Me.Approved4ByID))
                params.Add(New SqlParameter("@p_Approved4Date", Me.Approved4Date))
                params.Add(New SqlParameter("@p_IsApproved4Approved", Me.IsApproved4Approved))
            End If

            If Me.Approved5ByID <> String.Empty And Me.Approved5ByID <> "" Then
                params.Add(New SqlParameter("@p_Approved5ByID", Me.Approved5ByID))
                params.Add(New SqlParameter("@p_Approved5Date", Me.Approved5Date))
                params.Add(New SqlParameter("@p_IsApproved5Approved", Me.IsApproved5Approved))
            End If

            If Me.Approved6ByID <> String.Empty And Me.Approved6ByID <> "" Then
                params.Add(New SqlParameter("@p_Approved6ByID", Me.Approved6ByID))
                params.Add(New SqlParameter("@p_Approved6Date", Me.Approved6Date))
                params.Add(New SqlParameter("@p_IsApproved6Approved", Me.IsApproved6Approved))
            End If

            con.Open()

            Dim rst As Result = supplierDO.UpdateRecord(params)

            Return rst

        Catch ex As Exception

        Finally
            con.Close()
        End Try
    End Function

    Public Function UpdateMembershipRecord(ByVal Supplier_User_Id As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = supplierDO.GetConnection()
        Try

            params.Add(New SqlParameter("@p_Supplier_User_ID", Supplier_User_Id))

            con.Open()

            Dim rst As Result = supplierDO.UpdateMembershipRecord(params)

            Return rst

        Catch ex As Exception

        Finally
            con.Close()
        End Try
    End Function

    Public Function UpdateUnApprovedLastApproved() As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = supplierDO.GetConnection()
        Try

            params.Add(New SqlParameter("@p_Supplier_Request_Master_ID", Me.SupplierRequestMasterID))

            con.Open()

            Dim rst As Result = supplierDO.UpdateUnApprovedLastApproved(params)

            Return rst

        Catch ex As Exception

        Finally
            con.Close()
        End Try
    End Function

    Public Function UpdateLastApproved() As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = supplierDO.GetConnection()
        Try

            params.Add(New SqlParameter("@p_Supplier_Request_Master_ID", Me.SupplierRequestMasterID))

            con.Open()

            Dim rst As Result = supplierDO.UpdateLastApproved(params)

            Return rst

        Catch ex As Exception

        Finally
            con.Close()
        End Try
    End Function

    Public Function UpdateCompaniesRolesAssignment() As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = supplierDO.GetConnection()
        Try

            params.Add(New SqlParameter("@p_Supplier_Request_Master_ID", Me.SupplierRequestMasterID))
            params.Add(New SqlParameter("@p_CompanyIDs", Me.Companies))
            params.Add(New SqlParameter("@p_User_ID", Me.UserID))

            con.Open()

            Dim rst As Result = supplierDO.UpdateCompaniesRolesAssignment(params)

            Return rst

        Catch ex As Exception

        Finally
            con.Close()
        End Try
    End Function

    Public Function UpdateAsDraft(ByVal dtDeliveryLocation As DataTable, ByVal dtDistributor As DataTable, ByVal dtAttachment As DataTable) As Result
        Dim data As New ArrayList
        Dim _RetVal As Result
        Dim objCommand As New SqlCommand
        Try

            data.Add(SupplierName) ''0

            data.Add(ContactPerson1) ''1

            data.Add(ContactPerson2) ''2

            data.Add(Designation) ''3

            data.Add(CNICNo) ''4

            data.Add(Address1) ''5

            data.Add(Address2) ''6

            data.Add(Address3) ''7

            data.Add(CityID) ''8

            data.Add(PhoneNo) ''9

            data.Add(MobileNo) ''10

            data.Add(FaxNo) ''11

            data.Add(PostalCode) ''12

            data.Add(Email) ''13

            data.Add(URL) ''14

            data.Add(BusinessNatureID) ''15

            data.Add(SalesTaxNo) ''16

            data.Add(NTRNo) ''17

            data.Add(SupplierType) ''18

            data.Add(TaxExempt) ''19

            data.Add(TaxExemptCertificateNo) ''20

            data.Add(TaxExemptExpiryDate) ''21

            data.Add(COAID) ''22

            If Not Me.ModifiedByID = Nothing And Me.ModifiedByID <> "" Then
                data.Add(ModifiedByID) ''23
            End If

            data.Add(IsActive) ''24

            data.Add(SupplierCode) ''25

            data.Add(UserID) ''26

            data.Add(Registration_Status_ID) ''27

            data.Add(Vendor_Category_ID) ''28

            data.Add(Vendor_Type_ID) ''29

            data.Add(SupplierLogo) ''30

            data.Add(Companies) ''31

            data.Add(ValidityDate) ''32

            data.Add(CreditTermID) ''33

            data.Add(CountryId) ''34

            data.Add(BankId) ''35

            data.Add(StateId) ''36

            data.Add(Jaggaer_Code) ''37

            data.Add(CountryCode) ''38

            data.Add(SecondaryEmail) ''39

            data.Add(BranchName) ''40

            data.Add(Branch_Code) ''41

            data.Add(Account_Number) ''42

            data.Add(Branch_Contact_No) ''43

            data.Add(Branch_Address) ''44

            data.Add(BranchCityId) ''45

            data.Add(IsSaveMode) ''46

            data.Add(IBAN) ''47

            data.Add(TransactionID) ''48
            data.Add(SupplierID) ''49
            data.Add(IsDraftMode) ''50

            data.Add(SupplierOverGroupID) ''51
            data.Add(SupplierRequestMasterID) ''52

            data.Add(NTN_Status) ''53
            data.Add(STN_Status) ''54

            data.Add(Property_ID) ''55
            data.Add(Company_ID) ''56
            data.Add(RequestForProperty) ''57

            _RetVal = supplierDO.UpdateAsDraft(data, dtDeliveryLocation, dtDistributor, dtAttachment)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateRecordVersion(ByVal dtDeliveryLocation As DataTable, ByVal dtDistributor As DataTable, ByVal dtAttachment As DataTable) As Result
        Dim data As New ArrayList
        Dim _RetVal As Result
        Dim objCommand As New SqlCommand
        Try

            data.Add(SupplierName) ''0

            data.Add(ContactPerson1) ''1

            data.Add(ContactPerson2) ''2

            data.Add(Designation) ''3

            data.Add(CNICNo) ''4

            data.Add(Address1) ''5

            data.Add(Address2) ''6

            data.Add(Address3) ''7

            data.Add(CityID) ''8

            data.Add(PhoneNo) ''9

            data.Add(MobileNo) ''10

            data.Add(FaxNo) ''11

            data.Add(PostalCode) ''12

            data.Add(Email) ''13

            data.Add(URL) ''14

            data.Add(BusinessNatureID) ''15

            data.Add(SalesTaxNo) ''16

            data.Add(NTRNo) ''17

            data.Add(SupplierType) ''18

            data.Add(TaxExempt) ''19

            data.Add(TaxExemptCertificateNo) ''20

            data.Add(TaxExemptExpiryDate) ''21

            data.Add(COAID) ''22

            If Not Me.ModifiedByID = Nothing And Me.ModifiedByID <> "" Then
                data.Add(ModifiedByID) ''23
            End If

            data.Add(IsActive) ''24

            data.Add(SupplierCode) ''25

            data.Add(UserID) ''26

            data.Add(Registration_Status_ID) ''27

            data.Add(Vendor_Category_ID) ''28

            data.Add(Vendor_Type_ID) ''29

            data.Add(SupplierLogo) ''30

            data.Add(Companies) ''31

            data.Add(ValidityDate) ''32

            data.Add(CreditTermID) ''33

            data.Add(CountryId) ''34

            data.Add(BankId) ''35

            data.Add(StateId) ''36

            data.Add(Jaggaer_Code) ''37

            data.Add(CountryCode) ''38

            data.Add(SecondaryEmail) ''39

            data.Add(BranchName) ''40

            data.Add(Branch_Code) ''41

            data.Add(Account_Number) ''42

            data.Add(Branch_Contact_No) ''43

            data.Add(Branch_Address) ''44

            data.Add(BranchCityId) ''45

            data.Add(IsSaveMode) ''46

            data.Add(IBAN) ''47

            'If Me.Approved1ByID <> String.Empty And Me.Approved1ByID <> "" Then

            '    data.Add(Me.Approved1ByID) ''49
            '    data.Add(Me.Approved1Date) ''50
            '    data.Add(Me.IsApproved1Approved) ''51

            'End If

            'If Me.Approved2ByID <> String.Empty And Me.Approved2ByID <> "" Then

            '    data.Add(Me.Approved2ByID) ''52
            '    data.Add(Me.Approved2Date) ''53
            '    data.Add(Me.IsApproved2Approved) ''54

            'End If

            'If Me.Approved3ByID <> String.Empty And Me.Approved3ByID <> "" Then

            '    data.Add(Me.Approved3ByID) ''55
            '    data.Add(Me.Approved3Date) ''56
            '    data.Add(Me.IsApproved3Approved) ''57

            'End If

            data.Add(TransactionID) ''48
            data.Add(SupplierID) ''49

            'If dtDeliveryLocation.Rows(0)(5).ToString() = "" Then
            '    dtDeliveryLocation.Rows.Clear()
            '    dtDeliveryLocation.AcceptChanges()
            'End If

            data.Add(SupplierOverGroupID) ''50
            data.Add(SupplierRequestMasterID) ''51

            data.Add(NTN_Status) ''52
            data.Add(STN_Status) ''53

            data.Add(Property_ID) ''54
            data.Add(Company_ID) ''55

            data.Add(RequestForProperty) ''56

            _RetVal = supplierDO.UpdateRecordVersion(data, dtDeliveryLocation, dtDistributor, dtAttachment)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    'Public Function UpdateRecord() As Result
    '    Dim data As New ArrayList
    '    Dim _RetVal As Result
    '    Dim objCommand As New SqlCommand
    '    Try

    '        If Not Me.ModifiedByID = Nothing And Me.ModifiedByID <> "" Then
    '            data.Add(ModifiedByID) ''0
    '        End If

    '        data.Add(IsSaveMode) ''1

    '        If Me.Approved1ByID <> String.Empty And Me.Approved1ByID <> "" Then

    '            data.Add(Me.Approved1ByID) ''2
    '            data.Add(Me.Approved1Date) ''3
    '            data.Add(Me.IsApproved1Approved) ''4

    '        End If

    '        If Me.Approved2ByID <> String.Empty And Me.Approved2ByID <> "" Then

    '            data.Add(Me.Approved2ByID) ''5
    '            data.Add(Me.Approved2Date) ''6
    '            data.Add(Me.IsApproved2Approved) ''7

    '        End If

    '        If Me.Approved3ByID <> String.Empty And Me.Approved3ByID <> "" Then

    '            data.Add(Me.Approved3ByID) ''8
    '            data.Add(Me.Approved3Date) ''9
    '            data.Add(Me.IsApproved3Approved) ''10

    '        End If

    '        If Me.Approved4ByID <> String.Empty And Me.Approved4ByID <> "" Then

    '            data.Add(Me.Approved4ByID) ''11
    '            data.Add(Me.Approved4Date) ''12
    '            data.Add(Me.IsApproved4Approved) ''13

    '        End If

    '        If Me.Approved5ByID <> String.Empty And Me.Approved5ByID <> "" Then

    '            data.Add(Me.Approved5ByID) ''14
    '            data.Add(Me.Approved5Date) ''15
    '            data.Add(Me.IsApproved5Approved) ''16

    '        End If

    '        If Me.Approved6ByID <> String.Empty And Me.Approved6ByID <> "" Then

    '            data.Add(Me.Approved6ByID) ''17
    '            data.Add(Me.Approved6Date) ''18
    '            data.Add(Me.IsApproved6Approved) ''19

    '        End If

    '        data.Add(TransactionID) ''20
    '        data.Add(SupplierID) ''21

    '        _RetVal = supplierDO.UpdateRecord(data)

    '        Return _RetVal

    '    Catch ex As Exception
    '        ex.ToString()
    '    Finally
    '        objCommand = Nothing
    '    End Try
    'End Function

    Public Function GetLastApproval(ByVal SR_ID As Integer) As Result
        Return supplierDO.GetLastApproval(SR_ID)
    End Function

    Public Function GetSPTransactionID(ByVal SPID As Integer, ByVal Prefix As String) As Result
        Return supplierDO.GetSPTransactionID(SPID, Prefix)
    End Function

    Public Function InsertProcurementSystemActivitiesRecord(ByVal User_Id As String, ByVal Supplier_Id As Integer, ByVal Form_Id As Integer, ByVal Activity_Type_Id As Integer, ByVal Sent_To As Integer, ByVal Comments As String, ByVal Sent_To_Type As String, ByVal Routing_Reson_Id As Integer) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = supplierDO.GetConnection()
        Try

            params.Add(New SqlParameter("@User_ID", User_Id))
            params.Add(New SqlParameter("@Transaction_ID", Supplier_Id))
            params.Add(New SqlParameter("@Form_ID", Form_Id))
            params.Add(New SqlParameter("@Activity_Type_ID", Activity_Type_Id))
            params.Add(New SqlParameter("@Sent_To", Sent_To))
            params.Add(New SqlParameter("@Sent_Comments", Comments))
            params.Add(New SqlParameter("@Activity_Date", DateTime.Now))
            params.Add(New SqlParameter("@Send_Date", DateTime.Now))
            params.Add(New SqlParameter("@RoutingReason", Routing_Reson_Id))
            params.Add(New SqlParameter("@Sent_To_Type", Sent_To_Type))

            If con.State = ConnectionState.Open Then
                con.Close()
            Else
                con.Open()
            End If

            Dim rst As Result = supplierDO.InsertProcurementSystemActivitiesRecord(params)
            If Not rst.IsSuccessful Then
                con.Close()
                Return rst
            Else
                con.Close()
                Return rst
            End If

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            con.Close()
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Public Function GetSupplierRequestListData(ByVal Status As String, ByVal Form_ID As Integer, ByVal Transaction_ID As String, ByVal Row_Index As Integer, ByVal User_ID As String, ByVal supplierName As String, ByVal Property_Id As Integer, ByVal Company_Id As Integer) As Result

        Try
            Dim tempDataTable As New Result
            tempDataTable = supplierDO.GetSupplierRequestListData(Status, Form_ID, Transaction_ID, Row_Index, User_ID, supplierName, Property_Id, Company_Id)

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function InsertEmailLogs(ByVal FormID As Integer, ByVal transactionID As String, ByVal Sent_By_ID As Long, ByVal Email As String, ByVal Sent_By_Type As Char, ByVal Sent_To_Type As Char, Optional ByVal Comments As String = Nothing) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = supplierDO.GetConnection()
        Try
            params.Add(New SqlParameter("@FormID", FormID))
            params.Add(New SqlParameter("@TransactionID", transactionID))
            params.Add(New SqlParameter("@Sent_By_ID", Sent_By_ID))
            params.Add(New SqlParameter("@Email", Email))
            params.Add(New SqlParameter("@Sent_By_Type", Sent_By_Type))
            params.Add(New SqlParameter("@Sent_To_Type", Sent_To_Type))
            params.Add(New SqlParameter("@Sent_Comments", Comments))

            con.Open()

            Dim rst As Result = supplierDO.InsertEmailLogs(params)
            If Not rst.IsSuccessful Then
                con.Close()
                Return rst
            Else
                con.Close()
                Return rst
            End If

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            con.Close()
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Public Function GetExistsUserInApprovalWorkflowSetup(ByVal Branch_ID As Integer, ByVal Employee_ID As Integer, ByVal Supplier_ID As Integer, ByVal Prepared_By_ID As String) As Result
        Return supplierDO.GetExistsUserInApprovalWorkflowSetup(Branch_ID, Employee_ID, Supplier_ID, Prepared_By_ID)
    End Function

    Public Function CheckValidations(ByVal NTRNo As String, ByVal CNICNo As String, ByVal OperationMode As String, ByVal SupplierRequestMasterID As Integer, ByVal Email As String) As Result
        Return supplierDO.CheckValidations(NTRNo, CNICNo, OperationMode, SupplierRequestMasterID, Email)
    End Function

    Public Function DualApprovalCheck(ByVal Transaction_ID As String, ByVal ApprovalSequence As Integer, ByVal Branch_ID As Integer, ByVal Employee_ID As Integer) As Result
        Return supplierDO.DualApprovalCheck(Transaction_ID, ApprovalSequence, Branch_ID, Employee_ID)
    End Function

    Public Function GetApprovalSequenceAftertheApproval(ByVal Property_Id As Integer, ByVal User_Id As String, ByVal ApprovalSequence As Integer, ByVal Company_Id As Integer) As Result
        Return supplierDO.GetApprovalSequenceAftertheApproval(Property_Id, User_Id, ApprovalSequence, Company_Id)
    End Function

    Public Function UpdateStatusForCancelSupplier(ByVal Supplier_ID As Long, ByVal User_To As String, ByVal Comments As String) As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = supplierDO.GetConnection()
        Try
            params.Add(New SqlParameter("@Supplier_Request_Master_ID", Supplier_ID))
            params.Add(New SqlParameter("@User_Id", User_To))

            If Me.Approved1ByID <> String.Empty And Me.Approved1ByID <> "" Then
                params.Add(New SqlParameter("@Approved1_By_ID", Me.Approved1ByID))
                params.Add(New SqlParameter("@Approved1_Date", Me.Approved1Date))
                params.Add(New SqlParameter("@IsApproved1Approved", Me.IsApproved1Approved))
            End If

            If Me.Approved2ByID <> String.Empty And Me.Approved2ByID <> "" Then
                params.Add(New SqlParameter("@Approved2_By_ID", Me.Approved2ByID))
                params.Add(New SqlParameter("@Approved2_Date", Me.Approved2Date))
                params.Add(New SqlParameter("@IsApproved2Approved", Me.IsApproved2Approved))
            End If

            If Me.Approved3ByID <> String.Empty And Me.Approved3ByID <> "" Then
                params.Add(New SqlParameter("@Approved3_By_ID", Me.Approved3ByID))
                params.Add(New SqlParameter("@Approved3_Date", Me.Approved3Date))
                params.Add(New SqlParameter("@IsApproved3Approved", Me.IsApproved3Approved))
            End If

            If Me.Approved4ByID <> String.Empty And Me.Approved4ByID <> "" Then
                params.Add(New SqlParameter("@Approved4_By_ID", Me.Approved4ByID))
                params.Add(New SqlParameter("@Approved4_Date", Me.Approved4Date))
                params.Add(New SqlParameter("@IsApproved4Approved", Me.IsApproved4Approved))
            End If

            If Me.Approved5ByID <> String.Empty And Me.Approved5ByID <> "" Then
                params.Add(New SqlParameter("@Approved5_By_ID", Me.Approved5ByID))
                params.Add(New SqlParameter("@Approved5_Date", Me.Approved5Date))
                params.Add(New SqlParameter("@IsApproved5Approved", Me.IsApproved5Approved))
            End If

            If Me.Approved6ByID <> String.Empty And Me.Approved6ByID <> "" Then
                params.Add(New SqlParameter("@Approved6_By_ID", Me.Approved6ByID))
                params.Add(New SqlParameter("@Approved6_Date", Me.Approved6Date))
                params.Add(New SqlParameter("@IsApproved6Approved", Me.IsApproved6Approved))
            End If

            params.Add(New SqlParameter("@Sent_Comments", Comments))
            con.Open()

            Dim rst As Result = supplierDO.UpdateStatusForCancelSupplier(params)
            If Not rst.IsSuccessful Then
                con.Close()
                Return rst
            Else
                con.Close()
                Return rst
            End If

        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            con.Close()
            Return rst
        Finally
            con.Close()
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

    Public Function SelectBranchCityRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = supplierDO.SelectBranchCityRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectCountryRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = supplierDO.SelectCountryRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectStatesRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = supplierDO.SelectStatesRecord()

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SentBackForInitiator(ByVal SupplierID As Long, ByVal User_To As String, ByVal sentTo As String, ByVal sentComments As String) As Result

        Return supplierDO.SentBackForInitiator(SupplierID, User_To, sentTo, sentComments)

    End Function

    Public Function GetEmailtable(ByVal Send_to As String, ByVal Prepared_By As String, ByVal OrderFor As Integer, ByVal Branch_Id As Integer, ByVal Transaction_ID As String) As Result
        Return supplierDO.GetEmailtable(Send_to, Prepared_By, OrderFor, Branch_Id, Transaction_ID)
    End Function

    Public Function LoadSupplierData(ByVal SupplierID As Integer) As Result
        Return supplierDO.LoadSupplierData(SupplierID)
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

    Public Function getSupplier(ByVal _SupplierName As String, ByVal OperationMode As String, ByVal Transaction_Id As String) As Result
        Dim tempDataTable As New Result
        Try
            tempDataTable = supplierDO.getSupplier(_SupplierName, OperationMode, Transaction_Id)


            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function getSupplierUserId(ByVal _SupplierUserId As String, ByVal OperationMode As String, ByVal Transaction_Id As String) As Result
        Dim tempDataTable As New Result
        Try
            tempDataTable = supplierDO.getSupplierUserId(_SupplierUserId, OperationMode, Transaction_Id)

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

    Public Function GetStartupData(ByVal User_Id As String) As Result
        Return supplierDO.GetStartupData(User_Id)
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

    Public Function ActiveDeactiveSupplier(ByVal Active As Boolean) As Result
        Return supplierDO.ActiveDeactiveSupplier(SupplierRequestMasterID, Active)
    End Function
#End Region
End Class
