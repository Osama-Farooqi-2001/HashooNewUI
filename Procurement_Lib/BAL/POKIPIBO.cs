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
    public class POKIPIBO
    {
        #region Declaration
        POKIPIDAL POKPIDAL = new POKIPIDAL(Connections.Procurement);
        #endregion
        #region Methods

        public Result GetStartupData(string UserID)
        {
            return POKPIDAL.GetStartupData(UserID);
        }
        public Result GetKPIRptData(long Property, string StartDate, string EndDate, int StartRecord, int CatNonCat)
        {
            return POKPIDAL.GetKPIRptData(Property, StartDate, EndDate, StartRecord, CatNonCat);
        }

        public Result GetKPIRptExcelData(long Property, string StartDate, string EndDate, int CatNonCat)
        {
            return POKPIDAL.GetKPIRptExcelData(Property, StartDate, EndDate, CatNonCat);
        }
        #endregion
    }
}
