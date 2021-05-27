Imports System.Data.SqlClient
Imports Comstar.EFinancial.GeneralLedger.GeneralLedgerDAL
Imports Comstar.Modules.Common

Public Class FinancialYearBalanceBusinessObject

#Region "Declarations"

    Private saBO As New SystemActivityBusinessObject()
    Private FYBDO As New FinancialYearBalanceDataObject(Connections.GENERAL_LEDGER)

    Private _FromFiscalYearID As Long
    Private _ToFiscalYearID As Long
    Private _COAID As String
    Private _PreparedByID As String
    Private _PreparedDate As Date

#End Region

#Region "Property"

    Public Property FromFiscalYearID() As Long
        Get
            Return _FromFiscalYearID
        End Get
        Set(ByVal value As Long)
            _FromFiscalYearID = value
        End Set
    End Property

    Public Property ToFiscalYearID() As Long
        Get
            Return _ToFiscalYearID
        End Get
        Set(ByVal value As Long)
            _ToFiscalYearID = value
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

#End Region

#Region "Procedure"

    Public Function GetStartUpData() As Result
        Return FYBDO.GetStartUpData()
    End Function

    Public Function InsertRecord() As Result
        Dim params As New ArrayList
        Dim con As SqlConnection = FYBDO.GetConnection()
        Try
            params.Add(New SqlParameter("@From_Fiscal_Year_ID", Me.FromFiscalYearID))
            params.Add(New SqlParameter("@To_Fiscal_Year_ID", Me.ToFiscalYearID))
            params.Add(New SqlParameter("@COA_Head_ID", Me.COAID))
            params.Add(New SqlParameter("@UserID", Me.PreparedByID))
            params.Add(New SqlParameter("@EntryDate", Me.PreparedDate))

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()
            Dim rst As Result = FYBDO.InsertMasterRecord(params, trans)

            If rst.IsSuccessful Then
                trans.Commit()
                con.Close()
                Return rst
            Else
                trans.Rollback()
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

#End Region
End Class

