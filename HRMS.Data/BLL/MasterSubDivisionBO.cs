using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HRMS.Data.DLL;
using Modules.Common;

namespace HRMS.Data.BLL
{
    public class MasterSubDivisionBO
    {
        MasterSubDivisionDO SubDivision = new MasterSubDivisionDO(Connections.HUMAN_RESOURCE);
        public object GetDepartment() 
        {
            return SubDivision.GetDepartment();
        }

        public object GetSubDivision(int startRowIndex, int maximumRows)
        {
            return SubDivision.GetSubDivision(startRowIndex, maximumRows);
        }
        public int CountSubDivision(int startRowIndex, int maximumRows)
        {
            return SubDivision.CountSubDivision(startRowIndex, maximumRows);
        }

        public SetupSubDivisionMaster GetSubDivisionByID(long SubDivisionID)
        {
            return SubDivision.GetSubDivisionByID(SubDivisionID);
        }
        public long InsertSubDivision(SetupSubDivisionMaster SDivision)
        {
            return SubDivision.InsertSubDivision(SDivision);
        }
        public long UpdateSubDivision(SetupSubDivisionMaster SDivision)
        {
            return SubDivision.UpdateSubDivision(SDivision);

        }
    }
}
