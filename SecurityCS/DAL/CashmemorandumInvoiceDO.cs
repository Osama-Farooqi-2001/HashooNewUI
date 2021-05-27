using Modules.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace SecurityCS.DAL
{
    public class CashmemorandumInvoiceDO
    {
        #region Declaration

        private SqlDataAccessLayer objDataBase;

        public CashmemorandumInvoiceDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }

        #endregion

        #region Methods

        public Result GetStartUpData(string User_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID;
                rst = objDataBase.FillDataSet("SP_CASH_MEMO_INVOICE_MASTER_STARTUP_DATA", objCommand);

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetPOS(int Supplier)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.Int).Value = Supplier;
                rst = objDataBase.FillDataSet("SP_CASH_MEMO_INVOICE_PO_DATA", objCommand);

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetItemDetail(int POID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@PO_ID", SqlDbType.Int).Value = POID;
                rst = objDataBase.FillDataSet("SP_CASH_MEMO_INVOICE_ITEM_DETAIL_DATA", objCommand);

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result CheckCashMemo(string POID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@PO_ID", SqlDbType.NVarChar).Value = POID;
                rst = objDataBase.FillDataSet("", objCommand);

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result InsertMasterRecord(DateTime TransactionDate, int SupplierID, int DeparmentID, int PropertyID, int POID, string RefNo, string Comment, string CreatedBy, string ModifiedBy, string CloseBy, int CashMemoInvoiceFormID, int sentTo, DataTable ItemTable)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Transaction_Date", SqlDbType.DateTime).Value = TransactionDate;
                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.Int).Value = SupplierID;
                objCommand.Parameters.Add("@Department_ID", SqlDbType.Int).Value = DeparmentID;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = PropertyID;
                objCommand.Parameters.Add("@PO_ID", SqlDbType.Int).Value = POID;
                objCommand.Parameters.Add("@Ref_No", SqlDbType.VarChar).Value = RefNo;
                objCommand.Parameters.Add("@Comment", SqlDbType.VarChar).Value = Comment;
                objCommand.Parameters.Add("@Created_By", SqlDbType.VarChar).Value = CreatedBy;
                objCommand.Parameters.Add("@Modified_By", SqlDbType.VarChar).Value = ModifiedBy;
                objCommand.Parameters.Add("@Closed_By", SqlDbType.VarChar).Value = CloseBy;
                objCommand.Parameters.Add("@CMItemDetail", SqlDbType.Structured).Value = ItemTable;
                rst = objDataBase.ExecuteScalar("SP_CASH_MEMO_INVOICE_INSERT_DATA", objCommand, false);

                if ((bool)rst.IsSuccessful)
                {
                    Result rst1;
                    rst1 = InsertRecord(CreatedBy, rst.Identity.ToString(), CashMemoInvoiceFormID, 1, Convert.ToInt32(sentTo), Comment, "E", 1);
                    if (!(bool)rst1.IsSuccessful)
                        return rst;
                    return rst;
                }
                else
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
                objCommand = null/* TODO Change to default(_) if this is not a reference type */;
            }
        }

        public Result InsertRecord(string userID, string transactionID, int formID, int activityType, int sentTo, string sentComments, string sentToType, int RoutingReason = 0)
        {
            Result rst = new Result();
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
                objCommand = null/* TODO Change to default(_) if this is not a reference type */;
            }
        }

        public Result GetCashMemoInvoiceData(long CashMemoID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Cash_Memo_Incoice_ID", SqlDbType.BigInt).Value = CashMemoID;
                rst = objDataBase.FillDataSet("SP_CASH_MEMORANDUM_INVOICE_GET_DATA", objCommand);

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetCashMemoInvoiceList(string Status, Nullable<Int32> Transaction_ID, Nullable<Int32> Source_ref_ID, Nullable<Int32> Supplier_ID, string UserID, string FromDate, string ToDate, string Item, int _strRecord, int _formID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = Status;
                if (Transaction_ID.HasValue)
                    objCommand.Parameters.Add("@CashMemoInv_Transaction_ID", SqlDbType.BigInt).Value = Transaction_ID;
                else
                    objCommand.Parameters.Add("@CashMemoInv_Transaction_ID", SqlDbType.BigInt).Value = DBNull.Value;
                
                objCommand.Parameters.Add("@Source_Ref_ID", SqlDbType.VarChar).Value = Source_ref_ID;
                objCommand.Parameters.Add("@ItemID", SqlDbType.VarChar).Value = Item;
                
                if (Supplier_ID.HasValue)
                    objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = Supplier_ID;
                else
                    objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = DBNull.Value;

                objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = UserID;
                objCommand.Parameters.Add("@From_Date", SqlDbType.SmallDateTime).Value = FromDate;
                objCommand.Parameters.Add("@To_Date", SqlDbType.SmallDateTime).Value = ToDate;
                objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = _strRecord;
                objCommand.Parameters.Add("@Form_Id", SqlDbType.Int).Value = _formID;
                rst = objDataBase.FillDataSet("SP_CASH_MEMORANDUM_INVOICE_LIST_DATA", objCommand);

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetCMIReport(long CashMemoID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Cash_Memo_Incoice_ID", SqlDbType.BigInt).Value = CashMemoID;
                rst = objDataBase.FillDataSet("SP_CASH_MEMORANDUM_INVOICE_REPORT_MASTER_DATA", objCommand);

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        #endregion
    }
}
