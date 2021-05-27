Imports System.Data
Imports System.Data.Sql
Imports System.Data.SqlClient
Imports Microsoft.VisualBasic
Imports Modules.Common
Imports System.Text

Public Class Inspection_Detail

#Region " Declaration "

    '' Master Variables
    Private _Inspection_ID As Long
   

    Private _Inspection_Date As DateTime
    Private _POID As String
    Private _Status_ID As Integer
    Private _Origin_ID As Integer
    Private _Origin_Type As Char
    Private _Make_ID As String
    Private _Make_Date As DateTime
    Private _Edit_By As String
    Private _Edit_Date As DateTime
    Private _Approved_By As String
    Private _Approved_Date As DateTime
    Private _ReasonForRejection As String
    Private _Is_Closed As Boolean

    Private _Dep_ID As Integer
    Private _Branch_ID As Integer

    Private _IsApproved_By As Boolean

    Public Property IsApproved_By As Boolean
        Get
            Return _IsApproved_By
        End Get
        Set(ByVal value As Boolean)
            _IsApproved_By = value
        End Set

    End Property




    '' Master Property
    Public Property Is_Closed() As Boolean
        Get
            Return _Is_Closed
        End Get
        Set(ByVal value As Boolean)
            _Is_Closed = value
        End Set
    End Property
    Public Property Dep_ID() As Integer
        Get
            Return _Dep_ID
        End Get
        Set(ByVal value As Integer)
            _Dep_ID = value
        End Set
    End Property
    Public Property Branch_ID() As Integer
        Get
            Return _Branch_ID
        End Get
        Set(ByVal value As Integer)
            _Branch_ID = value
        End Set
    End Property
    Public Property Inspection_ID() As Long
        Get
            Return _Inspection_ID
        End Get
        Set(ByVal value As Long)
            _Inspection_ID = value
        End Set
    End Property
    Public Property Inspection_Date() As DateTime
        Get
            Return _Inspection_Date
        End Get
        Set(ByVal value As DateTime)
            _Inspection_Date = value
        End Set
    End Property
    Public Property POID() As String
        Get
            Return _POID
        End Get
        Set(ByVal value As String)
            _POID = value
        End Set
    End Property
    Public Property Status_ID() As Integer
        Get
            Return _Status_ID
        End Get
        Set(ByVal value As Integer)
            _Status_ID = value
        End Set
    End Property
    Public Property Make_ID() As String
        Get
            Return _Make_ID
        End Get
        Set(ByVal value As String)
            _Make_ID = value
        End Set
    End Property
    Public Property Make_Date() As DateTime
        Get
            Return _Make_Date
        End Get
        Set(ByVal value As DateTime)
            _Make_Date = value
        End Set
    End Property
    Public Property Edit_By() As String
        Get
            Return _Edit_By
        End Get
        Set(ByVal value As String)
            _Edit_By = value
        End Set
    End Property
    Public Property Edit_Date() As DateTime
        Get
            Return _Edit_Date
        End Get
        Set(ByVal value As DateTime)
            _Edit_Date = value
        End Set
    End Property
    Public Property Approved_By() As String
        Get
            Return _Approved_By
        End Get
        Set(ByVal value As String)
            _Approved_By = value
        End Set
    End Property
    Public Property Approved_Date() As DateTime
        Get
            Return _Approved_Date
        End Get
        Set(ByVal value As DateTime)
            _Approved_Date = value
        End Set
    End Property
    Public Property Origin_ID() As Integer
        Get
            Return _Origin_ID
        End Get
        Set(ByVal value As Integer)
            _Origin_ID = value
        End Set
    End Property
    Public Property Origin_Type() As Char
        Get
            Return _Origin_Type
        End Get
        Set(ByVal value As Char)
            _Origin_Type = value
        End Set
    End Property
    Public Property ReasonForRejection() As String
        Get
            Return _ReasonForRejection
        End Get
        Set(ByVal value As String)
            _ReasonForRejection = value
        End Set
    End Property


    Private _ID As Long
    Private _TransactionID As String
    Private _ItemID As String
    Private _SerialNo As String
    Private _Quantity As Double
    Private _Status As String
    Private _Description As String
    Private objDataBase As New clsSetup()
