using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class AttendanceStatusReportBO
    {
        AttendanceStatusReportDO AttendanceReportStatus = new AttendanceStatusReportDO(Connections.HUMAN_RESOURCE);
        public object GetDepartmentMaster()
        {
            return AttendanceReportStatus.GetDepartmentMaster();
        }
        public object GetBranches()
        {
            return AttendanceReportStatus.GetBranches();
        }
        public object GetEmploymentLevel()
        {
            return AttendanceReportStatus.GetEmploymentLevel();
        }
        public IEnumerable<vEmployee> GetEmployeeFilterByDept(long DeptID, long branchID, string grouplevel, long empID)
        {
            return AttendanceReportStatus.GetEmployeeFilterByDept(DeptID, branchID, grouplevel, empID);
        }
        public object GetEmployeeTimeInTimeOut(long empID, int month, int year)
        {
            return AttendanceReportStatus.GetEmployeeTimeInTimeOut(empID, month, year);
        }
        public IEnumerable<vAttendanceDetail> GetEmployeesFilterByAttendanceDetail(DateTime fromDate, DateTime toDate, long empID)
        {
            return AttendanceReportStatus.GetEmployeesFilterByAttendanceDetail(fromDate, toDate, empID);
        }
        public int CountEmployeesFilterByAttendanceMaster(DateTime month, DateTime year, long empID)
        {
            return AttendanceReportStatus.CountEmployeesFilterByAttendanceMaster(month, year, empID);
        }
        public IEnumerable<vAttendanceDetail> GetEmployeesFilterByAttendanceMaster(DateTime month, DateTime year, long empID)
        {
            return AttendanceReportStatus.GetEmployeesFilterByAttendanceMaster(month, year, empID);
        }
        public IEnumerable<vWeekOffDay> GetWeekOffDayByEmployeeId(DateTime fromDate, DateTime toDate, long empID)
        {
            return AttendanceReportStatus.GetWeekOffDayByEmployeeId(fromDate, toDate, empID);
        }
        public IEnumerable<vHoliday> GetHolidayByEmployeeId(DateTime fromDate, DateTime toDate, long empID)
        {
            return AttendanceReportStatus.GetHolidayByEmployeeId(fromDate, toDate, empID);
        }
        public IEnumerable<vLeave> GetLeaveByEmployeeId(DateTime fromDate, DateTime toDate, long empID)
        {
            return AttendanceReportStatus.GetLeaveByEmployeeId(fromDate, toDate, empID);
        }
        public long? GetLeaveCountSubstractWeekOffDay(DateTime fromDate, DateTime toDate, long empID, long leaveTypeId)
        {
            return AttendanceReportStatus.GetLeaveCountSubstractWeekOffDay(fromDate, toDate, empID, leaveTypeId);
        }
        public int? CountAdditionalLeaveByEmployeeId(DateTime fromDate, long empID)
        {
            return AttendanceReportStatus.CountAdditionalLeaveByEmployeeId(fromDate, empID);
        }
        public int? CountDeductionLeaveByEmployeeId(DateTime fromDate, long empID)
        {
            return AttendanceReportStatus.CountDeductionLeaveByEmployeeId(fromDate, empID);
        }
        public int GetWeekOffDayByLeave(DateTime fromDate, DateTime toDate, long empID)
        {
            return AttendanceReportStatus.GetWeekOffDayByLeave(fromDate, toDate, empID);
        }
        public decimal CountLeaveEntitled(long empId, long leaveTypeId)
        {
            return AttendanceReportStatus.CountLeaveEntitled(empId, leaveTypeId);
        }
    }
}
