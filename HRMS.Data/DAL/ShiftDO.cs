using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;
using System.Globalization;

namespace HRMS.Data.DLL
{
    public class ShiftDO
    {
        private Entities dbContext;
        public ShiftDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dbContext = new Entities(modConn.GetConnectionString);
        }
        public object GetShiftReport()
        {
            return (from Shifts in dbContext.HRSetupShiftMasters
                    orderby Shifts.Shift_Name
                    select new { Shifts.Shift_ID, Shifts.Shift_Name }).ToList();
        }
        public object GetShift(long shiftID)
        {
            return (from Shifts in dbContext.HRSetupShiftMasters
                    where Shifts.Shift_ID == ((shiftID == 0) ? Shifts.Shift_ID : shiftID)
                    && Shifts.Company_ID == UserProfileInfo.GetProfile.CompanyID
                    orderby Shifts.Prepared_Date descending
                    select Shifts
               ).ToList().Select(s => new { desc = string.Format("{0} - {1:dd/MM/yyyy}", s.Shift_Name, s.Prepared_Date), s.Shift_ID });
        }
        public object GetAssignShiftDates(long shiftID)
        {
            var Shift = from Shifts in dbContext.HRSetupShiftMasters
                        join ShiftEmployeeDetails in dbContext.HRSetupShiftEmployeeDetails on Shifts.Shift_ID equals ShiftEmployeeDetails.Shift_ID
                        orderby ShiftEmployeeDetails.Effective_Date
                        where Shifts.Shift_ID == shiftID
                        && Shifts.Company_ID == UserProfileInfo.GetProfile.CompanyID
                        select new
                        {
                            Shifts.Shift_ID,
                            Shifts.Shift_Name,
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
                          &&  branch.CompanyID == UserProfileInfo.GetProfile.CompanyID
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
                              select new { 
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
                             join j in dbContext.HRSetupShiftEmployeeDetails on employeePersonal.EmployeeID equals j.Employee_ID into temp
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

        public long InsertEmployeeInShift(List<HRSetupShiftEmployeeDetails> ShiftEmployeeRecord)
         {
             foreach (HRSetupShiftEmployeeDetails ShiftEmpRecord in ShiftEmployeeRecord) dbContext.HRSetupShiftEmployeeDetails.Add(ShiftEmpRecord);
             int result = dbContext.SaveChanges();
             return result;
         }
        public object GetEmployeesFilterByEffectiveDate(string effectivedate, long shiftID)
         {
             CultureInfo ci = new CultureInfo("en-GB");
             DateTime dateFrom, dateTo = new DateTime();
             dateFrom = Convert.ToDateTime(effectivedate, ci);
             dateTo = Convert.ToDateTime((Convert.ToDateTime(effectivedate, ci)).ToString("dd/MM/yyyy") + " 11:59:59 PM", ci);
             var employees = from EmployeePersonal in dbContext.EmployeePersonalMasters
                            join EmployeeCompany in dbContext.SetupEmployeeCompanyMasters on EmployeePersonal.EmployeeID equals EmployeeCompany.EmployeeID
                            join EmployeeShiftDetail in dbContext.HRSetupShiftEmployeeDetails on EmployeePersonal.EmployeeID equals EmployeeShiftDetail.Employee_ID
                            join DepartmentDetails in dbContext.SetupDepartmentDetails on EmployeeCompany.DepartmentDetailID equals DepartmentDetails.DepartmentDetailID
                            join dept in dbContext.SetupDepartmentMasters on DepartmentDetails.DepartmentID equals dept.DepartmentID
                            join branch in dbContext.SetupBranchMasters on DepartmentDetails.BranchID equals branch.BranchID
                            where EmployeePersonal.IsActive == true 
                            && (EmployeeShiftDetail.Effective_Date >= dateFrom && EmployeeShiftDetail.Effective_Date <= dateTo)
                            && EmployeeShiftDetail.Shift_ID == shiftID
                            && EmployeeCompany.EffectiveDate == (from employeeCompany1 in dbContext.SetupEmployeeCompanyMasters
                                                                     where employeeCompany1.EmployeeID == EmployeeCompany.EmployeeID
                                                                     select employeeCompany1.EffectiveDate).Max()
                            && EmployeePersonal.CompanyID == UserProfileInfo.GetProfile.CompanyID
                            orderby EmployeePersonal.FirstName + EmployeePersonal.LastName
                            select new { Department = dept.Name, EmployeeCompany.Designation, EmployeeShiftDetail.Shift_Employee_Detail_ID, EmployeePersonal.EmployeeID, 
                                EmployeeName = EmployeePersonal.FirstName + (EmployeePersonal.MiddleName == null ? (" " + EmployeePersonal.LastName) : (" " + EmployeePersonal.MiddleName + " ") + EmployeePersonal.LastName) };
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
             var branchs = from shiftEmployeeDetail in dbContext.HRSetupShiftEmployeeDetails
                           where shiftEmployeeDetail.Employee_ID == empID &&  (shiftEmployeeDetail.Effective_Date >= dateFrom && shiftEmployeeDetail.Effective_Date <= dateTo)
                           select new { shiftEmployeeDetail.Shift_Employee_Detail_ID };
             return branchs.ToList().Count();
         }
        public long DeleteEmployeeFromShift(List<long> shiftIdsToRemove)
         {
             foreach (long shiftIdToRemove in shiftIdsToRemove) dbContext.HRSetupShiftEmployeeDetails.Remove(dbContext.HRSetupShiftEmployeeDetails.Find(shiftIdToRemove));
             int result = dbContext.SaveChanges();
             return result;
         }
        public long GetEmployeeIDByName(string name)
         {
             return (from s in dbContext.EmployeePersonalMasters
                    //where s.First_Name.Contains(name)
                     where (s.FirstName + s.MiddleName == null ? " " + s.LastName : " " + s.MiddleName + " " + s.LastName).Contains(name)
                    select s.EmployeeID).FirstOrDefault();
         }
    }
}
