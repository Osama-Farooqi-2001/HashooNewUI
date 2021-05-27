using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modules.Common;
using RFQ.DAL.Transaction;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Collections;



namespace RFQ.BAL.Transaction
{
    public class RFQBO
    {
        private long _RFQ_ID;

        public long RFQ_ID
        {
            get { return _RFQ_ID; }
            set { _RFQ_ID = value; }
        }
        
        private string _RFQ_Tittle;
        public string RFQ_Title
        {
            get { return _RFQ_Tittle; }
            set { _RFQ_Tittle = value; }
        }

        private string _RFQ_Description;
        public string RFQ_Description
        {
            get { return _RFQ_Description; }
            set { _RFQ_Description = value; }
        }

        private long _Project_ID;
        public long Project_ID
        {
            get { return _Project_ID; }
            set { _Project_ID = value; }
        }

        private int _SupplierAccessType;
        public int SupplierAccessType
        {
            get { return _SupplierAccessType; }
            set { _SupplierAccessType = value; }
        }
        private int _ViewResponsOption;

        public int ViewResponsOption
        {
            get { return _ViewResponsOption; }
            set { _ViewResponsOption = value; }
        }
        private int _VisibleEvaluationComment;

        public int VisibleEvaluationComment
        {
            get { return _VisibleEvaluationComment; }
            set { _VisibleEvaluationComment = value; }
        }
        private bool _EnableOpeningCommittee;

        public bool EnableOpeningCommittee
        {
            get { return _EnableOpeningCommittee; }
            set { _EnableOpeningCommittee = value; }
        }
        private bool _AutoPublication;

        public bool AutoPublication
        {
            get { return _AutoPublication; }
            set { _AutoPublication = value; }
        }
        private DateTime? _AutoPublishDate;

        public DateTime? AutoPublishDate
        {
            get { return _AutoPublishDate; }
            set { _AutoPublishDate = value; }
        }
        private DateTime? _EndDateBuyerReply;

        private DateTime? _PublicationDate;

        public DateTime? PublicationDate
        {
            get { return _PublicationDate; }
            set { _PublicationDate = value; }
        }
        
        public DateTime? EndDateBuyerReply
        {
            get { return _EndDateBuyerReply; }
            set { _EndDateBuyerReply = value; }
        }
        private DateTime? _ClosingDate;

        public DateTime? ClosingDate
        {
            get { return _ClosingDate; }
            set { _ClosingDate = value; }
        }
        private bool _IsQualificationEnvelope;

        public bool IsQualificationEnvelope
        {
            get { return _IsQualificationEnvelope; }
            set { _IsQualificationEnvelope = value; }
        }
        private bool _IsTechnicalEnvelope;

        public bool IsTechnicalEnvelope
        {
            get { return _IsTechnicalEnvelope; }
            set { _IsTechnicalEnvelope = value; }
        }
        private bool _IsCommercialEnvelope;

        public bool IsCommercialEnvelope
        {
            get { return _IsCommercialEnvelope; }
            set { _IsCommercialEnvelope = value; }
        }
        private int _ResponseRanking;

        public int ResponseRanking
        {
            get { return _ResponseRanking; }
            set { _ResponseRanking = value; }
        }
        private DateTime? _DeliveryDate;

        public DateTime? DeliveryDate
        {
            get { return _DeliveryDate; }
            set { _DeliveryDate = value; }
        }
        private string _PaymentTerms;

        public string PaymentTerms
        {
            get { return _PaymentTerms; }
            set { _PaymentTerms = value; }
        }
        private long _Created_By_ID;

        public long Created_By_ID
        {
            get { return _Created_By_ID; }
            set { _Created_By_ID = value; }
        }
        private DateTime _Created_By_Date;

        public DateTime Created_By_Date
        {
            get { return _Created_By_Date; }
            set { _Created_By_Date = value; }
        }
        private long _Modified_By_ID;

        public long Modified_By_ID
        {
            get { return _Modified_By_ID; }
            set { _Modified_By_ID = value; }
        }
        private DateTime _Modified_By_Date;

        public DateTime Modified_By_Date
        {
            get { return _Modified_By_Date; }
            set { _Modified_By_Date = value; }
        }

        private long _EmployeeEmailID;
        
        public long EmployeeEmailID
        {
            get { return _EmployeeEmailID; }
            set { _EmployeeEmailID = value; }
        }
        private long _SupplierID;

        public long SupplierID
        {
            get { return _SupplierID; }
            set { _SupplierID = value; }
        }

        private string _Attachment;

        public string Attachment
        {
            get { return _Attachment; }
            set { _Attachment = value; }
        }

        private int _Envelop_ID;

        public int Envelop_ID
        {
            get { return _Envelop_ID; }
            set { _Envelop_ID = value; }
        }

        private int _Section_Type_ID;

        public int Section_Type_ID
        {
            get { return _Section_Type_ID; }
            set { _Section_Type_ID = value; }
        }

