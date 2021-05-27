using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterHolidaySetupBO
    {
        MasterHolidaySetupDO HolidayDO = new MasterHolidaySetupDO(Connections.HUMAN_RESOURCE);
        public IEnumerable<HRSetupHolidayDetail> GetHolidaydetail(long hID)
        {
            return HolidayDO.GetHolidaydetail(hID);
        }
        public object GetCountry()
        {
            return HolidayDO.GetCountry();

        }
        public long InsertMasterHoliday(HRSetupHolidayMaster HolidayMasterRecord)
        {
            return HolidayDO.InsertMasterHoliday(HolidayMasterRecord);
        }
        public object GetHolidayMaster(int startRowIndex, int maximumRows, int year)
        {
            return HolidayDO.GetHolidayMaster(startRowIndex, maximumRows, year);
        }
        public int CountHolidayMaster(int startRowIndex, int maximumRows, int year)
        {
            return HolidayDO.CountHolidayMaster(startRowIndex, maximumRows, year);
        }
        public object GetHolidayNestedDetail(long HdID, int year)
        {
            return HolidayDO.GetHolidayNestedDetail(HdID, year);
        }
        public HRSetupHolidayMaster GetHolidayMasterByHolidayID(long HolidayID)
        {
           return HolidayDO.GetHolidayMasterByHolidayID(HolidayID);
        }
        public int EditHoliday(HRSetupHolidayMaster HolidayRecord)
        {
            return HolidayDO.EditHoliday(HolidayRecord);

        }
        public long InsertHolidayDetail(HRSetupHolidayDetail HolidayDetailRecord)
        {

            return HolidayDO.InsertHolidayDetail(HolidayDetailRecord);
        }
        public object GetHolidayDetail(long HolidayID)
             {
                 return HolidayDO.GetHolidayDetail(HolidayID);
             }
        public HRSetupHolidayDetail HolidayDetailByID(long HolidayDetailID)
            {
                return HolidayDO.HolidayDetailByID(HolidayDetailID);
            }
        public int UpdateHolidayDetail(HRSetupHolidayDetail HolidayDetailRecord)
            {

                return HolidayDO.UpdateHolidayDetail(HolidayDetailRecord);
            }
        public object DeleteHolidayDetail(long Id)
        {
            return HolidayDO.DeleteHolidayDetail(Id);
        }
        public object DeleteHoliday(long Id)
        {
            return HolidayDO.DeleteHoliday(Id);
        }
        public int PolicyExists(long Id)
        {
            return HolidayDO.PolicyExists(Id);
        }
        public object GetFromDate()
        {
            return HolidayDO.GetFromDate();
        }
    }
}
