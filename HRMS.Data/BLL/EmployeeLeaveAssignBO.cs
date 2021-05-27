using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class EmployeeLeaveAssignBO
    {
        EmployeeLeaveAssignDO LeaveAssignDLL = new EmployeeLeaveAssignDO(Connections.HUMAN_RESOURCE);
        public object GetDepartmentMaster()
        {
            return LeaveAssignDLL.GetDepartmentMaster();
        }

        public object GetEmployeesFilterByDeptAssigned(long DeptID, long branchID, string groupLevel, long empID, long empStatusID)
        {
            return LeaveAssignDLL.GetEmployeesFilterByDeptAssigned(DeptID, branchID, groupLevel, empID, empStatusID);
        }
        public object GetEmployeesFilterByDeptUnassigned(long DeptID, long branchID, string groupLevel, long empID, long empStatusID)
        {
            return LeaveAssignDLL.GetEmployeesFilterByDeptUnassigned(DeptID, branchID, groupLevel, empID, empStatusID);
        }


        public long InsertEmployeeInShift(List<SetupLeaveEmployeeDetail> ShiftEmployeeRecord)
        {
            return LeaveAssignDLL.InsertEmployeeLeave(ShiftEmployeeRecord);
        }
        public object GetEmployeesFilterByEffectiveDate(string EffectiveDate, long leaveId)
        {
            return LeaveAssignDLL.GetEmployeesFilterByEffectiveDate(EffectiveDate, leaveId);
        }
        public object GetAssignLeaveDates(long leaveId)
        {
            return LeaveAssignDLL.GetAssignLeavesDates(leaveId);
        }
        public object GetEmploymentLevel()
        {
            return LeaveAssignDLL.GetEmploymentLevel();
        }
        public object GetBranchesFilterByDept()
        {
            return LeaveAssignDLL.GetBranchesFilterByDept();
        }
        public long checkEmployeeInShift(long empID, string EffectiveDate)
        {
            return LeaveAssignDLL.checkEmployeeInLeave(empID, EffectiveDate);
        }
        public long GetEmployeeIDByName(string name)
        {
            return LeaveAssignDLL.GetEmployeeIDByName(name);
        }
        public object GetLeaves()
        {
            return LeaveAssignDLL.GetLeaves();
        }
        public long DeleteEmployeeFromLeave(List<long> leaveIdsToRemove)
        {
            return LeaveAssignDLL.DeleteEmployeeFromLeaves(leaveIdsToRemove);
        }
    }
}
