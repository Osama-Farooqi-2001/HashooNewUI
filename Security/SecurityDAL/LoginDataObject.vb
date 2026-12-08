Imports System.Data.SqlClient
Imports Modules.Common

Public Class LoginDataObject

#Region "Declaration"
    Private objDataBase As SqlDataAccessLayer
#End Region

#Region "Procedures"

    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)

    End Sub
    Public Function GetSupplierIDbyUserID(ByVal userID As String) As Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        param.Add("User_ID")
        paramValues.Add(userID)
        Return objDataBase.FillDataSet("SP_GET_SUPPLIER_BY_USERID", param, paramValues)
    End Function


    Public Function GetEmployeeIDbyUserID(ByVal userID As String) As Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        param.Add("User_ID")
        paramValues.Add(userID)
        Return objDataBase.FillDataSet("[SP_Get_EmployeeID_By_UserID]", param, paramValues)
    End Function
    Public Function ValidateUser(ByVal userID As String, ByVal hashedBytes As Byte()) As Result
        Dim rst As Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("User_ID")
            param.Add("Password")
            paramValues.Add(userID)
            paramValues.Add(hashedBytes)

            rst = objDataBase.FillDataSet("SP_SECURITY_USER_AUTHENTICATE", param, paramValues)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetPendingCount(ByVal userID As String) As Result
        Dim rst As Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try

            If userID = "" Then
                rst = objDataBase.FillDataSet("SP_TRANSACTION_WORKING_COUNT_GET_DATA", param, paramValues)
            Else
                param.Add("User_ID")
                paramValues.Add(userID)
                rst = objDataBase.FillDataSet("SP_TRANSACTION_PENDING_COUNT_GET_DATA", param, paramValues)
            End If

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetPendingCountVendor(ByVal userID As String) As Result
        Dim rst As Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try

            If userID = "" Then
                rst = objDataBase.FillDataSet("SP_TRANSACTION_WORKING_COUNT_GET_DATA", param, paramValues)
            Else
                param.Add("User_ID")
                paramValues.Add(userID)
                rst = objDataBase.FillDataSet("SP_TRANSACTION_PENDING_COUNT_VENDOR_GET_DATA", param, paramValues)
            End If

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetUserRights(ByVal userID As String, ByVal moduleID As Integer) As Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        param.Add("User_ID")
        param.Add("Module_ID")
        paramValues.Add(userID)
        paramValues.Add(moduleID)
        Return objDataBase.FillDataSet("[SP_SECURITY_USER_GET_RIGHTS]", param, paramValues)
    End Function

    Public Function GetUserRightsNew(ByVal userID As String) As Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        param.Add("User_ID")
        ''param.Add("Form_ID")
        paramValues.Add(userID)
        ''paramValues.Add(FormID)
        Return objDataBase.FillDataSet("[SP_SECURITY_USER_GET_RIGHTS_NEW]", param, paramValues)
    End Function


    Public Function GetUserRightByForm(ByVal userID As String, ByVal formID As Integer) As Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        param.Add("User_ID")
        param.Add("Form_ID")
        paramValues.Add(userID)
        paramValues.Add(formID)
        Return objDataBase.FillDataSet("[SP_SECURITY_USER_GET_FORM_RIGHTS]", param, paramValues)
    End Function

    Public Function GetUserRightsAlternate(ByVal userID As String, ByVal moduleID As Integer) As Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        param.Add("User_ID")
        param.Add("Module_ID")
        paramValues.Add(userID)
        paramValues.Add(moduleID)
        Return objDataBase.FillDataSet("[SP_SECURITY_USER_GET_RIGHTS_ALTERATE]", param, paramValues)
    End Function

    Public Function InsertUserLogDetailRecord(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As Object
        Try
            For Each param In params
                objCommand.Parameters.Add(param)
            Next

            rst = objDataBase.ExecuteScalar("SP_USER_LOG_DETAIL_INSERT", objCommand, False)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function
    'Public Function GetInsertUser(ByVal params As ArrayList) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Dim param As Object
    '    Try
    '        For Each param In params
    '            objCommand.Parameters.Add(param)
    '        Next
    '        rst = objDataBase.ExecuteScalar("SP_USER_INSERT_RECORD_BY_COMPUTER", objCommand, False)
    '        Return rst
    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst
    '    Finally
    '        objCommand = Nothing
    '    End Try
    'End Function

    Public Function GetUserLoginReportStartUpData() As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            rst = objDataBase.FillDataSet("SP_USER_LOG_REPORT_STARTUP_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function GetUserLogReport(ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _UserID As String, ByVal _FromDate As String, ByVal _ToDate As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = IIf(_UserID = "", DBNull.Value, _UserID)
            objCommand.Parameters.Add("@From_Date", SqlDbType.VarChar).Value = _FromDate
            objCommand.Parameters.Add("@To_Date", SqlDbType.VarChar).Value = _ToDate

            rst = objDataBase.FillDataSet("SP_USER_LOG_REPORT_DATA", objCommand, _strRecord, _maxRecord, "SECURITY_USER_LOG_DETAIL")
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetConnection() As SqlConnection
        Return objDataBase.Connection
    End Function

    Public Function ValidateIs_Pass_Reset(ByVal user_id As String) As Result
        Dim rst As New Result
        '_RetVal = ""
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@user_id", SqlDbType.VarChar).Value = user_id
            rst = objDataBase.FillDataSet("SP_Validate_Is_Pass_Reset", objCommand)
            Return rst

        Catch ex As Exception
            'Return ex.ToString()
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function ValidateIsUserLoggedIn(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As Object
        Try
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            rst = objDataBase.FillDataSet("ValidateIsUserLoggedIn", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
    Public Function GetUserSessionId(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As Object
        Try
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            rst = objDataBase.FillDataSet("GetUserSessionId", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function
    Public Function GetUserCompaniesDetailData(ByVal params As ArrayList) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As Object
        Try
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            rst = objDataBase.FillDataSet("SP_GET_CHECK_USER_COMPANYS", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

#End Region

#Region "Application Expiry"
#Region "Procedure"
    Public Function GetApplicationExpiry(ByVal EmployeeID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@EmployeeID", SqlDbType.VarChar).Value = EmployeeID
            rst = objDataBase.FillDataSet("GetApplicationExpiryDate", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

#End Region
#End Region

End Class