        private bool _IsPriceSection;

        public bool IsPriceSection
        {
            get { return _IsPriceSection; }
            set { _IsPriceSection = value; }
        }

        private string _Section_Title;

        public string Section_Title
        {
            get { return _Section_Title; }
            set { _Section_Title = value; }
        }

        private long _RFQSectionDetailID;

        public long RFQSectionDetailID
        {
            get { return _RFQSectionDetailID; }
            set { _RFQSectionDetailID = value; }
        }

        private string _Question;

        public string Question
        {
            get { return _Question; }
            set { _Question = value; }
        }

        private string _QuestionDescription;
        public string QuestionDescription
        {
            get { return _QuestionDescription; }
            set { _QuestionDescription = value; }
        }

        private long _RFQQuestionDetailID;

        private long _RFQQuestionItemDetailID;

        public long RFQQuestionItemDetailID
        {
            get { return _RFQQuestionItemDetailID; }
            set { _RFQQuestionItemDetailID = value; }
        }


        public long RFQQuestionDetailID
        {
            get { return _RFQQuestionDetailID; }
            set { _RFQQuestionDetailID = value; }
        }

        private long _SequenceNo;

        public long SequenceNo
        {
            get { return _SequenceNo; }
            set { _SequenceNo = value; }
        }

        private char _AttachmentVisable;

        public char AttachmentVisable
        {
            get { return _AttachmentVisable; }
            set { _AttachmentVisable = value; }
        }

        private string _Item_ID;

        public string Item_ID
        {
            get { return _Item_ID; }
            set { _Item_ID = value; }
        }

        private string _Item_Description;

        public string Item_Description
        {
            get { return _Item_Description; }
            set { _Item_Description = value; }
        }

        private int _Units_Of_Measurement;

        public int Units_Of_Measurement
        {
            get { return _Units_Of_Measurement; }
            set { _Units_Of_Measurement = value; }
        }

        private decimal _Quantity;

        public decimal Quantity
        {
            get { return _Quantity; }
            set { _Quantity = value; }
        }

        private long _DepartmentID;

        public long DepartmentID
        {
            get { return _DepartmentID; }
            set { _DepartmentID = value; }
        }

        private long _OpeningCommitteeEmployee_ID;

        public long OpeningCommitteeEmployee_ID
        {
            get { return _OpeningCommitteeEmployee_ID; }
            set { _OpeningCommitteeEmployee_ID = value; }
        }

        private DataTable _RFQ_Supplier_Question_Response_Detail;

        public DataTable RFQ_Supplier_Question_Response_Detail
        {
            get { return _RFQ_Supplier_Question_Response_Detail; }
            set { _RFQ_Supplier_Question_Response_Detail = value; }
        }

        private DataTable _RFQ_Supplier_Item_Response_Detail;

        public DataTable RFQ_Supplier_Item_Response_Detail
        {
            get { return _RFQ_Supplier_Item_Response_Detail; }
            set { _RFQ_Supplier_Item_Response_Detail = value; }
        }

        private long _EvaluationGroupEmployee_ID;

        public long EvaluationGroupEmployee_ID
        {
            get { return _EvaluationGroupEmployee_ID; }
            set { _EvaluationGroupEmployee_ID = value; }
        }
        private bool _Edit_Comment;

        public bool Edit_Comment
        {
            get { return _Edit_Comment; }
            set { _Edit_Comment = value; }
        }
        private bool _Edit_Score;

        public bool Edit_Score
        {
            get { return _Edit_Score; }
            set { _Edit_Score = value; }
        }
        private bool _Freeze_Evalution;

        public bool Freeze_Evalution
        {
            get { return _Freeze_Evalution; }
            set { _Freeze_Evalution = value; }
        }
        private bool _Status;
        public bool Status
        {
            get { return _Status; }
            set { _Status = value; }
        }

        private string _SupplierAttachmentComments;

        public string SupplierAttachmentComments
        {
            get { return _SupplierAttachmentComments; }
            set { _SupplierAttachmentComments = value; }
        }
        private string _SentTo;
        public string SentToID
        {
            get
            {
                return _SentTo;
            }
            set
            {
                _SentTo = value;
            }
        }
        private int _Approval1_By_ID;
        public int Approval1_By_ID { 
            get { return _Approval1_By_ID; } 
            set { _Approval1_By_ID = value; }
        }
        private DateTime _Approval1_Date;
        public DateTime Approval1_Date 
        { 
            get { return _Approval1_Date; } 
            set { _Approval1_Date = value; } 
        }
        private bool _Is_Approval1;
        public bool Is_Approval1 
        { 
            get { return _Is_Approval1; } 
            set { _Is_Approval1 = value; } 
        }
        private string _Is_Approval1Comment;
        public string Is_Approval1Comment 
        { 
            get { return _Is_Approval1Comment; } 
            set { _Is_Approval1Comment = value; } 
        }