#End Region

#Region "Property"

    Public Property ID() As Long
        Get
            Return _ID
        End Get
        Set(ByVal value As Long)
            _ID = value
        End Set
    End Property

    Public Property TransactionID() As String
        Get
            Return _TransactionID
        End Get
        Set(ByVal value As String)
            _TransactionID = value
        End Set
    End Property

    Public Property ItemID() As String
        Get
            Return _ItemID
        End Get
        Set(ByVal value As String)
            _ItemID = value
        End Set
    End Property

    Public Property SerialNo() As String
        Get
            Return _SerialNo
        End Get
        Set(ByVal value As String)
            _SerialNo = value
        End Set
    End Property

    Public Property Quantity() As Double
        Get
            Return _Quantity
        End Get
        Set(ByVal value As Double)
            _Quantity = value
        End Set
    End Property

    Public Property Status() As String
        Get
            Return _Status
        End Get
        Set(ByVal value As String)
            _Status = value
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


#End Region

#Region "Procedure"

    Public Function InsertMasterRecord(ByVal dtItemDetail As DataTable, ByVal UserID As String, ByVal FormID As Integer, ByVal SendTo As String, ByVal SendToComments As String, ByVal SenttoTypeID As String) As Result
        Dim rst As New Result
        Dim rstSysAct As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Inspection_Date", SqlDbType.DateTime).Value = Inspection_Date
            objCommand.Parameters.Add("@POID", SqlDbType.NVarChar).Value = POID
            objCommand.Parameters.Add("@Origin_ID", SqlDbType.BigInt).Value = Origin_ID
            objCommand.Parameters.Add("@Origin_Type", SqlDbType.Char).Value = Origin_Type
            objCommand.Parameters.Add("@Status_ID", SqlDbType.BigInt).Value = Status_ID

            objCommand.Parameters.Add("@Make_ID", SqlDbType.BigInt).Value = Make_ID
            objCommand.Parameters.Add("@Make_Date", SqlDbType.DateTime).Value = Make_Date
            objCommand.Parameters.Add("@Reason_For_Rejection", SqlDbType.NText).Value = ReasonForRejection
            objCommand.Parameters.Add("@Branch_ID", SqlDbType.BigInt).Value = Branch_ID
            objCommand.Parameters.Add("@Department_ID", SqlDbType.BigInt).Value = Dep_ID
            'If Not Approved_By = 0 Then
            If IsApproved_By Then
                objCommand.Parameters.Add("@Approved_By", SqlDbType.BigInt).Value = Approved_By
                objCommand.Parameters.Add("@Approved_Date", SqlDbType.DateTime).Value = Approved_Date
                objCommand.Parameters.Add("@Is_Closed", SqlDbType.Bit).Value = Is_Closed
            End If
            objCommand.Parameters.Add("@INSPECTION_DETAIL", SqlDbType.Structured).Value = dtItemDetail
            'End If
            rst = objDataBase.ExecuteScalar("SP_INSPECTION_MASTER_INSERT", objCommand, False)
            If rst.IsSuccessful Then
                rstSysAct = InsertSysActRecord(UserID, rst.Identity, FormID, 1, SendTo, SendToComments, SenttoTypeID)
            End If
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateMasterRecord(ByVal dtItemDetail As DataTable, ByVal UserID As String, ByVal FormID As Integer, ByVal SendTo As String, ByVal SendToComments As String, ByVal SenttoTypeID As String) As Result
        Dim rst As New Result
        Dim rstSysAct As New Result
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Inspection_Report_ID", SqlDbType.BigInt).Value = Inspection_ID
            objCommand.Parameters.Add("@Inspection_Date", SqlDbType.DateTime).Value = Inspection_Date
            objCommand.Parameters.Add("@POID", SqlDbType.NVarChar).Value = POID
            objCommand.Parameters.Add("@Origin_ID", SqlDbType.BigInt).Value = Origin_ID
            objCommand.Parameters.Add("@Origin_Type", SqlDbType.Char).Value = Origin_Type
            objCommand.Parameters.Add("@Status_ID", SqlDbType.BigInt).Value = Status_ID
            objCommand.Parameters.Add("@INSPECTION_DETAIL", SqlDbType.Structured).Value = dtItemDetail
            objCommand.Parameters.Add("@Edit_By", SqlDbType.BigInt).Value = Edit_By
            objCommand.Parameters.Add("@Edit_Date", SqlDbType.DateTime).Value = Edit_Date
            objCommand.Parameters.Add("@Reason_For_Rejection", SqlDbType.NText).Value = ReasonForRejection

            If IsApproved_By Then
                objCommand.Parameters.Add("@Approved_By", SqlDbType.BigInt).Value = Approved_By
                objCommand.Parameters.Add("@Approved_Date", SqlDbType.DateTime).Value = Approved_Date
                objCommand.Parameters.Add("@Is_Closed", SqlDbType.Bit).Value = Is_Closed
            End If
            rst = objDataBase.ExecuteScalar("SP_INSPECTION_MASTER_UPDATE", objCommand, False)
            If rst.IsSuccessful Then
                rstSysAct = InsertSysActRecord(UserID, Inspection_ID, FormID, 1, SendTo, SendToComments, SenttoTypeID)
            End If
            Return rst

        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst

        Finally
            objCommand = Nothing
        End Try

    End Function
    Public Function InsertSysActRecord(ByVal userID As String, ByVal transactionID As String, ByVal formID As Integer, ByVal activityType As Integer, ByVal sentTO As Integer, ByVal sentComments As String, ByVal Sent_To_Type As String, Optional ByVal RoutingReason As Integer = 0) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Try

            objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = userID
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.BigInt).Value = transactionID
            objCommand.Parameters.Add("@Form_ID", SqlDbType.BigInt).Value = formID
            objCommand.Parameters.Add("@Activity_Type_ID", SqlDbType.BigInt).Value = activityType
            objCommand.Parameters.Add("@Activity_Date", SqlDbType.DateTime).Value = DateTime.Now
            objCommand.Parameters.Add("@Sent_To", SqlDbType.BigInt).Value = CType(sentTO, Int64)
            objCommand.Parameters.Add("@Send_Date", SqlDbType.DateTime).Value = DateTime.Now
            objCommand.Parameters.Add("@Sent_Comments", SqlDbType.VarChar).Value = sentComments
            objCommand.Parameters.Add("@RoutingReason", SqlDbType.BigInt).Value = RoutingReason
            objCommand.Parameters.Add("@Sent_To_Type", SqlDbType.VarChar).Value = Sent_To_Type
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

    Public Function GetSupplierByPOID(ByVal _POID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("POID")
            paramValues.Add(_POID)
            _ds = objDataBase.FillDataSet("SP_INSPECTION_MASTER_GET_SUPPLIER_BY_POID", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetStartupData() As DataSet
        Dim _ds As DataSet
        Try
            _ds = objDataBase.FillDataSet("SP_INSPECTION_MASTER_STARTUP_DATA")
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetStartupPODetal_AndEmpBranch_Dep(ByVal _UserID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("User_ID")
            paramValues.Add(_UserID)
            _ds = objDataBase.FillDataSet("SP_INSPECTION_MASTER_LOAD_PO_CURRENT_BRANCH_DEP_BY_EMPLOYEE", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function



    Public Function GetMasterData(ByVal _TransactionID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Transaction_ID")
            paramValues.Add(_TransactionID)

            _ds = objDataBase.FillDataSet("SP_INSPECTION_MASTER_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetDetailData(ByVal _TransactionID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Transaction_ID")
            paramValues.Add(_TransactionID)

            _ds = objDataBase.FillDataSet("SP_INSPECTION_DETAIL_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function InsertRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = TransactionID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = ItemID
            objCommand.Parameters.Add("@Serial_No", SqlDbType.NVarChar).Value = SerialNo
            objCommand.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description
            objCommand.Parameters.Add("@Quantity", SqlDbType.Money).Value = Quantity
            objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = Status
            _RetVal = objDataBase.ExecuteNonQuery("SP_INSPECTION_DETAIL_INSERT", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function UpdateRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@ID", SqlDbType.BigInt).Value = ID
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = TransactionID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = ItemID
            objCommand.Parameters.Add("@Serial_No", SqlDbType.NVarChar).Value = SerialNo
            objCommand.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description
            objCommand.Parameters.Add("@Quantity", SqlDbType.Money).Value = Quantity
            objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = Status
            _RetVal = objDataBase.ExecuteNonQuery("SP_INSPECTION_DETAIL_UPDATE", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function UpdateStatusRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@ID", SqlDbType.BigInt).Value = ID
            objCommand.Parameters.Add("@Quantity", SqlDbType.Money).Value = Quantity
            objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = Status
            objCommand.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description

            _RetVal = objDataBase.ExecuteNonQuery("SP_INSPECTION_DETAIL_UPDATE_STATUS", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InsertStatusRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = TransactionID
            objCommand.Parameters.Add("@ID", SqlDbType.BigInt).Value = ID
            objCommand.Parameters.Add("@Item_ID", SqlDbType.VarChar).Value = ItemID
            objCommand.Parameters.Add("@Description", SqlDbType.VarChar).Value = Description
            objCommand.Parameters.Add("@Serial_No", SqlDbType.VarChar).Value = SerialNo
            objCommand.Parameters.Add("@Quantity", SqlDbType.Money).Value = Quantity
            objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = Status
            _RetVal = objDataBase.ExecuteNonQuery("SP_INSPECTION_DETAIL_INSERT_STATUS", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function DeleteRecord() As String
        Dim _RetVal As String
        Dim objCommand As New SqlCommand
        Try
            objCommand.Parameters.Add("@ID", SqlDbType.BigInt).Value = ID
            _RetVal = objDataBase.ExecuteNonQuery("SP_INSPECTION_DETAIL_DELETE", objCommand)

            Return _RetVal

        Catch ex As Exception
            ex.ToString()
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function InspectionTemplateByPO(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Transaction_ID")
            paramValues.Add(Transaction_ID)
            rst = objDataBase.FillResultDataSet("[SP_INSPECTION_TEMPLATE_BY_PO]", param, paramValues)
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

    Public Function InspectionTemplateByMPR(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Transaction_ID")
            paramValues.Add(Transaction_ID)
            rst = objDataBase.FillResultDataSet("[SP_INSPECTION_TEMPLATE_BY_MPR]", param, paramValues)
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

    Public Function InspectionTemplateByAMR(ByVal Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Transaction_ID")
            paramValues.Add(Transaction_ID)
            rst = objDataBase.FillResultDataSet("[SP_INSPECTION_TEMPLATE_BY_AMR]", param, paramValues)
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

    Public Function ValidatePO(ByVal Transaction_ID As String) As Boolean
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("POID")
            paramValues.Add(Transaction_ID)
            _ds = objDataBase.FillDataSet("SP_VALIDATE_PO_ID", param, paramValues)
            If _ds.Tables(0).Rows.Count > 0 Then
                Return True
            Else
                Return False
            End If

            'Dim sql As New StringBuilder("")
            ''sql.Append("select POM.Transaction_ID,POM.Supplier_ID,POD.Purchase_Order_ID,COUNT(POD.Item_ID) TotalItems from dbo.PURCHASE_ORDER_ITEM_DETAIL POD ")
            ''sql.Append("JOIN dbo.PURCHASE_ORDER_MASTER POM on POD.Purchase_Order_ID=POM.Purchase_Order_ID ")
            ''sql.Append("and POM.transaction_id='").Append(Transaction_ID).Append("' ")
            ''sql.Append("and POM.Status_ID=1 ")
            ''sql.Append("GROUP BY POM.Transaction_ID,POM.Supplier_ID,POD.Purchase_Order_ID")

            'sql.Append("select POM.Transaction_ID,POM.Supplier_ID,POD.Purchase_Order_ID,COUNT(POD.Item_ID) TotalItems from dbo.PURCHASE_ORDER_ITEM_DETAIL POD ")
            'sql.Append("JOIN dbo.PURCHASE_ORDER_MASTER POM on POD.Purchase_Order_ID=POM.Purchase_Order_ID ")
            'sql.Append("and POM.transaction_id='").Append(Transaction_ID).Append("' ")
            'sql.Append("and POM.Status_ID=1 ")
            'sql.Append("GROUP BY POM.Transaction_ID,POM.Supplier_ID,POD.Purchase_Order_ID")

            'dt = objDataBase.QueryTable(sql.ToString)

            'If Not dt Is Nothing Then
            '    If dt.Rows.Count > 0 Then
            '        ''ReturnVal = dt.Rows(0)("Supplier_ID")
            '        Return True
            '    Else
            '        Return False
            '    End If
            'Else
            '    Return False
            'End If
            'Return True

        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function ValidateMPR(ByVal Transaction_ID As String) As Boolean
        Dim dt As DataTable
        Try
            Dim sql As New StringBuilder("")

            ''sql.Append("select MPRM.Transaction_ID,MPRD.Material_Procurement_Request_ID, SDM.Name AS Dept_Name from dbo.MATERIAL_PROCUREMENT_REQUEST_ITEM_DETAIL MPRD  ")
            ''sql.Append("JOIN dbo.MATERIAL_PROCUREMENT_REQUEST_MASTER MPRM on MPRD.Material_Procurement_Request_ID=MPRM.Material_Procurement_Request_ID ")
            ''sql.Append("Left Outer Join Setup_department_Master SDM ON MPRM.Department_ID = SDM.Department_ID ")
            ''sql.Append("and MPRM.transaction_id='").Append(Transaction_ID).Append("' ")
            ''sql.Append("and MPRM.Status_ID=1 ")

            sql.Append("select MPRM.Transaction_ID,MPRD.Material_Procurement_Request_ID  from dbo.MATERIAL_PROCUREMENT_REQUEST_ITEM_DETAIL MPRD  ")
            sql.Append("JOIN dbo.MATERIAL_PROCUREMENT_REQUEST_MASTER MPRM on MPRD.Material_Procurement_Request_ID=MPRM.Material_Procurement_Request_ID ")
            ''sql.Append("Left Outer Join Setup_department_Master SDM ON MPRM.Department_ID = SDM.Department_ID ")
            sql.Append("and MPRM.transaction_id='").Append(Transaction_ID).Append("' ")
            sql.Append("and MPRM.Status_ID=1 ")


            'sql.Append("select MPRM.Transaction_ID,MPRD.Material_Procurement_Request_ID,COUNT(MPRD.Item_ID) TotalItems  from dbo.MATERIAL_PROCUREMENT_REQUEST_ITEM_DETAIL MPRD  ")
            'sql.Append("JOIN dbo.MATERIAL_PROCUREMENT_REQUEST_MASTER MPRM on MPRD.Material_Procurement_Request_ID=MPRM.Material_Procurement_Request_ID ")
            'sql.Append("and MPRM.transaction_id='").Append(Transaction_ID).Append("' ")
            'sql.Append("and MPRM.Status_ID=1 ")
            'sql.Append("GROUP BY MPRM.Transaction_ID,MPRD.Material_Procurement_Request_ID")

            dt = objDataBase.QueryTable(sql.ToString)

            If Not dt Is Nothing Then
                If dt.Rows.Count > 0 Then
                    ''Department_Name = dt.Rows(0)("Dept_Name")
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If

            'Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function ValidateAMR(ByVal Transaction_ID As String) As Boolean
        Dim dt As DataTable
        Try
            Dim sql As New StringBuilder("")


            sql.Append("select MPRM.Transaction_ID,MPRD.Administrative_Material_Requisition_ID from dbo.ADMINISTRATIVE_MATERIAL_REQUISITION_ITEM_DETAIL MPRD  ")
            sql.Append("JOIN dbo.ADMINISTRATIVE_MATERIAL_REQUISITION_MASTER MPRM on MPRD.Administrative_Material_Requisition_ID=MPRM.Administrative_Material_Requisition_ID ")
            sql.Append("and MPRM.transaction_id='").Append(Transaction_ID).Append("' ")
            sql.Append("and MPRM.Status_ID=1 ")

            dt = objDataBase.QueryTable(sql.ToString)

            If Not dt Is Nothing Then
                If dt.Rows.Count > 0 Then
                    ''Department_Name = dt.Rows(0)("Dept_Name")
                    Return True
                Else
                    Return False
                End If
            Else
                Return False
            End If

            'Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function GetMPRDepartment(ByVal Transaction_ID As String) As String
        Dim dt As DataTable
        Try
            Dim sql As New StringBuilder("")

            sql.Append("select SDM.Name from dbo.MATERIAL_PROCUREMENT_REQUEST_MASTER MPRM  ")
            sql.Append("INNER JOIN SETUP_DEPARTMENT_MASTER SDM ON MPRM.Department_ID = SDM.Department_ID  ")
            sql.Append("WHERE MPRM.transaction_id='").Append(Transaction_ID).Append("' ")
            sql.Append("and MPRM.Status_ID=1 ")

            dt = objDataBase.QueryTable(sql.ToString)

            If Not dt Is Nothing Then
                If dt.Rows.Count > 0 Then

                    Return dt.Rows(0)(0).ToString
                Else
                    Return ""
                End If
            Else
                Return ""
            End If

            'Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function GetPOSupplier(ByVal POTransaction_ID As String) As String
        Dim dt As DataTable
        Try
            Dim sql As New StringBuilder("")

            sql.Append("select Supplier_ID from dbo.Purchase_Order_Master ")
            sql.Append("WHERE Transaction_id='").Append(POTransaction_ID).Append("' ")
            sql.Append("and Status_ID=1 ")

            dt = objDataBase.QueryTable(sql.ToString)

            If Not dt Is Nothing Then
                If dt.Rows.Count > 0 Then

                    Return dt.Rows(0)(0).ToString
                Else
                    Return ""
                End If
            Else
                Return ""
            End If

            'Return True
        Catch ex As Exception
            Return False
        End Try
    End Function

    Public Function GetItemMasterData(ByVal Status As String) As DataSet
        Dim rst As Result
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Status")
            paramValues.Add(Status)
            rst = objDataBase.FillResultDataSet("SP_GET_ITEM_ALL_DATA", param, paramValues)
            Return rst.ResultSet

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetReport(ByVal From_Transaction_ID As String, ByVal To_Transaction_ID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("From_Transaction_ID")
            param.Add("To_Transaction_ID")
            paramValues.Add(From_Transaction_ID)
            paramValues.Add(To_Transaction_ID)
            rst = objDataBase.FillResultDataSet("SP_INSPECTION_MASTER_GET_REPORT", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try

    End Function

    Public Function getFinancialDate() As DataSet
        Dim _ds As DataSet
        Try

            _ds = objDataBase.FillDataSet("SP_FINANCIAL_YEAR_MASTER_GET")
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    Public Function GetItemData(ByVal ItemID As String) As Result
        Dim rst As New Result
        Dim objCommand As New SqlCommand
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Try
            param.Add("Item_ID")
            paramValues.Add(ItemID)
            rst = objDataBase.FillResultDataSet("SP_GET_ITEM_DATA", param, paramValues)
            Return rst
        Catch ex As Exception
            rst.IsSuccessful = False
            rst.Message = ex.Message
            Return rst
        Finally
            objCommand = Nothing
        End Try
    End Function

    Public Function GetProfileData(ByVal _IssueTypeID As String, ByVal _ID As String) As DataSet
        Dim param As New ArrayList
        Dim paramValues As New ArrayList
        Dim _ds As DataSet
        Try
            param.Add("Type_ID")
            param.Add("ID")
            paramValues.Add(_IssueTypeID)
            paramValues.Add(_ID)

            _ds = objDataBase.FillDataSet("SP_MASTER_PROFILE_DATA", param, paramValues)
            Return _ds

        Catch ex As Exception
            ex.ToString()
        End Try
    End Function

    'Public Function GetStartUpData() As Result
    '    Dim rst As New Result
    '    Dim objCommand As New SqlCommand
    '    Try
    '        rst = objDataBase.FillDataSet("SP_AMR_MASTER_STARTUP_DATA", objCommand)

    '        Return rst

    '    Catch ex As Exception
    '        rst.IsSuccessful = False
    '        rst.Message = ex.Message
    '        Return rst

    '    End Try

    'End Function


#End Region
End Class
