Imports Microsoft.VisualBasic
Imports System.Data
Imports System.Data.Sql
Imports System.Data.SqlClient

Public Class Customer_List_Report_OLD

#Region "Declaration"
    Private objDataBase As New clsSetup("SQLSetupConnectionString")
#End Region

#Region "Procedure"

    Public Function SelectCustomerCategoryRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.QueryTable("select Customer_Category_ID,Customer_Category_Name,Customer_Category_Description ,(CASE WHEN IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_Customer_Category_Master order by 2")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectCustomerRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            If _strFilter.Trim.Length > 0 Then
                _strFilter = " Where SCM.CustomerName Like '" & _strFilter & "%'"
                tempDataTable = objDataBase.QueryTable("select CustomerID 'Customer_ID',CustomerName 'Customer_Name',Abbreviation,ContactPerson 'Contact_Person1',Designation,Backup_Contact 'Contact_Person2',Address 'Address1',Address2,SCIM.City_Name,Phone 'Phone_No',Mobile_No,Fax 'Fax_No',Postal_Code,Email,URL,Sales_Tax_No,NTR_No,BusinessNature 'Business_Nature', Customer_Type,Status,Customer_Nature,SCCM.Customer_Category_Name,(CASE WHEN SCM.IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive' from FormAutomation.dbo.CustomerProfile SCM LEFT OUTER JOIN InventoryAutomation.dbo.Setup_City_Master SCIM ON SCM.City_ID=SCIM.City_ID LEFT OUTER JOIN MasterSetup.dbo.Setup_Customer_Category_Master SCCM On SCM.Customer_Category_ID=SCCM.Customer_Category_ID " & _strFilter & " order by Customer_Name")
            End If

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region

End Class
