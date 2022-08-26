using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using InventoryData.DAL;
using Modules.Common;
using System.Data;

using Invoicing.InvoicingBOL;

namespace InventoryData.BLL
{
    public class ArticleOpeningBO
    {

        #region Declaration

        ArticleOpeningDO AODO = new ArticleOpeningDO(Connections.INVENTORY);

        SystemActivityBusinessObject SABO = new SystemActivityBusinessObject();

        private int _articleReqID;
        private int _approval1;
        private int? _approval2;
        private int? _approval3;
        private int? _approval4;
        private DateTime? _approval1Date;
        private DateTime? _approval2Date;
        private DateTime? _approval3Date;
        private DateTime? _approval4Date;
        private int _isApproval1;
        private int _isApproval2;
        private int _isApproval3;
        private int _isApproval4;
        private bool _lastApproved;
        private int _branchID;
        private int _departmentID;
        private DateTime _effectiveDate;
        private string _userID;
        private int _makeID;
        private int _formID;
        private int _activityTypeID;
        private int _sentToID;
        private int _routingReasonID;
        private string _sentToType;
        private string _comments;

        public int BranchID
        {
            get { return _branchID; }
            set { _branchID = value; }
        }

        public int DepartmentID
        {
            get { return _departmentID; }
            set { _departmentID = value; }
        }

        public DateTime EffectiveDate
        {
            get { return _effectiveDate; }
            set { _effectiveDate = value; }
        }

        public string UserID
        {
            get { return _userID; }
            set { _userID = value; }
        }

        public int FormID
        {
            get { return _formID; }
            set { _formID = value; }
        }

        public int ActivityTypeID
        {
            get { return _activityTypeID; }
            set { _activityTypeID = value; }
        }

        public int SentToID
        {
            get { return _sentToID; }
            set { _sentToID = value; }
        }

        public int RoutingReasonID
        {
            get { return _routingReasonID; }
            set { _routingReasonID = value; }
        }

        public string SentToType
        {
            get { return _sentToType; }
            set { _sentToType = value; }
        }

        public int MakeID
        {
            get { return _makeID; }
            set { _makeID = value; }
        }

        public int articleReqID
        {
            get { return _articleReqID; }
            set { _articleReqID = value; }
        }

        public int Approval1
        {
            get { return _approval1; }
            set { _approval1 = value; }
        }

        public int? Approval2
        {
            get { return _approval2; }
            set { _approval2 = value; }
        }

        public int? Approval3
        {
            get { return _approval3; }
            set { _approval3 = value; }
        }

        public int? Approval4
        {
            get { return _approval4; }
            set { _approval4 = value; }
        }

        public DateTime? Approval1Date
        {
            get { return _approval1Date; }
            set { _approval1Date = value; }
        }

        public DateTime? Approval2Date
        {
            get { return _approval2Date; }
            set { _approval2Date = value; }
        }

        public DateTime? Approval3Date
        {
            get { return _approval3Date; }
            set { _approval3Date = value; }
        }

        public DateTime? Approval4Date
        {
            get { return _approval4Date; }
            set { _approval4Date = value; }
        }

        public int IsApproval1
        {
            get { return _isApproval1; }
            set { _isApproval1 = value; }
        }

        public int IsApproval2
        {
            get { return _isApproval2; }
            set { _isApproval2 = value; }
        }

        public int IsApproval3
        {
            get { return _isApproval3; }
            set { _isApproval3 = value; }
        }

        public int IsApproval4
        {
            get { return _isApproval4; }
            set { _isApproval4 = value; }
        }

        public bool LastApproved
        {
            get { return _lastApproved; }
            set { _lastApproved = value; }
        }

        public string Comments
        {
            get { return _comments; }
            set { _comments = value; }
        }


        #endregion

        #region Procedures

        public Result GetStartUpData(string userid)
        {
            return AODO.GetStartUpData(userid);
        }

        public Result GetMajorItemGroup(string categoryid, string selectionmode)
        {
            return AODO.GetMajorItemGroup(categoryid, selectionmode);
        }

        public Result GetItemSearch(string categoryid, string articlename)
        {
            return AODO.GetItemSearch(categoryid, articlename);
        }

