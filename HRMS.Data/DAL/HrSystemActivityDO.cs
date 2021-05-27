using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using System.Data.Objects;

namespace HRMS.Data.DLL
{
    public class HrSystemActivityDO
    {
        private Entities dataContext;
        public HrSystemActivityDO(string connectionString) 
        {
            ModelConnection modConn = new ModelConnection(connectionString);
            dataContext = new Entities(modConn.GetConnectionString);
        }
        public long InsertHRsystemActivity(HR_SYSTEM_ACTIVITIES_MASTER HRsystemActivity)
        {
            dataContext.HR_SYSTEM_ACTIVITIES_MASTER.Add(HRsystemActivity);
            return dataContext.SaveChanges();
        }
        public object GetSystemActvityRecruitment()
        {
            return (from s in dataContext.HR_SYSTEM_ACTIVITIES_MASTER
                    join j in dataContext.EmployeePersonalMasters on s.Sent_To equals j.UserID
                    select new { s.Sent_Comments, s.Activity_Date, s.Activity_Type, s.Send_Date, s.User_ID, sentTo = j.UserID, SentName = j.FirstName + (j.MiddleName == null ? " " : j.MiddleName) + j.LastName }).ToList();
        }
    }
}
