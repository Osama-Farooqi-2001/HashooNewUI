Imports System.Data
Imports System.Data.Sql
Imports System.Data.Sqlclient
Imports Microsoft.VisualBasic

Public Class Recovery_Activity_Master_OLD

#Region " Declaration "
    Private _CustomerID As Long
    Private _ActivityDate As Date
    Private _PurposeOfActivity As String
    Private _PreparedByID As String
    Private _PreparedDate As Date
    Private _NoOfVisit As Long
    Private _NoOfPhoneCall As Long
    Private _NoOfFax As Long
    Private _NoOfEmail As Long
    Private _InvoiceNo As String
    Private _InvoiceDate As Date
    Private _PaymentDueDate As Date
    Private _ExpectedPaymentDate As Date
    Private _InvoiceAmount As Decimal
    Private _AmountReceived As Decimal
    Private _TaxDeductionAmount As Decimal
    Private _OtherDeductionAmount As Decimal
    Private _InvoiceType As String
    Private _InvoiceStatusID As Long
    Private _InvoiceSubmittedBy As String
    Private _InvoiceReceivedBy As String
    Private _InvoiceConfirmedBy As String
    Private _IsActive As Byte
    Private _MasterInvoiceNo As String
    Private _ChequeNo As String
    Private _ChequeDate As String
    Private _ChequeReceivedDate As String
    Private _PaymentCollectionMode As String

    Private objDataBase As New clsSetup("SQLConnectionStringSurvey")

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

    Public Property ActivityDate() As Date
        Get
            Return _ActivityDate
        End Get
        Set(ByVal value As Date)
            _ActivityDate = value
        End Set
    End Property

    Public Property PurposeOfActivity() As String
        Get
            Return _PurposeOfActivity
        End Get
        Set(ByVal value As String)
            _PurposeOfActivity = value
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

    Public Property NoOfVisit() As Long
        Get
            Return _NoOfVisit
        End Get
        Set(ByVal value As Long)
            _NoOfVisit = value
        End Set
    End Property

    Public Property NoOfPhoneCall() As Long
        Get
            Return _NoOfPhoneCall
        End Get
        Set(ByVal value As Long)
            _NoOfPhoneCall = value
        End Set
    End Property

    Public Property NoOfFax() As Long
        Get
            Return _NoOfFax
        End Get
        Set(ByVal value As Long)
            _NoOfFax = value
        End Set
    End Property

    Public Property NoOfEmail() As Long
        Get
            Return _NoOfEmail
        End Get
        Set(ByVal value As Long)
            _NoOfEmail = value
        End Set
    End Property

    Public Property InvoiceNo() As String
        Get
            Return _InvoiceNo
        End Get
        Set(ByVal value As String)
            _InvoiceNo = value
        End Set
    End Property

    Public Property InvoiceDate() As Date
        Get
            Return _InvoiceDate
        End Get
        Set(ByVal value As Date)
            _InvoiceDate = value
        End Set
    End Property

    Public Property PaymentDueDate() As Date
        Get
            Return _PaymentDueDate
        End Get
        Set(ByVal value As Date)
            _PaymentDueDate = value
        End Set
    End Property

    Public Property ExpectedPaymentDate() As Date
        Get
            Return _ExpectedPaymentDate
        End Get
        Set(ByVal value As Date)
            _ExpectedPaymentDate = value
        End Set
    End Property

    Public Property InvoiceAmount() As Decimal
        Get
            Return _InvoiceAmount
        End Get
        Set(ByVal value As Decimal)
            _InvoiceAmount = value
        End Set
    End Property

    Public Property AmountReceived() As Decimal
        Get
            Return _AmountReceived
        End Get
        Set(ByVal value As Decimal)
            _AmountReceived = value
        End Set
    End Property

    Public Property TaxDeductionAmount() As Decimal
        Get
            Return _TaxDeductionAmount
        End Get
        Set(ByVal value As Decimal)
            _TaxDeductionAmount = value
        End Set
    End Property

    Public Property OtherDeductionAmount() As Decimal
        Get
            Return _OtherDeductionAmount
        End Get
        Set(ByVal value As Decimal)
            _OtherDeductionAmount = value
        End Set
    End Property

    Public Property InvoiceType() As String
        Get
            Return _InvoiceType
        End Get
        Set(ByVal value As String)
            _InvoiceType = value
        End Set
    End Property

    Public Property InvoiceStatusID() As Long
        Get
            Return _InvoiceStatusID
        End Get
        Set(ByVal value As Long)
            _InvoiceStatusID = value
        End Set
    End Property

    Public Property InvoiceSubmittedBy() As String
        Get
            Return _InvoiceSubmittedBy
        End Get
        Set(ByVal value As String)
            _InvoiceSubmittedBy = value
        End Set
    End Property

    Public Property InvoiceReceivedBy() As String
        Get
            Return _InvoiceReceivedBy
        End Get
        Set(ByVal value As String)
            _InvoiceReceivedBy = value
        End Set
    End Property

    Public Property InvoiceConfirmedBy() As String
        Get
            Return _InvoiceConfirmedBy
        End Get
        Set(ByVal value As String)
            _InvoiceConfirmedBy = value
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

    Public Property MasterInvoiceNo() As String
        Get
            Return _MasterInvoiceNo
        End Get
        Set(ByVal value As String)
            _MasterInvoiceNo = value
        End Set
    End Property

    Public Property ChequeNo() As String
        Get
            Return _ChequeNo
        End Get
        Set(ByVal value As String)
            _ChequeNo = value
        End Set
    End Property

    Public Property ChequeDate() As String
        Get
            Return _ChequeDate
        End Get
        Set(ByVal value As String)
            _ChequeDate = value
        End Set
    End Property

    Public Property ChequeReceivedDate() As String
        Get
            Return _ChequeReceivedDate
        End Get
        Set(ByVal value As String)
            _ChequeReceivedDate = value
        End Set
    End Property

    Public Property PaymentCollectionMode() As String
        Get
            Return _PaymentCollectionMode
        End Get
        Set(ByVal value As String)
            _PaymentCollectionMode = value
        End Set
    End Property

