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
    public class AttendanceReportDO
    {
        private Entities datacontext;
        public AttendanceReportDO(string connectionstring)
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

        //GET ALL EMPLOYEES
        public IEnumerable<vEmployee> GetEmployeeFilterByDept(long DeptID, long branchID, string grouplevel)
        {
            IEnumerable<vEmployee> employees = from a in datacontext.vEmployees
                                               where a.Department_Id == ((DeptID == 0) ? a.Department_Id : DeptID)
                                                     && a.Branch_ID == ((branchID == 0) ? a.Branch_ID : branchID)
                                                     && a.Group_Level == ((grouplevel == "0") ? a.Group_Level : grouplevel)
                                               orderby a.EMPLOYEE_NAME
                                               select a;
            return employees.ToList();
        }

        //ATTENDANCE REPORT
        public IEnumerable<vAttendanceDetail> GetEmployeesFilterByAttendanceDetail(DateTime fromDate, DateTime toDate, long empID)
        {
            IEnumerable<vAttendanceDetail> employees = from a in datacontext.vAttendanceDetails
                                                       where a.EMPLOYEE_ID == empID
                                                       && (a.TIME_IN.Value >= fromDate && a.TIME_IN.Value <= toDate)
                                                       select a;
            return employees;
        }

        //ATTENDANCE DETAIL REPORT
        public IEnumerable<vAttendanceDetail> GetEmployeesFilterByAttendanceMaster(DateTime month, DateTime year, long empID)
        {
            IEnumerable<vAttendanceDetail> employees = from a in datacontext.vAttendanceDetails
                                                       where a.EMPLOYEE_ID == empID
                                                       && (a.TIME_IN.Value.Month == month.Month && a.TIME_IN.Value.Year == year.Year)
                                                       select a;
            return employees;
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

        //EMPLOYEE WORKING HOURS REPORT
        public object GetEmployeeTimeInTimeOut(long empID, int month, int year)
        {
            var employees = (from a in datacontext.HRAttendances
                             join c in datacontext.SetupEmployeeCompanyMasters on a.Employee_ID equals c.EmployeeID into tempCompany
                             from c in tempCompany.DefaultIfEmpty()
                             join e in datacontext.EmployeePersonalMasters on c.EmployeeID equals e.EmployeeID into tempPersonal
                             from e in tempPersonal.DefaultIfEmpty()
                             orderby a.Time_In
                             where a.Time_In.Value.Month == month
                             && a.Time_In.Value.Year == year
                             && c.EmployeeID == empID
                             && e.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             && c.EffectiveDate == (from c1 in datacontext.SetupEmployeeCompanyMasters
                                                    where c1.EmployeeID == c.EmployeeID
                                                    select c1.EffectiveDate).Max()
                             select new
                             {
                                 NAME = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName),
                                 a.Time_In,
                                 a.Time_Out
                             });
            return employees
                .ToList();
        }
        public object GetEmployeeTimeInTimeOut(long empID, DateTime date, TimeSpan timeIn)
        {
            ObjectResult<GetEmployeeWorkingHoursInSpecificDateResult> result;
            result = datacontext.GetEmployeeWorkingHoursInSpecificDate(empID, date, timeIn);
            return result
                .ToList();
        }
    }
}