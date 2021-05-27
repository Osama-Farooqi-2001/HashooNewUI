using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class EmployeeShiftReportDO
    {
        private Entities datacontext;
        public EmployeeShiftReportDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            datacontext = new Entities(modConn.GetConnectionString);
        }
        public object GetEmployeesFilterByDept(long DeptID, long branchID, string groupLevel, long empID, long ShiftID, long empStatus, string active)
        {
            var employees = (from employeePersonal in datacontext.EmployeePersonalMasters
                             join employeeCompany in datacontext.SetupEmployeeCompanyMasters on employeePersonal.EmployeeID equals employeeCompany.EmployeeID
                             join deptDetail in datacontext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                             join dept in datacontext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID
                             join branch in datacontext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID
                             join employeeStatus in datacontext.EmploymentStatusMasters on employeeCompany.EmploymentStatusID equals employeeStatus.EmploymentStatusID into temp8
                             from employeeStatus in temp8.DefaultIfEmpty()
                             join ShiftEmp in datacontext.HRSetupShiftEmployeeDetails on employeeCompany.EmployeeID equals ShiftEmp.Employee_ID into temp9
                             from ShiftEmp in temp9.DefaultIfEmpty()
                             join Shift in datacontext.HRSetupShiftMasters on ShiftEmp.Shift_ID equals Shift.Shift_ID into temp10
                             from Shift in temp10.DefaultIfEmpty()
                             where dept.DepartmentID == ((DeptID == 0) ? dept.DepartmentID : DeptID)
                             && branch.BranchID == ((branchID == 0) ? branch.BranchID : branchID)
                             && employeeCompany.GroupLevel == ((groupLevel == "0") ? employeeCompany.GroupLevel : groupLevel)
                             && employeeCompany.EmployeeID == ((empID == 0) ? employeeCompany.EmployeeID : empID)
                             && Shift.Shift_ID == ((ShiftID == 0) ? Shift.Shift_ID : ShiftID)

                             && employeeCompany.EffectiveDate == (from employeeCompany1 in datacontext.SetupEmployeeCompanyMasters
                                                                  where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                                  select employeeCompany1.EffectiveDate).Max()

                             && ShiftEmp.Effective_Date == (from shiftd in datacontext.HRSetupShiftEmployeeDetails
                                                            where shiftd.Employee_ID == employeeCompany.EmployeeID
                                                            select shiftd.Effective_Date).Max()

                             && employeeStatus.EmploymentStatusID == ((empStatus == 0) ? employeeStatus.EmploymentStatusID : empStatus)
                             && employeePersonal.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             orderby employeePersonal.FirstName + employeePersonal.LastName
                             select new
                             {
                                 employeePersonal.EmployeeID,
                                 EmployeeName = employeePersonal.FirstName + (employeePersonal.MiddleName == null ? (" " + employeePersonal.LastName) : (" " + employeePersonal.MiddleName + " ") + employeePersonal.LastName),
                                 Dept = dept.Name + " - " + branch.Branch_Name,
                                 employeeCompany.Designation,
                                 employeeCompany.GroupLevel,
                                 Shift.Shift_Name,
                                 employeeStatus.EmploymentStatusName,
                                 ShiftEmp.Effective_Date,
                                 employeePersonal.IsActive
                             });
            switch (active)
            {
                case "Y":
                    employees = employees.Where(e => e.IsActive == true);
                    break;
                case "N":
                    employees = employees.Where(e => e.IsActive == false);
                    break;
            }
            return employees
                   .ToList();
        }
    }
}
