using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class MasterSubDivisionDO
    {
        private Entities dataContext;
        public MasterSubDivisionDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
        }
        public object GetDepartment() 
        {
            return (from d in dataContext.SetupDepartmentMasters
                    where d.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    orderby d.Name
                    select new { d.DepartmentID, d.Name }).ToList();
        }

        public object GetSubDivision(int startRowIndex, int maximumRows) 
        {
            var GetSDivision = from s in dataContext.SetupSubDivisionMasters
                               join j in dataContext.SetupDepartmentMasters on s.DepartmentID equals j.DepartmentID
                               orderby s.SubDivisionName
                               select new { s.SubDivisionID, s.SubDivisionName, s.DepartmentID, s.IsActive, j.Name };
            return GetSDivision
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountSubDivision(int startRowIndex, int maximumRows)
        {
            var GetSDivision = from s in dataContext.SetupSubDivisionMasters
                               join j in dataContext.SetupDepartmentMasters on s.DepartmentID equals j.DepartmentID
                               select s;
            return GetSDivision
                .Count();
        }
        
        public SetupSubDivisionMaster GetSubDivisionByID(long SubDivisionID)
        {
            return dataContext.SetupSubDivisionMasters.Where(s => s.SubDivisionID == SubDivisionID).First();
        }
        public long InsertSubDivision(SetupSubDivisionMaster SubDivision)
        {
            dataContext.SetupSubDivisionMasters.Add(SubDivision);
            return dataContext.SaveChanges();
        }
        public long UpdateSubDivision(SetupSubDivisionMaster SubDivision)
        {
            int result = 0;
            try
            {
                dataContext.Entry(SubDivision).State = System.Data.EntityState.Modified;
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
    }
}
