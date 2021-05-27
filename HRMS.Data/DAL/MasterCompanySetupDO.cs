using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class MasterCompanySetupDO
    {
        private Entities dbContext;
        public MasterCompanySetupDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dbContext = new Entities(modConn.GetConnectionString);
        }
        public int InsertCompany(SetupCompanyMaster CompanyRecord)
        {
            dbContext.SetupCompanyMasters.Add(CompanyRecord);
            int result = dbContext.SaveChanges();
            return result;
        }
        public SetupCompanyMaster GetCompanyData(long companyid)
        {
          return ( from company in dbContext.SetupCompanyMasters
                   where company.CompanyID == companyid  //UserProfileInfo.GetProfile.CompanyID
                   orderby company.CompanyName
                   select company).First();
         
        }
        public object fillCompanyDataInGrid(int startRowIndex, int maximumRows)
        {
            var GetCompany = from company in dbContext.SetupCompanyMasters
                             //where company.CompanyID == companyid //UserProfileInfo.GetProfile.CompanyID
                             orderby company.CompanyName
                             select company;
                    return GetCompany
                        .Skip(startRowIndex)
                        .Take(maximumRows)
                        .ToList();           
        }
        public int CountCompanyDataInGrid(int startRowIndex, int maximumRows)
        {
            var GetCompany = from company in dbContext.SetupCompanyMasters
                             //where company.CompanyID == companyid //UserProfileInfo.GetProfile.CompanyID
                             select company;
            return GetCompany
                .Count();
        }
        public int updateCompany(SetupCompanyMaster Company)
        {
              dbContext.SetupCompanyMasters.Attach(Company);
              dbContext.Entry(Company).Property(c => c.CompanyName).IsModified = true;
              dbContext.Entry(Company).Property(c => c.SalesTaxNo).IsModified = true;
              dbContext.Entry(Company).Property(c => c.NTNo).IsModified = true;
              dbContext.Entry(Company).Property(c => c.TradeMark).IsModified = true;
              dbContext.Entry(Company).Property(c => c.CompanyType).IsModified = true;
              dbContext.Entry(Company).Property(c => c.CompanyNature).IsModified = true;
              dbContext.Entry(Company).Property(c => c.RegistrationDate).IsModified = true;
              dbContext.Entry(Company).Property(c => c.RegistrationNo).IsModified = true;
              dbContext.Entry(Company).Property(c => c.OtherInformation).IsModified = true;
              dbContext.Entry(Company).Property(c => c.URL).IsModified = true;
              dbContext.Entry(Company).Property(c => c.RegisteredAddress).IsModified = true;
              dbContext.Entry(Company).Property(c => c.IsActive).IsModified = true;
              dbContext.Entry(Company).Property(c => c.ModifiedByID).IsModified = true;
              dbContext.Entry(Company).Property(c => c.ModifiedDate).IsModified = true;
              int i;
              return i = dbContext.SaveChanges();        
        }
    }
}
