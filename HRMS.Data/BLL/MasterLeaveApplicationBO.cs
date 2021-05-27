using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterLeaveApplicationBO
    {
        MasterLeaveApplicationDO LeaveApplicationDLL = new MasterLeaveApplicationDO(Connections.HUMAN_RESOURCE);
        //public long InsertLeaveApplication(LeaveApplicationMaster LeaveApplication)
        //{
        //    return LeaveApplicationDLL.InsertLeaveApplication(LeaveApplication);
        //}
        public string GetLeaveApplicationSentTo(string TransactionID)
        {
            return LeaveApplicationDLL.GetLeaveApplicationSentTo(TransactionID);
        }
        public long InsertHRsystemActivity(HR_SYSTEM_ACTIVITIES_MASTER HRsystemActivity)
        {
            return LeaveApplicationDLL.InsertHRsystemActivity(HRsystemActivity);
        }
        public LeaveApplicationMaster GetLeaveApplicationByTransactionID(string TransactionID)
        {
            return LeaveApplicationDLL.GetLeaveApplicationByTransactionID(TransactionID);
        }
        public object GetSystemActvityLeave(string TransactionID)
        {
            return LeaveApplicationDLL.GetSystemActvityLeave(TransactionID);
        }
        public string InsertLeaveApplication(LeaveApplicationMaster LeaveApplication, string empIDs, string timeIn, string timeOut)
        {
            return LeaveApplicationDLL.InsertLeaveApplication(LeaveApplication, empIDs, timeIn, timeOut);
        }
        public long UpdateLeaveApplication(LeaveApplicationMaster LeaveApplication)
        {
            return LeaveApplicationDLL.UpdateLeaveApplication(LeaveApplication);
        }
        public object GetLeaveApplication(string userid, string status, int leavestatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, long? leavetype, int? leavestatusmaster, long? empployeeid, int startRowIndex, int maximumRows)
        {
            return LeaveApplicationDLL.GetLeaveApplication(userid, status, leavestatus, dateFrom, dateTo, transactionid, leavetype, leavestatusmaster, empployeeid, startRowIndex, maximumRows);
        }
        public int CountLeaveApplication(string userid, string status, int leavestatus, DateTime? dateFrom, DateTime? dateTo, string transactionid, long? leavetype, int? leavestatusmaster, long? empployeeid, int startRowIndex, int maximumRows)
        {
            return LeaveApplicationDLL.CountLeaveApplication(userid, status, leavestatus, dateFrom, dateTo, transactionid, leavetype, leavestatusmaster, empployeeid, startRowIndex, maximumRows);
        }
        public LeaveApplicationMaster GetLeaveApplicationByID(long LeaveApplicationID)
        {
            return LeaveApplicationDLL.GetLeaveApplicationByID(LeaveApplicationID);
        }
        public object GetLeaveStatus()
        {
            return LeaveApplicationDLL.GetLeaveStatus();
        }
        public string GetLeaveStatusByID(int LeaveStatusID)
        {
            return LeaveApplicationDLL.GetLeaveStatusByID(LeaveStatusID);
        }
        ////////////////////////////////////////////////////////////////////////////////Detail
        public long InsertLeaveApplicationDetail(LeaveApplicationDetail LeaveApplicationDetail)
        {
            return LeaveApplicationDLL.InsertLeaveApplicationDetail(LeaveApplicationDetail);
        }
        public object GetLeaveApplicationDetail(long LeaveEnCashMasterID)
        {
            return LeaveApplicationDLL.GetLeaveApplicationDetail(LeaveEnCashMasterID);
        }
        public LeaveApplicationDetail GetLeaveApplicationDetailByID(long LeaveApplicationDetailByID)
        {
            return LeaveApplicationDLL.GetLeaveApplicationDetailByID(LeaveApplicationDetailByID);
        }
        public long UpdateLeaveApplicationDetail(LeaveApplicationDetail LeaveApplicationDetail)
        {
            return LeaveApplicationDLL.UpdateLeaveApplicationDetail(LeaveApplicationDetail);
        }
        public object GetTransactionIDs()
        {
            return LeaveApplicationDLL.GetTransactionIDs();
        }
        public object GetLeaveType()
        {
            return LeaveApplicationDLL.GetLeaveType();
        }
        public HRSetupLeaveEntitleDetail GetEntitledLeaveCount(long employeeId, long leaveType, DateTime applyDates)
        {
            return LeaveApplicationDLL.GetEntitledLeaveCount(employeeId, leaveType, applyDates);
        }
        public string GetLeavesCountByEmployeeID(LeaveApplicationMaster LeaveAppMaster)
        {
            return LeaveApplicationDLL.GetLeavesCountByEmployeeID(LeaveAppMaster);
        }
        public object DeleteLeaveDetail(long Id)
        {
            return LeaveApplicationDLL.DeleteLeaveDetail(Id);
        }
        public string GetEmployeeDeptByEmpId(long EmpId)
        {
            return LeaveApplicationDLL.GetEmployeeDeptByEmpId(EmpId);

        }

        //DETAIL AND MULTIPLE ADD EMPLOYEE
        public IEnumerable<HR_Leave_Application_Emp_Detail> GetDetailByTransactionID(string TransactionID)
        {
            return LeaveApplicationDLL.GetDetailByTransactionID(TransactionID);
        }
        public IEnumerable<HR_Leave_Application_Emp_Detail> GetDetailByMasterId(long LeaveAppID)
        {
            return LeaveApplicationDLL.GetDetailByMasterId(LeaveAppID);
        }
        public long InsertLeaveEmpDetail(HR_Leave_Application_Emp_Detail empTrainingRequestDetail)
        {
            return LeaveApplicationDLL.InsertLeaveEmpDetail(empTrainingRequestDetail);
        }
        public long UpdateLeaveEmpDetail(HR_Leave_Application_Emp_Detail empTrainingRequestDetail)
        {
            return LeaveApplicationDLL.UpdateLeaveEmpDetail(empTrainingRequestDetail);
        }
        public HR_Leave_Application_Emp_Detail GetLeaveEmpDetailByID(long tDetailID)
        {
            return LeaveApplicationDLL.GetLeaveEmpDetailByID(tDetailID);
        }
        public string GetEmployeeNameByEmpId(long EmpId)
        {
            return LeaveApplicationDLL.GetEmployeeNameByEmpId(EmpId);
        }
        public string GetEmpDeptByEmpId(long EmpId)
        {
            return LeaveApplicationDLL.GetEmpDeptByEmpId(EmpId);
        }
        public object DeleteLeaveEmpDetail(long Id)
        {
            return LeaveApplicationDLL.DeleteLeaveEmpDetail(Id);
        }
        public long InsertHRLeaveEmployeeOtherDetail(HR_Setup_Leave_Employee_Other_Detail HRLeaveEmployeeOtherDetail)
        {
            return LeaveApplicationDLL.InsertHRLeaveEmployeeOtherDetail(HRLeaveEmployeeOtherDetail);
        }
        public string GetStatusByStatusID(int statusID)
        {
            return LeaveApplicationDLL.GetStatusByStatusID(statusID);
        }
        public string UpdateLeaveApplicationOtherDetailStatus(long? LeaveApplicationID, int status)
        {
            return LeaveApplicationDLL.UpdateLeaveApplicationOtherDetailStatus(LeaveApplicationID, status);
        }
        public LeaveApplicationDetail GetLPdetailByID(long LPDetailID)
        {
            return LeaveApplicationDLL.GetLPdetailByID(LPDetailID);
        }
        public IEnumerable<LeaveApplicationDetail> GetWorkOnHildayDetail(long workOnHolidayId)
        {
            return LeaveApplicationDLL.GetWorkOnHildayDetail(workOnHolidayId);
        }
    }
}
