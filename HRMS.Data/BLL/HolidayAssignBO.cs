using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class HolidayAssignBO
    {
        HolidayAssignDO HolidayAssignDLL = new HolidayAssignDO(Connections.HUMAN_RESOURCE);
        public object GetDepartmentMaster()
        {
            return HolidayAssignDLL.GetDepartmentMaster();
        }
        public object GetEmployeesFilterByDeptAssigned(long DeptID, long branchID, string groupLevel, long empID)
        {
            return HolidayAssignDLL.GetEmployeesFilterByDeptAssigned(DeptID, branchID, groupLevel, empID);
        }
        public object GetEmployeesFilterByDeptUnassigned(long DeptID, long branchID, string groupLevel, long empID)
        {
            return HolidayAssignDLL.GetEmployeesFilterByDeptUnassigned(DeptID, branchID, groupLevel, empID);
        }
        public long InsertEmployeeInHoliday(List<HR_Setup_Holiday_Employee_Detail> HolidayEmployeeRecord)
        {
            return HolidayAssignDLL.InsertEmployeeInHoliday(HolidayEmployeeRecord);
        }
        public object GetEmployeesFilterByEffectiveDate(string EffectiveDate, long HolidayId)
        {
            return HolidayAssignDLL.GetEmployeesFilterByEffectiveDate(EffectiveDate, HolidayId);
        }
        public object GetAssignLatePenaltyDates(long HolidayId)
        {
            return HolidayAssignDLL.GetAssignHolidayDates(HolidayId);
        }
        public object GetEmploymentLevel()
        {
            return HolidayAssignDLL.GetEmploymentLevel();
        }
        public object GetBranchesFilterByDept()
        {
            return HolidayAssignDLL.GetBranchesFilterByDept();
        }
        public long checkEmployeeInShift(long empID, string EffectiveDate)
        {
            return HolidayAssignDLL.checkEmployeeInPenalty(empID, EffectiveDate);
        }
        public long GetEmployeeIDByName(string name)
        {
            return HolidayAssignDLL.GetEmployeeIDByName(name);
        }
        public object GetLatePenalty()
        {
            return HolidayAssignDLL.GetLatePenalty();
        }
        public long DeleteEmployeeFromLatePenalty(List<long> latePenaltyIdsToRemove)
        {
            return HolidayAssignDLL.DeleteEmployeeFromHoliday(latePenaltyIdsToRemove);
        }
    }
}
