using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class MasterBusinessUnitDO
    {
        private Entities datacontext;
        public MasterBusinessUnitDO(string connectionstring)
        {
            ModelConnection modalcon = new ModelConnection(connectionstring);
            datacontext = new Entities(modalcon.GetConnectionString);
        }
        public object GetCompany() 
        {
            return datacontext.SetupCompanyMasters.Where(c => c.IsActive == true).ToList();
        }
        public long InsertBusinessUnit(SetupBusinessUnitMaster BunitMaster)
        {
            datacontext.SetupBusinessUnitMasters.Add(BunitMaster);
            return datacontext.SaveChanges();
        }
        public long UpdateBusinessUnit(SetupBusinessUnitMaster BunitMaster)
        {
            int result = 0;
            try
            {
                datacontext.Entry(BunitMaster).State = System.Data.EntityState.Modified;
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
        public object GetBusinessUnitData(int startRowIndex, int maximumRows) 
        {
            var GetBussiness = from b in datacontext.SetupBusinessUnitMasters
                               join j in datacontext.SetupCompanyMasters on b.CompanyID equals j.CompanyID
                               where b.CompanyID == UserProfileInfo.GetProfile.CompanyID
                               orderby b.BusinessUnitName
                               select new { b.BusinessUnitID, b.BusinessUnitName, b.CompanyID, j.CompanyName, b.IsActive };
                   return GetBussiness
                       .Skip(startRowIndex)
                       .Take(maximumRows)
                       .ToList();             
        }
        public int CountBusinessUnitData(int startRowIndex, int maximumRows) 
        {
            var GetBussiness = from b in datacontext.SetupBusinessUnitMasters
                               join j in datacontext.SetupCompanyMasters on b.CompanyID equals j.CompanyID
                               where b.CompanyID == UserProfileInfo.GetProfile.CompanyID
                               select b;
            return GetBussiness
                 .Count();      
        }      
        public SetupBusinessUnitMaster GetBusinessUnitDataByID(long BunitID)
        {
            return datacontext.SetupBusinessUnitMasters.Where(b => b.BusinessUnitID == BunitID).First();
        }
    }
}
