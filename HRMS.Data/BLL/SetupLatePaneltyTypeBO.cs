using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class SetupLatePaneltyTypeBO
    {
        SetupLatePaneltyTypeDO LatePanelty = new SetupLatePaneltyTypeDO(Connections.HUMAN_RESOURCE);
        public long InsertLatePenaltyTypeMaster(SetupLatePenaltyTypeMaster LatePaneltyType)
        {
            return LatePanelty.InsertLatePenaltyTypeMaster(LatePaneltyType);
        }
        public long UpdateLatePenaltyTypeMaster(SetupLatePenaltyTypeMaster LatePaneltyType)
        {
            return LatePanelty.UpdateLatePenaltyTypeMaster(LatePaneltyType);
        }

        public object GetLatePenaltyTypeMaster(int startRowIndex, int maximumRows)
        {
            return LatePanelty.GetLatePenaltyTypeMaster(startRowIndex, maximumRows);
        }
        public int CountLatePenaltyTypeMaster(int startRowIndex, int maximumRows)
        {
            return LatePanelty.CountLatePenaltyTypeMaster(startRowIndex, maximumRows);
        }
        
        public SetupLatePenaltyTypeMaster GetLatePaneltyTypeByID(int LatePaneltyTypeID)
        {
            return LatePanelty.GetLatePaneltyTypeByID(LatePaneltyTypeID);
        }
        public int PolicyExists(int latePenaltyTypeId)
        {
            return LatePanelty.PolicyExists(latePenaltyTypeId);
        }
        public object DeleteLatePenalty(int latePenaltyId)
        {
            return LatePanelty.DeleteLatePenalty(latePenaltyId);
        }
    }
}
