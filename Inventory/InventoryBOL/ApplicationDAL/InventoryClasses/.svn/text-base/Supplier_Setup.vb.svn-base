Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.Sql
Imports System.Data.SqlClient
Imports Comstar.Modules.Common
Public Class Supplier_Setup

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
    Private _TaxExemptExpiryDate As Date
    Private _SupplierType As String
    Private _URL As String
    Private _PhoneNo As String
    Private _MobileNo As String
    Private _FaxNo As String
    Private _COAID As String
    Private _PostalCode As String
    Private _Designation As String

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private objDataBase As New clsSetup(Connections.Inventory)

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

    Public Property TaxExemptExpiryDate() As Date
        Get
            Return _TaxExemptExpiryDate
        End Get
        Set(ByVal value As Date)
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

#End Region

#Region "Procedure"

    Public Function InsertRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Supplier_Name", SqlDbType.VarChar).Value = SupplierName
            objCommand.Parameters.Add("@Contact_Person1", SqlDbType.VarChar).Value = ContactPerson1
            objCommand.Parameters.Add("@Contact_Person2", SqlDbType.VarChar).Value = ContactPerson2
            objCommand.Parameters.Add("@Designation", SqlDbType.VarChar).Value = Designation
            objCommand.Parameters.Add("@CNIC_No", SqlDbType.VarChar).Value = CNICNo
            objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = Address1
            objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = Address2
            objCommand.Parameters.Add("@Address3", SqlDbType.VarChar).Value = Address3
            objCommand.Parameters.Add("@City_ID", SqlDbType.BigInt).Value = CityID
            objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = PhoneNo
            objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = MobileNo
            objCommand.Parameters.Add("@Fax_No", SqlDbType.VarChar).Value = FaxNo
            objCommand.Parameters.Add("@Postal_Code", SqlDbType.VarChar).Value = PostalCode
            objCommand.Parameters.Add("@Email", SqlDbType.VarChar).Value = Email
            objCommand.Parameters.Add("@URL", SqlDbType.VarChar).Value = URL
            objCommand.Parameters.Add("@Business_Nature", SqlDbType.VarChar).Value = BusinessNature
            objCommand.Parameters.Add("@Sales_Tax_No", SqlDbType.VarChar).Value = SalesTaxNo
            objCommand.Parameters.Add("@NTR_No", SqlDbType.VarChar).Value = NTRNo
            objCommand.Parameters.Add("@Supplier_Type", SqlDbType.VarChar).Value = SupplierType
            objCommand.Parameters.Add("@Tax_Exempt", SqlDbType.TinyInt).Value = TaxExempt
            objCommand.Parameters.Add("@Tax_Exempt_Certificate_No", SqlDbType.VarChar).Value = TaxExemptCertificateNo
            objCommand.Parameters.Add("@Tax_Exempt_Expiry_Date", SqlDbType.VarChar).Value = TaxExemptExpiryDate
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = COAID

            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = CreatedByID
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = CreatedDate
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = IsActive

            _RetVal = objDataBase.ExecuteNonQuery("SP_SETUP_Supplier_MASTER_INSERT", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = SupplierID
            objCommand.Parameters.Add("@Supplier_Name", SqlDbType.VarChar).Value = SupplierName
            objCommand.Parameters.Add("@Contact_Person1", SqlDbType.VarChar).Value = ContactPerson1
            objCommand.Parameters.Add("@Contact_Person2", SqlDbType.VarChar).Value = ContactPerson2
            objCommand.Parameters.Add("@Designation", SqlDbType.VarChar).Value = Designation
            objCommand.Parameters.Add("@CNIC_No", SqlDbType.VarChar).Value = CNICNo
            objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = Address1
            objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = Address2
            objCommand.Parameters.Add("@Address3", SqlDbType.VarChar).Value = Address3
            objCommand.Parameters.Add("@City_ID", SqlDbType.BigInt).Value = CityID
            objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = PhoneNo
            objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = MobileNo
            objCommand.Parameters.Add("@Fax_No", SqlDbType.VarChar).Value = FaxNo
            objCommand.Parameters.Add("@Postal_Code", SqlDbType.VarChar).Value = PostalCode
            objCommand.Parameters.Add("@Email", SqlDbType.VarChar).Value = Email
            objCommand.Parameters.Add("@URL", SqlDbType.VarChar).Value = URL
            objCommand.Parameters.Add("@Business_Nature", SqlDbType.VarChar).Value = BusinessNature
            objCommand.Parameters.Add("@Sales_Tax_No", SqlDbType.VarChar).Value = SalesTaxNo
            objCommand.Parameters.Add("@NTR_No", SqlDbType.VarChar).Value = NTRNo
            objCommand.Parameters.Add("@Supplier_Type", SqlDbType.VarChar).Value = SupplierType
            objCommand.Parameters.Add("@Tax_Exempt", SqlDbType.TinyInt).Value = TaxExempt
            objCommand.Parameters.Add("@Tax_Exempt_Certificate_No", SqlDbType.VarChar).Value = TaxExemptCertificateNo
            objCommand.Parameters.Add("@Tax_Exempt_Expiry_Date", SqlDbType.VarChar).Value = TaxExemptExpiryDate
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = COAID

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = ModifiedByID
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = ModifiedDate
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = IsActive

            _RetVal = objDataBase.ExecuteNonQuery("SP_SETUP_Supplier_MASTER_Update", objCommand)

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
            tempDataTable = objDataBase.QueryTable("select City_ID,City_Name from Setup_City_Master where IsActive=1 order by City_Name")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            If _strFilter.Trim.Length > 0 Then
                _strFilter = " Where SSM.Supplier_Name Like '" & _strFilter & "%'"
                tempDataTable = objDataBase.QueryTable("select Supplier_ID,Supplier_Name,Contact_Person 'Contact_Person1',Designation,CNIC_No,Backup_Contact 'Contact_Person2',Address1,Address2,Address3,(Case When SSM.City_ID Is Null Then 1 Else SSM.City_ID End) 'City_ID',SCM.City_Name,Postal_Code,Phone_No,Mobile_No,Fax_No,Email,Business_Nature,Sales_Tax_No,NTR_No,(CASE WHEN SSM.Tax_Exempt = 1 THEN 'Yes' ELSE 'No' END) 'Tax_Exempt',Tax_Exempt_Certificate_No,convert(varchar,Tax_Exempt_Expiry_Date,103) 'Tax_Exempt_Expiry_Date', Supplier_Type,URL,COA_ID,(CASE WHEN SSM.IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_Supplier_Master SSM LEFT OUTER JOIN Setup_City_Master SCM ON SSM.City_ID=SCM.City_ID " & _strFilter & " order by Supplier_Name")
            End If

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region

End Class
