using Modules.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace InventoryData.DAL
{
    public class DepartmentInventoryStockDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public DepartmentInventoryStockDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedure
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GetStartUpData(string User_Name)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@User_Name", SqlDbType.NVarChar).Value = User_Name;
                rst = objDataBase.FillDataSet("SP_GET_DEPT_UNCONSUMED_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetDetailData(int Department_ID, int Category_ID, DateTime Balance_Date, int Property_ID, int Stock_ID, string Session_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Category_ID", SqlDbType.BigInt).Value = Category_ID;
                objCommand.Parameters.Add("@BalanceDate", SqlDbType.DateTime).Value = Balance_Date;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.BigInt).Value = Property_ID;
                objCommand.Parameters.Add("@Stock_ID", SqlDbType.BigInt).Value = Stock_ID;
                objCommand.Parameters.Add("@Department_ID", SqlDbType.BigInt).Value = Department_ID;
                objCommand.Parameters.Add("@Session_ID", SqlDbType.NVarChar).Value = Session_ID;
                rst = objDataBase.FillDataSet("SP_GET_ITEM_DETAIL_UNSTOCK", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetDepartmentInventoryListData(int StartRow_Index, int Page_Size, int Form_ID, string From_Date, string To_Date, string User_ID, string Item_ID, string PreparedBy_ID, string Department_ID, string Is_Closed)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@startRowIndex", SqlDbType.Int).Value = StartRow_Index;
                objCommand.Parameters.Add("@Page_Size", SqlDbType.Int).Value = Page_Size;
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = Form_ID;
                objCommand.Parameters.Add("@From_Date", SqlDbType.DateTime).Value = From_Date;
                objCommand.Parameters.Add("@To_Date", SqlDbType.DateTime).Value = To_Date;
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = User_ID;
                objCommand.Parameters.Add("@Item", SqlDbType.VarChar).Value = Item_ID;
                objCommand.Parameters.Add("@PreparedByID", SqlDbType.VarChar).Value = PreparedBy_ID;
                objCommand.Parameters.Add("@Department_ID", SqlDbType.VarChar).Value = Department_ID;
                objCommand.Parameters.Add("@Is_Closed", SqlDbType.VarChar).Value = Is_Closed;
                rst = objDataBase.FillDataSet("SP_DEPARTMENT_STOCK_ITEMS_LIST_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result InsertMasterRecord(long Department_ID, DateTime Stock_Date, long Property_ID, bool Is_Closed, long Employee_ID, string Session_ID, string Comments)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Department_ID", SqlDbType.BigInt).Value = Department_ID;
                objCommand.Parameters.Add("@Stock_Date", SqlDbType.DateTime).Value = Stock_Date;
                objCommand.Parameters.Add("@Is_Closed", SqlDbType.Bit).Value = Is_Closed;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.BigInt).Value = Property_ID;
                objCommand.Parameters.Add("@Prepared_By_ID", SqlDbType.BigInt).Value = Employee_ID;
                objCommand.Parameters.Add("@Session_ID", SqlDbType.NVarChar).Value = Session_ID;
                objCommand.Parameters.Add("@Comments", SqlDbType.NVarChar).Value = Comments;
                rst = objDataBase.ExecuteScalar("SP_DEPARTMENT_UNSTOCK_ITEMS_MASTER_INSERT", objCommand, false);
                if (Convert.ToBoolean(rst.IsSuccessful))
                {
                    return rst;
                }
                else
                {
                    return rst;
                }
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }
        public Result GetItemDetailData(string Transaction_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Transaction_IDs", SqlDbType.VarChar).Value = Transaction_ID;
                rst = objDataBase.FillDataSet("SP_GATE_PASS_ITEM_DETAIL_SOURCE_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetTransactionIDWebMethod(string OriginType)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@OriginType", SqlDbType.VarChar).Value = OriginType;
                rst = objDataBase.FillDataSet("SP_GET_GATE_PASS_LIST_FILTERS_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetOriginType(string OriginType)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Origin_Type", SqlDbType.VarChar).Value = OriginType;
                rst = objDataBase.FillDataSet("SP_GATE_PASS_ORIGIN_TYPE_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result InsertDepartmentStockFillDetailTempData(long Stock_ID, string Session_ID, bool Checked)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Stock_ID", SqlDbType.BigInt).Value = Stock_ID;
                objCommand.Parameters.Add("@Session_ID", SqlDbType.NVarChar).Value = Session_ID;
                objCommand.Parameters.Add("@Checked", SqlDbType.Bit).Value = Checked;
                rst = objDataBase.FillDataSet("SP_DEPARTMENT_STOCK_GET_DETAIL_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetDepartmentUnstockAddItems(double Issued_Qty, double Opening_Balance, string Item_ID, double Stock_Quantity, double Unit_Price, string Session_ID, double Total_Amount, int Stock_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Issued_Qty", SqlDbType.Money).Value = Issued_Qty;
                objCommand.Parameters.Add("@Opening_Balance", SqlDbType.Money).Value = Opening_Balance;
                objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = Item_ID;
                objCommand.Parameters.Add("@Stock_Quantity", SqlDbType.Money).Value = Stock_Quantity;
                objCommand.Parameters.Add("@Unit_Price", SqlDbType.Money).Value = Unit_Price;
                objCommand.Parameters.Add("@Total_Amount", SqlDbType.Money).Value = Total_Amount;
                objCommand.Parameters.Add("@Session_ID", SqlDbType.NVarChar).Value = Session_ID;
                objCommand.Parameters.Add("@Stock_ID", SqlDbType.BigInt).Value = Stock_ID;   
                rst = objDataBase.ExecuteScalar("SP_DEPARTMENT_UNSTOCK_ITEMS_DETAIL_TEMP_INSERT", objCommand, false);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetDepartmentStockFillData(long Stock_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Stock_ID", SqlDbType.BigInt).Value = Stock_ID;
                rst = objDataBase.FillDataSet("SP_DEPARTMENT_STOCK_GET_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetListStartupData(string User_Name)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = User_Name;
                rst = objDataBase.FillDataSet("SP_GET_DEPT_UNCONSUMED_LIST_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetApprovalSequence(int Form_ID, int Branch_ID, int Approval_Sequence, bool IsLatsApproval)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_Form_ID", SqlDbType.Int).Value = Form_ID;
                objCommand.Parameters.Add("@p_Property_ID", SqlDbType.Int).Value = Branch_ID;
                objCommand.Parameters.Add("@p_Approval_Sequence", SqlDbType.Int).Value = Approval_Sequence;
                objCommand.Parameters.Add("@p_Is_LastApproval", SqlDbType.Bit).Value = IsLatsApproval;
                rst = objDataBase.FillDataSet("SP_GET_F_CODE_FOR_GATEPASS_APPROVAL", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
            finally
            {
                objCommand = null;
            }

        }

        public Result GetSupervisor(string Emp_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@OrderForEmp_ID", SqlDbType.NVarChar).Value = Emp_ID;
                rst = objDataBase.FillDataSet("SP_AMR_INITIAL_ROUTING_TO_SUPERVISOR", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
            finally
            {
                objCommand = null;
            }

        }

        public Result GetIRTransactionID(int AMRID, string Prefix)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            try
            {
                param.Add("@AMRID");
                param.Add("@Prefix");
                paramValues.Add(AMRID);
                paramValues.Add(Prefix);
                rst = objDataBase.FillDataSet("SP_AMR_GET_TRANSACTION_ID", param, paramValues);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result UpdateMasterRecord(long Stock_ID, long Department_ID, DateTime Stock_Date, long Property_ID, bool Is_Closed, long Employee_ID, string Comments, string Session_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Stock_ID", SqlDbType.BigInt).Value = Stock_ID;
                objCommand.Parameters.Add("@Department_ID", SqlDbType.BigInt).Value = Department_ID;
                objCommand.Parameters.Add("@Stock_Date", SqlDbType.DateTime).Value = Stock_Date;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.BigInt).Value = Property_ID;
                objCommand.Parameters.Add("@Is_Closed", SqlDbType.BigInt).Value = Is_Closed;
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.BigInt).Value = Employee_ID;
                objCommand.Parameters.Add("@Comments", SqlDbType.NVarChar).Value = Comments;
                objCommand.Parameters.Add("@Session_ID", SqlDbType.NVarChar).Value = Session_ID;
                rst = objDataBase.ExecuteScalar("SP_DEPARTMENT_INVENTORY_UPDATE_MASTER_DATA", objCommand, false);
                if (Convert.ToBoolean(rst.IsSuccessful))
                {
                    return rst;
                }
                else
                {
                    return rst;
                }
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result InsertRecord(string userID, string transactionID, int formID, int activityType, int sentTo, string sentComments, string sentToType, int RoutingReason)
        {
            Result rst = new Result();
            // Warning!!! Optional parameters not supported
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = userID;
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = transactionID;
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = formID;
                objCommand.Parameters.Add("@Activity_Type_ID", SqlDbType.Int).Value = activityType;
                objCommand.Parameters.Add("@Sent_To", SqlDbType.VarChar).Value = sentTo;
                objCommand.Parameters.Add("@Sent_Comments", SqlDbType.Text).Value = sentComments;
                objCommand.Parameters.Add("@Activity_Date", SqlDbType.DateTime).Value = DateTime.Now;
                objCommand.Parameters.Add("@Send_Date", SqlDbType.DateTime).Value = DateTime.Now;
                objCommand.Parameters.Add("@RoutingReason", SqlDbType.Int).Value = RoutingReason;
                objCommand.Parameters.Add("@Sent_To_Type", SqlDbType.VarChar).Value = sentToType;
                rst = objDataBase.ExecuteScalar("SP_PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_INSERT", objCommand, true);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
            finally
            {
                objCommand = null;
            }
        }

        public Result UpdateStatusForCancel(long GatePass_ID, string User_To)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@User_Id", SqlDbType.VarChar).Value = User_To;
                objCommand.Parameters.Add("@Gatepass_ID", SqlDbType.BigInt).Value = GatePass_ID;
                rst = objDataBase.ExecuteScalar("SP_GATE_PASS_UPDATE_STATUS_CANCEL", objCommand, true);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
            finally
            {
                objCommand = null;
            }

        }

        public Result SentBackToInitiator(long MRRID, string User_To, string sentTo, string sentComments, string sentType)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_MRRequisitionID", SqlDbType.BigInt).Value = MRRID;
                objCommand.Parameters.Add("@User_ID", SqlDbType.NVarChar).Value = User_To;
                objCommand.Parameters.Add("@Sent_To", SqlDbType.NVarChar).Value = sentTo;
                objCommand.Parameters.Add("@Sent_Comments", SqlDbType.NVarChar).Value = sentComments;
                objCommand.Parameters.Add("@Sent_To_Type", SqlDbType.NVarChar).Value = sentType;
                rst = objDataBase.ExecuteScalar("SP_SEND_BACK_TO_INITIATOR", objCommand, true);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
            finally
            {
                objCommand = null;
            }

        }

        #endregion
    }
}