        private int _Approval2_By_ID;
        public int Approval2_By_ID
        {
            get { return _Approval2_By_ID; }
            set { _Approval2_By_ID = value; }
        }
        private DateTime _Approval2_Date;
        public DateTime Approval2_Date
        {
            get { return _Approval2_Date; }
            set { _Approval2_Date = value; }
        }
        private bool _Is_Approval2;
        public bool Is_Approval2
        {
            get { return _Is_Approval2; }
            set { _Is_Approval2 = value; }
        }
        private string _Is_Approval2Comment;
        public string Is_Approval2Comment
        {
            get { return _Is_Approval2Comment; }
            set { _Is_Approval2Comment = value; }
        }


        private int _Approval3_By_ID;
        public int Approval3_By_ID
        {
            get { return _Approval3_By_ID; }
            set { _Approval3_By_ID = value; }
        }
        private DateTime _Approval3_Date;
        public DateTime Approval3_Date
        {
            get { return _Approval3_Date; }
            set { _Approval3_Date = value; }
        }
        private bool _Is_Approval3;
        public bool Is_Approval3
        {
            get { return _Is_Approval3; }
            set { _Is_Approval3 = value; }
        }
        private string _Is_Approval3Comment;
        public string Is_Approval3Comment
        {
            get { return _Is_Approval3Comment; }
            set { _Is_Approval3Comment = value; }
        }


        private int _Approval4_By_ID;
        public int Approval4_By_ID
        {
            get { return _Approval4_By_ID; }
            set { _Approval4_By_ID = value; }
        }
        private DateTime _Approval4_Date;
        public DateTime Approval4_Date
        {
            get { return _Approval4_Date; }
            set { _Approval4_Date = value; }
        }
        private bool _Is_Approval4;
        public bool Is_Approval4
        {
            get { return _Is_Approval4; }
            set { _Is_Approval4 = value; }
        }
        private string _Is_Approval4Comment;
        public string Is_Approval4Comment
        {
            get { return _Is_Approval4Comment; }
            set { _Is_Approval4Comment = value; }
        }


        private int _Approval5_By_ID;
        public int Approval5_By_ID
        {
            get { return _Approval5_By_ID; }
            set { _Approval5_By_ID = value; }
        }
        private DateTime _Approval5_Date;
        public DateTime Approval5_Date
        {
            get { return _Approval5_Date; }
            set { _Approval5_Date = value; }
        }
        private bool _Is_Approval5;
        public bool Is_Approval5
        {
            get { return _Is_Approval5; }
            set { _Is_Approval5 = value; }
        }
        private string _Is_Approval5Comment;
        public string Is_Approval5Comment
        {
            get { return _Is_Approval5Comment; }
            set { _Is_Approval5Comment = value; }
        }

        private int _ApprovalSequence;
        public int ApprovalSequence
        {
            get { return _ApprovalSequence; }
            set { _ApprovalSequence = value; }
        }
        RFQDO SRPDO = new RFQDO(Connections.SECURITY);
        SystemActivityBusinessObject saBO = new SystemActivityBusinessObject();

          public Result InsertEmailLogs(int FormID, string transactionID, long Sent_By_ID, string Email, string Sent_By_Type, string Sent_To_Type) 
    {
        Result rst;
        // Warning!!! Optional parameters not supported
        rst = saBO.InsertEmailLogs(FormID, transactionID, Sent_By_ID, Email, Sent_By_Type, Sent_To_Type);
        return rst;
    }
        public Result getStartUpdataRFQBasic()
        {
            return SRPDO.getStartUpdataRFQBasic();
        }
        public Result GetSearchRFQClone(string transactionID)
        {
            return SRPDO.GetSearchRFQClone(transactionID);
        }
        
        public Result InsertRecord()
        {
            return  SRPDO.InsertRecord(RFQ_Title, Project_ID, Created_By_ID, Created_By_Date);
        }

        public Result GetRFQItemReportStartupData()
        {
            return SRPDO.GetRFQItemReportStartupData();
        }

        public Result GetRFQStartupData()
        {
            return SRPDO.GetRFQStartupData();
        }

        public Result RFQGetMasterData(long _RFQ_ID)
        {
            return SRPDO.RFQGetMasterData(_RFQ_ID);
        }

