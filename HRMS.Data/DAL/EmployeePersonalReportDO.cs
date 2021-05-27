using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using System.Globalization;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class EmployeePersonalReportDO
    {
        private Entities datacontext;
        public EmployeePersonalReportDO(string connectionstring)
        {
            ModelConnection modalcon = new ModelConnection(connectionstring);
            datacontext = new Entities(modalcon.GetConnectionString);
        }
        public object GetEmployeesFilterByDept(long DeptID, long branchID, string groupLevel, long empID, long empStatus, string active)
        {
            var employees = (from employeePersonal in datacontext.EmployeePersonalMasters
                             join employeeCompany in datacontext.SetupEmployeeCompanyMasters on employeePersonal.EmployeeID equals employeeCompany.EmployeeID
                             join deptDetail in datacontext.SetupDepartmentDetails on employeeCompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                             join dept in datacontext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID
                             join branch in datacontext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID
                             join employeeStatus in datacontext.EmploymentStatusMasters on employeeCompany.EmploymentStatusID equals employeeStatus.EmploymentStatusID into temp8
                             from employeeStatus in temp8.DefaultIfEmpty()
                             where dept.DepartmentID == ((DeptID == 0) ? dept.DepartmentID : DeptID)
                             && branch.BranchID == ((branchID == 0) ? branch.BranchID : branchID)
                             && employeeCompany.GroupLevel == ((groupLevel == "0") ? employeeCompany.GroupLevel : groupLevel)
                             && employeeCompany.EmployeeID == ((empID == 0) ? employeeCompany.EmployeeID : empID)
                             && employeeCompany.EffectiveDate == (from employeeCompany1 in datacontext.SetupEmployeeCompanyMasters
                                                                  where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                                  select employeeCompany1.EffectiveDate).Max()
                             && employeeStatus.EmploymentStatusID == ((empStatus == 0) ? employeeStatus.EmploymentStatusID : empStatus)
                             && employeePersonal.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             orderby employeePersonal.FirstName + employeePersonal.LastName
                             select new
                             {
                                 employeePersonal.EmployeeID,
                                 EmployeeName = employeePersonal.FirstName + (employeePersonal.MiddleName == null ? (" " + employeePersonal.LastName) : (" " + employeePersonal.MiddleName + " ") + employeePersonal.LastName),
                                 Dept = dept.Name + " - " + branch.Branch_Name,
                                 employeeCompany.Designation,
                                 employeePersonal.FatherName,
                                 employeePersonal.DOB,
                                 employeePersonal.Gender,
                                 employeeCompany.GroupLevel,
                                 //EmployeementLevel.GroupLevel,
                                 adress = employeePersonal.Address1 == null ? (employeePersonal.Address2) : employeePersonal.Address2 == null ? (employeePersonal.Address1) : employeePersonal.Address1 + employeePersonal.Address2,
                                 employeePersonal.Country,
                                 employeePersonal.MaritalStatus,
                                 employeePersonal.Email,
                                 employeePersonal.Natioinality,
                                 employeePersonal.PostalCode,
                                 employeePersonal.CNICNo,
                                 employeePersonal.RecuritmentID,
                                 employeePersonal.PhoneNo,
                                 employeePersonal.MobileNo,
                                 employeePersonal.PlaceOfBirth,
                                 employeePersonal.BloodGroup,
                                 employeePersonal.PassportNo,
                                 employeePersonal.NTNNo,
                                 employeePersonal.EOBINo,
                                 employeePersonal.IDMark,
                                 employeePersonal.Religion,
                                 employeePersonal.Disability,
                                 employeePersonal.COAID,
                                 employeePersonal.IsActive,
                                 employeePersonal.Comment,
                                 employeeStatus.EmploymentStatusName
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
        public object GetQualification(long EmpID, long CompID)
        {
            var GetEmpQualification = from q in datacontext.EmployeeQualificationDetails
                                      where q.EmployeeID == EmpID
                                      && q.CompanyID == CompID
                                      orderby q.PassingYear
                                      select new { q.QualificationDetailID, q.Qualification, q.PassingYear, q.Institute };
            return GetEmpQualification
                .ToList();
        }
        public object GetExperience(long EmpID, long CompID)
        {
            var GetEmpExperience = from e in datacontext.EmployeeExperienceDetails
                                   where e.EmployeeID == EmpID
                                   && e.CompanyID == CompID
                                   orderby e.Description
                                   select new { e.ExperienceDetailID, e.EmployeeID, e.Company, e.FromDate, e.ToDate, e.Description };
            return GetEmpExperience
                .ToList();
        }

    }
}
