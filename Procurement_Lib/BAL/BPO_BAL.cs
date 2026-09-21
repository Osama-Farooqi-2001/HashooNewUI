using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using Procurement_Lib.DAL;
using System.IO;
using System.Globalization;
using System.Web;

namespace Procurement_Lib.BAL
{
    public class BPO_BAL
    {
        #region Declaration
        BPO_DAL ACDO = new BPO_DAL(Connections.Procurement);
        private SqlDataAccessLayer objDataBase;
#endregion

        #region BPO Master

        private int _BPO_ID;
        public int BPO_ID
        {
            get { return _BPO_ID; }
            set { _BPO_ID = value; }
        }

        private Int64 _Branch_ID;
        public Int64 Branch_ID
        {
            get { return _Branch_ID; }
            set { _Branch_ID = value; }
        }

        private bool _BPO_One_Time;
        public bool BPO_One_Time
        {
            get { return _BPO_One_Time; }
            set { _BPO_One_Time = value; }
        }

        private string _Parent_BPO_Ref;
        public string Parent_BPO_Ref
        {
            get { return _Parent_BPO_Ref; }
            set { _Parent_BPO_Ref = value; }
        }

        private string _Reason_BPO_One_Time;
        public string Reason_BPO_One_Time
        {
            get { return _Reason_BPO_One_Time; }
            set { _Reason_BPO_One_Time = value; }
        }

        private string _Transaction_ID;
        public string Transaction_ID
        {
            get { return _Transaction_ID; }
            set { _Transaction_ID = value; }
        }

        private int _OverGroup_Category_ID;
        public int OverGroup_Category_ID
        {
            get { return _OverGroup_Category_ID; }
            set { _OverGroup_Category_ID = value; }
        }

        private Int64 _CreditTermID;
        public Int64 CreditTermID
        {
            get { return _CreditTermID; }
            set { _CreditTermID = value; }
        }

        private int _Delivery_Terms_ID;
        public int Delivery_Terms_ID
        {
            get { return _Delivery_Terms_ID; }
            set { _Delivery_Terms_ID = value; }
        }

        private int _Competitive_Bidding_ID;
        public int Competitive_Bidding_ID
        {
            get { return _Competitive_Bidding_ID; }
            set { _Competitive_Bidding_ID = value; }
        }

        private Int64 _Supplier_ID;
        public Int64 Supplier_ID
        {
            get { return _Supplier_ID; }
            set { _Supplier_ID = value; }
        }

        private Int64 _RFQType_ID;
        public Int64 RFQType_ID
        {
            get { return _RFQType_ID; }
            set { _RFQType_ID = value; }
        }

        private int _Expiry_Alert;
        public int Expiry_Alert
        {
            get { return _Expiry_Alert; }
            set { _Expiry_Alert = value; }
        }

        private string _Subject;
        public string Subject
        {
            get { return _Subject; }
            set { _Subject = value; }
        }

        private DateTime? _Effective_Date;
        public DateTime? Effective_Date
        {
            get { return _Effective_Date; }
            set { _Effective_Date = value; }
        }

        //reshma
        private Int32? _Cost_Avoidance;
        public Int32? Cost_Avoidance
        {
            get { return _Cost_Avoidance; }
            set { _Cost_Avoidance = value; }
        }
        private Int32? _Cost_Reduction;
        public Int32? Cost_Reduction
        {
            get { return _Cost_Reduction; }
            set { _Cost_Reduction = value; }
        }
        //reshma

        private DateTime? _Validity_Date;
        public DateTime? Validity_Date
        {
            get { return _Validity_Date; }
            set { _Validity_Date = value; }
        }

        private string _Payment_Terms_Description;
        public string Payment_Terms_Description
        {
            get { return _Payment_Terms_Description; }
            set { _Payment_Terms_Description = value; }
        }

        private string _Delivery_Terms_Description;
        public string Delivery_Terms_Description
        {
            get { return _Delivery_Terms_Description; }
            set { _Delivery_Terms_Description = value; }
        }

        private string _RFQ_No;
        public string RFQ_No
        {
            get { return _RFQ_No; }
            set { _RFQ_No = value; }
        }

        private string _Approved1_By;
        public string Approved1_By
        {
            get { return _Approved1_By; }
            set { _Approved1_By = value; }
        }

        private DateTime? _Approved1_By_Date;
        public DateTime? Approved1_By_Date
        {
            get { return _Approved1_By_Date; }
            set { _Approved1_By_Date = value; }
        }

        private DateTime? _RFQ_Date;
        public DateTime? RFQ_Date
        {
            get { return _RFQ_Date; }
            set { _RFQ_Date = value; }
        }

        private bool _Is_Approved1;
        public bool Is_Approved1
        {
            get { return _Is_Approved1; }
            set { _Is_Approved1 = value; }
        }

        private string _Approved2_By;
        public string Approved2_By
        {
            get { return _Approved2_By; }
            set { _Approved2_By = value; }
        }

        private DateTime? _Approved2_By_Date;
        public DateTime? Approved2_By_Date
        {
            get { return _Approved2_By_Date; }
            set { _Approved2_By_Date = value; }
        }

        private bool _Is_Approved2;
        public bool Is_Approved2
        {
            get { return _Is_Approved2; }
            set { _Is_Approved2 = value; }
        }

        private string _Approved3_By;
        public string Approved3_By
        {
            get { return _Approved3_By; }
            set { _Approved3_By = value; }
        }

        private DateTime? _Approved3_By_Date;
        public DateTime? Approved3_By_Date
        {
            get { return _Approved3_By_Date; }
            set { _Approved3_By_Date = value; }
        }

