using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using System.Data.SqlClient;
using System.Data;

namespace InventoryData.DAL
{
    public class ArticleOpeningDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public ArticleOpeningDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedure
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GetStartUpData(string userid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = userid;
                rst = objDataBase.FillDataSet("SP_GET_ARTICLE_OPENING_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetMajorItemGroup(string categoryid, string selectionmode)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Category_ID", SqlDbType.NVarChar).Value = categoryid;
                objCommand.Parameters.Add("@SelecttionMode", SqlDbType.NVarChar).Value = selectionmode;
                rst = objDataBase.FillDataSet("SP_GET_ARTICLE_OPENING_MAJOR_ITEM_GROUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetItemSearch(string categoryid, string articlename)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Category_Id", SqlDbType.NVarChar).Value = categoryid;
                objCommand.Parameters.Add("@ItemName", SqlDbType.NVarChar).Value = articlename;
                rst = objDataBase.FillDataSet("SP_ITEM_ARTICLE_OPENING_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetArticleOpeningList(string status, string propertyid, string articleID, string department, string UserName, string fromDate, string toDate, int startRecord, string active)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Status", SqlDbType.NVarChar).Value = status;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.NVarChar).Value = propertyid;
                objCommand.Parameters.Add("@Article_Opening_ID", SqlDbType.NVarChar).Value = articleID;
                objCommand.Parameters.Add("@Department", SqlDbType.NVarChar).Value = department;
                objCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = UserName;
                objCommand.Parameters.Add("@From_Date", SqlDbType.NVarChar).Value = fromDate;
                objCommand.Parameters.Add("@To_Date", SqlDbType.NVarChar).Value = toDate;
                objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = startRecord;
                objCommand.Parameters.Add("@Active", SqlDbType.NVarChar).Value = active;
                rst = objDataBase.FillDataSet("SP_GET_ARTICLE_OPENING_REQUEST_LIST", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetARTransactionID(int AMRID, string Prefix)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@AMRID", SqlDbType.BigInt).Value = AMRID;
                objCommand.Parameters.Add("@Prefix", SqlDbType.VarChar).Value = Prefix;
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

        public Result GetARData(int AROID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Article_Request_ID", SqlDbType.BigInt).Value = AROID;
                rst = objDataBase.FillDataSet("SP_ARTICLE_OPENING_GET_DATA", objCommand, false);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetApprovalSequence(int Branch_ID, int approval_Sequence, int categoryid, int preparedByID, bool LastApproved)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_Property_ID", SqlDbType.Int).Value = Branch_ID;
                objCommand.Parameters.Add("@p_Approval_Sequence", SqlDbType.Int).Value = approval_Sequence;
                objCommand.Parameters.Add("@p_Category_ID", SqlDbType.Int).Value = categoryid;
                objCommand.Parameters.Add("@p_Last_Approved", SqlDbType.Bit).Value = LastApproved;
                objCommand.Parameters.Add("@p_Employee_ID", SqlDbType.Int).Value = preparedByID;
                rst = objDataBase.FillDataSet("SP_GET_APPROVALS_FOR_ARTICLE_OPENING", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result DualApprovalCheck(string Transaction_ID, int ApprovalSequence, int Branch_ID, int Employee_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.NVarChar).Value = Transaction_ID;
                objCommand.Parameters.Add("@Approval_Sequence", SqlDbType.Int).Value = ApprovalSequence;
                objCommand.Parameters.Add("@Branch_ID", SqlDbType.Int).Value = Branch_ID;
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = Employee_ID;
                rst = objDataBase.FillDataSet("SP_DUAL_APPROVAL_CHECK", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetPreparedByEmail(string User_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@User_ID", SqlDbType.VarChar).Value = User_ID;
                rst = objDataBase.FillDataSet("SP_EMPLOYEE_EMAIL", objCommand);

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
                objCommand = default(SqlCommand);
            }
        }

        public Result InsertRecord(int branchID, int DepartmentID, DateTime EffectiveDate, int makeID, DataTable dtDetails, string userID, int FormID, int Activity_Type_ID, int sentTo, int RoutingReason, string sentToType, string Comments)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = branchID;
                objCommand.Parameters.Add("@Department_ID", SqlDbType.Int).Value = DepartmentID;
                objCommand.Parameters.Add("@Effective_Date", SqlDbType.DateTime).Value = EffectiveDate;
                objCommand.Parameters.Add("@Make_ID", SqlDbType.VarChar).Value = makeID;
                objCommand.Parameters.Add("@Sent_To", SqlDbType.Int).Value = sentTo;
                objCommand.Parameters.Add("@Article_Opening_Detail", SqlDbType.Structured).Value = dtDetails;
                rst = objDataBase.ExecuteScalar("SP_INSERT_ARTICLE_OPENING_REQUEST", objCommand, false);

                if (Convert.ToBoolean(rst.IsSuccessful))
                {
                    Result rst1 = default(Result);
                    rst1 = InsertActivityRecord(userID, rst.Identity.ToString().Trim(), FormID, Activity_Type_ID, sentTo, Comments, sentToType, RoutingReason);
                    if (!Convert.ToBoolean(rst1.IsSuccessful))
                    {
                        return rst;
                    }
                }
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result UpdateRecord(int articleReqID, int Approval1, int? Approval2, int? Approval3, int? Approval4, DateTime? Approval1Date, DateTime? Approval2Date, DateTime? Approval3Date, DateTime? Approval4Date, bool LastApproved, int modifiedID, string userID, int FormID, int Activity_Type_ID, int sentTo, int RoutingReason, string sentToType, string Comments, DataTable dtDetails)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Article_Request_ID", SqlDbType.Int).Value = articleReqID;
                objCommand.Parameters.Add("@Approval1", SqlDbType.Int).Value = Approval1;
                objCommand.Parameters.Add("@Approval2", SqlDbType.Int).Value = Approval2;
                objCommand.Parameters.Add("@Approval3", SqlDbType.Int).Value = Approval3;
                objCommand.Parameters.Add("@Approval4", SqlDbType.Int).Value = Approval4;
                objCommand.Parameters.Add("@Approval1Date", SqlDbType.DateTime).Value = Approval1Date;
                objCommand.Parameters.Add("@Approval2Date", SqlDbType.DateTime).Value = Approval2Date;
                objCommand.Parameters.Add("@Approval3Date", SqlDbType.DateTime).Value = Approval3Date;
                objCommand.Parameters.Add("@Approval4Date", SqlDbType.DateTime).Value = Approval4Date;
                objCommand.Parameters.Add("@Last_Approved", SqlDbType.Bit).Value = LastApproved;
                objCommand.Parameters.Add("@ModifiedBy_ID", SqlDbType.Int).Value = modifiedID;
                objCommand.Parameters.Add("@UserID", SqlDbType.NVarChar).Value = userID;
                objCommand.Parameters.Add("@Article_Opening_Detail", SqlDbType.Structured).Value = dtDetails;
                rst = objDataBase.ExecuteScalar("SP_UPDATE_ARTICLE_OPENING_REQUEST", objCommand, false);

                if (Convert.ToBoolean(rst.IsSuccessful))
                {
                    Result rst1 = default(Result);
                    rst1 = InsertActivityRecord(userID, articleReqID.ToString(), FormID, Activity_Type_ID, sentTo, Comments, sentToType, RoutingReason);
                    if (!Convert.ToBoolean(rst1.IsSuccessful))
                    {
                        return rst;
                    }
                }

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result UpdateStatusForCanceled(int articleReqID, int Approval1, int? Approval2, int? Approval3, int? Approval4, DateTime? Approval1Date, DateTime? Approval2Date, DateTime? Approval3Date, DateTime? Approval4Date, int IsApproval1, int IsApproval2, int IsApproval3, int IsApproval4, string userID, int modifiedID, int FormID, int sentTo, int Activity_Type_ID, int RoutingReason, string sentToType, string Comments)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Article_Request_ID", SqlDbType.Int).Value = articleReqID;
                objCommand.Parameters.Add("@Approval1", SqlDbType.Int).Value = Approval1;
                objCommand.Parameters.Add("@Approval2", SqlDbType.Int).Value = Approval2;
                objCommand.Parameters.Add("@Approval3", SqlDbType.Int).Value = Approval3;
                objCommand.Parameters.Add("@Approval4", SqlDbType.Int).Value = Approval4;
                objCommand.Parameters.Add("@IsApproval1", SqlDbType.Int).Value = IsApproval1;
                objCommand.Parameters.Add("@IsApproval2", SqlDbType.Int).Value = IsApproval2;
                objCommand.Parameters.Add("@IsApproval3", SqlDbType.Int).Value = IsApproval3;
                objCommand.Parameters.Add("@IsApproval4", SqlDbType.Int).Value = IsApproval4;
                objCommand.Parameters.Add("@Approval1Date", SqlDbType.DateTime).Value = Approval1Date;
                objCommand.Parameters.Add("@Approval2Date", SqlDbType.DateTime).Value = Approval2Date;
                objCommand.Parameters.Add("@Approval3Date", SqlDbType.DateTime).Value = Approval3Date;
                objCommand.Parameters.Add("@Approval4Date", SqlDbType.DateTime).Value = Approval4Date;
                objCommand.Parameters.Add("@ModifiedBy_ID", SqlDbType.Int).Value = modifiedID;
                rst = objDataBase.ExecuteScalar("SP_DISAPPROVE_ARTICLE_OPENING_REQUEST", objCommand, false);

                if (Convert.ToBoolean(rst.IsSuccessful))
                {
                    Result rst1 = default(Result);
                    rst1 = InsertActivityRecord(userID, articleReqID.ToString(), FormID, Activity_Type_ID, sentTo, "For Disapproval " + Comments, sentToType, RoutingReason);
                    if (!Convert.ToBoolean(rst1.IsSuccessful))
                    {
                        return rst;
                    }
                }

                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        //public Result UpdateRecord(int articleReqID, int Approval1, int? Approval2, int? Approval3, int? Approval4, bool LastApproved, int modifiedID, string userID, int FormID, int Activity_Type_ID, int sentTo, int RoutingReason, string sentToType, string Comments, DataTable dtDetails)
        //{
        //    Result rst = new Result();
        //    SqlCommand objCommand = new SqlCommand();
        //    try
        //    {
        //        objCommand.Parameters.Add("@Article_Request_ID", SqlDbType.Int).Value = articleReqID;
        //        objCommand.Parameters.Add("@Approval1", SqlDbType.Int).Value = Approval1;
        //        objCommand.Parameters.Add("@Approval2", SqlDbType.Int).Value = Approval2;
        //        objCommand.Parameters.Add("@Approval3", SqlDbType.Int).Value = Approval3;
        //        objCommand.Parameters.Add("@Approval4", SqlDbType.Int).Value = Approval4;
        //        objCommand.Parameters.Add("@Last_Approved", SqlDbType.Bit).Value = LastApproved;
        //        objCommand.Parameters.Add("@ModifiedBy_ID", SqlDbType.Int).Value = modifiedID;
        //        objCommand.Parameters.Add("@UserID", SqlDbType.NVarChar).Value = userID;
        //        objCommand.Parameters.Add("@Article_Opening_Detail", SqlDbType.Structured).Value = dtDetails;
        //        rst = objDataBase.ExecuteScalar("SP_UPDATE_ARTICLE_OPENING_REQUEST", objCommand, false);

        //        if (Convert.ToBoolean(rst.IsSuccessful))
        //        {
        //            Result rst1 = default(Result);
        //            rst1 = InsertActivityRecord(userID, articleReqID.ToString(), FormID, Activity_Type_ID, sentTo, Comments, sentToType, RoutingReason);
        //            if (!Convert.ToBoolean(rst1.IsSuccessful))
        //            {
        //                return rst;
        //            }
        //        }

        //        return rst;
        //    }
        //    catch (Exception ex)
        //    {
        //        rst.IsSuccessful = false;
        //        rst.Message = ex.Message;
        //        return rst;
        //    }
        //}

        //public Result UpdateStatusForCanceled(int articleReqID,string userID, int modifiedID, int FormID, int sentTo,int Activity_Type_ID, int RoutingReason, string sentToType, string Comments)
        //{
        //    Result rst = new Result();
        //    SqlCommand objCommand = new SqlCommand();
        //    try
        //    {
        //        objCommand.Parameters.Add("@Article_Request_ID", SqlDbType.Int).Value = articleReqID;
        //        objCommand.Parameters.Add("@ModifiedBy_ID", SqlDbType.Int).Value = modifiedID;
        //        rst = objDataBase.ExecuteScalar("SP_DISAPPROVE_ARTICLE_OPENING_REQUEST", objCommand, false);

        //        if (Convert.ToBoolean(rst.IsSuccessful))
        //        {
        //            Result rst1 = default(Result);
        //            rst1 = InsertActivityRecord(userID, articleReqID.ToString(), FormID, Activity_Type_ID, sentTo, "For Disapproval " + Comments, sentToType, RoutingReason);
        //            if (!Convert.ToBoolean(rst1.IsSuccessful))
        //            {
        //                return rst;
        //            }
        //        }

        //        return rst;
        //    }
        //    catch (Exception ex)
        //    {
        //        rst.IsSuccessful = false;
        //        rst.Message = ex.Message;
        //        return rst;
        //    }
        //}

        public Result InsertActivityRecord(string userID, string transactionID, int formID, int activityType, int sentTo, string sentComments, string sentToType, int RoutingReason = 0)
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
                objCommand = default(SqlCommand);
            }
        }

        #endregion

        #region Article Request Report

        public Result GetReportStartUpData(string userid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = userid;
                rst = objDataBase.FillDataSet("SP_GET_ARTICLE_OPENING_REPORT_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetArticleOpeningReportList(string propertyid, string articleID, string department, string UserName, string fromDate, string toDate, string Overgroup, int startRecord, string active, string LastApproved,string PendingAction)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.NVarChar).Value = propertyid;
                objCommand.Parameters.Add("@Article_Opening_ID", SqlDbType.NVarChar).Value = articleID;
                objCommand.Parameters.Add("@Department", SqlDbType.NVarChar).Value = department;
                objCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = UserName;
                objCommand.Parameters.Add("@From_Date", SqlDbType.NVarChar).Value = fromDate;
                objCommand.Parameters.Add("@To_Date", SqlDbType.NVarChar).Value = toDate;
                objCommand.Parameters.Add("@Over_Group", SqlDbType.NVarChar).Value = Overgroup;
                objCommand.Parameters.Add("@Last_Approved", SqlDbType.NVarChar).Value = LastApproved;
                objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = startRecord;
                objCommand.Parameters.Add("@Active", SqlDbType.NVarChar).Value = active;
                objCommand.Parameters.Add("@PendingAction", SqlDbType.NVarChar).Value = PendingAction;
                rst = objDataBase.FillDataSet("SP_GET_ARTICLE_OPENING_REQUEST_REPORT_LIST", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetArticleOpeningReportExportList(string propertyid, string articleID, string department, string UserName, string fromDate, string toDate, string Overgroup, string active, string LastApproved)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.NVarChar).Value = propertyid;
                objCommand.Parameters.Add("@Article_Opening_ID", SqlDbType.NVarChar).Value = articleID;
                objCommand.Parameters.Add("@Department", SqlDbType.NVarChar).Value = department;
                objCommand.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = UserName;
                objCommand.Parameters.Add("@From_Date", SqlDbType.NVarChar).Value = fromDate;
                objCommand.Parameters.Add("@To_Date", SqlDbType.NVarChar).Value = toDate;
                objCommand.Parameters.Add("@Over_Group", SqlDbType.NVarChar).Value = Overgroup;
                objCommand.Parameters.Add("@Last_Approved", SqlDbType.NVarChar).Value = LastApproved;
                objCommand.Parameters.Add("@Active", SqlDbType.NVarChar).Value = active;
                rst = objDataBase.FillDataSet("SP_GET_ARTICLE_OPENING_REQUEST_REPORT_EXCEL_LIST", objCommand);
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
