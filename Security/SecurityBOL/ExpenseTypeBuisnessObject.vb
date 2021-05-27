Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports Modules.Common
Imports Security.SecurityDAL

Public Class ExpenseTypeBuisnessObject

#Region "Declarations"

    Private ExpenseTypeDO As New ExpenseTypeDataObject(Connections.SECURITY)
    Private _ExpenseTypeID As Integer
    Private _ExpenseTypeName As String
    Private _COA_ID As String
    Private _Description As String
    Private _IsActive As Boolean
#End Region

#Region "Property"

    Public Property ExpenseTypeID() As Integer
        Get
            Return _ExpenseTypeID
        End Get
        Set(ByVal value As Integer)
            _ExpenseTypeID = value
        End Set
    End Property

    Public Property ExpenseTypeName() As String
        Get
            Return _ExpenseTypeName
        End Get
        Set(ByVal value As String)
            _ExpenseTypeName = value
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

    Public Property COA_ID() As String
        Get
            Return _COA_ID
        End Get
        Set(ByVal value As String)
            _COA_ID = value
        End Set
    End Property

    Public Property Is_Active() As Boolean
        Get
            Return _IsActive
        End Get
        Set(ByVal value As Boolean)
            _IsActive = value
        End Set
    End Property


#End Region

#Region "Procedures"

    Public Function InsertExpenseType(ByVal dtExpenseCOADetail As DataTable) As Result
        Dim con As SqlConnection = ExpenseTypeDO.GetConnection()
        Try
            Dim params As New ArrayList
            Dim rst, rst1 As Result
            Dim detailParams As ArrayList
            Dim dr As DataRow

            params.Add(New SqlParameter("@Expense_Type_Name", Me.ExpenseTypeName))
            'params.Add(New SqlParameter("@COA_ID", Me.COA_ID))
            params.Add(New SqlParameter("@Description", Me.Description))
            params.Add(New SqlParameter("@Is_Active", Me.Is_Active))

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()

            rst = ExpenseTypeDO.InsertExpenseType(params, trans)
            If rst.IsSuccessful Then
                For Each dr In dtExpenseCOADetail.Rows
                    If Not dr(0) Is System.DBNull.Value Then
                        detailParams = Me.GetDetailParams(rst.Identity, dr)
                        rst1 = ExpenseTypeDO.InsertExpenseCOADetail(detailParams, trans)

                        If Not rst1.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst1
                        End If
                    End If
                Next
                trans.Commit()
                con.Close()
                Return rst
            Else
                trans.Rollback()
                con.Close()
                Return rst
            End If
        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            con.Close()
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Private Function GetDetailParams(ByVal ETID As Long, ByVal dr As DataRow) As ArrayList

        Dim params As New ArrayList
        params.Add(New SqlParameter("@Expense_Type_ID", ETID))
        params.Add(New SqlParameter("@Department_ID", dr("Department_ID")))
        params.Add(New SqlParameter("@COA_ID", dr("COA_ID")))
        Return params
    End Function

    Public Function UpdateExpenseType(ByVal dtExpenseCOADetail As DataTable) As Result
        Dim con As SqlConnection = ExpenseTypeDO.GetConnection()
        Try
            Dim rst, rst1, rst2 As Result
            Dim detailParams As ArrayList
            Dim dr As DataRow

            Dim params As New ArrayList

            params.Add(New SqlParameter("@Expense_Type_ID", Me.ExpenseTypeID))
            params.Add(New SqlParameter("@Expense_Type_Name", Me.ExpenseTypeName))
            'params.Add(New SqlParameter("@COA_ID", Me.COA_ID))
            params.Add(New SqlParameter("@Description", Me.Description))
            params.Add(New SqlParameter("@Is_Active", Me.Is_Active))

            con.Open()
            Dim trans As SqlTransaction = con.BeginTransaction()

            rst = ExpenseTypeDO.UpdateExpenseType(params, trans)
            If rst.IsSuccessful Then
                rst1 = ExpenseTypeDO.DeleteExpenseCOADetail(Me.ExpenseTypeID, trans)
                If Not rst1.IsSuccessful Then
                    trans.Rollback()
                    con.Close()
                    Return rst1
                End If

                For Each dr In dtExpenseCOADetail.Rows
                    If Not dr(0) Is System.DBNull.Value Then
                        detailParams = Me.GetDetailParams(ExpenseTypeID, dr)
                        rst2 = ExpenseTypeDO.InsertExpenseCOADetail(detailParams, trans)

                        If Not rst2.IsSuccessful Then
                            trans.Rollback()
                            con.Close()
                            Return rst2
                        End If
                    End If
                Next
                trans.Commit()
                con.Close()
                Return rst
            Else
                trans.Rollback()
                con.Close()
                Return rst
            End If
        Catch ex As Exception
            Dim rst As New Result
            rst.IsSuccessful = False
            rst.Message = ex.Message
            con.Close()
            Return rst
        Finally
            con.Close()
        End Try
    End Function

    Public Function GetExpenseTypeData() As Result
        Return ExpenseTypeDO.GetExpenseTypeMasterData()
    End Function

    Public Function GetExpenseTypeCOADetail(ByVal ExpenseTypeID As Integer) As Result
        Return ExpenseTypeDO.GetExpenseTypeCOADetail(ExpenseTypeID)
    End Function

    Public Function GetDetailStartUpData() As Result
        Return ExpenseTypeDO.GetDetailStartUpData()
    End Function

    Public Function GetCOA() As Result
        Return ExpenseTypeDO.GetCOA()
    End Function



#End Region
End Class