        public Result UpdateIsLastApproval(bool LastApproval)
        {
            return SRPDO.UpdateIsLastApproval(RFQ_ID, LastApproval);
        }
        public Result UpdateAwardentry(long RFQ_ID ,bool UnActive, string itemid , int userid)
        {
            return SRPDO.UpdateAwardentry(RFQ_ID, UnActive, itemid, userid);
        }

       
        public Result UpdateApprovalRecord(string userID, int FormID, string sentTo, string sentComments, int RoutingReason, int Branch_ID,int Approval_Sequence, bool Is_lastApproval, int Activity_Type_ID)
        {
            bool LastApproval = false;
             Result rst = GetApprovalSequenceAftertheApproval(Branch_ID, (Approval_Sequence + 1));
            Result rst1 = GetApprovalSequenceAftertheApproval(Branch_ID, Approval_Sequence);
            if ((rst1.ResultSet.Tables[1].Rows.Count > 0))
            {
                LastApproval = Convert.ToBoolean(rst1.ResultSet.Tables[1].Rows[0][1]);
            }
            if ((LastApproval == false))
            {
                int Employee_ID = Convert.ToInt32(rst.ResultSet.Tables[1].Rows[0][2]);
                SentToID = Employee_ID.ToString();
               // rst = ForwardByUserSelection(userID, this.RFQ_ID, FormID, sentTo, sentComments, Employee_ID, Activity_Type_ID, RoutingReason);
            }
           

            return SRPDO.UpdateApprovalRecord(
                   RFQ_ID,
                   Is_Approval1Comment,
                    Is_Approval1,
                    Approval1_Date,
                    Approval1_By_ID,

                 Is_Approval2Comment,
                Is_Approval2,
                Approval2_Date,
                Approval2_By_ID,

                Is_Approval3Comment,
                Is_Approval3,
                Approval3_Date,
                Approval3_By_ID,

                     Is_Approval4Comment,
                Is_Approval4,
                Approval4_Date,
                Approval4_By_ID,

                   Is_Approval5Comment,
                Is_Approval5,
                Approval5_Date,
                Approval5_By_ID
               
                  );
           
            

        }

        
        public Result UpdateRecord()
        {
          
            return SRPDO.UpdateRecord(
                RFQ_ID, 
                RFQ_Title, 
                RFQ_Description, 
                SupplierAccessType, 
                ViewResponsOption, 
                VisibleEvaluationComment, 
                EnableOpeningCommittee, 
                AutoPublication, 
                AutoPublishDate,
                //PublicationDate,
                ClosingDate,
                EndDateBuyerReply,
                IsQualificationEnvelope,
                IsTechnicalEnvelope,
                IsCommercialEnvelope,
                ResponseRanking,
                Modified_By_ID,
                Modified_By_Date,
                DeliveryDate,
                PaymentTerms);
        }
        public Result EmailInsertRecord()
        {
            return SRPDO.EmailInsertRecord(RFQ_ID, EmployeeEmailID);
        }
        public Result GetLastApproval(long _RFQ_ID)
        {
            return SRPDO.GetLastApproval(_RFQ_ID);
        }


        public Result GetAwarded(long _RFQ_ID)
        {
            return SRPDO.GetAwarded(_RFQ_ID);
        }

        public Result RFQTechnicalCommercialDetailGetData(long _RFQ_ID)
        {
            return SRPDO.RFQTechnicalCommercialDetailGetData(_RFQ_ID);
        }
        public Result RFQEmailDetailGetData(long _RFQ_ID)
        {
            return SRPDO.RFQEmailDetailGetData(_RFQ_ID);
        }
        public Result EmailDeleteRecord(long _RFQ_Recipient_ID)
        {
            return SRPDO.EmailDeleteRecord(_RFQ_Recipient_ID);
        }
        public Result SupplierInsertRecord()
        {
            return SRPDO.SupplierInsertRecord(RFQ_ID, SupplierID, Modified_By_ID, Modified_By_Date, _Created_By_ID, _Created_By_Date);
        }
        public Result RFQSupplierDetailGetData(long _RFQ_ID)
        {
            return SRPDO.RFQSupplierDetailGetData(_RFQ_ID);
        }
        public Result SupplierCheck(long _RFQ_ID, int Supplier_id)
        {
            return SRPDO.SupplierCheck(_RFQ_ID, Supplier_id);
        }
        public Result EmployeeCheck(long _RFQ_ID, int Employee_id)
        {
            return SRPDO.EmployeeCheck(_RFQ_ID, Employee_id);
        }
        public Result SupplierDeleteRecord(long RFQ_Supplier_Detail_ID)
        {
            return SRPDO.SupplierDeleteRecord(RFQ_Supplier_Detail_ID);
        }
        public Result AttachmentInsertRecord()
        {
            return SRPDO.AttachmentInsertRecord(RFQ_ID, Attachment,AttachmentVisable);
        }
        public Result RFQAttachmentDetailGetData(long _RFQ_ID)
        {
            return SRPDO.RFQAttachmentDetailGetData(_RFQ_ID);
        }
        public Result AttachmentDeleteRecord(long RFQ_Attach_Detail_ID)
        {
            return SRPDO.AttachmentDeleteRecord(RFQ_Attach_Detail_ID);
        }

