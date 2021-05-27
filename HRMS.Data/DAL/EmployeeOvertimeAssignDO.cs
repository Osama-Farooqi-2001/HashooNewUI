using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using System.Globalization;
using System.Data.EntityClient;

namespace HRMS.Data.DLL
{
    public class EmployeeOvertimeDO
    {
        private Entities dataContext;
        public EmployeeOvertimeDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
        }
        public object GetDepartmentMaster()
        {
            return (from deptmaster in dataContext.SetupDepartmentMasters
                    where deptmaster.IsActive == true && deptmaster.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    orderby deptmaster.Name
                    select new { deptmaster.DepartmentID, deptmaster.Name }).ToList();
        }
        public object GetOvertime() 
        {
            return (from o in dataContext.SetupOvertimeMasters
                    where o.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    orderby o.PreparedDate descending
                    select o
              ).ToList().Select(s => new { desc = string.Format("{0} - {1:dd/MM/yyyy}", s.Description, s.PreparedDate), s.OvertimeID });  
        }
        public object GetBranchesFilterByDept()
        {
            return (from deptDetail in dataContext.SetupDepartmentDetails
                    join branch in dataContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID
                    where deptDetail.IsActive == true 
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
                             join j in dataContext.SetupOvertimeEmployeeDetails on employeePersonal.EmployeeID equals j.EmployeeID into temp
                             from j in temp.DefaultIfEmpty()
                             where employeePersonal.IsActive == true
                             && dept.DepartmentID == ((DeptID == 0) ? dept.DepartmentID : DeptID)
                             && branch.BranchID == ((branchID == 0) ? branch.BranchID : branchID)
                             && employeeCompany.GroupLevel == ((groupLevel == "0") ? employeeCompany.GroupLevel : groupLevel)
                             && employeeCompany.EmployeeID == ((empID == 0) ? employeeCompany.EmployeeID : empID)
                             && j.EmployeeID == null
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

        public long InsertEmployeeOvertime(List<SetupOvertimeEmployeeDetail> EmpOvertimeDetail)
        {
            foreach (SetupOvertimeEmployeeDetail Overtime in EmpOvertimeDetail) dataContext.SetupOvertimeEmployeeDetails.Add(Overtime);
            int result = dataContext.SaveChanges();
            return result;
        }
        public object GetEmployeesFilterByEffectiveDate(string EffectiveDate, long OvertimeID)
        {
             CultureInfo ci = new CultureInfo("en-GB");
             DateTime dateFrom, dateTo = new DateTime();
             dateFrom = Convert.ToDateTime(EffectiveDate, ci);
             dateTo = Convert.ToDateTime((Convert.ToDateTime(EffectiveDate, ci)).ToString("dd/MM/yyyy") + " 11:59:59 PM", ci);
             var employees = from EmployeePersonal in dataContext.EmployeePersonalMasters
                             join OvertimeDetail in dataContext.SetupOvertimeEmployeeDetails on EmployeePersonal.EmployeeID equals OvertimeDetail.EmployeeID
                             join EmployeeCompany in dataContext.SetupEmployeeCompanyMasters on EmployeePersonal.EmployeeID equals EmployeeCompany.EmployeeID
                             join DepartmentDetails in dataContext.SetupDepartmentDetails on EmployeeCompany.DepartmentDetailID equals DepartmentDetails.DepartmentDetailID
                             join dept in dataContext.SetupDepartmentMasters on DepartmentDetails.DepartmentID equals dept.DepartmentID
                             join branch in dataContext.SetupBranchMasters on DepartmentDetails.BranchID equals branch.BranchID
                             where EmployeePersonal.IsActive == true
                             && (OvertimeDetail.EffectiveDate >= dateFrom && OvertimeDetail.EffectiveDate <= dateTo)
                             && OvertimeDetail.OvertimeID == OvertimeID
                             && EmployeeCompany.EffectiveDate == (from employeeCompany1 in dataContext.SetupEmployeeCompanyMasters
                                                                     where employeeCompany1.EmployeeID == EmployeeCompany.EmployeeID
                                                                     select employeeCompany1.EffectiveDate).Max()
                             orderby (EmployeePersonal.FirstName)
                             select new { Department = dept.Name, EmployeeCompany.Designation, OvertimeDetail.OvertimeEmployeeDetailID, EmployeePersonal.EmployeeID,
                                          EmployeeName = EmployeePersonal.FirstName + (EmployeePersonal.MiddleName == null ? (" " + EmployeePersonal.LastName) : (" " + EmployeePersonal.MiddleName + " ") + EmployeePersonal.LastName)
                             };
             return employees.ToList().Distinct();
        }
        public object GetEmploymentLevel()
        {
            return (from EmploymentLevel in dataContext.SetupEmploymentLevelMasters
                    where EmploymentLevel.IsActive == true
                    orderby EmploymentLevel.GroupLevel
                    select new { EmploymentLevel.EmploymentLevelID, EmploymentLevel.GroupLevel }).ToList();
        }
        public long checkEmployeeInOvertime(long empID, string effectiveDate)
         {
             CultureInfo ci = new CultureInfo("en-GB");
             DateTime dateFrom, dateTo = new DateTime();
             dateFrom = Convert.ToDateTime(effectiveDate, ci);
             dateTo = Convert.ToDateTime((Convert.ToDateTime(effectiveDate, ci)).ToString("dd/MM/yyyy") + " 11:59:59 PM", ci);
             var branchs = from OvertimeEmpDetail in dataContext.SetupOvertimeEmployeeDetails
                           where OvertimeEmpDetail.EmployeeID == empID && (OvertimeEmpDetail.EffectiveDate >= dateFrom && OvertimeEmpDetail.EffectiveDate <= dateTo)
                           select new { OvertimeEmpDetail.OvertimeEmployeeDetailID };
             return branchs.ToList().Count();
         }
        public long GetEmployeeIDByName(string name)
         {
             return (from s in dataContext.EmployeePersonalMasters
                    where (s.FirstName + s.MiddleName == null ? " " + s.LastName : " " + s.MiddleName + " " + s.LastName).Contains(name)
                    select s.EmployeeID).FirstOrDefault();
         }
        public object GetAssignOvertimeDates(long OvertimeID)
        {
            var Shift = from OvertimeMaster in dataContext.SetupOvertimeMasters
                        join OvertimeEmpDetail in dataContext.SetupOvertimeEmployeeDetails on OvertimeMaster.OvertimeID equals OvertimeEmpDetail.OvertimeID
                        orderby OvertimeEmpDetail.EffectiveDate
                        where OvertimeMaster.OvertimeID == OvertimeID
                        select new
                        {
                            OvertimeMaster.OvertimeID,
                            OvertimeMaster.Description,
                            OvertimeEmpDetail.EffectiveDate
                        };
            return Shift.ToList().Distinct();
        }
        public long DeleteEmployeeFromOvertime(List<long> overtimeIdToRemove)
        {
            foreach (long LeaveIdToRemove in overtimeIdToRemove) dataContext.SetupOvertimeEmployeeDetails.Remove(dataContext.SetupOvertimeEmployeeDetails.Find(LeaveIdToRemove));
            int result = dataContext.SaveChanges();
            return result;
        }
    }
}
