using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using Modules.Common;

namespace HRMS.Data.DLL
{
    public class AttendanceStatusDO
    {
        private Entities datacontext;
        public AttendanceStatusDO(string connectionstring)
        {
            ModelConnection modalcon = new ModelConnection(connectionstring);
            datacontext = new Entities(modalcon.GetConnectionString);
        }
        public long InsertAStatusMaster(SetupAttendanceStatusMaster AStatus)
        {
            datacontext.SetupAttendanceStatusMasters.Add(AStatus);
            return datacontext.SaveChanges();
        }
        public long UpdateAStatusMaster(SetupAttendanceStatusMaster AStatus)
        {
            int result = 0;
            try
            {
                datacontext.Entry(AStatus).State = System.Data.EntityState.Modified;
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
        
        public object GetAStatusMaster(int startRowIndex, int maximumRows) 
        {
           var GetStatus = from a in datacontext.SetupAttendanceStatusMasters
                           where a.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    orderby a.AttendanceStatusName
                    select new { a.AttendanceStatusID, a.AttendanceStatusName };
           return GetStatus
               .Skip(startRowIndex)
               .Take(maximumRows)
               .ToList();                
        }
        public int CountAtStatus(int startRowIndex, int maximumRows)
        {
            var GetStatus = from a in datacontext.SetupAttendanceStatusMasters
                            where a.CompanyID == UserProfileInfo.GetProfile.CompanyID
                    orderby a.AttendanceStatusName
                    select a;
            return GetStatus
                .Count();   
        }

        public int PolicyExists(int attendanceStatusId)
        {
            return datacontext.HRAttendances.Where(a => a.First_Half_Attendance_Status_ID == attendanceStatusId && a.Second_Half_Attendance_Status_ID == attendanceStatusId).Count();
        }
        public object DeleteAttendanceStatus(int attendanceStatusId)
        {
            var getStatus = datacontext.SetupAttendanceStatusMasters.First(a => a.AttendanceStatusID == attendanceStatusId);
            datacontext.SetupAttendanceStatusMasters.Remove(getStatus);
            datacontext.SaveChanges();
            return getStatus;
        }
        public SetupAttendanceStatusMaster GetAStatusByID(long AStatusID)
        {
            return datacontext.SetupAttendanceStatusMasters.Where(b => b.AttendanceStatusID == AStatusID).First();
        }
    }
}
