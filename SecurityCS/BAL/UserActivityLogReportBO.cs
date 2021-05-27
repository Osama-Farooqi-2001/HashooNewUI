using System;
using SecurityCS.DAL;
using Modules.Common;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SecurityCS.BAL
{
    public class UserActivityLogReportBO
    {
        UserActivityLogReportDO UALRDO = new UserActivityLogReportDO(Connections.SECURITY);
        public Result GetUserActivityLogReport(int RowIndex, int Pagesize, string User_ID, int Form_ID, string Transaction_ID, DateTime? _FromDate, DateTime? _TODate)
        {
            return UALRDO.GetUserActivityLogReport(RowIndex, Pagesize, User_ID, Form_ID, Transaction_ID, _FromDate, _TODate);
        }

        //public Result GetUserActivityLogReportByFormID(int RowIndex, int Pagesize, int User_ID)
        //{
        //    return UALRDO.GetUserActivityLogReportByFormID(RowIndex, Pagesize, User_ID);
        //}

        public Result GetUserActivityLogReportStartUpData()
        {
            return UALRDO.GetUserActivityLogReportStartUpData();
        }
    }
}
