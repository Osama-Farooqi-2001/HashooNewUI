using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class EmployeeCompanyReportBO
    {
        EmployeeCompanyReportDO EmpCompBll = new EmployeeCompanyReportDO(Connections.HUMAN_RESOURCE);
        public object GetEmployeesFilterByDept(long DeptID, long branchID, string grouplevel, long empID, long empStatus, string active, bool coworker)
        {
            return EmpCompBll.GetEmployeesFilterByDept(DeptID, branchID, grouplevel, empID, empStatus, active, coworker);
        }
        public object GetJobDescriptionByEmployeeId(long employeeId)
        {
            return EmpCompBll.GetJobDescriptionByEmployeeId(employeeId);
        }
        public object GetFunctionalGoalByEmployeeId(long employeeId)
        {
            return EmpCompBll.GetFunctionalGoalByEmployeeId(employeeId);
        }
    }
}
