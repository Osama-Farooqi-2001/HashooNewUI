using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;
using System.Globalization;

namespace HRMS.Data.DLL
{
    public class EmployeeCompanyReportDO
    {
        private Entities datacontext;
        public EmployeeCompanyReportDO(string connectionstring)
        {
            ModelConnection modalcon = new ModelConnection(connectionstring);
            datacontext = new Entities(modalcon.GetConnectionString);
        }
        public object GetEmployeesFilterByDept(long DeptID, long branchID, string grouplevel, long empID, long empStatus, string active, bool coworker)
        {
            var employees = (from employeePersonal in datacontext.EmployeePersonalMasters
                             join employeeCompany in datacontext.SetupEmployeeCompanyMasters on employeePersonal.EmployeeID equals employeeCompany.EmployeeID
                             join deptDetail in datacontext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                             join dept in datacontext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID
                             join branch in datacontext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID

                             join EmpStatus in datacontext.EmploymentStatusMasters on employeeCompany.EmploymentStatusID equals EmpStatus.EmploymentStatusID into temp8
                             from EmpStatus in temp8.DefaultIfEmpty()
                             where employeeCompany.EmploymentStatusID == ((empStatus == 0) ? employeeCompany.EmploymentStatusID : empStatus)
                             && dept.DepartmentID == ((DeptID == 0) ? dept.DepartmentID : DeptID)
                             && branch.BranchID == ((branchID == 0) ? branch.BranchID : branchID)
                             && employeeCompany.GroupLevel == ((grouplevel == "0") ? employeeCompany.GroupLevel : grouplevel)
                             && employeeCompany.EmployeeID == ((empID == 0) ? employeeCompany.EmployeeID : empID)
                             && employeeCompany.EffectiveDate == (from employeeCompany1 in datacontext.SetupEmployeeCompanyMasters
                                                                  where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                                  select employeeCompany1.EffectiveDate).Max()
                             && employeePersonal.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             orderby employeePersonal.FirstName + employeePersonal.LastName
                             select new
                             {
                                 employeeCompany.EmployeeID,
                                 EmployeeName = employeePersonal.FirstName + (employeePersonal.MiddleName == null ? (" " + employeePersonal.LastName) : (" " + employeePersonal.MiddleName + " ") + employeePersonal.LastName),
                                 employeeCompany.EffectiveDate,
                                 employeeCompany.GrossSalaryAmount,
                                 employeeCompany.Designation,
                                 Department = dept.Name,
                                 branch.Branch_Name,
                                 employeeCompany.GroupLevel,
                                 EmpStatus.EmploymentStatusName,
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

            var coworkers = (from employeePersonal in datacontext.EmployeePersonalMasters
                             join employeeCompany in datacontext.SetupEmployeeCompanyMasters on employeePersonal.EmployeeID equals employeeCompany.EmployeeID
                             join deptDetail in datacontext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                             join dept in datacontext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID
                             join branch in datacontext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID
                             join EmpStatus in datacontext.EmploymentStatusMasters on employeeCompany.EmploymentStatusID equals EmpStatus.EmploymentStatusID into temp8
                             from EmpStatus in temp8.DefaultIfEmpty()
                             where
                             employeeCompany.EmploymentStatusID == ((empStatus == 0) ? employeeCompany.EmploymentStatusID : empStatus)
                             && dept.DepartmentID == ((DeptID == 0) ? dept.DepartmentID : DeptID)
                             && branch.BranchID == ((branchID == 0) ? branch.BranchID : branchID)
                                 //&& employeeCompany.GroupLevel == ((grouplevel == "0") ? employeeCompany.GroupLevel : grouplevel)
                             && employeeCompany.EffectiveDate == (from employeeCompany1 in datacontext.SetupEmployeeCompanyMasters
                                                                  where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                                  select employeeCompany1.EffectiveDate).Max()
                             && employeePersonal.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             && (from s in datacontext.SetupEmployeeSupervisorDetails
                                 join j in datacontext.SetupEmployeeSupervisorMasters on s.EmployeeSupervisorMasterID equals j.EmployeeSupervisorMasterID
                                 where s.ReportToEmployee_ID == empID
                                 && j.EffectiveDate == (from maxEffectiveDateBySupervisor in datacontext.SetupEmployeeSupervisorMasters
                                                        where maxEffectiveDateBySupervisor.EmployeeID == j.EmployeeID
                                                        select maxEffectiveDateBySupervisor.EffectiveDate).Max()
                                 select j.EmployeeID).Contains(employeeCompany.EmployeeID)
                             orderby employeePersonal.FirstName + employeePersonal.LastName
                             select new
                             {
                                 employeeCompany.EmployeeID,
                                 EmployeeName = employeePersonal.FirstName + (employeePersonal.MiddleName == null ? (" " + employeePersonal.LastName) : (" " + employeePersonal.MiddleName + " ") + employeePersonal.LastName),
                                 employeeCompany.EffectiveDate,
                                 employeeCompany.GrossSalaryAmount,
                                 employeeCompany.Designation,
                                 Department = dept.Name,
                                 branch.Branch_Name,
                                 employeeCompany.GroupLevel,
                                 EmpStatus.EmploymentStatusName,
                                 employeePersonal.IsActive
                             });
            switch (active)
            {
                case "Y":
                    coworkers = coworkers.Where(e => e.IsActive == true);
                    break;
                case "N":
                    coworkers = coworkers.Where(e => e.IsActive == false);
                    break;
            }
            if (coworker)
                return employees.ToList().Union(coworkers).ToList();
            else
                return employees.ToList();
        }

        public object GetJobDescriptionByEmployeeId(long employeeId)
        {
            var get = (from employeeCompany in datacontext.SetupEmployeeCompanyMasters
                       join jdMaster in datacontext.EmpJobDescriptionMasters on employeeCompany.EmployeeID equals jdMaster.EmployeeID into tempJdMaster
                       from jdMaster in tempJdMaster.DefaultIfEmpty()
                       join JdDetail in datacontext.EmpJobDescriptionDetails on jdMaster.EmpJDMasterID equals JdDetail.EmpJDMasterID into tempJdDetail
                       from JdDetail in tempJdDetail.DefaultIfEmpty()
                       where employeeCompany.EmployeeID == employeeId
                       && employeeCompany.EffectiveDate == (from employeeCompany1 in datacontext.SetupEmployeeCompanyMasters
                                                            where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                            select employeeCompany1.EffectiveDate).Max()
                       && jdMaster.EffectiveDate == (from jd in datacontext.EmpJobDescriptionMasters
                                                     where jd.EmployeeID == jdMaster.EmployeeID
                                                     select jd.EffectiveDate).Max()
                       select new { JdDetail.JobDescription });
            return get.ToList()
                .Distinct();
        }
        public object GetFunctionalGoalByEmployeeId(long employeeId)
        {
            var get = (from employeeCompany in datacontext.SetupEmployeeCompanyMasters
                       join fnMaster in datacontext.HRSetupEmployeeFunctionalGoalMasters on employeeCompany.EmployeeID equals fnMaster.Employee_ID into tempfnMaster
                       from fnMaster in tempfnMaster.DefaultIfEmpty()
                       join fnDetail in datacontext.HRSetupEmployeeFunctionalGoalDetails on fnMaster.Employee_FG_Master_ID equals fnDetail.Employee_FG_Master_ID into tempfnDetail
                       from fnDetail in tempfnDetail.DefaultIfEmpty()
                       where employeeCompany.EmployeeID == employeeId
                       && employeeCompany.EffectiveDate == (from employeeCompany1 in datacontext.SetupEmployeeCompanyMasters
                                                            where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                            select employeeCompany1.EffectiveDate).Max()
                       && fnMaster.Effective_Date == (from fn in datacontext.HRSetupEmployeeFunctionalGoalMasters
                                                      where fn.Employee_ID == fnMaster.Employee_ID
                                                      select fn.Effective_Date).Max()
                       select new { fnDetail.Functional_Goal, fnDetail.Weightage });
            return get.ToList()
                .Distinct();
        }
    }
}
