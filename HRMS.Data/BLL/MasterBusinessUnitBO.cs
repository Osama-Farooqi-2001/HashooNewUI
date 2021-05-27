using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterBusinessUnitBO
    {
        MasterBusinessUnitDO BusinessUnit = new MasterBusinessUnitDO(Connections.HUMAN_RESOURCE);
        public object GetCompany() 
        {
            return BusinessUnit.GetCompany();
        }
        public long InsertBusinessUnit(SetupBusinessUnitMaster BunitMaster)
        {
            return BusinessUnit.InsertBusinessUnit(BunitMaster);
        }
        public long UpdateBusinessUnit(SetupBusinessUnitMaster BunitMaster)
        {
            return BusinessUnit.UpdateBusinessUnit(BunitMaster);
        }
        public object GetBusinessUnitData(int startRowIndex, int maximumRows) 
        {
            return BusinessUnit.GetBusinessUnitData(startRowIndex, maximumRows);
        }
        public int CountBusinessUnitData(int startRowIndex, int maximumRows)
        {
            return BusinessUnit.CountBusinessUnitData(startRowIndex, maximumRows);
        }
        public SetupBusinessUnitMaster GetBusinessUnitDataByID(long BunitID)
        {
            return BusinessUnit.GetBusinessUnitDataByID(BunitID);
        }
    }
}
