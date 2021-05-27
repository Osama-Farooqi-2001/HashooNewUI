using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class MasterDepartmentDO
    {
        private Entities dbContext;
        public MasterDepartmentDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dbContext = new Entities(modConn.GetConnectionString);
        }
        public object GetBusinessUnit()
        {
            var businessunit = from bu in dbContext.SetupBusinessUnitMasters
                               where bu.IsActive == true && bu.CompanyID == UserProfileInfo.GetProfile.CompanyID
                               orderby bu.BusinessUnitName
                               select new { bu.BusinessUnitID, bu.BusinessUnitName };
            return businessunit.ToList();
        }
        public object GetCharOfAccountData(string CoaName)
        {
            return (from a in dbContext.ChartOfAccounts
                    from j in dbContext.EmployeePersonalMasters.Where(e => a.COAID == e.COAID).DefaultIfEmpty()
                    where a.COAName.Contains(CoaName.ToUpper()) || a.COAName.Contains(CoaName)
                    && a.COALevel == 5 && a.IsActive == true
                    orderby a.COAName
                    select new { a.COAID, a.COAName }).ToList();
        }
        public object fillDepartmenDataInGrid(int startRowIndex, int maximumRows)
        {
            var GetDept = from dept in dbContext.SetupDepartmentMasters
                          join bu in dbContext.SetupBusinessUnitMasters.Where(b => b.BusinessUnitID != null) on dept.BusinessUnitID equals bu.BusinessUnitID into temp1
                          from b in temp1.DefaultIfEmpty()
                          where dept.CompanyID == UserProfileInfo.GetProfile.CompanyID
                          orderby dept.Name
                          select new { dept.Name,
                              dept.DepartmentID,
                              dept.IsActive,
                              b.BusinessUnitName,
                              dept.COAID };
            return GetDept
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountDepartmenDataInGrid(int startRowIndex, int maximumRows)
        {
            var GetDept = from dept in dbContext.SetupDepartmentMasters
                          join bu in dbContext.SetupBusinessUnitMasters.Where(b => b.BusinessUnitID != null) on dept.BusinessUnitID equals bu.BusinessUnitID into temp1
                          from b in temp1.DefaultIfEmpty()
                          join coa in dbContext.ChartOfAccounts.Where(c => c.COAID != null) on dept.COAID equals coa.COAID into temp
                          from c in temp.DefaultIfEmpty()
                          where dept.CompanyID == UserProfileInfo.GetProfile.CompanyID
                          select dept;
            return GetDept
                .Count();
        }
        public int InsertDepartment(SetupDepartmentMaster DeptRecord)
        {
            dbContext.SetupDepartmentMasters.Add(DeptRecord);
            int result = dbContext.SaveChanges();
            return result;
        }
        public SetupDepartmentMaster GetDeptDataByID(long deptid)
        {
            return dbContext.SetupDepartmentMasters.Where(d => d.DepartmentID == deptid).First();
        }
        public SetupBusinessUnitMaster GetBussinessUnitByID(long BusinessUnitID)
        {
            return dbContext.SetupBusinessUnitMasters.Where(d => d.BusinessUnitID == BusinessUnitID).First();
        }
        public int UpdateDepartment(SetupDepartmentMaster DepartmentRecord)
        {
            int result = 0;
            try
            {
                dbContext.Entry(DepartmentRecord).State = System.Data.EntityState.Modified;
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
    }
}
