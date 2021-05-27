using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class EmployeePersonalReportBO
    {
        EmployeePersonalReportDO EmpBll = new EmployeePersonalReportDO(Connections.HUMAN_RESOURCE);
        public object GetEmployeesFilterByDept(long DeptID, long branchID, string groupLevel, long empID, long empStatus, string active)
        {
            return EmpBll.GetEmployeesFilterByDept(DeptID, branchID, groupLevel, empID, empStatus, active);
        }
        public object GetQualification(long EmpID, long CompID)
        {
            return EmpBll.GetQualification(EmpID, CompID);
        }
        public object GetExperience(long EmpID, long CompID)
        {
            return EmpBll.GetExperience(EmpID, CompID);
        }
    }
}
