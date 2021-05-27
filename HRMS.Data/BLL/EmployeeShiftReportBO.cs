using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class EmployeeShiftReportBO
    {
        EmployeeShiftReportDO ShiftReport = new EmployeeShiftReportDO(Connections.HUMAN_RESOURCE);
        public object GetEmployeesFilterByDept(long DeptID, long branchID, string groupLevel, long empID, long ShiftID, long empStatus, string active)
        {
            return ShiftReport.GetEmployeesFilterByDept(DeptID, branchID, groupLevel, empID, ShiftID, empStatus, active);
        }
    }
}
