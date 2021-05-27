using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class MasterWeekOfDaysDO
    {
        private Entities dataContext;
        public MasterWeekOfDaysDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
        }
        public int CheckWeekOfDayDetailDates(long WeekOfDayID, int year,int dayId)
        {

            return (from d in dataContext.SetupWeekOffDayDetails
                    join dd in dataContext.SetupWeekOffDayDetailDates on d.WeekOffDayDetailID equals dd.WeekOffDayDetailID
                    where d.WeekOffDayID == WeekOfDayID && dd.WeekDate.Year == year && d.DayID == dayId
                    select d).ToList().Count();
        }
        public object GetWeekOfDay(int startRowIndex, int maximumRows) 
        {
            var GetWOffDay = from w in dataContext.SetupWeekOffDayMasters
                             where w.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             orderby w.PreparedDate descending
                             select new { w.WeekOffDayID, w.Description, w.EffectiveDate,w.PreparedDate };
            return GetWOffDay
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountWeekOfDay(int startRowIndex, int maximumRows)
        {
            var GetWOffDay = from w in dataContext.SetupWeekOffDayMasters
                             where w.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             orderby w.PreparedDate descending
                             select w;
            return GetWOffDay
                .Count();
        }       
        public object GetDays() 
        {
            return (from d in dataContext.SetupDaysMasters
                   // orderby d.DayName
                    select new { d.DayID, d.DayName }).ToList();
        }
        public object GetWeekOfDayDetail(long WeekOfDayID)
        {
            return (from wd in dataContext.SetupWeekOffDayDetails
                    join d in dataContext.SetupDaysMasters on wd.DayID equals d.DayID
                    join wdd in dataContext.SetupWeekOffDayDetailDates on wd.WeekOffDayDetailID equals wdd.WeekOffDayDetailID
                    into temp
                    from wdd in temp.DefaultIfEmpty()
                    where wd.WeekOffDayID == WeekOfDayID
                    orderby wd.WeekOffDayDetailID descending
                    select new { wd.WeekOffDayID, wd.WeekOffDayDetailID, wd.DayID, d.DayName, WeekDate = (wdd.WeekDate == null) ? 0 : wdd.WeekDate.Year }).Distinct().ToList();
        }
        public SetupWeekOffDayMaster GetWeekOfDayByID(long WeekOfDayID)
        {
            return dataContext.SetupWeekOffDayMasters.Where(w=> w.WeekOffDayID == WeekOfDayID).First();
        }
        public SetupWeekOffDayDetail GetWeekOfDayDetailByID(long WeekOfDayDetailID)
        {
            return dataContext.SetupWeekOffDayDetails.Where(w => w.WeekOffDayDetailID == WeekOfDayDetailID).First();
        }
        public IEnumerable<SetupWeekOffDayDetailDate> GetWeekOfDayDetailDateByID(long WeekOfDayDetailID)
        {
            return dataContext.SetupWeekOffDayDetailDates.Where(w => w.WeekOffDayDetailID == WeekOfDayDetailID).ToList();
        }
        public long InsertWeekOfDay(SetupWeekOffDayMaster WeekOfDay)
        {
            dataContext.SetupWeekOffDayMasters.Add(WeekOfDay);
            return dataContext.SaveChanges();
        }
        public long UpdateWeekOfDay(SetupWeekOffDayMaster WeekOfDay)
        {
            int result = 0;
            try
            {
                dataContext.Entry(WeekOfDay).State = System.Data.EntityState.Modified;
                result = dataContext.SaveChanges();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException dex)
            {
                foreach (var validationerrors in dex.EntityValidationErrors)
                {
                    foreach (var validationerror in validationerrors.ValidationErrors)
                    {
                        string error;
                        error = string.Concat(validationerror.PropertyName, validationerror.ErrorMessage);
                    }
                }
            }
            return result;

        }
        public long InsertWeekOfDayDetail(SetupWeekOffDayDetail WeekOfDayDetail)
        {
              dataContext.SetupWeekOffDayDetails.Add(WeekOfDayDetail);
              return dataContext.SaveChanges();
        }
        public long UpdateWeekOfDayDetail(SetupWeekOffDayDetail WeekOfDayDetail, Int64 detailId)
        {
            int result = 0;
            try
            {
                dataContext.Database.ExecuteSqlCommand("DELETE FROM HR_Setup_Week_Off_Day_Detail_Date WHERE Week_Off_Day_Detail_ID = "+detailId);
                dataContext.Entry(WeekOfDayDetail).State = System.Data.EntityState.Modified;
                result = dataContext.SaveChanges();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException dex)
            {
                foreach (var validationerrors in dex.EntityValidationErrors)
                {
                    foreach (var validationerror in validationerrors.ValidationErrors)
                    {
                        string error;
                        error = string.Concat(validationerror.PropertyName, validationerror.ErrorMessage);
                    }
                }
            }
            return result;

        }

        public object DeleteWeekOffDayDetail(long Id)
        {
            IEnumerable<SetupWeekOffDayDetail> Detailquery = dataContext.SetupWeekOffDayDetails.Where(w => w.WeekOffDayID == Id).ToList();
            foreach (SetupWeekOffDayDetail shift in Detailquery)
            {
                dataContext.SetupWeekOffDayDetails.Remove(shift);
            }
            var Deletequery = dataContext.SetupWeekOffDayMasters.Where(w => w.WeekOffDayID == Id).First();
            dataContext.SetupWeekOffDayMasters.Remove(Deletequery);
            dataContext.SaveChanges();
            return Deletequery;
        }
        public int PolicyExists(long Id)
        {
            return dataContext.HRSetupWeekOffDayEmployeeDetails.Where(w => w.Week_Off_Day_ID == Id).Count();
        }
        public object DeleteDetail(long Id)
        {
            var Deletequery = dataContext.SetupWeekOffDayDetails.Where(l => l.WeekOffDayDetailID == Id).First();
            dataContext.SetupWeekOffDayDetails.Remove(Deletequery);
            dataContext.SaveChanges();
            return Deletequery;
        }
    }
}
