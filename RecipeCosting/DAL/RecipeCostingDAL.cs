using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using System.Data.SqlClient;
using System.Collections;
using System.Data;


namespace RecipeCosting.DAL
{
    public class RecipeCostingDAL
    {
        #region Declaration

        private SqlDataAccessLayer objDataBase;
        public RecipeCostingDAL(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }
    }
}
