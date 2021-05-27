using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class ManualAttendanceBO
    {
        private ManualAttendanceDO companyDO = new ManualAttendanceDO(Connections.HUMAN_RESOURCE); 
        public object GetDepartmentDetail()
        {
            return companyDO.GetDepartmentDetail();
        }
        public object GetEmploymentStatus()
        {
            return companyDO.GetEmploymentStatus();
        }
        public object GetEmploymentLevel()
        {
            return companyDO.GetEmploymentLevel();
        }
        public object SearchEmployeePersonal(string name)
        {
            return companyDO.SearchEmployeePersonal(name);
        }
        public object SearchEmployeePersonalUserID(string name)
        {
            return companyDO.SearchEmployeePersonalUserID(name);
        }
        public object GetEmployeesFilterByDept(long DeptID, long branchID, string groupLevel, long empID)
        {
            return companyDO.GetEmployeesFilterByDept(DeptID, branchID, groupLevel, empID);
        }
        public int InsertAttendance(HRAttendance AttendanceRecord)
        {
            return companyDO.InsertAttendance(AttendanceRecord);

        }
        public object GetEmployees()
        {
            return companyDO.GetEmployees();
        }
        public object GetHalfAttendanceStatus()
        {
            return companyDO.GetHalfAttendanceStatus();
        }
        public object GetEmployeeCompanyData(long empid,string FromDate,string ToDate)
        {
            return companyDO.GetEmployeeCompanyData(empid,FromDate,ToDate);
        }
        public SetupEmployeeCompanyMaster GetEmployeeCompanyDetailsByID(long id)
        {
            return companyDO.GetEmployeeCompanyDetailsByID(id);
        }
        public long InsertEmployeeInShift(List<HRAttendance> AttendanceRecord)
        {
            return companyDO.InsertEmployeeInShift(AttendanceRecord);
        }
        public IEnumerable<HRAttendance> GetAttendanceByEmployeeIdsAndDate(List<long> employeeIds, DateTime fromDate, DateTime toDate)
        {
            return companyDO.GetAttendanceByEmployeeIdsAndDate(employeeIds, fromDate, toDate);
        }
        public HRAttendance GetAttendancesByID(long id)
        {
            return companyDO.GetAttendancesByID(id);
        }
        public int UpdateAttendance(HRAttendance DepartmentRecord)
        {
            return companyDO.UpdateAttendance(DepartmentRecord);

        }
        public HRAttendance GetAttendanceDataByID(long id)
        {
            return companyDO.GetAttendanceDataByID(id);
        }
        public IEnumerable<vAttendancePolicy> GetEmployeePolicies(DateTime toDate, List<long> empID)
        {
            return companyDO.GetEmployeePolicies(toDate, empID);
        }
    }
}
