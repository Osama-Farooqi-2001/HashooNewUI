Imports System.Data
Imports System.Data.Sql
Imports System.Data.SqlClient
Imports Microsoft.VisualBasic
Imports Modules.Common
Imports System.Text

Public Class Category_Detail

#Region " Declaration "
    Private objDataBase As New clsSetup()
    Private objDataBase1 As SqlDataAccessLayer
    ''Private objDataBase2 As SqlDataAccessLayer

    'Public Sub New(ByVal connectionString As String)
    '    objDataBase2 = New SqlDataAccessLayer(connectionString)
    'End Sub

#End Region

    Public Function GetCategoryData(ByVal Root_Category_ID As Int64) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim objCommand As New SqlCommand
        Try
            param.Add("Root_Category_ID")
            paramValues.Add(Root_Category_ID)

            rst = objDataBase.FillResultDataSet("SP_SETUP_CATEGORY_MASTER_GET", param, paramValues)
            Return rst

        Catch exs As SqlException
            rst.IsSuccessful = False
            rst.Message = exs.Message
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetCategoryDataMain(ByVal Root_Category_ID As Int64, ByVal Category_ID As Integer) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim objCommand As New SqlCommand
        Try
            param.Add("Root_Category_ID")
            paramValues.Add(Root_Category_ID)

            param.Add("@p_Category_ID")
            paramValues.Add(Category_ID)
            rst = objDataBase.FillResultDataSet("SP_SETUP_CATEGORY_MASTER_GET_MAIN", param, paramValues)
            Return rst

        Catch exs As SqlException
            rst.IsSuccessful = False
            rst.Message = exs.Message
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
    Public Function GetCategoryFirstLevel() As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim objCommand As New SqlCommand
        Try
            
            rst = objDataBase.FillResultDataSet("SP_SETUP_FIRST_LEVEL_CATEGORY", param, paramValues)
            Return rst

        Catch exs As SqlException
            rst.IsSuccessful = False
            rst.Message = exs.Message
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetCategoryRootData(ByVal Root_Category_ID As Int64) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim objCommand As New SqlCommand
        Try
            param.Add("Root_Category_ID")
            paramValues.Add(Root_Category_ID)

            rst = objDataBase.FillResultDataSet("SP_CATEGORY_ROOT_DATA", param, paramValues)
            Return rst

        Catch exs As SqlException
            rst.IsSuccessful = False
            rst.Message = exs.Message
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetCategoryCode(ByVal Category_ID As Int64) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim objCommand As New SqlCommand
        Try
            param.Add("@Category_ID")
            paramValues.Add(Category_ID)

            rst = objDataBase.FillResultDataSet("SP_GET_CATEGORY_CODE", param, paramValues)
            Return rst

        Catch exs As SqlException
            rst.IsSuccessful = False
            rst.Message = exs.Message
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function ImportManualAging(ByVal ImportedData As DataTable, ByRef strMsg As String) As Boolean
        Try

            ''objDataBase2.UpdateByQuery("delete from setup_invoice_aging_report_import")
            Dim strSql As New StringBuilder("")
            Dim idx As Integer = 0
            For Each dr As DataRow In ImportedData.Rows
                strSql = New StringBuilder("")
                ''strSql.Append("INSERT INTO setup_invoice_aging_report_import(Root_Category_ID,COA_ID,Invoice_Date,Payment_Due_Duration,Invoice_Amount) VALUES(")
                strSql.Append("INSERT INTO SETUP_CATEGORY_MASTER(Make_ID,Make_Date,Root_Category_ID,Category_Code,Category_Name) VALUES(")
                strSql.Append("'").Append(dr.Item(0)).Append("',")
                strSql.Append("'").Append(dr.Item(1)).Append("',")
                strSql.Append("'").Append(dr.Item(2)).Append("',")
                strSql.Append("'").Append(dr.Item(3)).Append("',")
                strSql.Append("'").Append(dr.Item(4)).Append("')")
                'strSql.Append("'").Append(DateDiff(DateInterval.Day, CDate(dr.Item(3)), CDate(dr.Item(4)))).Append("',")
                'strSql.Append("'").Append(CDbl(dr.Item(5))).Append("')")
                objDataBase.UpdateByQuery(strSql.ToString)
                idx += 1
            Next

            strMsg = String.Format("{0} rows inserted successfully!", idx)

        Catch exs As SqlException
            strMsg = exs.Message
            Return False
        Catch ex As Exception
            strMsg = ex.Message
            Return False
        End Try
        Return True
    End Function

    Public Function ImportManualItem(ByVal ImportedData As DataTable, ByRef strMsg As String) As Boolean
        Try

            ''objDataBase2.UpdateByQuery("delete from setup_invoice_aging_report_import")
            Dim strSql As New StringBuilder("")
            Dim idx As Integer = 0
            For Each dr As DataRow In ImportedData.Rows
                strSql = New StringBuilder("")
                ''strSql.Append("INSERT INTO setup_invoice_aging_report_import(Root_Category_ID,COA_ID,Invoice_Date,Payment_Due_Duration,Invoice_Amount) VALUES(")
                ''strSql.Append("INSERT INTO SETUP_CATEGORY_MASTER(Make_ID,Make_Date,Root_Category_ID,Category_Code,Category_Name) VALUES(")
                strSql.Append("INSERT INTO INVENTORY_setup_item_master(Make_ID,Make_Date,Is_Active,Item_ID,Name,Category_ID,Measurement_Type,Warehouse_ID,Minimum_Level,Maximum_Level,Reorder_Level,Standard_Price,Item_Type,Is_Serialized,Expenditure_Type_ID) VALUES(")
                strSql.Append("'").Append(dr.Item(0)).Append("',")
                strSql.Append("'").Append(dr.Item(1)).Append("',")
                strSql.Append("'").Append(dr.Item(2)).Append("',")
                strSql.Append("'").Append(dr.Item(3)).Append("',")
                strSql.Append("'").Append(dr.Item(4)).Append("',")
                strSql.Append("'").Append(dr.Item(5)).Append("',")
                strSql.Append("'").Append(dr.Item(6)).Append("',")
                strSql.Append("'").Append(dr.Item(7)).Append("',")
                strSql.Append("'").Append(dr.Item(8)).Append("',")
                strSql.Append("'").Append(dr.Item(9)).Append("',")
                strSql.Append("'").Append(dr.Item(10)).Append("',")
                strSql.Append("'").Append(dr.Item(11)).Append("',")
                strSql.Append("'").Append(dr.Item(12)).Append("',")
                strSql.Append("'").Append(dr.Item(13)).Append("',")
                strSql.Append("'").Append(dr.Item(14)).Append("')")
                'strSql.Append("'").Append(DateDiff(DateInterval.Day, CDate(dr.Item(3)), CDate(dr.Item(4)))).Append("',")
                'strSql.Append("'").Append(CDbl(dr.Item(5))).Append("')")
                objDataBase.UpdateByQuery(strSql.ToString)
                idx += 1
            Next

            strMsg = String.Format("{0} rows inserted successfully!", idx)

        Catch exs As SqlException
            strMsg = exs.Message
            Return False
        Catch ex As Exception
            strMsg = ex.Message
            Return False
        End Try
        Return True
    End Function


    Public Function Asset_Code_Insert(ByVal Major As String, ByVal MajorDesc As String, ByVal Minor As String, ByVal MinorDesc As String, ByVal SubMinor As String, ByVal SubMinorDesc As String) As String
        ''Dim rst As New Result
        Dim rst As String
        Dim objCommand As New SqlCommand
        Try
            'objCommand.Parameters.Add("@Major", SqlDbType.VarChar).Value = Major
            'objCommand.Parameters.Add("@MajorDecs", SqlDbType.VarChar).Value = MajorDesc
            'objCommand.Parameters.Add("@Minor", SqlDbType.VarChar).Value = Minor
            'objCommand.Parameters.Add("@MinorDecs", SqlDbType.VarChar).Value = MinorDesc
            'objCommand.Parameters.Add("@SubMinor", SqlDbType.VarChar).Value = SubMinor
            'objCommand.Parameters.Add("@SubMinorDecs", SqlDbType.VarChar).Value = SubMinorDesc
            Dim params As New ArrayList
            params.Add(New SqlParameter("@Major", Major))
            params.Add(New SqlParameter("@MajorDecs", MajorDesc))
            params.Add(New SqlParameter("@Minor", Minor))
            params.Add(New SqlParameter("@MinorDecs", MinorDesc))
            params.Add(New SqlParameter("@SubMinor", SubMinor))
            params.Add(New SqlParameter("@SubMinorDecs", SubMinorDesc))

            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            '' objCommand.Transaction = trans

            'rst = objDataBase.ExecuteScalar("SP_AMR_MASTER_INSERT", objCommand, False)

            rst = objDataBase.ExecuteNonQuery("SP_ASSET_CODE_INSERT", objCommand)

            Return rst

        Catch ex As Exception
            'rst.IsSuccessful = False
            'rst.Message = ex.Message
            Return rst

        End Try

    End Function

   
    Public Function Insert_Category_Master(ByVal Root_Level_Category_ID As Integer, ByVal Category_Name As String, ByVal Make_ID As String, ByVal COA_ID As String, ByVal Category_Code As String, ByVal COAExpense As String) As String

        Dim rst As String
        Dim objCommand As New SqlCommand
        Try

            Dim params As New ArrayList
            params.Add(New SqlParameter("@Root_Level_Category_ID", Root_Level_Category_ID))
            params.Add(New SqlParameter("@Category_Name", Category_Name))
            params.Add(New SqlParameter("@Make_ID", Make_ID))
            params.Add(New SqlParameter("@COA_ID", COA_ID))
            params.Add(New SqlParameter("@Category_Code", Category_Code))
            params.Add(New SqlParameter("@COAExpense", COAExpense))
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            '' objCommand.Transaction = trans

            'rst = objDataBase.ExecuteScalar("SP_AMR_MASTER_INSERT", objCommand, False)

            rst = objDataBase.ExecuteNonQuery("SP_CATEGORY_INSERT", objCommand)

            Return rst

        Catch ex As Exception

            Return rst

        End Try

    End Function


    Public Function Insert_Category_Updated_Master(ByVal Root_Level_Category_ID As Integer, ByVal Category_Name As String, ByVal Make_ID As String, ByVal COA_ID As String, ByVal CategoryID As Integer, ByVal COAExpense As String) As String

        Dim rst As String
        Dim objCommand As New SqlCommand
        Try

            Dim params As New ArrayList
            params.Add(New SqlParameter("@Root_Level_Category_ID", Root_Level_Category_ID))
            params.Add(New SqlParameter("@Category_Name", Category_Name))
            params.Add(New SqlParameter("@Make_ID", Make_ID))
            params.Add(New SqlParameter("@COA_ID", COA_ID))
            params.Add(New SqlParameter("@CategoryID", CategoryID))
            params.Add(New SqlParameter("@COAExpense", COAExpense))
            Dim param As Object
            For Each param In params
                objCommand.Parameters.Add(param)
            Next
            '' objCommand.Transaction = trans

            'rst = objDataBase.ExecuteScalar("SP_AMR_MASTER_INSERT", objCommand, False)

            rst = objDataBase.ExecuteNonQuery("SP_CATEGORY_UPDATED", objCommand)

            Return rst

        Catch ex As Exception

            Return rst

        End Try

    End Function


End Class
