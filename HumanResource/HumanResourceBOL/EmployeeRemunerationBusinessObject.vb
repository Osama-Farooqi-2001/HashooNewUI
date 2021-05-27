Imports System.Data.SqlClient
Imports HumanResource.HumanResourceDAL
Imports Modules.Common

Public Class EmployeeRemunerationBusinessObject

#Region "Declaration"

    Private _EmployeeRemunerationID As Long
    Private _EmployeeID As Long
    Private _RemunerationTermID As Long
    Private _BasicPayAmount As Double
    Private _HouseRentAmount As Double
    Private _UtilityAmount As Double
    Private _MedicalAmount As Double
    Private _EOBIAmount As Double
    Private _ProvidentFundAmount As Double
    Private _TaxAmount As Double
    Private _EffectiveDate As Date
    Private _PreparedByID As String
    Private _PreparedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private ERDO As New EmployeeRemunerationDataObject(Connections.HUMAN_RESOURCE)

#End Region

#Region "Property"

    Public Property EmployeeRemunerationID() As Long
        Get
            Return _EmployeeRemunerationID
        End Get
        Set(ByVal value As Long)
            _EmployeeRemunerationID = value
        End Set
    End Property

    Public Property EmployeeID() As Long
        Get
            Return _EmployeeID
        End Get
        Set(ByVal value As Long)
            _EmployeeID = value
        End Set
    End Property

    Public Property RemunerationTermID() As Long
        Get
            Return _RemunerationTermID
        End Get
        Set(ByVal value As Long)
            _RemunerationTermID = value
        End Set
    End Property

    Public Property BasicPayAmount() As Double
        Get
            Return _BasicPayAmount
        End Get
        Set(ByVal value As Double)
            _BasicPayAmount = value
        End Set
    End Property

    Public Property HouseRentAmount() As Double
        Get
            Return _HouseRentAmount
        End Get
        Set(ByVal value As Double)
            _HouseRentAmount = value
        End Set
    End Property

    Public Property UtilityAmount() As Double
        Get
            Return _UtilityAmount
        End Get
        Set(ByVal value As Double)
            _UtilityAmount = value
        End Set
    End Property

    Public Property MedicalAmount() As Double
        Get
            Return _MedicalAmount
        End Get
        Set(ByVal value As Double)
            _MedicalAmount = value
        End Set
    End Property

    Public Property EOBIAmount() As Double
        Get
            Return _EOBIAmount
        End Get
        Set(ByVal value As Double)
            _EOBIAmount = value
        End Set
    End Property

    Public Property ProvidentFundAmount() As Double
        Get
            Return _ProvidentFundAmount
        End Get
        Set(ByVal value As Double)
            _ProvidentFundAmount = value
        End Set
    End Property

    Public Property TaxAmount() As Double
        Get
            Return _TaxAmount
        End Get
        Set(ByVal value As Double)
            _TaxAmount = value
        End Set
    End Property

    Public Property EffectiveDate() As Date
        Get
            Return _EffectiveDate
        End Get
        Set(ByVal value As Date)
            _EffectiveDate = value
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

    Public Function InsertRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Employee_ID", Me.EmployeeID))
        params.Add(New SqlParameter("@Remuneration_Term_ID", Me.RemunerationTermID))
        params.Add(New SqlParameter("@Basic_Pay_Amount", Me.BasicPayAmount))
        params.Add(New SqlParameter("@House_Rent_Amount", IIf(Me.HouseRentAmount = Nothing, DBNull.Value, Me.HouseRentAmount)))
        params.Add(New SqlParameter("@Utility_Amount", IIf(Me.UtilityAmount = Nothing, DBNull.Value, Me.UtilityAmount)))
        params.Add(New SqlParameter("@Medical_Amount", IIf(Me.MedicalAmount = Nothing, DBNull.Value, Me.MedicalAmount)))
        params.Add(New SqlParameter("@EOBI_Amount", IIf(Me.EOBIAmount = Nothing, DBNull.Value, Me.EOBIAmount)))
        params.Add(New SqlParameter("@Provident_Fund_Amount", IIf(Me.ProvidentFundAmount = Nothing, DBNull.Value, Me.ProvidentFundAmount)))
        params.Add(New SqlParameter("@Tax_Amount", IIf(Me.TaxAmount = Nothing, DBNull.Value, Me.TaxAmount)))
        params.Add(New SqlParameter("@Effective_Date", Me.EffectiveDate))
        params.Add(New SqlParameter("@Prepared_By_ID", Me.PreparedByID))
        params.Add(New SqlParameter("@Prepared_Date", Me.PreparedDate))
        params.Add(New SqlParameter("@Is_Active", Me.IsActive))

        Return ERDO.InsertRecord(params)

    End Function

    Public Function UpdateRecord() As Result
        Dim params As New ArrayList

        params.Add(New SqlParameter("@Employee_Remuneration_ID", Me.EmployeeRemunerationID))
        params.Add(New SqlParameter("@Employee_ID", Me.EmployeeID))
        params.Add(New SqlParameter("@Remuneration_Term_ID", Me.RemunerationTermID))
        params.Add(New SqlParameter("@Basic_Pay_Amount", Me.BasicPayAmount))
        params.Add(New SqlParameter("@House_Rent_Amount", IIf(Me.HouseRentAmount = Nothing, DBNull.Value, Me.HouseRentAmount)))
        params.Add(New SqlParameter("@Utility_Amount", IIf(Me.UtilityAmount = Nothing, DBNull.Value, Me.UtilityAmount)))
        params.Add(New SqlParameter("@Medical_Amount", IIf(Me.MedicalAmount = Nothing, DBNull.Value, Me.MedicalAmount)))
        params.Add(New SqlParameter("@EOBI_Amount", IIf(Me.EOBIAmount = Nothing, DBNull.Value, Me.EOBIAmount)))
        params.Add(New SqlParameter("@Provident_Fund_Amount", IIf(Me.ProvidentFundAmount = Nothing, DBNull.Value, Me.ProvidentFundAmount)))
        params.Add(New SqlParameter("@Tax_Amount", IIf(Me.TaxAmount = Nothing, DBNull.Value, Me.TaxAmount)))
        params.Add(New SqlParameter("@Effective_Date", Me.EffectiveDate))
        params.Add(New SqlParameter("@Modified_By_ID", Me.ModifiedByID))
        params.Add(New SqlParameter("@Modified_Date", Me.ModifiedDate))
        params.Add(New SqlParameter("@Is_Active", Me.IsActive))

        Return ERDO.UpdateRecord(params)
    End Function

    Public Function GetEmployeeRemunerationMasterStartupData() As Result
        Return ERDO.GetEmployeeRemunerationMasterStartupData()
    End Function

    Public Function GetEmployeeRemunerationData(ByVal _EmployeeID As Long) As Result
        Return ERDO.GetEmployeeRemunerationData(_EmployeeID)
    End Function

#End Region

End Class