        public Result SectionDetailInsert()
        {
            return SRPDO.SectionDetailInsert(RFQ_ID, Envelop_ID, Section_Type_ID,Section_Title,IsPriceSection,Created_By_ID,Created_By_Date);
        }
        public Result SectionDetailUpdate()
        {
            return SRPDO.SectionDetailUpdate(RFQSectionDetailID,Section_Title, Modified_By_ID, Modified_By_Date);
        }
        public Result RFQSectionDetailGetData(long _RFQ_ID, int _EnvelopID)
        {
            return SRPDO.RFQSectionDetailGetData(_RFQ_ID, _EnvelopID);
        }
        public Result RFQQuestionDetailGetData(long _RFQ_ID, int _Envelop_ID, long _RFQ_Section_Detail_ID)
        {
            return SRPDO.RFQQuestionDetailGetData(_RFQ_ID, _Envelop_ID, _RFQ_Section_Detail_ID);
        }
        public Result RFQQuestionItemDetailGetData(long _RFQ_ID, int _Envelop_ID, long _RFQ_Section_Detail_ID)
        {
            return SRPDO.RFQQuestionItemDetailGetData(_RFQ_ID, _Envelop_ID, _RFQ_Section_Detail_ID);
        }
        public Result RFQQuestionDetailInsert()
        {
            return SRPDO.RFQQuestionDetailInsert(RFQ_ID, Envelop_ID, RFQSectionDetailID, Question, QuestionDescription, Created_By_ID, Created_By_Date);
        }
        public Result RFQQuestionItemDetailInsert()
        {
            return SRPDO.RFQQuestionItemDetailInsert(RFQ_ID, Envelop_ID, RFQSectionDetailID, Item_ID, Item_Description, Units_Of_Measurement, Quantity, Created_By_ID, Created_By_Date);
        }
        public Result RFQQuestionItemDetailInsertUpdateSupplierReplied(long _RFQ_ID, int Detail_ID,int Status)
        {
            return SRPDO.RFQQuestionItemDetailInsertUpdateSupplierReplied(RFQ_ID, Detail_ID, Status);
        }
        public Result QuestionDetailDeleteRecord(long RFQ_Question_Detail_ID)
        {
            return SRPDO.QuestionDetailDeleteRecord(RFQ_Question_Detail_ID);
        }

        public Result RFQCloneInsert(long _OLDRFQ_ID, long _NEWRFQ_ID)
        {
            return SRPDO.RFQCloneInsert(_OLDRFQ_ID, _NEWRFQ_ID);
        }
        public Result updateSequencenumber(long _RFQ_ID, long Envelopid,long sectionid)
        {
            return SRPDO.updateSequencenumber(_RFQ_ID, Envelopid, sectionid);
        }
        public Result updateSectionSequencenumber(long _RFQ_ID,long Envelop)
        {
            return SRPDO.updateSectionSequencenumber(_RFQ_ID, Envelop);
        }

        public Result UpdateSequenceNumberItem(long _RFQ_ID)
        {
            return SRPDO.UpdateSequenceNumberItem(_RFQ_ID);
        }
        public Result QuestionItemDetailDeleteRecord(long RFQ_ITEM_DETAIL_ID)
        {
            return SRPDO.QuestionItemDetailDeleteRecord(RFQ_ITEM_DETAIL_ID);
        }

