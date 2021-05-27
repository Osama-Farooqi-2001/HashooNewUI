using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class AttendanceReportBO
    {
        AttendanceReportDO AttendanceReport = new AttendanceReportDO(Connections.HUMAN_RESOURCE);
        public object GetDepartmentMaster()
        {
            return AttendanceReport.GetDepartmentMaster();
        }
        public object GetBranches()
        {
            return AttendanceReport.GetBranches();
        }
        public object GetEmploymentLevel()
        {
            return AttendanceReport.GetEmploymentLevel();
        }
        public IEnumerable<vEmployee> GetEmployeeFilterByDept(long DeptID, long branchID, string grouplevel)
        {
            return AttendanceReport.GetEmployeeFilterByDept(DeptID, branchID, grouplevel);
        }
        public object GetEmployeeTimeInTimeOut(long empID, int month, int year)
        {
            return AttendanceReport.GetEmployeeTimeInTimeOut(empID, month, year);
        }
        public object GetEmployeeTimeInTimeOut(long empID, DateTime date, TimeSpan timeIn)
        {
            return AttendanceReport.GetEmployeeTimeInTimeOut(empID, date, timeIn);
        }
        public IEnumerable<vAttendanceDetail> GetEmployeesFilterByAttendanceDetail(DateTime fromDate, DateTime toDate, long empID)
        {
            return AttendanceReport.GetEmployeesFilterByAttendanceDetail(fromDate, toDate, empID);
        }
        public IEnumerable<vAttendanceDetail> GetEmployeesFilterByAttendanceMaster(DateTime month, DateTime year, long empID)
        {
            return AttendanceReport.GetEmployeesFilterByAttendanceMaster(month, year, empID);
        }
        public IEnumerable<vWeekOffDay> GetWeekOffDayByEmployeeId(DateTime fromDate, DateTime toDate, long empID)
        {
            return AttendanceReport.GetWeekOffDayByEmployeeId(fromDate, toDate, empID);
        }
        public IEnumerable<vHoliday> GetHolidayByEmployeeId(DateTime fromDate, DateTime toDate, long empID)
        {
            return AttendanceReport.GetHolidayByEmployeeId(fromDate, toDate, empID);
        }
        public IEnumerable<vLeave> GetLeaveByEmployeeId(DateTime fromDate, DateTime toDate, long empID)
        {
            return AttendanceReport.GetLeaveByEmployeeId(fromDate, toDate, empID);
        }
    }
}