#End Region

#Region "Procedure"

    Public Function InsertRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Customer_ID", SqlDbType.BigInt).Value = CustomerID
            objCommand.Parameters.Add("@Activity_Date", SqlDbType.DateTime).Value = ActivityDate
            objCommand.Parameters.Add("@Purpose_Of_Activity", SqlDbType.Text).Value = PurposeOfActivity
            objCommand.Parameters.Add("@Prepared_By_ID", SqlDbType.VarChar).Value = PreparedByID
            objCommand.Parameters.Add("@Prepared_Date", SqlDbType.DateTime).Value = PreparedDate
            objCommand.Parameters.Add("@No_Of_Visit", SqlDbType.BigInt).Value = NoOfVisit
            objCommand.Parameters.Add("@No_Of_PhoneCall", SqlDbType.BigInt).Value = NoOfPhoneCall
            objCommand.Parameters.Add("@No_Of_Fax", SqlDbType.BigInt).Value = NoOfFax
            objCommand.Parameters.Add("@No_Of_Email", SqlDbType.BigInt).Value = NoOfEmail
            objCommand.Parameters.Add("@Invoice_No", SqlDbType.VarChar).Value = InvoiceNo
            objCommand.Parameters.Add("@Invoice_Date", SqlDbType.DateTime).Value = InvoiceDate
            objCommand.Parameters.Add("@Payment_Due_Date", SqlDbType.DateTime).Value = PaymentDueDate
            objCommand.Parameters.Add("@Expected_Payment_Date", SqlDbType.DateTime).Value = ExpectedPaymentDate
            objCommand.Parameters.Add("@Invoice_Amount", SqlDbType.Money).Value = InvoiceAmount
            objCommand.Parameters.Add("@Amount_Received", SqlDbType.Money).Value = AmountReceived
            objCommand.Parameters.Add("@Tax_Deduction_Amount", SqlDbType.Money).Value = TaxDeductionAmount
            objCommand.Parameters.Add("@Other_Deduction_Amount", SqlDbType.Money).Value = OtherDeductionAmount
            objCommand.Parameters.Add("@Invoice_Type", SqlDbType.VarChar).Value = InvoiceType
            objCommand.Parameters.Add("@Invoice_Status_ID", SqlDbType.BigInt).Value = InvoiceStatusID
            objCommand.Parameters.Add("@Invoice_Submitted_By", SqlDbType.VarChar).Value = InvoiceSubmittedBy
            objCommand.Parameters.Add("@Invoice_Received_By", SqlDbType.VarChar).Value = InvoiceReceivedBy
            objCommand.Parameters.Add("@Invoice_Confirmed_By", SqlDbType.VarChar).Value = InvoiceConfirmedBy
            objCommand.Parameters.Add("@Is_Active", SqlDbType.TinyInt).Value = IsActive
            objCommand.Parameters.Add("@Master_Invoice_No", SqlDbType.VarChar).Value = MasterInvoiceNo
            objCommand.Parameters.Add("@Cheque_No", SqlDbType.VarChar).Value = ChequeNo
            objCommand.Parameters.Add("@Cheque_Date", SqlDbType.DateTime).Value = IIf(ChequeDate = "", System.Data.SqlTypes.SqlDateTime.Null, ChequeDate)
            objCommand.Parameters.Add("@Cheque_Received_Date", SqlDbType.DateTime).Value = IIf(ChequeReceivedDate = "", System.Data.SqlTypes.SqlDateTime.Null, ChequeReceivedDate)
            objCommand.Parameters.Add("@Payment_Collection_Mode", SqlDbType.VarChar).Value = PaymentCollectionMode

            _RetVal = objDataBase.ExecuteNonQuery("SP_Recovery_Activity_Master_Insert", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectRecord(ByVal _CustomerID As Long, ByVal _MasterInvoiceNo As String, ByVal _InvoiceNo As String) As DataTable
        Dim tempDataTable As New DataTable
        Dim _SqlWhere As String
        Try
            If _CustomerID > 0 Then _SqlWhere = " And RAM.Customer_ID=" & _CustomerID
            If _MasterInvoiceNo.Trim.Length > 0 Then _SqlWhere = _SqlWhere & " And RAM.Master_Invoice_No='" & _MasterInvoiceNo & "'"
            If _InvoiceNo.Trim.Length > 0 Then _SqlWhere = _SqlWhere & " And RAM.Invoice_No='" & _InvoiceNo & "'"

            tempDataTable = objDataBase.QueryTable("Select RAM.Recovery_Activity_ID, convert(varchar,RAM.Activity_Date,103) 'Activity_Date', RAM.Customer_ID,CP.CustomerName,RAM.Master_Invoice_No, RAM.Invoice_No, convert(varchar,RAM.Invoice_Date,103) 'Invoice_Date', convert(varchar,RAM.Payment_Due_Date,103) 'Payment_Due_Date', convert(varchar,RAM.Expected_Payment_Date,103) 'Expected_Payment_Date', Convert(varchar,RAM.Invoice_Amount) Invoice_Amount, Convert(varchar,RAM.Amount_Received) Amount_Received, Convert(varchar,RAM.Tax_Deduction_Amount) Tax_Deduction_Amount, Convert(varchar,RAM.Other_Deduction_Amount) Other_Deduction_Amount,RAM.Cheque_No,convert(varchar,RAM.Cheque_Date,103) 'Cheque_Date',convert(varchar,RAM.Cheque_Received_Date,103) 'Cheque_Rec_Date',RAM.Payment_Collection_Mode, RAM.Invoice_Type, RAM.Invoice_Status_ID, RAM.Invoice_Submitted_By, RAM.Invoice_Received_By, RAM.Invoice_Confirmed_By,RAM.Purpose_Of_Activity, RAM.No_Of_Visit, RAM.No_Of_PhoneCall, RAM.No_Of_Email, RAM.No_Of_Fax,RAM.Prepared_By_ID, convert(varchar,RAM.Prepared_Date,103) 'Prepared_Date' FROM Recovery_Activity_Master RAM, FormAutomation.dbo.CustomerProfile CP Where RAM.Is_Active=1 " & _SqlWhere & " And CP.CustomerID=RAM.Customer_ID Order By RAM.Activity_Date Desc")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectInvoiceStatusRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select Invoice_Status_ID,Invoice_Status_Name from Setup_Invoice_Status_Master order by 2")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectCustomerRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select CustomerID,CustomerName from formautomation.dbo.customerprofile where IsActive=1 order by 2")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region

End Class
