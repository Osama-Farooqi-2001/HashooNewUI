using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class ShiftBO
    {
        ShiftDO shiftDO = new ShiftDO(Connections.HUMAN_RESOURCE);
        public object GetDepartmentMaster()
        {
            return shiftDO.GetDepartmentMaster();
        }
        public object GetShiftReport()
        {
            return shiftDO.GetShiftReport();
        }
        public object GetShift(long shiftID)
        {
            return shiftDO.GetShift(shiftID);
        }

        public object GetEmployeesFilterByDeptAssigned(long DeptID, long branchID, string groupLevel, long empID)
        {
            return shiftDO.GetEmployeesFilterByDeptAssigned(DeptID, branchID, groupLevel, empID);
        }
        public object GetEmployeesFilterByDeptUnassigned(long DeptID, long branchID, string groupLevel, long empID)
        {
            return shiftDO.GetEmployeesFilterByDeptUnassigned(DeptID, branchID, groupLevel, empID);
        }

        public long InsertEmployeeInShift(List<HRSetupShiftEmployeeDetails> ShiftEmployeeRecord)
        {
            return shiftDO.InsertEmployeeInShift(ShiftEmployeeRecord);
        }
        public object GetAssignShiftDates(long shiftID)
        {
            return shiftDO.GetAssignShiftDates(shiftID);
        }
        public object GetEmployeesFilterByEffectiveDate(string EffectiveDate, long shiftID)
        {
            return shiftDO.GetEmployeesFilterByEffectiveDate(EffectiveDate, shiftID);
        }
        public object GetEmploymentLevel()
          {
              return shiftDO.GetEmploymentLevel();
          }
        public object GetBranchesFilterByDept()
          {
              return shiftDO.GetBranchesFilterByDept();
          }
        public long checkEmployeeInShift(long empID, string effectiveDate)
          {
              return shiftDO.checkEmployeeInShift(empID, effectiveDate);
          }
        public long DeleteEmployeeFromShift(List<long> shiftIdsToRemove)
        {
            return shiftDO.DeleteEmployeeFromShift(shiftIdsToRemove);
        }
        public long GetEmployeeIDByName(string name)
        {
            return shiftDO.GetEmployeeIDByName(name);
        }
    }
}
