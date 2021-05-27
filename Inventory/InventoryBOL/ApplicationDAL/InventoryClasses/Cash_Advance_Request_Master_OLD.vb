Imports System.Data
Imports System.Data.Sql
Imports System.Data.Sqlclient
Imports Microsoft.VisualBasic
Imports Comstar.Modules.Common
Public Class Cash_Advance_Request_Master_OLD

#Region " Declaration "
    Private _TransactionID As String
    Private _TransactionDate As Date
    Private _RequiredDate As Date
    Private _RequiredAmount As Long
    Private _ExpenseTypeID As Long
    Private _SourceRefNo As String
    Private _ExternalRefNo As Long
    Private _Description As String
    Private _Purpose As String
    Private _OutstandingAmount As Long
    Private _PaymentDate As Date
    Private _ChequeNo As String
    Private _CreatedAccountNo As String
    Private _CreatedComment As String
    Private _CashOwnedByID As String
    Private _Approved1ByID As String
    Private _Approved1Date As Date
    Private _Approved1AccountNo As String
    Private _Approved1PaidAmount As Long
    Private _Approved1Comment As String
    Private _Approved2ByID As String
    Private _Approved2Date As Date
    Private _Approved2Comment As String
    Private _Approved3ByID As String
    Private _Approved3Date As Date
    Private _Approved3Comment As String
    Private _Approved4ByID As String
    Private _Approved4Date As Date
    Private _Approved4Comment As String
    Private _Approved5ByID As String
    Private _Approved5Date As Date
    Private _Approved5Comment As String
    Private _Approved6ByID As String
    Private _Approved6Date As Date
    Private _Approved6Comment As String
    Private _Approved7ByID As String
    Private _Approved7Date As Date
    Private _Approved7Comment As String
    Private _ReceivedByID As String
    Private _ReceivedDate As Date
    Private _ReceivedComment As String
    Private _SendingReason As String

    'Same in All Setups
    Private _CreatedByID As String
    Private _CreatedDate As Date
    Private _ModifiedByID As String
    Private _ModifiedDate As Date
    Private _IsActive As Byte

    Private objDataBase As New clsSetup(Connections.SALES_SURVEY)

#End Region

