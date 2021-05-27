using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using System.Data.SqlClient;
using System.Collections;
using System.Data;

namespace SecurityCS.DAL
{
    public class CatalogViewDO
    {   
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public CatalogViewDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Methods
        public Result CatalogViewStartUpData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_CATALOG_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result CatalogViewGETITEMS(Int64 categoryID,int Employee_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@categoryID", categoryID);
                objCommand.Parameters.AddWithValue("@employeeid", Employee_ID);
                rst = objDataBase.FillDataSet("SP_CATALOG_GET_ITEM_DATA", objCommand);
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
