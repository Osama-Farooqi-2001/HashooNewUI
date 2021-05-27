using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HRMS.Data.DLL
{
    public class MasterEmployeeSupervisorDO
    {
        private Entities dataContext;
        public MasterEmployeeSupervisorDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
        }
        public object GetEmpSupervisor(int startRowIndex, int maximumRows, long empID, long compID) 
        {
            var GetEmpSupervisor = from j in dataContext.SetupEmployeeSupervisorMasters
                                   join e in dataContext.EmployeePersonalMasters on j.EmployeeID equals e.EmployeeID
                                   where e.EmployeeID == ((empID == 0) ? e.EmployeeID : empID) && e.CompanyID == compID                  
                                   orderby e.FirstName, e.LastName
                                   select new { j.EmployeeID, j.EmployeeSupervisorMasterID, name = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName), j.EffectiveDate };
            return GetEmpSupervisor
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountEmpSupervisor(int startRowIndex, int maximumRows, long empID, long compID)
        {
            var GetEmpSupervisor = from j in dataContext.SetupEmployeeSupervisorMasters
                                   join e in dataContext.EmployeePersonalMasters on j.EmployeeID equals e.EmployeeID
                                   where e.EmployeeID == ((empID == 0) ? e.EmployeeID : empID) && e.CompanyID == compID                  
                                   select j;
            return GetEmpSupervisor
                .Count();
        }       
        public object GetEmpSupervisorDetail(long SupervisorID)
        {
            return (from s in dataContext.SetupEmployeeSupervisorDetails
                    join j in dataContext.EmployeePersonalMasters on s.ReportToEmployee_ID equals j.EmployeeID
                    where s.EmployeeSupervisorMasterID == SupervisorID
                    select new { s.EmployeeSupervisorDetailID, s.EmployeeSupervisorMasterID,
                                 EmpName = j.FirstName + (j.MiddleName == null ? (" " + j.LastName) : (" " + j.MiddleName + " ") + j.LastName)
                    }).ToList();
        }
        public IEnumerable<SetupEmployeeSupervisorDetail> GetEmpSupervisordetail(long EmpSupervisorID)
        {
            return (from d in dataContext.SetupEmployeeSupervisorDetails
                   // join j in dataContext.EmployeePersonalMasters on d.ReportToEmployee_ID equals j.EmployeeID
                    where d.EmployeeSupervisorMasterID == EmpSupervisorID
                    select d).ToList();           
        }
        public SetupEmployeeSupervisorMaster GetEmpSupervisorByID(long EmpSupervisorID) 
        {
            return dataContext.SetupEmployeeSupervisorMasters.Where(j => j.EmployeeSupervisorMasterID == EmpSupervisorID).First();
        }
        public SetupEmployeeSupervisorDetail GetEmpSupervisorDetailByID(long EmpSupervisorDetailID)
        {
            return dataContext.SetupEmployeeSupervisorDetails.Where(j => j.EmployeeSupervisorDetailID == EmpSupervisorDetailID).First();
        }
        public long InsertEmpSupervisor(SetupEmployeeSupervisorMaster EmpSupervisor)
        {
            dataContext.SetupEmployeeSupervisorMasters.Add(EmpSupervisor);
            return dataContext.SaveChanges();
        }
        public long UpdateEmpSupervisor(SetupEmployeeSupervisorMaster EmpSupervisor)
        {
            int result = 0;
            try
            {
                dataContext.Entry(EmpSupervisor).State = System.Data.EntityState.Modified;
                result = dataContext.SaveChanges();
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
        public long InsertEmpSupervisorDetail(SetupEmployeeSupervisorDetail EmpSupervisorDetail)
        {
            dataContext.SetupEmployeeSupervisorDetails.Add(EmpSupervisorDetail);
            return dataContext.SaveChanges();
        }
        public long UpdateEmpSupervisorDetail(SetupEmployeeSupervisorDetail EmpSupervisorDetail)
        {
            int result = 0;
            try
            {
                dataContext.Entry(EmpSupervisorDetail).State = System.Data.EntityState.Modified;
                result = dataContext.SaveChanges();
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
        public object DeleteSpDetail(long Id)
        {
            var query = dataContext.SetupEmployeeSupervisorDetails.First(s => s.EmployeeSupervisorDetailID == Id);
            dataContext.SetupEmployeeSupervisorDetails.Remove(query);
            return dataContext.SaveChanges();
        }
    }
}
