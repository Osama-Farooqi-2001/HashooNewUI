Imports System.Data
Imports System.Data.SqlClient
Imports Modules.Common
Public Class clsSetup

#Region "Declaration"
    Private ConnectionString As String
    Dim _myCnn As New SqlConnection
    Dim _myCmd As New SqlCommand
    Private _myAdp As New SqlDataAdapter
    Private _myDs As New DataSet
    Private _myReader As SqlDataReader

#End Region

    'Constructor to Instialize DataBase Connection
    '-----------------------------------------------------------------
    Public Sub New()
        ConnectionString = UserProfileInfo.GetProfile.ConnectionString
        _myCnn.ConnectionString = ConnectionString
    End Sub

    Public Sub New(ByVal _connString As String)
        'ConnectionString = System.Configuration.ConfigurationManager.ConnectionStrings(_connString).ConnectionString
        _myCnn.ConnectionString = _connString
    End Sub

    Public Function Connection() As SqlConnection
        Return _myCnn
    End Function

    Public Function Query(ByVal _strQuery As String) As DataSet
        Try
            '_myCnn = New SqlConnection(_myCnn)
            _myAdp = New SqlDataAdapter
            _myCnn.Open()
            _myAdp.SelectCommand = New SqlCommand(_strQuery, _myCnn)
            _myDs = New DataSet
            _myAdp.Fill(_myDs)

            _myCnn.Close()
            Return _myDs
        Catch ex As Exception
            _myCnn.Close()
            Exit Try
        Finally
            _myDs.Dispose()
            _myCnn.Close()
            '_myCnn = Nothing
            _myAdp.Dispose()
            '_myAdp = Nothing
            '_myDs = Nothing
        End Try

    End Function

    Public Function QueryPartial(ByVal _strQuery As String, ByVal _strRecord As Integer, ByVal _maxRecord As Integer, ByVal _srcTable As String) As DataSet
        Try
            ' _myCnn = New SqlConnection(_strCnn)
            _myAdp = New SqlDataAdapter
            _myCnn.Open()
            _myAdp.SelectCommand = New SqlCommand(_strQuery, _myCnn)
            _myDs = New DataSet
            _myAdp.Fill(_myDs, _strRecord, _maxRecord, _srcTable)

            _myCnn.Close()
            Return _myDs
        Catch ex As Exception
            _myCnn.Close()
            Exit Try
        Finally
            _myCnn.Close()
            '   _myCnn = Nothing
            _myAdp.Dispose()
            '_myAdp = Nothing
            _myDs.Dispose()
            '_myDs = Nothing
        End Try

    End Function

    Public Function QueryTable(ByVal _strQuery As String) As DataTable
        Dim _myTable As New DataTable

        Try
            _myCmd.CommandType = CommandType.Text
            _myCmd.CommandText = _strQuery
            _myCmd.Connection = _myCnn

            If _myCnn.State = ConnectionState.Closed Then
                _myCnn.Open()
                _myTable.Load(_myCmd.ExecuteReader())
                _myCnn.Close()
            Else
                If _myCnn.State = ConnectionState.Open Then
                    _myTable.Load(_myCmd.ExecuteReader())
                    _myCnn.Close()
                End If
            End If

            Return _myTable

        Catch ex As Exception
            ex.ToString()
        Finally
            _myCnn.Close()
        End Try

    End Function

    Public Function QueryTable(ByVal _objCnn As SqlConnection, ByVal _objTrans As SqlTransaction, ByVal _strQuery As String) As DataTable
        Dim _myTable As New DataTable

        Try
            _myCmd = New SqlCommand(_strQuery)
            _myCmd.Transaction = _objTrans
            _myCmd.Connection = _objCnn
            _myCmd.CommandType = CommandType.Text

            If _objCnn.State = ConnectionState.Closed Then
                _objCnn.Open()
                _myTable.Load(_myCmd.ExecuteReader())
                '_objCnn.Close()
            Else
                If _objCnn.State = ConnectionState.Open Then
                    _myTable.Load(_myCmd.ExecuteReader())
                    '   _objCnn.Close()
                End If
            End If

            Return _myTable

        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    Public Function QueryProcedure(ByVal _strCnn As String, ByVal _strSpName As String) As DataTable
        Dim _myTable As New DataTable
        Try
            _myCnn = New SqlConnection(_strCnn)
            '_myAdp = New SqlDataAdapter
            '_myDt = New DataTable
            '_myAdp.SelectCommand = New SQLCommand(_strSpName, _myCnn)
            _myCmd = New SqlCommand(_strSpName, _myCnn)
            _myCmd.CommandType = CommandType.StoredProcedure
            _myCmd.Connection.Open()
            _myReader = _myCmd.ExecuteReader(CommandBehavior.CloseConnection)

            _myTable.Load(_myReader)
            _myCmd.Connection.Close()
            Return _myTable

        Catch ex As Exception
            _myCmd.Connection.Close()
            Exit Try
        Finally
            _myCnn.Close()
            '   _myCnn = Nothing
            _myCmd.Connection.Close()
        End Try

    End Function

    Public Function FillDataSet(ByVal _SpName As String, ByVal params As ArrayList, ByVal paramValues As ArrayList) As DataSet
        Try
            _myCmd = New SqlCommand()
            _myDs = New DataSet
            _myCmd.CommandType = CommandType.StoredProcedure
            _myCmd.CommandText = _SpName
            _myCmd.Connection = _myCnn
            PopulateSqlCommand(_myCmd, params, paramValues)

            _myAdp.SelectCommand = _myCmd
            _myAdp.Fill(_myDs)

            Return _myDs

        Catch ex As Exception
            _myCnn.Close()
            Exit Try
        Finally
            If _myCnn.State = ConnectionState.Open Then
                _myCnn.Close()
            End If
        End Try
    End Function

    Public Function FillDataSet(ByVal _SpName As String) As DataSet
        Try
            _myCmd = New SqlCommand()
            _myDs = New DataSet
            _myCmd.CommandType = CommandType.StoredProcedure
            _myCmd.CommandText = _SpName
            _myCmd.Connection = _myCnn

            _myAdp.SelectCommand = _myCmd
            _myAdp.Fill(_myDs)

            Return _myDs

        Catch ex As Exception
            _myCnn.Close()
            Exit Try
        Finally
            If _myCnn.State = ConnectionState.Open Then
                _myCnn.Close()
            End If
        End Try
    End Function

    Private Sub PopulateSqlCommand(ByVal command As SqlCommand, ByVal params As ArrayList, ByVal paramsValues As ArrayList)
        Dim index As Integer = 0
        For index = 0 To params.Count - 1
            command.Parameters.Add(New SqlParameter(params(index).ToString(), paramsValues(index)))
        Next
    End Sub

    'Public Function ExecuteNonQuery(ByVal _SpName As String, ByVal _objSqlCommand As SqlCommand) As String
    '    Try
    '        _myCmd = _objSqlCommand
    '        _myCmd.CommandType = CommandType.StoredProcedure
    '        _myCmd.CommandText = _SpName
    '        _myCmd.Connection = _myCnn

    '        If _myCnn.State = ConnectionState.Closed Then
    '            _myCnn.Open()
    '            _myCmd.ExecuteNonQuery()
    '            _myCnn.Close()
    '        Else
    '            If _myCnn.State = ConnectionState.Open Then
    '                'objSqlConnection.Open()
    '                _myCmd.ExecuteNonQuery()
    '                _myCnn.Close()
    '            End If
    '        End If

    '        Return "1;The record has been saved successfully!"
    '    Catch ex As Exception
    '        Return "0;" & ex.Message.ToString
    '    Finally
    '        _myCnn.Close()
    '    End Try
    'End Function

    Public Function Insert(ByVal _strQuery As String) As String
        Try
            '_myCnn = New SqlConnection(_strCnn)
            _myCmd = New SqlCommand(_strQuery, _myCnn)
            _myCmd.CommandType = CommandType.Text
            _myCmd.Connection.Open()
            _myCmd.ExecuteNonQuery()
            ''''Dim con As SQLConnection
            ''''Dim cmdExp As SQLCommand

            ''''con = New SQLConnection(System.Configuration.ConfigurationManager.AppSettings("SQLconnectionstring"))
            ''''cmdExp = New SQLCommand(strSQL, con)

            'Add the parameters
            ''''cmdExp.Parameters.Add("@DocumentID", SQLDbType.Int16)
            ''''cmdExp.Parameters.Add("@Nature", SQLDbType.VarChar, 100)
            ''''cmdExp.Parameters(0).Value = CInt(txtDocumentID.Text)
            ''''cmdExp.Parameters(1).Value = Nature

            ''''Dim DocumentIDParam As New SQLParameter("@DocumentID", SqlDbType.Int)
            ''''DocumentIDParam.Value = txtDocumentID.Text
            ''''cmdExp.Parameters.Add(DocumentIDParam)

            _myCmd.Connection.Close()
            _myCnn.Close()
            Return "1;The record has been saved successfully!"

        Catch ex As Exception
            _myCmd.Connection.Close()
            _myCnn.Close()
            Return "0;" & ex.Message.ToString
        Finally
            _myCmd.Connection.Close()
            _myCnn.Close()
            '_myCnn = Nothing
            '_myCmd.Dispose()
            '_myCmd = Nothing
        End Try

    End Function

    Public Function Insert(ByVal _objCnn As SqlConnection, ByVal _objTrans As SqlTransaction, ByVal _strQuery As String) As String
        Try
            _myCmd = New SqlCommand(_strQuery)
            _myCmd.Transaction = _objTrans
            _myCmd.Connection = _objCnn
            _myCmd.CommandType = CommandType.Text
            _myCmd.ExecuteNonQuery()

            Return "1;The record has been saved successfully!"
        Catch ex As Exception
            ' MsgBox(ex.ToString)
            Return "0;" & ex.Message.ToString
        Finally
            '_myCnn.Close()
            '_myCnn = Nothing
            '_myCmd.Connection.Close()
            '_myCmd.Dispose()
            '_myCmd = Nothing
        End Try

    End Function

    Public Function InsertSP(ByVal _objCnn As SqlConnection, ByVal _objTrans As SqlTransaction, ByVal _SPName As String, ByVal params As ArrayList, ByVal paramValues As ArrayList) As String
        Try
            _myCmd = New SqlCommand()
            _myCmd.CommandText = _SPName
            _myCmd.Transaction = _objTrans
            _myCmd.Connection = _objCnn
            _myCmd.CommandType = CommandType.StoredProcedure
            PopulateSqlCommand(_myCmd, params, paramValues)

            _myCmd.ExecuteNonQuery()

            Return "1;The record has been saved successfully!"
        Catch ex As Exception
            Return "0;" & ex.Message.ToString
        Finally
            '_myCnn.Close()
            '_myCnn = Nothing
            '_myCmd.Connection.Close()
            '_myCmd.Dispose()
            '_myCmd = Nothing
        End Try
    End Function

    Public Function ExecuteScalar(ByVal _SpName As String, ByVal _objSqlCommand As SqlCommand, ByVal closeConnection As Boolean) As Result
        'Dim tempTable As DataTable
        'Dim sqlParam As SqlParameter
        Dim rst As New Result
        Try
            _myCmd = _objSqlCommand
            _myCmd.CommandType = CommandType.StoredProcedure
            _myCmd.CommandText = _SpName
            _myCmd.Connection = _myCnn
            _myCmd.CommandTimeout = 5000
            Dim val As Object

            If _myCnn.State = ConnectionState.Closed Then
                _myCnn.Open()
            End If

            val = _myCmd.ExecuteScalar()
            If closeConnection Then
                _myCnn.Close()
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
                _myCnn.Close()
            End If
        End Try
    End Function


    Public Function ExecuteNonQuery(ByVal _SpName As String, ByVal _objSqlCommand As SqlCommand) As String
        Try
            _myCmd = _objSqlCommand
            _myCmd.CommandType = CommandType.StoredProcedure
            _myCmd.CommandText = _SpName
            _myCmd.Connection = _myCnn

            If _myCnn.State = ConnectionState.Closed Then
                _myCnn.Open()
            End If

            _myCmd.ExecuteNonQuery()

            Return "1;The record has been saved successfully!"
        Catch ex As Exception
            Return "0;" & ex.Message.ToString
        End Try
    End Function


    Public Function FillResultDataSet(ByRef _objCnn As SqlConnection, ByRef _objTrans As SqlTransaction, ByVal _SpName As String, ByVal params As ArrayList, ByVal paramValues As ArrayList) As Result
        Dim rst As New Result

        Try
            Dim objSqlCommand As New SqlCommand
            objSqlCommand.CommandType = CommandType.StoredProcedure
            objSqlCommand.CommandText = _SpName
            objSqlCommand.Connection = _objCnn
            objSqlCommand.Transaction = _objTrans
            objSqlCommand.CommandTimeout = 200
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
            'If _myCnn.State = ConnectionState.Open Then
            '    _myCnn.Close()
            'End If

        End Try
    End Function

    Public Function FillResultDataSet(ByVal _SpName As String, ByVal params As ArrayList, ByVal paramValues As ArrayList) As Result
        Dim rst As New Result

        Try
            Dim objSqlCommand As New SqlCommand
            objSqlCommand.CommandType = CommandType.StoredProcedure
            objSqlCommand.CommandText = _SpName
            objSqlCommand.Connection = _myCnn
            objSqlCommand.CommandTimeout = 200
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
            If _myCnn.State = ConnectionState.Open Then
                _myCnn.Close()
            End If

        End Try
    End Function

    Public Function UpdateByQuery(ByVal _sql As String) As Boolean

        _myCmd.CommandType = CommandType.Text
        _myCmd.CommandText = _sql
        _myCmd.Connection = _myCnn
        Try
            If _myCnn.State = ConnectionState.Closed Then
                _myCnn.Open()
            End If
            _myCmd.ExecuteNonQuery()
            _myCnn.Close()
            Return True
        Catch ex As Exception
            _myCnn.Close()
            Return False
        End Try
    End Function

    Public Function FillDataSet(ByVal _SpName As String, ByVal command As SqlCommand) As Result
        Dim rst As New Result

        Try
            Dim objSqlCommand As SqlCommand = command
            objSqlCommand.CommandType = CommandType.StoredProcedure
            objSqlCommand.CommandText = _SpName
            objSqlCommand.CommandTimeout = 200
            objSqlCommand.Connection = _myCnn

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
            If _myCnn.State = ConnectionState.Open Then
                _myCnn.Close()
            End If
        End Try
    End Function

End Class

