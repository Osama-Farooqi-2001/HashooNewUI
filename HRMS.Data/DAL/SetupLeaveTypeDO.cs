using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class SetupLeaveTypeDO
    {
        private Entities datacontext;
        public SetupLeaveTypeDO(string connectionstring)
        {
            ModelConnection modalcon = new ModelConnection(connectionstring);
            datacontext = new Entities(modalcon.GetConnectionString);
        }
        public long InsertLeaveTypeMaster(SetupLeaveTypeMaster LeaveType)
        {
            datacontext.SetupLeaveTypeMasters.Add(LeaveType);
            return datacontext.SaveChanges();
        }
        public long UpdateLeaveTypeMaster(SetupLeaveTypeMaster LeaveType)
        {
            int result = 0;
            try
            {
                datacontext.Entry(LeaveType).State = System.Data.EntityState.Modified;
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
        public object GetLeaveTypeMaster(int startRowIndex, int maximumRows) 
        {
            var GetLType = from b in datacontext.SetupLeaveTypeMasters
                           where b.CompanyID == UserProfileInfo.GetProfile.CompanyID
                           orderby b.LeaveType
                           select new { b.LeaveTypeID, b.LeaveType, b.Leave_Abbreviation };
            return GetLType
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountLeaveTypeMaster(int startRowIndex, int maximumRows)
        {
            var GetLType = from b in datacontext.SetupLeaveTypeMasters
                           where b.CompanyID == UserProfileInfo.GetProfile.CompanyID
                           select b;
            return GetLType
                .Count();
        }
        public long PolicyExists(long leaveTypeId)
        {
            return datacontext.HRSetupLeaveEntitleDetails.Where(l => l.Leave_Type_ID == leaveTypeId).Count();
        }
        public object DeleteLeaveType(long leaveTypeId)
        {
            var getLeave = datacontext.SetupLeaveTypeMasters.First(l => l.LeaveTypeID == leaveTypeId);
            datacontext.SetupLeaveTypeMasters.Remove(getLeave);
            datacontext.SaveChanges();
            return getLeave;
        }
        public object GetLeaveTypeDropDown()
        {
            var GetLType = from b in datacontext.SetupLeaveTypeMasters
                           where b.CompanyID == UserProfileInfo.GetProfile.CompanyID
                           orderby b.LeaveType
                           select new { b.LeaveTypeID, b.LeaveType };
            return GetLType
                .ToList();
        }
        public SetupLeaveTypeMaster GetLeaveTypeByID(long LeaveTypeID)
        {
            return datacontext.SetupLeaveTypeMasters.Where(b => b.LeaveTypeID == LeaveTypeID).First();
        }
    }
}
