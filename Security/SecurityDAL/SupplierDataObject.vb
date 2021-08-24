Imports Modules.Common

Imports System.Data.SqlClient


Public Class SupplierDataObject
    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function InsertRecord(ByVal data As ArrayList, ByVal dtDeliveryLocation As DataTable, ByVal dtDistributor As DataTable) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Supplier_Name", SqlDbType.VarChar).Value = data(0)
            objCommand.Parameters.Add("@Contact_Person1", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Contact_Person2", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Designation", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@CNIC_No", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = data(6)
            objCommand.Parameters.Add("@Address3", SqlDbType.VarChar).Value = data(7)
            objCommand.Parameters.Add("@City_ID", SqlDbType.BigInt).Value = data(8)
            objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = data(9)
            objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = data(10)
            objCommand.Parameters.Add("@Fax_No", SqlDbType.VarChar).Value = data(11)
            objCommand.Parameters.Add("@Postal_Code", SqlDbType.VarChar).Value = data(12)
            objCommand.Parameters.Add("@Email", SqlDbType.VarChar).Value = data(13)
            objCommand.Parameters.Add("@URL", SqlDbType.VarChar).Value = data(14)
            ' objCommand.Parameters.Add("@Business_Nature", SqlDbType.VarChar).Value = data(15)
            objCommand.Parameters.Add("@Sales_Tax_No", SqlDbType.VarChar).Value = data(16)
            objCommand.Parameters.Add("@NTR_No", SqlDbType.VarChar).Value = data(17)
            objCommand.Parameters.Add("@Supplier_Type", SqlDbType.VarChar).Value = data(18)
            objCommand.Parameters.Add("@Tax_Exempt", SqlDbType.TinyInt).Value = data(19)
            objCommand.Parameters.Add("@Tax_Exempt_Certificate_No", SqlDbType.VarChar).Value = data(20)
            objCommand.Parameters.Add("@Tax_Exempt_Expiry_Date", SqlDbType.VarChar).Value = data(21)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(22)

            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(23)
            objCommand.Parameters.Add("@Created_Date", SqlDbType.DateTime).Value = data(24)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(25)
            objCommand.Parameters.Add("@Supplier_Code", SqlDbType.VarChar).Value = data(26)
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = data(27)

            objCommand.Parameters.Add("@Registration_Status_ID", SqlDbType.BigInt).Value = data(28)
            objCommand.Parameters.Add("@Vendor_Category_ID", SqlDbType.BigInt).Value = data(29)
            objCommand.Parameters.Add("@Vendor_Type_ID", SqlDbType.BigInt).Value = data(30)
            objCommand.Parameters.Add("@Supplier_logo", SqlDbType.VarChar).Value = data(31)
            objCommand.Parameters.Add("@p_CompanyIDs", SqlDbType.NVarChar).Value = data(32)
            objCommand.Parameters.Add("@p_ValidityDate", SqlDbType.VarChar).Value = data(33)
            objCommand.Parameters.Add("@p_CreditTermID", SqlDbType.Int).Value = data(34)
            objCommand.Parameters.Add("@p_Business_Nature_ID", SqlDbType.Int).Value = data(35)
            objCommand.Parameters.Add("@Supplier_Delivery_Locations", SqlDbType.Structured).Value = dtDeliveryLocation
            objCommand.Parameters.Add("@Distrubutor", SqlDbType.Structured).Value = dtDistributor
            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_Supplier_MASTER_INSERT", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function CheckCatalogProvince(ByVal SupplierID As Integer, ByVal ProvinceID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Supplier_ID", SqlDbType.Int).Value = SupplierID
            objCommand.Parameters.Add("@Province_ID", SqlDbType.Int).Value = ProvinceID
            rst = objDataBase.FillDataSet("SP_CHECK_CATALOG_PROVINCE", objCommand, False)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetSupplierDetail(ByVal SupplierID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@SupplierID", SqlDbType.BigInt).Value = SupplierID
            rst = objDataBase.FillDataSet("SP_GET_SUPPLIER_DETAILS_DATA", objCommand, False)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetDistributorDetail(ByVal Distributor_ID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = Distributor_ID
            rst = objDataBase.FillDataSet("SP_GET_DISTRIBUTOR_DETAILS_DATA", objCommand, False)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GET_SELECTED_DISTRIBUTOR_LIST(ByVal DistributorsIDs As String, ByVal Supplier_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_DistributorsIDs", SqlDbType.NVarChar).Value = DistributorsIDs
            objCommand.Parameters.Add("@p_Supplier_ID", SqlDbType.NVarChar).Value = Supplier_ID
            rst = objDataBase.FillDataSet("SP_GET_DETAIL_DISTRIBUTOR_ID", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function UpdateRecord(ByVal data As ArrayList, ByVal dtDeliveryLocation As DataTable, ByVal dtDistributor As DataTable) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@Supplier_Name", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Contact_Person1", SqlDbType.VarChar).Value = data(2)
            objCommand.Parameters.Add("@Contact_Person2", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Designation", SqlDbType.VarChar).Value = data(4)
            objCommand.Parameters.Add("@CNIC_No", SqlDbType.VarChar).Value = data(5)
            objCommand.Parameters.Add("@Address1", SqlDbType.VarChar).Value = data(6)
            objCommand.Parameters.Add("@Address2", SqlDbType.VarChar).Value = data(7)
            objCommand.Parameters.Add("@Address3", SqlDbType.VarChar).Value = data(8)
            objCommand.Parameters.Add("@City_ID", SqlDbType.BigInt).Value = data(9)
            objCommand.Parameters.Add("@Phone_No", SqlDbType.VarChar).Value = data(10)
            objCommand.Parameters.Add("@Mobile_No", SqlDbType.VarChar).Value = data(11)
            objCommand.Parameters.Add("@Fax_No", SqlDbType.VarChar).Value = data(12)
            objCommand.Parameters.Add("@Postal_Code", SqlDbType.VarChar).Value = data(13)
            objCommand.Parameters.Add("@Email", SqlDbType.VarChar).Value = data(14)
            objCommand.Parameters.Add("@URL", SqlDbType.VarChar).Value = data(15)
            ' objCommand.Parameters.Add("@Business_Nature", SqlDbType.VarChar).Value = data(16)
            objCommand.Parameters.Add("@Sales_Tax_No", SqlDbType.VarChar).Value = data(17)
            objCommand.Parameters.Add("@NTR_No", SqlDbType.VarChar).Value = data(18)
            objCommand.Parameters.Add("@Supplier_Type", SqlDbType.VarChar).Value = data(19)
            objCommand.Parameters.Add("@Tax_Exempt", SqlDbType.TinyInt).Value = data(20)
            objCommand.Parameters.Add("@Tax_Exempt_Certificate_No", SqlDbType.VarChar).Value = data(21)
            objCommand.Parameters.Add("@Tax_Exempt_Expiry_Date", SqlDbType.VarChar).Value = data(22)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(23)

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(24)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(25)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(26)
            objCommand.Parameters.Add("@Supplier_Code", SqlDbType.VarChar).Value = data(27)
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = data(28)

            objCommand.Parameters.Add("@Registration_Status_ID", SqlDbType.BigInt).Value = data(29)
            objCommand.Parameters.Add("@Vendor_Category_ID", SqlDbType.BigInt).Value = data(30)
            objCommand.Parameters.Add("@Vendor_Type_ID", SqlDbType.BigInt).Value = data(31)
            objCommand.Parameters.Add("@Supplier_logo", SqlDbType.VarChar).Value = data(32)
            objCommand.Parameters.Add("@p_CompanyIDs", SqlDbType.VarChar).Value = data(33)
            objCommand.Parameters.Add("@p_ValidityDate", SqlDbType.DateTime).Value = data(34)
            objCommand.Parameters.Add("@p_CreditTermID", SqlDbType.Int).Value = data(35)
            objCommand.Parameters.Add("@p_Business_Nature_ID", SqlDbType.Int).Value = data(36)
            objCommand.Parameters.Add("@Supplier_Delivery_Locations", SqlDbType.Structured).Value = dtDeliveryLocation
            objCommand.Parameters.Add("@Distrubutor", SqlDbType.Structured).Value = dtDistributor
            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_Supplier_MASTER_Update", objCommand)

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
            tempDataTable = objDataBase.GetTableByQuery("select City_ID,City_Name from Setup_City_Master where IsActive=1 order by City_Name ")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal StartRowIndex As Integer, ByVal Form_ID As Integer, ByVal _strFilter As String, ByVal SupplierGroupID As Integer) As Result
        Dim rst As New Result
        Dim ds As New DataSet

        Try
            Dim objCommand As New SqlCommand
            objCommand.Parameters.Add("@Form_Id", SqlDbType.Int).Value = Form_ID
            objCommand.Parameters.Add("@Row_Index", SqlDbType.Int).Value = StartRowIndex
            objCommand.Parameters.Add("@p_BusinessnatureID", SqlDbType.NVarChar).Value = SupplierGroupID
            objCommand.Parameters.Add("@p_Suppliername", SqlDbType.NVarChar).Value = _strFilter
            rst = objDataBase.FillDataSet("SP_GET_SUPPLIER_DATA", objCommand)

            Return rst

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    'Public Function SelectAllRecord(ByVal _strFilter As String, ByVal SupplierGroupID As Integer) As Result


    '    Dim rst As New Result
    '    Try
    '        Dim objCommand As New SqlCommand
    '        '& "And sbnm.Business_Nature_ID'" & SupplierGroupID
    '        ' If _strFilter.Trim.Length > 0 Then
    '        '  _strFilter = " Where SSM.Supplier_Name Like '" & _strFilter & "%'" & "And sbnm.Business_Nature_ID = '" & SupplierGroupID & " OR" & SupplierGroupID & "= -1"
    '        ' tempDataTable = objDataBase.GetTableByQuery("select Supplier_ID,Supplier_Name,Contact_Person 'Contact_Person1',Designation,CNIC_No,Backup_Contact 'Contact_Person2',Address1,Address2,Address3,(Case When SSM.City_ID Is Null Then 1 Else SSM.City_ID End) 'City_ID',SCM.City_Name,Postal_Code,Phone_No,Mobile_No,Fax_No,Email,sbnm.Business_Nature_Name,Sales_Tax_No,NTR_No,(CASE WHEN SSM.Tax_Exempt = 1 THEN 'Yes' ELSE 'No' END) 'Tax_Exempt',Tax_Exempt_Certificate_No,convert(varchar,Tax_Exempt_Expiry_Date,103) 'Tax_Exempt_Expiry_Date', Supplier_Type,URL,COA_ID,Supplier_Code,User_ID,(CASE WHEN SSM.IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive'  ,SSM.Vendor_Category_ID,STVC.Vendor_Category_Name,SSM.Vendor_Type_ID,STVT.Vendor_Type_Name,SSM.Registration_Status_ID,STRS.Registration_Status_Name,SSM.Supplier_logo,SCT.CreaditDays,SCT.CreditTermID,sbnm.Business_Nature_ID ,convert(varchar,SSM.Validity_Date,103) 'Validity_Date' from Setup_Supplier_Master SSM LEFT OUTER JOIN Setup_City_Master SCM ON SSM.City_ID=SCM.City_ID LEFT OUTER JOIN SETUP_TAX_REGISTRATION_STATUS STRS ON STRS.Registration_Status_ID = SSM.Registration_Status_ID LEFT OUTER JOIN SETUP_TAX_VENDOR_CATEGORY STVC ON STVC.Vendor_Category_ID =SSM.Vendor_Category_ID LEFT OUTER JOIN SETUP_TAX_VENDOR_TYPE STVT ON STVT.Vendor_Type_ID = SSM.Vendor_Type_ID  LEFT JOIN SETUP_BUSINESS_NATURE_MASTER sbnm ON sbnm.Business_Nature_ID = SSM.Business_Nature_ID LEFT JOIN SETUP_CREDIT_TERMS SCT ON SCT.CreditTermID = SSM.Credit_Term_ID" & _strFilter & " order by Supplier_Name")
    '        objCommand.Parameters.Add("@p_BusinessnatureID", SqlDbType.NVarChar).Value = SupplierGroupID
    '        objCommand.Parameters.Add("@p_Suppliername", SqlDbType.NVarChar).Value = _strFilter
    '        rst.ResultSet = objDataBase.FillDataSet("SP_GET_SUPPLIER_DATA", objCommand)

    '        Return rst



    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try
    'End Function
    Public Function getSupplier(ByVal _strFilter As String) As Result
        Dim rst As New Result
        Dim ds As New DataSet

        Try
            Dim objCommand As New SqlCommand

            objCommand.Parameters.Add("@p_Suppliername", SqlDbType.NVarChar).Value = _strFilter
            rst = objDataBase.FillDataSet("SP_GET_SUPPLIER_DATA_EXISTS", objCommand)

            Return rst

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function
    'Public Function getSupplier(ByVal _SupplierName As String) As DataTable
    '    Dim tempDataTable As New DataTable
    '    Try
    '        ' If _strFilter.Trim.Length > 0 Then
    '        '_SupplierName = " Where SSM.Supplier_Name = '" & _SupplierName
    '        tempDataTable = objDataBase.GetTableByQuery("select Supplier_Name from Setup_Supplier_Master where lower(Supplier_Name)= " & _SupplierName.ToLower() & " order by Supplier_Name")
    '        '   End If

    '        Return tempDataTable

    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try
    'End Function

    Public Function GetDeptID(ByVal _DeptName As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            ' If _strFilter.Trim.Length > 0 Then
            tempDataTable = objDataBase.GetTableByQuery("select Department_ID,Name from SETUP_DEPARTMENT_MASTER where Name = '" & _DeptName & "' ")
            '   End If

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function


    Public Function GetBranchID(ByVal _BranchName As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            ' If _strFilter.Trim.Length > 0 Then
            tempDataTable = objDataBase.GetTableByQuery("select Branch_ID,Branch_Name from SETUP_BRANCH_MASTER where Branch_Name = '" & _BranchName & "' ")
            '   End If

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function


    Public Function GetDeptDetailID(ByVal _DeptID As Long, ByVal _BranchID As Long) As Result
        Dim tempDataTable As New DataTable
        Dim ds As New DataSet
        Dim rst As New Result

        Try
            'If _strFilter.Trim.Length > 0 Then

            tempDataTable = objDataBase.GetTableByQuery("select Department_Detail_ID from SETUP_DEPARTMENT_DETAIL where Department_ID = " & _DeptID & " and Branch_ID =" & _BranchID & "")

            'End If

            ds.Tables.Add(tempDataTable)
            ''ds.Tables(0) = tempDataTable.DataSet.Tables(0)
            rst.ResultSet = ds
            Return rst

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetStartupData() As Result
        Dim rst As New Result
        Dim ds As New DataSet

        Try
            ds = objDataBase.FillDataSet("SP_SUPPLIER_STARTUP_DATA")
            rst.ResultSet = ds
            Return rst

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function


    Public Function SelectCompanyRecord(Mode As Integer, Users As String) As Result
        Dim rst As New Result
        Dim ds As New DataSet

        Try
            Dim objCommand As New SqlCommand
            objCommand.Parameters.Add("@p_QueryMode", SqlDbType.NVarChar).Value = Mode
            objCommand.Parameters.Add("@p_UserID", SqlDbType.NVarChar).Value = Users
            rst = objDataBase.FillDataSet("SP_GET_MEMBERSHIP_COMPANIES", objCommand)

            Return rst

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectCreditTermRecord() As Result
        Dim rst As New Result
        Dim ds As New DataSet

        Try

          
            ds = objDataBase.FillDataSet("SP_GET_SETUP_CREDIT_TERM")
            rst.ResultSet = ds
            Return rst


        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function GetSelectBusinessnatureSetup() As Result
        Dim rst As New Result
        Dim ds As New DataSet

        Try


            ds = objDataBase.FillDataSet("SP_GET_SETUP_BUSINESS_NATURE_MASTER")
            rst.ResultSet = ds
            Return rst


        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

#End Region
End Class
