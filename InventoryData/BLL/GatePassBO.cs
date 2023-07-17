using InventoryData.DAL;
using Modules.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace InventoryData.BLL
{

    public class GatePassBO
    {
        GatePassDO GPDO = new GatePassDO(Connections.INVENTORY);
        private SqlDataAccessLayer objDataBase;

        private DateTime? _approval1Date;
        private DateTime? _approval2Date;
        private DateTime? _approval3Date;
        private DateTime? _approval4Date;
        private DateTime? _approval5Date;
        private DateTime? _approval6Date;
        private DateTime? _approval7Date;
        private DateTime? _approval8Date;
        private DateTime? _approval9Date;
        private DateTime? _approval10Date;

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

        public DateTime? Approval5Date
        {
            get { return _approval5Date; }
            set { _approval5Date = value; }
        }

        public DateTime? Approval6Date
        {
            get { return _approval6Date; }
            set { _approval6Date = value; }
        }
        public DateTime? Approval7Date
        {
            get { return _approval7Date; }
            set { _approval7Date = value; }
        }
        public DateTime? Approval8Date
        {
            get { return _approval8Date; }
            set { _approval8Date = value; }
        }
        public DateTime? Approval9Date
        {
            get { return _approval9Date; }
            set { _approval9Date = value; }
        }
        public DateTime? Approval10Date
        {
            get { return _approval10Date; }
            set { _approval10Date = value; }
        }

        public Result GetStartUpData(string UserId)
        {
            return GPDO.GetStartUpData(UserId);
        }

        public Result GetGatePassSourceDetailData(string Issue_Type, string ID, int Property_ID)
        {
            return GPDO.GetGatePassSourceDetailData(Issue_Type, ID, Property_ID);
        }

        public Result UpdateClosedGatePass(long Gatepass_ID, string Is_Closed_By, DateTime ExpectedReturndate, DateTime ActualReturnDate)
        {
            return GPDO.UpdateClosedGatePass(Gatepass_ID, Is_Closed_By, ExpectedReturndate, ActualReturnDate);
        }

        public Result GetGatePassListData(int StartRow_Index, int Page_Size, int Form_ID, string Transaction_ID, string Status, string From_Date, string To_Date, string User_ID, string Return_Type, string Issue_Type, string Issue_To, string Item_ID, string PreparedBy_ID)
        {
            return GPDO.GetGatePassListData(StartRow_Index, Page_Size, Form_ID, Transaction_ID, Status, From_Date, To_Date, User_ID, Return_Type, Issue_Type, Issue_To, Item_ID, PreparedBy_ID);
        }

        public Result GetGatePassRequestData(long Gatepass_ID, int UserId)
        {
            return GPDO.GetGatePassRequestData(Gatepass_ID, UserId);
        }

        public Result GetItemDetailData(string Transaction_ID)
        {
            return GPDO.GetItemDetailData(Transaction_ID);
        }

        public Result GetOriginType(string OriginType)
        {
            return GPDO.GetOriginType(OriginType);
        }

        public Result GetTransactionIDWebMethod(string OriginType, string User_ID)
        {
            return GPDO.GetTransactionIDWebMethod(OriginType, User_ID);
        }

        public Result InsertMasterRecord(long Property_ID, DateTime GatePassDate, long Department_ID, bool IsReturnable, long requiredForID, string requiredType, long makeID, long Reason_ID, int Company_ID, DataTable SourceDetail, DataTable ItemDetail, string userID, int FormID, int Activity_Type_ID, int sentTo, string sentComments, int RoutingReason, DateTime? ExpectedReturndate, DateTime? ActualReturnDate, string Gatepass_Instructions, string ApprovarList, DataTable AttachmentDetailTable)
        {
            return GPDO.InsertMasterRecord(Property_ID, GatePassDate, Department_ID, IsReturnable, requiredForID, requiredType, makeID, Reason_ID, Company_ID, SourceDetail, ItemDetail, userID, FormID, Activity_Type_ID, sentTo, sentComments, RoutingReason, ExpectedReturndate, ActualReturnDate, Gatepass_Instructions, ApprovarList, AttachmentDetailTable);
        }
        public Result UpdateGPMasterRecord(long Gatepass_ID, bool IsReturnable, long requiredForID, string requiredType, long modifiedByID, long Reason_ID, DataTable SourceDetail, DataTable ItemDetail, string userID, int FormID, int Activity_Type_ID, int sentTo, string sentComments, int RoutingReason, DateTime? ExpectedReturndate, DateTime? ActualReturnDate, string Gatepass_Instructions, string ApprovarList, bool isHODUpdate, DataTable AttachmentDetailTable)
        {
            return GPDO.UpdateGPMasterRecord(Gatepass_ID, IsReturnable, requiredForID, requiredType, modifiedByID, Reason_ID, SourceDetail, ItemDetail, userID, FormID, Activity_Type_ID, sentTo, sentComments, RoutingReason, ExpectedReturndate, ActualReturnDate, Gatepass_Instructions, ApprovarList, isHODUpdate, AttachmentDetailTable);
        }

        public Result GetItemAllData(string Property_ID)
        {
            return GPDO.GetItemAllData(Property_ID);
        }

        public Result GetGatePassReport(int GatePass_ID)
        {
            return GPDO.GetGatePassReport(GatePass_ID);
        }


        public Result GetApprovalSequence(int Form_ID, int Branch_ID, int Approval_Sequence, string GatePassID, bool Is_Returnable, string Issue_Type, string userId = "")
        {
            return GPDO.GetApprovalSequence(Form_ID, Branch_ID, Approval_Sequence, GatePassID, Is_Returnable, Issue_Type, userId);
        }

        public Result GetSupervisor(string Emp_ID)
        {
            return GPDO.GetSupervisor(Emp_ID);
        }

        public Result GetIRTransactionID(int AMRID, string Prefix)
        {
            return GPDO.GetIRTransactionID(AMRID, Prefix);
        }

        public Result UpdateMasterRecord(string MRRID, long branchID, DateTime materialRequiredDate, long requestDepartmentID, long requiredForID, string requiredType, string editID, long storeID, DataTable itemDetails, string userID, int FormID, int Activity_Type_ID, int sentTo, string sentComments, int RoutingReason)
        {
            return GPDO.UpdateMasterRecord(MRRID, branchID, materialRequiredDate, requestDepartmentID, requiredForID, requiredType, editID, storeID, itemDetails, userID, FormID, Activity_Type_ID, sentTo, sentComments, RoutingReason);
        }

        public Result UpdateStatusForCancel(long GatePass_ID, string User_To)
        {
            return GPDO.UpdateStatusForCancel(GatePass_ID, User_To);
        }

        public Result GetLastApproval(long GatePass_ID)
        {
            return GPDO.GetLastApproval(GatePass_ID);
        }

        public Result DualApprovalCheck(string GatePass_ID, int Approval_Sequence, int Branch_Id, int Employee_ID)
        {
            return GPDO.DualApprovalCheck(GatePass_ID, Approval_Sequence, Branch_Id, Employee_ID);
        }

        public Result MarkApprovals(long transactionID, string requiredType, string userID, int FormID, int Activity_Type_ID, int sentTo, string sentComments, int RoutingReason, string Approval1, string Approval2, string Approval3, string Approval4, string Approval5, string Approval6, string Approval7, string Approval8, string Approval9, string Approval10, bool IsLastApproval, string ApprovarList)
        {
            return GPDO.MarkApprovals(transactionID, requiredType, userID, FormID, Activity_Type_ID, sentTo, sentComments, RoutingReason, Approval1, _approval1Date, Approval2, _approval2Date, Approval3, _approval3Date, Approval4, _approval4Date, Approval5, _approval5Date, Approval6, _approval6Date, Approval7, _approval7Date, Approval8, _approval8Date, Approval9, _approval9Date, Approval10, _approval10Date, IsLastApproval, ApprovarList);
        }

        public Result InsertRecord(string userID, string transactionID, int formID, int activityType, int sentTo, string sentComments, string sentToType, int RoutingReason)
        {
            return GPDO.InsertRecord(userID, transactionID, formID, activityType, sentTo, sentComments, sentToType, RoutingReason);
        }

        public Result SentBackToInitiator(long MRRID, string User_To, string sentTo, string sentComments, string sentType)
        {
            return GPDO.SentBackToInitiator(MRRID, User_To, sentTo, sentComments, sentType);
        }


        #region Gate Pass Report

        public Result GetStartUpDataGatePassReport(string UserId)
        {
            return GPDO.GetStartUpDataGatePassReport(UserId);
        }

        public Result GetPropertySuppliersGatePassReport(string Required_Type, string User_ID)
        {
            return GPDO.GetPropertySuppliersGatePassReport(Required_Type, User_ID);
        }

        public Result GetGatePassAutoBind(string Required_Type, int Property_ID)
        {
            return GPDO.GetGatePassAutoBind(Required_Type, Property_ID);
        }

        public Result GetGatePassReportData(int Form_ID, int Property_ID, string GatePassID, string Department_ID, string Issue_Type, string Issue_To, string Item_ID, string From_Date, string To_Date, int Start_Row_Index, int ShowArticles, string Closed, string Reason_ID, string Status, string Returnable, string PendingAction, string LastApproved, string ExpectedReturnDate, string ExpectedReturnToDate)
        {
            return GPDO.GetGatePassReportData(Form_ID, Property_ID, GatePassID, Department_ID, Issue_Type, Issue_To, Item_ID, From_Date, To_Date, Start_Row_Index, ShowArticles, Closed, Reason_ID, Status, Returnable, PendingAction, LastApproved, ExpectedReturnDate, ExpectedReturnToDate);
        }

        public Result GetGatePassReportDataExcel(int Form_ID, int Property_ID, string GatePassID, string Department_ID, string Issue_Type, string Issue_To, string Item_ID, string From_Date, string To_Date, int ShowArticles, string Closed, string Reason_ID, string Status, string Returnable, string PendingAction, string LastApproved, string ExpectedReturnDate, string ExpectedReturnToDate)
        {
            return GPDO.GetGatePassReportDataExcel(Form_ID, Property_ID, GatePassID, Department_ID, Issue_Type, Issue_To, Item_ID, From_Date, To_Date, ShowArticles, Closed, Reason_ID, Status, Returnable, PendingAction, LastApproved, ExpectedReturnDate, ExpectedReturnToDate);
        }

        public Result GetGPReasonMasterData(int Property_ID, string Issue_Type, string Gatepass_Reason = "", int Active = -1)
        {
            return GPDO.GetGPReasonMasterData(Property_ID, Issue_Type, Gatepass_Reason, Active);
        }

        public Result GetUserData(string userId)
        {
            return GPDO.GetUserData(userId);
        }

        #endregion
    }
}
