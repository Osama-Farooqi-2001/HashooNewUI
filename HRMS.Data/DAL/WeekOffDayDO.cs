using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;
using System.Globalization;

namespace HRMS.Data.DLL
{
    public class WeekOffDayDO
    {
        private Entities dbContext;
        public WeekOffDayDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dbContext = new Entities(modConn.GetConnectionString);
        }
        public object GetShift(long shiftID)
        {          
           return (from WeekOff in dbContext.SetupWeekOffDayMasters
                   where WeekOff.WeekOffDayID == ((shiftID == 0) ? WeekOff.WeekOffDayID : shiftID)
                   && WeekOff.CompanyID == UserProfileInfo.GetProfile.CompanyID
                   orderby WeekOff.PreparedDate descending
                   select WeekOff
              ).ToList().Select(s => new { desc = string.Format("{0} - {1:dd/MM/yyyy}", s.Description, s.PreparedDate), s.WeekOffDayID });
        }
        public object GetAssignShiftDates(long shiftID)
        {

            var Shift = from Shifts in dbContext.SetupWeekOffDayMasters
                        join ShiftEmployeeDetails in dbContext.HRSetupWeekOffDayEmployeeDetails on Shifts.WeekOffDayID equals ShiftEmployeeDetails.Week_Off_Day_ID
                        where Shifts.WeekOffDayID == shiftID
                        && Shifts.CompanyID == UserProfileInfo.GetProfile.CompanyID
                        orderby ShiftEmployeeDetails.Effective_Date
                        select new
                        {
                            Shifts.WeekOffDayID,
                            Shifts.Description,
                            ShiftEmployeeDetails.Effective_Date
                        };
            
            return Shift.ToList().Distinct();
        }
        public object GetDepartmentMaster()
        {
            var dept = from deptmaster in dbContext.SetupDepartmentMasters
                                   where deptmaster.IsActive == true && deptmaster.CompanyID == UserProfileInfo.GetProfile.CompanyID
                                   orderby deptmaster.Name 
                                   select new { deptmaster.DepartmentID, deptmaster.Name };
            return dept.ToList();
        }
        public object GetBranchesFilterByDept()
        {
            var branchs = from deptDetail in dbContext.SetupDepartmentDetails
                       join branch in dbContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID
                          where deptDetail.IsActive == true
                          && branch.CompanyID == UserProfileInfo.GetProfile.CompanyID
                          orderby branch.Branch_Name 
                       select new { branch.Branch_Name, branch.BranchID };
            return branchs
                .Distinct()
                .ToList();
        }