        public Result RFQSupplierResponseQuestionItemDetailInsert()
        {
            return SRPDO.RFQSupplierResponseQuestionItemDetailInsert(RFQ_Supplier_Item_Response_Detail, Created_By_ID, Created_By_Date);
        }
        public Result RFQSupplierResponseQuestionItemDetailUpdate(long RFQ_ITEM_DETAIL_ID, int Supplier_ID, string Unit_Price, string Comments, int Status, string Alternate_price, string Additional_Cost)
        {
            return SRPDO.RFQSupplierResponseQuestionItemDetailUpdate(RFQ_ITEM_DETAIL_ID, Supplier_ID, Unit_Price, Comments, Status, Alternate_price,Additional_Cost);
        }
        public Result RFQQuestionDetailUpdate()
        {
            return SRPDO.RFQQuestionDetailUpdate(RFQQuestionDetailID, RFQ_ID, Envelop_ID, RFQSectionDetailID, Question, QuestionDescription, Modified_By_ID, Modified_By_Date,SequenceNo);
        }
        public Result RFQQuestionItemDetailUpdate()
        {
            return SRPDO.RFQQuestionItemDetailUpdate(RFQQuestionItemDetailID, RFQ_ID, Envelop_ID, RFQSectionDetailID, Item_ID, Item_Description, Units_Of_Measurement, Quantity, Modified_By_ID, Modified_By_Date, SequenceNo);
        }
        public Result SectionDetailDeleteRecord(long RFQSectionDetailID )
        {
            return SRPDO.SectionDetailDeleteRecord(RFQSectionDetailID);
        }
        public Result GetRFQComparisonReportsData( string rfqcode, string rfqtitle, string frmdate, string todate)
        {
            return SRPDO.GetRFQComparisonReportsData( rfqcode, rfqtitle, frmdate, todate);
        }
        public Result GetRFQReportsData(int _strRecord, int _maxRecord, int Status, long loginUserID, string rfqcode, string rfqtitle, string frmdate, string todate, int RfqStatus, string closingfrmdate, string closingtodate, string Publicationfrmdate, string Publicationtodate, string project, int userid, int branchid, long supplierid)
        {
            return SRPDO.GetRFQReportsData(_strRecord, _maxRecord, Status, loginUserID, rfqcode, rfqtitle, frmdate, todate, RfqStatus, closingfrmdate, closingtodate, Publicationfrmdate, Publicationtodate, project, userid, branchid, supplierid);
        }
        public Result GetRFQReportsDataExcel(int Status, long loginUserID, string rfqcode, string rfqtitle, string frmdate, string todate, int RfqStatus, string closingfrmdate, string closingtodate, string Publicationfrmdate, string Publicationtodate, string project, int userid, int branchid, long supplierid)
        {
            return SRPDO.GetRFQReportsDataExcel(Status, loginUserID, rfqcode, rfqtitle, frmdate, todate, RfqStatus, closingfrmdate, closingtodate, Publicationfrmdate, Publicationtodate, project, userid, branchid, supplierid);
        }
        public Result GetAllMyRFQListRecords(int _strRecord, int _maxRecord, int Status, long loginUserID, string rfqcode, string rfqtitle, string frmdate, string todate, int RfqStatus, string closingfrmdate, string closingtodate, string Publicationfrmdate, string Publicationtodate, string project)
        {
            return SRPDO.GetAllMyRFQListRecords(_strRecord, _maxRecord, Status, loginUserID, rfqcode, rfqtitle, frmdate, todate, RfqStatus,closingfrmdate,closingtodate,Publicationfrmdate,Publicationtodate,project);
        }
        public Result GetAllMyRFQListExcelRecords(int Status, long loginUserID, string rfqcode, string rfqtitle, string frmdate, string todate, int RfqStatus, string closingfrmdate, string closingtodate, string Publicationfrmdate, string Publicationtodate, string project)
        {
            return SRPDO.GetAllMyRFQListExcelRecords(Status, loginUserID, rfqcode, rfqtitle, frmdate, todate, RfqStatus, closingfrmdate, closingtodate, Publicationfrmdate, Publicationtodate, project);
        }
        public Result GetAllMyRFQListSupplierRecords(int _strRecord, int _maxRecord, int Status, long? supplierID, string rfqcode, string rfqtitle, string closingfrmdate, string closingtodate)
        {
            return SRPDO.GetAllMyRFQListSupplierRecords(_strRecord, _maxRecord, Status, supplierID, rfqcode, rfqtitle, closingfrmdate, closingtodate);
        }
        public Result GetAllMyRFQListSupplierExcelRecords(int Status, long? supplierID, string rfqcode, string rfqtitle, string closingfrmdate, string closingtodate)
        {
            return SRPDO.GetAllMyRFQListSupplierExcelRecords(Status, supplierID, rfqcode, rfqtitle, closingfrmdate, closingtodate);
        }
        
        public Result RFQSupplierResponseQuestionDetailGetData(long _RFQ_ID, int _Envelop_ID, long _RFQ_Section_Detail_ID, long SupplierID)
        {
            return SRPDO.RFQSupplierResponseQuestionDetailGetData(_RFQ_ID, _Envelop_ID, _RFQ_Section_Detail_ID, SupplierID);
        }
        public Result RFQSupplierResponseQuestionItemDetailGetData(long _RFQ_ID, int _Envelop_ID, long _RFQ_Section_Detail_ID,long SupplierID)
        {
            return SRPDO.RFQSupplierResponseQuestionItemDetailGetData(_RFQ_ID, _Envelop_ID, _RFQ_Section_Detail_ID, SupplierID);
        }

        public Result RFQSupplierResponseQuestionDetailInsert()
        {
            return SRPDO.RFQSupplierResponseQuestionDetailInsert(RFQ_Supplier_Question_Response_Detail, Created_By_ID, Created_By_Date);
        }

        public Result Get_RFQ_PENDING_List(int _strRecord, int _maxRecord, string _Status, string _UserID)
        {
            return SRPDO.Get_RFQ_PENDING_List( _strRecord,  _maxRecord,_Status, _UserID);
        }
        public Result Get_RFQ_PENDING_List_Excel( string _Status, string _UserID)
        {
            return SRPDO.Get_RFQ_PENDING_Excel( _Status, _UserID);
        }
        public Result GetDataRFQItemReport(int _strRecord, int _maxRecord, string item, string question, string _RFQ_ID)
        {
            return SRPDO.GetDataRFQItemReport(_strRecord, _maxRecord, item, question, _RFQ_ID);
        }
        public Result GetDataActivitylogReport(string _RFQ_ID)
        {
            return SRPDO.GetDataActivitylogReport(_RFQ_ID);
        }
        public Result GetRFQListStartupData(bool visableBuyer, bool visableSupplier)
        {
            return SRPDO.GetRFQListStartupData(visableBuyer, visableSupplier);
        }
        public Result GetRFQIDList()
        {
            return SRPDO.GetRFQIDList();
        }

