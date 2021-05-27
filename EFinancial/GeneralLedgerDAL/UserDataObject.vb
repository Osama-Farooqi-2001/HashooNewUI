Imports Comstar.Modules.Common
Imports System.Data.SqlClient


Public Class UserDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"

    Public Function UpdateRecord(ByVal data As ArrayList) As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = data(0)
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = data(1)
            objCommand.Parameters.Add("@Password", SqlDbType.VarChar).Value = data(2)

            objCommand.Parameters.Add("@Modified_by_ID", SqlDbType.VarChar).Value = data(3)
            objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data(4)

            _RetVal = objDataBase.UpdateBySpParameters("SP_SETUP_USER_MASTER_UPDATE", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SelectEmployeeRecord() As DataTable
        Try
            Dim tempDataTable As New DataTable
            tempDataTable = objDataBase.GetTableByQuery("select Employee_ID,First_Name + ' ' + ISNULL(NULLIF (Middle_Name, '') + ' ', '') + '' + Last_Name 'Employee_Name' from Setup_Employee_Personal_Master order by 2")

            Return tempDataTable
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function UserIDExist(ByVal UserID As String) As Boolean
        Dim tempDataTable As DataTable
        Try
            tempDataTable = objDataBase.GetTableByQuery("select Count(*) Count from Setup_Employee_Personal_Master where User_ID='" & UserID & "'")

            If tempDataTable.Rows(0)(0) = 0 Then
                Return False
            Else
                Return True
            End If

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function SelectAllRecord(ByVal _strFilter As String) As DataTable
        Dim tempDataTable As New DataTable
        Try
            If _strFilter.Trim.Length > 0 Then
                _strFilter = " Where SEPM.Employee_ID = '" & _strFilter & "'"
            End If

            tempDataTable = objDataBase.GetTableByQuery("select SEPM.Employee_ID ,First_Name + ' ' + ISNULL(NULLIF (Middle_Name, '') + ' ', '') + '' + Last_Name 'Employee_Name',User_ID,(CASE WHEN IsActive = 1 THEN 'Yes' ELSE 'No' END) 'IsActive' from Setup_Employee_Personal_Master SEPM " & _strFilter & " order by 1")

            Return tempDataTable

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

#End Region
End Class
