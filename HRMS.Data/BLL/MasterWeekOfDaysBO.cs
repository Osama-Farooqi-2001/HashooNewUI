using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterWeekOfDaysBO
    {
        MasterWeekOfDaysDO WeekOfDay = new MasterWeekOfDaysDO(Connections.HUMAN_RESOURCE);
        public int CheckWeekOfDayDetailDates(long WeekOfDayID, int year, int dayId)
        {
            return WeekOfDay.CheckWeekOfDayDetailDates(WeekOfDayID,year,dayId);
        }
        public object GetWeekOfDay(int startRowIndex, int maximumRows)
        {
            return WeekOfDay.GetWeekOfDay(startRowIndex, maximumRows);
        }
        public int CountWeekOfDay(int startRowIndex, int maximumRows)
        {
            return WeekOfDay.CountWeekOfDay(startRowIndex, maximumRows);
        }     
        public object GetDays()
        {
            return WeekOfDay.GetDays();
        }
        public SetupWeekOffDayMaster GetWeekOfDayByID(long WeekOfDayID)
        {
            return WeekOfDay.GetWeekOfDayByID(WeekOfDayID);
        }
        public SetupWeekOffDayDetail GetWeekOfDayDetailByID(long WeekOfDayDetailID)
        {
            return WeekOfDay.GetWeekOfDayDetailByID(WeekOfDayDetailID);
        }
        public IEnumerable<SetupWeekOffDayDetailDate> GetWeekOfDayDetailDateByID(long WeekOfDayDetailID)
        {
            return WeekOfDay.GetWeekOfDayDetailDateByID(WeekOfDayDetailID);
        }
        public long InsertWeekOfDay(SetupWeekOffDayMaster WOD)
        {
            return WeekOfDay.InsertWeekOfDay(WOD);
        }
        public long UpdateWeekOfDay(SetupWeekOffDayMaster WOD)
        {
            return WeekOfDay.UpdateWeekOfDay(WOD);
        }
        public long InsertWeekOfDayDetail(SetupWeekOffDayDetail WeekOfDayDetail)
        {
            return WeekOfDay.InsertWeekOfDayDetail(WeekOfDayDetail);
        }
        public long UpdateWeekOfDayDetail(SetupWeekOffDayDetail WeekOfDayDetail, Int64 detailId)
        {
            return WeekOfDay.UpdateWeekOfDayDetail(WeekOfDayDetail, detailId);
        }
        public object GetWeekOfDayDetail(long WeekOfDayID)
        {
            return WeekOfDay.GetWeekOfDayDetail(WeekOfDayID);
        }
        public object DeleteWeekOffDayDetail(long Id)
        {
            return WeekOfDay.DeleteWeekOffDayDetail(Id);
        }
        public int PolicyExists(long Id)
        {
            return WeekOfDay.PolicyExists(Id);
        }

        public object DeleteDetail(long Id)
        {
            return WeekOfDay.DeleteDetail(Id);
        }
    }
}
