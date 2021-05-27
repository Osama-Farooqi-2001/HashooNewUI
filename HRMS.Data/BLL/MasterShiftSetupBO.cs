using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterShiftSetupBO
    {
        MasterShiftSetupDO ShiftSetupDO = new MasterShiftSetupDO(Connections.HUMAN_RESOURCE);
        public long InsertLatePenalty(HRSetupShiftMaster LatePenaltyRecord)
        {
            return ShiftSetupDO.InsertLatePenalty(LatePenaltyRecord);
        }
        public object GetLatePenalty(int startRowIndex, int maximumRows)
        {
            return ShiftSetupDO.GetLatePenalty(startRowIndex, maximumRows);
        }
        public int CountLatePenalty(int startRowIndex, int maximumRows)
        {
            return ShiftSetupDO.CountLatePenalty(startRowIndex, maximumRows);
        }
        public int ExistDayRecord(int DayId, long shiftId)
        {
            return ShiftSetupDO.ExistDayRecord(DayId, shiftId);
        }
        public int UpdateLatePenalty(HRSetupShiftMaster LatePenaltyRecord)
        {
            return ShiftSetupDO.UpdateLatePenalty(LatePenaltyRecord);

        }
        public object GetLatePenaltyDetail(long LatePenaltyID)
        {
            return ShiftSetupDO.GetLatePenaltyDetail(LatePenaltyID);
        }
        public HRSetupShiftMaster LatePenaltyByID(long LatePenaltyID)
        {

            return ShiftSetupDO.LatePenaltyByID(LatePenaltyID);
        }
        public object GetLatePenaltyType()
        {
            return ShiftSetupDO.GetLatePenaltyType();

        }
        public long InsertShiftTimeDetail(List<HRSetupShiftTimeDetail> hrTimeDetail)
        {
            return ShiftSetupDO.InsertShiftTimeDetail(hrTimeDetail);
        }
        public HRSetupShiftTimeDetail LatePenaltyDetailByID(long LatePenaltyDetailID)
        {

            return ShiftSetupDO.LatePenaltyDetailByID(LatePenaltyDetailID);
        }
        public int UpdateLatePenaltyDetail(HRSetupShiftTimeDetail LatePenaltyDetailRecord)
        {

            return ShiftSetupDO.UpdateLatePenaltyDetail(LatePenaltyDetailRecord);
        }
        public object DeleteShift(long Id)
        {
            return ShiftSetupDO.DeleteShift(Id);
        }
        public object DeleteShiftDetail(long Id)
        {
            return ShiftSetupDO.DeleteShiftDetail(Id);
        }
        public int PolicyExists(long Id)
        {
            return ShiftSetupDO.PolicyExists(Id);
        }

    }
}
