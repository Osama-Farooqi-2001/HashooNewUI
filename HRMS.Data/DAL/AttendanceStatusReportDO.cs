using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using System.Globalization;
using Modules.Common;
using System.Data.Objects;

namespace HRMS.Data.DLL
{
    public class AttendanceStatusReportDO
    {
        private Entities datacontext;
        public AttendanceStatusReportDO(string connectionstring)
        {
            ModelConnection modalcon = new ModelConnection(connectionstring);
            datacontext = new Entities(modalcon.GetConnectionString);
        }
        public object GetDepartmentMaster()
        {
            return (from deptmaster in datacontext.SetupDepartmentMasters
                    where deptmaster.IsActive == true
                    && deptmaster.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    orderby deptmaster.Name
                    select new { deptmaster.DepartmentID, deptmaster.Name })
                    .ToList();
        }
        public object GetBranches()
        {
            return (from deptDetail in datacontext.SetupDepartmentDetails
                    join branch in datacontext.SetupBranchMasters on deptDetail.BranchID equals branch.BranchID
                    where deptDetail.IsActive == true
                    && branch.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    orderby branch.Branch_Name
                    select new { branch.Branch_Name, branch.BranchID })
                    .Distinct()
                    .ToList();
        }
        public object GetEmploymentLevel()
        {
            return (from EmploymentLevel in datacontext.SetupEmploymentLevelMasters
                    where EmploymentLevel.IsActive == true
                    orderby EmploymentLevel.GroupLevel
                    select new { EmploymentLevel.EmploymentLevelID, EmploymentLevel.GroupLevel }).ToList();
        }
        public IEnumerable<vEmployee> GetEmployeeFilterByDept(long DeptID, long branchID, string grouplevel, long empID)
        {
            IEnumerable<vEmployee> employees = from a in datacontext.vEmployees
                                               where a.IsActive == true
                         && a.Department_Id == ((DeptID == 0) ? a.Department_Id : DeptID)
                         && a.Branch_ID == ((branchID == 0) ? a.Branch_ID : branchID)
                         && a.Group_Level == ((grouplevel == "0") ? a.Group_Level : grouplevel)
                         && a.IsActive == true
                         && a.Employee_ID == ((empID == 0) ? a.Employee_ID : empID)
                                               orderby a.EMPLOYEE_NAME
                                               select a;
            return employees.ToList();
        }
        public object GetEmployeeTimeInTimeOut(long empID, int month, int year)
        {
            var employees = (from employeePersonal in datacontext.EmployeePersonalMasters
                             join employeeCompany in datacontext.SetupEmployeeCompanyMasters on employeePersonal.EmployeeID equals employeeCompany.EmployeeID
                             join attendance in datacontext.HRAttendances on employeePersonal.EmployeeID equals attendance.Employee_ID into temp1
                             from attendance in temp1.DefaultIfEmpty()
                             orderby attendance.Time_In
                             where attendance.Time_In.Value.Month == month
                             && attendance.Time_In.Value.Year == year
                             && employeeCompany.EmployeeID == ((empID == 0) ? employeeCompany.EmployeeID : empID)
                             && employeePersonal.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             && employeeCompany.EffectiveDate == (from employeeCompany1 in datacontext.SetupEmployeeCompanyMasters
                                                                  where employeeCompany1.EmployeeID == employeeCompany.EmployeeID
                                                                  select employeeCompany1.EffectiveDate).Max()
                             select new
                             {
                                 EmployeeName = employeePersonal.FirstName + (employeePersonal.MiddleName == null ? (" " + employeePersonal.LastName) : (" " + employeePersonal.MiddleName + " ") + employeePersonal.LastName),
                                 attendance.Time_In,
                                 attendance.Time_Out
                             }).ToList();
            return employees;
        }
        public IEnumerable<vAttendanceDetail> GetEmployeesFilterByAttendanceDetail(DateTime fromDate, DateTime toDate, long empID)
        {
            IEnumerable<vAttendanceDetail> employees = from a in datacontext.vAttendanceDetails
                                                       where a.EMPLOYEE_ID == empID
                                                       && (a.TIME_IN.Value >= fromDate && a.TIME_IN.Value <= toDate)
                                                       select a;
            return employees;
        }
        public IEnumerable<vAttendanceDetail> GetEmployeesFilterByAttendanceMaster(DateTime month, DateTime year, long empID)
        {
            IEnumerable<vAttendanceDetail> employees = from a in datacontext.vAttendanceDetails
                                                       where a.EMPLOYEE_ID == empID
                                                       && (a.TIME_IN.Value.Month == month.Month && a.TIME_IN.Value.Year == year.Year)
                                                       select a;
            return employees;
        }
        public int CountEmployeesFilterByAttendanceMaster(DateTime month, DateTime year, long empID)
        {
            var employees = from a in datacontext.HRAttendances
                            where a.Employee_ID == empID
                            && (a.Time_In.Value.Month == month.Month && a.Time_In.Value.Year == year.Year)
                            select a;
            return employees.Count();
        }
        public IEnumerable<vWeekOffDay> GetWeekOffDayByEmployeeId(DateTime fromDate, DateTime toDate, long empID)
        {
            IEnumerable<vWeekOffDay> weekoffday = from w in datacontext.vWeekOffDays
                                                  where w.Employee_ID == empID
                                                  && w.Week_Date >= fromDate && w.Week_Date <= toDate
                                                  orderby w.Week_Date, w.Effective_Date
                                                  select w;
            return weekoffday;
        }
        public IEnumerable<vHoliday> GetHolidayByEmployeeId(DateTime fromDate, DateTime toDate, long empID)
        {
            IEnumerable<vHoliday> holiday = from h in datacontext.vHolidays
                                            where h.Employee_ID == empID
                                            && h.From_Date >= fromDate && h.From_Date <= toDate
                                            orderby h.From_Date, h.Effective_Date
                                            select h;
            return holiday;
        }
        public IEnumerable<vLeave> GetLeaveByEmployeeId(DateTime fromDate, DateTime toDate, long empID)
        {
            IEnumerable<vLeave> Leave = from l in datacontext.vLeaves
                                        where l.Employee_ID == empID
                                        && l.Leave_From_Date >= fromDate && l.Leave_To_Date <= toDate
                                        && l.Company_ID == UserProfileInfo.GetProfile.CompanyID
                                        && l.Status_ID == 1
                                        orderby l.Leave_From_Date
                                        select l;
            return Leave;
        }
        public long? GetLeaveCountSubstractWeekOffDay(DateTime fromDate, DateTime toDate, long empID, long leaveTypeId)
        {
            ObjectResult<long?> result;
            result = datacontext.CountTotalLeaveBetweenDays(empID, UserProfileInfo.GetProfile.CompanyID, 1, fromDate, toDate, leaveTypeId);
            return result
                .FirstOrDefault();
        }
        public int? CountAdditionalLeaveByEmployeeId(DateTime fromDate, long empID)
        {
            ObjectResult<int?> result;
            result = datacontext.AdditionalLeavesCount(
                empID,
                UserProfileInfo.GetProfile.CompanyID,
                fromDate);
            return result
                .FirstOrDefault();
        }
        public int? CountDeductionLeaveByEmployeeId(DateTime fromDate, long empID)
        {
            ObjectResult<int?> result;
            result = datacontext.DeductionLeavesCount(
                empID,
                UserProfileInfo.GetProfile.CompanyID,
                fromDate);
            return result
                .FirstOrDefault();
        }
        public int GetWeekOffDayByLeave(DateTime fromDate, DateTime toDate, long empID)
        {
            var weekoffday = from w in datacontext.vWeekOffDays
                             where w.Employee_ID == empID
                             && w.Week_Date >= fromDate && w.Week_Date <= toDate
                             select w;
            return weekoffday
                .Count();
        }
        public decimal CountLeaveEntitled(long empId, long leaveTypeId)
        {
            ObjectResult<decimal?> result;
            result = datacontext.CountEntitledLeavesFromAttendanceSummaryReport(empId, leaveTypeId, UserProfileInfo.GetProfile.CompanyID);
            return result
                .First().Value;
        }
    }
}