        public Result OpeningCommitteeInsertRecord()
        {
            return SRPDO.OpeningCommitteeInsertRecord(RFQ_ID, OpeningCommitteeEmployee_ID, DepartmentID, Envelop_ID, Created_By_ID, Created_By_Date);
        }
        public Result RFQOpeningCommitteeDetailGetData(long _RFQ_ID, int EnvelopID)
        {
            return SRPDO.RFQOpeningCommitteeDetailGetData(_RFQ_ID, EnvelopID);
        }
        public Result OpeningCommitteeDeleteRecord(long _RFQ_Opening_Commitee_Detail_ID)
        {
            return SRPDO.OpeningCommitteeDeleteRecord(_RFQ_Opening_Commitee_Detail_ID);
        }
        public Result RFQEvaluationGroupDetailGetData(long _RFQ_ID, int EnvelopID)
        {
            return SRPDO.RFQEvaluationGroupDetailGetData(_RFQ_ID, EnvelopID);
        }
        public Result EvaluationGroupInsertRecord()
        {
            return SRPDO.EvaluationGroupInsertRecord(RFQ_ID, _EvaluationGroupEmployee_ID, DepartmentID, Envelop_ID,Edit_Comment,Edit_Score,Freeze_Evalution,Status, Created_By_ID, Created_By_Date);
        }
        public Result EvaluationGroupDeleteRecord(long _RFQ_Evaluation_Detail_ID)
        {
            return SRPDO.EvaluationGroupDeleteRecord(_RFQ_Evaluation_Detail_ID);
        }

        public Result IsSupplierValidateByRFQ(long RFQ_ID, long SupplierID)
        {
            return SRPDO.IsSupplierValidateByRFQ(RFQ_ID, SupplierID);
        }
        public Result SuplierAccepted_RejectedBidUpdate(long _SupplierID)
        {
            return SRPDO.SuplierAccepted_RejectedBidUpdate(RFQ_ID, _SupplierID);
        }

        public Result CheckSupplierBidForActivityy(long _SupplierID)
        {
            return SRPDO.CheckSupplierBidForActivityy(RFQ_ID, _SupplierID);
        }

        public Result RFQSupplierResponseAttachmentInsertRecord()
        {
            return SRPDO.RFQSupplierResponseAttachmentInsertRecord(RFQ_ID, Envelop_ID, SupplierID, Attachment, SupplierAttachmentComments, Created_By_ID, Created_By_Date);
        }
        public Result RFQSupplierResponseAttachmentDetailGetData(long _RFQ_ID, long _SupplierID, int _Envelop_ID)
        {
            return SRPDO.RFQSupplierResponseAttachmentDetailGetData(_RFQ_ID, _SupplierID, _Envelop_ID);
        }
        public Result RFQSupplierResponseAttachmentDeleteRecord(long _RFQ_Supplier_Item_Response_Detail_ID)
        {
            return SRPDO.RFQSupplierResponseAttachmentDeleteRecord(_RFQ_Supplier_Item_Response_Detail_ID);
        }
        public Result RFQPublishEnvelopDataCheck(long _RFQ_ID)
        {
            return SRPDO.RFQPublishEnvelopDataCheck(_RFQ_ID);
        }
        public Result RFQStatusDetailInsertRecord(long _RFQ_ID, int _RFQ_Status_ID)
        {
            return SRPDO.RFQStatusDetailInsertRecord(_RFQ_ID, _RFQ_Status_ID);
        }
        public Result RFQStartEvaluationUpdateInviteTable(long _RFQ_ID, int ModifiedByID,int Evaluation)
        {
            return SRPDO.RFQStartEvaluationUpdateInviteTable(_RFQ_ID, ModifiedByID, Evaluation);
        }
      
        public Result RFQStatusDetailInsertRecordPublish(long _RFQ_ID, int _RFQ_Status_ID)
        {
            return SRPDO.RFQStatusDetailInsertRecordPublish(_RFQ_ID, _RFQ_Status_ID);
        }
        public Result RFQInviteSupplierDelete(long _RFQ_ID)
        {
            return SRPDO.RFQInviteSupplierDelete(_RFQ_ID);
        }
        
        public Result SuplierAcceptedResponseUpdate(long _SupplierID,bool _IsSupplierAccepted)
        {
            return SRPDO.SuplierAcceptedResponseUpdate(RFQ_ID, _SupplierID,_IsSupplierAccepted);
        }
        public Result RFQUpdateEnvelopResponse(long _SupplierID, int EnvelopID)
        {
            return SRPDO.RFQUpdateEnvelopResponse(RFQ_ID, _SupplierID, EnvelopID);
        }
        public Result ValidateSupplierResponse(long _SupplierID)
        {
            return SRPDO.ValidateSupplierResponse(RFQ_ID, _SupplierID);
        }
        public Result GetRFQOpenToAllSupplierData(int _strRecord, int _maxRecord, long Supplier_ID)
        {
            return SRPDO.GetRFQOpenToAllSupplierData(_strRecord, _maxRecord, Supplier_ID); 
        }
        public Result RFQInsertSelfInvite()
        {
            return SRPDO.RFQInsertSelfInvite(RFQ_ID, SupplierID);
        }

