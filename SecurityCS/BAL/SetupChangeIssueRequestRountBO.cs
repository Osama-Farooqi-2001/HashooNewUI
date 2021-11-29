using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SecurityCS.DAL;
using Modules.Common;
using System.Data;
using System.Data.SqlClient;
using System.Collections;


namespace SecurityCS.BAL
{
    public class SetupChangeIssueRequestRoutingBO
    {
        SetupChangeIssueRequestRoutingDO STDO = new SetupChangeIssueRequestRoutingDO(Connections.SECURITY);

        #region "SetupPRStatusReportMethods"
        public Result GetReportStartUpData()
        {
            return STDO.GetReportStartUpData();
        }
        public Result GetPRStatusReport(int RowIndex, int Pagesize, string PR_ID, string PO_ID, string Item_ID, string isSupplierDeliverd, string Status, string TechnicalAssessmentRequired, string TechnicalAssessmentApproved, string fromDate, string toDate, string ItemCategoryLevel, string ApprovalPending, string SupplierResponse, string InvoiceStatus)
        {
            return STDO.GetPRStatusReport(RowIndex, Pagesize, PR_ID, PO_ID, Item_ID, isSupplierDeliverd, Status, TechnicalAssessmentRequired, TechnicalAssessmentApproved, fromDate, toDate, ItemCategoryLevel, ApprovalPending, SupplierResponse, InvoiceStatus);
        }
        public Result GetPRStatusReportExcel(string PR_ID, string PO_ID, string Item_ID, string isSupplierDeliverd, string Status, string TechnicalAssessmentRequired, string TechnicalAssessmentApproved, string fromDate, string toDate, string ItemCategoryLevel, string ApprovalPending, string SupplierResponse, string InvoiceStatus)
        {
            return STDO.GetPRStatusReportExcel(PR_ID, PO_ID, Item_ID, isSupplierDeliverd, Status, TechnicalAssessmentRequired, TechnicalAssessmentApproved, fromDate, toDate, ItemCategoryLevel, ApprovalPending, SupplierResponse, InvoiceStatus);
        }
        #endregion

        #region "SetupChangeRoutingMethods"

        public Result InsertRecordPO(string sentTo, string transactionid, string userid, Int64 reasonID, string sentComments)
        {
            var parms = new ArrayList();
            SqlConnection con = STDO.GetConnection();
            try
            {
                parms.Add(new SqlParameter("@user_ID", userid));
                parms.Add(new SqlParameter("@transaction_ID", transactionid));
                parms.Add(new SqlParameter("@Sent_to", sentTo));
                parms.Add(new SqlParameter("Reason_ID", reasonID));
                parms.Add(new SqlParameter("@Sent_Comments", sentComments));

                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                Result rst = STDO.InsertNewRoutingRecordPO(parms, trans);
                if ((bool)rst.IsSuccessful)
                {                    
                    trans.Commit();
                    con.Close();
                    return rst;
                }
                else
                {
                    trans.Rollback();
                    con.Close();
                    return rst;
                }

            }
            catch (Exception ex)
            {
                Result rst = new Result();
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                con.Close();
                return rst;
            }
            finally
            {
                con.Close();
            }
        }

        public Result Get_AMR_ATTACHMENT_ID(int AMRID)
        {
            return STDO.Get_AMR_ATTACHMENT_ID(AMRID);
        }

