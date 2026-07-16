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
    public class MCKIPIBO
    {
        #region Declaration
        MCKIPIDAL MCKPIDAL = new MCKIPIDAL(Connections.Procurement);
        #endregion
        #region Methods
        public Result GetStartupData(string UserID)
        {
            return MCKPIDAL.GetStartupData(UserID);
        }


        public Result GetKPIMctData(long Property, string StartDate, string EndDate, int StartRecord)
        {
            return MCKPIDAL.GetKPIMctData(Property, StartDate, EndDate, StartRecord);
        }

        public Result GetKPIMctExcelData(long Property, string StartDate, string EndDate)
        {
            return MCKPIDAL.GetKPIMctExcelData(Property, StartDate, EndDate);
        }

        #endregion
    }
}
