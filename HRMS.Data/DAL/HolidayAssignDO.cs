using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using System.Globalization;
using System.Data.EntityClient;

namespace HRMS.Data.DLL
{
    public class HolidayAssignDO
    {
        private Entities dataContext;
        public HolidayAssignDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
        }
        public object GetDepartmentMaster()
        {
            return (from deptmaster in dataContext.SetupDepartmentMasters
                    where deptmaster.IsActive == true 
                    && deptmaster.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    orderby deptmaster.Name
                    select new { deptmaster.DepartmentID, deptmaster.Name }).ToList();
        }
        public object GetLatePenalty() 
        {
            return (from w in dataContext.HRSetupHolidayMasters
                    join j in dataContext.SetupCountryMasters on w.Country_ID equals j.Country_ID
                    where w.Company_ID == UserProfileInfo.GetProfile.CompanyID
                    orderby w.Prepared_Date descending
                    select new { desc = w.Holiday_Name + " - " + j.Country_Name, w.Holiday_ID }
                   ).ToList();
        }
        public object GetBranchesFilterByDept()
        {
            return (from deptDetail in dataContext.SetupDepartmentDetails
                    join branch in dataContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID
                    where deptDetail.IsActive == true
                    && branch.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    orderby branch.Branch_Name
                    select new { branch.Branch_Name, branch.BranchID })
                    .Distinct()
                    .ToList();
        }

