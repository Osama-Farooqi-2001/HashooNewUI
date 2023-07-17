Imports System.Data
Imports System.Data.Sql
Imports System.Data.SqlClient
Imports Microsoft.VisualBasic
Imports Modules.Common
Imports Procurement.ProcurementBOL


Public Class MRR_Detail

#Region " Declaration "

    'Private objDataBase As New clsSetup()
    Private objDataBase As SqlDataAccessLayer = New SqlDataAccessLayer(Connections.INVENTORY)
    Private saBO As New SystemActivityBusinessObject()

#End Region

    Public Function GetStartUpData(ByVal userid As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = userid
            rst = objDataBase.FillDataSet("SP_GET_ISSUE_REQUEST_STARTUP_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function MONTHCHECKBYUSERDETAIL(ByVal BalanceDate As DateTime, ByVal Property_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Date", SqlDbType.VarChar).Value = BalanceDate
            objCommand.Parameters.Add("@Property_ID", SqlDbType.VarChar).Value = Property_ID
            rst = objDataBase.FillDataSet("SP_MONTH_CHECK_BY_USER_DETAIL", objCommand)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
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
    Public Function GetMostFrequentItemsIssueRequest(ByVal ItemIDs As String, ByVal Form_Id As Integer, ByVal Row_Index As Integer, ByVal Store_ID As Integer, Optional ByVal mrrDate As Nullable(Of Date) = Nothing) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_ItemIDs", SqlDbType.NVarChar).Value = ItemIDs
            objCommand.Parameters.Add("@Form_Id", SqlDbType.Int).Value = Form_Id
            objCommand.Parameters.Add("@Row_Index", SqlDbType.Int).Value = Row_Index
            objCommand.Parameters.Add("@p_Store_ID", SqlDbType.Int).Value = Store_ID
            objCommand.Parameters.Add("@MRR_Date", SqlDbType.Date).Value = mrrDate
            rst = objDataBase.FillDataSet("SP_GET_MOST_FREQUENT_ITEMS_ARTICLE_ISSUE_REQUEST", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetCatalogSearchItem(ByVal ItemID As String, ByVal Store_ID As Integer, Optional ByVal mrrDate As Nullable(Of Date) = Nothing) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@p_ItemID", SqlDbType.NVarChar).Value = ItemID
            objCommand.Parameters.Add("@p_Store_ID", SqlDbType.Int).Value = Store_ID
            objCommand.Parameters.Add("@MRR_Date", SqlDbType.Date).Value = mrrDate
            rst = objDataBase.FillDataSet("SP_GET_SEARCH_FILTER_ISSUE_REQUEST_BY_ITEM", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GETITEMBYCATEGORY(ByVal CategoryID As Integer, ByVal ItemIDs As String, ByVal Form_ID As Integer, ByVal Row_Index As Integer, ByVal Store_ID As Integer, Optional ByVal mrrDate As Nullable(Of Date) = Nothing) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Category_ID", SqlDbType.Int).Value = CategoryID
            objCommand.Parameters.Add("@p_ItemIDs", SqlDbType.NVarChar).Value = ItemIDs
            objCommand.Parameters.Add("@p_Store_ID", SqlDbType.Int).Value = Store_ID
            objCommand.Parameters.Add("@Form_Id", SqlDbType.Int).Value = Form_ID
            objCommand.Parameters.Add("@Row_Index", SqlDbType.Int).Value = Row_Index
            objCommand.Parameters.Add("@MRR_Date", SqlDbType.Date).Value = mrrDate
            rst = objDataBase.FillDataSet("SP_ISSUE_REQUEST_GET_ITEM_BY_CATEGORY", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GET_SELECTED_ITEM_LIST(ByVal Property_ID As Integer, ByVal IRID As String, ByVal ItemIds As String, ByVal Store_ID As Integer, Optional ByVal mrrDate As Nullable(Of DateTime) = Nothing) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_IRID", SqlDbType.NVarChar).Value = IRID
            objCommand.Parameters.Add("@p_ItemIDs", SqlDbType.NVarChar).Value = ItemIds
            objCommand.Parameters.Add("@Store_ID", SqlDbType.Int).Value = Store_ID
            objCommand.Parameters.Add("@MRR_Date", SqlDbType.DateTime).Value = mrrDate
            objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID
            rst = objDataBase.FillDataSet("SP_GET_ISSUE_REQUEST_ITEM_DETAIL_ITEM_ID", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetIssueNoteValidation(ByVal Issue_Request_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Issue_Request_ID", SqlDbType.Int).Value = Convert.ToInt32(Issue_Request_ID)
            rst = objDataBase.FillDataSet("SP_ISSUE_NOTE_VALIDATE", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetItemSearchIssueRequest(ByVal Store_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Store_ID", SqlDbType.Int).Value = Convert.ToInt32(Store_ID)
            rst = objDataBase.FillDataSet("SP_ISSUE_REQUEST_SEARCH_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetItemSearchIssueRequestByStoreID(ByVal Store_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Store_ID", SqlDbType.Int).Value = Convert.ToInt32(Store_ID)
            rst = objDataBase.FillDataSet("SP_ISSUE_REQUEST_SEARCH_DATA_BY_STORE_ID", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SP_GET_ITEM_DETAIL_ISSUE_REQUEST(ByVal Category_ID As Integer, ByVal Store_ID As String, Optional ByVal mrrDate As Nullable(Of Date) = Nothing) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Category_ID", SqlDbType.Int).Value = Category_ID
            objCommand.Parameters.Add("@MRR_Date", SqlDbType.Date).Value = mrrDate
            objCommand.Parameters.Add("@Store_ID", SqlDbType.Int).Value = Convert.ToInt32(Store_ID)
            rst = objDataBase.FillDataSet("SP_GET_ITEM_DETAIL_ISSUE_REQUEST", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetSourceItemDetailData(ByVal _SourceTransactionID As String) As DataSet
        ''Dim rst As New Result
        Dim _ds As New DataSet
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            objCommand.Parameters.Add("@SalesOrderTransactionID", SqlDbType.VarChar).Value = _SourceTransactionID

            param.Add("@SalesOrderTransactionID")
            paramValues.Add(_SourceTransactionID)
            ''_ds = objDataBase.FillDataSet("SP_GET_ITEM_DATA", param, paramValues)

            ''rst = objDataBase.FillDataSet("SP_MATERIAL_PROCUREMENT_REQUEST_SOURCE_PHF_GET_ITEM_DATA", objCommand)
            '_ds = objDataBase.FillDataSet("SP_MRR_SOURCE_SALESORDER_GET_ITEM_DATA", param, paramValues)

            Return _ds
        Catch ex As Exception
            ex.ToString()
        End Try

    End Function

    'Public Function GetSiteMasterData(ByVal _TypeID As String, ByVal _ID As Integer) As DataSet
    '    Dim param As New ArrayList
    '    Dim paramValues As New ArrayList
    '    Dim _ds As DataSet
    '    Try
    '        param.Add("Type_ID")
    '        param.Add("ID")
    '        paramValues.Add(_TypeID)
    '        paramValues.Add(_ID)

    '        _ds = objDataBase.FillDataSet("SP_SITE_MASTER_DATA", param, paramValues)
    '        Return _ds

    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try
    'End Function

    'Public Function GetItemAllData() As DataSet
    '    Dim _ds As DataSet
    '    Try

    '        '_ds = objDataBase.FillDataSet("SP_MRR_GET_SERVICE_ITEM_DATA")
    '        _ds = objDataBase.FillDataSet("SP_GET_ITEM_ALL_DATA")
    '        Return _ds

    '    Catch ex As Exception
    '        ex.ToString()
    '    End Try
    'End Function
    Public Function GetItemAllData(ByVal storeID As Long, Optional ByVal mrrDate As Nullable(Of Date) = Nothing) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@StoreID", SqlDbType.BigInt).Value = storeID
            objCommand.Parameters.Add("@MRR_Date", SqlDbType.Date).Value = mrrDate
            rst = objDataBase.FillDataSet("SP_GET_ITEM_DETAILS_DATA", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetIssueRequestData(ByVal issueRequestID As Long) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Issue_Request_ID", SqlDbType.BigInt).Value = issueRequestID
            rst = objDataBase.FillDataSet("SP_MRR_GET_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function GetCategoryIDByItemSearch(ByVal Item_ID As String, ByVal Category_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = Item_ID
            objCommand.Parameters.Add("@C_Id", SqlDbType.VarChar).Value = Category_ID
            rst = objDataBase.FillDataSet("SP_AMR_GET_CATEGORY_ITEM_SEARCH_DATA", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetItemByPRClone(ByVal Property_ID As Integer, ByVal Department_ID As Integer, ByVal Store_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Property_ID", SqlDbType.Int).Value = Property_ID
            objCommand.Parameters.Add("@p_Department_ID", SqlDbType.Int).Value = Department_ID
            objCommand.Parameters.Add("@p_Store_ID", SqlDbType.Int).Value = Store_ID
            rst = objDataBase.FillDataSet("SP_GET_ITEM_BY_PRCLONE_ISSUE_REQUEST", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function PRCloneByPRID(ByVal IRID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@IR_ID", SqlDbType.Int).Value = IRID
            rst = objDataBase.FillDataSet("SP_GET_PRCLONE_ISSUE_REQUEST_BY_ITEM", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetSearchItemPRClone(ByVal Store_ID As Integer, ByVal Property_ID As Integer, ByVal Department_ID As Integer, ByVal Required_Type As String, ByVal Item_Name As String, ByVal Item_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@p_Store_ID", SqlDbType.Int).Value = Store_ID
            objCommand.Parameters.Add("@p_Required_Type", SqlDbType.NVarChar).Value = Required_Type
            objCommand.Parameters.Add("@p_Department_ID", SqlDbType.Int).Value = Department_ID
            objCommand.Parameters.Add("@p_branch_ID", SqlDbType.Int).Value = Property_ID
            objCommand.Parameters.Add("@p_Item_Name", SqlDbType.NVarChar).Value = Item_Name
            objCommand.Parameters.Add("@p_Item_ID", SqlDbType.NVarChar).Value = Item_ID
            rst = objDataBase.FillDataSet("SP_GET_SEARCH_FILTER_ISSUE_REQUEST_PRCLONE_BY_ITEM", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GET_IS_PERECIABLE_ITEM(ByVal Property_ID As Integer, ByVal Store_ID As String, Optional ByVal mrrDate As Nullable(Of Date) = Nothing) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Store_ID", SqlDbType.Int).Value = Convert.ToInt32(Store_ID)
            objCommand.Parameters.Add("@MRR_Date", SqlDbType.Date).Value = mrrDate
            objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID
            rst = objDataBase.FillDataSet("SP_GET_PERISIABLE_ITEM_ISSUE_REQUEST", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

    Public Function GetCategory(ByVal Store_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Store_ID", SqlDbType.BigInt).Value = Store_ID
            rst = objDataBase.FillDataSet("SP_GET_THIRD_LEVEL_CATEGORY_ISSUE_REQUEST", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function
   

    Public Function GetMRRDetail2Data(ByVal _TransactionID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Transaction_ID")
            paramValues.Add(_TransactionID)

            '_ds = objDataBase.FillDataSet("SP_MRR_DETAIL2_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetPHOldData(ByVal _TransactionID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Transaction_ID")
            paramValues.Add(_TransactionID)

            '_ds = objDataBase.FillDataSet("SP_PROJECT_HANDOVER_OLD_GET_STARTUP_DATA", param, paramValues)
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
            '_ds = objDataBase.FillDataSet("SP_GET_ITEM_ALL_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetItemData(ByVal ItemID As String) As DataSet
        Dim _ds As New DataSet
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Item_ID")
            paramValues.Add(ItemID)
            '_ds = objDataBase.FillDataSet("SP_GET_ITEM_DATA", param, paramValues)
            Return _ds
        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetApprovalSequence(ByVal Form_ID As Integer, ByVal Branch_ID As Integer, ByVal StoreID As Integer, ByVal Approval_Sequence As Integer, ByVal IsLatsApproval As Boolean)
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@p_Form_ID", SqlDbType.Int).Value = Form_ID
            objCommand.Parameters.Add("@p_Property_ID", SqlDbType.Int).Value = Branch_ID
            objCommand.Parameters.Add("@p_Store_ID", SqlDbType.Int).Value = StoreID
            objCommand.Parameters.Add("@p_Approval_Sequence", SqlDbType.Int).Value = Approval_Sequence
            objCommand.Parameters.Add("@p_Is_LastApproval", SqlDbType.Bit).Value = IsLatsApproval

            rst = objDataBase.FillDataSet("SP_GET_F_CODE_FOR_RECEIPT_APPROVAL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetSupervisor(ByVal Emp_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@OrderForEmp_ID", SqlDbType.NVarChar).Value = Emp_ID
            rst = objDataBase.FillDataSet("SP_AMR_INITIAL_ROUTING_TO_SUPERVISOR", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function


    Public Function GetSupervisorIR(ByVal Emp_ID As String, ByVal Required_for_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@OrderForEmp_ID", SqlDbType.NVarChar).Value = Emp_ID
            objCommand.Parameters.Add("@Required_for_ID", SqlDbType.Int).Value = Required_for_ID
            rst = objDataBase.FillDataSet("SP_IR_INITIAL_ROUTING_TO_SUPERVISOR", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetIRTransactionID(ByVal AMRID As Integer, ByVal Prefix As String) As Result
        Dim rst As New Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("@AMRID")
            param.Add("@Prefix")
            paramValues.Add(AMRID)
            paramValues.Add(Prefix)

            rst = objDataBase.FillDataSet("SP_AMR_GET_TRANSACTION_ID", param, paramValues)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try

    End Function

    Public Function UpdateMasterRecord(ByVal MRRID As Long, ByVal branchID As Long, ByVal materialRequiredDate As DateTime, ByVal requestDepartmentID As Long, ByVal requiredForID As Long, ByVal requiredType As String, ByVal editID As String, ByVal storeID As Long, ByVal itemDetails As DataTable, ByVal userID As String, ByVal FormID As Integer, ByVal Activity_Type_ID As Integer, ByVal sentTo As Integer, ByVal sentComments As String, ByVal RoutingReason As Integer, ByVal Master_Comments As String, ByVal Meal_Period_ID As Integer, ByVal Meal_Type_ID As Integer, Optional ByVal CheckBy As String = "") As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@MRRID", SqlDbType.BigInt).Value = MRRID
            objCommand.Parameters.Add("@Branch_ID", SqlDbType.BigInt).Value = branchID
            objCommand.Parameters.Add("@Material_Required_Date", SqlDbType.DateTime).Value = materialRequiredDate
            objCommand.Parameters.Add("@Request_By_Department", SqlDbType.BigInt).Value = requestDepartmentID
            objCommand.Parameters.Add("@Required_For_ID", SqlDbType.BigInt).Value = requiredForID
            objCommand.Parameters.Add("@Required_For_Type", SqlDbType.VarChar).Value = requiredType
            objCommand.Parameters.Add("@Edit_ID", SqlDbType.VarChar).Value = editID
            objCommand.Parameters.Add("@CheckBy", SqlDbType.VarChar).Value = CheckBy
            objCommand.Parameters.Add("@Store_ID", SqlDbType.BigInt).Value = storeID
            objCommand.Parameters.Add("@Master_Comments", SqlDbType.NVarChar).Value = Master_Comments
            objCommand.Parameters.Add("@Meal_Period_ID", SqlDbType.Int).Value = Meal_Period_ID
            objCommand.Parameters.Add("@Meal_Type_ID", SqlDbType.Int).Value = Meal_Type_ID
            If itemDetails.Columns.Contains("SNO") Then
                itemDetails.Columns.Remove("SNO")
            End If
            itemDetails.Columns.Remove("Measurement_Type")
            itemDetails.Columns.Remove("Item_Name")
            itemDetails.Columns.Remove("StockQty")
            itemDetails.Columns.Remove("Total_Price")
            itemDetails.AcceptChanges()
            objCommand.Parameters.Add("@ItemDetails", SqlDbType.Structured).Value = itemDetails
            rst = objDataBase.ExecuteScalar("SP_ISSUE_REQUEST_UPDATE_MASTER_DATA", objCommand, False)

            If rst.IsSuccessful Then
                Dim rst1 As Result

                rst1 = InsertRecord(userID, MRRID, FormID, Activity_Type_ID, sentTo, sentComments, requiredType, RoutingReason)
                If Not rst1.IsSuccessful Then
                    Return rst
                End If
                Return rst
            Else
                Return rst
            End If

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function UpdateClosedMRR(ByVal MRRID As Long, ByVal requestDepartmentID As Long, ByVal requiredForID As Long, ByVal requiredType As String, ByVal editID As String, ByVal userID As String, ByVal FormID As Integer, ByVal Activity_Type_ID As Integer, ByVal sentTo As Integer, ByVal sentComments As String, ByVal RoutingReason As Integer, ByVal Master_Comments As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@MRR_ID", SqlDbType.BigInt).Value = MRRID
            objCommand.Parameters.Add("@Edit_ID", SqlDbType.VarChar).Value = editID
            rst = objDataBase.ExecuteScalar("SP_UPDATE_MRR_MANUAL_CLOSED", objCommand, False)

            If rst.IsSuccessful Then
                Dim rst1 As Result

                rst1 = InsertRecord(userID, MRRID, FormID, Activity_Type_ID, sentTo, sentComments, requiredType, RoutingReason)
                If Not rst1.IsSuccessful Then
                    Return rst
                End If
                Return rst
            Else
                Return rst
            End If

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function InsertMasterRecord(ByVal branchID As Long, ByVal materialRequiredDate As DateTime, ByVal requestDepartmentID As Long, ByVal requiredForID As Long, ByVal requiredType As String, ByVal makeID As String, ByVal storeID As Long, ByVal itemDetails As DataTable, ByVal userID As String, ByVal FormID As Integer, ByVal Activity_Type_ID As Integer, ByVal sentTo As Integer, ByVal sentComments As String, ByVal RoutingReason As Integer, ByVal Comments As String, ByVal Meal_Period_ID As Integer, ByVal Meal_Type_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Branch_ID", SqlDbType.BigInt).Value = branchID
            objCommand.Parameters.Add("@Material_Required_Date", SqlDbType.DateTime).Value = materialRequiredDate
            objCommand.Parameters.Add("@Request_By_Department", SqlDbType.BigInt).Value = requestDepartmentID
            objCommand.Parameters.Add("@Required_For_ID", SqlDbType.BigInt).Value = requiredForID
            objCommand.Parameters.Add("@Required_For_Type", SqlDbType.VarChar).Value = requiredType
            objCommand.Parameters.Add("@Make_ID", SqlDbType.VarChar).Value = makeID
            objCommand.Parameters.Add("@Store_ID", SqlDbType.BigInt).Value = storeID
            objCommand.Parameters.Add("@Master_Comments", SqlDbType.NVarChar).Value = Comments
            objCommand.Parameters.Add("@Meal_Period_ID", SqlDbType.Int).Value = Meal_Period_ID            
            objCommand.Parameters.Add("@Meal_Type_ID", SqlDbType.Int).Value = Meal_Type_ID
            itemDetails.Columns.Remove("SNO")
            itemDetails.Columns.Remove("Measurement_Type")
            itemDetails.Columns.Remove("Item_Name")
            itemDetails.Columns.Remove("Total_Price")
            itemDetails.AcceptChanges()
            objCommand.Parameters.Add("@ItemDetails", SqlDbType.Structured).Value = itemDetails
            rst = objDataBase.ExecuteScalar("SP_ISSUE_REQUEST_INSERT_DATA", objCommand, False)

            If rst.IsSuccessful Then
                Dim rst1 As Result

                rst1 = InsertRecord(userID, rst.Identity, FormID, Activity_Type_ID, sentTo, sentComments, requiredType, RoutingReason)
                If Not rst1.IsSuccessful Then
                    Return rst
                End If
                Return rst
            Else
                Return rst
            End If

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function

    Public Function MarkApprovals(ByVal transactionID As Long, ByVal requiredType As String, ByVal userID As String, ByVal FormID As Integer, ByVal Activity_Type_ID As Integer, ByVal sentTo As Integer, ByVal sentComments As String, ByVal RoutingReason As Integer, ByVal ApprovalDate1 As String, ByVal ApprovalDate2 As String, ByVal ApprovalDate3 As String, Optional ByVal Approval1 As String = "", Optional ByVal Approval2 As String = "", Optional ByVal Approval3 As String = "", Optional ByVal IsLastApproval As Boolean = False) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@TransactionID", SqlDbType.BigInt).Value = transactionID
            objCommand.Parameters.Add("@Approval1", SqlDbType.VarChar).Value = Approval1
            objCommand.Parameters.Add("@Approval2", SqlDbType.VarChar).Value = Approval2
            objCommand.Parameters.Add("@Approval3", SqlDbType.VarChar).Value = Approval3
            objCommand.Parameters.Add("@ApprovalDate1", SqlDbType.DateTime).Value = IIf(ApprovalDate1 Is Nothing, DBNull.Value, ApprovalDate1)
            objCommand.Parameters.Add("@ApprovalDate2", SqlDbType.DateTime).Value = IIf(ApprovalDate2 Is Nothing, DBNull.Value, ApprovalDate2)
            objCommand.Parameters.Add("@ApprovalDate3", SqlDbType.DateTime).Value = IIf(ApprovalDate3 Is Nothing, DBNull.Value, ApprovalDate3)
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = userID
            objCommand.Parameters.Add("@Is_LastApproval", SqlDbType.Bit).Value = IsLastApproval

            rst = objDataBase.ExecuteNonQuery("SP_ISSUE_REQUEST_UPDATE_DATA", objCommand, False)

            If rst.IsSuccessful Then
                Dim rst1 As Result
                rst1 = InsertRecord(userID, transactionID, FormID, Activity_Type_ID, sentTo, sentComments, requiredType, RoutingReason)
                If Not rst1.IsSuccessful Then
                    Return rst
                End If
                Return rst
            Else
                Return rst
            End If

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function
    'Public Function MarkApprovals(ByVal transactionID As Long, ByVal requiredType As String, ByVal userID As String, ByVal FormID As Integer, ByVal Activity_Type_ID As Integer, ByVal sentTo As Integer, ByVal sentComments As String, ByVal RoutingReason As Integer, Optional ByVal Approval1 As String = "", Optional ByVal Approval2 As String = "", Optional ByVal Approval3 As String = "", Optional ByVal IsLastApproval As Boolean = False) As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        objCommand.Parameters.Add("@TransactionID", SqlDbType.BigInt).Value = transactionID
    '        objCommand.Parameters.Add("@Approval1", SqlDbType.VarChar).Value = Approval1
    '        objCommand.Parameters.Add("@Approval2", SqlDbType.VarChar).Value = Approval2
    '        objCommand.Parameters.Add("@Approval3", SqlDbType.VarChar).Value = Approval3
    '        objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = userID
    '        objCommand.Parameters.Add("@Is_LastApproval", SqlDbType.Bit).Value = IsLastApproval

    '        rst = objDataBase.ExecuteNonQuery("SP_ISSUE_REQUEST_UPDATE_DATA", objCommand, False)

    '        If rst.IsSuccessful Then
    '            Dim rst1 As Result
    '            rst1 = InsertRecord(userID, transactionID, FormID, Activity_Type_ID, sentTo, sentComments, requiredType, RoutingReason)
    '            If Not rst1.IsSuccessful Then
    '                Return rst
    '            End If
    '            Return rst
    '        Else
    '            Return rst
    '        End If

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst
    '    End Try
    'End Function

    'Public Function InsertRecord(ByVal userID As String, ByVal transactionID As String, ByVal formID As Integer, ByVal activityType As Integer, ByVal sentTO As Integer, ByVal sentComments As String, ByVal Sent_To_Type As String, Optional ByVal RoutingReason As Integer = 0) As Result
    '    Dim data As New ArrayList
    '    Dim objCommand As New SqlCommand

    '    data.Add(New SqlParameter("@User_ID", userID))
    '    data.Add(New SqlParameter("@Transaction_ID", transactionID))
    '    data.Add(New SqlParameter("@Form_ID", formID))
    '    data.Add(New SqlParameter("@Activity_Type_ID", activityType))
    '    data.Add(New SqlParameter("@Sent_To", sentTO))
    '    data.Add(New SqlParameter("@Sent_Comments", sentComments))
    '    data.Add(New SqlParameter("@Activity_Date", DateTime.Now))
    '    data.Add(New SqlParameter("@Send_Date", DateTime.Now))
    '    data.Add(New SqlParameter("@RoutingReason", RoutingReason))
    '    data.Add(New SqlParameter("@Sent_To_Type", Sent_To_Type))

    '    Return InsertRecord(data)

    'End Function

    Public Function InsertRecord(ByVal userID As String, ByVal transactionID As String, ByVal formID As Integer, ByVal activityType As Integer, ByVal sentTo As Integer, ByVal sentComments As String, ByVal sentToType As String, Optional ByVal RoutingReason As Integer = 0) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = userID
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = transactionID
            objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = formID
            objCommand.Parameters.Add("@Activity_Type_ID", SqlDbType.Int).Value = activityType
            objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = sentTo
            objCommand.Parameters.Add("@Sent_Comments", SqlDbType.Text).Value = sentComments
            objCommand.Parameters.Add("@Activity_Date", SqlDbType.DateTime).Value = DateTime.Now
            objCommand.Parameters.Add("@Send_Date", SqlDbType.DateTime).Value = DateTime.Now
            objCommand.Parameters.Add("@RoutingReason", SqlDbType.Int).Value = RoutingReason
            objCommand.Parameters.Add("@Sent_To_Type", SqlDbType.VarChar).Value = sentToType

            rst = objDataBase.ExecuteScalar("SP_PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_INSERT", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function CheckStoreValidation(ByVal MRR_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@MRR_ID", SqlDbType.VarChar).Value = MRR_ID
            rst = objDataBase.FillDataSet("SP_MRR_CHEKC_VALIDATION_FOR_STORE_USER", objCommand)
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        End Try
    End Function
    Public Function UpdateStatusForCancel(ByVal MRRID As Long, ByVal User_To As String, ByVal Comment_sent_to As String, ByVal Employee_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Issue_Request_ID", SqlDbType.BigInt).Value = MRRID
            objCommand.Parameters.Add("@User_Id", SqlDbType.VarChar).Value = User_To
            rst = objDataBase.ExecuteScalar("SP_MRR_UPDATE_STATUS_CANCEL", objCommand, True)

            If rst.IsSuccessful Then
                Dim rst1 As Result
                rst1 = InsertRecord(User_To, MRRID, 159, 21, Employee_ID, Comment_sent_to, "E", 20)
                If Not rst1.IsSuccessful Then
                    Return rst
                End If
                Return rst
            Else
                Return rst
            End If
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function SentBackToInitiator(ByVal MRRID As Long, ByVal User_To As String, ByVal sentTo As String, ByVal sentComments As String, ByVal sentType As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand

        Try
            objCommand.Parameters.Add("@p_MRRequisitionID", SqlDbType.BigInt).Value = MRRID
            objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = User_To
            objCommand.Parameters.Add("@Sent_To", SqlDbType.NVarChar).Value = sentTo
            objCommand.Parameters.Add("@Sent_Comments", SqlDbType.NVarChar).Value = sentComments
            objCommand.Parameters.Add("@Sent_To_Type", SqlDbType.NVarChar).Value = sentType

            rst = objDataBase.ExecuteScalar("SP_SEND_BACK_TO_INITIATOR", objCommand, True)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function InsertEmailLogs(ByVal FormID As Integer, ByVal transactionID As String, ByVal Sent_By_ID As Long, ByVal Email As String, ByVal Sent_By_Type As Char, ByVal Sent_To_Type As Char, Optional ByVal Comments As String = Nothing) As Result
        Dim rst As Result
        rst = saBO.InsertEmailLogs(FormID, transactionID, Sent_By_ID, Email, Sent_By_Type, Sent_To_Type, Comments)
        Return rst
    End Function

    Public Function GetEmailtable(ByVal Send_to As String, ByVal Prepared_By As String, ByVal OrderFor As Integer, ByVal Required_For_Approval As String, ByVal Required_for_ID As Integer) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Send_to", SqlDbType.VarChar).Value = Send_to
            objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = Prepared_By
            objCommand.Parameters.Add("@OrderFor", SqlDbType.VarChar).Value = OrderFor
            objCommand.Parameters.Add("@Required_For_Approval", SqlDbType.VarChar).Value = Required_For_Approval
            objCommand.Parameters.Add("@Required_for_ID", SqlDbType.Int).Value = Required_for_ID
            rst = objDataBase.FillDataSet("SP_IR_GET_EMAIL", objCommand)

            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        End Try

    End Function

End Class
