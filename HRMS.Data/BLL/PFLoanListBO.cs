using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class PFLoanListBO
    {
        PFLoanListDO LeaveApplicationDLL = new PFLoanListDO(Connections.HUMAN_RESOURCE);
        ////public long InsertLeaveApplication(LeaveApplicationMaster LeaveApplication)
        ////{
        ////    return LeaveApplicationDLL.InsertLeaveApplication(LeaveApplication);
        ////}
        //public string GetLeaveApplicationSentTo(string TransactionID)
        //{
        //    return LeaveApplicationDLL.GetLeaveApplicationSentTo(TransactionID);
        //}
        //public long InsertHRsystemActivity(HR_SYSTEM_ACTIVITIES_MASTER HRsystemActivity)
        //{
        //    return LeaveApplicationDLL.InsertHRsystemActivity(HRsystemActivity);
        //}
        //public LeaveApplicationMaster GetLeaveApplicationByTransactionID(string TransactionID)
        //{
        //    return LeaveApplicationDLL.GetLeaveApplicationByTransactionID(TransactionID);
        //}
        //public object GetSystemActvityLeave(string TransactionID)
        //{
        //    return LeaveApplicationDLL.GetSystemActvityLeave(TransactionID);
        //}
        //public string InsertLeaveApplication(LeaveApplicationMaster LeaveApplication)
        //{
        //    return LeaveApplicationDLL.InsertLeaveApplication(LeaveApplication);
        //}       
        //public long UpdateLeaveApplication(LeaveApplicationMaster LeaveApplication)
        //{
        //    return LeaveApplicationDLL.UpdateLeaveApplication(LeaveApplication);
        //}
        public object GetLoanApplication(string userid, string status, int leavestatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, long? leavetype, int? leavestatusmaster, long? empployeeid, int startRowIndex, int maximumRows)
        {
            return LeaveApplicationDLL.GetLoanApplication(userid, status, leavestatus, dateFrom, dateTo, transactionid, leavetype, leavestatusmaster, empployeeid, startRowIndex, maximumRows);
        }
        public int CountLoanApplication(string userid, string status, int leavestatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, long? leavetype, int? leavestatusmaster, long? empployeeid, int startRowIndex, int maximumRows)
        {
            return LeaveApplicationDLL.CountLoanApplication(userid, status, leavestatus, dateFrom, dateTo, transactionid, leavetype, leavestatusmaster, empployeeid, startRowIndex, maximumRows);
        }
        //public LeaveApplicationMaster GetLeaveApplicationByID(long LeaveApplicationID)
        //{
        //    return LeaveApplicationDLL.GetLeaveApplicationByID(LeaveApplicationID);
        //}
        public object GetLeaveStatus()
        {
            return LeaveApplicationDLL.GetLeaveStatus();
        }
        //public string GetLeaveStatusByID(int LeaveStatusID)
        //{
        //    return LeaveApplicationDLL.GetLeaveStatusByID(LeaveStatusID);
        //}
        //////////////////////////////////////////////////////////////////////////////////Detail
        //public long InsertLeaveApplicationDetail(LeaveApplicationDetail LeaveApplicationDetail)
        //{
        //    return LeaveApplicationDLL.InsertLeaveApplicationDetail(LeaveApplicationDetail);
        //}
        //public object GetLeaveApplicationDetail(long LeaveEnCashMasterID)
        //{
        //    return LeaveApplicationDLL.GetLeaveApplicationDetail(LeaveEnCashMasterID);
        //}
        //public LeaveApplicationDetail GetLeaveApplicationDetailByID(long LeaveApplicationDetailByID)
        //{
        //    return LeaveApplicationDLL.GetLeaveApplicationDetailByID(LeaveApplicationDetailByID);
        //}
        //public long UpdateLeaveApplicationDetail(LeaveApplicationDetail LeaveApplicationDetail)
        //{
        //    return LeaveApplicationDLL.UpdateLeaveApplicationDetail(LeaveApplicationDetail);
        //}
        //public object GetTransactionIDs()
        //{
        //    return LeaveApplicationDLL.GetTransactionIDs();
        //}
        //public object GetLeaveType()
        //{
        //    return LeaveApplicationDLL.GetLeaveType();
        //}
        //public HRSetupLeaveEntitleDetail GetEntitledLeaveCount(long employeeId, long leaveType, DateTime applyDates)
        //{
        //    return LeaveApplicationDLL.GetEntitledLeaveCount(employeeId, leaveType, applyDates);
        //}
        //public long GetLeavesCountByEmployeeID(LeaveApplicationMaster LeaveAppMaster)
        //{
        //    return LeaveApplicationDLL.GetLeavesCountByEmployeeID(LeaveAppMaster);
        //}
        //public object DeleteLeaveDetail(long Id)
        //{
        //    return LeaveApplicationDLL.DeleteLeaveDetail(Id);
        //}
        
        public string GetStatusByStatusID(int statusID)
        {
            return LeaveApplicationDLL.GetStatusByStatusID(statusID);
        }
    }
}
