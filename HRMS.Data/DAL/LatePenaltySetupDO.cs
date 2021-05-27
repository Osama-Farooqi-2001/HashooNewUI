using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class LatePenaltySetupDO
    {
        private Entities dbContext;
        public LatePenaltySetupDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dbContext = new Entities(modConn.GetConnectionString);
        }
        public long InsertLatePenalty(SetupLatePenaltyMaster LatePenaltyRecord)
        {
            int result = 0;
            try
            {
                dbContext.SetupLatePenaltyMasters.Add(LatePenaltyRecord);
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
            var GetLatePenalty = from latepenalty in dbContext.SetupLatePenaltyMasters
                                 where latepenalty.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    orderby latepenalty.PreparedDate descending
                                 select new { latepenalty.LatePenaltyID, latepenalty.Description, latepenalty.EffectiveDate, CreatedDate = latepenalty.PreparedDate };
            return GetLatePenalty
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountLatePenalty(int startRowIndex, int maximumRows)
        {
            var GetLatePenalty = from latepenalty in dbContext.SetupLatePenaltyMasters
                                 where latepenalty.CompanyID == UserProfileInfo.GetProfile.CompanyID
                                 orderby latepenalty.PreparedDate descending
                                 select latepenalty;
            return GetLatePenalty
                .Count();
        }             
        public object GetLatePenaltyType()
        {
            return (from latepenaltytype in dbContext.SetupLatePenaltyTypeMasters
                    where latepenaltytype.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    orderby latepenaltytype.PenaltyTypeName
                    select new { latepenaltytype.LatePenaltyTypeID, latepenaltytype.PenaltyTypeName}).ToList();
        }
        public long InsertLatePenaltyDetail(HRSetupLatePenaltyDetail LatePenaltyDetailRecord)
        {
            int result = 0;
            try
            {
                dbContext.HRSetupLatePenaltyDetails.Add(LatePenaltyDetailRecord);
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
        public object GetLatePenaltyDetail(long LatePenaltyID)
        {   
            return (from latepenaltydetail in dbContext.HRSetupLatePenaltyDetails
                    join latepenaltytype in dbContext.SetupLatePenaltyTypeMasters on latepenaltydetail.Penalty_Type_ID equals latepenaltytype.LatePenaltyTypeID
                    where latepenaltydetail.Late_Penalty_ID == LatePenaltyID
                    orderby latepenaltydetail.No_Of_Late
                    select new { latepenaltydetail.Late_Penalty_Detail_ID,latepenaltydetail.Late_Penalty_ID,latepenaltydetail.No_Of_Late,latepenaltydetail.No_Of_Days,latepenaltydetail.Fix_Amount,latepenaltydetail.Extra_Amount,latepenaltytype.PenaltyTypeName }).ToList();
        }
        public SetupLatePenaltyMaster LatePenaltyByID(long LatePenaltyID)
        {

            return dbContext.SetupLatePenaltyMasters.Where(h => h.LatePenaltyID == LatePenaltyID).First();

        }
        public int UpdateLatePenalty(SetupLatePenaltyMaster LatePenaltyRecord)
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
        public int UpdateLatePenaltyDetail(HRSetupLatePenaltyDetail LatePenaltyDetailRecord)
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
        public HRSetupLatePenaltyDetail LatePenaltyDetailByID(long LatePenaltyDetailID)
        {
            return dbContext.HRSetupLatePenaltyDetails.Where(h => h.Late_Penalty_Detail_ID == LatePenaltyDetailID).First();
        }
        public object DeleteLatePenalty(long Id)
        {
            IEnumerable<HRSetupLatePenaltyDetail> Detailquery = dbContext.HRSetupLatePenaltyDetails.Where(l => l.Late_Penalty_ID == Id).ToList();
            foreach (HRSetupLatePenaltyDetail latePenalty in Detailquery)
            {
                dbContext.HRSetupLatePenaltyDetails.Remove(latePenalty);
            }
            var Deletequery = dbContext.SetupLatePenaltyMasters.Where(l => l.LatePenaltyID == Id).First();
            dbContext.SetupLatePenaltyMasters.Remove(Deletequery);
            dbContext.SaveChanges();
            return Deletequery;
        }
        public object DeleteLatePenaltyDetail(long Id)
        {
            var Deletequery = dbContext.HRSetupLatePenaltyDetails.Where(s => s.Late_Penalty_Detail_ID == Id).First();
            dbContext.HRSetupLatePenaltyDetails.Remove(Deletequery);
            dbContext.SaveChanges();
            return Deletequery;
        }
        public int PolicyExists(long Id)
        {
             return dbContext.SetupLatePenaltyEmpDetails.Where(l => l.LatePenaltyID == Id).Count();
        }
    }
}
