using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class LatePenaltySetupBO
    {
        LatePenaltySetupDO LatePenaltyDO = new LatePenaltySetupDO(Connections.HUMAN_RESOURCE);
        public long InsertLatePenalty(SetupLatePenaltyMaster LatePenaltyRecord)
        {
            return LatePenaltyDO.InsertLatePenalty(LatePenaltyRecord);
        }        
        public object GetLatePenalty(int startRowIndex, int maximumRows)
        {
            return LatePenaltyDO.GetLatePenalty(startRowIndex, maximumRows);
        }
        public int CountLatePenalty(int startRowIndex, int maximumRows)
        {
            return LatePenaltyDO.CountLatePenalty(startRowIndex, maximumRows);
        }
        public int UpdateLatePenalty(SetupLatePenaltyMaster LatePenaltyRecord)
        {
            return LatePenaltyDO.UpdateLatePenalty(LatePenaltyRecord);

        }
        public object GetLatePenaltyDetail(long LatePenaltyID)
        {
            return LatePenaltyDO.GetLatePenaltyDetail(LatePenaltyID);
        }
        public SetupLatePenaltyMaster LatePenaltyByID(long LatePenaltyID)
        {

            return LatePenaltyDO.LatePenaltyByID(LatePenaltyID);
        }
        public object GetLatePenaltyType()
        {
            return LatePenaltyDO.GetLatePenaltyType();

        }
        public long InsertLatePenaltyDetail(HRSetupLatePenaltyDetail LatePenaltyDetailRecord)
        {
            return LatePenaltyDO.InsertLatePenaltyDetail(LatePenaltyDetailRecord);
        }
        public HRSetupLatePenaltyDetail LatePenaltyDetailByID(long LatePenaltyDetailID)
        {

            return LatePenaltyDO.LatePenaltyDetailByID(LatePenaltyDetailID);
        }
        public int UpdateLatePenaltyDetail(HRSetupLatePenaltyDetail LatePenaltyDetailRecord)
        {

            return LatePenaltyDO.UpdateLatePenaltyDetail(LatePenaltyDetailRecord);
        }
        public object DeleteLatePenalty(long Id)
        {
            return LatePenaltyDO.DeleteLatePenalty(Id);
        }
        public object DeleteLatePenaltyDetail(long Id)
        {
            return LatePenaltyDO.DeleteLatePenaltyDetail(Id);
        }
        public int PolicyExists(long Id)
        {
            return LatePenaltyDO.PolicyExists(Id);
        }
    }
}
