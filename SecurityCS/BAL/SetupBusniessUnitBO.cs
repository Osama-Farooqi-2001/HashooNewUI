using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SecurityCS.DAL;
using Modules.Common;
using System.Data;
using System.Data.SqlClient;
using System.Collections;


namespace SecurityCS.BAL
{
    public class SetupBusniessUnitBO
    {
        SetupBusniessUnitDO SBUDO = new SetupBusniessUnitDO(Connections.SECURITY);

        public string InsertRecords(string BusinessName, string BusinessCode, string PreparedBy, DateTime PreparedDate, bool IsActive, int CompanyID)
        {
            string _RetVal = null;
            _RetVal = SBUDO.InsertRecords(BusinessName, BusinessCode, PreparedBy, PreparedDate, IsActive, CompanyID);
            return _RetVal;
        }
        public string UpdateRecords(int BusinessID, string BusinessName, string BusinessCode, string ModifiedBy, DateTime ModifiedDate, bool IsActive, int CompanyID)
        {
            string _RetVal = null;
            _RetVal = SBUDO.UpdateRecords(BusinessID, BusinessName, BusinessCode, ModifiedBy, ModifiedDate, IsActive, CompanyID);
            return _RetVal;
        }
        public Result GetAllRecords(int _startRowIndex, int _pageSize, string _Business_Name)
        {
            return SBUDO.GetAllRecords(_startRowIndex, _pageSize, _Business_Name);
        }
       
    }
}
