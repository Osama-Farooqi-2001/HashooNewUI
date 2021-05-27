using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using System.Globalization;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class LeaveSetupDO
    {
        private Entities dbContext;
        public LeaveSetupDO(string connectionString)
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dbContext = new Entities(modConn.GetConnectionString);
        }
        public long InsertLatePenalty(SetupLeaveMaster LatePenaltyRecord)
        {
            int result = 0;
            try
            {
                dbContext.SetupLeaveMasters.Add(LatePenaltyRecord);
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
            var GetLeaves = from latepenalty in dbContext.SetupLeaveMasters
                            join employmentstatus in dbContext.EmploymentStatusMasters on latepenalty.EmploymentStatus equals employmentstatus.EmploymentStatusID into temp
                            from employmentstatus in temp.DefaultIfEmpty()
                            where latepenalty.CompanyID == UserProfileInfo.GetProfile.CompanyID
                            orderby latepenalty.PreparedDate descending
                            select new { latepenalty.LeaveID, latepenalty.Description, latepenalty.EffectiveDate, latepenalty.EmploymentStatus, employmentstatus.EmploymentStatusName, latepenalty.PreparedDate };
            return GetLeaves
                .Skip(startRowIndex)
                .Take(maximumRows)
                .ToList();
        }
        public int CountLatePenalty(int startRowIndex, int maximumRows)
        {
            var GetLeaves = from latepenalty in dbContext.SetupLeaveMasters
                            join employmentstatus in dbContext.EmploymentStatusMasters on latepenalty.EmploymentStatus equals employmentstatus.EmploymentStatusID into temp
                            from employmentstatus in temp.DefaultIfEmpty()
                            where latepenalty.CompanyID == UserProfileInfo.GetProfile.CompanyID
                            orderby latepenalty.PreparedDate descending
                            select latepenalty;
            return GetLeaves
            .Count();
        }
        public object GetLatePenaltyType()
        {
            return (from latepenaltytype in dbContext.SetupLeaveTypeMasters
                    where latepenaltytype.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    orderby latepenaltytype.LeaveType
                    select new { latepenaltytype.LeaveTypeID, latepenaltytype.LeaveType }).ToList();
        }
        public object GetEmploymentStatus()
        {
            return (from employmentstatus in dbContext.EmploymentStatusMasters
                    orderby employmentstatus.EmploymentStatusName
                    select new { employmentstatus.EmploymentStatusID, employmentstatus.EmploymentStatusName }).ToList();
        }
        public long InsertLatePenaltyDetail(HRSetupLeaveEntitleDetail LatePenaltyDetailRecord)
        {
            int result = 0;
            try
            {
                dbContext.HRSetupLeaveEntitleDetails.Add(LatePenaltyDetailRecord);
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
        public int ExistLatePenaltyDetail(long leaveTypeId, long LatePenaltyID)
        {
            var getLatePenalty = (from l in dbContext.HRSetupLeaveEntitleDetails
                                  where l.Leave_Type_ID == leaveTypeId &&
                                   l.Leave_ID == LatePenaltyID
                                  select l);
            return getLatePenalty
                .Count();
        }
        public object GetLatePenaltyDetail(long LatePenaltyID)
        {
            return (from latepenaltydetail in dbContext.HRSetupLeaveEntitleDetails
                    join latepenaltytype in dbContext.SetupLeaveTypeMasters on latepenaltydetail.Leave_Type_ID equals latepenaltytype.LeaveTypeID
                    where latepenaltydetail.Leave_ID == LatePenaltyID
                    orderby latepenaltytype.LeaveType
                    select new { latepenaltydetail.Leave_Entitle_Detail_ID, latepenaltydetail.Leave_ID, latepenaltydetail.Entitled_Leaves, latepenaltydetail.Leave_Duration_Type, latepenaltytype.LeaveType }).ToList();
        }
        public SetupLeaveMaster LatePenaltyByID(long LatePenaltyID)
        {

            return dbContext.SetupLeaveMasters.Where(h => h.LeaveID == LatePenaltyID).First();

        }
        public int UpdateLatePenalty(SetupLeaveMaster LatePenaltyRecord)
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
        public int UpdateLatePenaltyDetail(HRSetupLeaveEntitleDetail LatePenaltyDetailRecord)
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
        public HRSetupLeaveEntitleDetail LatePenaltyDetailByID(long LatePenaltyDetailID)
        {

            return dbContext.HRSetupLeaveEntitleDetails.Where(h => h.Leave_Entitle_Detail_ID == LatePenaltyDetailID).First();

        }
        public int ExistLeave(string leaveName, long leaveId)
        {
            var getLeave = dbContext.SetupLeaveMasters.Count(l => l.Description == leaveName && l.LeaveID != leaveId && l.CompanyID == UserProfileInfo.GetProfile.CompanyID);
            return getLeave;
        }
        public object DeleteLeave(long Id)
        {
            IEnumerable<HRSetupLeaveEntitleDetail> Detailquery = dbContext.HRSetupLeaveEntitleDetails.Where(l => l.Leave_ID == Id).ToList();
            foreach (HRSetupLeaveEntitleDetail shift in Detailquery)
            {
                dbContext.HRSetupLeaveEntitleDetails.Remove(shift);
            }
            var Deletequery = dbContext.SetupLeaveMasters.Where(l => l.LeaveID == Id).First();
            dbContext.SetupLeaveMasters.Remove(Deletequery);
            dbContext.SaveChanges();
            return Deletequery;
        }
        public object DeleteLeaveDetail(long Id)
        {
            var Deletequery = dbContext.HRSetupLeaveEntitleDetails.Where(l => l.Leave_Entitle_Detail_ID == Id).First();
            dbContext.HRSetupLeaveEntitleDetails.Remove(Deletequery);
            dbContext.SaveChanges();
            return Deletequery;
        }
        public int PolicyExists(long Id)
        {
            return dbContext.SetupLeaveEmployeeDetails.Where(l => l.LeaveID == Id).Count();
        }
    }
}
