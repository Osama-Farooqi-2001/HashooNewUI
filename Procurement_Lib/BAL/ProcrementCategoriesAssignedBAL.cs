using Modules.Common;
using Procurement_Lib.DAL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Procurement_Lib.BAL
{
    public class ProcurementCategoriesAssignedBAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        ProcurementCategoriesAssignedDAL DAL = new ProcurementCategoriesAssignedDAL(Connections.Procurement);
        #endregion
        #region Methods

        public Result GetStartupData(string UserID)
        {
            return DAL.GetStartupData(UserID);
        }

        public Result GetProcurementAssignedCategoriesRptData(int Property, int MajorGroup, int Employee_ID, int PRType)
        {
            return DAL.GetProcurementAssignedCategoriesRptData(Property, MajorGroup, Employee_ID, PRType);
        }
        #endregion
    }
}
