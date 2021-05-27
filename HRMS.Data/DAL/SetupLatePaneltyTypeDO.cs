using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class SetupLatePaneltyTypeDO
    {
        private Entities datacontext;
        public SetupLatePaneltyTypeDO(string connectionstring)
        {
            ModelConnection modalcon = new ModelConnection(connectionstring);
            datacontext = new Entities(modalcon.GetConnectionString);
        }
        public long InsertLatePenaltyTypeMaster(SetupLatePenaltyTypeMaster LatePaneltyType)
        {
            datacontext.SetupLatePenaltyTypeMasters.Add(LatePaneltyType);
            return datacontext.SaveChanges();
        }
        public long UpdateLatePenaltyTypeMaster(SetupLatePenaltyTypeMaster LatePaneltyType)
        {
            int result = 0;
            try
            {
                datacontext.Entry(LatePaneltyType).State = System.Data.EntityState.Modified;
                result = datacontext.SaveChanges();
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
        public object GetLatePenaltyTypeMaster(int startRowIndex, int maximumRows) 
        {
            var GetLatePenalty = from b in datacontext.SetupLatePenaltyTypeMasters
                                 where b.CompanyID == UserProfileInfo.GetProfile.CompanyID
                                 orderby b.PenaltyTypeName
                                 select new { b.LatePenaltyTypeID, b.PenaltyTypeName };
            return GetLatePenalty
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountLatePenaltyTypeMaster(int startRowIndex, int maximumRows)
        {
            var GetLatePenalty = from b in datacontext.SetupLatePenaltyTypeMasters
                                 where b.CompanyID == UserProfileInfo.GetProfile.CompanyID
                                 select b;
            return GetLatePenalty
                .Count();
        }
        public object DeleteShiftDetail(long Id)
        {
            var Deletequery = datacontext.HRSetupShiftTimeDetails.Where(s => s.Shift_Time_Detail_ID == Id).First();
            datacontext.HRSetupShiftTimeDetails.Remove(Deletequery);
            datacontext.SaveChanges();
            return Deletequery;
        }
        
        public int PolicyExists(int latePenaltyTypeId)
        {
            return datacontext.HRSetupLatePenaltyDetails.Where(l => l.Penalty_Type_ID == latePenaltyTypeId).Count();
        }
        public object DeleteLatePenalty(int latePenaltyId) 
        {
            var getLatePenalty = datacontext.SetupLatePenaltyTypeMasters.First(l => l.LatePenaltyTypeID == latePenaltyId);
            datacontext.SetupLatePenaltyTypeMasters.Remove(getLatePenalty);
            datacontext.SaveChanges();
            return getLatePenalty;
        }
        public SetupLatePenaltyTypeMaster GetLatePaneltyTypeByID(int LatePaneltyTypeID)
        {
            return datacontext.SetupLatePenaltyTypeMasters.Where(b => b.LatePenaltyTypeID == LatePaneltyTypeID).First();
        }
    }
}
