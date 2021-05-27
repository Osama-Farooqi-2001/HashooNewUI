using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modules.Common;
using System.Data.SqlClient;
using System.Data;
using System.Collections;

namespace RFQ.DAL.Transaction
{
    class RFQDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public RFQDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }
        #endregion
        #region Procedures

        public Result GetRFQItemReportStartupData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("PROC_RFQ_ITEM_REPORT_GET_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result GetRFQStartupData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("PROC_RFQ_MASTER_GET_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }

        public Result GetSearchRFQClone(string transactionID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", transactionID);
                rst = objDataBase.FillDataSet("SP_GET_SEARCH_FILTER_RFQCLONE_BY_RFQID", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result getStartUpdataRFQBasic()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("PROC_RFQ_BASIC_MASTER_GET_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }




        public Result InsertRecord(string _RFQTitle, long _Project_ID, long _Created_By_ID, DateTime _Created_By_Date)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQTitle", _RFQTitle);
                objCommand.Parameters.AddWithValue("@Project_ID", _Project_ID);
                objCommand.Parameters.AddWithValue("@Created_By_ID", _Created_By_ID);
                objCommand.Parameters.AddWithValue("@Created_By_Date", _Created_By_Date);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_BASIC_MASTER_INSERT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result UpdateApprovalRecord(long _RFQID, string _Is_Approval1Comment, bool _Is_Approval1, DateTime? _Approval1_Date, int? _Approval1_By_ID,

          string _Is_Approval2Comment, bool _Is_Approval2, DateTime? _Approval2_Date, int? _Approval2_By_ID,
           string _Is_Approval3Comment, bool _Is_Approval3, DateTime? _Approval3_Date, int? _Approval3_By_ID,
             string _Is_Approval4Comment, bool _Is_Approval4, DateTime? _Approval4_Date, int? _Approval4_By_ID,
             string _Is_Approval5Comment, bool _Is_Approved5, DateTime? _Approval5_Date, int? _Approval5_By_ID
            )
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQID);
                if (((_Approval1_By_ID.ToString() != String.Empty) && (_Approval1_By_ID.ToString() != "")))
                {
                    objCommand.Parameters.AddWithValue("@Approval1_By_ID", _Approval1_By_ID);
                    objCommand.Parameters.AddWithValue("@Approval1_Date", _Approval1_Date);
                    objCommand.Parameters.AddWithValue("@Is_Approval1", _Is_Approval1);

                }

                if (_Approval2_By_ID.ToString() != "0")
                {

                    objCommand.Parameters.AddWithValue("@Approval2_By_ID", _Approval2_By_ID);
                    objCommand.Parameters.AddWithValue("@Approval2_Date", _Approval2_Date);
                    objCommand.Parameters.AddWithValue("@Is_Approval2", _Is_Approval2);

                }

                if (_Approval3_By_ID.ToString() != "0")
                {
                    objCommand.Parameters.AddWithValue("@Approval3_By_ID", _Approval3_By_ID);
                    objCommand.Parameters.AddWithValue("@Approval3_Date", _Approval3_Date);
                    objCommand.Parameters.AddWithValue("@Is_Approval3", _Is_Approval3);


                }
                if (_Approval4_By_ID.ToString() != "0")
                {

                    objCommand.Parameters.AddWithValue("@Approval4_By_ID", _Approval4_By_ID);
                    objCommand.Parameters.AddWithValue("@Approval4_Date", _Approval4_Date);
                    objCommand.Parameters.AddWithValue("@Is_Approval4", _Is_Approval4);

                }


                if (_Approval5_By_ID.ToString() != "0")
                {

                    objCommand.Parameters.AddWithValue("@Approval5_By_ID", _Approval5_By_ID);
                    objCommand.Parameters.AddWithValue("@Approval5_Date", _Approval5_Date);
                    objCommand.Parameters.AddWithValue("@Is_Approved5", _Is_Approved5);

                }


                //objCommand.Parameters.AddWithValue("@Publication_Date", _PublicationDate);

                rst = objDataBase.ExecuteScalar("SP_RFQ_COMPARATIVEAPPROVAL_UPDATE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }

        }

        public Result UpdateRecord(
            long _RFQID,
            string _RFQTitle,
            string _RFQDescription,
            int? _TypeSupplierAccess,
            int? _ViewResponseOptionID,
            int? _VisibleEvaluationCommentID,
            bool _EnableOpeningCommittee,
            bool _Auto_Publication,
            DateTime? _Auto_PublicationDate,
            //DateTime? _PublicationDate,
            DateTime? _ClosingDate,
            DateTime? _EndDateBuyerReply,
            bool _Qualification_Envelope_Required,
            bool _Technical_Envelope_Required,
            bool _Commercial_Envelope_Required,
            int _Response_Ranking_ID,
            long _Modified_By_ID,
            DateTime _Modified_Date,
            DateTime? _Delivery_Date,
            string _Payment_Terms
            )
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQID", _RFQID);
                objCommand.Parameters.AddWithValue("@RFQTitle", _RFQTitle);
                objCommand.Parameters.AddWithValue("@RFQDescription", _RFQDescription);
                objCommand.Parameters.AddWithValue("@SupplierAccessID", !string.IsNullOrEmpty(_TypeSupplierAccess.ToString()) ? _TypeSupplierAccess : null);
                objCommand.Parameters.AddWithValue("@ViewResponseOptionID", !string.IsNullOrEmpty(_ViewResponseOptionID.ToString()) ? _ViewResponseOptionID : null);
                objCommand.Parameters.AddWithValue("@VisibleEvaluationCommentID", !string.IsNullOrEmpty(_VisibleEvaluationCommentID.ToString()) ? _VisibleEvaluationCommentID : null);
                objCommand.Parameters.AddWithValue("@EnableOpeningCommittee", _EnableOpeningCommittee);
                objCommand.Parameters.AddWithValue("@Auto_Publication", _Auto_Publication);
                objCommand.Parameters.AddWithValue("@Auto_Publication_Date", _Auto_PublicationDate);
                //objCommand.Parameters.AddWithValue("@Publication_Date", _PublicationDate);
                objCommand.Parameters.AddWithValue("@Closing_Date", _ClosingDate);
                objCommand.Parameters.AddWithValue("@EndDateBuyerReply", _EndDateBuyerReply);
                objCommand.Parameters.AddWithValue("@Qualification_Envelope_Required", _Qualification_Envelope_Required);
                objCommand.Parameters.AddWithValue("@Technical_Envelope_Required", _Technical_Envelope_Required);
                objCommand.Parameters.AddWithValue("@Commercial_Envelope_Required", _Commercial_Envelope_Required);
                objCommand.Parameters.AddWithValue("@Response_Ranking_ID", _Response_Ranking_ID);
                objCommand.Parameters.AddWithValue("@Modified_By_ID", _Modified_By_ID);
                objCommand.Parameters.AddWithValue("@Modified_Date", _Modified_Date);
                objCommand.Parameters.AddWithValue("@Delivery_Date", _Delivery_Date);
                objCommand.Parameters.AddWithValue("@Payment_Terms", _Payment_Terms);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_MASTER_UPDATE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result RFQGetMasterData(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                rst = objDataBase.FillDataSet("PROC_RFQ_MASTER_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }




        public Result EmailInsertRecord(long _RFQ_ID, long _EmployeeEmailID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@EmployeeEmailID", _EmployeeEmailID);
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_EMAIL_DETAIL_INSERT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result RFQTechnicalCommercialDetailGetData(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                rst = objDataBase.FillDataSet("PROC_RFQ_TECHNICAL_COMMERCIAL_BUTTON_CHECK", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result RFQEmailDetailGetData(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                rst = objDataBase.FillDataSet("PROC_RFQ_EMAIL_DETAIL_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result EmailDeleteRecord(long _RFQ_Recipient_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_Recipient_ID", _RFQ_Recipient_ID);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_EMAIL_DETAIL_DELETE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }


        public Result SupplierInsertRecord(long _RFQ_ID, long _SupplierID, long Modified_By_ID, DateTime Modified_Date, long Created_By_ID, DateTime Created_By_Date)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@SupplierID", _SupplierID);
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@ModifiedByID", Modified_By_ID);
                objCommand.Parameters.AddWithValue("@ModifiedDate", Modified_Date);
                objCommand.Parameters.AddWithValue("@CreatedByID", Created_By_ID);
                objCommand.Parameters.AddWithValue("@CreatedDate", Created_By_Date);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_SUPPLIER_DETAIL_INSERT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result RFQSupplierDetailGetData(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                rst = objDataBase.FillDataSet("PROC_RFQ_INVITE_SUPPLIER_DETAIL_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result SupplierDeleteRecord(long RFQ_Supplier_Detail_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_Supplier_Detail_ID", RFQ_Supplier_Detail_ID);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_INVITE_SUPPLIER_DETAIL_DELETE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result AttachmentInsertRecord(long _RFQ_ID, string _Attachment, char _AttachmentVisable)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Attachment", _Attachment);
                objCommand.Parameters.AddWithValue("@AttachmentVisable", _AttachmentVisable);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_ATTACHMENT_DETAIL_INSERT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result RFQAttachmentDetailGetData(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                rst = objDataBase.FillDataSet("PROC_RFQ_ATTACHMENT_DETAIL_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        
               public Result EmployeeCheck(long _RFQ_ID, int Employee_id)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Employee_ID", Employee_id);
                rst = objDataBase.FillDataSet("PROC_RFQ_CHECK_EMAIL_ADD", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result SupplierCheck(long _RFQ_ID, int Supplier_id)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Supplier_ID", Supplier_id);
                rst = objDataBase.FillDataSet("PROC_RFQ_CHECK_SUPPLIER_ADD", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        
        public Result AttachmentDeleteRecord(long RFQ_Attach_Detail_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_Attach_Detail_ID", RFQ_Attach_Detail_ID);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_ATTACHMENT_DETAIL_DELETE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result SectionDetailInsert(long _RFQ_ID, long _Envelop_ID, int _Section_Type_ID, string _Section_Title, bool _IsPriceSection, long _Created_By_ID, DateTime _Created_By_Date)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Envelop_ID", _Envelop_ID);
                objCommand.Parameters.AddWithValue("@Section_Type_ID", _Section_Type_ID);
                objCommand.Parameters.AddWithValue("@Section_Title", _Section_Title);
                objCommand.Parameters.AddWithValue("@IsPriceSection", _IsPriceSection == false ? false : _IsPriceSection);
                objCommand.Parameters.AddWithValue("@Created_By_ID", _Created_By_ID);
                objCommand.Parameters.AddWithValue("@Created_By_Date", _Created_By_Date);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_SECTION_DETAIL_INSERT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result SectionDetailUpdate(long _SectionDetailID, string _Section_Title, long _Modified_By_ID, DateTime _Modified_By_Date)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@SectionDetailID", _SectionDetailID);
                objCommand.Parameters.AddWithValue("@Section_Title", _Section_Title);
                objCommand.Parameters.AddWithValue("@Modified_By_ID", _Modified_By_ID);
                objCommand.Parameters.AddWithValue("@Modified_By_Date", _Modified_By_Date);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_SECTION_DETAIL_UPDATE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result RFQSectionDetailGetData(long _RFQ_ID, int _EnvelopID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@EnvelopID", _EnvelopID);
                rst = objDataBase.FillDataSet("PROC_RFQ_SECTION_DETAIL_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result RFQQuestionDetailGetData(long _RFQ_ID, int _Envelop_ID, long _RFQ_Section_Detail_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Envelop_ID", _Envelop_ID);
                objCommand.Parameters.AddWithValue("@RFQ_Section_Detail_ID", _RFQ_Section_Detail_ID);
                rst = objDataBase.FillDataSet("PROC_RFQ_QUESTION_DETAIL_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result RFQQuestionItemDetailGetData(long _RFQ_ID, int _Envelop_ID, long _RFQ_Section_Detail_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Envelop_ID", _Envelop_ID);
                objCommand.Parameters.AddWithValue("@RFQ_Section_Detail_ID", _RFQ_Section_Detail_ID);
                rst = objDataBase.FillDataSet("PROC_RFQ_QUESTION_ITEM_DETAIL_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result RFQQuestionDetailInsert(long _RFQ_ID, long _Envelop_ID, long RFQ_Section_Detail_ID, string Question, string Question_Description, long _Created_By_ID, DateTime _Created_By_Date)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Envelop_ID", _Envelop_ID);
                objCommand.Parameters.AddWithValue("@RFQ_Section_Detail_ID", RFQ_Section_Detail_ID);
                objCommand.Parameters.AddWithValue("@Question", Question);
                objCommand.Parameters.AddWithValue("@Question_Description", Question_Description);
                objCommand.Parameters.AddWithValue("@Created_By_ID", _Created_By_ID);
                objCommand.Parameters.AddWithValue("@Created_By_Date", _Created_By_Date);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_QUESTION_DETAIL_INSERT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result RFQQuestionItemDetailInsert(long _RFQ_ID, long _Envelop_ID, long RFQ_Section_Detail_ID, string Item_ID, string Item_Description, int UnitOfMeasurement, decimal Quantity, long _Created_By_ID, DateTime _Created_By_Date)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Envelop_ID", _Envelop_ID);
                objCommand.Parameters.AddWithValue("@RFQ_Section_Detail_ID", RFQ_Section_Detail_ID);
                objCommand.Parameters.AddWithValue("@Item_ID", Item_ID == string.Empty ? null : Item_ID);
                objCommand.Parameters.AddWithValue("@Item_Description", Item_Description);
                objCommand.Parameters.AddWithValue("@Units_Of_Measurement", UnitOfMeasurement);
                objCommand.Parameters.AddWithValue("@Quantity", Quantity);
                objCommand.Parameters.AddWithValue("@Created_By_ID", _Created_By_ID);
                objCommand.Parameters.AddWithValue("@Created_By_Date", _Created_By_Date);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_QUESTION_ITEM_DETAIL_INSERT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result UpdateSequenceNumberItem(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);


                rst = objDataBase.ExecuteScalar("PROC_RFQ_QUESTION_ITEM_DETAIL_UPDATE_SEQUENCE_NUMBER", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result updateSectionSequencenumber(long _RFQ_ID, long Envelop)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);

                objCommand.Parameters.AddWithValue("@Envelopeid", Envelop);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_SECTION_DETAIL_DELETE_SEQUENCE_NUMBER", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result RFQCloneInsert(long _OLDRFQ_ID, long _NEWRFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@OLDRFQID", _OLDRFQ_ID);
                objCommand.Parameters.AddWithValue("@NEWRFQID", _NEWRFQ_ID);

                rst = objDataBase.ExecuteScalar("PROC_RFQ_CLONE_INSERT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result updateSequencenumber(long _RFQ_ID,long Envelopid,long sectionid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Envelop_ID", Envelopid);
                objCommand.Parameters.AddWithValue("@Sectionid", sectionid);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_QUESTION_DETAIL_UPDATE_SEQUENCE_NUMBER", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result RFQQuestionItemDetailInsertUpdateSupplierReplied(long _RFQ_ID, int Detail_ID, int Status)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Detail_ID", Detail_ID);
                objCommand.Parameters.AddWithValue("@Status", Status);

                rst = objDataBase.ExecuteScalar("PROC_RFQ_QUESTION_ITEM_DETAIL_INSERT_UPDATE_SUPPLIER_REPLIED", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result QuestionDetailDeleteRecord(long RFQ_Question_Detail_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_Question_Detail_ID", RFQ_Question_Detail_ID);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_QUESTION_DETAIL_DELETE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result QuestionItemDetailDeleteRecord(long RFQ_ITEM_DETAIL_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ITEM_DETAIL_ID", RFQ_ITEM_DETAIL_ID);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_QUESTION_ITEM_DETAIL_DELETE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result RFQQuestionDetailUpdate(long _RFQQuestionDetailID, long _RFQ_ID, long _Envelop_ID, long RFQ_Section_Detail_ID, string Question, string Question_Description, long _Modified_By_ID, DateTime _Modified_By_Date, long _SequenceNo)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQQuestionDetailID", _RFQQuestionDetailID);
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Envelop_ID", _Envelop_ID);
                objCommand.Parameters.AddWithValue("@RFQ_Section_Detail_ID", RFQ_Section_Detail_ID);
                objCommand.Parameters.AddWithValue("@Question", Question);
                objCommand.Parameters.AddWithValue("@Question_Description", Question_Description);
                objCommand.Parameters.AddWithValue("@Modified_By_ID", _Modified_By_ID);
                objCommand.Parameters.AddWithValue("@Modified_By_Date", _Modified_By_Date);
                objCommand.Parameters.AddWithValue("@SequenceNo", _SequenceNo);

                rst = objDataBase.ExecuteScalar("PROC_RFQ_QUESTION_DETAIL_UPDATE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result RFQQuestionItemDetailUpdate(long _RFQQuestionItemDetailID, long _RFQ_ID, long _Envelop_ID, long RFQ_Section_Detail_ID, string Item_ID, string Item_Description, int UnitOfMeasurement, decimal Quantity, long _Modified_By_ID, DateTime _Modified_By_Date, long _SequenceNo)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_Item_Detail_ID", _RFQQuestionItemDetailID);
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Envelop_ID", _Envelop_ID);
                objCommand.Parameters.AddWithValue("@RFQ_Section_Detail_ID", RFQ_Section_Detail_ID);
                objCommand.Parameters.AddWithValue("@Item_ID", Item_ID == string.Empty ? null : Item_ID);
                objCommand.Parameters.AddWithValue("@Item_Description", Item_Description);
                objCommand.Parameters.AddWithValue("@Units_Of_Measurement", UnitOfMeasurement);
                objCommand.Parameters.AddWithValue("@Quantity", Quantity);
                objCommand.Parameters.AddWithValue("@Modified_By_ID", _Modified_By_ID);
                objCommand.Parameters.AddWithValue("@Modified_By_Date", _Modified_By_Date);
                objCommand.Parameters.AddWithValue("@SequenceNo", _SequenceNo);

                rst = objDataBase.ExecuteScalar("PROC_RFQ_QUESTION_ITEM_DETAIL_UPDATE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result SectionDetailDeleteRecord(long RFQSectionDetailID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQSectionDetailID", RFQSectionDetailID);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_SECTION_DETAIL_DELETE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }



        ///////////////////////////////////////////

        public Result GetAllMyRFQListExcelRecords(int Status, long loginUserID, string rfqcode, string rfqtitle, string frmdate, string todate, int RfqStatus, string closingfrmdate, string closingtodate, string Publicationfrmdate, string Publicationtodate, string project)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.AddWithValue("@Status", Status);

                objCommand.Parameters.AddWithValue("@RFQCode", rfqcode);
                objCommand.Parameters.AddWithValue("@RFQTitle", rfqtitle);
                objCommand.Parameters.AddWithValue("@FrmDate", frmdate);
                objCommand.Parameters.AddWithValue("@ToDate", todate);
                objCommand.Parameters.AddWithValue("@RFQStatus", RfqStatus);
                objCommand.Parameters.AddWithValue("@ClosingFrmDate", closingfrmdate);
                objCommand.Parameters.AddWithValue("@ClosingToDate", closingtodate);
                objCommand.Parameters.AddWithValue("@PublicationFrmDate", Publicationfrmdate);
                objCommand.Parameters.AddWithValue("@PublicationToDate", Publicationtodate);
                objCommand.Parameters.AddWithValue("@Project", project);
                objCommand.Parameters.AddWithValue("@LoginUserID", loginUserID);
                rst = objDataBase.FillDataSet("PROC_RFQ_LIST_EXCEL_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }

        public Result GetRFQReportsDataExcel(int Status, long loginUserID, string rfqcode, string rfqtitle, string frmdate,
         string todate, int RfqStatus, string closingfrmdate, string closingtodate, string Publicationfrmdate, string Publicationtodate, string project, int userid, int branchid, long supplierid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
               
                objCommand.Parameters.AddWithValue("@Status", Status);

                objCommand.Parameters.AddWithValue("@RFQCode", rfqcode);
                objCommand.Parameters.AddWithValue("@RFQTitle", rfqtitle);
                objCommand.Parameters.AddWithValue("@FrmDate", frmdate);
                objCommand.Parameters.AddWithValue("@ToDate", todate);
                objCommand.Parameters.AddWithValue("@RFQStatus", RfqStatus);
                objCommand.Parameters.AddWithValue("@ClosingFrmDate", closingfrmdate);
                objCommand.Parameters.AddWithValue("@ClosingToDate", closingtodate);
                objCommand.Parameters.AddWithValue("@PublicationFrmDate", Publicationfrmdate);
                objCommand.Parameters.AddWithValue("@PublicationToDate", Publicationtodate);


                objCommand.Parameters.AddWithValue("@Userid", userid);
                objCommand.Parameters.AddWithValue("@Branchid", branchid);
                objCommand.Parameters.AddWithValue("@Project", project);
                objCommand.Parameters.AddWithValue("@LoginUserID", loginUserID);
                objCommand.Parameters.AddWithValue("@Suppid", supplierid);
                rst = objDataBase.FillDataSet("PROC_RFQ_REPORT_DATA_EXCEL", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }


        public Result GetRFQComparisonReportsData( string rfqcode, string rfqtitle, string frmdate,string todate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
             

                objCommand.Parameters.AddWithValue("@RFQCode", rfqcode);
                objCommand.Parameters.AddWithValue("@RFQTitle", rfqtitle);
                objCommand.Parameters.AddWithValue("@FrmDate", frmdate);
                objCommand.Parameters.AddWithValue("@ToDate", todate);

                rst = objDataBase.FillDataSet("PROC_RFQ_COMPARISON_REPORT_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result GetRFQReportsData(int _strRecord, int _maxRecord, int Status, long loginUserID, string rfqcode, string rfqtitle, string frmdate,
         string todate, int RfqStatus, string closingfrmdate, string closingtodate, string Publicationfrmdate, string Publicationtodate, string project, int userid, int branchid, long supplierid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", _strRecord);
                objCommand.Parameters.AddWithValue("@pageSize", _maxRecord);
                objCommand.Parameters.AddWithValue("@Status", Status);

                objCommand.Parameters.AddWithValue("@RFQCode", rfqcode);
                objCommand.Parameters.AddWithValue("@RFQTitle", rfqtitle);
                objCommand.Parameters.AddWithValue("@FrmDate", frmdate);
                objCommand.Parameters.AddWithValue("@ToDate", todate);
                objCommand.Parameters.AddWithValue("@RFQStatus", RfqStatus);
                objCommand.Parameters.AddWithValue("@ClosingFrmDate", closingfrmdate);
                objCommand.Parameters.AddWithValue("@ClosingToDate", closingtodate);
                objCommand.Parameters.AddWithValue("@PublicationFrmDate", Publicationfrmdate);
                objCommand.Parameters.AddWithValue("@PublicationToDate", Publicationtodate);


                objCommand.Parameters.AddWithValue("@Userid", userid);
                objCommand.Parameters.AddWithValue("@Branchid", branchid);
                objCommand.Parameters.AddWithValue("@Project", project);
                objCommand.Parameters.AddWithValue("@LoginUserID", loginUserID);
                objCommand.Parameters.AddWithValue("@Suppid", supplierid);
                rst = objDataBase.FillDataSet("PROC_RFQ_REPORT_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result GetAllMyRFQListRecords(int _strRecord, int _maxRecord, int Status, long loginUserID, string rfqcode, string rfqtitle, string frmdate,
            string todate, int RfqStatus, string closingfrmdate, string closingtodate, string Publicationfrmdate, string Publicationtodate, string project)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", _strRecord);
                objCommand.Parameters.AddWithValue("@pageSize", _maxRecord);
                objCommand.Parameters.AddWithValue("@Status", Status);

                objCommand.Parameters.AddWithValue("@RFQCode", rfqcode);
                objCommand.Parameters.AddWithValue("@RFQTitle", rfqtitle);
                objCommand.Parameters.AddWithValue("@FrmDate", frmdate);
                objCommand.Parameters.AddWithValue("@ToDate", todate);
                objCommand.Parameters.AddWithValue("@RFQStatus", RfqStatus);
                objCommand.Parameters.AddWithValue("@ClosingFrmDate", closingfrmdate);
                objCommand.Parameters.AddWithValue("@ClosingToDate", closingtodate);
                objCommand.Parameters.AddWithValue("@PublicationFrmDate", Publicationfrmdate);
                objCommand.Parameters.AddWithValue("@PublicationToDate", Publicationtodate);
                objCommand.Parameters.AddWithValue("@Project", project);
                objCommand.Parameters.AddWithValue("@LoginUserID", loginUserID);
                rst = objDataBase.FillDataSet("PROC_RFQ_LIST_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result GetAllMyRFQListSupplierExcelRecords(int Status, long? supplierID, string rfqcode, string rfqtitle, string closingfrmdate, string closingtodate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQCode", rfqcode);
                objCommand.Parameters.AddWithValue("@RFQTitle", rfqtitle);
                objCommand.Parameters.AddWithValue("@Status", Status);
                objCommand.Parameters.AddWithValue("@SupplierID", supplierID);
                objCommand.Parameters.AddWithValue("@ClosingFrmDate", closingfrmdate);
                objCommand.Parameters.AddWithValue("@ClosingToDate", closingtodate);
                rst = objDataBase.FillDataSet("PROC_RFQ_LIST_EXCEL_DATA_SUPPLIER", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result GetAllMyRFQListSupplierRecords(int _strRecord, int _maxRecord, int Status, long? supplierID, string rfqcode, string rfqtitle, string closingfrmdate, string closingtodate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", _strRecord);
                objCommand.Parameters.AddWithValue("@pageSize", _maxRecord);
                objCommand.Parameters.AddWithValue("@RFQCode", rfqcode);
                objCommand.Parameters.AddWithValue("@RFQTitle", rfqtitle);
                objCommand.Parameters.AddWithValue("@Status", Status);
                objCommand.Parameters.AddWithValue("@SupplierID", supplierID);
                objCommand.Parameters.AddWithValue("@ClosingFrmDate", closingfrmdate);
                objCommand.Parameters.AddWithValue("@ClosingToDate", closingtodate);
                rst = objDataBase.FillDataSet("PROC_RFQ_LIST_DATA_SUPPLIER", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }


        public Result RFQSupplierResponseQuestionDetailGetData(long _RFQ_ID, int _Envelop_ID, long _RFQ_Section_Detail_ID, long SupplierID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Envelop_ID", _Envelop_ID);
                objCommand.Parameters.AddWithValue("@RFQ_Section_Detail_ID", _RFQ_Section_Detail_ID);
                objCommand.Parameters.AddWithValue("@SupplierID", SupplierID);
                rst = objDataBase.FillDataSet("PROC_RFQ_SUPPLIER_RESPONSE_DETAIL_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result RFQSupplierResponseQuestionItemDetailGetData(long _RFQ_ID, int _Envelop_ID, long _RFQ_Section_Detail_ID, long SupplierID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Envelop_ID", _Envelop_ID);
                objCommand.Parameters.AddWithValue("@RFQ_Section_Detail_ID", _RFQ_Section_Detail_ID);
                objCommand.Parameters.AddWithValue("@SupplierID", SupplierID);
                rst = objDataBase.FillDataSet("PROC_RFQ_SUPPLIER_RESPONSE_ITEM_DETAIL_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }

        public Result RFQSupplierResponseQuestionDetailInsert(DataTable _dt, long Created_By_ID, DateTime Created_By_Date)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_SUPPLIER_QUESTION_RESPONSE_DETAIL", _dt);
                objCommand.Parameters.AddWithValue("@Created_By_ID", Created_By_ID);
                objCommand.Parameters.AddWithValue("@Created_By_Date", Created_By_Date);
                rst = objDataBase.FillDataSet("PROC_RFQ_SUPPLIER_RESPONSE_DETAIL_INSERT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }


        public Result RFQSupplierResponseQuestionItemDetailUpdate(long RFQ_ITEM_DETAIL_ID, int Supplier_ID, string Unit_Price, string Comments, int Status, string Alternate_price, string Additional_Cost)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ITEM_DETAIL_ID", RFQ_ITEM_DETAIL_ID);
                objCommand.Parameters.AddWithValue("@Supplier_ID", Supplier_ID);
                objCommand.Parameters.AddWithValue("@Unit_Price", Unit_Price);
                objCommand.Parameters.AddWithValue("@Comments", Comments);
                objCommand.Parameters.AddWithValue("@Status", Status);
                objCommand.Parameters.AddWithValue("@Alternate_price", Alternate_price);
                objCommand.Parameters.AddWithValue("@Additional_Cost", Additional_Cost);
                rst = objDataBase.FillDataSet("PROC_RFQ_SUPPLIER_RESPONSE_ITEM_DETAIL_UPDATE", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result RFQSupplierResponseQuestionItemDetailInsert(DataTable _dt, long Created_By_ID, DateTime Created_By_Date)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_SUPPLIER_ITEM_RESPONSE_DETAIL", _dt);
                objCommand.Parameters.AddWithValue("@Created_By_ID", Created_By_ID);
                objCommand.Parameters.AddWithValue("@Created_By_Date", Created_By_Date);
                rst = objDataBase.FillDataSet("PROC_RFQ_SUPPLIER_RESPONSE_ITEM_DETAIL_INSERT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }

        public Result GetRFQIDList()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                rst = objDataBase.FillDataSet("PROC_RFQ_ID_LIST_ACTIVITY_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }


        public Result Get_RFQ_PENDING_Excel( string _Status, string _UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
      
                objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status;
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID;

                rst = objDataBase.FillDataSet("SP_RFQ_LIST_MY_PENDING_COMPARATIVE_Excel", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }
        public Result Get_RFQ_PENDING_List(int _strRecord, int _maxRecord, string _Status, string _UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@startRowIndex", SqlDbType.VarChar).Value = _strRecord;
                objCommand.Parameters.Add("@pageSize", SqlDbType.VarChar).Value = _maxRecord;
                objCommand.Parameters.Add("@Status", SqlDbType.VarChar).Value = _Status;
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = _UserID;

                rst = objDataBase.FillDataSet("SP_RFQ_LIST_MY_PENDING_COMPARATIVE", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetDataRFQItemReport(int _strRecord, int _maxRecord, string item, string question, string _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@startRowIndex", SqlDbType.VarChar).Value = _strRecord;
                objCommand.Parameters.Add("@pageSize", SqlDbType.VarChar).Value = _maxRecord;
                objCommand.Parameters.AddWithValue("@RFQItem", item);
                objCommand.Parameters.AddWithValue("@RFQQuestion", question);
                objCommand.Parameters.AddWithValue("@RFQCode", _RFQ_ID);
                rst = objDataBase.FillDataSet("PROC_RFQ_ITEM_REPORT_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result GetDataActivitylogReport(string _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                rst = objDataBase.FillDataSet("PROC_RFQ_ACTIVITY_LOG_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result GetRFQListStartupData(bool visableBuyer, bool visableSupplier)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Visable_To_Buyer", visableBuyer);
                objCommand.Parameters.AddWithValue("@Visable_To_Supplier", visableSupplier);
                rst = objDataBase.FillDataSet("PROC_RFQ_LIST_GET_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result OpeningCommitteeInsertRecord(long _RFQ_ID, long Employee_ID, long Department_ID, int Envelop_ID, long Created_By_ID, DateTime Created_By_Date)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Employee_ID", Employee_ID);
                objCommand.Parameters.AddWithValue("@Department_ID", Department_ID);
                objCommand.Parameters.AddWithValue("@Envelop_ID", Envelop_ID);
                objCommand.Parameters.AddWithValue("@Created_By_ID", Created_By_ID);
                objCommand.Parameters.AddWithValue("@Created_By_Date", Created_By_Date);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_OPENING_COMMITTEE_DETAIL_INSERT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result RFQOpeningCommitteeDetailGetData(long _RFQ_ID, int EnvelopID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@EnvelopID", EnvelopID);
                rst = objDataBase.FillDataSet("PROC_RFQ_OPENING_COMMITTEE_DETAIL_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result OpeningCommitteeDeleteRecord(long _RFQ_Opening_Commitee_Detail_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_Opening_Commitee_Detail_ID", _RFQ_Opening_Commitee_Detail_ID);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_OPENING_COMMITTEE_DETAIL_DELETE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result RFQEvaluationGroupDetailGetData(long _RFQ_ID, int EnvelopID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@EnvelopID", EnvelopID);
                rst = objDataBase.FillDataSet("PROC_RFQ_EVALUATION_GROUP_DETAIL_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result EvaluationGroupInsertRecord(long _RFQ_ID, long Employee_ID, long Department_ID, int Envelop_ID, bool Edit_Comment, bool Edit_Score, bool Freeze_Evalution, bool Status, long Created_By_ID, DateTime Created_By_Date)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Employee_ID", Employee_ID);
                objCommand.Parameters.AddWithValue("@Department_ID", Department_ID);
                objCommand.Parameters.AddWithValue("@Envelop_ID", Envelop_ID);
                objCommand.Parameters.AddWithValue("@Edit_Comment", Edit_Comment);
                objCommand.Parameters.AddWithValue("@Edit_Score", Edit_Score);
                objCommand.Parameters.AddWithValue("@Freeze_Evalution", Freeze_Evalution);
                objCommand.Parameters.AddWithValue("@Status", Status);
                objCommand.Parameters.AddWithValue("@Created_By_ID", Created_By_ID);
                objCommand.Parameters.AddWithValue("@Created_By_Date", Created_By_Date);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_EVALUATION_GROUP_DETAIL_INSERT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result EvaluationGroupDeleteRecord(long _RFQ_Evaluation_Detail_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_Evaluation_Detail_ID", _RFQ_Evaluation_Detail_ID);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_EVALUATION_GROUP_DETAIL_DELETE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result IsSupplierValidateByRFQ(long RFQ_ID, long SupplierID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", RFQ_ID);
                objCommand.Parameters.AddWithValue("@SupplierID", SupplierID);
                rst = objDataBase.FillDataSet("PROC_RFQ_IS_SUPPLIER_VALIDATE_BY_ID", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result CheckSupplierBidForActivityy(long RFQ_ID, long SupplierID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", RFQ_ID);
                objCommand.Parameters.AddWithValue("@SupplierID", SupplierID);
                rst = objDataBase.FillDataSet("PROC_RFQ_SUPPLIER_BID_FOR_ACTIVITY", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        
        public Result SuplierAccepted_RejectedBidUpdate(long _RFQ_ID, long _SupplierID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@SupplierID", _SupplierID);
                //objCommand.Parameters.AddWithValue("@Is_Supplier_Accepted", _IsSupplierAccepted);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_SUPPLIER_BID_SUBMITED_UPDATE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }



        public Result RFQSupplierResponseAttachmentInsertRecord(long _RFQ_ID, int _Envelop_ID, long _SupplierID, string _Attachment, string _Comments, long _Created_By_ID, DateTime _Created_Date)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Envelop_ID", _Envelop_ID);
                objCommand.Parameters.AddWithValue("@Supplier_ID", _SupplierID);
                objCommand.Parameters.AddWithValue("@Attachment", _Attachment);
                objCommand.Parameters.AddWithValue("@Comments", _Comments);
                objCommand.Parameters.AddWithValue("@Created_By_ID", _Created_By_ID);
                objCommand.Parameters.AddWithValue("@Created_Date", _Created_Date);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_SUPPLIER_ATTACHMENT_DETAIL_INSERT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result RFQSupplierResponseAttachmentDetailGetData(long _RFQ_ID, long _SupplierID, long _Envelop_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@SupplierID", _SupplierID);
                objCommand.Parameters.AddWithValue("@EnvelopID", _Envelop_ID);
                rst = objDataBase.FillDataSet("PROC_RFQ_SUPPLIER_ATTACHMENT_DETAIL_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result RFQSupplierResponseAttachmentDeleteRecord(long _RFQ_Supplier_Item_Response_Detail_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_Supplier_Attachment_Detail_ID", _RFQ_Supplier_Item_Response_Detail_ID);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_SUPPLIER_ATTACHMENT_DETAIL_DELETE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result RFQInviteSupplierDelete(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);

                rst = objDataBase.ExecuteScalar("PROC_RFQ_ALL_SUPPLIER_DELETE_INVITE_SUPPLIER", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result RFQStatusDetailInsertRecordPublish(long _RFQ_ID, int _RFQ_Status_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@RFQ_Status_ID", _RFQ_Status_ID);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_STATUS_DETAIL_INSERT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result RFQPublishEnvelopDataCheck(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);

                rst = objDataBase.FillDataSet("PROC_RFQ_PUBLISH_CHECK_ENVELOP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result RFQStartEvaluationUpdateInviteTable(long _RFQ_ID, int ModifiedByID, int Evaluation)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@ModifiedByID",   ModifiedByID);
                objCommand.Parameters.AddWithValue("@Evaluation", Evaluation);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_START_EVALUATION_UPDATE_INVITE_TABLE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result RFQStatusDetailInsertRecord(long _RFQ_ID, int _RFQ_Status_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@RFQ_Status_ID", _RFQ_Status_ID);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_STATUS_DETAIL_INSERT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result SuplierAcceptedResponseUpdate(long _RFQ_ID, long _SupplierID, bool _IsSupplierAccepted)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@SupplierID", _SupplierID);
                objCommand.Parameters.AddWithValue("@Is_Supplier_Accepted", _IsSupplierAccepted);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_SUPPLIER_ACCEPTED_RESPONSE_UPDATE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result RFQUpdateEnvelopResponse(long _RFQ_ID, long _SupplierID, int _EnvelopID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@SupplierID", _SupplierID);
                objCommand.Parameters.AddWithValue("@EnvelopID", _EnvelopID);
                rst = objDataBase.FillDataSet("PROC_RFQ_SUPPLIER_ENVELOP_RESPONSE_UPDATE", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }
        public Result ValidateSupplierResponse(long _RFQ_ID, long _SupplierID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@Supplier_ID", _SupplierID);
                //objCommand.Parameters.AddWithValue("@Is_Supplier_Accepted", _IsSupplierAccepted);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_SUPPLIER_RESPONSE_VALIDATE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result GetRFQOpenToAllSupplierData(int _strRecord, int _maxRecord, long Supplier_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@startRowIndex", _strRecord);
                objCommand.Parameters.AddWithValue("@pageSize", _maxRecord);
                objCommand.Parameters.AddWithValue("@Supplier_ID", Supplier_ID);
                rst = objDataBase.FillDataSet("PROC_RFQ_LIST_DATA_SUPPLIER_OPEN_TO_ALL", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }

        public Result RFQInsertSelfInvite(long _RFQ_ID, long _SupplierID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                //objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                //objCommand.Parameters.AddWithValue("@SupplierID", _SupplierID);
                //rst = objDataBase.FillDataSet("PROC_RFQ_SUPPLIER_DETAIL_INSERT_SELF_INVITE", objCommand);
                //return rst;
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@SupplierID", _SupplierID);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_SUPPLIER_DETAIL_INSERT_SELF_INVITE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }

        public Result RFQUpdateClosingDate(long _RFQ_ID, DateTime _ClosingDate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@ClosingDate", _ClosingDate);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_MASTER_CLOSING_DATE_UPDATE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result RFQPublishGetData(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                rst = objDataBase.FillDataSet("PROC_RFQ_PUBLISH_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }

        public Result RFQEvalutionFillInviteSuppliersData(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                rst = objDataBase.FillDataSet("PROC_RFQ_EVALUTION_GET_INVITED_SUPPLIER_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.ToString();
                return rst;
            }
        }

        public Result GetSupplierAwardEmailAddress(long _RFQ_ID, int Supplier_id, int formid, int activityid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.Int).Value = Supplier_id;
                objCommand.Parameters.Add("@RFQ_ID", SqlDbType.BigInt).Value = _RFQ_ID;
                objCommand.Parameters.Add("@formid", SqlDbType.Int).Value = formid;
                objCommand.Parameters.Add("@activityid", SqlDbType.Int).Value = activityid;
                rst = objDataBase.FillDataSet("PROC_RFQ_AWARD_EMAIL_TO_SUPPLIER", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetReminderSupplierEmailAddress(long _RFQ_ID, int formid, int activityid, int supplierid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@RFQ_ID", SqlDbType.BigInt).Value = _RFQ_ID;
                objCommand.Parameters.Add("@formid", SqlDbType.Int).Value = formid;
                objCommand.Parameters.Add("@activityid", SqlDbType.Int).Value = activityid;
                objCommand.Parameters.Add("@supplierid", SqlDbType.Int).Value = supplierid;
                rst = objDataBase.FillDataSet("PROC_REMINDER_GET_SUPPLIER_EMAIL_ADDRESS", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetsubjectBodyforEmail( int formid, int activityid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
            
                objCommand.Parameters.Add("@formid", SqlDbType.Int).Value = formid;
                objCommand.Parameters.Add("@activityid", SqlDbType.Int).Value = activityid;
                rst = objDataBase.FillDataSet("PROC_COMPARATIVE_GET_APPROVAL_EMAIL_SUBJECT-BODY", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetPublishSupplierEmailAddress(long _RFQ_ID, int formid, int activityid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@RFQ_ID", SqlDbType.BigInt).Value = _RFQ_ID;
                objCommand.Parameters.Add("@formid", SqlDbType.Int).Value = formid;
                objCommand.Parameters.Add("@activityid", SqlDbType.Int).Value = activityid;
                rst = objDataBase.FillDataSet("PROC_PUBLISH_GET_SUPPLIER_EMAIL_ADDRESS", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetSupplierEmailAddress(string _RFQ_Code, string Supplier_id)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@SupplierIDs", SqlDbType.VarChar).Value = Supplier_id;
                objCommand.Parameters.Add("@RFQ_Code", SqlDbType.VarChar).Value = _RFQ_Code;
                rst = objDataBase.FillDataSet("PROC_GET_SUPPLIER_EMAIL_ADDRESS", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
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

        public Result GetComparitiveQuestionStatment(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                rst = objDataBase.FillDataSet("PROC_RFQ_COMPARATIVE_QUESTION_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result GetComparitiveStatment(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                rst = objDataBase.FillDataSet("PROC_RFQ_COMPARATIVE_STATEMENT_GET_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result GetStartUpData(string userid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@UserID", SqlDbType.VarChar).Value = userid;
                rst = objDataBase.FillDataSet("SP_RFQ_MASTER_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }
        public Result GetRFQCode(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);


                rst = objDataBase.FillDataSet("SP_GET_RFQ_CODE", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetEmailtable(string Send_to, string Prepared_By, int OrderFor, long _RFQID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Send_to", SqlDbType.VarChar).Value = Send_to;
                objCommand.Parameters.Add("@Prepared_By", SqlDbType.VarChar).Value = Prepared_By;
                objCommand.Parameters.Add("@OrderFor", SqlDbType.VarChar).Value = OrderFor;

                objCommand.Parameters.Add("@RFQ_ID", SqlDbType.Int).Value = _RFQID;
                rst = objDataBase.FillDataSet("SP_RFQ_GET_EMAIL", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }
        public Result getFirstApproval(int Branch_ID, int ApprovalSequence)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Branch_ID", SqlDbType.Int).Value = Branch_ID;
                objCommand.Parameters.Add("@Approval_Sequence", SqlDbType.Int).Value = ApprovalSequence;

                rst = objDataBase.FillDataSet("SP_RFQ_START_APPROVAL_WORK_FLOW_SETUP", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }


        public Result GetApprovalSequenceAftertheApproval(int Branch_ID, int ApprovalSequence)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Branch_ID", SqlDbType.Int).Value = Branch_ID;
                objCommand.Parameters.Add("@Approval_Sequence", SqlDbType.Int).Value = ApprovalSequence;

                rst = objDataBase.FillDataSet("SP_RFQ_START_APPROVAL_WORK_FLOW_SETUP", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }
        public Result GetExistsUserInRFQApprovalWorkflowSetup(int Branch_ID, int Employee_ID, long _RFQID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@p_Branch_ID", SqlDbType.Int).Value = Branch_ID;

                objCommand.Parameters.Add("@p_Employee_ID", SqlDbType.Int).Value = Employee_ID;

                objCommand.Parameters.Add("@RFQ_ID", SqlDbType.Int).Value = _RFQID;
                rst = objDataBase.FillDataSet("SP_RFQ_GET_CHECK_USER_IN_WORK_FLOW_SETUP", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }
        public Result GetRFQData(int _RFQID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQID);
                rst = objDataBase.FillDataSet("PROC_RFQ_MASTER_GET_DATA_BY_TRANSACTION", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }


        public Result GetActivityId(string userid, int _RFQID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQID", _RFQID);
                objCommand.Parameters.AddWithValue("@USERID", userid);
                rst = objDataBase.FillDataSet("RFQ_GET_ACTIVITYID", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result UpdateFreezeRFQ(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                rst = objDataBase.ExecuteScalar("PROC_RFQ_MASTER_FREEZE_UPDATE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        public Result UpdateIsLastApproval(long _RFQ_ID, bool Is_last_Approval)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Is_last_Approval", Is_last_Approval);
                objCommand.Parameters.AddWithValue("@RFQ_ID", _RFQ_ID);
                rst = objDataBase.ExecuteScalar("SP_RFQ_COMPARATIVE_UPDATE_IS_LAST_APPROVAL", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result UpdateAwardentry(long _RFQ_ID, bool UnActive , string itemid , int userid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Is_Active", UnActive);
                objCommand.Parameters.AddWithValue("@Rfq_id", _RFQ_ID);
                objCommand.Parameters.AddWithValue("@modifiedby", userid);
                objCommand.Parameters.AddWithValue("@ItemID", itemid);
                rst = objDataBase.ExecuteScalar("SP_RFQ_AWARD_UPDATE_IS_ACTIVE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result GetAwarded(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@RFQ_ID", SqlDbType.Int).Value = _RFQ_ID;
                rst = objDataBase.FillDataSet("SP_GET_RFQ_AWARD_DATA", objCommand);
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

        public Result GetLastApproval(long _RFQ_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@RFQ_ID", SqlDbType.Int).Value = _RFQ_ID;
                rst = objDataBase.FillDataSet("SP_GET_RFQ_LAST_APPROVAL", objCommand);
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

        public Result InsertRecordAwardMaster(long _RFQID, int Supplier_ID, int UserID,string itemid, bool Is_Active)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {



                objCommand.Parameters.AddWithValue("@Rfq_id", _RFQID);
                objCommand.Parameters.AddWithValue("@Awarded_to_Supplierid", Supplier_ID);
                objCommand.Parameters.AddWithValue("@Awarded_date", DateTime.Now);
                objCommand.Parameters.AddWithValue("@Awarded_by_employeeid", UserID);
                objCommand.Parameters.AddWithValue("@itemid", itemid);
                objCommand.Parameters.AddWithValue("@Is_Active", Is_Active);





                rst = objDataBase.ExecuteScalar("SP_RFQ_AWARD_MASTER_INSERT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result InsertRecordActivityMaster(string userID, long transactionID, int formID, int activityType, int sentTO, string sentComments, int RoutingReason = 0)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {


                objCommand.Parameters.AddWithValue("@User_ID", userID);
                objCommand.Parameters.AddWithValue("@Transaction_ID", transactionID);
                objCommand.Parameters.AddWithValue("@Form_ID", formID);
                objCommand.Parameters.AddWithValue("@Activity_Type_ID", activityType);
                objCommand.Parameters.AddWithValue("@Sent_To", sentTO);
                objCommand.Parameters.AddWithValue("@Sent_Comments", sentComments);
                objCommand.Parameters.AddWithValue("@Activity_Date", DateTime.Now);
                objCommand.Parameters.AddWithValue("@Send_Date", DateTime.Now);
                objCommand.Parameters.AddWithValue("@RoutingReason", RoutingReason);
                objCommand.Parameters.AddWithValue("@Sent_To_Type", "E");




                rst = objDataBase.ExecuteScalar("SP_PROCUREMENT_SYSTEM_ACTIVITIES_MASTER_INSERT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        #endregion
   


        
    }
}
