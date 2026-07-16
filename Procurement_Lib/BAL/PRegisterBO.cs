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
    public class PRegisterBO
    {
        #region Declaration
        PRegisterDAL PRegisterDAL = new PRegisterDAL(Connections.Procurement);
        #endregion
        #region Methods

        public Result GetStartupData(string UserID)
        {
            return PRegisterDAL.GetStartupData(UserID);
        }

        public Result GetPRegisterData(string StartDate, string EndDate, int StartRecord, string Supplier,string Store,string Property)
        {
            return PRegisterDAL.GetPRegisterData( StartDate, EndDate, StartRecord,Supplier,Store,Property);
        }

        public Result GetPRegisterExcelData(string StartDate, string EndDate, string Supplier, string Store, string Property)
        {
            return PRegisterDAL.GetPRegisterExcelData(StartDate, EndDate, Supplier, Store, Property);
        }


        public Result GetWarehouseByPropertyID(int Property_ID)
        {
            return PRegisterDAL.GetWarehouseByPropertyID(Property_ID);
        }

        #endregion
    }
}
