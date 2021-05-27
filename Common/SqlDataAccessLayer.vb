'Created Date :  08 Aug 2007  
'-------------------------------------------------------------------
'Data Access Layer is used to Connect Microsoft SQL Server 2000,2005
'-------------------------------------------------------------------

Imports Microsoft.VisualBasic
Imports System.Data.Sql
Imports System.Data.SqlClient
Imports System.Data
Imports System.Configuration
Imports System.Web

Public Class SqlDataAccessLayer

#Region "Declaration"
    Dim ConnectionString As String
    Dim objSqlConnection As New SqlConnection
    Dim objSqlCommand As New SqlCommand
    Dim objSqlReader As SqlDataReader
#End Region

#Region "Properties"

    Public Property Connection() As SqlConnection
        Get
            Return objSqlConnection
        End Get
        Set(ByVal value As SqlConnection)
            objSqlConnection = value
        End Set
    End Property

#End Region

#Region "Procedure"

    'Constructor to Instialize DataBase Connection
    '-----------------------------------------------------------------
    Public Sub New()
        'ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings("SQLConnectionStringInventory").ConnectionString
        'objSqlConnection.ConnectionString = ConnectionString
        objSqlConnection.ConnectionString = UserProfileInfo.GetProfile.ConnectionString
    End Sub

    Public Sub New(ByVal _connString As String)
        'ConnectionString = ConfigurationManager.ConnectionStrings(_connString).ConnectionString
        'objSqlConnection.ConnectionString = ConnectionString
        objSqlConnection.ConnectionString = _connString
    End Sub

    Public Function QueryTable(ByVal _strQuery As String) As DataTable
        Dim _myTable As New DataTable
        Try
            objSqlCommand.CommandType = CommandType.Text
            objSqlCommand.CommandText = _strQuery
            objSqlCommand.Connection = objSqlConnection

            If objSqlConnection.State = ConnectionState.Closed Then
                objSqlConnection.Open()
                _myTable.Load(objSqlCommand.ExecuteReader())
                objSqlConnection.Close()
            Else
                If objSqlConnection.State = ConnectionState.Open Then
                    _myTable.Load(objSqlCommand.ExecuteReader())
                    objSqlConnection.Close()
                End If
            End If

            Return _myTable

        Catch ex As Exception
            ex.ToString()
        Finally
            objSqlConnection.Close()
        End Try

    End Function

    Public Function Query(ByVal _strQuery As String) As DataSet
        Dim _myAdp As New SqlDataAdapter
        Dim _myDs As New DataSet

        Try
            _myAdp = New SqlDataAdapter
            objSqlConnection.Open()
            _myAdp.SelectCommand = New SqlCommand(_strQuery, objSqlConnection)
            _myDs = New DataSet
            _myAdp.Fill(_myDs)

            objSqlConnection.Close()
            Return _myDs
        Catch ex As Exception
            objSqlConnection.Close()
        End Try

    End Function

    Public Sub SimpleQuery(ByVal _Sql As String)
        Dim tempTable As New DataTable
        objSqlCommand.CommandType = CommandType.Text
        objSqlCommand.CommandText = _Sql
        objSqlCommand.Connection = objSqlConnection
        Try
            If objSqlConnection.State = ConnectionState.Closed Then
                objSqlConnection.Open()
                tempTable.Load(objSqlCommand.ExecuteReader())
                objSqlConnection.Close()
            Else
                If objSqlConnection.State = ConnectionState.Open Then
                    'objSqlConnection.Open()
                    objSqlCommand.ExecuteNonQuery()
                    objSqlConnection.Close()
                End If
            End If
        Catch ex As Exception
            ex.ToString()
            objSqlConnection.Close()
        End Try
    End Sub

    Public Function GetTableByQuery(ByVal _Sql As String) As DataTable
        Dim tempTable As New DataTable
        objSqlCommand.CommandType = CommandType.Text
        objSqlCommand.CommandText = _Sql
        objSqlCommand.Connection = objSqlConnection
        Try
            If objSqlConnection.State = ConnectionState.Closed Then
                objSqlConnection.Open()
                tempTable.Load(objSqlCommand.ExecuteReader())
                objSqlConnection.Close()
            Else
                If objSqlConnection.State = ConnectionState.Open Then
                    'objSqlConnection.Open()
                    tempTable.Load(objSqlCommand.ExecuteReader())
                    objSqlConnection.Close()
                End If
            End If

            Return tempTable

        Catch ex As Exception
            ex.ToString()
        Finally
            objSqlConnection.Close()
        End Try
    End Function

    Public Function GetTableBySp(ByVal _SpName) As DataTable
        Dim tempTable As New DataTable
        objSqlCommand.CommandType = CommandType.StoredProcedure
        objSqlCommand.CommandText = _SpName
        objSqlCommand.Connection = objSqlConnection
        Try
            If objSqlConnection.State = ConnectionState.Closed Then
                objSqlConnection.Open()
                tempTable.Load(objSqlCommand.ExecuteReader())
                objSqlConnection.Close()
            Else
                If objSqlConnection.State = ConnectionState.Open Then
                    'objSqlConnection.Open()
                    tempTable.Load(objSqlCommand.ExecuteReader())
                    objSqlConnection.Close()
                End If
            End If
            Return tempTable
        Catch ex As Exception
            ex.ToString()
            objSqlConnection.Close()
        End Try
    End Function

    Public Function GetTableBySpParameters(ByVal _SpName As String, ByVal objParameter() As SqlParameter) As DataTable

        Dim nCounter As Int16
        Dim tempTable As New DataTable
        objSqlCommand.CommandType = CommandType.StoredProcedure
        objSqlCommand.CommandText = _SpName
        objSqlCommand.Connection = objSqlConnection
        Try
            If Not (objParameter Is Nothing) Then
                For nCounter = 0 To objParameter.Length - 1
                    objSqlCommand.Parameters.Add(objParameter(nCounter))
                Next

                If objSqlConnection.State = ConnectionState.Closed Then
                    objSqlConnection.Open()
                    tempTable.Load(objSqlCommand.ExecuteReader())
                    objSqlConnection.Close()
                Else
                    If objSqlConnection.State = ConnectionState.Open Then
                        'objSqlConnection.Open()
                        tempTable.Load(objSqlCommand.ExecuteReader())
                        objSqlConnection.Close()
                    End If
                End If
            End If

            'If objSqlConnection.State = ConnectionState.Closed Then
            '    objSqlConnection.Open()
            '    tempTable.Load((objSqlCommand.ExecuteReader())
            '    objSqlConnection.Close()
            'Else
            '    If objSqlConnection.State = ConnectionState.Open Then
            '        'objSqlConnection.Open()
            '        tempTable.Load((objSqlCommand.ExecuteReader())
            '        objSqlConnection.Close()
            '    End If
            'End If
            Return tempTable
            'Return objSqlCommand            
        Catch ex As Exception
            ex.ToString()
            objSqlConnection.Close()
        End Try
    End Function

    '-------------------------------------------------------------
    'Region For Updation
    '-------------------------------------------------------------
    Public Sub UpdateBySql(ByVal _sql As String)

        Dim tempTable As New DataTable
        objSqlCommand.CommandType = CommandType.Text
        objSqlCommand.CommandText = _sql
        objSqlCommand.Connection = objSqlConnection
        Try

            If objSqlConnection.State = ConnectionState.Closed Then
                objSqlConnection.Open()
                tempTable.Load(objSqlCommand.ExecuteReader())
                objSqlConnection.Close()
            Else
                If objSqlConnection.State = ConnectionState.Open Then
                    'objSqlConnection.Open()
                    objSqlCommand.ExecuteNonQuery()
                    objSqlConnection.Close()
                End If
            End If
        Catch ex As Exception
            ex.ToString()
            objSqlConnection.Close()
        End Try
    End Sub
    Public Function UpdateByQuery(ByVal _sql As String) As Boolean
        objSqlCommand.CommandType = CommandType.Text
        objSqlCommand.CommandText = _sql
        objSqlCommand.Connection = objSqlConnection
        Try
            If objSqlConnection.State = ConnectionState.Closed Then
                objSqlConnection.Open()
            End If
            objSqlCommand.ExecuteNonQuery()
            objSqlConnection.Close()
            Return True
        Catch ex As Exception
            objSqlConnection.Close()
            Return False
        End Try
    End Function

    Public Sub UpdateRecordByDs(ByVal dTable As DataTable, ByVal _Sql As String)
        Try
            Dim objDataSet As New DataSet
            Dim objmyAdapter As New SqlDataAdapter
            objmyAdapter.SelectCommand = New SqlCommand(_Sql, objSqlConnection)
            Dim builder As SqlCommandBuilder = New SqlCommandBuilder(objmyAdapter)
            objSqlConnection.Open()
            'objmyAdapter.Fill(objDataSet)
            'objDataSet.Tables.Add(dTable)
            objmyAdapter.Update(dTable)

        Catch ex As Exception
            ex.ToString()
        End Try

    End Sub

    Public Function UpdateBySpParameters(ByVal _SpName As String, ByVal _objSqlCommand As SqlCommand) As String
        Dim tempTable As New DataTable
        Dim sqlParam As New SqlParameter

        Try
            objSqlCommand = _objSqlCommand
            objSqlCommand.CommandType = CommandType.StoredProcedure
            objSqlCommand.CommandText = _SpName
            objSqlCommand.Connection = objSqlConnection
            Dim val As Object

            If objSqlConnection.State = ConnectionState.Closed Then
                objSqlConnection.Open()
            End If

            val = objSqlCommand.ExecuteScalar()
            objSqlConnection.Close()
            If val = -1 Then
                Return "0;" & "Can not execute query"
            Else

                Return val & ";The record has been saved successfully!"
            End If

        Catch ex As Exception
            Return "0;" & ex.Message.ToString
        Finally
            objSqlConnection.Close()
        End Try
    End Function

    Public Function ExecuteScalar(ByVal _SpName As String, ByVal _objSqlCommand As SqlCommand, ByVal closeConnection As Boolean) As Result
        'Dim tempTable As DataTable
        'Dim sqlParam As SqlParameter
        Dim rst As New Result
        Try
            objSqlCommand = _objSqlCommand
            objSqlCommand.CommandType = CommandType.StoredProcedure
            objSqlCommand.CommandText = _SpName
            objSqlCommand.Connection = objSqlConnection

            Dim val As Object

            If objSqlConnection.State = ConnectionState.Closed Then
                objSqlConnection.Open()
            End If

            val = objSqlCommand.ExecuteScalar()
            If closeConnection Then
                objSqlConnection.Close()
            End If

            If val = -1 Then
                rst.IsSuccessful = 0
                rst.Message = "Can not execute query!"
                Return rst
            Else
                rst.IsSuccessful = True
                rst.Identity = val
                rst.Message = "The record has been saved successfully!"
                Return rst
            End If

        Catch ex As Exception
            rst.IsSuccessful = 0
            rst.Message = ex.Message.ToString
            Return rst
        Finally
            If closeConnection Then
                objSqlConnection.Close()
            End If
        End Try
    End Function

    Public Function ExecuteNonQuery(ByVal _SpName As String, ByVal _objSqlCommand As SqlCommand, ByVal closeConnection As Boolean) As Result
        ' Dim nCounter As Integer
        Dim tempTable As New DataTable
        Dim sqlParam As New SqlParameter
        Dim rst As New Result
        Try
            objSqlCommand = _objSqlCommand
            objSqlCommand.CommandType = CommandType.StoredProcedure
            objSqlCommand.CommandText = _SpName
            objSqlCommand.Connection = objSqlConnection
            Dim val As Object

            If objSqlConnection.State = ConnectionState.Closed Then
                objSqlConnection.Open()
            End If

            val = objSqlCommand.ExecuteNonQuery()
            If closeConnection Then
                objSqlConnection.Close()
            End If
            rst.IsSuccessful = True
            rst.Identity = val
            rst.Message = "The record has been saved successfully!"
            Return rst
            'If val = -1 Then
            '    rst.IsSuccessful = 0
            '    rst.Message = "Can not execute query!"

            '    Return rst
            'Else
            '    rst.IsSuccessful = True
            '    rst.Identity = val
            '    rst.Message = "The record has been saved successfully!"
            '    Return rst

            'End If

        Catch ex As Exception
            rst.IsSuccessful = 0
            rst.Message = ex.Message.ToString
            Return rst

        Finally
            If closeConnection Then
                objSqlConnection.Close()
            End If
        End Try
    End Function

    Private Sub PopulateSqlCommand(ByVal command As SqlCommand, ByVal params As ArrayList, ByVal paramsValues As ArrayList)
        Dim index As Integer = 0
        For index = 0 To params.Count - 1
            command.Parameters.Add(New SqlParameter(params(index).ToString(), paramsValues(index)))
        Next
    End Sub

    Public Function FillDataSet(ByVal _SpName As String, ByVal params As ArrayList, ByVal paramValues As ArrayList) As Result
        Dim rst As New Result

        Try
            Dim objSqlCommand As New SqlCommand
            objSqlCommand.CommandType = CommandType.StoredProcedure
            objSqlCommand.CommandText = _SpName
            objSqlCommand.Connection = objSqlConnection
            objSqlCommand.CommandTimeout = 600
            PopulateSqlCommand(objSqlCommand, params, paramValues)

            Dim da As New SqlDataAdapter(objSqlCommand)
            Dim ds As New DataSet
            da.Fill(ds)

            rst.IsSuccessful = True
            rst.ResultSet = ds
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            If objSqlConnection.State = ConnectionState.Open Then
                objSqlConnection.Close()
            End If

        End Try
    End Function

    Public Function FillDataSet(ByVal _SpName As String, ByVal command As SqlCommand) As Result
        Dim rst As New Result

        Try
            Dim objSqlCommand As SqlCommand = command
            objSqlCommand.CommandType = CommandType.StoredProcedure
            objSqlCommand.CommandText = _SpName
            objSqlCommand.CommandTimeout = 600
            objSqlCommand.Connection = objSqlConnection

            Dim da As New SqlDataAdapter(objSqlCommand)
            Dim ds As New DataSet
            da.Fill(ds)

            rst.IsSuccessful = True
            rst.ResultSet = ds
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            If objSqlConnection.State = ConnectionState.Open Then
                objSqlConnection.Close()
            End If
        End Try
    End Function

    Public Function FillDataSet(ByVal _SpName As String, ByVal command As SqlCommand, ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _srcTable As String) As Result
        Dim rst As New Result
        Try
            Dim objSqlCommand As SqlCommand = command
            objSqlCommand.CommandType = CommandType.StoredProcedure
            objSqlCommand.CommandText = _SpName
            objSqlCommand.Connection = objSqlConnection

            Dim da As New SqlDataAdapter(objSqlCommand)
            Dim ds As New DataSet
            da.SelectCommand.CommandTimeout = 5000
            da.Fill(ds, _strRecord, _maxRecord, _srcTable)

            rst.IsSuccessful = True
            rst.ResultSet = ds
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            If objSqlConnection.State = ConnectionState.Open Then
                objSqlConnection.Close()
            End If
        End Try
    End Function

    Public Function FillDataSet(ByVal _strQuery As String, ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _srcTable As String) As DataSet
        Try
            Dim da As New SqlDataAdapter(objSqlCommand)
            Dim ds As New DataSet
            da.SelectCommand = New SqlCommand(_strQuery, objSqlConnection)
            da.Fill(ds, _strRecord, _maxRecord, _srcTable)
            Return ds

        Catch ex As Exception
            objSqlConnection.Close()
        Finally
            If objSqlConnection.State = ConnectionState.Open Then
                objSqlConnection.Close()
            End If
        End Try
    End Function

    Public Function FillDataSet(ByVal _strQuery As String) As DataSet
        Try
            Dim da As New SqlDataAdapter(objSqlCommand)
            Dim ds As New DataSet
            da.SelectCommand = New SqlCommand(_strQuery, objSqlConnection)
            da.Fill(ds)
            Return ds

        Catch ex As Exception
            objSqlConnection.Close()
        Finally
            If objSqlConnection.State = ConnectionState.Open Then
                objSqlConnection.Close()
            End If
        End Try
    End Function

    Public Function FillDataSet(ByVal _SpName As String, ByVal command As SqlCommand, ByVal closeConnection As Boolean) As Result
        Dim rst As New Result

        Try
            Dim objSqlCommand As SqlCommand = command
            objSqlCommand.CommandType = CommandType.StoredProcedure
            objSqlCommand.CommandText = _SpName
            objSqlCommand.Connection = objSqlConnection

            Dim da As New SqlDataAdapter(objSqlCommand)
            Dim ds As New DataSet
            da.Fill(ds)

            rst.IsSuccessful = True
            rst.ResultSet = ds
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            If closeConnection = True Then
                If objSqlConnection.State = ConnectionState.Open Then
                    objSqlConnection.Close()
                End If
            End If

        End Try
    End Function

    Public Function Insert(ByVal _strQuery As String) As String
        Try
            objSqlCommand = New SqlCommand(_strQuery, objSqlConnection)
            objSqlCommand.CommandType = CommandType.Text
            objSqlCommand.Connection.Open()
            objSqlCommand.ExecuteNonQuery()
            objSqlCommand.Connection.Close()
            objSqlConnection.Close()
            Return "1;The record has been saved successfully!"

        Catch ex As Exception
            objSqlCommand.Connection.Close()
            objSqlConnection.Close()
            Return "0;" & ex.Message.ToString
        Finally
            objSqlCommand.Connection.Close()
            objSqlConnection.Close()
        End Try

    End Function

    Public Function Insert(ByVal _objCnn As SqlConnection, ByVal _objTrans As SqlTransaction, ByVal _strQuery As String) As String
        Try
            objSqlCommand = New SqlCommand(_strQuery)
            objSqlCommand.Transaction = _objTrans
            objSqlCommand.Connection = _objCnn
            objSqlCommand.CommandType = CommandType.Text
            objSqlCommand.ExecuteNonQuery()

            Return "1;The record has been saved successfully!"
        Catch ex As Exception
            Return "0;" & ex.Message.ToString
        End Try

    End Function

#End Region

End Class
