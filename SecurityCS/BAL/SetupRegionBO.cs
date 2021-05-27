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
    public class SetupRegionBO
    {
        SetupRegionDO SRDO = new SetupRegionDO(Connections.SECURITY);

        public string InsertRecords(string RegionName, string RegionCode, string PreparedBy, DateTime PreparedDate, bool IsActive, int Country)
        {
            string _RetVal = null;
            _RetVal = SRDO.InsertRecords(RegionName, RegionCode, PreparedBy, PreparedDate, IsActive, Country);
            return _RetVal;
        }
        public string UpdateRecords(int RegionID, string RegionName, string RegionCode, string ModifiedBy, DateTime ModifiedDate, bool IsActive, int Country)
        {
            string _RetVal = null;
            _RetVal = SRDO.UpdateRecords(RegionID,RegionName, RegionCode, ModifiedBy, ModifiedDate,  IsActive, Country);
            return _RetVal;
        }
        public Result GetAllRecords(int _startRowIndex, int _pageSize, string _Region_Name)
        {
            return SRDO.GetAllRecords(_startRowIndex, _pageSize, _Region_Name);
        }
       
    }
}
