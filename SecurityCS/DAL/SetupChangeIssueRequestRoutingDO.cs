using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using System.Data.SqlClient;
using System.Collections;
using System.Data;

namespace SecurityCS.DAL
{
    class SetupChangeIssueRequestRoutingDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public SetupChangeIssueRequestRoutingDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }
        #region "SetupPRStatusReportMethods"
        public Result GetReportStartUpData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_AMR_STATUS_REPORT_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetPRStatusReport(int RowIndex, int Pagesize, string PR_ID, string PO_ID, string Item_ID, string isSupplierDeliverd, string Status, string TechnicalAssessmentRequired, string TechnicalAssessmentApproved, string fromDate, string toDate, string ItemCategoryLevel, string ApprovalPending, string SupplierResponse, string InvoiceStatus)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                objCommand.Parameters.AddWithValue("@PR_ID", PR_ID == null || PR_ID == "" ? null : PR_ID);
                objCommand.Parameters.AddWithValue("@Item_ID", Item_ID == null || Item_ID == "" ? null : Item_ID);
                objCommand.Parameters.AddWithValue("@isSupplierDeliverd", isSupplierDeliverd == null ? null : isSupplierDeliverd);
                objCommand.Parameters.AddWithValue("@Status", Status == null ? null : Status);
                objCommand.Parameters.AddWithValue("@IsTechnicalAssessmentRequired", TechnicalAssessmentRequired == null ? null : TechnicalAssessmentRequired);
                objCommand.Parameters.AddWithValue("@IsTechnicalApprovalRequired", TechnicalAssessmentApproved);
                objCommand.Parameters.AddWithValue("@fromDate", fromDate);
                objCommand.Parameters.AddWithValue("@toDate", toDate);
                objCommand.Parameters.AddWithValue("@ItemCategoryLevel", ItemCategoryLevel == "" ? null : ItemCategoryLevel);
                objCommand.Parameters.AddWithValue("@ApprovalPending", ApprovalPending == "" ? null : ApprovalPending);
                objCommand.Parameters.AddWithValue("@VendorAccept_Reject", SupplierResponse == "" ? null : SupplierResponse);
                objCommand.Parameters.AddWithValue("@InvoiceStatusCheck", InvoiceStatus == "" ? null : InvoiceStatus);
                objCommand.Parameters.AddWithValue("@PO_ID", PO_ID == null || PO_ID == "" ? null : PO_ID);

                rst = objDataBase.FillDataSet("SP_PAYMENT_STATS_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetPRStatusReportExcel(string PR_ID, string PO_ID, string Item_ID, string isSupplierDeliverd, string Status, string TechnicalAssessmentRequired, string TechnicalAssessmentApproved, string fromDate, string toDate, string ItemCategoryLevel, string ApprovalPending, string SupplierResponse, string InvoiceStatus)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@PR_ID", PR_ID == null || PR_ID == "" ? null : PR_ID);
                objCommand.Parameters.AddWithValue("@Item_ID", Item_ID == null || Item_ID == "" ? null : Item_ID);
                //objCommand.Parameters.AddWithValue("@isSupplierDeliverd", isSupplierDeliverd == null ? null : isSupplierDeliverd);
                objCommand.Parameters.AddWithValue("@Status", Status == null ? null : Status);
                objCommand.Parameters.AddWithValue("@IsTechnicalAssessmentRequired", TechnicalAssessmentRequired == null ? null : TechnicalAssessmentRequired);
                objCommand.Parameters.AddWithValue("@IsTechnicalApprovalRequired", TechnicalAssessmentApproved);
                objCommand.Parameters.AddWithValue("@fromDate", fromDate);
                objCommand.Parameters.AddWithValue("@toDate", toDate);
                objCommand.Parameters.AddWithValue("@ItemCategoryLevel", ItemCategoryLevel == "" ? null : ItemCategoryLevel);
                objCommand.Parameters.AddWithValue("@ApprovalPending", ApprovalPending == "" ? null : ApprovalPending);
                objCommand.Parameters.AddWithValue("@VendorAccept_Reject", SupplierResponse == "" ? null : SupplierResponse);
                objCommand.Parameters.AddWithValue("@InvoiceStatusCheck", InvoiceStatus == "" ? null : InvoiceStatus);
                objCommand.Parameters.AddWithValue("@PO_ID", PO_ID == null || PO_ID == "" ? null : PO_ID);
                rst = objDataBase.FillDataSet("SP_PAYMENT_STATS_REPORT_EXCEL", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        #endregion

        #region "SetupChangeRoutingMethods"
        public string InsertNewRoutingRecord(string sentTo, string transactionid, string userid)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@user_ID", SqlDbType.VarChar).Value = userid;
                objCommand.Parameters.Add("@transaction_ID", SqlDbType.VarChar).Value = transactionid;
                objCommand.Parameters.Add("@Sent_to", SqlDbType.VarChar).Value = sentTo;
                _RetVal = objDataBase.UpdateBySpParameters("SP_CHANGE_PR_ROUTING_INSERT", objCommand);

                return _RetVal;

            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            finally
            {
                objCommand = null;
            }
        }
        #endregion

        #region "SetupChangeRoutingMethods"
        //public string InsertNewRoutingRecord(string sentTo, string transactionid, string userid, Int64 reasonID, string sentComments)
        //{
        //    string _RetVal = null;
        //    SqlCommand objCommand = new SqlCommand();
        //    try
        //    {
        //        objCommand.Parameters.Add("@user_ID", SqlDbType.VarChar).Value = userid;
        //        objCommand.Parameters.Add("@transaction_ID", SqlDbType.VarChar).Value = transactionid;
        //        objCommand.Parameters.Add("@Sent_to", SqlDbType.VarChar).Value = sentTo;
        //        objCommand.Parameters.Add("@Reason_ID", SqlDbType.BigInt).Value = reasonID;
        //        objCommand.Parameters.Add("@Sent_Comments", SqlDbType.Text).Value = sentComments;
        //        _RetVal = objDataBase.UpdateBySpParameters("SP_CHANGE_PR_ROUTING_INSERT", objCommand);

        //        return _RetVal;

        //    }
        //    catch (Exception ex)
        //    {
        //        return ex.ToString();
        //    }
        //    finally
        //    {
        //        objCommand = null;
        //    }
        //}

        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="parms"></param>
        /// <param name="trans"></param>
        /// <returns>It returns result set</returns>
        public Result InsertNewRoutingRecord(ArrayList parms, SqlTransaction trans)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                foreach(var parm in parms)
                {
                    objCommand.Parameters.Add(parm);
                }
                objCommand.Transaction = trans;
                rst = objDataBase.ExecuteScalar("SP_CHANGE_PR_ROUTING_INSERT", objCommand, false);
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

        public Result InsertNewRoutingRecordPO(ArrayList parms, SqlTransaction trans)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                foreach (var parm in parms)
                {
                    objCommand.Parameters.Add(parm);
                }
                objCommand.Transaction = trans;
                rst = objDataBase.ExecuteScalar("SP_CHANGE_PO_ROUTING_INSERT", objCommand, false);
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

        public Result SCRStartUpData(string User_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                param.Add("@User_ID");
                paramValues.Add(User_ID);
                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_ROUTING_STARTUP_DATA", param, paramValues);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result SCRPOStartUpData(string User_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                param.Add("@User_ID");
                paramValues.Add(User_ID);
                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_PO_ROUTING_STARTUP_DATA", param, paramValues);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetEmailtable(string Send_to, string Prepared_By, int OrderFor, int Branch_Id, string Type, string Transaction_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Send_to", SqlDbType.VarChar).Value = Send_to;
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = Prepared_By;
                objCommand.Parameters.Add("@OrderFor", SqlDbType.VarChar).Value = OrderFor;
                objCommand.Parameters.Add("@Branch_Id", SqlDbType.Int).Value = Branch_Id;
                objCommand.Parameters.Add("@Type", SqlDbType.VarChar).Value = Type;
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = Transaction_ID;
                rst = objDataBase.FillDataSet("SP_AMR_GET_EMAIL", objCommand);

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }



        public Result Get_AMR_ATTACHMENT_ID(int AMRID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            try
            {
                param.Add("@AMRID");
                paramValues.Add(AMRID);

                rst = objDataBase.FillDataSet("SP_AMR_GET_ATTACHMENT_ID", param, paramValues);

                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result Get_PO_ATTACHMENT_ID(int AMRID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            try
            {
                param.Add("@POID");
                paramValues.Add(AMRID);

                rst = objDataBase.FillDataSet("SP_PO_GET_ATTACHMENT_ID", param, paramValues);

                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result RoutingDataPO(string LastSentTo, string PRID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            objCommand.Parameters.Add("@Last_Sent_To", SqlDbType.VarChar).Value = LastSentTo;
            objCommand.Parameters.Add("@PR_ID", SqlDbType.VarChar).Value = PRID;
            try
            {
                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_PO_ROUTING_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result RoutingData(string LastSentTo, string IRID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            objCommand.Parameters.Add("@Last_Sent_To", SqlDbType.VarChar).Value = LastSentTo;
            objCommand.Parameters.Add("@IR_ID", SqlDbType.VarChar).Value = IRID;
            try
            {
                rst = objDataBase.FillDataSet("SP_SETUP_CHANGE_ISSUE_REQUEST_ROUTING_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetPRRoutingEmailData(string TransactionID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            objCommand.Parameters.Add("@TransactionID", SqlDbType.VarChar).Value = TransactionID;
            try
            {
                rst = objDataBase.FillDataSet("SP_ROUTING_GET_PR_PO_EMAIL_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result InsertAttachmentRecordPO(ArrayList @params, SqlTransaction trans)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                object param = null;
                foreach (object param_loopVariable in @params)
                {
                    param = param_loopVariable;
                    objCommand.Parameters.Add(param);
                }
                objCommand.Transaction = trans;
                rst = objDataBase.ExecuteScalar("SP_PO_ATTACHMENT_DETAIL_INSERT", objCommand, false);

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

        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="params"></param>
        /// <param name="trans"></param>
        /// <returns>it returns result set</returns>
        public Result InsertAttachmentRecord(ArrayList @params, SqlTransaction trans)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                object param = null;
                foreach (object param_loopVariable in @params)
                {
                    param = param_loopVariable;
                    objCommand.Parameters.Add(param);
                }
                objCommand.Transaction = trans;
                rst = objDataBase.ExecuteScalar("SP_AMR_ATTACHMENT_DETAIL_INSERT", objCommand, false);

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
        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="AMRID"></param>
        /// <param name="Prefix"></param>
        /// <param name="trans"></param>
        /// <returns>it returns result set</returns>
        public Result GetAMRTransactionID(long AMRID, string Prefix, SqlTransaction trans)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                //param.Add("@AMRID")
                //param.Add("@Prefix")
                //paramValues.Add(AMRID)
                //paramValues.Add(Prefix)
                objCommand.Parameters.Add("@AMRID", SqlDbType.BigInt).Value = AMRID;
                objCommand.Parameters.Add("@Prefix", SqlDbType.VarChar).Value = Prefix;


                //objCommand.Transaction = trans
                //rst = objDataBase.FillDataSet("SP_AMR_GET_TRANSACTION_ID", param, paramValues)

                //For Each param In param
                //    objCommand.Parameters.Add(param)
                //Next
                objCommand.Transaction = trans;
                rst = objDataBase.FillDataSet("SP_AMR_GET_TRANSACTION_ID", objCommand, false);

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

        #region "SetupPurchaseOrderSubstitueUserMethods"
        public string UpdateRecord(string userID, string transactionid)
        {
            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Userid", SqlDbType.VarChar).Value = userID;
                objCommand.Parameters.Add("@Transactionid", SqlDbType.VarChar).Value = transactionid;
                _RetVal = objDataBase.UpdateBySpParameters("SP_PURCHASE_ORDER_SUBSTITUE_USER", objCommand);
                return _RetVal;

            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            finally
            {
                objCommand = null;
            }
        }
        #endregion

        #region "IsBravoUploadReport"
        public Result GetPONotUploadedToBravoData(int RowIndex, int Pagesize)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                rst = objDataBase.FillDataSet("SP_PO_NOT_UPLOADED_TO_BRAVO", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetPONotUploadedToBravoExcel()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_PO_NOT_UPLOADED_TO_BRAVO_TO_EXCEL", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        #endregion

        #region PR User Report
        // PR User Report
        public Result GetPRUserReport(int RowIndex, int Pagesize, string UserID, string PR_ID, Int32 ApprovalStatus, string IsBudgeted)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                objCommand.Parameters.AddWithValue("@User_Id", UserID);
                objCommand.Parameters.AddWithValue("@PR_ID", PR_ID);
                objCommand.Parameters.AddWithValue("@ApprovalStatus", ApprovalStatus);
                objCommand.Parameters.AddWithValue("@IsBudgeted", IsBudgeted);

                rst = objDataBase.FillDataSet("SP_PR_USER_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetPRUserReportExcel(string UserID, string PR_ID, Int32 ApprovalStatus, string IsBudgeted)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@User_Id", UserID);
                objCommand.Parameters.AddWithValue("@PR_ID", PR_ID);
                objCommand.Parameters.AddWithValue("@ApprovalStatus", ApprovalStatus);
                objCommand.Parameters.AddWithValue("@IsBudgeted", IsBudgeted);

                rst = objDataBase.FillDataSet("SP_PR_USER_REPORT_EXCEL", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        #endregion

        #region UserRollsReport
        //User Roll Report
        public Result UserRollsReportStartUpData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_USER_ROLLS_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetUserRollsReport(int RowIndex, int Pagesize, string UserID, Int32 RollID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                objCommand.Parameters.AddWithValue("@User_ID", UserID == null || UserID == "" ? null : UserID);
                objCommand.Parameters.AddWithValue("@Role_ID", RollID);

                rst = objDataBase.FillDataSet("SP_USER_ROLLS", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetUserRollsReportExcel(string UserID, Int32 RollID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@User_ID", UserID);
                objCommand.Parameters.AddWithValue("@Role_ID", RollID);

                rst = objDataBase.FillDataSet("SP_USER_ROLLS_EXCEL", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        #endregion

        #region UserRollsandRightsReport
        //UserRollsandRightsReport
        public Result GetRollsandRightsReport(int RowIndex, int Pagesize, Int32 RollID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                objCommand.Parameters.AddWithValue("@Role_ID", RollID);

                rst = objDataBase.FillDataSet("RollsandRightReport", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetRollsandRightsReportExcel(Int32 RollID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Role_ID", RollID);

                rst = objDataBase.FillDataSet("RollsandRightReportExcel", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        #endregion

        #region OrderForDetailHistoryReport

        public Result GetOrderForHistoryReport(int RowIndex, int Pagesize, string fromDate, string toDate, string OrderFor)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", RowIndex);
                objCommand.Parameters.AddWithValue("@pageSize", Pagesize);
                objCommand.Parameters.AddWithValue("@fromDate", fromDate);
                objCommand.Parameters.AddWithValue("@toDate", toDate);
                objCommand.Parameters.AddWithValue("@OrderForID", OrderFor);
                rst = objDataBase.FillDataSet("SP_ORDER_FOR_DETAIL_HISTORY_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetOrderForHistoryReportExcel(string fromDate, string toDate, string OrderFor)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@fromDate", fromDate);
                objCommand.Parameters.AddWithValue("@toDate", toDate);
                objCommand.Parameters.AddWithValue("@OrderForID", OrderFor);
                rst = objDataBase.FillDataSet("SP_ORDER_FOR_DETAIL_HISTORY_REPORT_EXCEL", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetOrderForReportStartUpData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("Order_For_History_Report_Startup_Data", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        #endregion
    }
}
