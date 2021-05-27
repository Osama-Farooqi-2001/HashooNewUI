using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterWorkOnHolidayBO
    {
        MasterWorkOnHolidayDO WOH = new MasterWorkOnHolidayDO(Connections.HUMAN_RESOURCE);

        public object GetWOHData(int startRowIndex, int maximumRows)
        {
            return WOH.GetWOHData(startRowIndex, maximumRows);
        }
        public int CountWOHData(int startRowIndex, int maximumRows)
        {
            return WOH.CountWOHData(startRowIndex, maximumRows);
        }
       
        public SetupWorkOnHolidayMaster GetWOHByID(long WOHID)
        {
            return WOH.GetWOHByID(WOHID);
        }
        public long InsertWOH(SetupWorkOnHolidayMaster WOHoliday)
        {
            return WOH.InsertWOH(WOHoliday);
        }
        public long UpdateWOH(SetupWorkOnHolidayMaster WOHoliday)
        {
            return WOH.UpdateWOH(WOHoliday);
        }

        public object DeleteWorkOnHolidayDetail(long Id)
        {
            return WOH.DeleteWorkOnHolidayDetail(Id);
        }
        public int PolicyExists(long Id)
        {
            return WOH.PolicyExists(Id);
        }
    }
}
