using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using HRMS.Data;
using System.Reflection;
using System.Data.Entity.Infrastructure;
using System.Globalization;
using System.Data;


namespace HRMS.Data.DLL
{
    public class MasterHolidaySetupDO
    {
        private Entities dbContext;
        public MasterHolidaySetupDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dbContext = new Entities(modConn.GetConnectionString);
        }
        public object GetCountry()
        {
            var Country = from CountryMasters in dbContext.SetupCountryMasters
                          orderby CountryMasters.Country_Name
                          select new { CountryMasters.Country_ID, Name = CountryMasters.Country_Name };
            return Country.ToList();
        }
        public long InsertMasterHoliday(HRSetupHolidayMaster HolidayMasterRecord)
        {
            int result = 0;
            try
            {
                dbContext.HRSetupHolidayMasters.Add(HolidayMasterRecord);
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
        public IEnumerable<HRSetupHolidayDetail> GetHolidaydetail(long hID)
        {
            return dbContext.HRSetupHolidayDetails.Where(h => h.Holiday_ID == hID).ToList();
        }
        public object GetHolidayNestedDetail(long HdID, int year)
        {
            return (from j in dbContext.HRSetupHolidayDetails
                    where j.Holiday_ID == HdID && j.From_Date.Year == year
                    orderby j.From_Date descending
                    select new { j.Holiday_Detail_ID, j.Holiday_ID, j.From_Date, j.To_Date }).ToList();
        }
        public object GetHolidayMaster(int startRowIndex, int maximumRows, int year)
        {
            var GetHoliday = from HolidayMasters in dbContext.HRSetupHolidayMasters
                             join country in dbContext.SetupCountryMasters on HolidayMasters.Country_ID equals country.Country_ID
                             join j in dbContext.HRSetupHolidayDetails on HolidayMasters.Holiday_ID equals j.Holiday_ID into temp
                             from j in temp.DefaultIfEmpty()
                             where HolidayMasters.Company_ID == UserProfileInfo.GetProfile.CompanyID
                             && j.From_Date.Year == year
                             orderby j.From_Date descending
                             select new { HolidayMasters.Holiday_ID, HolidayMasters.Holiday_Name, country.Country_ID, country.Country_Name, HolidayMasters.Prepared_Date };
            return GetHoliday
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList()
                .Distinct();
        }
        public int CountHolidayMaster(int startRowIndex, int maximumRows, int year)
        {
            var GetHoliday = from HolidayMasters in dbContext.HRSetupHolidayMasters
                             join country in dbContext.SetupCountryMasters on HolidayMasters.Country_ID equals country.Country_ID
                             join j in dbContext.HRSetupHolidayDetails on HolidayMasters.Holiday_ID equals j.Holiday_ID into temp
                             from j in temp.DefaultIfEmpty()
                             where HolidayMasters.Company_ID == UserProfileInfo.GetProfile.CompanyID
                             && j.From_Date.Year == year
                             select HolidayMasters;
            return GetHoliday
                .Count();
        }
        public HRSetupHolidayMaster GetHolidayMasterByHolidayID(long HolidayID)
        {

            return dbContext.HRSetupHolidayMasters.Where(h => h.Holiday_ID == HolidayID).First();

        }
        public int EditHoliday(HRSetupHolidayMaster HolidayRecord)
        {

            dbContext.HRSetupHolidayMasters.Attach(HolidayRecord);
            // dbContext.SetupEmployeeCompanyMasters.Attach(EmployeeRecord);
            dbContext.Entry(HolidayRecord).Property(c => c.Holiday_Name).IsModified = true;
            dbContext.Entry(HolidayRecord).Property(c => c.Modified_By_ID).IsModified = true;
            dbContext.Entry(HolidayRecord).Property(c => c.Modified_Date).IsModified = true;
            dbContext.Entry(HolidayRecord).Property(c => c.Country_ID).IsModified = true;



            int i;
            return i = dbContext.SaveChanges();

        }
        public long InsertHolidayDetail(HRSetupHolidayDetail HolidayDetailRecord)
        {
            int result = 0;
            try
            {
                dbContext.HRSetupHolidayDetails.Add(HolidayDetailRecord);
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
        public object GetHolidayDetail(long HolidayID)
        {
            return dbContext.HRSetupHolidayDetails.Where(h => h.Holiday_ID == HolidayID).ToList();


        }
        public HRSetupHolidayDetail HolidayDetailByID(long HolidayDetailID)
        {

            return dbContext.HRSetupHolidayDetails.Where(h => h.Holiday_Detail_ID == HolidayDetailID).First();

        }
        public int UpdateHolidayDetail(HRSetupHolidayDetail HolidayDetailRecord)
        {

            int result = 0;
            try
            {
                dbContext.Entry(HolidayDetailRecord).State = System.Data.EntityState.Modified;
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
        public object DeleteHolidayDetail(long Id)
        {
            var query = dbContext.HRSetupHolidayDetails.First(h => h.Holiday_Detail_ID == Id);
            dbContext.HRSetupHolidayDetails.Remove(query);
            return dbContext.SaveChanges();
        }
        public object DeleteHoliday(long Id)
        {
            IEnumerable<HRSetupHolidayDetail> Detailquery = dbContext.HRSetupHolidayDetails.Where(h => h.Holiday_ID == Id).ToList();
            foreach (HRSetupHolidayDetail holiday in Detailquery)
            {
                dbContext.HRSetupHolidayDetails.Remove(holiday);
            }
            var Deletequery = dbContext.HRSetupHolidayMasters.Where(h => h.Holiday_ID == Id).First();
            dbContext.HRSetupHolidayMasters.Remove(Deletequery);
            dbContext.SaveChanges();
            return Deletequery;
        }
        public object GetFromDate() 
        {
            var getDate = (from h in dbContext.HRSetupHolidayDetails
                           select new {  fromdate = h.From_Date.Year });            
            return getDate
                .ToList()
                .Distinct();                
        }
        public int PolicyExists(long Id)
        {
            return dbContext.HR_Setup_Holiday_Employee_Detail.Where(h => h.Holiday_ID == Id).Count();
        }
    }
}
