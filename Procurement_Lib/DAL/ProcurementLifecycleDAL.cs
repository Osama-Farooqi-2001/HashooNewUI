using Modules.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Procurement_Lib.DAL
{
    class ProcurementLifecycleDAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public ProcurementLifecycleDAL(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedure
        
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result GetStartupData(string UserID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@UserID", SqlDbType.NVarChar).Value = UserID;
                rst = objDataBase.FillDataSet("SP_PROCUREMENT_LIFECYCLE_REPORT_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetProcurementLifecycleReportData(long Property, string StartDate, string EndDate, int StartRecord, int CatalogueNonCatalogue, int IsExcelDownload, int FormID, int MajorGroupCategory, int ShowArticles, string PRID, string PRType, string ExpenseType, string Item_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property", SqlDbType.BigInt).Value = Property;
                objCommand.Parameters.Add("@FromDate", SqlDbType.DateTime).Value = StartDate;
                objCommand.Parameters.Add("@ToDate", SqlDbType.DateTime).Value = EndDate;
                objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = StartRecord;
                objCommand.Parameters.Add("@CatNonCat", SqlDbType.Int).Value = CatalogueNonCatalogue;
                objCommand.Parameters.Add("@IsExcelDownload", SqlDbType.Int).Value = IsExcelDownload;
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = FormID;
                objCommand.Parameters.Add("@MajorGroupCategory", SqlDbType.Int).Value = MajorGroupCategory;
                objCommand.Parameters.Add("@ShowArticles", SqlDbType.Int).Value = ShowArticles;
                objCommand.Parameters.Add("@PRID", SqlDbType.NVarChar).Value = PRID;
                objCommand.Parameters.Add("@PR_Type", SqlDbType.NVarChar).Value = PRType;
                objCommand.Parameters.Add("@Expense_Type", SqlDbType.NVarChar).Value = ExpenseType;
                objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = Item_ID;
                rst = objDataBase.FillDataSet("SP_GET_PROCUREMENT_LIFECYCLE_REPORT_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        #endregion

    }
}
