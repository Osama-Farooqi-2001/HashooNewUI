using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class MasterWorkOnHolidayDO
    {
        private Entities dataContext;
        public MasterWorkOnHolidayDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
        }
        public object GetWOHData(int startRowIndex, int maximumRows) 
        {
            var GetWoh = from w in dataContext.SetupWorkOnHolidayMasters
                         where w.CompanyID == UserProfileInfo.GetProfile.CompanyID
                         orderby w.PreparedDate descending
                         select new { w.WorkOnHolidayID, w.Description, w.EffectiveDate, w.PreparedDate, w.FixAmount, w.SalaryPercentage, 
                             LeaveAllowed = w.LeaveAllowed == null ? (false) : w.LeaveAllowed };
            return GetWoh
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountWOHData(int startRowIndex, int maximumRows)
        {
            var GetWoh = from w in dataContext.SetupWorkOnHolidayMasters
                         where w.CompanyID == UserProfileInfo.GetProfile.CompanyID
                         select w;
            return GetWoh
                .Count();
        }        
        public SetupWorkOnHolidayMaster GetWOHByID(long WOHID)
        {
            return dataContext.SetupWorkOnHolidayMasters.Where(s => s.WorkOnHolidayID == WOHID).First();
        }
        public long InsertWOH(SetupWorkOnHolidayMaster WOH)
        {
            dataContext.SetupWorkOnHolidayMasters.Add(WOH);
            return dataContext.SaveChanges();
        }
        public long UpdateWOH(SetupWorkOnHolidayMaster WOH)
        {
            int result = 0;
            try
            {
                dataContext.Entry(WOH).State = System.Data.EntityState.Modified;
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

        public object DeleteWorkOnHolidayDetail(long Id)
        {
            var Deletequery = dataContext.SetupWorkOnHolidayMasters.Where(w => w.WorkOnHolidayID == Id).First();
            dataContext.SetupWorkOnHolidayMasters.Remove(Deletequery);
            dataContext.SaveChanges();
            return Deletequery;
        }
        public int PolicyExists(long Id)
        {
            return dataContext.HRSetupWorkOnHolidayDetails.Where(w => w.Work_On_Holiday_ID == Id).Count();
        }
    }
}