        public object GetEmployeesFilterByDeptAssigned(long DeptID, long branchID, string groupLevel, long empID)
        {
            var employees = (from employeePersonal in dbContext.EmployeePersonalMasters
                             join employeeCompany in dbContext.SetupEmployeeCompanyMasters on employeePersonal.EmployeeID equals employeeCompany.EmployeeID

                             join deptDetail in dbContext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                             join dept in dbContext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID

                             join branch in dbContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID into temp4
                             from branch in temp4.DefaultIfEmpty()

                             where employeePersonal.IsActive == true
                             && dept.DepartmentID == ((DeptID == 0) ? dept.DepartmentID : DeptID)
                             && branch.BranchID == ((branchID == 0) ? branch.BranchID : branchID)
                             && employeeCompany.GroupLevel == ((groupLevel == "0") ? employeeCompany.GroupLevel : groupLevel)
                             && employeeCompany.EmployeeID == ((empID == 0) ? employeeCompany.EmployeeID : empID)
                             && employeePersonal.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             && employeeCompany.EffectiveDate == (from employeeCompany1 in dbContext.SetupEmployeeCompanyMasters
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
            var employees = (from employeePersonal in dbContext.EmployeePersonalMasters
                             join employeeCompany in dbContext.SetupEmployeeCompanyMasters on employeePersonal.EmployeeID equals employeeCompany.EmployeeID
                             join deptDetail in dbContext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                             join dept in dbContext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID
                             join branch in dbContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID into temp4
                             from branch in temp4.DefaultIfEmpty() 
                             join j in dbContext.HRSetupWeekOffDayEmployeeDetails on employeePersonal.EmployeeID equals j.Employee_ID into temp
                             from j in temp.DefaultIfEmpty()
                             where employeePersonal.IsActive == true
                             && dept.DepartmentID == ((DeptID == 0) ? dept.DepartmentID : DeptID)
                             && branch.BranchID == ((branchID == 0) ? branch.BranchID : branchID)
                             && employeeCompany.GroupLevel == ((groupLevel == "0") ? employeeCompany.GroupLevel : groupLevel)
                             && employeeCompany.EmployeeID == ((empID == 0) ? employeeCompany.EmployeeID : empID)
                             && j.Employee_ID == null
                             && employeePersonal.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             && employeeCompany.EffectiveDate == (from employeeCompany1 in dbContext.SetupEmployeeCompanyMasters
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

        public long InsertEmployeeInShift(List<HRSetupWeekOffDayEmployeeDetail> ShiftEmployeeRecord)
         {
             foreach (HRSetupWeekOffDayEmployeeDetail ShiftEmpRecord in ShiftEmployeeRecord) dbContext.HRSetupWeekOffDayEmployeeDetails.Add(ShiftEmpRecord);
             int result = dbContext.SaveChanges();
             return result;
         }
        public object GetEmployeesFilterByEffectiveDate(string effectivedate,long shiftID)
         {
             CultureInfo ci = new CultureInfo("en-GB");
             DateTime dateFrom, dateTo = new DateTime();
             dateFrom = Convert.ToDateTime(effectivedate, ci);
             dateTo = Convert.ToDateTime((Convert.ToDateTime(effectivedate, ci)).ToString("dd/MM/yyyy") + " 11:59:59 PM", ci);
             var employees = from EmployeePersonal in dbContext.EmployeePersonalMasters
                             join EmployeeCompany in dbContext.SetupEmployeeCompanyMasters on EmployeePersonal.EmployeeID equals EmployeeCompany.EmployeeID
                            join EmployeeShiftDetail in dbContext.HRSetupWeekOffDayEmployeeDetails on EmployeePersonal.EmployeeID equals EmployeeShiftDetail.Employee_ID
                             join DepartmentDetails in dbContext.SetupDepartmentDetails on EmployeeCompany.DepartmentDetailID equals DepartmentDetails.DepartmentDetailID
                            join dept in dbContext.SetupDepartmentMasters on DepartmentDetails.DepartmentID equals dept.DepartmentID
                            join branch in dbContext.SetupBranchMasters on DepartmentDetails.BranchID equals branch.BranchID
                             where EmployeePersonal.IsActive == true 
                             && (EmployeeShiftDetail.Effective_Date >= dateFrom && EmployeeShiftDetail.Effective_Date <= dateTo)
                             && EmployeeShiftDetail.Week_Off_Day_ID == shiftID
                             && EmployeeCompany.EffectiveDate == (from employeeCompany1 in dbContext.SetupEmployeeCompanyMasters
                                                                     where employeeCompany1.EmployeeID == EmployeeCompany.EmployeeID
                                                                     select employeeCompany1.EffectiveDate).Max()
                             && EmployeePersonal.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             orderby EmployeePersonal.FirstName + (EmployeePersonal.MiddleName == null ? (" " + EmployeePersonal.LastName) : (" " + EmployeePersonal.MiddleName + " ") + EmployeePersonal.LastName) ascending
                             select new { Department = dept.Name, EmployeeCompany.Designation, EmployeeShiftDetail.Week_Off_Day_Employee_Detail_ID, EmployeePersonal.EmployeeID, EmployeeName = EmployeePersonal.FirstName + (EmployeePersonal.MiddleName == null ? (" " + EmployeePersonal.LastName) : (" " + EmployeePersonal.MiddleName + " ") + EmployeePersonal.LastName) };
             return employees.ToList().Distinct();
         }
        public object GetEmploymentLevel()
         {
             var employmentlevel = from EmploymentLevel in dbContext.SetupEmploymentLevelMasters
                                   where EmploymentLevel.IsActive == true
                                   orderby EmploymentLevel.GroupLevel
                                   select new { EmploymentLevel.EmploymentLevelID, EmploymentLevel.GroupLevel };
             return employmentlevel.ToList();
         }
        public long checkEmployeeInShift(long empID, string effectiveDate)
         {
             CultureInfo ci = new CultureInfo("en-GB");
             DateTime dateFrom, dateTo = new DateTime();
             dateFrom = Convert.ToDateTime(effectiveDate, ci);
             dateTo = Convert.ToDateTime((Convert.ToDateTime(effectiveDate, ci)).ToString("dd/MM/yyyy") + " 11:59:59 PM", ci);
             var branchs = from shiftEmployeeDetail in dbContext.HRSetupWeekOffDayEmployeeDetails
                           where shiftEmployeeDetail.Employee_ID == empID && (shiftEmployeeDetail.Effective_Date >= dateFrom && shiftEmployeeDetail.Effective_Date <= dateTo)
                           select new { shiftEmployeeDetail.Week_Off_Day_Employee_Detail_ID };
             return branchs.ToList().Count();
         }
        public long DeleteEmployeeFromShift(List<long> shiftIdsToRemove)
         {
             foreach (long shiftIdToRemove in shiftIdsToRemove) dbContext.HRSetupWeekOffDayEmployeeDetails.Remove(dbContext.HRSetupWeekOffDayEmployeeDetails.Find(shiftIdToRemove));
             int result = dbContext.SaveChanges();
             return result;
         }
        public long GetEmployeeIDByName(string name)
         {
             return (from s in dbContext.EmployeePersonalMasters
                     where (s.FirstName + s.MiddleName == null ? " " + s.LastName : " " + s.MiddleName + " " + s.LastName).Contains(name)
                    select s.EmployeeID).FirstOrDefault();
         }
    }
}
