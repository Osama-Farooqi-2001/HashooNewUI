using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;

namespace HRMS.Data.DLL
{
    public class MasterEmployeeJobDescDO
    {
        private Entities dataContext;
        public MasterEmployeeJobDescDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
        }
        public object GetJD(int startRowIndex, int maximumRows, long empID, long compID) 
        {
            var GetJd = from j in dataContext.EmpJobDescriptionMasters
                        join e in dataContext.EmployeePersonalMasters on j.EmployeeID equals e.EmployeeID
                        where e.EmployeeID == ((empID == 0) ? e.EmployeeID : empID) && e.CompanyID == compID
                        orderby e.FirstName, e.LastName, j.EffectiveDate descending
                        select new { j.EmployeeID, j.EmpJDMasterID, name = e.FirstName + (e.MiddleName == null ? (" " + e.LastName) : (" " + e.MiddleName + " ") + e.LastName), j.EffectiveDate };
            return GetJd
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountJD(int startRowIndex, int maximumRows, long empID, long compID)
        {
            var GetJd = from j in dataContext.EmpJobDescriptionMasters
                        join e in dataContext.EmployeePersonalMasters on j.EmployeeID equals e.EmployeeID
                        where e.EmployeeID == ((empID == 0) ? e.EmployeeID : empID) && e.CompanyID == compID
                        select j;
            return GetJd
                .Count();
        }        
        public object GetJobDescriptionDetail(long JdID)
        {
            return (from j in dataContext.EmpJobDescriptionDetails
                   where j.EmpJDMasterID == JdID
                   select new { j.EmpJDDetailID, j.EmpJDMasterID, j.JobDescription }).ToList();
        }
        public IEnumerable<EmpJobDescriptionDetail> GetJDdetail(long EmpJDid)
        {
            return (from d in dataContext.EmpJobDescriptionDetails
                    where d.EmpJDMasterID == EmpJDid
                    select d).ToList();
        }
        public EmpJobDescriptionMaster GetJDByID(long JdID) 
        {
            return dataContext.EmpJobDescriptionMasters.Where(j => j.EmpJDMasterID == JdID).First();
        }
        public EmpJobDescriptionDetail GetJDdetailByID(long JdDetailID)
        {
            return dataContext.EmpJobDescriptionDetails.Where(j => j.EmpJDDetailID == JdDetailID).First();
        }
        public long InsertJD(EmpJobDescriptionMaster EmpJD)
        {
            dataContext.EmpJobDescriptionMasters.Add(EmpJD);
            return dataContext.SaveChanges();
        }
        public long UpdateJD(EmpJobDescriptionMaster EmpJD)
        {
            int result = 0;
            try
            {
                dataContext.Entry(EmpJD).State = System.Data.EntityState.Modified;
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
        public long InsertJDdetail(EmpJobDescriptionDetail EmpJobDescription)
        {
            dataContext.EmpJobDescriptionDetails.Add(EmpJobDescription);
            int result = dataContext.SaveChanges();
            return result != 0 ? EmpJobDescription.EmpJDDetailID : result;
        }
        public long UpdateJDdetail(EmpJobDescriptionDetail EmpJobDescription)
        {
            int result = 0;
            try
            {
                dataContext.Entry(EmpJobDescription).State = System.Data.EntityState.Modified;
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
        public object DeleteJdDetail(long Id)
        {
            var query = dataContext.EmpJobDescriptionDetails.First(j=> j.EmpJDDetailID == Id);
            dataContext.EmpJobDescriptionDetails.Remove(query);
            
            return dataContext.SaveChanges();
        }
    }
}