        public Result Get_PO_ATTACHMENT_ID(int POID)
        {
            return STDO.Get_PO_ATTACHMENT_ID(POID);
        }
        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="sentTo"></param>
        /// <param name="transactionid"></param>
        /// <param name="userid"></param>
        /// <param name="reasonID"></param>
        /// <param name="sentComments"></param>
        /// <param name="dtAttachmentDetail"></param>
        /// <returns>Returns a result set</returns>
        public Result InsertRecord(string sentTo, string transactionid, string userid, Int64 reasonID, string sentComments)
        {
            var parms = new ArrayList();
            SqlConnection con = STDO.GetConnection();
            try
            {
                parms.Add(new SqlParameter("@user_ID", userid));
                parms.Add(new SqlParameter("@transaction_ID", transactionid));
                parms.Add(new SqlParameter("@Sent_to", sentTo));
                parms.Add(new SqlParameter("Reason_ID", reasonID));
                parms.Add(new SqlParameter("@Sent_Comments", sentComments));

                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                Result rst = STDO.InsertNewRoutingRecord(parms, trans);
                if ((bool)rst.IsSuccessful)
                {                    
                    trans.Commit();
                    con.Close();
                    return rst;
                }
                else
                {
                    trans.Rollback();
                    con.Close();
                    return rst;
                }

            }
            catch (Exception ex)
            {
                Result rst = new Result();
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                con.Close();
                return rst;
            }
            finally
            {
                con.Close();
            }
        }
        /// <summary>
        /// This mehthod is written by owais
        /// </summary>
        /// <param name="AMRID"></param>
        /// <param name="dr"></param>
        /// <param name="trans"></param>
        /// <returns>Returns a result set</returns>
        private ArrayList GetAttachmentDetailParams(long AMRID, DataRow dr, SqlTransaction trans)
        {

            ArrayList @params = new ArrayList();

            Result rst2 = STDO.GetAMRTransactionID(AMRID, "PR", trans);

            string strTransactionID = null;
            string NewfileName = null;
            string TransactionId = null;


            if ((bool)rst2.IsSuccessful == true)
            {
                strTransactionID = rst2.ResultSet.Tables[0].Rows[0][0].ToString();

                string companyid = UserProfileInfo.GetProfile.CompanyID.ToString();


                string ExistingFileName = dr["Attachment"].ToString();
                string FourthparamFileName = ExistingFileName.Split('-')[3].ToString().Trim();
                string attachmentdetailid = ExistingFileName.Split('-')[2].ToString().Trim();


                NewfileName = string.Concat(companyid, "-", strTransactionID + "-" + attachmentdetailid + "-" + FourthparamFileName);

                TransactionId = string.Concat(companyid, "-", strTransactionID);

                @params.Add(new SqlParameter("@Administrative_Material_Requisition_ID", AMRID));
                @params.Add(new SqlParameter("@AMR_Attachment_Type_ID", dr["AMR_Attachment_Type_ID"]));
                @params.Add(new SqlParameter("@Attachment", FourthparamFileName));
                @params.Add(new SqlParameter("@Attachment_Ref_No", dr["Attachment_Ref_No"]));
                @params.Add(new SqlParameter("@Transaction_ID", TransactionId));


            }

            return @params;
        }

        private ArrayList GetAttachmentDetailPOParams(long POID, DataRow dr, SqlTransaction trans)
        {

            ArrayList @params = new ArrayList();

            Result rst2 = STDO.GetAMRTransactionID(POID, "PO", trans);

            string strTransactionID = null;
            string NewfileName = null;
            string TransactionId = null;


            if ((bool)rst2.IsSuccessful == true)
            {
                strTransactionID = rst2.ResultSet.Tables[0].Rows[0][0].ToString();

                string companyid = UserProfileInfo.GetProfile.CompanyID.ToString();


                string ExistingFileName = dr["Attachment"].ToString();
                string FourthparamFileName = ExistingFileName.Split('-')[3].ToString().Trim();
                string attachmentdetailid = ExistingFileName.Split('-')[2].ToString().Trim();


                NewfileName = string.Concat(companyid, "-", strTransactionID + "-" + attachmentdetailid + "-" + FourthparamFileName);

                TransactionId = string.Concat(companyid, "-", strTransactionID);

                @params.Add(new SqlParameter("@Purchase_Order_ID", POID));
                @params.Add(new SqlParameter("@PO_Attachment_Type_ID", dr["PO_Attachment_Type_ID"]));
                @params.Add(new SqlParameter("@Attachment", FourthparamFileName));
                @params.Add(new SqlParameter("@Attachment_Ref_No", dr["Attachment_Ref_No"]));
                @params.Add(new SqlParameter("@Transaction_ID", TransactionId));
            }

            return @params;
        }

