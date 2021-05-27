using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class HrSystemActivityBO
    {
        HrSystemActivityDO sysActivityDLL = new HrSystemActivityDO(Connections.HUMAN_RESOURCE);
        public long InsertHRsystemActivity(HR_SYSTEM_ACTIVITIES_MASTER HRsystemActivity)
        {
            return sysActivityDLL.InsertHRsystemActivity(HRsystemActivity);
        }
        public object GetSystemActvityRecruitment()
        {
            return sysActivityDLL.GetSystemActvityRecruitment();
        }
    }
}
