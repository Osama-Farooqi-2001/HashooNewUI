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
    public class PRKIPIBO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        PRKIPIDAL PRKPIDAL = new PRKIPIDAL(Connections.Procurement);
        #endregion
        #region Methods

        public Result GetStartupData(string UserID)
        {
            return PRKPIDAL.GetStartupData(UserID);
        }
        public Result GetKPIRptData(long Property, string StartDate, string EndDate, int StartRecord, int CatalogueNonCatalogue)
        {
            return PRKPIDAL.GetKPIRptData(Property, StartDate, EndDate, StartRecord, CatalogueNonCatalogue);
        }

        public Result GetKPIRptExcelData(long Property, string StartDate, string EndDate, int CatalogueNonCatalogue)
        {
            return PRKPIDAL.GetKPIRptExcelData(Property, StartDate, EndDate, CatalogueNonCatalogue);
        }
        #endregion
    }
}
