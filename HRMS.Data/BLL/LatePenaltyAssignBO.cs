using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class LatePenaltyAssignBO
    {
        LatePenaltyAssignDO PenaltyAssignDLL = new LatePenaltyAssignDO(Connections.HUMAN_RESOURCE);
        public object GetDepartmentMaster()
        {
            return PenaltyAssignDLL.GetDepartmentMaster();
        }

        public object GetEmployeesFilterByDeptAssigned(long DeptID, long branchID, string groupLevel, long empID)
        {
            return PenaltyAssignDLL.GetEmployeesFilterByDeptAssigned(DeptID, branchID, groupLevel, empID);
        }
        public object GetEmployeesFilterByDeptUnassigned(long DeptID, long branchID, string groupLevel, long empID)
        {
            return PenaltyAssignDLL.GetEmployeesFilterByDeptUnassigned(DeptID, branchID, groupLevel, empID);
        }
        public long InsertEmployeeInShift(List<SetupLatePenaltyEmpDetail> ShiftEmployeeRecord)
        {
            return PenaltyAssignDLL.InsertEmployeeLatePanelty(ShiftEmployeeRecord);
        }
        public object GetEmployeesFilterByEffectiveDate(string EffectiveDate,long LatePenaltyID)
        {
            return PenaltyAssignDLL.GetEmployeesFilterByEffectiveDate(EffectiveDate, LatePenaltyID);
        }
        public object GetAssignLatePenaltyDates(long LatePenaltyID)
        {
            return PenaltyAssignDLL.GetAssignLatePenaltyDates(LatePenaltyID);
        }
        public object GetEmploymentLevel()
        {
            return PenaltyAssignDLL.GetEmploymentLevel();
        }
        public object GetBranchesFilterByDept()
        {
            return PenaltyAssignDLL.GetBranchesFilterByDept();
        }
        public long checkEmployeeInShift(long empID, string EffectiveDate)
        {
            return PenaltyAssignDLL.checkEmployeeInPenalty(empID, EffectiveDate);
        }
        public long GetEmployeeIDByName(string name)
        {
            return PenaltyAssignDLL.GetEmployeeIDByName(name);
        }
        public object GetLatePenalty()
        {
            return PenaltyAssignDLL.GetLatePenalty();
        }
        public long DeleteEmployeeFromLatePenalty(List<long> latePenaltyIdsToRemove)
        {
            return PenaltyAssignDLL.DeleteEmployeeFromLatePenalty(latePenaltyIdsToRemove);
        }
    }
}