        public Result GetArticleOpeningList(string status, string propertyid, string articleID, string department, string UserName, string fromDate, string toDate, int startRecord, string active)
        {
            return AODO.GetArticleOpeningList(status, propertyid, articleID, department, UserName, fromDate, toDate, startRecord, active);
        }

        public Result GetARTransactionID(int AMRID, string Prefix)
        {
            return AODO.GetARTransactionID(AMRID, Prefix);
        }

        public Result GetARData(int AROID)
        {
            return AODO.GetARData(AROID);
        }

        public Result GetApprovalSequence(int Branch_ID, int approval_Sequence, int categoryid, int preparedByID, bool LastApproved = false)
        {
            return AODO.GetApprovalSequence(Branch_ID, approval_Sequence, categoryid, preparedByID, LastApproved);
        }

        public Result DualApprovalCheck(string Transaction_ID, int ApprovalSequence, int Branch_ID ,int Employee_ID)
        {
            return AODO.DualApprovalCheck(Transaction_ID, ApprovalSequence, Branch_ID, Employee_ID);
        }

        public Result GetPreparedByEmail(string UserID)
        {
            return AODO.GetPreparedByEmail(UserID);
        }

        public Result InsertData(DataTable dtDetails)
        {
            return AODO.InsertRecord(_branchID, _departmentID, _effectiveDate, _makeID, dtDetails, _userID, _formID, _activityTypeID, _sentToID, _routingReasonID, _sentToType, _comments);
        }

        //public Result UpdateRecord(DataTable dtDetails)
        //{
        //    return AODO.UpdateRecord(_articleReqID, _approval1, _approval2, _approval3, _approval4, _lastApproved, _makeID, _userID, _formID, _activityTypeID, _sentToID, _routingReasonID, _sentToType, _comments, dtDetails);
        //}

        //public Result UpdateStatusForCanceled()
        //{
        //    return AODO.UpdateStatusForCanceled(_articleReqID, _userID, _makeID, _formID, _sentToID, ActivityTypeID, RoutingReasonID, SentToType, _comments);
        //}

        public Result UpdateRecord(DataTable dtDetails)
        {
            return AODO.UpdateRecord(_articleReqID, _approval1, _approval2, _approval3, _approval4, _approval1Date, _approval2Date, _approval3Date, _approval4Date, _lastApproved, _makeID, _userID, _formID, _activityTypeID, _sentToID, _routingReasonID, _sentToType, _comments, dtDetails);
        }

        public Result UpdateStatusForCanceled()
        {
            return AODO.UpdateStatusForCanceled(_articleReqID, _approval1, _approval2, _approval3, _approval4, _approval1Date, _approval2Date, _approval3Date, _approval4Date, _isApproval1, _isApproval2, _isApproval3, _isApproval4, _userID, _makeID, _formID, _sentToID, ActivityTypeID, RoutingReasonID, SentToType, _comments);
        }
        public Result InsertEmailLogs(int FormID, string transactionID, long Sent_By_ID, string Email, char Sent_By_Type, char Sent_To_Type)
        {
            Result rst = default(Result);
            rst = SABO.InsertEmailLogs(FormID, transactionID, Sent_By_ID, Email, Sent_By_Type, Sent_To_Type);
            return rst;
        }

        #endregion

        #region Article Request Report

        public Result GetReportStartUpData(string userid)
        {
            return AODO.GetReportStartUpData(userid);
        }

        public Result GetArticleOpeningReportList(string propertyid, string articleID, string department, string UserName, string fromDate, string toDate, string Overgroup, int startRecord, string active, string LastApproved, string PendingAction)
        {
            return AODO.GetArticleOpeningReportList(propertyid, articleID, department, UserName, fromDate, toDate, Overgroup, startRecord, active, LastApproved, PendingAction);
        }

        public Result GetArticleOpeningReportExportList(string propertyid, string articleID, string department, string UserName, string fromDate, string toDate, string Overgroup, string active, string LastApproved)
        {
            return AODO.GetArticleOpeningReportExportList(propertyid, articleID, department, UserName, fromDate, toDate, Overgroup, active, LastApproved);
        }


        #endregion

    }
}