#Region "Property"

    Public Property TransactionID() As String
        Get
            Return _TransactionID
        End Get
        Set(ByVal value As String)
            _TransactionID = value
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

    Public Property RequiredDate() As Date
        Get
            Return _RequiredDate
        End Get
        Set(ByVal value As Date)
            _RequiredDate = value
        End Set
    End Property

    Public Property RequiredAmount() As Long
        Get
            Return _RequiredAmount
        End Get
        Set(ByVal value As Long)
            _RequiredAmount = value
        End Set
    End Property

    Public Property ExpenseTypeID() As Long
        Get
            Return _ExpenseTypeID
        End Get
        Set(ByVal value As Long)
            _ExpenseTypeID = value
        End Set
    End Property

    Public Property SourceRefNo() As String
        Get
            Return _SourceRefNo
        End Get
        Set(ByVal value As String)
            _SourceRefNo = value
        End Set
    End Property

    Public Property ExternalRefNo() As Long
        Get
            Return _ExternalRefNo
        End Get
        Set(ByVal value As Long)
            _ExternalRefNo = value
        End Set
    End Property

    Public Property Description() As String
        Get
            Return _Description
        End Get
        Set(ByVal value As String)
            _Description = value
        End Set
    End Property

    Public Property Purpose() As String
        Get
            Return _Purpose
        End Get
        Set(ByVal value As String)
            _Purpose = value
        End Set
    End Property

    Public Property PaymentDate() As Date
        Get
            Return _PaymentDate
        End Get
        Set(ByVal value As Date)
            _PaymentDate = value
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

    Public Property OutstandingAmount() As Long
        Get
            Return _OutstandingAmount
        End Get
        Set(ByVal value As Long)
            _OutstandingAmount = value
        End Set
    End Property

    Public Property SendingReason() As String
        Get
            Return _SendingReason
        End Get
        Set(ByVal value As String)
            _SendingReason = value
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

    Public Property CreatedAccountNo() As String
        Get
            Return _CreatedAccountNo
        End Get
        Set(ByVal value As String)
            _CreatedAccountNo = value
        End Set
    End Property

    Public Property CreatedComment() As String
        Get
            Return _CreatedComment
        End Get
        Set(ByVal value As String)
            _CreatedComment = value
        End Set
    End Property

    Public Property CashOwnedByID() As String
        Get
            Return _CashOwnedByID
        End Get
        Set(ByVal value As String)
            _CashOwnedByID = value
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

    Public Property Approved1AccountNo() As String
        Get
            Return _Approved1AccountNo
        End Get
        Set(ByVal value As String)
            _Approved1AccountNo = value
        End Set
    End Property

    Public Property Approved1PaidAmount() As Long
        Get
            Return _Approved1PaidAmount
        End Get
        Set(ByVal value As Long)
            _Approved1PaidAmount = value
        End Set
    End Property

    Public Property Approved1Comment() As String
        Get
            Return _Approved1Comment
        End Get
        Set(ByVal value As String)
            _Approved1Comment = value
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

    Public Property Approved2Comment() As String
        Get
            Return _Approved2Comment
        End Get
        Set(ByVal value As String)
            _Approved2Comment = value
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

    Public Property Approved3Comment() As String
        Get
            Return _Approved3Comment
        End Get
        Set(ByVal value As String)
            _Approved3Comment = value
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

    Public Property Approved4Comment() As String
        Get
            Return _Approved4Comment
        End Get
        Set(ByVal value As String)
            _Approved4Comment = value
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

    Public Property Approved5Comment() As String
        Get
            Return _Approved5Comment
        End Get
        Set(ByVal value As String)
            _Approved5Comment = value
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

    Public Property Approved6Comment() As String
        Get
            Return _Approved6Comment
        End Get
        Set(ByVal value As String)
            _Approved6Comment = value
        End Set
    End Property

    Public Property Approved7ByID() As String
        Get
            Return _Approved7ByID
        End Get
        Set(ByVal value As String)
            _Approved7ByID = value
        End Set
    End Property

    Public Property Approved7Date() As Date
        Get
            Return _Approved7Date
        End Get
        Set(ByVal value As Date)
            _Approved7Date = value
        End Set
    End Property

    Public Property Approved7Comment() As String
        Get
            Return _Approved7Comment
        End Get
        Set(ByVal value As String)
            _Approved7Comment = value
        End Set
    End Property

    Public Property ReceivedByID() As String
        Get
            Return _ReceivedByID
        End Get
        Set(ByVal value As String)
            _ReceivedByID = value
        End Set
    End Property

    Public Property ReceivedDate() As Date
        Get
            Return _ReceivedDate
        End Get
        Set(ByVal value As Date)
            _ReceivedDate = value
        End Set
    End Property

    Public Property ReceivedComment() As String
        Get
            Return _ReceivedComment
        End Get
        Set(ByVal value As String)
            _ReceivedComment = value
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
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = TransactionID
            objCommand.Parameters.Add("@Transaction_Date", SqlDbType.DateTime).Value = TransactionDate
            objCommand.Parameters.Add("@Required_Date", SqlDbType.DateTime).Value = RequiredDate
            objCommand.Parameters.Add("@Required_Amount", SqlDbType.BigInt).Value = RequiredAmount
            objCommand.Parameters.Add("@Expense_Type_ID", SqlDbType.BigInt).Value = ExpenseTypeID
            objCommand.Parameters.Add("@Source_Ref_No", SqlDbType.VarChar).Value = SourceRefNo
            objCommand.Parameters.Add("@External_Ref_No", SqlDbType.BigInt).Value = ExternalRefNo
            objCommand.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description
            objCommand.Parameters.Add("@Purpose", SqlDbType.VarChar).Value = Purpose
            objCommand.Parameters.Add("@Outstanding_Amount", SqlDbType.BigInt).Value = OutstandingAmount
            objCommand.Parameters.Add("@Payment_Date", SqlDbType.DateTime).Value = PaymentDate
            objCommand.Parameters.Add("@Sending_Reason", SqlDbType.VarChar).Value = SendingReason
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = CreatedByID
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = CreatedDate
            objCommand.Parameters.Add("@Created_Account_No", SqlDbType.VarChar).Value = CreatedAccountNo
            objCommand.Parameters.Add("@Created_Comment", SqlDbType.NText).Value = CreatedComment
            objCommand.Parameters.Add("@Cash_Owned_By_ID", SqlDbType.VarChar).Value = CashOwnedByID
            objCommand.Parameters.Add("@Approved1_By_ID", SqlDbType.VarChar).Value = Approved1ByID
            objCommand.Parameters.Add("@Approved1_Date", SqlDbType.DateTime).Value = Approved1Date
            objCommand.Parameters.Add("@Approved1_Account_No", SqlDbType.VarChar).Value = Approved1AccountNo
            objCommand.Parameters.Add("@Approved1_Paid_Amount", SqlDbType.BigInt).Value = Approved1PaidAmount
            objCommand.Parameters.Add("@Approved1_Comment", SqlDbType.NText).Value = Approved1Comment
            objCommand.Parameters.Add("@Approved2_By_ID", SqlDbType.VarChar).Value = Approved2ByID
            objCommand.Parameters.Add("@Approved2_Date", SqlDbType.DateTime).Value = Approved2Date
            objCommand.Parameters.Add("@Approved2_Comment", SqlDbType.NText).Value = Approved2Comment
            objCommand.Parameters.Add("@Approved3_By_ID", SqlDbType.VarChar).Value = Approved3ByID
            objCommand.Parameters.Add("@Approved3_Date", SqlDbType.DateTime).Value = Approved3Date
            objCommand.Parameters.Add("@Approved3_Comment", SqlDbType.NText).Value = Approved3Comment
            objCommand.Parameters.Add("@Approved4_By_ID", SqlDbType.VarChar).Value = Approved4ByID
            objCommand.Parameters.Add("@Approved4_Date", SqlDbType.DateTime).Value = Approved4Date
            objCommand.Parameters.Add("@Approved4_Comment", SqlDbType.NText).Value = Approved4Comment
            objCommand.Parameters.Add("@Approved5_By_ID", SqlDbType.VarChar).Value = Approved5ByID
            objCommand.Parameters.Add("@Approved5_Date", SqlDbType.DateTime).Value = Approved5Date
            objCommand.Parameters.Add("@Approved5_Comment", SqlDbType.NText).Value = Approved5Comment
            objCommand.Parameters.Add("@Approved6_By_ID", SqlDbType.VarChar).Value = Approved6ByID
            objCommand.Parameters.Add("@Approved6_Date", SqlDbType.DateTime).Value = Approved6Date
            objCommand.Parameters.Add("@Approved6_Comment", SqlDbType.NText).Value = Approved6Comment
            objCommand.Parameters.Add("@Is_Active", SqlDbType.TinyInt).Value = IsActive
            _RetVal = objDataBase.ExecuteNonQuery("sp_cash_advance_request_master_insert", objCommand)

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
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = TransactionID
            objCommand.Parameters.Add("@Required_Date", SqlDbType.DateTime).Value = RequiredDate
            objCommand.Parameters.Add("@Required_Amount", SqlDbType.BigInt).Value = RequiredAmount
            objCommand.Parameters.Add("@Expense_Type_ID", SqlDbType.BigInt).Value = ExpenseTypeID
            objCommand.Parameters.Add("@Source_Ref_No", SqlDbType.VarChar).Value = SourceRefNo
            objCommand.Parameters.Add("@External_Ref_No", SqlDbType.BigInt).Value = ExternalRefNo
            objCommand.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description
            objCommand.Parameters.Add("@Purpose", SqlDbType.VarChar).Value = Purpose
            objCommand.Parameters.Add("@Outstanding_Amount", SqlDbType.BigInt).Value = OutstandingAmount
            objCommand.Parameters.Add("@Payment_Date", SqlDbType.DateTime).Value = PaymentDate
            objCommand.Parameters.Add("@Cheque_No", SqlDbType.VarChar).Value = ChequeNo
            objCommand.Parameters.Add("@Sending_Reason", SqlDbType.VarChar).Value = SendingReason
            objCommand.Parameters.Add("@Created_Account_No", SqlDbType.VarChar).Value = CreatedAccountNo
            objCommand.Parameters.Add("@Created_Comment", SqlDbType.NText).Value = CreatedComment
            objCommand.Parameters.Add("@Cash_Owned_By_ID", SqlDbType.VarChar).Value = CashOwnedByID
            objCommand.Parameters.Add("@Approved1_By_ID", SqlDbType.VarChar).Value = Approved1ByID
            objCommand.Parameters.Add("@Approved1_Date", SqlDbType.DateTime).Value = Approved1Date
            objCommand.Parameters.Add("@Approved1_Account_No", SqlDbType.VarChar).Value = Approved1AccountNo
            objCommand.Parameters.Add("@Approved1_Paid_Amount", SqlDbType.BigInt).Value = Approved1PaidAmount
            objCommand.Parameters.Add("@Approved1_Comment", SqlDbType.NText).Value = Approved1Comment
            objCommand.Parameters.Add("@Approved2_By_ID", SqlDbType.VarChar).Value = Approved2ByID
            objCommand.Parameters.Add("@Approved2_Date", SqlDbType.DateTime).Value = Approved2Date
            objCommand.Parameters.Add("@Approved2_Comment", SqlDbType.NText).Value = Approved2Comment
            objCommand.Parameters.Add("@Approved3_By_ID", SqlDbType.VarChar).Value = Approved3ByID
            objCommand.Parameters.Add("@Approved3_Date", SqlDbType.DateTime).Value = Approved3Date
            objCommand.Parameters.Add("@Approved3_Comment", SqlDbType.NText).Value = Approved3Comment
            objCommand.Parameters.Add("@Approved4_By_ID", SqlDbType.VarChar).Value = Approved4ByID
            objCommand.Parameters.Add("@Approved4_Date", SqlDbType.DateTime).Value = Approved4Date
            objCommand.Parameters.Add("@Approved4_Comment", SqlDbType.NText).Value = Approved4Comment
            objCommand.Parameters.Add("@Approved5_By_ID", SqlDbType.VarChar).Value = Approved5ByID
            objCommand.Parameters.Add("@Approved5_Date", SqlDbType.DateTime).Value = Approved5Date
            objCommand.Parameters.Add("@Approved5_Comment", SqlDbType.NText).Value = Approved5Comment
            objCommand.Parameters.Add("@Approved6_By_ID", SqlDbType.VarChar).Value = Approved6ByID
            objCommand.Parameters.Add("@Approved6_Date", SqlDbType.DateTime).Value = Approved6Date
            objCommand.Parameters.Add("@Approved6_Comment", SqlDbType.NText).Value = Approved6Comment
            objCommand.Parameters.Add("@Approved7_By_ID", SqlDbType.VarChar).Value = Approved7ByID
            objCommand.Parameters.Add("@Approved7_Date", SqlDbType.DateTime).Value = Approved7Date
            objCommand.Parameters.Add("@Approved7_Comment", SqlDbType.NText).Value = Approved7Comment
            objCommand.Parameters.Add("@Received_By_ID", SqlDbType.VarChar).Value = ReceivedByID
            objCommand.Parameters.Add("@Received_Date", SqlDbType.DateTime).Value = ReceivedDate
            objCommand.Parameters.Add("@Received_Comment", SqlDbType.NText).Value = ReceivedComment
            objCommand.Parameters.Add("@Is_Active", SqlDbType.TinyInt).Value = IsActive
            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = ModifiedByID
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = ModifiedDate

            _RetVal = objDataBase.ExecuteNonQuery("sp_cash_advance_request_master_update", objCommand)
            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function SelectRecord(ByVal _TransactionID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select CARM.Transaction_ID,CARM.Transaction_Date,CARM.Required_Date ,CARM.Required_Amount,CARM.Expense_Type_ID,CARM.Source_Ref_No,CARM.External_Ref_No,CARM.Description,CARM.Purpose,CARM.Outstanding_Amount,CARM.Payment_Date,CARM.Cheque_No,CARM.Created_By_ID,(SEPM.First_Name + ' ' + ISNULL(NULLIF(SEPM.Middle_Name, '') + ' ', '') + '' + SEPM.Last_Name) 'Created_By_Name',CARM.Created_Date,CARM.Created_Account_No,CARM.Cash_Owned_By_ID,(SEPM1.First_Name + ' ' + ISNULL(NULLIF(SEPM1.Middle_Name, '') + ' ', '') + '' + SEPM1.Last_Name) 'Cash_Owned_By_Name',CARM.Created_Comment,CARM.Approved1_By_ID,Approved1_Date,Approved1_Account_No,Approved1_Paid_Amount,Approved1_Comment,Approved2_By_ID,Approved2_Date,Approved2_Comment,Approved3_By_ID,Approved3_Date,Approved3_Comment,Approved4_By_ID,Approved4_Date,Approved4_Comment,Approved5_By_ID,Approved5_Date,Approved5_Comment,Approved6_By_ID,Approved6_Date,Approved6_Comment,Approved7_By_ID,Approved7_Date,Approved7_Comment,Received_By_ID,Received_Date,Received_Comment,(CASE WHEN CARM.Is_Active = 1 THEN 'Yes' ELSE 'No' END) 'Is_Active',Sending_Reason,SUAD.Sent_To from Setup_employee_personal_master SEPM, Setup_employee_personal_master SEPM1, setup_user_activity_detail SUAD, cash_advance_request_master CARM Where CARM.Created_By_ID=SEPM.User_ID And CARM.Cash_Owned_By_ID=SEPM1.User_ID And SUAD.Transaction_ID=CARM.Transaction_ID And SUAD.Form_ID=16 And SUAD.Activity_Date = (select max(Activity_Date) from setup_user_activity_detail where Form_ID=16 and Transaction_ID=CARM.Transaction_ID) And CARM.Transaction_ID ='" & _TransactionID & "'")
            'tempDataTable = objDataBase.QueryTable("select CARM.Transaction_ID,CARM.Transaction_Date,CARM.Required_Date ,CARM.Required_Amount,CARM.Expense_Type_ID,CARM.Source_Ref_No,CARM.External_Ref_No,CP.CustomerName,CARM.Description,CARM.Purpose,CARM.Outstanding_Amount,CARM.Payment_Date,CARM.Created_By_ID,(SEPM.First_Name +' '+SEPM.Last_Name) 'Created_By_Name',CARM.Created_Date,CARM.Created_Account_No,CARM.Created_Comment,CARM.Approved1_By_ID,Approved1_Date,Approved1_Account_No,Approved1_Paid_Amount,Approved1_Comment,Approved2_By_ID,Approved2_Date,Approved2_Comment,Approved3_By_ID,Approved3_Date,Approved3_Comment,Approved4_By_ID,Approved4_Date,Approved4_Comment,Approved5_By_ID,Approved5_Date,Approved5_Comment,Approved6_By_ID,Approved6_Date,Approved6_Comment,Approved7_By_ID,Approved7_Date,Approved7_Comment,Received_By_ID,Received_Date,Received_Comment,(CASE WHEN CARM.Is_Active = 1 THEN 'Yes' ELSE 'No' END) 'Is_Active',Sending_Reason,SUAD.Sent_To from mastersetup.dbo.Setup_employee_personal_master SEPM, setup_user_activity_detail SUAD, cash_advance_request_master CARM Left Outer Join FormAutomation.dbo.CustomerProfile CP on CP.CustomerID=CARM.External_Ref_No Where CARM.Created_By_ID=SEPM.User_ID And SUAD.Transaction_ID=CARM.Transaction_ID And SUAD.Form_ID=16 And SUAD.Activity_Date = (select max(Activity_Date) from setup_user_activity_detail where Form_ID=16 and Transaction_ID=CARM.Transaction_ID) And CARM.Transaction_ID ='" & _TransactionID & "'")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectPendingRecord(ByVal _CashOwnedID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("SELECT Transaction_ID FROM Cash_Advance_Request_Master WHERE (Cash_Owned_By_ID = '" & _CashOwnedID & "') AND (Approved7_By_ID NOT IN ('')) AND (Received_By_ID = '')")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectEmergencyAmountLimitRecord(ByVal _UserID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select CARM2.Required_Amount 'Amount_Limit' from cash_advance_request_master CARM2 where CARM2.Expense_Type_ID in (select Expense_Type_ID from setup_CAR_expense_type_master where Expense_Type_Name='Emergency Fund') And CARM2.Transaction_ID = (select max(Transaction_ID) from cash_advance_request_master where Cash_Owned_By_ID=CARM2.Cash_Owned_By_ID and Expense_Type_ID=CARM2.Expense_Type_ID) And CARM2.Cash_Owned_By_ID='" & _UserID & "'")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectEmergencyAmountPaidRecord(ByVal _UserID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("Select Sum(CARM.Approved1_Paid_Amount) 'Paid_Amount'  from cash_advance_request_master CARM where CARM.Approved1_By_ID='" & _UserID & "' And CARM.Approved7_By_ID In ('')")

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectExpenseTypeRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select Expense_Type_ID,Expense_Type_Name from Setup_CAR_Expense_Type_Master where Is_Active=1 order by 1")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectSendToRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select (First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) User_Name, Lower(User_ID) 'User_ID' from MASTERSETUP.dbo.setup_employee_personal_master where User_ID in (Select distinct User_ID from [sales_survey_automation].[dbo].[setup_assign_user_group] where Group_ID in (Select distinct Group_ID from [sales_survey_automation].[dbo].[setup_group_detail] where Group_Type_ID in (6,7,8,9,10,11,12) And Form_ID = (select Form_ID from [sales_survey_automation].[dbo].[setup_form_master] where Name='CashAdvanceRequest.aspx'))) order by 1")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectPHFRecord(ByVal _PHFID As String, ByVal _TransactionID As String) As DataTable
        Dim tempDataTable As New DataTable
        Dim _sqlWhere As String = ""
        Try
            If _TransactionID <> "" Then
                _sqlWhere = " And CARM.Transaction_ID <> '" & _TransactionID & "'"
            End If

            tempDataTable = objDataBase.QueryTable("select CP.CustomerID ID,CP.CustomerName Name, Case When P.Expense_Amount Is Null Then 0 Else P.Expense_Amount End 'Expense_Amount', Case When SUM(CARM.Required_Amount) Is Null Then 0 Else SUM(CARM.Required_Amount) End 'Required_Amount' from FormAutomation.dbo.CustomerProfile CP, FormAutomation.dbo.PHFormNSG1 P Left Outer Join sales_survey_automation.dbo.Cash_Advance_Request_Master CARM On CARM.Source_Ref_No=convert(varchar,P.PHFID) and CARM.Is_Active=1 " & _sqlWhere & " Where CP.CustomerName=P.CustomerName And P.PHFID='" & _PHFID & "' AND P.Status NOT IN ('Cancelled') AND (P.ApprovedBy7 NOT IN ('') OR P.ApprovedBy8 NOT IN ('')) Group By CP.CustomerID,CP.CustomerName,P.Expense_Amount")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectSurveyRequestRecord(ByVal _SRID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select CustomerID ID,CustomerName Name from FormAutomation.dbo.CustomerProfile where (CustomerID IN (select Customer_ID from sales_survey_automation.dbo.survey_request_master SRM where SRM.Transaction_ID='" & _SRID & "' AND SRM.ActiveYN='Yes' AND SRM.Receive_ID NOT IN ('')))")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectAMRRecord(ByVal _AMRID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select LocationName Name from FormAutomation.dbo.amrform1 where (RequestID='" & _AMRID & "' AND Status NOT IN ('Cancelled'))")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectTransactionIDRecord() As String
        Dim tempDataTable As New DataTable
        Dim _strYear As String
        Try
            'get FiscalYear
            tempDataTable = objDataBase.QueryTable("Select (Max(Right(Year(Start_Date), 2))+ Right(Year(Max(End_Date)), 2)) Year From SETUP_FINANCIAL_YEAR_MASTER")
            _strYear = tempDataTable.Rows(0)(0)

            'generate Transaction ID
            ' tempDataTable = objDataBase.QueryTable("Select SUBSTRING(CONVERT(VARCHAR,10001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,8,4)) END)),2,4) Transaction_ID From Cash_Advance_Request_Master where SUBSTRING(Transaction_ID, 4, 4) ='" & _strYear & "'")
            tempDataTable = objDataBase.QueryTable("Select SUBSTRING(CONVERT(VARCHAR,100001+(CASE WHEN MAX(Transaction_ID) IS NULL THEN 0 ELSE MAX(SUBSTRING(Transaction_ID,8,5)) END)),2,5) Transaction_ID From Cash_Advance_Request_Master where SUBSTRING(Transaction_ID, 4, 4) ='" & _strYear & "'")
            _strYear = "CAR" & _strYear & tempDataTable.Rows(0)(0)

            Return _strYear

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectEmployeeRecord(ByVal _UserID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("select (First_Name + ' ' + ISNULL(NULLIF (Middle_Name, '') + ' ', '') + '' + Last_Name) User_Name, SBBD.Account_No from mastersetup.dbo.setup_employee_personal_master SEPM  Left Outer Join GeneralLedger.dbo.Setup_Bank_Branch_Detail SBBD On SBBD.Account_Holder_ID=SEPM.Employee_ID Where SEPM.User_ID='" & _UserID & "'")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function SelectAllEmployeeRecord(ByVal _UserID As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            ' only Reportees should be display; can be done after entries in Emp_Company_Setup
            'select User_ID,First_Name+' '+Last_Name 'Employee_Name' from mastersetup.dbo.setup_employee_personal_master where Employee_ID IN (select distinct E1.Employee_ID from mastersetup.dbo.setup_employee_company_master E1,mastersetup.dbo.setup_employee_company_master E2 where E1.Root_Employee_ID=E2.Employee_ID or E1.Employee_ID=E2.Employee_ID and E2.Root_Employee_ID= (select Employee_ID from mastersetup.dbo.setup_employee_personal_master where User_ID='"& _UserID &"'"))
            'tempDataTable = objDataBase.QueryTable("select User_ID,(First_Name+' '+Last_Name+ '-'+SECM.Designation) User_Name from mastersetup.dbo.setup_employee_personal_master SEPM,mastersetup.dbo.setup_employee_company_master SECM where SEPM.Employee_ID=SECM.Employee_ID And IsActive=1 And SECM.Employee_Company_ID in (Select Employee_Company_ID from Setup_Employee_company_master group by Employee_ID) order by 2")

            tempDataTable = objDataBase.QueryTable("SELECT SEPM.User_ID,SEPM.First_Name + ' ' + ISNULL(NULLIF(SEPM.Middle_Name, '') + ' ', '') + '' + SEPM.Last_Name + ' - ' + SECM.Designation + ' - ' + SCM.City_Name AS User_Name FROM inventoryautomation.dbo.setup_city_master SCM, mastersetup.dbo.SETUP_DEPARTMENT_DETAIL SDD, mastersetup.dbo.SETUP_EMPLOYEE_PERSONAL_MASTER SEPM, mastersetup.dbo.SETUP_EMPLOYEE_COMPANY_MASTER SECM,mastersetup.dbo.SETUP_BRANCH_MASTER SBM  Where SEPM.IsActive = 1 And SEPM.Employee_ID = SECM.Employee_ID And SDD.Department_Detail_ID = SECM.Department_Detail_ID And SDD.Branch_ID = SBM.Branch_ID And SCM.City_ID = SBM.City_ID And SECM.Effective_Date IN (SELECT MAX(Effective_Date) FROM mastersetup.dbo.SETUP_EMPLOYEE_COMPANY_MASTER WHERE Employee_ID = SECM.Employee_ID GROUP BY Employee_ID) ORDER BY SEPM.First_Name, SEPM.Middle_Name,SEPM.Last_Name")

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region

End Class
