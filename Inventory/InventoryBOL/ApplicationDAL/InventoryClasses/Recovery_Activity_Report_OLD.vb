Imports System.Data
Imports System.Data.Sql
Imports System.Data.Sqlclient
Imports Microsoft.VisualBasic

Public Class Recovery_Activity_Report_OLD

#Region " Declaration "
    Private objDataBase As New clsSetup("SQLConnectionStringSurvey")
#End Region

#Region "Procedure"

    Public Function SelectRecord(ByVal _FromDate As String, ByVal _ToDate As String, ByVal _SqlWhere As String, ByVal _StartRowIndex As String, ByVal _PageSize As Integer) As DataSet
        Dim tempDataSet As New DataSet
        Try

            tempDataSet = objDataBase.QueryPartial("Select RAM.Recovery_Activity_ID 'ID', convert(varchar,RAM.Activity_Date,103) 'Activity Date', CP.CustomerName 'Customer', RAM.Master_Invoice_No 'Master Inv No.',RAM.Invoice_No 'Invoice No.', convert(varchar,RAM.Invoice_Date,103) 'Invoice Date', convert(varchar,RAM.Payment_Due_Date,103) 'Payment Due Date', convert(varchar,RAM.Expected_Payment_Date,103) 'Expected Payment Date', convert(varchar,RAM.Invoice_Amount,1) 'Invoice Amount', convert(varchar,RAM.Amount_Received,1) 'Amount Received', convert(varchar,RAM.Tax_Deduction_Amount,1) 'Tax Ded.',convert(varchar,RAM.Other_Deduction_Amount,1) 'Other Ded.',RAM.Cheque_No 'Cheque No.',convert(varchar,RAM.Cheque_Date,103) 'Cheque Date', convert(varchar,RAM.Cheque_Received_Date,103) 'Cheque Rec Date',RAM.Payment_Collection_Mode 'Pay Coll Mode', RAM.Invoice_Type 'Invoice Type', SISM.Invoice_Status_Name 'Invoice Status', RAM.Invoice_Submitted_By 'Invoice Submitted By', RAM.Invoice_Received_By 'Invoice Received By', RAM.Invoice_Confirmed_By 'Invoice Confirmed By', RAM.No_Of_Visit 'Visits', RAM.No_Of_PhoneCall 'Phone', RAM.No_Of_Email 'Email', RAM.No_Of_Fax 'Fax', RAM.Purpose_Of_Activity 'Purpose of Activity',(First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) 'Recovery Person', convert(varchar,RAM.Prepared_Date,103) 'Entry Date' FROM Recovery_Activity_Master RAM, Setup_Invoice_Status_Master SISM, FormAutomation.dbo.CustomerProfile CP,MasterSetup.dbo.setup_employee_personal_master SEPM Where RAM.Is_Active=1 and SEPM.User_ID=RAM.Prepared_By_ID and (RAM.Activity_Date between '" & _FromDate & "' And '" & _ToDate & "') and SISM.Invoice_Status_ID=RAM.Invoice_Status_ID " & _SqlWhere & " And CP.CustomerID=RAM.Customer_ID Order By RAM.Activity_Date Desc ; select count(*) from Recovery_Activity_Master RAM where (RAM.Activity_Date between '" & _FromDate & "' And '" & _ToDate & "') " & _SqlWhere & " order by 1 desc", _StartRowIndex, _PageSize, "Recovery_activity_master")
            'tempDataSet = objDataBase.QueryPartial("SELECT convert(varchar,Activity_Date,103) 'Act Date',(First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) 'Sales Person',CustomerName 'Customer', No_Of_Visit 'Visits',Visit_Purpose 'Purpose',No_Of_PhoneCall 'Phone', No_Of_Fax 'Fax',No_Of_Email 'Emails',No_Of_PO ' PO ',PO_Value,Activity_Summary 'Act Summmary',sm.Name 'Service',convert(varchar,Expected_Closing_Date,103) 'Closing Date',Info_Submitted 'Info Submitted',Requirements_Assessed 'Req Assessed',Presentation_Given 'Pres Given',Proposal_Submitted 'Prop Submitted',Demo_Held 'Demo',No_Of_Sites 'Sites',One_Time_Revenue 'One Time Rev',Annual_Revenue 'Ann Rev',Annual_Forecast 'Ann Forecast' FROM [formautomation].[dbo].[customerprofile] c, MASTERSETUP.dbo.setup_employee_personal_master u, sales_activity_master s Left Outer Join [inventoryautomation].[dbo].[setup_service_master] sm on s.Service_ID=sm.Service_ID where s.CustomerID = c.CustomerID and s.UserID= u.User_ID  and (Activity_Date between '" & _fdate(0) & "' And '" & _tdate(0) & "') " & _SqlWhere & " order by Activity_Date desc ; select count(*) from sales_activity_master s where (Activity_Date between '" & _fdate(0) & "' And '" & _tdate(0) & "') " & _SqlWhere & " order by 1 desc", ViewState("startRowIndex"), pageSize, "sales_activity_master")

            Return tempDataSet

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

    Public Function SelectRecoveryPersonRecord() As DataTable
        Dim tempDataTable As New DataTable
        Try
            tempDataTable = objDataBase.QueryTable("SELECT User_ID ,(First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name) Name FROM MASTERSETUP.dbo.setup_employee_personal_master where User_ID in (select distinct Prepared_By_ID from Sales_survey_automation.dbo.Recovery_Activity_Master) order by First_Name + ' ' + ISNULL(NULLIF(Middle_Name, '') + ' ', '') + '' + Last_Name")
            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region


End Class
