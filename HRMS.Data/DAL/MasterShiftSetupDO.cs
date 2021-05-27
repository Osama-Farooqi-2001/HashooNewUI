using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;


namespace HRMS.Data.DLL
{
    public class MasterShiftSetupDO
    {
        private Entities dbContext;
        public MasterShiftSetupDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dbContext = new Entities(modConn.GetConnectionString);
        }
        public long InsertLatePenalty(HRSetupShiftMaster LatePenaltyRecord)
        {
            int result = 0;
            try
            {
                dbContext.HRSetupShiftMasters.Add(LatePenaltyRecord);
                result = dbContext.SaveChanges();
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
        public object GetLatePenalty(int startRowIndex, int maximumRows)
        {
            var GetShift = from latepenalty in dbContext.HRSetupShiftMasters
                           orderby latepenalty.Prepared_Date descending
                           where latepenalty.Company_ID == UserProfileInfo.GetProfile.CompanyID
                           select new { latepenalty.Shift_ID, latepenalty.Shift_Name, latepenalty.Effective_Date, latepenalty.Prepared_Date };
            return GetShift
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountLatePenalty(int startRowIndex, int maximumRows)
        {
            var GetShift = from latepenalty in dbContext.HRSetupShiftMasters
                           where latepenalty.Company_ID == UserProfileInfo.GetProfile.CompanyID
                           select latepenalty;
            return GetShift
                .Count();
        }
        public int ExistDayRecord(int DayId, long shiftId)
        {
            var day = dbContext.HRSetupShiftTimeDetails.Where(d => d.Day_ID == DayId && d.Shift_ID == shiftId).Count();
            return day;
        }
        public object GetLatePenaltyType()
        {
            return (from d in dbContext.SetupDaysMasters
                    orderby d.DayID
                    select new { d.DayID, d.DayName }).ToList();
        }
        public long InsertShiftTimeDetail(List<HRSetupShiftTimeDetail> hrTimeDetail)
        {
            foreach (HRSetupShiftTimeDetail timeDetail in hrTimeDetail) dbContext.HRSetupShiftTimeDetails.Add(timeDetail);
            int result = dbContext.SaveChanges();
            return result;
        }
        public object GetLatePenaltyDetail(long LatePenaltyID)
        {
            return (from latepenaltydetail in dbContext.HRSetupShiftTimeDetails
                    join latepenaltytype in dbContext.SetupDaysMasters on latepenaltydetail.Day_ID equals latepenaltytype.DayID
                    where latepenaltydetail.Shift_ID == LatePenaltyID
                    orderby latepenaltytype.DayID
                    select new { latepenaltydetail.Shift_Time_Detail_ID, latepenaltydetail.Shift_ID, latepenaltydetail.Day_ID, latepenaltydetail.Start_Time, latepenaltydetail.End_Time, latepenaltydetail.Late_Mark_Time, latepenaltydetail.First_Halfday_Mark_Time, latepenaltydetail.Second_Halfday_Mark_Time, latepenaltytype.DayName }).ToList();
        }
        public HRSetupShiftMaster LatePenaltyByID(long LatePenaltyID)
        {

            return dbContext.HRSetupShiftMasters.Where(h => h.Shift_ID == LatePenaltyID).First();

        }
        public int UpdateLatePenalty(HRSetupShiftMaster LatePenaltyRecord)
        {

            int result = 0;
            try
            {
                dbContext.Entry(LatePenaltyRecord).State = System.Data.EntityState.Modified;
                result = dbContext.SaveChanges();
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
        public int UpdateLatePenaltyDetail(HRSetupShiftTimeDetail LatePenaltyDetailRecord)
        {
            int result = 0;
            try
            {
                dbContext.Entry(LatePenaltyDetailRecord).State = System.Data.EntityState.Modified;
                result = dbContext.SaveChanges();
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
        public HRSetupShiftTimeDetail LatePenaltyDetailByID(long LatePenaltyDetailID)
        {

            return dbContext.HRSetupShiftTimeDetails.Where(h => h.Shift_Time_Detail_ID == LatePenaltyDetailID).First();

        }
        public object DeleteShift(long Id)
        {
            IEnumerable<HRSetupShiftTimeDetail> Detailquery = dbContext.HRSetupShiftTimeDetails.Where(l => l.Shift_ID == Id).ToList();
            foreach (HRSetupShiftTimeDetail shift in Detailquery)
            {
                dbContext.HRSetupShiftTimeDetails.Remove(shift);
            }
            var Deletequery = dbContext.HRSetupShiftMasters.Where(s => s.Shift_ID == Id).First();
            dbContext.HRSetupShiftMasters.Remove(Deletequery);
            dbContext.SaveChanges();
            return Deletequery;
        }
        public object DeleteShiftDetail(long Id)
        {
            var Deletequery = dbContext.HRSetupShiftTimeDetails.Where(s => s.Shift_Time_Detail_ID == Id).First();
            dbContext.HRSetupShiftTimeDetails.Remove(Deletequery);
            dbContext.SaveChanges();
            return Deletequery;
        }
        public int PolicyExists(long Id)
        {
            return dbContext.HRSetupShiftEmployeeDetails.Where(s => s.Shift_ID == Id).Count();
        }
    }
}
