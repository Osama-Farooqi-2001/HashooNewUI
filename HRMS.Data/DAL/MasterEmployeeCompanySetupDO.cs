using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using System.Globalization;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class MasterEmployeeCompanySetupDO
    {
        private Entities dbContext;
        public MasterEmployeeCompanySetupDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dbContext = new Entities(modConn.GetConnectionString);
        }
        public object GetDepartmentDetail()
        {
            var departmentdetail = from deptDetail in dbContext.SetupDepartmentDetails
                                   join dept in dbContext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID into temp1
                                   from d in temp1.DefaultIfEmpty()
                                   join branch in dbContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID into temp2
                                   from b in temp2.DefaultIfEmpty()
                                   join businessUnit in dbContext.SetupBusinessUnitMasters on d.BusinessUnitID equals businessUnit.BusinessUnitID into temp3
                                   from bu in temp3.DefaultIfEmpty()
                                   where deptDetail.IsActive == true && d.CompanyID == UserProfileInfo.GetProfile.CompanyID
                                   orderby deptDetail.DepartmentID
                                   select new
                                   {
                                       deptDetail.DepartmentDetailID,
                                       department_Name = d.Name + (bu.BusinessUnitName == null ? (" - " + b.Branch_Name) : (" - " + bu.BusinessUnitName + " - ") + b.Branch_Name)
                                   };
            return departmentdetail.ToList();
        }
        public object GetEmploymentStatus()
        {

            var employmentstatus = from EmploymentStatus in dbContext.EmploymentStatusMasters
                                   where EmploymentStatus.IsActive == true
                                   orderby EmploymentStatus.EmploymentStatusName
                                   select new { EmploymentStatus.EmploymentStatusID, EmploymentStatus.EmploymentStatusName };
            return employmentstatus.ToList();
        }
        public object GetEmploymentLevel()
        {

            var employmentlevel = from EmploymentLevel in dbContext.SetupEmploymentLevelMasters
                                  where EmploymentLevel.IsActive == true
                                  orderby EmploymentLevel.GroupLevel
                                  select new { EmploymentLevel.EmploymentLevelID, EmploymentLevel.GroupLevel };
            return employmentlevel.ToList();
        }
        public object SearchEmployeePersonal(string name)
        {

            var employees = from EmployeePersonal in dbContext.EmployeePersonalMasters
                            join EmployeeCompany in dbContext.SetupEmployeeCompanyMasters on EmployeePersonal.CompanyID equals EmployeeCompany.CompanyID
                            join DeptDetail in dbContext.SetupDepartmentDetails on EmployeeCompany.DepartmentDetailID equals DeptDetail.DepartmentDetailID
                            join dept in dbContext.SetupDepartmentMasters on DeptDetail.DepartmentID equals dept.DepartmentID
                            join branch in dbContext.SetupBranchMasters on DeptDetail.BranchID equals branch.BranchID
                            where EmployeePersonal.IsActive == true
                            && (EmployeePersonal.FirstName.Contains(name) || EmployeePersonal.MiddleName.Contains(name) || EmployeePersonal.LastName.Contains(name))
                            orderby (EmployeeCompany.EffectiveDate)
                            select new
                            {
                                EmployeePersonal.EmployeeID,
                                EmployeeName = EmployeePersonal.FirstName + (EmployeePersonal.MiddleName == null ? (" " + EmployeePersonal.LastName) : (" " + EmployeePersonal.MiddleName + " ") + EmployeePersonal.LastName),
                                Department = dept.Name,
                                Branch = branch.Branch_Name
                            };
            return employees.ToList().GroupBy(c => c.EmployeeID).Select(g => g.First());
        }
        public object SearchEmployeePersonalUserID(string name)
        {
            var employees = from EmployeePersonal in dbContext.EmployeePersonalMasters
                            join EmployeeCompany in dbContext.SetupEmployeeCompanyMasters on EmployeePersonal.CompanyID equals EmployeeCompany.CompanyID
                            join DeptDetail in dbContext.SetupDepartmentDetails on EmployeeCompany.DepartmentDetailID equals DeptDetail.DepartmentDetailID
                            join dept in dbContext.SetupDepartmentMasters on DeptDetail.DepartmentID equals dept.DepartmentID
                            join branch in dbContext.SetupBranchMasters on DeptDetail.BranchID equals branch.BranchID
                            where EmployeePersonal.IsActive == true
                            && (EmployeePersonal.FirstName.Contains(name) || EmployeePersonal.MiddleName.Contains(name) || EmployeePersonal.LastName.Contains(name))
                            orderby (EmployeeCompany.EffectiveDate)
                            select new
                            {
                                EmployeePersonal.EmployeeID,
                                EmployeePersonal.UserID,
                                EmployeeName = EmployeePersonal.FirstName + (EmployeePersonal.MiddleName == null ? (" " + EmployeePersonal.LastName) : (" " + EmployeePersonal.MiddleName + " ") + EmployeePersonal.LastName),
                                Department = dept.Name,
                                Branch = branch.Branch_Name
                            };
            return employees.ToList().GroupBy(c => c.EmployeeID).Select(g => g.First());
        }
        public object GetEmployees()
        {
            var employees = from EmployeePersonal in dbContext.EmployeePersonalMasters
                            where EmployeePersonal.IsActive == true
                            orderby EmployeePersonal.FirstName, EmployeePersonal.LastName
                            select new { EmployeePersonal.EmployeeID, EmployeeName = EmployeePersonal.FirstName + (EmployeePersonal.MiddleName == null ? (" " + EmployeePersonal.LastName) : (" " + EmployeePersonal.MiddleName + " ") + EmployeePersonal.LastName) };
            return employees.ToList();
        }
        public object GetEmployeeCompanyData(long empid)
        {
            var employeecompanydata = from employeecompany in dbContext.SetupEmployeeCompanyMasters
                                      join employeepersonal in dbContext.EmployeePersonalMasters on employeecompany.EmployeeID equals employeepersonal.EmployeeID
                                      join deptDetail in dbContext.SetupDepartmentDetails on employeecompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                                      join branchmaster in dbContext.SetupBranchMasters on deptDetail.BranchID equals branchmaster.BranchID into temp3
                                      from branchmaster in temp3.DefaultIfEmpty()
                                      join deptmaster in dbContext.SetupDepartmentMasters on deptDetail.DepartmentID equals deptmaster.DepartmentID
                                      join businessunitmaster in dbContext.SetupBusinessUnitMasters on deptmaster.BusinessUnitID equals businessunitmaster.BusinessUnitID
                                      join employmentlevel in dbContext.SetupEmploymentLevelMasters on employeecompany.GroupLevel equals employmentlevel.GroupLevel into temp1
                                      from l in temp1.DefaultIfEmpty()
                                      join employmentstatus in dbContext.EmploymentStatusMasters on employeecompany.EmploymentStatusID equals employmentstatus.EmploymentStatusID into temp2
                                      from e in temp2.DefaultIfEmpty()
                                      where employeecompany.EmployeeID == ((empid == 0) ? employeecompany.EmployeeID : empid)
                                      && employeecompany.CompanyID == UserProfileInfo.GetProfile.CompanyID
                                      orderby employeecompany.EffectiveDate descending
                                      select new
                                      {
                                          employeecompany.EmployeeCompanyID,
                                          employeepersonal.EmployeeID,
                                          EmployeeName = employeepersonal.FirstName + (employeepersonal.MiddleName == null ? (" " + employeepersonal.LastName) : (" " + employeepersonal.MiddleName + " ") + employeepersonal.LastName),
                                          employeecompany.Designation,
                                          deptDetail.DepartmentDetailID,
                                          department_Name = deptmaster.Name + " - " + businessunitmaster.BusinessUnitName + " - " + branchmaster.Branch_Name,
                                          l.GroupLevel,
                                          e.EmploymentStatusName,
                                          employeecompany.GrossSalaryAmount,
                                          employeecompany.EffectiveDate
                                      };
            return employeecompanydata.ToList();
        }
        public SetupEmployeeCompanyMaster GetEmployeeCompanyDetailsByID(long id)
        {
            return (from e in dbContext.SetupEmployeeCompanyMasters
                    where e.EmployeeCompanyID == id
                    select e).First();
        }
        public int InsertEmployeeCompany(SetupEmployeeCompanyMaster EmployeeRecord)
        {
            dbContext.SetupEmployeeCompanyMasters.Add(EmployeeRecord);
            int result = dbContext.SaveChanges();
            return result;
        }
        public int EditEmployeeCompany(SetupEmployeeCompanyMaster EmployeeRecord)
        {
            dbContext.SetupEmployeeCompanyMasters.Attach(EmployeeRecord);
            dbContext.Entry(EmployeeRecord).Property(c => c.EmployeeID).IsModified = true;
            dbContext.Entry(EmployeeRecord).Property(c => c.DepartmentDetailID).IsModified = true;
            dbContext.Entry(EmployeeRecord).Property(c => c.Designation).IsModified = true;
            dbContext.Entry(EmployeeRecord).Property(c => c.GroupLevel).IsModified = true;
            dbContext.Entry(EmployeeRecord).Property(c => c.EmploymentLevelID).IsModified = true;
            dbContext.Entry(EmployeeRecord).Property(c => c.EmploymentStatusID).IsModified = true;
            dbContext.Entry(EmployeeRecord).Property(c => c.EffectiveDate).IsModified = true;
            dbContext.Entry(EmployeeRecord).Property(c => c.ModifiedByID).IsModified = true;
            dbContext.Entry(EmployeeRecord).Property(c => c.ModifiedDate).IsModified = true;
            dbContext.Entry(EmployeeRecord).Property(c => c.IsActive).IsModified = true;
            int i;
            return i = dbContext.SaveChanges();
        }
        public int getEffectiveDateByEmployeeId(long empId, DateTime effectiveDate)
        {
            var getData = dbContext.SetupEmployeeCompanyMasters.Where(c => c.EmployeeID == empId && c.EffectiveDate == effectiveDate).Count();
            return getData;
        }
    }
}





