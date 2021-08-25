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
    public class ProcurementLifecycleBO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        ProcurementLifecycleDAL PROCLIFECYCLEDAL = new ProcurementLifecycleDAL(Connections.Procurement);
        #endregion

        #region Methods

        public Result GetStartupData(string UserID)
        {
            return PROCLIFECYCLEDAL.GetStartupData(UserID);
        }
        public Result GetProcurementLifecycleReportData(long Property, string StartDate, string EndDate, int StartRecord, int CatalogueNonCatalogue, int IsExcelDownload, int FormID, int MajorGroupCategory, int ShowArticles, string PRID, string PRType, string ExpenseType, string Item_ID)
        {
            return PROCLIFECYCLEDAL.GetProcurementLifecycleReportData(Property, StartDate, EndDate, StartRecord, CatalogueNonCatalogue, IsExcelDownload, FormID, MajorGroupCategory, ShowArticles, PRID, PRType, ExpenseType, Item_ID);
        }

        #endregion
    }
}
