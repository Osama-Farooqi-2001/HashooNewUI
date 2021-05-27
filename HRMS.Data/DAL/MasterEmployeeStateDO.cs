using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;

namespace HRMS.Data.DLL
{
    public class MasterEmployeeStateDO
    {
        private Entities datacontext;
        public MasterEmployeeStateDO(string connectionstring)
        {
            ModelConnection modalcon = new ModelConnection(connectionstring);
            datacontext = new Entities(modalcon.GetConnectionString);
        }
        public object GetLeavingState() 
        {
            return (from l in datacontext.SetupLeavingStateMasters
                    orderby l.LeavingStateName
                   select new { l.LeavingStateID, l.LeavingStateName }).ToList();
        }
        public object GetEmployeeState(int startRowIndex, int maximumRows, long empID, long compID) 
        {
            var GetEmpState = from e in datacontext.SetupEmployeeStateMasters
                              join emp in datacontext.EmployeePersonalMasters on e.EmployeeID equals emp.EmployeeID
                              join l in datacontext.SetupLeavingStateMasters on e.LeavingStateID equals l.LeavingStateID into temp
                              from s in temp.DefaultIfEmpty()
                              where e.EmployeeID == ((empID == 0) ? e.EmployeeID : empID) && emp.CompanyID == compID
                              orderby emp.FirstName, emp.LastName
                              select new { e.EmployeeStateID, e.EmployeeID, e.JoiningDate, e.LeavingDate, e.LeavingStateID, name = emp.FirstName + (emp.MiddleName == null ? (" " + emp.LastName) : (" " + emp.MiddleName + " ") + emp.LastName), s.LeavingStateName };
            return GetEmpState
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountEmployeeState(int startRowIndex, int maximumRows, long empID, long compID)
        {
            var GetEmpState = from e in datacontext.SetupEmployeeStateMasters
                              join emp in datacontext.EmployeePersonalMasters on e.EmployeeID equals emp.EmployeeID
                              join l in datacontext.SetupLeavingStateMasters.Where(s => s.LeavingStateID != null) on e.LeavingStateID equals l.LeavingStateID into temp
                              from s in temp.DefaultIfEmpty()
                              where e.EmployeeID == ((empID == 0) ? e.EmployeeID : empID) && emp.CompanyID == compID
                              select e;
            return GetEmpState
                .Count();
        }
        public string GetEmployeementSatusByID(long EmpStatusID)
        {
            return datacontext.EmploymentStatusMasters.Where(e => e.EmploymentStatusID == EmpStatusID).FirstOrDefault().EmploymentStatusName;
        }
        public SetupEmployeeStateMaster GetEmployeeStateByID(long EmpStateID) 
        {
            return datacontext.SetupEmployeeStateMasters.Where(e => e.EmployeeStateID == EmpStateID).First();
        }
        public long InsertEmployeeStateMaster(SetupEmployeeStateMaster EmpStateMaster)
        {
            int result = 0;
            try
            {
                datacontext.SetupEmployeeStateMasters.Add(EmpStateMaster);
                result = datacontext.SaveChanges();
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
        public long UpdateEmployeeStateMaster(SetupEmployeeStateMaster EmpStateMaster)
        {
            int result = 0;
            try
            {
                datacontext.Entry(EmpStateMaster).State = System.Data.EntityState.Modified;
                result = datacontext.SaveChanges();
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
    