        public Result SCRPOStartUpData(string User_ID)
        {
            return STDO.SCRPOStartUpData(User_ID);
        }

        public Result SCRStartUpData(string User_ID)
        {
            return STDO.SCRStartUpData(User_ID);
        }
        public Result RoutingData(string LastSentTo, string IRID)
        {
            return STDO.RoutingData(LastSentTo, IRID);
        }

        public Result RoutingDataPO(string LastSentTo, string PRID)
        {
            return STDO.RoutingDataPO(LastSentTo, PRID);
        }

        public Result GetPRRoutingEmailData(string TransactionID)
        {
            return STDO.GetPRRoutingEmailData(TransactionID);
        }

        public Result GetEmailtable(string Send_to, string Prepared_By, int OrderFor, int Branch_Id, string Type, string Transaction_ID)
        {
            return STDO.GetEmailtable(Send_to, Prepared_By, OrderFor, Branch_Id, Type, Transaction_ID);
        }
        
        #endregion

        #region "SetupPurchaseOrderSubstitueUserMethods"
        public string UpdateRecord(string userID, string transactionid)
        {
            string _RetVal = null;
            _RetVal = STDO.UpdateRecord(userID, transactionid);
            return _RetVal;
        }
        #endregion

        #region "IsBravoUploadReport"
        public Result GetPONotUploadedToBravoData(int RowIndex, int Pagesize)
        {
            return STDO.GetPONotUploadedToBravoData(RowIndex, Pagesize);
        }
        public Result GetPONotUploadedToBravoExcel()
        {
            return STDO.GetPONotUploadedToBravoExcel();
        }
        #endregion

        #region PR User Report
        // PR User Report
        public Result GetPRUserReport(int RowIndex, int Pagesize, string UserID, string PR_ID, Int32 ApprovalStatus, string IsBudgeted)
        {
            return STDO.GetPRUserReport(RowIndex, Pagesize, UserID, PR_ID, ApprovalStatus, IsBudgeted);
        }

        public Result GetPRUserReportExcel(string UserID, string PR_ID, Int32 ApprovalStatus, string IsBudgeted)
        {
            return STDO.GetPRUserReportExcel(UserID, PR_ID, ApprovalStatus, IsBudgeted);
        }
        #endregion

        #region UserRollsReport
        //UserRollsReport
        public Result UserRollsReportStartUpData()
        {
            return STDO.UserRollsReportStartUpData();
        }
        public Result GetUserRollsReport(int RowIndex, int Pagesize, string UserID, Int32 RollID)
        {
            return STDO.GetUserRollsReport(RowIndex, Pagesize, UserID, RollID);
        }
        public Result GetUserRollsReportExcel(string UserID, Int32 RollID)
        {
            return STDO.GetUserRollsReportExcel(UserID, RollID);
        }
        #endregion

        #region UserRollsandRightsReport
        //UserRollsandRightsReport
        public Result GetRollsandRightsReport(int RowIndex, int Pagesize, Int32 RollID)
        {
            return STDO.GetRollsandRightsReport(RowIndex, Pagesize, RollID);
        }

        public Result GetRollsandRightsReportExcel(Int32 RollID)
        {
            return STDO.GetRollsandRightsReportExcel(RollID);
        }
        #endregion

        #region OrderForDetailHistoryReport
        public Result GetOrderForHistoryReport(int RowIndex, int Pagesize, string fromDate, string toDate, string OrderFor)
        {
            return STDO.GetOrderForHistoryReport(RowIndex, Pagesize, fromDate, toDate, OrderFor);
        }

        public Result GetOrderForHistoryReportExcel(string fromDate, string toDate, string OrderFor)
        {
            return STDO.GetOrderForHistoryReportExcel(fromDate, toDate, OrderFor);
        }

        public Result GetOrderForReportStartUpData()
        {
            return STDO.GetOrderForReportStartUpData();
        }

        #endregion
    }
}
