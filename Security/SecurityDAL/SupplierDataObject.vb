Imports Modules.Common
Imports Security.SecurityDAL
Imports System.Data.SqlClient


Public Class SupplierDataObject

    Private objDataBase As SqlDataAccessLayer

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function InsertRecord(ByVal data As ArrayList, ByVal dtDeliveryLocation As DataTable, ByVal dtDistributor As DataTable, ByVal dtAttachment As DataTable) As Result
        Dim _RetVal As Result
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
            objCommand.Parameters.Add("@p_Business_Nature_ID", SqlDbType.Int).Value = data(15)
            objCommand.Parameters.Add("@Sales_Tax_No", SqlDbType.VarChar).Value = data(16)

            objCommand.Parameters.Add("@NTR_No", SqlDbType.VarChar).Value = data(17)
            objCommand.Parameters.Add("@Supplier_Type", SqlDbType.VarChar).Value = data(18)
            objCommand.Parameters.Add("@Tax_Exempt", SqlDbType.TinyInt).Value = data(19)

            objCommand.Parameters.Add("@Tax_Exempt_Certificate_No", SqlDbType.VarChar).Value = data(20)
            objCommand.Parameters.Add("@Tax_Exempt_Expiry_Date", SqlDbType.VarChar).Value = data(21)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(22)

            objCommand.Parameters.Add("@Created_By_ID", SqlDbType.VarChar).Value = data(23)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(24)
            objCommand.Parameters.Add("@CountryCode", SqlDbType.NVarChar).Value = data(25)

            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = data(26)
            objCommand.Parameters.Add("@Registration_Status_ID", SqlDbType.BigInt).Value = data(27)
            objCommand.Parameters.Add("@Vendor_Category_ID", SqlDbType.BigInt).Value = data(28)

            objCommand.Parameters.Add("@Vendor_Type_ID", SqlDbType.BigInt).Value = data(29)
            objCommand.Parameters.Add("@Supplier_logo", SqlDbType.BigInt).Value = data(30)
            objCommand.Parameters.Add("@p_CompanyIDs", SqlDbType.VarChar).Value = data(31)

            objCommand.Parameters.Add("@p_ValidityDate", SqlDbType.NVarChar).Value = data(32)
            objCommand.Parameters.Add("@p_CreditTermID", SqlDbType.VarChar).Value = data(33)
            objCommand.Parameters.Add("@p_CountryId", SqlDbType.Int).Value = data(34)

            objCommand.Parameters.Add("@p_BankId", SqlDbType.Int).Value = data(35)
            objCommand.Parameters.Add("@p_StateId", SqlDbType.Int).Value = data(36)

            objCommand.Parameters.Add("@p_Jaggaer_Code", SqlDbType.NVarChar).Value = data(37)
            objCommand.Parameters.Add("@p_CountryCode", SqlDbType.NVarChar).Value = data(38)
            objCommand.Parameters.Add("@p_SecondaryEmail", SqlDbType.NVarChar).Value = data(39)

            objCommand.Parameters.Add("@p_BranchName", SqlDbType.NVarChar).Value = data(40)
            objCommand.Parameters.Add("@p_Branch_Code", SqlDbType.NVarChar).Value = data(41)
            objCommand.Parameters.Add("@p_Account_Number", SqlDbType.NVarChar).Value = data(42)
            objCommand.Parameters.Add("@p_Branch_Contact_No", SqlDbType.NVarChar).Value = data(43)

            objCommand.Parameters.Add("@p_Branch_Address", SqlDbType.NVarChar).Value = data(44)
            objCommand.Parameters.Add("@p_BranchCityId", SqlDbType.Int).Value = data(45)

            objCommand.Parameters.Add("@p_IsSaveMode", SqlDbType.Bit).Value = data(46)
            objCommand.Parameters.Add("@p_IBAN", SqlDbType.NVarChar).Value = data(47)
            objCommand.Parameters.Add("@p_IsDraftMode", SqlDbType.Bit).Value = data(48)

            objCommand.Parameters.Add("@p_SupplierOverGroupID", SqlDbType.Int).Value = data(49)

            objCommand.Parameters.Add("@p_NTN_Status", SqlDbType.Int).Value = data(50)
            objCommand.Parameters.Add("@p_STN_Status", SqlDbType.Int).Value = data(51)

            objCommand.Parameters.Add("@p_Property_ID", SqlDbType.Int).Value = data(52)
            objCommand.Parameters.Add("@p_Company_ID", SqlDbType.Int).Value = data(53)

            objCommand.Parameters.Add("@p_RequestForProperty", SqlDbType.VarChar).Value = data(54)

            objCommand.Parameters.Add("@Supplier_Delivery_Locations", SqlDbType.Structured).Value = dtDeliveryLocation
            objCommand.Parameters.Add("@Distrubutor", SqlDbType.Structured).Value = dtDistributor
            objCommand.Parameters.Add("@Attachment", SqlDbType.Structured).Value = dtAttachment
            _RetVal = objDataBase.ExecuteScalar("SP_SETUP_Supplier_MASTER_INSERT", objCommand, False)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    'Public Function UpdateRecord(ByVal data As ArrayList) As Result
    '    Dim _RetVal As Result
    '    Dim objCommand As New SqlCommand
    '    Try

    '        objCommand.Parameters.Add("@Modified_By_ID", SqlDbType.VarChar).Value = data(0)
    '        objCommand.Parameters.Add("@p_IsSaveMode", SqlDbType.Bit).Value = data(1)

    '        objCommand.Parameters.Add("@p_Approved1ByID", SqlDbType.NVarChar).Value = data(2)
    '        objCommand.Parameters.Add("@p_Approved1Date", SqlDbType.DateTime).Value = data(3)
    '        objCommand.Parameters.Add("@p_IsApproved1Approved", SqlDbType.Bit).Value = data(4)

    '        objCommand.Parameters.Add("@p_Approved2ByID", SqlDbType.NVarChar).Value = data(5)
    '        objCommand.Parameters.Add("@p_Approved2Date", SqlDbType.DateTime).Value = data(6)
    '        objCommand.Parameters.Add("@p_IsApproved2Approved", SqlDbType.Bit).Value = data(7)

    '        objCommand.Parameters.Add("@p_Approved3ByID", SqlDbType.NVarChar).Value = data(8)
    '        objCommand.Parameters.Add("@p_Approved3Date", SqlDbType.DateTime).Value = data(9)
    '        objCommand.Parameters.Add("@p_IsApproved3Approved", SqlDbType.Bit).Value = data(10)

    '        objCommand.Parameters.Add("@p_Approved4ByID", SqlDbType.NVarChar).Value = data(11)
    '        objCommand.Parameters.Add("@p_Approved4Date", SqlDbType.DateTime).Value = data(12)
    '        objCommand.Parameters.Add("@p_IsApproved4Approved", SqlDbType.Bit).Value = data(13)

    '        objCommand.Parameters.Add("@p_Approved5ByID", SqlDbType.NVarChar).Value = data(14)
    '        objCommand.Parameters.Add("@p_Approved5Date", SqlDbType.DateTime).Value = data(15)
    '        objCommand.Parameters.Add("@p_IsApproved5Approved", SqlDbType.Bit).Value = data(16)

    '        objCommand.Parameters.Add("@p_Approved6ByID", SqlDbType.NVarChar).Value = data(17)
    '        objCommand.Parameters.Add("@p_Approved6Date", SqlDbType.DateTime).Value = data(18)
    '        objCommand.Parameters.Add("@p_IsApproved6Approved", SqlDbType.Bit).Value = data(19)

    '        objCommand.Parameters.Add("@p_TransactionID", SqlDbType.NVarChar).Value = data(20)
    '        objCommand.Parameters.Add("@p_SupplierID", SqlDbType.Int).Value = data(21)

    '        _RetVal = objDataBase.ExecuteScalar("SP_SETUP_SUPPLIER_UPDATE", objCommand, False)

    '        Return _RetVal

    '    Catch ex As Exception
    '        ex.ToString()
    '    Finally
    '        objCommand = Nothing
    '    End Try
    'End Function

    Public Function UpdateRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.CommandTimeout = 0
            rst = objDataBase.ExecuteScalar("SP_SETUP_SUPPLIER_UPDATE", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateMembershipRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.CommandTimeout = 0
            rst = objDataBase.ExecuteScalar("SP_UPDATE_UNCHECKED_SR_LAST_APPROVAL", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateUnApprovedLastApproved(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.CommandTimeout = 0
            rst = objDataBase.ExecuteScalar("SP_UPDATE_UNCHECKED_SR_LAST_APPROVAL", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateLastApproved(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.CommandTimeout = 0
            rst = objDataBase.ExecuteScalar("SP_SUPPLIER_UPDATE_LAST_APPROVED", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateCompaniesRolesAssignment(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.CommandTimeout = 0
            rst = objDataBase.ExecuteScalar("SP_SUPPLIER_UPDATE_COMPANY_ROLE_ASSIGNMENT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateRecordVersion(ByVal data As ArrayList, ByVal dtDeliveryLocation As DataTable, ByVal dtDistributor As DataTable, ByVal dtAttachment As DataTable) As Result
        Dim _RetVal As Result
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
            objCommand.Parameters.Add("@p_Business_Nature_ID", SqlDbType.Int).Value = data(15)
            objCommand.Parameters.Add("@Sales_Tax_No", SqlDbType.VarChar).Value = data(16)

            objCommand.Parameters.Add("@NTR_No", SqlDbType.VarChar).Value = data(17)
            objCommand.Parameters.Add("@Supplier_Type", SqlDbType.VarChar).Value = data(18)
            objCommand.Parameters.Add("@Tax_Exempt", SqlDbType.TinyInt).Value = data(19)

            objCommand.Parameters.Add("@Tax_Exempt_Certificate_No", SqlDbType.VarChar).Value = data(20)
            objCommand.Parameters.Add("@Tax_Exempt_Expiry_Date", SqlDbType.VarChar).Value = data(21)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(22)

            objCommand.Parameters.Add("@Modified_By_ID", SqlDbType.VarChar).Value = data(23)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(24)

            objCommand.Parameters.Add("@Supplier_Code", SqlDbType.VarChar).Value = data(25)
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = data(26)
            objCommand.Parameters.Add("@Registration_Status_ID", SqlDbType.BigInt).Value = data(27)

            objCommand.Parameters.Add("@Vendor_Category_ID", SqlDbType.BigInt).Value = data(28)
            objCommand.Parameters.Add("@Vendor_Type_ID", SqlDbType.BigInt).Value = data(29)
            objCommand.Parameters.Add("@Supplier_logo", SqlDbType.VarChar).Value = data(30)

            objCommand.Parameters.Add("@p_CompanyIDs", SqlDbType.NVarChar).Value = data(31)
            objCommand.Parameters.Add("@p_ValidityDate", SqlDbType.VarChar).Value = data(32)
            objCommand.Parameters.Add("@p_CreditTermID", SqlDbType.Int).Value = data(33)

            objCommand.Parameters.Add("@p_CountryId", SqlDbType.Int).Value = data(34)
            objCommand.Parameters.Add("@p_BankId", SqlDbType.Int).Value = data(35)
            objCommand.Parameters.Add("@p_StateId", SqlDbType.Int).Value = data(36)

            objCommand.Parameters.Add("@p_Jaggaer_Code", SqlDbType.NVarChar).Value = data(37)
            objCommand.Parameters.Add("@p_CountryCode", SqlDbType.NVarChar).Value = data(38)
            objCommand.Parameters.Add("@p_SecondaryEmail", SqlDbType.NVarChar).Value = data(39)

            objCommand.Parameters.Add("@p_BranchName", SqlDbType.NVarChar).Value = data(40)
            objCommand.Parameters.Add("@p_Branch_Code", SqlDbType.NVarChar).Value = data(41)
            objCommand.Parameters.Add("@p_Account_Number", SqlDbType.NVarChar).Value = data(42)
            objCommand.Parameters.Add("@p_Branch_Contact_No", SqlDbType.NVarChar).Value = data(43)

            objCommand.Parameters.Add("@p_Branch_Address", SqlDbType.NVarChar).Value = data(44)
            objCommand.Parameters.Add("@p_BranchCityId", SqlDbType.Int).Value = data(45)
            objCommand.Parameters.Add("@p_IsSaveMode", SqlDbType.Bit).Value = data(46)
            objCommand.Parameters.Add("@p_IBAN", SqlDbType.NVarChar).Value = data(47)

            'objCommand.Parameters.Add("@p_Approved1ByID", SqlDbType.NVarChar).Value = data(49)
            'objCommand.Parameters.Add("@p_Approved1Date", SqlDbType.DateTime).Value = data(50)
            'objCommand.Parameters.Add("@p_IsApproved1Approved", SqlDbType.Bit).Value = data(51)

            'objCommand.Parameters.Add("@p_Approved2ByID", SqlDbType.NVarChar).Value = data(52)
            'objCommand.Parameters.Add("@p_Approved2Date", SqlDbType.DateTime).Value = data(53)
            'objCommand.Parameters.Add("@p_IsApproved2Approved", SqlDbType.Bit).Value = data(54)

            'objCommand.Parameters.Add("@p_Approved3ByID", SqlDbType.NVarChar).Value = data(55)
            'objCommand.Parameters.Add("@p_Approved3Date", SqlDbType.DateTime).Value = data(56)
            'objCommand.Parameters.Add("@p_IsApproved3Approved", SqlDbType.Bit).Value = data(57)

            objCommand.Parameters.Add("@p_TransactionID", SqlDbType.NVarChar).Value = data(48)
            objCommand.Parameters.Add("@p_SupplierID", SqlDbType.Int).Value = data(49)

            objCommand.Parameters.Add("@p_SupplierOverGroupID", SqlDbType.Int).Value = data(50)
            objCommand.Parameters.Add("@p_Supplier_Request_Master_ID", SqlDbType.Int).Value = data(51)

            objCommand.Parameters.Add("@p_NTN_Status", SqlDbType.Int).Value = data(52)
            objCommand.Parameters.Add("@p_STN_Status", SqlDbType.Int).Value = data(53)

            objCommand.Parameters.Add("@p_Property_ID", SqlDbType.Int).Value = data(54)
            objCommand.Parameters.Add("@p_Company_ID", SqlDbType.Int).Value = data(55)

            objCommand.Parameters.Add("@p_RequestForProperty", SqlDbType.VarChar).Value = data(56)

            objCommand.Parameters.Add("@Supplier_Delivery_Locations", SqlDbType.Structured).Value = dtDeliveryLocation
            objCommand.Parameters.Add("@Distrubutor", SqlDbType.Structured).Value = dtDistributor
            objCommand.Parameters.Add("@Attachment", SqlDbType.Structured).Value = dtAttachment

            _RetVal = objDataBase.ExecuteScalar("SP_SUPPLIER_UPDATE_VERSION", objCommand, False)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateAsDraft(ByVal data As ArrayList, ByVal dtDeliveryLocation As DataTable, ByVal dtDistributor As DataTable, ByVal dtAttachment As DataTable) As Result
        Dim _RetVal As Result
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
            objCommand.Parameters.Add("@p_Business_Nature_ID", SqlDbType.Int).Value = data(15)
            objCommand.Parameters.Add("@Sales_Tax_No", SqlDbType.VarChar).Value = data(16)

            objCommand.Parameters.Add("@NTR_No", SqlDbType.VarChar).Value = data(17)
            objCommand.Parameters.Add("@Supplier_Type", SqlDbType.VarChar).Value = data(18)
            objCommand.Parameters.Add("@Tax_Exempt", SqlDbType.TinyInt).Value = data(19)

            objCommand.Parameters.Add("@Tax_Exempt_Certificate_No", SqlDbType.VarChar).Value = data(20)
            objCommand.Parameters.Add("@Tax_Exempt_Expiry_Date", SqlDbType.VarChar).Value = data(21)
            objCommand.Parameters.Add("@COA_ID", SqlDbType.VarChar).Value = data(22)

            objCommand.Parameters.Add("@Modified_By_ID", SqlDbType.VarChar).Value = data(23)
            objCommand.Parameters.Add("@IsActive", SqlDbType.TinyInt).Value = data(24)

            objCommand.Parameters.Add("@Supplier_Code", SqlDbType.VarChar).Value = data(25)
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = data(26)
            objCommand.Parameters.Add("@Registration_Status_ID", SqlDbType.BigInt).Value = data(27)

            objCommand.Parameters.Add("@Vendor_Category_ID", SqlDbType.BigInt).Value = data(28)
            objCommand.Parameters.Add("@Vendor_Type_ID", SqlDbType.BigInt).Value = data(29)
            objCommand.Parameters.Add("@Supplier_logo", SqlDbType.VarChar).Value = data(30)

            objCommand.Parameters.Add("@p_CompanyIDs", SqlDbType.NVarChar).Value = data(31)
            objCommand.Parameters.Add("@p_ValidityDate", SqlDbType.VarChar).Value = data(32)
            objCommand.Parameters.Add("@p_CreditTermID", SqlDbType.Int).Value = data(33)

            objCommand.Parameters.Add("@p_CountryId", SqlDbType.Int).Value = data(34)
            objCommand.Parameters.Add("@p_BankId", SqlDbType.Int).Value = data(35)
            objCommand.Parameters.Add("@p_StateId", SqlDbType.Int).Value = data(36)

            objCommand.Parameters.Add("@p_Jaggaer_Code", SqlDbType.NVarChar).Value = data(37)
            objCommand.Parameters.Add("@p_CountryCode", SqlDbType.NVarChar).Value = data(38)
            objCommand.Parameters.Add("@p_SecondaryEmail", SqlDbType.NVarChar).Value = data(39)

            objCommand.Parameters.Add("@p_BranchName", SqlDbType.NVarChar).Value = data(40)
            objCommand.Parameters.Add("@p_Branch_Code", SqlDbType.NVarChar).Value = data(41)
            objCommand.Parameters.Add("@p_Account_Number", SqlDbType.NVarChar).Value = data(42)
            objCommand.Parameters.Add("@p_Branch_Contact_No", SqlDbType.NVarChar).Value = data(43)

            objCommand.Parameters.Add("@p_Branch_Address", SqlDbType.NVarChar).Value = data(44)
            objCommand.Parameters.Add("@p_BranchCityId", SqlDbType.Int).Value = data(45)
            objCommand.Parameters.Add("@p_IsSaveMode", SqlDbType.Bit).Value = data(46)
            objCommand.Parameters.Add("@p_IBAN", SqlDbType.NVarChar).Value = data(47)

            objCommand.Parameters.Add("@p_TransactionID", SqlDbType.NVarChar).Value = data(48)
            objCommand.Parameters.Add("@p_SupplierID", SqlDbType.Int).Value = data(49)
            objCommand.Parameters.Add("@p_IsDraftMode", SqlDbType.Bit).Value = data(50)

            objCommand.Parameters.Add("@p_SupplierOverGroupID", SqlDbType.Int).Value = data(51)
            objCommand.Parameters.Add("@p_Supplier_Request_Master_ID", SqlDbType.Int).Value = data(52)

            objCommand.Parameters.Add("@p_NTN_Status", SqlDbType.Int).Value = data(53)
            objCommand.Parameters.Add("@p_STN_Status", SqlDbType.Int).Value = data(54)

            objCommand.Parameters.Add("@p_Property_ID", SqlDbType.Int).Value = data(55)
            objCommand.Parameters.Add("@p_Company_ID", SqlDbType.Int).Value = data(56)

            objCommand.Parameters.Add("@p_RequestForProperty", SqlDbType.VarChar).Value = data(57)

            objCommand.Parameters.Add("@Supplier_Delivery_Locations", SqlDbType.Structured).Value = dtDeliveryLocation
            objCommand.Parameters.Add("@Distrubutor", SqlDbType.Structured).Value = dtDistributor
            objCommand.Parameters.Add("@Attachment", SqlDbType.Structured).Value = dtAttachment

            _RetVal = objDataBase.ExecuteScalar("SP_SUPPLIER_UPDATE_DRAFT", objCommand, False)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetConnection() As SqlConnection
        Return objDataBase.Connection
    End Function

    Public Function GetSPTransactionID(ByVal SPID As Integer, ByVal Prefix As String) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@AMRID")
            param.Add("@Prefix")
            paramValues.Add(SPID)
            paramValues.Add(Prefix)

            rst = objDataBase.FillDataSet("SP_AMR_GET_TRANSACTION_ID", param, paramValues)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function LoadSupplierData(ByVal SupplierID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Supplier_Request_Master_ID", SqlDbType.Int).Value = SupplierID
            rst = objDataBase.FillDataSet("SP_SUPPLIER_GET_DATA_ONLOAD", objCommand, False)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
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

    Public Function SentBackForInitiator(ByVal SupplierID As Long, ByVal User_To As String, ByVal sentTo As String, ByVal sentComments As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add(New SqlParameter("@p_Supplier_Request_Master_ID", SupplierID))
            objCommand.Parameters.Add(New SqlParameter("@User_ID", User_To))
            objCommand.Parameters.Add(New SqlParameter("@Sent_To", sentTo))
            objCommand.Parameters.Add(New SqlParameter("@Sent_Comments", sentComments))

            rst = objDataBase.ExecuteScalar("SP_REMOVE_SUPPLIER_APPROVAL_AND_SENT_CREATOR", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetEmailtable(ByVal Send_to As String, ByVal Prepared_By As String, ByVal OrderFor As Integer, ByVal Branch_Id As Integer, ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Send_to", SqlDbType.VarChar).Value = Send_to
            objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = Prepared_By
            objCommand.Parameters.Add("@OrderFor", SqlDbType.VarChar).Value = OrderFor
            objCommand.Parameters.Add("@Branch_Id", SqlDbType.Int).Value = Branch_Id
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID
            rst = objDataBase.FillDataSet("SP_SUPPLIER_GET_EMAIL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function InsertProcurementSystemActivitiesRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            rst = objDataBase.ExecuteScalar("SP_PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_INSERT", objCommand, False)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function


    Public Function InsertEmailLogs(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            rst = objDataBase.ExecuteScalar("SP_SYSTEM_EMAIL_ROUTING_LOGS_INSERT", objCommand, False)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateStatusForCancelSupplier(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            objCommand.CommandTimeout = 0
            rst = objDataBase.ExecuteScalar("SP_SUPPLIER_UPDATE_STATUSCANCEL", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetSupplierDetail(ByVal SupplierID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Supplier_Request_Master_ID", SqlDbType.BigInt).Value = SupplierID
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
            objCommand.Parameters.Add("@Supplier_Request_Master_ID", SqlDbType.BigInt).Value = Distributor_ID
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


    Public Function SelectCityRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("SELECT City_ID, City_Name FROM Setup_City_Master WHERE 1=1 AND IsActive = 1 ORDER BY City_Name")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectBranchCityRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("SELECT City_ID, City_Name FROM Setup_City_Master WHERE 1=1 AND IsActive = 1 ORDER BY City_Name")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectCountryRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("SELECT Country_ID, Country_Name FROM SETUP_COUNTRY_MASTER WHERE 1=1 AND IsActive = 1 ORDER BY Country_Name ")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function


    Public Function SelectStatesRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("SELECT State_Id, State_Name FROM STATES WHERE 1=1 AND Is_Active = 1 ORDER BY State_Name ")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function GetSupplierRequestListData(ByVal Status As String, ByVal Form_ID As Integer, ByVal Transaction_ID As String, ByVal Row_Index As Integer, ByVal User_ID As String, ByVal supplierName As String, ByVal Property_Id As Integer, ByVal Company_Id As Integer) As Result
        Dim rst As New Result
        Dim ds As New DataSet

        Try
            Dim objCommand As New SqlCommand
            objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = Status
            objCommand.Parameters.Add("@Form_Id", SqlDbType.Int).Value = Form_ID
            objCommand.Parameters.Add("@Row_Index", SqlDbType.Int).Value = Row_Index
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = User_ID
            objCommand.Parameters.Add("@Supplier_Name", SqlDbType.NVarChar).Value = supplierName
            objCommand.Parameters.Add("@Property_Id", SqlDbType.Int).Value = Property_Id
            objCommand.Parameters.Add("@Company_Id", SqlDbType.Int).Value = Company_Id
            rst = objDataBase.FillDataSet("SP_GET_SUPPLIER_PENDING_LIST", objCommand)

            Return rst

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function GetExistsUserInApprovalWorkflowSetup(ByVal Branch_ID As Integer, ByVal Employee_ID As Integer, ByVal Supplier_ID As Integer, ByVal Prepared_By_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Branch_ID", SqlDbType.Int).Value = Branch_ID
            objCommand.Parameters.Add("@p_Employee_ID", SqlDbType.Int).Value = Employee_ID
            objCommand.Parameters.Add("@p_Prepared_By_ID", SqlDbType.NVarChar).Value = Prepared_By_ID
            objCommand.Parameters.Add("@p_Supplier_Request_Master_ID", SqlDbType.Int).Value = Supplier_ID
            rst = objDataBase.FillDataSet("SP_GET_CHECK_USER_IN_SUPPLIER_WORK_FLOW_SETUP", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function DualApprovalCheck(ByVal Transaction_ID As String, ByVal ApprovalSequence As Integer, ByVal Branch_ID As Integer, ByVal Employee_ID As Integer) As Result
        Dim rst As Result = New Result
        Dim objCommand As SqlCommand = New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = Transaction_ID
            objCommand.Parameters.Add("@Approval_Sequence", SqlDbType.Int).Value = ApprovalSequence
            objCommand.Parameters.Add("@Branch_ID", SqlDbType.Int).Value = Branch_ID
            objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = Employee_ID
            rst = objDataBase.FillDataSet("SP_DUAL_APPROVAL_CHECK", objCommand)
            Return rst
        Catch ex As SqlException
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function CheckValidations(ByVal NTRNo As String, ByVal CNIC As String, ByVal OperationMode As String, ByVal Supplier_Request_Master_ID As Integer, ByVal Email As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_NTR_No", SqlDbType.NVarChar).Value = NTRNo
            objCommand.Parameters.Add("@p_CNIC_No", SqlDbType.NVarChar).Value = CNIC
            objCommand.Parameters.Add("@p_Operation_Mode", SqlDbType.NVarChar).Value = OperationMode
            objCommand.Parameters.Add("@p_Supplier_Request_Master_ID", SqlDbType.Int).Value = Supplier_Request_Master_ID
            objCommand.Parameters.Add("@p_Primary_Email", SqlDbType.NVarChar).Value = Email
            rst = objDataBase.FillDataSet("SP_CHECK_VALIDATION_SUPPLIER", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetLastApproval(ByVal SR_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_SR_ID", SqlDbType.Int).Value = SR_ID

            rst = objDataBase.FillDataSet("SP_GET_SR_LAST_APPROVAL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetApprovalSequenceAftertheApproval(ByVal Property_Id As Integer, ByVal User_Id As String, ByVal ApprovalSequence As Integer, ByVal Company_Id As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Property_Id", SqlDbType.Int).Value = Property_Id
            objCommand.Parameters.Add("@p_Approval_Sequence", SqlDbType.Int).Value = ApprovalSequence
            objCommand.Parameters.Add("@p_User_ID", SqlDbType.NVarChar).Value = User_Id
            objCommand.Parameters.Add("@p_Company_Id", SqlDbType.Int).Value = Company_Id
            rst = objDataBase.FillDataSet("SP_GET_F_CODE_FOR_SUPPLIER_APPROVAL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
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

    Public Function getSupplier(ByVal _strFilter As String, ByVal OperationMode As String, ByVal Transaction_Id As String) As Result
        Dim rst As New Result
        Dim ds As New DataSet

        Try
            Dim objCommand As New SqlCommand

            objCommand.Parameters.Add("@p_Suppliername", SqlDbType.NVarChar).Value = _strFilter
            objCommand.Parameters.Add("@p_OperationMode", SqlDbType.NVarChar).Value = OperationMode
            objCommand.Parameters.Add("@p_Transaction_Id", SqlDbType.NVarChar).Value = Transaction_Id
            rst = objDataBase.FillDataSet("SP_GET_SUPPLIER_DATA_EXISTS", objCommand)

            Return rst

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function getSupplierUserId(ByVal _strFilter As String, ByVal OperationMode As String, ByVal Transaction_Id As String) As Result
        Dim rst As New Result
        Dim ds As New DataSet

        Try
            Dim objCommand As New SqlCommand

            objCommand.Parameters.Add("@p_SupplierUserId", SqlDbType.NVarChar).Value = _strFilter
            objCommand.Parameters.Add("@p_OperationMode", SqlDbType.NVarChar).Value = OperationMode
            objCommand.Parameters.Add("@p_Transaction_Id", SqlDbType.NVarChar).Value = Transaction_Id
            rst = objDataBase.FillDataSet("SP_GET_SUPPLIER_USERID_DATA_EXISTS", objCommand)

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

    Public Function GetStartupData(ByVal User_Id As String) As Result
        Dim rst As New Result
        Dim ds As New DataSet

        Try
            Dim objCommand As New SqlCommand
            objCommand.Parameters.Add("@p_User_Id", SqlDbType.NVarChar).Value = User_Id
            rst = objDataBase.FillDataSet("SP_SUPPLIER_STARTUP_DATA", objCommand)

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

    Public Function ActiveDeactiveSupplier(ByVal Supplier_Id As Integer, ByVal Active As Boolean) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Supplier_Request_Master_ID", SqlDbType.Int).Value = Supplier_Id
            objCommand.Parameters.Add("@Active", SqlDbType.Bit).Value = Active
            rst = objDataBase.FillDataSet("SP_Active_Deactive_Supplier", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

#End Region
End Class
