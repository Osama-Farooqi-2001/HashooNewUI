
Imports System.Data.SqlClient
Imports HumanResource.HumanResourceDAL
Imports Modules.Common


Public Class CompanyBusinessObject
#Region " Declaration "
    '----------------------------Variables -------------------------------
    Private _CompanyID As Long
    Private _CompanyName As String
    Private _SalesTaxNo As String
    Private _NTNo As String
    Private _TradeMark As String
    Private _CompanyType As String
    Private _CompanyNature As String
    Private _RegistrationDate As Date
    Private _RegistrationNo As String
    Private _Logo As String
    Private _OtherInformation As String
    Private _URL As String
    Private _RegisteredAddress As String
    Private _IsActive As Byte

    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date

    Dim companyDO As New CompanyDataObject(Connections.MASTER_SETUP)

#End Region

#Region "Property"

    '-----------------------------Properties------------------------------
    Public Property CompanyID() As Long
        Get
            Return _CompanyID
        End Get
        Set(ByVal value As Long)
            _CompanyID = value
        End Set
    End Property

    Public Property CompanyName() As String
        Get
            Return _CompanyName
        End Get
        Set(ByVal value As String)
            _CompanyName = value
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

    Public Property NTNo() As String
        Get
            Return _NTNo
        End Get
        Set(ByVal value As String)
            _NTNo = value
        End Set
    End Property

    Public Property TradeMark() As String
        Get
            Return _TradeMark
        End Get
        Set(ByVal value As String)
            _TradeMark = value
        End Set
    End Property

    Public Property CompanyType() As String
        Get
            Return _CompanyType
        End Get
        Set(ByVal value As String)
            _CompanyType = value
        End Set
    End Property

    Public Property CompanyNature() As String
        Get
            Return _CompanyNature
        End Get
        Set(ByVal value As String)
            _CompanyNature = value
        End Set
    End Property

    Public Property RegistrationDate() As Date
        Get
            Return _RegistrationDate
        End Get
        Set(ByVal value As Date)
            _RegistrationDate = value
        End Set
    End Property

    Public Property RegistrationNo() As String
        Get
            Return _RegistrationNo
        End Get
        Set(ByVal value As String)
            _RegistrationNo = value
        End Set
    End Property

    Public Property Logo() As String
        Get
            Return _Logo
        End Get
        Set(ByVal value As String)
            _Logo = value
        End Set
    End Property

    Public Property OtherInformation() As String
        Get
            Return _OtherInformation
        End Get
        Set(ByVal value As String)
            _OtherInformation = value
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

    Public Property RegisteredAddress() As String
        Get
            Return _RegisteredAddress
        End Get
        Set(ByVal value As String)
            _RegisteredAddress = value
        End Set
    End Property

    '------------------------Same in All setups---------------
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
    Public Function Company_Footer(ByVal Company_Name As String) As Result
        Return companyDO.Company_Footer(Company_Name)
    End Function

    Public Function InsertRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try

            data.Add(CompanyName)
            data.Add(SalesTaxNo)
            data.Add(NTNo)
            data.Add(TradeMark)
            data.Add(CompanyType)
            data.Add(CompanyNature)
            data.Add(RegistrationDate)
            data.Add(RegistrationNo)
            'objCommand.Parameters.Add("@Company_Logo", SqlDbType.VarChar).Value = ""
            data.Add(OtherInformation)
            data.Add(URL)
            data.Add(RegisteredAddress)
            '-----
            data.Add(CreatedByID)
            data.Add(CreatedDate)
            data.Add(IsActive)
            '=======
            _RetVal = companyDO.InsertRecord(data)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRecord() As String
        Dim data As New ArrayList
        Dim _RetVal As String
        Dim objCommand As New SqlCommand

        Try
            data.Add(CompanyID)
            data.Add(CompanyName)
            data.Add(SalesTaxNo)
            data.Add(NTNo)
            data.Add(TradeMark)
            data.Add(CompanyType)
            data.Add(CompanyNature)
            data.Add(RegistrationDate)
            data.Add(RegistrationNo)

            data.Add(OtherInformation)
            data.Add(URL)
            data.Add(RegisteredAddress)

            data.Add(ModifiedByID)
            data.Add(ModifiedDate)
            data.Add(IsActive)

            _RetVal = companyDO.UpdateRecord(data)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectAllRecord() As DataTable
        Try
            Dim tempDataTable As DataTable
            tempDataTable = companyDO.SelectAllRecord()
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region
End Class

