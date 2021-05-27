Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.Sql
Imports System.Data.SqlClient
Imports Comstar.Modules.Common
Public Class Customer_Setup

#Region "Declaration"
    Private _CustomerID As Long
    Private _CityID As Long
    Private _CustomerCategoryID As Long
    Private _CustomerName As String
    Private _Abbreviation As String
    Private _ContactPerson1 As String
    Private _Designation As String
    Private _ContactPerson2 As String
    Private _Address1 As String
    Private _Address2 As String
    Private _PhoneNo As String
    Private _MobileNo As String
    Private _FaxNo As String
    Private _PostalCode As String
    Private _Email As String
    Private _URL As String
    Private _SalesTaxNo As String
    Private _NTRNo As String
    Private _BusinessNature As String
    Private _CustomerType As String
    Private _Status As String
    Private _CustomerNature As String
    Private _COAID As String

    'Same in All Setups
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private objDataBase As New clsSetup(Connections.Inventory)

#End Region

#Region "Property"

    Public Property CustomerID() As Long
        Get
            Return _CustomerID
        End Get
        Set(ByVal value As Long)
            _CustomerID = value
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

    Public Property CustomerCategoryID() As Long
        Get
            Return _CustomerCategoryID
        End Get
        Set(ByVal value As Long)
            _CustomerCategoryID = value
        End Set
    End Property

    Public Property CustomerName() As String
        Get
            Return _CustomerName
        End Get
        Set(ByVal value As String)
            _CustomerName = value
        End Set
    End Property

    Public Property Abbreviation() As String
        Get
            Return _Abbreviation
        End Get
        Set(ByVal value As String)
            _Abbreviation = value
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

    Public Property Designation() As String
        Get
            Return _Designation
        End Get
        Set(ByVal value As String)
            _Designation = value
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

    Public Property CustomerType() As String
        Get
            Return _CustomerType
        End Get
        Set(ByVal value As String)
            _CustomerType = value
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

    Public Property CustomerNature() As String
        Get
            Return _CustomerNature
        End Get
        Set(ByVal value As String)
            _CustomerNature = value
        End Set
    End Property

    Public Property Status() As String
        Get
            Return _Status
        End Get
        Set(ByVal value As String)
            _Status = value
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
            objCommand.Parameters.Add("@Customer_Name", SqlDbType.VarChar).Value = CustomerName
            objCommand.Parameters.Add("@Contact_Person1", SqlDbType.VarChar).Value = ContactPerson1
            objCommand.Parameters.Add("@Abbreviation", SqlDbType.VarChar).Value = Abbreviation
            objCommand.Parameters.Add("@Contact_Person2", SqlDbType.VarChar).Value = ContactPerson2
            objCommand.Parameters.Add("@Designation", SqlDbType.VarChar).Value = Designation
            objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = Address1
            objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = Address2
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
            objCommand.Parameters.Add("@Customer_Type", SqlDbType.VarChar).Value = CustomerType
            objCommand.Parameters.Add("@Customer_Nature", SqlDbType.VarChar).Value = CustomerNature
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = COAID
            objCommand.Parameters.Add("@Customer_Category_ID", SqlDbType.BigInt).Value = CustomerCategoryID

            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = CreatedByID
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = CreatedDate
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = IsActive

            _RetVal = objDataBase.ExecuteNonQuery("SP_SETUP_CUSTOMERPROFILE_MASTER_INSERT", objCommand)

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
            objCommand.Parameters.Add("@Customer_ID", SqlDbType.BigInt).Value = CustomerID
            objCommand.Parameters.Add("@Customer_Name", SqlDbType.VarChar).Value = CustomerName
            objCommand.Parameters.Add("@Contact_Person1", SqlDbType.VarChar).Value = ContactPerson1
            objCommand.Parameters.Add("@Abbreviation", SqlDbType.VarChar).Value = Abbreviation
            objCommand.Parameters.Add("@Contact_Person2", SqlDbType.VarChar).Value = ContactPerson2
            objCommand.Parameters.Add("@Designation", SqlDbType.VarChar).Value = Designation
            objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = Address1
            objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = Address2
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
            objCommand.Parameters.Add("@Customer_Type", SqlDbType.VarChar).Value = CustomerType
            objCommand.Parameters.Add("@Customer_Nature", SqlDbType.VarChar).Value = CustomerNature
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = COAID
            objCommand.Parameters.Add("@Customer_Category_ID", SqlDbType.BigInt).Value = CustomerCategoryID

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = ModifiedByID
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = ModifiedDate
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = IsActive

            _RetVal = objDataBase.ExecuteNonQuery("SP_SETUP_CUSTOMERPROFILE_MASTER_UPDATE", objCommand)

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

    Public Function SelectCustomerCategoryRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.QueryTable("select Customer_Category_ID,Customer_Category_Name from Setup_Customer_Category_Master where IsActive=1 order by 2")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function


    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            If _strFilter.Trim.Length > 0 Then
                _strFilter = " Where SCM.CustomerName Like '" & _strFilter & "%'"
                tempDataTable = objDataBase.QueryTable("select CustomerID 'Customer_ID',CustomerName 'Customer_Name',Abbreviation,ContactPerson 'Contact_Person1',Designation,Backup_Contact 'Contact_Person2',Address 'Address1',Address2,(Case When SCM.City_ID Is Null Then 1 Else SCM.City_ID End) 'City_ID',SCIM.City_Name,Phone 'Phone_No',Mobile_No,Fax 'Fax_No',Postal_Code,Email,URL,Sales_Tax_No,NTR_No,BusinessNature 'Business_Nature', Customer_Type,Status,Customer_Nature,SCM.Customer_Category_ID,SCCM.Customer_Category_Name,COA_ID,(CASE WHEN SCM.IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive' from CustomerProfile SCM LEFT OUTER JOIN Setup_City_Master SCIM ON SCM.City_ID=SCIM.City_ID LEFT OUTER JOIN Setup_Customer_Category_Master SCCM On SCM.Customer_Category_ID=SCCM.Customer_Category_ID " & _strFilter & " order by Customer_Name")
            End If

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region

End Class
