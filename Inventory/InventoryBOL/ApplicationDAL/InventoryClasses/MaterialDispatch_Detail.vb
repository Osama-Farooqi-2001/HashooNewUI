Imports System.Data
Imports System.Data.Sql
Imports System.Data.SqlClient
Imports Microsoft.VisualBasic

Public Class MaterialDispatch_Detail
#Region " Declaration "

    Private objDataBase As New clsSetup()

#End Region

    Public Function GetStartupData() As DataSet
        Dim _ds As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            _ds = objDataBase.FillDataSet("SP_Material_Dispatch_MASTER_STARTUP_DATA")
            Return _ds
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetItemMasterData(ByVal Status As String) As DataSet
        Dim _ds As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Status")
            paramValues.Add(Status)
            _ds = objDataBase.FillDataSet("SP_GET_ITEM_ALL_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetItemData(ByVal ItemID As String) As DataSet
        Dim _ds As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Item_ID")
            paramValues.Add(ItemID)
            _ds = objDataBase.FillDataSet("SP_GET_ITEM_DATA", param, paramValues)
            Return _ds
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function
End Class
