using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using System.Globalization;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class PolicyReportDO
    {
       private Entities datacontext;
       public PolicyReportDO(string connectionstring)
        {
            ModelConnection modalcon = new ModelConnection(connectionstring);
            datacontext = new Entities(modalcon.GetConnectionString);
        }
       public object GetShiftPolicy()
       {
           var ShiftPolicy = (from p in datacontext.HRSetupShiftMasters
                              where p.Company_ID == UserProfileInfo.GetProfile.CompanyID
                              select new { p.Shift_Name, p.Prepared_Date });
           return ShiftPolicy
               .ToList();
       }
       public object GetHolidayPolicy()
       {
           var HolidayPolicy = (from h in datacontext.HRSetupHolidayMasters
                                where h.Company_ID == UserProfileInfo.GetProfile.CompanyID
                                join hdetail in datacontext.HRSetupHolidayDetails on h.Holiday_ID equals hdetail.Holiday_ID
                                select new { h.Holiday_Name, h.Prepared_Date, hdetail.From_Date, hdetail.To_Date });
           return HolidayPolicy
               .ToList();
       }
       public object GetWorkOnHolidayPolicy()
       {
           var WorkOnHolidayPolicy = (from woh in datacontext.SetupWorkOnHolidayMasters
                                      where woh.CompanyID == UserProfileInfo.GetProfile.CompanyID
                                      select new { woh.Description, woh.PreparedDate });
           return WorkOnHolidayPolicy
               .ToList();
       }
       public object GetLatePenaltyPolicy()
       {
           var LatePenaltyPolicy = (from l in datacontext.SetupLatePenaltyMasters
                                    where l.CompanyID == UserProfileInfo.GetProfile.CompanyID
                                    select new { l.Description, l.PreparedDate });
           return LatePenaltyPolicy
               .ToList();
       }
       public object GetWeekOffDayPolicy()
       {
           var WeekOffDayPolicy = (from w in datacontext.SetupWeekOffDayMasters
                                   where w.CompanyID == UserProfileInfo.GetProfile.CompanyID
                                   select new { w.Description, w.PreparedDate });
           return WeekOffDayPolicy
               .ToList();
       }
       public object GetLeavePolicy()
       {
           var LeavePolicy = (from l in datacontext.SetupLeaveMasters
                              where l.CompanyID == UserProfileInfo.GetProfile.CompanyID
                              select new { l.Description, l.PreparedDate });
           return LeavePolicy
               .ToList();
       }
       public object GetLeaveEncashPolicy()
       {
           var LeaveEncashPolicy = (from l in datacontext.SetupLeaveEncashMasters
                                    where l.CompanyID == UserProfileInfo.GetProfile.CompanyID
                                    select new { l.Description, l.PreparedDate });
           return LeaveEncashPolicy
               .ToList();
       }
       public object GetOvertimePolicy()
       {
           var OvertimePolicy = (from o in datacontext.SetupOvertimeMasters
                                 where o.CompanyID == UserProfileInfo.GetProfile.CompanyID
                                 select new { o.Description, o.PreparedDate });
           return OvertimePolicy
               .ToList();
       }
    }
}