        public object GetEmployeesFilterByDeptAssigned(long DeptID, long branchID, string groupLevel, long empID)
        {
            var employees = (from employeePersonal in dataContext.EmployeePersonalMasters
                             join employeeCompany in dataContext.SetupEmployeeCompanyMasters on employeePersonal.EmployeeID equals employeeCompany.EmployeeID

                             join deptDetail in dataContext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                             join dept in dataContext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID

                             join branch in dataContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID into temp4
                             from branch in temp4.DefaultIfEmpty()

                             where employeePersonal.IsActive == true
                             && dept.DepartmentID == ((DeptID == 0) ? dept.DepartmentID : DeptID)
                             && branch.BranchID == ((branchID == 0) ? branch.BranchID : branchID)
                             && employeeCompany.GroupLevel == ((groupLevel == "0") ? employeeCompany.GroupLevel : groupLevel)
                             && employeeCompany.EmployeeID == ((empID == 0) ? employeeCompany.EmployeeID : empID)
                             && employeePersonal.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             && employeeCompany.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                                                                  where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                                  select employeeCompany1.EffectiveDate).Max()
                             orderby employeePersonal.FirstName + employeePersonal.LastName
                             select new
                             {
                                 employeeCompany.EmployeeID,
                                 EmployeeName = employeePersonal.FirstName + (employeePersonal.MiddleName == null ? (" " + employeePersonal.LastName) : (" " + employeePersonal.MiddleName + " ") + employeePersonal.LastName),
                                 employeeCompany.EffectiveDate,
                                 employeeCompany.Designation,
                                 Department = dept.Name
                             }).ToList();
            return employees;
        }
        public object GetEmployeesFilterByDeptUnassigned(long DeptID, long branchID, string groupLevel, long empID)
        {
            var employees = (from employeePersonal in dataContext.EmployeePersonalMasters
                             join employeeCompany in dataContext.SetupEmployeeCompanyMasters on employeePersonal.EmployeeID equals employeeCompany.EmployeeID
                             join deptDetail in dataContext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                             join dept in dataContext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID
                             join branch in dataContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID into temp4
                             from branch in temp4.DefaultIfEmpty()       
                             join j in dataContext.HR_Setup_Holiday_Employee_Detail on employeePersonal.EmployeeID equals j.Employee_ID into temp
                             from j in temp.DefaultIfEmpty()
                             where employeePersonal.IsActive == true
                             && dept.DepartmentID == ((DeptID == 0) ? dept.DepartmentID : DeptID)
                             && branch.BranchID == ((branchID == 0) ? branch.BranchID : branchID)
                             && employeeCompany.GroupLevel == ((groupLevel == "0") ? employeeCompany.GroupLevel : groupLevel)
                             && employeeCompany.EmployeeID == ((empID == 0) ? employeeCompany.EmployeeID : empID)
                             && j.Employee_ID == null
                             && employeePersonal.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             && employeeCompany.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                                                                  where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                                  select employeeCompany1.EffectiveDate).Max()                             
                             orderby employeePersonal.FirstName + employeePersonal.LastName
                             select new
                             {
                                 employeeCompany.EmployeeID,
                                 EmployeeName = employeePersonal.FirstName + (employeePersonal.MiddleName == null ? (" " + employeePersonal.LastName) : (" " + employeePersonal.MiddleName + " ") + employeePersonal.LastName),
                                 employeeCompany.EffectiveDate,
                                 employeeCompany.Designation,
                                 Department = dept.Name
                             }).ToList();
            return employees;
        }       
        
        public long InsertEmployeeInHoliday(List<HR_Setup_Holiday_Employee_Detail> penalties)
        {
            foreach (HR_Setup_Holiday_Employee_Detail penalty in penalties) dataContext.HR_Setup_Holiday_Employee_Detail.Add(penalty);
            int result = dataContext.SaveChanges();
            return result;
        }
        public object GetEmployeesFilterByEffectiveDate(string EffectiveDate, long HolidayId)
        {
             CultureInfo ci = new CultureInfo("en-GB");
             DateTime dateFrom, dateTo = new DateTime();
             dateFrom = Convert.ToDateTime(EffectiveDate, ci);
             dateTo = Convert.ToDateTime((Convert.ToDateTime(EffectiveDate, ci)).ToString("dd/MM/yyyy") + " 11:59:59 PM", ci);
             var employees = from EmployeePersonal in dataContext.EmployeePersonalMasters
                             join Holiday in dataContext.HR_Setup_Holiday_Employee_Detail on EmployeePersonal.EmployeeID equals Holiday.Employee_ID
                             join EmployeeCompany in dataContext.SetupEmployeeCompanyMasters on EmployeePersonal.EmployeeID equals EmployeeCompany.EmployeeID
                             join DepartmentDetails in dataContext.SetupDepartmentDetails on EmployeeCompany.DepartmentDetailID equals DepartmentDetails.DepartmentDetailID
                             join dept in dataContext.SetupDepartmentMasters on DepartmentDetails.DepartmentID equals dept.DepartmentID
                             join branch in dataContext.SetupBranchMasters on DepartmentDetails.BranchID equals branch.BranchID
                             where EmployeePersonal.IsActive == true
                             && EmployeePersonal.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             && (Holiday.Effective_Date >= dateFrom && Holiday.Effective_Date <= dateTo)
                             && Holiday.Holiday_ID == HolidayId
                             && EmployeeCompany.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                                                                     where employeeCompany1.EmployeeID == EmployeeCompany.EmployeeID
                                                                     select employeeCompany1.EffectiveDate).Max()
                             orderby (EmployeePersonal.FirstName)
                             select new { Department = dept.Name, EmployeeCompany.Designation, Holiday.Holiday_Employee_Detail_ID, EmployeePersonal.EmployeeID,
                                          EmployeeName = EmployeePersonal.FirstName + (EmployeePersonal.MiddleName == null ? (" " + EmployeePersonal.LastName) : (" " + EmployeePersonal.MiddleName + " ") + EmployeePersonal.LastName)
                             };
             return employees.ToList().Distinct();
        }
        public object GetEmploymentLevel()
        {
            return (from EmploymentLevel in dataContext.SetupEmploymentLevelMasters
                    where EmploymentLevel.IsActive == true
                    select new { EmploymentLevel.EmploymentLevelID, EmploymentLevel.GroupLevel }).ToList();
        }
        public long checkEmployeeInPenalty(long empID, string effectiveDate)
         {
             CultureInfo ci = new CultureInfo("en-GB");
             DateTime dateFrom, dateTo = new DateTime();
             dateFrom = Convert.ToDateTime(effectiveDate, ci);
             dateTo = Convert.ToDateTime((Convert.ToDateTime(effectiveDate, ci)).ToString("dd/MM/yyyy") + " 11:59:59 PM", ci);
             var branchs = from hEmpDetail in dataContext.HR_Setup_Holiday_Employee_Detail
                           where hEmpDetail.Employee_ID == empID && (hEmpDetail.Effective_Date >= dateFrom && hEmpDetail.Effective_Date <= dateTo)
                           select new { hEmpDetail.Holiday_Employee_Detail_ID };
             return branchs.ToList().Count();
         }
        public long GetEmployeeIDByName(string name)
         {
             return (from s in dataContext.EmployeePersonalMasters
                    where (s.FirstName + s.MiddleName == null ? " " + s.LastName : " " + s.MiddleName + " " + s.LastName).Contains(name)
                    select s.EmployeeID).FirstOrDefault();
         }
        public object GetAssignHolidayDates(long HolidayId)
        {
            var Holiday = from holiday in dataContext.HRSetupHolidayMasters
                          join hEmpDetail in dataContext.HR_Setup_Holiday_Employee_Detail on holiday.Holiday_ID equals hEmpDetail.Holiday_ID
                          where holiday.Company_ID == UserProfileInfo.GetProfile.CompanyID && holiday.Holiday_ID == HolidayId
                          orderby hEmpDetail.Effective_Date
                          select new
                          {
                              holiday.Holiday_ID,
                              holiday.Holiday_Name,
                              hEmpDetail.Effective_Date
                          };
            return Holiday.ToList().Distinct();
        }
        public long DeleteEmployeeFromHoliday(List<long> latePenaltyIdsToRemove)
        {
            foreach (long latePenaltyIdToRemove in latePenaltyIdsToRemove) dataContext.HR_Setup_Holiday_Employee_Detail.Remove(dataContext.HR_Setup_Holiday_Employee_Detail.Find(latePenaltyIdToRemove));
            int result = dataContext.SaveChanges();
            return result;
        }
    }
}
