using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class EmployeeOvertimeBO
    {
        EmployeeOvertimeDO OvertimeAssignDLL = new EmployeeOvertimeDO(Connections.HUMAN_RESOURCE);
        public object GetDepartmentMaster()
        {
            return OvertimeAssignDLL.GetDepartmentMaster();
        }
        public object GetEmployeesFilterByDeptAssigned(long DeptID, long branchID, string groupLevel, long empID)
        {
            return OvertimeAssignDLL.GetEmployeesFilterByDeptAssigned(DeptID, branchID, groupLevel, empID);
        }
        public object GetEmployeesFilterByDeptUnassigned(long DeptID, long branchID, string groupLevel, long empID)
        {
            return OvertimeAssignDLL.GetEmployeesFilterByDeptUnassigned(DeptID, branchID, groupLevel, empID);
        }
        public long InsertEmployeeInShift(List<SetupOvertimeEmployeeDetail> ShiftEmployeeRecord)
        {
            return OvertimeAssignDLL.InsertEmployeeOvertime(ShiftEmployeeRecord);
        }
        public object GetEmployeesFilterByEffectiveDate(string EffectiveDate,long leaveId)
        {
            return OvertimeAssignDLL.GetEmployeesFilterByEffectiveDate(EffectiveDate, leaveId);
        }
        public object GetAssignLeaveDates(long leaveId)
        {
            return OvertimeAssignDLL.GetAssignOvertimeDates(leaveId);
        }
        public object GetEmploymentLevel()
        {
            return OvertimeAssignDLL.GetEmploymentLevel();
        }
        public object GetBranchesFilterByDept()
        {
            return OvertimeAssignDLL.GetBranchesFilterByDept();
        }
        public long checkEmployeeInShift(long empID, string EffectiveDate)
        {
            return OvertimeAssignDLL.checkEmployeeInOvertime(empID, EffectiveDate);
        }
        public long GetEmployeeIDByName(string name)
        {
            return OvertimeAssignDLL.GetEmployeeIDByName(name);
        }
        public object GetLeaves()
        {
            return OvertimeAssignDLL.GetOvertime();
        }
        public long DeleteEmployeeFromLeave(List<long> leaveIdsToRemove)
        {
            return OvertimeAssignDLL.DeleteEmployeeFromOvertime(leaveIdsToRemove);
        }
    }
}
