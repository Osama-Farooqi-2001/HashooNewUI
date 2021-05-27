using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterEmployeeCompanySetupBO
    {
        private MasterEmployeeCompanySetupDO companyDO = new MasterEmployeeCompanySetupDO(Connections.HUMAN_RESOURCE); 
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
        public int InsertEmployeeCompany(SetupEmployeeCompanyMaster EmployeeRecord)
        {
            return companyDO.InsertEmployeeCompany(EmployeeRecord);
        }
        public int EditEmployeeCompany(SetupEmployeeCompanyMaster EmployeeRecord)
        {
            return companyDO.EditEmployeeCompany(EmployeeRecord);
        }
        public object GetEmployees()
        {
            return companyDO.GetEmployees();
        }
        public object GetEmployeeCompanyData(long empid)
        {
            return companyDO.GetEmployeeCompanyData(empid);
        }
        public SetupEmployeeCompanyMaster GetEmployeeCompanyDetailsByID(long id)
        {
            return companyDO.GetEmployeeCompanyDetailsByID(id);
        }
        public int getEffectiveDateByEmployeeId(long empId, DateTime effectiveDate)
        {
            return companyDO.getEffectiveDateByEmployeeId(empId, effectiveDate);
        }
    }
}
