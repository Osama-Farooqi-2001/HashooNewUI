using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterOvertimeBO
    {
        MasterOvertimeDO OvertimeDO = new MasterOvertimeDO(Connections.HUMAN_RESOURCE);

        public object fillOvertimeDataInGrid(int startRowIndex, int maximumRows)
        {
            return OvertimeDO.fillOvertimeDataInGrid(startRowIndex, maximumRows);
        }
        public int CountOvertimeDataInGrid(int startRowIndex, int maximumRows)
        {
            return OvertimeDO.CountOvertimeDataInGrid(startRowIndex, maximumRows);
        }
        public int InsertOvertime(SetupOvertimeMaster OvertimeRecord)
        {
            return OvertimeDO.InsertOvertime(OvertimeRecord);
        }
        public SetupOvertimeMaster GetOvertimeDataByID(long overtimeid)
        {
            return OvertimeDO.GetOvertimeDataByID(overtimeid);

        }
        public int UpdateOvertime(SetupOvertimeMaster OvertimeRecord)
        {
            return OvertimeDO.UpdateOvertime(OvertimeRecord);

        }
        public object DeleteOvertimeDetail(long Id)
        {
            return OvertimeDO.DeleteOvertimeDetail(Id);
        }
        public int PolicyExists(long Id)
        {
            return OvertimeDO.PolicyExists(Id);
        }
    }
}
