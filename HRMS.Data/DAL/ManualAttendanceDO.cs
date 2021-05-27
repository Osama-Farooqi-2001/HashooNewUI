using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using System.Globalization;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class ManualAttendanceDO
    {
        private Entities dbContext;
        public ManualAttendanceDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dbContext = new Entities(modConn.GetConnectionString);
        }
        public object GetDepartmentDetail()
        {
            var departmentdetail = from deptDetail in dbContext.SetupDepartmentDetails
                                   join dept in dbContext.SetupDepartmentMasters on deptDetail.DepartmentID equals dept.DepartmentID
                                   join branch in dbContext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID
                                   join businessUnit in dbContext.SetupBusinessUnitMasters on dept.BusinessUnitID equals businessUnit.BusinessUnitID
                                   where deptDetail.IsActive == true && branch.CompanyID == UserProfileInfo.GetProfile.CompanyID
                                   orderby deptDetail.DepartmentDetailID
                                   select new { deptDetail.DepartmentDetailID, department_Name = dept.Name + " " + businessUnit.BusinessUnitName + " " + branch.Branch_Name };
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
                            where EmployeePersonal.IsActive == true //&& (EmployeePersonal.First_Name + EmployeePersonal.Middle_Name + EmployeePersonal.Last_Name) != null
                            orderby EmployeePersonal.FirstName, EmployeePersonal.LastName
                            select new { EmployeePersonal.EmployeeID, EmployeeName = EmployeePersonal.FirstName + (EmployeePersonal.MiddleName == null ? (" " + EmployeePersonal.LastName) : (" " + EmployeePersonal.MiddleName + " ") + EmployeePersonal.LastName) };
            return employees.ToList();
        }
        public object GetEmployeesFilterByDept(long DeptID, long branchID, string groupLevel, long empID)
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
        public object GetEmployeeCompanyData(long empid, string FromDate, string ToDate)
        {
            CultureInfo ci = new CultureInfo("en-GB");
            DateTime dateFrom, dateTo = new DateTime();
            dateFrom = Convert.ToDateTime(FromDate, ci);
            dateTo = Convert.ToDateTime(ToDate + " 11:59:59 PM", ci);
            var employeeattendancedata = from empattendance in dbContext.HRAttendances
                                         join employeecompany in dbContext.SetupEmployeeCompanyMasters on empattendance.Employee_ID equals employeecompany.EmployeeID
                                         join employeepersonal in dbContext.EmployeePersonalMasters on employeecompany.EmployeeID equals employeepersonal.EmployeeID
                                         join deptDetail in dbContext.SetupDepartmentDetails on employeecompany.DepartmentDetailID equals deptDetail.DepartmentDetailID
                                         join deptmaster in dbContext.SetupDepartmentMasters on deptDetail.DepartmentID equals deptmaster.DepartmentID

                                         join branchmaster in dbContext.SetupBranchMasters on deptDetail.BranchID equals branchmaster.BranchID into temp4
                                         from branchmaster in temp4.DefaultIfEmpty()

                                         join businessunitmaster in dbContext.SetupBusinessUnitMasters on deptmaster.BusinessUnitID equals businessunitmaster.BusinessUnitID into temp6
                                         from businessunitmaster in temp6.DefaultIfEmpty()

                                         join employmentlevel in dbContext.SetupEmploymentLevelMasters on employeecompany.GroupLevel equals employmentlevel.GroupLevel into temp7
                                         from employmentlevel in temp7.DefaultIfEmpty()

                                         join employmentstatus in dbContext.EmploymentStatusMasters on employeecompany.EmploymentStatusID equals employmentstatus.EmploymentStatusID into temp8
                                         from employmentstatus in temp8.DefaultIfEmpty()

                                         join AttendanceStatus1 in dbContext.SetupAttendanceStatusMasters on empattendance.First_Half_Attendance_Status_ID equals AttendanceStatus1.AttendanceStatusID into temp9
                                         from AttendanceStatus1 in temp9.DefaultIfEmpty()

                                         join AttendanceStatus2 in dbContext.SetupAttendanceStatusMasters on empattendance.Second_Half_Attendance_Status_ID equals AttendanceStatus2.AttendanceStatusID into temp10
                                         from AttendanceStatus2 in temp10.DefaultIfEmpty()

                                         where employeecompany.IsActive == true
                                         && employeecompany.EmployeeID == ((empid == 0) ? employeecompany.EmployeeID : empid)
                                         && (empattendance.Time_In >= dateFrom && empattendance.Time_In <= dateTo)
                                         && employeecompany.EffectiveDate == (from employeeCompany1 in dbContext.SetupEmployeeCompanyMasters
                                                                              where employeeCompany1.EmployeeID == employeecompany.EmployeeID
                                                                              select employeeCompany1.EffectiveDate).Max()
                                         orderby empattendance.Time_In
                                         select new { empattendance.Time_In, empattendance.Time_Out, empattendance.Comment, AttendanceStatus1 = AttendanceStatus1.AttendanceStatusName, AttendanceStatus2 = AttendanceStatus2.AttendanceStatusName, empattendance.Attendance_ID, empattendance.First_Half_Attendance_Status_ID, employeecompany.EmployeeCompanyID, employeepersonal.EmployeeID, EmployeeName = employeepersonal.FirstName + (employeepersonal.MiddleName == null ? (" " + employeepersonal.LastName) : (" " + employeepersonal.MiddleName + " ") + employeepersonal.LastName), employeecompany.Designation, deptDetail.DepartmentDetailID, department_Name = deptmaster.Name + " " + businessunitmaster.BusinessUnitName + " " + branchmaster.Branch_Name, employmentlevel.EmploymentLevelName, employmentstatus.EmploymentStatusName, employeecompany.EffectiveDate, status = empattendance.Status_ID == 0 ? false : true };
            return employeeattendancedata.ToList();
        }
        public SetupEmployeeCompanyMaster GetEmployeeCompanyDetailsByID(long id)
        {
            return (from e in dbContext.SetupEmployeeCompanyMasters
                    where e.EmployeeCompanyID == id
                    select e).First();
        }
        public HRAttendance GetAttendancesByID(long id)
        {
            return (from e in dbContext.HRAttendances
                    where e.Attendance_ID == id
                    select e).First();
        }
        public object GetHalfAttendanceStatus()
        {
            var AttendanceStatus = from attendancestatus in dbContext.SetupAttendanceStatusMasters
                                   where attendancestatus.CompanyID == UserProfileInfo.GetProfile.CompanyID
                                   orderby attendancestatus.AttendanceStatusName
                                   select new { attendancestatus.AttendanceStatusID, attendancestatus.AttendanceStatusName };
            return AttendanceStatus.ToList();
        }
        public int InsertAttendance(HRAttendance AttendanceRecord)
        {
            dbContext.HRAttendances.Add(AttendanceRecord);
            int result = dbContext.SaveChanges();
            return result;
        }
        public long InsertEmployeeInShift(List<HRAttendance> Attendances)
        {
            foreach (HRAttendance EmpRecord in Attendances) dbContext.HRAttendances.Add(EmpRecord);
            int result = dbContext.SaveChanges();
            return result;
        }
        public IEnumerable<HRAttendance> GetAttendanceByEmployeeIdsAndDate(List<long> employeeIds, DateTime fromDate, DateTime toDate)
        {
            return dbContext.HRAttendances.Where(a => employeeIds.Contains(a.Employee_ID) && (a.Time_In >= fromDate && a.Time_Out <= toDate)).ToList();
        }
        public HRAttendance GetAttendanceDataByID(long id)
        {
            return dbContext.HRAttendances.Where(d => d.Attendance_ID == id).First();
        }
        public int UpdateAttendance(HRAttendance AttendanceRecord)
        {

            int result = 0;
            try
            {
                dbContext.Entry(AttendanceRecord).State = System.Data.EntityState.Modified;
                result = dbContext.SaveChanges();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException dex)
            {
                foreach (var validationerrors in dex.EntityValidationErrors)
                {
                    foreach (var validationerror in validationerrors.ValidationErrors)
                    {
                        string error;
                        error = string.Concat(validationerror.PropertyName, validationerror.ErrorMessage);
                    }
                }
            }
            return result;
        }
        public IEnumerable<vAttendancePolicy> GetEmployeePolicies(DateTime toDate, List<long> empID)
        {
            IEnumerable<vAttendancePolicy> policy = from h in dbContext.vAttendancePolicies
                                                    where empID.Contains(h.Employee_ID) && h.Effective_Date <= toDate
                                                    select h;
            return policy;
        }
    }
}





