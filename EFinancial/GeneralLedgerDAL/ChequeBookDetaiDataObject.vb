Imports System.Data.SqlClient
Imports Modules.Common

Public Class ChequeBookDetaiDataObject
    Private objDataBase As SqlDataAccessLayer
    Public Sub New(ByVal connectionString As String)
        objDataBase = New SqlDataAccessLayer(connectionString)
    End Sub

#Region "Procedure"
    Public Sub UpDateRecords(ByVal data As ArrayList)
        Dim objCommand As New SqlCommand
        objCommand.Parameters.Add("@Cheque_Book_ID", SqlDbType.Decimal).Value = data(0)
        objCommand.Parameters.Add("@Cheque_No", SqlDbType.VarChar).Value = data(1)
        objCommand.Parameters.Add("@Cheque_Amount", SqlDbType.Decimal).Value = data(2)
        objCommand.Parameters.Add("@Cheque_Status", SqlDbType.VarChar).Value = data(3)
        objCommand.Parameters.Add("@Issue_Date", SqlDbType.DateTime).Value = data(4)
        objCommand.Parameters.Add("@Source_Ref_ID", SqlDbType.VarChar).Value = data(5)
        '--------------These Values Don't Exist in this Table--------------------------------
        'objCommand.Parameters.Add("@iIsActive", SqlDbType.TinyInt).Value = 1
        'objCommand.Parameters.Add("@iCreated_By_ID", SqlDbType.VarChar).Value = CreatedByID
        'objCommand.Parameters.Add("@iCreated_Date", SqlDbType.Date).Value = CreatedDate
        'objCommand.Parameters.Add("@iModified_by_Id", SqlDbType.VarChar).Value = ModifiedByID
        'objCommand.Parameters.Add("@iModified_Date", SqlDbType.Date).Value = ModifiedDate
        objDataBase.UpdateBySpParameters("SP_SETUP_CHEQUE_BOOK_DETAIL_INSERT", objCommand)
    End Sub
    '----------------------Record Loading Methods-------------------------------------------
    Public Sub LoadRecords()

    End Sub
    Public Function SelectAllRecord() As DataTable
        Dim tempDataTable As New DataTable
        tempDataTable = objDataBase.GetTableByQuery("select Cheque_Book_Detail_ID,Cheque_Book_id,Cheque_No,Cheque_Amount,Cheque_Status,Issue_Date,Source_Ref_ID from setup_cheque_book_detail")
        Return tempDataTable
    End Function

#End Region
End Class

