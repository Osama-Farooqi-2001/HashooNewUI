using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class MasterLeaveEncashDO
    {
        private Entities dataContext;
        public MasterLeaveEncashDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
        }
        public long InsertLeaveEnCash(SetupLeaveEncashMaster LeaveEnCash)
        {
            dataContext.SetupLeaveEncashMasters.Add(LeaveEnCash);
            return dataContext.SaveChanges();
        }

        public object GetLeaveEnCash(int startRowIndex, int maximumRows)
        {
            var GetLEncash = from l in dataContext.SetupLeaveEncashMasters
                             where l.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             orderby l.PreparedDate descending
                             select new { l.LeaveEncashID, l.Description, l.PreparedDate };
            return GetLEncash
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountLeaveEnCash(int startRowIndex, int maximumRows)
        {
            var GetLEncash = from l in dataContext.SetupLeaveEncashMasters
                             where l.CompanyID == UserProfileInfo.GetProfile.CompanyID
                             select l;
            return GetLEncash
                .Count();
        }
        
        public SetupLeaveEncashMaster GetLeaveEnCashByID(long LeaveEnCashID)
        {
            return dataContext.SetupLeaveEncashMasters.Where(l => l.LeaveEncashID == LeaveEnCashID).First();
        }
        public long UpdateLeaveEnCash(SetupLeaveEncashMaster LeaveEnCash)
        {
            int result = 0;
            try
            {
                dataContext.Entry(LeaveEnCash).State = System.Data.EntityState.Modified;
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
        
        /////////////////////////////////////////////////////////////////////////////////Detail

        public long InsertLeaveEnCashDetail(SetupLeaveEncashDetail LeaveEnCashDetail)
        {
            dataContext.SetupLeaveEncashDetails.Add(LeaveEnCashDetail);
            return dataContext.SaveChanges();
        }
        public object GetLeaveEnCashDetail(long LeaveEnCashMasterID)
        {
            return (from l in dataContext.SetupLeaveEncashDetails
                    join j in dataContext.SetupLeaveTypeMasters on l.LeaveTypeID equals j.LeaveTypeID
                    where l.LeaveEncashID == LeaveEnCashMasterID
                    orderby j.LeaveType
                    select new { l.LeaveEncashDetailID, l.LeaveEncashID, l.LeaveTypeID, l.FixAmount, l.SalaryPercentage, j.LeaveType}).ToList();
        }
        public SetupLeaveEncashDetail GetLeaveEnCashDetailByID(long LeaveEnCashDetailID)
        {
            return dataContext.SetupLeaveEncashDetails.Where(l => l.LeaveEncashDetailID == LeaveEnCashDetailID).First();
        }
        public long UpdateLeaveEnCashDetail(SetupLeaveEncashDetail LeaveEnCashDetail)
        {
            int result = 0;
            try
            {
                dataContext.Entry(LeaveEnCashDetail).State = System.Data.EntityState.Modified;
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

        public object DeleteLeaveEnCashDetail(long Id)
        {
            IEnumerable<SetupLeaveEncashDetail> Detailquery = dataContext.SetupLeaveEncashDetails.Where(l => l.LeaveEncashID == Id).ToList();
            foreach (SetupLeaveEncashDetail shift in Detailquery)
            {
                dataContext.SetupLeaveEncashDetails.Remove(shift);
            }
            var Deletequery = dataContext.SetupLeaveEncashMasters.Where(l => l.LeaveEncashID == Id).First();
            dataContext.SetupLeaveEncashMasters.Remove(Deletequery);
            dataContext.SaveChanges();
            return Deletequery;
        }
        public int PolicyExists(long Id)
        {
            return dataContext.HRSetupLeaveEncashEmployeeDetails.Where(l => l.Leave_Encash_ID == Id).Count();
        }
    }
}