        private bool _Is_Approved3;
        public bool Is_Approved3
        {
            get { return _Is_Approved3; }
            set { _Is_Approved3 = value; }
        }

        private string _Approved4_By;
        public string Approved4_By
        {
            get { return _Approved4_By; }
            set { _Approved4_By = value; }
        }

        private DateTime? _Approved4_By_Date;
        public DateTime? Approved4_By_Date
        {
            get { return _Approved4_By_Date; }
            set { _Approved4_By_Date = value; }
        }

        private bool _Is_Approved4;
        public bool Is_Approved4
        {
            get { return _Is_Approved4; }
            set { _Is_Approved4 = value; }
        }

        private bool _Supplier_Acceptance;
        public bool Supplier_Acceptance
        {
            get { return _Supplier_Acceptance; }
            set { _Supplier_Acceptance = value; }
        }

        private DateTime? _Supplier_Acceptance_Date;
        public DateTime? Supplier_Acceptance_Date
        {
            get { return _Supplier_Acceptance_Date; }
            set { _Supplier_Acceptance_Date = value; }
        }

        private bool _Is_Last_Approved;
        public bool Is_Last_Approved
        {
            get { return _Is_Last_Approved; }
            set { _Is_Last_Approved = value; }
        }

        private bool _Is_Draft_Saved;
        public bool Is_Draft_Saved
        {
            get { return _Is_Draft_Saved; }
            set { _Is_Draft_Saved = value; }
        }

        private bool _Is_Final_Saved;
        public bool Is_Final_Saved
        {
            get { return _Is_Final_Saved; }
            set { _Is_Final_Saved = value; }
        }

        private string _Created_By;
        public string Created_By
        {
            get { return _Created_By; }
            set { _Created_By = value; }
        }

        private DateTime _Created_Date;
        public DateTime Created_Date
        {
            get { return _Created_Date; }
            set { _Created_Date = value; }
        }

        private string _Modified_By;
        public string Modified_By
        {
            get { return _Modified_By; }
            set { _Modified_By = value; }
        }

        private DateTime? _Modified_Date;
        public DateTime? Modified_Date
        {
            get { return _Modified_Date; }
            set { _Modified_Date = value; }
        }

        private bool _Version;
        public bool Version
        {
            get { return _Version; }
            set { _Version = value; }
        }

        private bool _Is_Active;

        public bool Is_Active
        {
            get { return _Is_Active; }
            set { _Is_Active = value; }
        }

        private string _SelectedBranches;

        public string SelectedBranches
        {
            get { return _SelectedBranches; }
            set { _SelectedBranches = value; }
        }

        private string _AddMoreSelectedBranches;

        public string AddMoreSelectedBranches
        {
            get { return _AddMoreSelectedBranches; }
            set { _AddMoreSelectedBranches = value; }
        }

        private bool _Allow_Distributors;
        public bool Allow_Distributors
        {
            get { return _Allow_Distributors; }
            set { _Allow_Distributors = value; }
        }

        #endregion

        #region BPO Detail

        private int _BPO_Detail_ID;
        public int BPO_Detail_ID
        {
            get { return _BPO_Detail_ID; }
            set { _BPO_Detail_ID = value; }
        }

        private string _ItemID;
        public string ItemID
        {
            get { return _ItemID; }
            set { _ItemID = value; }
        }

        private string _Description;
        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }

        private Double _Unit_Price;
        public Double Unit_Price
        {
            get { return _Unit_Price; }
            set { _Unit_Price = value; }
        }

        private int _TAT_Days;
        public int TAT_Days
        {
            get { return _TAT_Days; }
            set { _TAT_Days = value; }
        }

        private string _Deactivation_Reason;
        public string Deactivation_Reason
        {
            get { return _Deactivation_Reason; }
            set { _Deactivation_Reason = value; }
        }

        private bool _Is_Item_Active;
        public bool Is_Item_Active
        {
            get { return _Is_Item_Active; }
            set { _Is_Item_Active = value; }
        }

        private string _Selected_Categories;
        public string Selected_Categories
        {
            get { return _Selected_Categories; }
            set { _Selected_Categories = value; }
        }

        #endregion

        #region Workflow

        private Int64 _Workflow_Branch_ID;
        public Int64 Workflow_Branch_ID
        {
            get { return _Workflow_Branch_ID; }
            set { _Workflow_Branch_ID = value; }
        }

        private int _BPO_Workflow_ID;
        public int BPO_Workflow_ID
        {
            get { return _BPO_Workflow_ID; }
            set { _BPO_Workflow_ID = value; }
        }

        private int _BPO_Overgroup_ID;
        public int BPO_Overgroup_ID
        {
            get { return _BPO_Overgroup_ID; }
            set { _BPO_Overgroup_ID = value; }
        }

        private int _Approval_Sequence;
        public int Approval_Sequence
        {
            get { return _Approval_Sequence; }
            set { _Approval_Sequence = value; }
        }

        private bool _Is_Last_Approval;
        public bool Is_Last_Approval
        {
            get { return _Is_Last_Approval; }
            set { _Is_Last_Approval = value; }
        }

        private bool _Is_One_Time;
        public bool Is_One_Time
        {
            get { return _Is_One_Time; }
            set { _Is_One_Time = value; }
        }

        private bool _Is_HO_Authority;
        public bool Is_HO_Authority
        {
            get { return _Is_HO_Authority; }
            set { _Is_HO_Authority = value; }
        }

        private int _F_Code;
        public int F_Code
        {
            get { return _F_Code; }
            set { _F_Code = value; }
        }

        private bool _Is_Date_Revision;
        public bool Is_Date_Revision 
        {
            get { return _Is_Date_Revision; }
            set { _Is_Date_Revision = value; }
        }