        public Result RFQUpdateClosingDate()
        {
            return SRPDO.RFQUpdateClosingDate(RFQ_ID, (DateTime)ClosingDate);
        }

        public Result RFQPublishGetData(long _RFQ_ID)
        {
            return SRPDO.RFQPublishGetData(_RFQ_ID);
        }

        public Result RFQEvalutionFillInviteSuppliersData(long _RFQ_ID)
        {
            return SRPDO.RFQEvalutionFillInviteSuppliersData(_RFQ_ID);
        }

        public Result GetSupplierAwardEmailAddress(long _RFQ_ID, int Supplier_id, int formid, int activityid)
        {
            return SRPDO.GetSupplierAwardEmailAddress(_RFQ_ID, Supplier_id, formid, activityid);
        }
        public Result GetSupplierEmailAddress(string _RFQ_Code,string Supplier_id)
        {
            return SRPDO.GetSupplierEmailAddress(_RFQ_Code, Supplier_id);
        }

        public Result GetReminderSupplierEmailAddress(long _RFQ_ID, int formid, int activityid,int supplierid)
        {
            return SRPDO.GetReminderSupplierEmailAddress(_RFQ_ID, formid, activityid, supplierid);
        }

        public Result GetsubjectBodyforEmail(int formid, int activityid)
        {
            return SRPDO.GetsubjectBodyforEmail( formid, activityid);
        }
        public Result GetPublishSupplierEmailAddress(long _RFQ_ID , int formid ,int activityid)
        {
            return SRPDO.GetPublishSupplierEmailAddress(_RFQ_ID, formid, activityid);
        }
        public Result GetSupervisor(string Emp_ID)
        {
            return SRPDO.GetSupervisor(Emp_ID);
        }
        public Result GetComparitiveStatment(long _RFQ_ID)
        {
            return SRPDO.GetComparitiveStatment(_RFQ_ID);
        }
        public Result GetComparitiveQuestionStatment(long _RFQ_ID)
        {
            return SRPDO.GetComparitiveQuestionStatment(_RFQ_ID);
        }
        public Result UpdateFreezeRFQ(long _RFQ_ID)
        {
            return SRPDO.UpdateFreezeRFQ(_RFQ_ID);
        }

        public Result ForwardByUserSelection(string UserID, long _RFQID, int FormID, string sentTo, string sentComments, int Employee_ID, int Activity_Type_ID, int RoutingReason)
    {
        return SRPDO.InsertRecordActivityMaster(UserID, _RFQID, FormID, Activity_Type_ID, Employee_ID, sentComments, RoutingReason);
        // Warning!!! Optional parameters not supported
    }
        public Result InsertRecordAwardMaster( long _RFQID,int Supplier_ID, int UserID,string itemid , bool Is_Active)
        {
            return SRPDO.InsertRecordAwardMaster(_RFQID, Supplier_ID, UserID,itemid, Is_Active);
            // Warning!!! Optional parameters not supported
        }
        public Result GetRFQData(int _RFQID)
        {
            return SRPDO.GetRFQData(_RFQID);
        
        }
        public Result GetActivityId(string userid, int _RFQID)
        {
            return SRPDO.GetActivityId(userid, _RFQID);

        }
        public Result GetStartUpData(string userid)
        {
            return SRPDO.GetStartUpData(userid);
        }
        public Result GetEmailtable(string Send_to, string Prepared_By, int OrderFor, long _RFQID)
        {
            return SRPDO.GetEmailtable(Send_to, Prepared_By, OrderFor, _RFQID);
        }
        public Result GetRFQCode(long _RFQ_ID)
        {
            return SRPDO.GetRFQCode(_RFQ_ID);
        }
        public Result getFirstApproval(int Branch_ID,int ApprovalSequence)
        {
            return SRPDO.getFirstApproval(Branch_ID, ApprovalSequence);
        }

        public Result GetApprovalSequenceAftertheApproval(int Branch_ID,int ApprovalSequence)
        {
            return SRPDO.GetApprovalSequenceAftertheApproval(Branch_ID, ApprovalSequence);
        }
        public Result GetExistsUserInRFQApprovalWorkflowSetup(int Branch_ID, int Employee_ID,  int _RFQID)
        {
            return SRPDO.GetExistsUserInRFQApprovalWorkflowSetup(Branch_ID, Employee_ID, _RFQID);
        }
        public Result InsertRecordActivityMaster(string userID,int RFQID, int FormID,int Activity_Type_ID, int sentTo, string sentComments, int RoutingReason)
        {
            return SRPDO.InsertRecordActivityMaster(userID, RFQID, FormID, Activity_Type_ID, sentTo, sentComments, RoutingReason);
        }
    }
}
