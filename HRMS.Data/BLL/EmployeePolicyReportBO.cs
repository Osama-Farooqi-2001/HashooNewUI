using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class EmployeePolicyReportBO
    {
        EmployeePolicyReportDO EmpCompBll = new EmployeePolicyReportDO(Connections.HUMAN_RESOURCE);
        public IEnumerable<vEmployeePolicy> GetEmployeesFilterByDept(long DeptID, long branchID, string grouplevel, long empID, long empStatus)
        {
            return EmpCompBll.GetEmployeesFilterByDept(DeptID, branchID, grouplevel, empID, empStatus);
        }
    }
}