        private string _BPO_Created_By;
        public string BPO_Created_By
        {
            get { return _BPO_Created_By; }
            set { _BPO_Created_By = value; }
        }

        private DateTime _BPO_Created_Date;
        public DateTime BPO_Created_Date
        {
            get { return _BPO_Created_Date; }
            set { _BPO_Created_Date = value; }
        }

        private string _BPO_Modified_By;
        public string BPO_Modified_By
        {
            get { return _BPO_Modified_By; }
            set { _BPO_Modified_By = value; }
        }

        private DateTime? _BPO_Modified_Date;
        public DateTime? BPO_Modified_Date
        {
            get { return _BPO_Modified_Date; }
            set { _BPO_Modified_Date = value; }
        }

        private bool _BPO_Is_Active;
        public bool BPO_Is_Active
        {
            get { return _BPO_Is_Active; }
            set { _BPO_Is_Active = value; }
        }

        #endregion

        #region Procedure

        public Result InsertRecord(DataTable ItemDetailGrid, DataTable AttachmentDetailTable, DataTable SpecialTermsTable)
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = ACDO.GetConnection();
            try
            {
                var AttachmentDetail = new SqlParameter("@AttachmentDetail", AttachmentDetailTable);
                AttachmentDetail.SqlDbType = SqlDbType.Structured;

                var ItemDetail = new SqlParameter("@ItemDetails", ItemDetailGrid);
                ItemDetail.SqlDbType = SqlDbType.Structured;

                var SpecialTerms = new SqlParameter("@SpecialTerms", SpecialTermsTable);
                SpecialTerms.SqlDbType = SqlDbType.Structured;

                Params.Add(new SqlParameter("@Effective_Date", Effective_Date));
                Params.Add(new SqlParameter("@Validity_Date", Validity_Date));
                Params.Add(new SqlParameter("@Supplier_ID", Supplier_ID));
                Params.Add(new SqlParameter("@Allow_Distributors", Allow_Distributors));
                Params.Add(new SqlParameter("@SelectedBranches", SelectedBranches));
                Params.Add(new SqlParameter("@RFQ_No", RFQ_No));
                Params.Add(new SqlParameter("@RFQ_Date", RFQ_Date));
                Params.Add(new SqlParameter("@Expiry_Alert", Expiry_Alert));
                Params.Add(new SqlParameter("@OverGroup_Category_ID", OverGroup_Category_ID));
                Params.Add(new SqlParameter("@CreditTermID", CreditTermID));
                Params.Add(new SqlParameter("@Payment_Terms_Description", Payment_Terms_Description));
                Params.Add(new SqlParameter("@BPO_One_Time", BPO_One_Time));
                Params.Add(new SqlParameter("@Delivery_Terms_ID", Delivery_Terms_ID));
                Params.Add(new SqlParameter("@Delivery_Terms_Description", Delivery_Terms_Description));
                Params.Add(new SqlParameter("@Parent_BPO_Ref", Parent_BPO_Ref));
                Params.Add(new SqlParameter("@Reason_BPO_One_Time", Reason_BPO_One_Time));
                Params.Add(new SqlParameter("@Competitive_Bidding_ID", Competitive_Bidding_ID));
                Params.Add(new SqlParameter("@RFQType_ID", RFQType_ID));
                Params.Add(new SqlParameter("@Subject", Subject));
                Params.Add(new SqlParameter("@Created_By", Created_By));
                Params.Add(new SqlParameter("@Is_Draft_Saved", Is_Draft_Saved));
                Params.Add(new SqlParameter("@Is_Final_Saved", Is_Final_Saved));
                //reshma
                Params.Add(new SqlParameter("@Cost_Avoidance", Cost_Avoidance));
                Params.Add(new SqlParameter("@Cost_Reduction", Cost_Reduction));
                //reshma

                Params.Add(AttachmentDetail);
                Params.Add(ItemDetail);
                Params.Add(SpecialTerms);
                con.Open();

                Result rst = ACDO.InsertRecord(Params);
                if ((bool)rst.IsSuccessful)
                {
                    con.Close();
                    return rst;
                }
                else
                {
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

        public Result UpdateRecordVersion(DataTable ItemDetailGrid, DataTable AttachmentDetailTable, DataTable SpecialTermsTable)
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = ACDO.GetConnection();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                var AttachmentDetail = new SqlParameter("@AttachmentDetail", AttachmentDetailTable);
                AttachmentDetail.SqlDbType = SqlDbType.Structured;

                var ItemDetail = new SqlParameter("@ItemDetails", ItemDetailGrid);
                ItemDetail.SqlDbType = SqlDbType.Structured;

                var SpecialTerms = new SqlParameter("@SpecialTerms", SpecialTermsTable);
                SpecialTerms.SqlDbType = SqlDbType.Structured;

                Params.Add(new SqlParameter("@BPO_ID", BPO_ID));
                Params.Add(new SqlParameter("@Effective_Date", Effective_Date));
                Params.Add(new SqlParameter("@Validity_Date", Validity_Date));
                Params.Add(new SqlParameter("@Supplier_ID", Supplier_ID));
                Params.Add(new SqlParameter("@Allow_Distributors", Allow_Distributors));
                Params.Add(new SqlParameter("@SelectedBranches", SelectedBranches));
                Params.Add(new SqlParameter("@AddMoreSelectedBranches", AddMoreSelectedBranches));
                Params.Add(new SqlParameter("@RFQ_No", RFQ_No));
                Params.Add(new SqlParameter("@RFQ_Date", RFQ_Date));
                Params.Add(new SqlParameter("@Expiry_Alert", Expiry_Alert));
                Params.Add(new SqlParameter("@OverGroup_Category_ID", OverGroup_Category_ID));
                Params.Add(new SqlParameter("@CreditTermID", CreditTermID));
                Params.Add(new SqlParameter("@Payment_Terms_Description", Payment_Terms_Description));
                Params.Add(new SqlParameter("@BPO_One_Time", BPO_One_Time));
                Params.Add(new SqlParameter("@Delivery_Terms_ID", Delivery_Terms_ID));
                Params.Add(new SqlParameter("@Delivery_Terms_Description", Delivery_Terms_Description));
                Params.Add(new SqlParameter("@Parent_BPO_Ref", Parent_BPO_Ref));
                Params.Add(new SqlParameter("@Reason_BPO_One_Time", Reason_BPO_One_Time));
                Params.Add(new SqlParameter("@Competitive_Bidding_ID", Competitive_Bidding_ID));
                Params.Add(new SqlParameter("@RFQType_ID", RFQType_ID));
                Params.Add(new SqlParameter("@Is_Date_Revision", Is_Date_Revision));
                Params.Add(new SqlParameter("@Subject", Subject));
                Params.Add(new SqlParameter("@Modified_By", Modified_By));
                Params.Add(new SqlParameter("@Is_Draft_Saved", Is_Draft_Saved));
                Params.Add(new SqlParameter("@Is_Final_Saved", Is_Final_Saved));
                Params.Add(new SqlParameter("@Is_Last_Approved", Is_Last_Approved));
                //reshma
                Params.Add(new SqlParameter("@Cost_Avoidance", Cost_Avoidance));
                Params.Add(new SqlParameter("@Cost_Reduction", Cost_Reduction));
                //reshma

                Params.Add(AttachmentDetail);
                Params.Add(ItemDetail);
                Params.Add(SpecialTerms);
                con.Open();

                Result rst = ACDO.UpdateRecordVersion(Params);
                if ((bool)rst.IsSuccessful)
                {
                    con.Close();
                    return rst;
                }
                else
                {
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

        public Result UpdateRecord(DataTable ItemDetailGrid, DataTable AttachmentDetailTable, DataTable SpecialTermsTable)
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = ACDO.GetConnection();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                var AttachmentDetail = new SqlParameter("@AttachmentDetail", AttachmentDetailTable);
                AttachmentDetail.SqlDbType = SqlDbType.Structured;

                var ItemDetail = new SqlParameter("@ItemDetails", ItemDetailGrid);
                ItemDetail.SqlDbType = SqlDbType.Structured;

                var SpecialTerms = new SqlParameter("@SpecialTerms", SpecialTermsTable);
                SpecialTerms.SqlDbType = SqlDbType.Structured;

                Params.Add(new SqlParameter("@BPO_ID", BPO_ID));
                Params.Add(new SqlParameter("@Effective_Date", Effective_Date));
                Params.Add(new SqlParameter("@Validity_Date", Validity_Date));
                Params.Add(new SqlParameter("@Supplier_ID", Supplier_ID));
                Params.Add(new SqlParameter("@Allow_Distributors", Allow_Distributors));
                Params.Add(new SqlParameter("@SelectedBranches", SelectedBranches));
                Params.Add(new SqlParameter("@RFQ_No", RFQ_No));
                Params.Add(new SqlParameter("@RFQ_Date", RFQ_Date));
                Params.Add(new SqlParameter("@Expiry_Alert", Expiry_Alert));
                Params.Add(new SqlParameter("@OverGroup_Category_ID", OverGroup_Category_ID));
                Params.Add(new SqlParameter("@CreditTermID", CreditTermID));
                Params.Add(new SqlParameter("@Payment_Terms_Description", Payment_Terms_Description));
                Params.Add(new SqlParameter("@BPO_One_Time", BPO_One_Time));
                Params.Add(new SqlParameter("@Delivery_Terms_ID", Delivery_Terms_ID));
                Params.Add(new SqlParameter("@Delivery_Terms_Description", Delivery_Terms_Description));
                Params.Add(new SqlParameter("@Parent_BPO_Ref", Parent_BPO_Ref));
                Params.Add(new SqlParameter("@Reason_BPO_One_Time", Reason_BPO_One_Time));
                Params.Add(new SqlParameter("@Competitive_Bidding_ID", Competitive_Bidding_ID));
                Params.Add(new SqlParameter("@RFQType_ID", RFQType_ID));
                Params.Add(new SqlParameter("@Subject", Subject));
                Params.Add(new SqlParameter("@Is_Date_Revision", Is_Date_Revision));
                Params.Add(new SqlParameter("@Modified_By", Modified_By));
                Params.Add(new SqlParameter("@Is_Draft_Saved", Is_Draft_Saved));
                Params.Add(new SqlParameter("@Is_Final_Saved", Is_Final_Saved));
                Params.Add(new SqlParameter("@Is_Last_Approved", Is_Last_Approved));
                Params.Add(new SqlParameter("@Cost_Avoidance", Cost_Avoidance));
                Params.Add(new SqlParameter("@Cost_Reduction", Cost_Reduction));

                if (((this.Approved1_By != string.Empty) && (this.Approved1_By != "")))
                {
                    Params.Add(new SqlParameter("@Approved1_By_ID", this.Approved1_By));
                    Params.Add(new SqlParameter("@Approved1_Date", this.Approved1_By_Date));
                    Params.Add(new SqlParameter("@IsApproved1Approved", this.Is_Approved1));
                }

                if (((this.Approved2_By != string.Empty) && (this.Approved2_By != "")))
                {
                    Params.Add(new SqlParameter("@Approved2_By_ID", this.Approved2_By));
                    Params.Add(new SqlParameter("@Approved2_Date", this.Approved2_By_Date));
                    Params.Add(new SqlParameter("@IsApproved2Approved", this.Is_Approved2));
                }

                if (((this.Approved3_By != string.Empty) && (this.Approved3_By != "")))
                {
                    Params.Add(new SqlParameter("@Approved3_By_ID", this.Approved3_By));
                    Params.Add(new SqlParameter("@Approved3_Date", this.Approved3_By_Date));
                    Params.Add(new SqlParameter("@IsApproved3Approved", this.Is_Approved3));
                }

                if (((this.Approved4_By != string.Empty) && (this.Approved4_By != "")))
                {
                    Params.Add(new SqlParameter("@Approved4_By_ID", this.Approved4_By));
                    Params.Add(new SqlParameter("@Approved4_Date", this.Approved4_By_Date));
                    Params.Add(new SqlParameter("@IsApproved4Approved", this.Is_Approved4));
                }

                Params.Add(AttachmentDetail);
                Params.Add(ItemDetail);
                Params.Add(SpecialTerms);
                con.Open();

                Result rst = ACDO.UpdateRecord(Params);
                if ((bool)rst.IsSuccessful)
                {
                    con.Close();
                    return rst;
                }
                else
                {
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

        public Result DualApprovalCheck(string Transaction_ID, int ApprovalSequence, int Branch_ID, int Employee_ID)
        {
            return ACDO.DualApprovalCheck(Transaction_ID, ApprovalSequence, Branch_ID, Employee_ID);
        }

        public Result GetBPOTransactionID(int BPO_ID, string Prefix)
        {
            return ACDO.GetBPOTransactionID(BPO_ID, Prefix);
        }

        public Result GetStartUpData(int EmployeeID, string OperationMode, string MCTransactionId, string UserType)
        {
            return ACDO.GetStartUpData(EmployeeID, OperationMode, MCTransactionId, UserType);
        }

        public Result GetLastApproval(int BPO_ID)
        {
            return ACDO.GetLastApproval(BPO_ID);
        }

        public Result GetSupplierDetails(int Supplier_ID)
        {
            return ACDO.GetSupplierDetails(Supplier_ID);
        }

        public Result GetMCEmailPdfReport(string Transaction_ID)
        {
            return ACDO.GetMCEmailPdfReport(Transaction_ID);
        }

        public Result SupplierApproval(int BPO_ID)
        {
            return ACDO.SupplierApproval(BPO_ID);
        }

        public Result SupplierApprovalRevision(int BPO_ID)
        {
            return ACDO.SupplierApprovalRevision(BPO_ID);
        }

        public Result SupplierApprovalCheck(int BPO_ID)
        {
            return ACDO.SupplierApprovalCheck(BPO_ID);
        }

        public Result GetApprovalSequence(string User_ID, int Approval_Sequence, string BPO_ID, int Overgroup_ID, bool One_Time, bool Is_Last_Approved, bool DateRevision)
        {
            return ACDO.GetApprovalSequence(User_ID, Approval_Sequence, BPO_ID, Overgroup_ID, One_Time, Is_Last_Approved, DateRevision);
        }

        public Result InsertProcurementActivities(string userID, int transactionID, int formID, int activityType, int sentTo, string sentComments, string sentToType, int RoutingReason)
        {
            return ACDO.InsertProcurementActivities(userID, transactionID, formID, activityType, sentTo, sentComments, sentToType, RoutingReason);
        }

        public Result GetItemsByOvergroupID(int Overgroup_ID)
        {
            return ACDO.GetItemsByOvergroupID(Overgroup_ID);
        }

        public Result GetSupplierValidations(string BPO_ID)
        {
            return ACDO.GetSupplierValidations(BPO_ID);
        }

        public Result GetRevisionValidations(string BPO_ID, string UserName)
        {
            return ACDO.GetRevisionValidations(BPO_ID, UserName);
        }

        public Result GetBPOSpecialPaymentTermDetailData(int BPOID)
        {
            return ACDO.GetBPOSpecialPaymentTermDetailData(BPOID);
        }

        public Result SentBackForInitiator(int BPOID, string User_To, string sentTo, string sentComments, string Sent_To_Type)
        {
            ArrayList data = new ArrayList();
            SqlCommand objCommand = new SqlCommand();
            data.Add(new SqlParameter("@p_BPO_ID", BPOID));
            data.Add(new SqlParameter("@User_ID", User_To));
            data.Add(new SqlParameter("@Sent_To", sentTo));
            data.Add(new SqlParameter("@Sent_Comments", sentComments));
            data.Add(new SqlParameter("@Sent_To_Type", Sent_To_Type));
            return ACDO.InsertRecordSentBack(data);
        }

        public Result UpdateStatusForCancelBPO(int BPOID, string User_To, string Comments, string Sent_To_Type)
        {
            ArrayList data = new ArrayList();
            SqlConnection con = ACDO.GetConnection();
            try
            {
                data.Add(new SqlParameter("@BPO_ID", BPOID));
                data.Add(new SqlParameter("@User_Id", User_To));

                if (((this.Approved1_By != String.Empty) && (this.Approved1_By != "")))
                {
                    data.Add(new SqlParameter("@Approved1_By_ID", this.Approved1_By));
                    data.Add(new SqlParameter("@Approved1_Date", this.Approved1_By_Date));
                    data.Add(new SqlParameter("@IsApproved1Approved", this.Is_Approved1));
                }

                if (((this.Approved2_By != String.Empty) && (this.Approved2_By != "")))
                {
                    data.Add(new SqlParameter("@Approved2_By_ID", this.Approved2_By));
                    data.Add(new SqlParameter("@Approved2_Date", this.Approved2_By_Date));
                    data.Add(new SqlParameter("@IsApproved2Approved", this.Is_Approved2));
                }

                if (((this.Approved3_By != String.Empty) && (this.Approved3_By != "")))
                {
                    data.Add(new SqlParameter("@Approved3_By_ID", this.Approved3_By));
                    data.Add(new SqlParameter("@Approved3_Date", this.Approved3_By_Date));
                    data.Add(new SqlParameter("@IsApproved3Approved", this.Is_Approved3));
                }

                if (((this.Approved4_By != String.Empty) && (this.Approved4_By != "")))
                {
                    data.Add(new SqlParameter("@Approved4_By_ID", this.Approved4_By));
                    data.Add(new SqlParameter("@Approved4_Date", this.Approved4_By_Date));
                    data.Add(new SqlParameter("@IsApproved4Approved", this.Is_Approved4));
                }

                data.Add(new SqlParameter("@Sent_Comments", Comments));
                data.Add(new SqlParameter("@Sent_To_Type", Sent_To_Type));

                con.Open();

                Result rst = ACDO.UpdateStatusForCancelBPO(data);

                if (!Convert.ToBoolean(rst.IsSuccessful))
                {
                    con.Close();
                    return rst;
                }
                else
                {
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

        public Result UpdateSupplierStatusForCancelBPO(int BPOID, string User_To, string Comments, string Sent_To_Type)
        {
            ArrayList data = new ArrayList();
            SqlConnection con = ACDO.GetConnection();
            try
            {
                data.Add(new SqlParameter("@BPO_ID", BPOID));
                data.Add(new SqlParameter("@User_Id", User_To));
                data.Add(new SqlParameter("@Sent_Comments", Comments));
                data.Add(new SqlParameter("@Sent_To_Type", Sent_To_Type));

                con.Open();

                Result rst = ACDO.UpdateSupplierStatusForCancelBPO(data);

                if (!Convert.ToBoolean(rst.IsSuccessful))
                {
                    con.Close();
                    return rst;
                }
                else
                {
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

        public Result UpdateCancelBPO(string BPOID, string Comments)
        {
            ArrayList data = new ArrayList();
            SqlConnection con = ACDO.GetConnection();
            try
            {
                data.Add(new SqlParameter("@BPO_ID", BPOID));
                data.Add(new SqlParameter("@Comments", Comments));

                con.Open();

                Result rst = ACDO.UpdateCancelBPO(data);

                if (!Convert.ToBoolean(rst.IsSuccessful))
                {
                    con.Close();
                    return rst;
                }
                else
                {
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

        public Result GetExistsUserInApprovalWorkflowSetup(int Employee_ID, int BPO_ID, string Prepared_By_ID)
        {
            return ACDO.GetExistsUserInApprovalWorkflowSetup(Employee_ID, BPO_ID, Prepared_By_ID);
        }

        public Result GetEmailtable(string Send_to, string Prepared_By, string User_ID, string Type, string Transaction_ID)
        {
            return ACDO.GetEmailtable(Send_to, Prepared_By, User_ID, Type, Transaction_ID);
        }

        public Result InsertEmailLogs(int FormID, string transactionID, int Sent_By_ID, string Email, string Sent_By_Type, string Sent_To_Type, string Comments = null)
        {
            ArrayList data = new ArrayList();
            // Warning!!! Optional parameters not supported
            SqlCommand objCommand = new SqlCommand();
            data.Add(new SqlParameter("@Form_ID", FormID));
            data.Add(new SqlParameter("@Transaction_ID", transactionID));
            data.Add(new SqlParameter("@Sent_By_ID", Sent_By_ID));
            data.Add(new SqlParameter("@Sent_By_Email", Email));
            data.Add(new SqlParameter("@Sent_By_Type", Sent_By_Type));
            data.Add(new SqlParameter("@Sent_To_Type", Sent_To_Type));
            data.Add(new SqlParameter("@Comments", Comments));
            return ACDO.InsertEmailLogs(data);
        }

        public Result BPOListData(string status, string BPO_ID, string UserName, int startRecord, string SupplierName)
        {
            return ACDO.BPOListData(status, BPO_ID, UserName, startRecord, SupplierName);
        }

        public Result GetBPORequestData(int BPO_ID, string User_Type, string User_ID)
        {
            return ACDO.GetBPORequestData(BPO_ID, User_Type, User_ID);
        }

        public Result GetMappingData(int BPO_ID, int Company_ID, int Employee_ID, string User_Type)
        {
            return ACDO.GetMappingData(BPO_ID, Company_ID, Employee_ID, User_Type);
        }

        private Int64 _ModifiedByIDDetail;
        public Int64 ModifiedByIDDetail
        {
            get { return _ModifiedByIDDetail; }
            set { _ModifiedByIDDetail = value; }
        }

        private Int64 _PreparedByIDDetail;
        public Int64 PreparedByIDDetail
        {
            get { return _PreparedByIDDetail; }
            set { _PreparedByIDDetail = value; }
        }

        public Result InsertItemCatalogDetailRecord()
        {

            ArrayList Params = new ArrayList();
            //Params.Add(new SqlParameter("@Catalog_ID", this.CatalogID));
            //Params.Add(new SqlParameter("@Item_ID", this.ItemID));
            //Params.Add(new SqlParameter("@Description", this.ItemDescription));
            //Params.Add(new SqlParameter("@Unit_Price", this.UnitPrice));
            //Params.Add(new SqlParameter("@Days", this.Days));
            //Params.Add(new SqlParameter("@ItemIsActive", ItemIsActive));
            Params.Add(new SqlParameter("@PreparedByID", PreparedByIDDetail));
            //Params.Add(new SqlParameter("@DeactivationReason", DeactivationReason));
            return ACDO.InsertItemCatalogDetailRecord(Params);
        }

        public Result DeleteCatalogItemDetailRecord()
        {
            ArrayList @params = new ArrayList();

            @params.Add(new SqlParameter("@Catalog_Item_Detail_ID", this.BPO_Detail_ID));

            return ACDO.DeleteCatalogItemDetailRecord(@params);

        }

        public Result GetBPOPopupSearchItem(string Item_ID, int Overgroup_ID, int Form_ID)
        {
            return ACDO.GetBPOPopupSearchItem(Item_ID, Overgroup_ID, Form_ID);
        }

        public Result GetCategory(int Overgroup_ID)
        {
            return ACDO.GetCategory(Overgroup_ID);
        }

        public Result GetBPOMostFrequentItems(int OvergroupCategoryID, string Itemids, int Form_Id, int Row_Index)
        {
            return ACDO.GetBPOMostFrequentItems(OvergroupCategoryID, Itemids, Form_Id, Row_Index);
        }

        public Result GetBPOTemplateData(int OverGroup_ID)
        {
            return ACDO.GetBPOTemplateData(OverGroup_ID);
        }

        public Result GetBulkUploadStoreValidations(int OverGroup_ID, DataTable dtItems)
        {
            return ACDO.GetBulkUploadStoreValidations(OverGroup_ID, dtItems);
        }

        public Result GetBPOSourceRefData(string BPORefID, int UserEmployee_ID)
        {
            return ACDO.GetBPOSourceRefData(BPORefID, UserEmployee_ID);
        }

        public Result GET_BPO_SELECTED_ITEM_LIST(string Itemids, int Form_Id)
        {
            return ACDO.GET_BPO_SELECTED_ITEM_LIST(Itemids, Form_Id);
        }

        public Result GETITEMBYCATEGORY(int OverGroup_ID, string Itemids, int Category_ID, int Form_ID, int Row_Index)
        {
            return ACDO.GETITEMBYCATEGORY(OverGroup_ID, Itemids, Category_ID, Form_ID, Row_Index);
        }

        public Result GetCatalogMasterData(string _CatalogTitle, int Employee_ID)
        {
            return ACDO.GetCatalogMasterData(_CatalogTitle, Employee_ID);
        }

        public Result GetCatalogItemDetailData(long Catalog_ID)
        {
            return ACDO.GetCatalogItemDetailData(Catalog_ID);
        }

        public Result GetValidDateValue(DateTime EffectiveDate, string ItemID, DateTime ValidityDate, string Branch_Id, int Supplier_ID)
        {
            return ACDO.GetValidDateValue(EffectiveDate, ItemID, ValidityDate, Branch_Id, Supplier_ID);
        }

        public Result GetValidDateValueWithMultipleItems(DateTime EffectiveDate, string ItemID, DateTime ValidityDate, string Branch_Id, int Supplier_ID, string BPO_ID, bool One_Time)
        {
            return ACDO.GetValidDateValueWithMultipleItems(EffectiveDate, ItemID, ValidityDate, Branch_Id, Supplier_ID, BPO_ID, One_Time);
        }

        public Result GetCatalogMappingData(int Catalog_ID, int Company_ID)
        {
            return ACDO.GetCatalogMappingData(Catalog_ID, Company_ID);
        }

        public Result GetItemMasterData(string status)
        {
            return ACDO.GetItemMasterData(status);
        }

        public Result GetStartUpReportData(int Employee_ID)
        {
            return ACDO.GetStartUpReportData(Employee_ID);
        }

        public Result GetBPOReport(string PreparedBy, string FromDate, string ToDate, string EffectiveFrom, string EffectiveTo, string ValidityFrom, string ValidityTo, string Property_ID, string LastApproved, string Item, string SentTo, string Category, string PendingAction, string Status_ID, string BPOID, string Supplier_ID, int ShowItems, int Form_ID, int startRecord, string BranchList)
        {
            return ACDO.GetBPOReport(PreparedBy, FromDate, ToDate, EffectiveFrom, EffectiveTo, ValidityFrom, ValidityTo, Property_ID, LastApproved, Item, SentTo, Category, PendingAction, Status_ID, BPOID, Supplier_ID, ShowItems, Form_ID, startRecord, BranchList);
        }

        public Result GetBPOReportExcel(string PreparedBy, string FromDate, string ToDate, string EffectiveFrom, string EffectiveTo, string ValidityFrom, string ValidityTo, string Property_ID, string LastApproved, string Item, string SentTo, string Category, string PendingAction, string Status_ID, string BPOID, string Supplier_ID, int ShowItems, int Form_ID, string BranchList)
        {
            return ACDO.GetBPOReportExcel(PreparedBy, FromDate, ToDate, EffectiveFrom, EffectiveTo, ValidityFrom, ValidityTo, Property_ID, LastApproved, Item, SentTo, Category, PendingAction, Status_ID, BPOID, Supplier_ID, ShowItems, Form_ID, BranchList);
        }

        public Result GetCrrBranchPerparedBy(int SelectedBranch)
        {
            return ACDO.GetCrrBranchPerparedBy(SelectedBranch);
        }

        public Result GetChildData(string SelectedBranch)
        {
            return ACDO.GetChildData(SelectedBranch);
        }

        public Result GetCatalogByBranch(string CompanyID)
        {
            return ACDO.GetCatalogByBranch(CompanyID);
        }

        public Result GetCBReport(string _Catalog, long _SupplierID, int Employee_ID, int Property_ID, string EffectiveDate_From, string EffectiveDate_To, string Validity_From, string Validity_To, string quoute_ref)
        {
            return ACDO.GetCBReport(_Catalog, _SupplierID, Employee_ID, Property_ID, EffectiveDate_From, EffectiveDate_To, Validity_From, Validity_To, quoute_ref);
        }

        public Result UpdateCatalogItemDetailRecord()
        {
            ArrayList @params = new ArrayList();

            //@params.Add(new SqlParameter("@Catalog_Item_Detail_ID", this.CatalogItemDetailID));
            //@params.Add(new SqlParameter("@ItemIsActive", this.ItemIsActive));
            //@params.Add(new SqlParameter("@Days", this.Days));
            @params.Add(new SqlParameter("@ModifiedByID", ModifiedByIDDetail));

            return ACDO.UpdateCatalogItemDetailRecord(@params);

        }

        #endregion

        #region Workflow

        public Result Get2ndLevelMappingData(int PRCatgeoryApproval_Id)
        {
            return ACDO.Get2ndLevelMappingData(PRCatgeoryApproval_Id);
        }

        public Result fillddlCategoryCode()
        {
            return ACDO.fillddlCategoryCode();
        }

        public Result fillddlFunctionalCode(int Branch_Id, bool IsHOAuthority)
        {
            return ACDO.fillddlFunctionalCode(Branch_Id, IsHOAuthority);
        }

        public Result GetPropertyData(int CompanyId)
        {
            return ACDO.GetPropertyData(CompanyId);
        }

        public Result GetddlBranches(int CompanyId, int Employee_ID, string User_Type)
        {
            return ACDO.GetddlBranches(CompanyId, Employee_ID, User_Type);
        }

        public Result LoadBranches()
        {
            return ACDO.LoadBranches();
        }

        public Result GetddlAddMoreBranches(string BPO_ID)
        {
            return ACDO.GetddlAddMoreBranches(BPO_ID);
        }

        public Result GetData(int Property_ID, int DateRevsion,bool Active)
        {
            return ACDO.GetData(Property_ID, DateRevsion,Active);
        }

        public Result UpdateWorkflowRecord()
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = ACDO.GetConnection();
            try
            {
                Params.Add(new SqlParameter("@BPO_Workflow_ID", BPO_Workflow_ID));
                Params.Add(new SqlParameter("@Overgroup_ID", BPO_Overgroup_ID));
                Params.Add(new SqlParameter("@Property_ID", Workflow_Branch_ID));
                Params.Add(new SqlParameter("@Approval_Sequence", Approval_Sequence));
                Params.Add(new SqlParameter("@Is_Last_Approval", _Is_Last_Approval));
                Params.Add(new SqlParameter("@Is_HO_Authority", Is_HO_Authority));
                Params.Add(new SqlParameter("@F_Code", F_Code));
                Params.Add(new SqlParameter("@Is_One_Time", Is_One_Time));
                Params.Add(new SqlParameter("@Modified_By", BPO_Modified_By));
                Params.Add(new SqlParameter("@Is_Date_Revision", Is_Date_Revision));
                Params.Add(new SqlParameter("@Is_Active", BPO_Is_Active));
                con.Open();

                Result rst = ACDO.UpdateWorkflowRecord(Params);
                if ((bool)rst.IsSuccessful)
                {
                    con.Close();
                    return rst;
                }
                else
                {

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

        public Result InsertWorkflowRecord()
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = ACDO.GetConnection();
            try
            {
                Params.Add(new SqlParameter("@Overgroup_ID", BPO_Overgroup_ID));
                Params.Add(new SqlParameter("@Property_ID", Workflow_Branch_ID));
                Params.Add(new SqlParameter("@Approval_Sequence", Approval_Sequence));
                Params.Add(new SqlParameter("@Is_Last_Approval", _Is_Last_Approval));
                Params.Add(new SqlParameter("@Is_HO_Authority", Is_HO_Authority));
                Params.Add(new SqlParameter("@F_Code", F_Code));
                Params.Add(new SqlParameter("@Is_One_Time", Is_One_Time));
                Params.Add(new SqlParameter("@Is_Date_Revision", Is_Date_Revision));
                Params.Add(new SqlParameter("@Created_By", BPO_Created_By));
                con.Open();

                Result rst = ACDO.InsertWorkflowRecord(Params);
                if ((bool)rst.IsSuccessful)
                {
                    con.Close();
                    return rst;
                }
                else
                {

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

        #endregion

        #region Printable Report

        public Result GetBPOPrintReport(string TransactionID)
        {
            return ACDO.GetBPOPrintReport(TransactionID);
        }

        public Result Company_Footer(string Company_Name)
        {
            return ACDO.Company_Footer(Company_Name);
        }

        #endregion

        #region Master Catalogue Child Report

        public Result GetChildBPOReport(string MCTransaction_ID, string Status)
        {
            return ACDO.GetChildBPOReport(MCTransaction_ID, Status);
        }

        public Result GetChildBPOReportExcel(string MCTransaction_ID, string Status)
        {
            return ACDO.GetChildBPOReportExcel(MCTransaction_ID, Status);
        }

        #endregion


        #region MC CLONE
        public Result GetItemByMCClone(string brancId, Int32 supplierId, string OverGroup,string userID)
        {

            return ACDO.GetItemByMCClone(brancId, supplierId, OverGroup, userID);

        }

        public Result GetSearchItemGPClone(string MCTransactionID)
        {
            return ACDO.GetSearchItemGPClone(MCTransactionID);
        }
        #endregion MC CLONE
    }
}
