using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterCompanySetupBO
    {
        private MasterCompanySetupDO companysetupDO = new MasterCompanySetupDO(Connections.HUMAN_RESOURCE);
        public int InsertCompany(SetupCompanyMaster CompanyRecord)
        {
            return companysetupDO.InsertCompany(CompanyRecord);

        }
        public SetupCompanyMaster GetCompanyData(long companyid)
         {
             return companysetupDO.GetCompanyData(companyid);    // companysetupDO.GetCompanyData(companyid);
        }

        public object fillCompanyDataInGrid(int startRowIndex, int maximumRows)
        {
            return companysetupDO.fillCompanyDataInGrid(startRowIndex, maximumRows);
        }
        public int CountCompanyDataInGrid(int startRowIndex, int maximumRows)
        {
            return companysetupDO.CountCompanyDataInGrid(startRowIndex, maximumRows);
        }

        
        public int updateCompany(SetupCompanyMaster Company)
          {
              return companysetupDO.updateCompany(Company);    // companysetupDO.GetCompanyData(companyid);
          }
    }
}
