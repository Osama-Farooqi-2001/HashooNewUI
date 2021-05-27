using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class PolicyReportBO
    {
        PolicyReportDO PolicyReport = new PolicyReportDO(Connections.HUMAN_RESOURCE);
        public object GetShiftPolicy()
        {
            return PolicyReport.GetShiftPolicy();
        }
        public object GetHolidayPolicy()
        {
            return PolicyReport.GetHolidayPolicy();
        }
        public object GetWorkOnHolidayPolicy()
        {
            return PolicyReport.GetWorkOnHolidayPolicy();
        }
        public object GetLatePenaltyPolicy()
        {
            return PolicyReport.GetLatePenaltyPolicy();
        }
        public object GetWeekOffDayPolicy()
        {
            return PolicyReport.GetWeekOffDayPolicy();
        }
        public object GetLeavePolicy()
        {
            return PolicyReport.GetLeavePolicy();
        }
        public object GetLeaveEncashPolicy()
        {
            return PolicyReport.GetLeaveEncashPolicy();
        }
        public object GetOvertimePolicy()
        {
            return PolicyReport.GetOvertimePolicy();
        }
    }
}
