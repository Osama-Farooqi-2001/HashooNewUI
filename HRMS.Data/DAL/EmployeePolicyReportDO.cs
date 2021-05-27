using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using System.Globalization;

namespace HRMS.Data.DLL
{
    public class EmployeePolicyReportDO
    {
        private Entities datacontext;
        public EmployeePolicyReportDO(string connectionstring)
        {
            ModelConnection modalcon = new ModelConnection(connectionstring);
            datacontext = new Entities(modalcon.GetConnectionString);
        }
        public IEnumerable<vEmployeePolicy> GetEmployeesFilterByDept(long DeptID, long branchID, string grouplevel, long empID, long empStatus)
        {
            IEnumerable<vEmployeePolicy> employees = from emp in datacontext.vEmployeePolicies
                                                     where emp.Department_ID == ((DeptID == 0) ? emp.Department_ID : DeptID)
                                                     && emp.Branch_ID == ((branchID == 0) ? emp.Branch_ID : branchID)
                                                     && emp.Group_Level == ((grouplevel == "0") ? emp.Group_Level : grouplevel)
                                                     && emp.Employee_ID == ((empID == 0) ? emp.Employee_ID : empID)
                                                     && emp.Employment_Status_ID == ((empStatus == 0) ? emp.Employment_Status_ID : empStatus)
                                                     && emp.IsActive == true
                                                     select emp;
            return employees
                .ToList();                                                  
        }
    }
}
