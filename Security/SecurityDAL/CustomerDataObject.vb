Imports System.Data.SqlClient
Imports Modules.Common


Public Class CustomerDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function InsertRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@Customer_Name", SqlDbType.VarChar).Value = data(0)
            objCommand.Parameters.Add("@Contact_Person1", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Abbreviation", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Contact_Person2", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Designation", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = data(6)
            objCommand.Parameters.Add("@City_ID", SqlDbType.BigInt).Value = data(7)
            objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = data(8)
            objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = data(9)
            objCommand.Parameters.Add("@Fax_No", SqlDbType.VarChar).Value = data(10)
            objCommand.Parameters.Add("@Postal_Code", SqlDbType.VarChar).Value = data(11)
            objCommand.Parameters.Add("@Email", SqlDbType.VarChar).Value = data(12)
            objCommand.Parameters.Add("@URL", SqlDbType.VarChar).Value = data(13)
            objCommand.Parameters.Add("@Business_Nature", SqlDbType.VarChar).Value = data(14)
            objCommand.Parameters.Add("@Sales_Tax_No", SqlDbType.VarChar).Value = data(15)
            objCommand.Parameters.Add("@NTR_No", SqlDbType.VarChar).Value = data(16)
            objCommand.Parameters.Add("@Customer_Type", SqlDbType.VarChar).Value = data(17)
            objCommand.Parameters.Add("@Customer_Nature", SqlDbType.VarChar).Value = data(18)
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = data(19)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(20)
            objCommand.Parameters.Add("@Customer_Category_ID", SqlDbType.BigInt).Value = data(21)
            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(22)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(23)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(24)

            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = data(25)
            'objCommand.Parameters.Add("@Password", SqlDbType.Binary).Value = data(26)
            objCommand.Parameters.Add("@Company_Id", SqlDbType.Int).Value = data(26)
            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_CUSTOMERPROFILE_MASTER_INSERT", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Customer_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Customer_Name", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Contact_Person1", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Abbreviation", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Contact_Person2", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Designation", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = data(6)
            objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = data(7)
            objCommand.Parameters.Add("@City_ID", SqlDbType.BigInt).Value = data(8)
            objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = data(9)
            objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = data(10)
            objCommand.Parameters.Add("@Fax_No", SqlDbType.VarChar).Value = data(11)
            objCommand.Parameters.Add("@Postal_Code", SqlDbType.VarChar).Value = data(12)
            objCommand.Parameters.Add("@Email", SqlDbType.VarChar).Value = data(13)
            objCommand.Parameters.Add("@URL", SqlDbType.VarChar).Value = data(14)
            objCommand.Parameters.Add("@Business_Nature", SqlDbType.VarChar).Value = data(15)
            objCommand.Parameters.Add("@Sales_Tax_No", SqlDbType.VarChar).Value = data(16)
            objCommand.Parameters.Add("@NTR_No", SqlDbType.VarChar).Value = data(17)
            objCommand.Parameters.Add("@Customer_Type", SqlDbType.VarChar).Value = data(18)
            objCommand.Parameters.Add("@Customer_Nature", SqlDbType.VarChar).Value = data(19)
            objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = data(20)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(21)
            objCommand.Parameters.Add("@Customer_Category_ID", SqlDbType.BigInt).Value = data(22)

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(23)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(24)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(25)
            objCommand.Parameters.Add("@UserId", SqlDbType.VarChar).Value = data(26)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_CUSTOMERPROFILE_MASTER_UPDATE", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectDDLRecord() As DataSet
        Try
            Dim ds As DataSet
            ds = objDataBase.FillDataSet("select City_ID,City_Name from Setup_City_Master where IsActive=1 order by City_Name; select Customer_Category_ID,Customer_Category_Name from Setup_Customer_Category_Master where IsActive=1 order by 2; select Business_Nature_ID,Business_Nature_Name from Setup_Business_Nature_Master order by 2")

            Return ds
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            If _strFilter.Trim.Length > 0 Then
                _strFilter = " and SCM.CustomerName Like '" & _strFilter & "%'"
                tempDataTable = objDataBase.GetTableByQuery("select CustomerID 'Customer_ID',CustomerName 'Customer_Name',Abbreviation,ContactPerson 'Contact_Person1',Designation,Backup_Contact 'Contact_Person2',Address 'Address1',Address2,(Case When SCM.City_ID Is Null Then 1 Else SCM.City_ID End) 'City_ID',SCIM.City_Name,Phone 'Phone_No',Mobile_No,Fax 'Fax_No',Postal_Code,Email,URL,Sales_Tax_No,NTR_No,SCM.Business_Nature_ID, SBNM.Business_Nature_Name 'Business_Nature', Customer_Type,Status,Customer_Nature,SCM.Customer_Category_ID,SCCM.Customer_Category_Name,COA_ID,(CASE WHEN SCM.IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive',UserID from CustomerProfile SCM LEFT OUTER JOIN Setup_City_Master SCIM ON SCM.City_ID=SCIM.City_ID LEFT OUTER JOIN Setup_Customer_Category_Master SCCM On SCM.Customer_Category_ID=SCCM.Customer_Category_ID LEFT OUTER JOIN Setup_Business_Nature_Master SBNM ON SBNM.Business_Nature_ID=SCM.Business_Nature_ID where CustomerID=CustomerID " & _strFilter & " order by Customer_Name")
            End If

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region
End Class

