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
    class RecipeCostingDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public RecipeCostingDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        #endregion

        #region Methods
        public Result GetStartUpData(int Employee_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@p_Employee_ID", SqlDbType.Int).Value = Employee_ID;

                rst = objDataBase.FillDataSet("SP_GET_LOAD_RECIPE_MASTER", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetConsistofasperitem(int Branch_ID, string Item_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@p_Branchid", SqlDbType.Int).Value = Branch_ID;
                objCommand.Parameters.Add("@p_ItemID", SqlDbType.NVarChar).Value = Item_ID;
                rst = objDataBase.FillDataSet("SETUP_GET_WEIGHT_CONSISTOF_AS_PER_ITEM_ID", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetRecipeComConfigValue( string UOM)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {                                                                
                objCommand.Parameters.Add("@Unit_ID", SqlDbType.NVarChar).Value = UOM;
                rst = objDataBase.FillDataSet("SP_GET_RECIPE_COM_CONFIG", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetRecipeReport(string RecipeID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = RecipeID;
                rst = objDataBase.FillDataSet("SP_GET_LIST_RECIPE_DATA_BY_ID_FOR_REPORT", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }


        public Result GetRecipeReportDetail(string RecipeID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = RecipeID;
                rst = objDataBase.FillDataSet("SP_GET_LIST_RECIPE_DATA_BY_ID_FOR_DETAIL_REPORT", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }
        public Result GetDetail(string RecipeID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@Transaction_ID", SqlDbType.VarChar).Value = RecipeID;
                rst = objDataBase.FillDataSet("SP_GET_RECIPE_LIST_DETAIL", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }
        public Result GetCostofSaleValue(int Employee_ID, string Item_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@Employee_ID", SqlDbType.Int).Value = Employee_ID;
                objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = Item_ID;
                rst = objDataBase.FillDataSet("SP_GET_UNIT_PRICE_BY_FIFO_METHOD", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }
        public Result GetItemIDbySupplier(int Category_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@p_Category_ID", SqlDbType.Int).Value = Category_ID;

                rst = objDataBase.FillDataSet("SP_GET_ITEM_DETAIL_BY_CATEGORY_ID", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetRecipeData(int Recipe_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@Recipe_ID", SqlDbType.Int).Value = Recipe_ID;

                rst = objDataBase.FillDataSet("SP_GET_LIST_DATA_BY_ID", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result GetRecipeListData(string txtRecipe, int majorGroup, int Property, int RecipeCuisine, int RecipeGroup, string From_Date, string To_Date)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {
                objCommand.Parameters.Add("@MajorGroup", SqlDbType.Int).Value = majorGroup;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property;
                objCommand.Parameters.Add("@RecipeCuisine", SqlDbType.Int).Value = RecipeCuisine;
                objCommand.Parameters.Add("@RecipeGroup", SqlDbType.Int).Value = RecipeGroup;
                objCommand.Parameters.Add("@From_Date", SqlDbType.NVarChar).Value = From_Date;
                objCommand.Parameters.Add("@To_Date", SqlDbType.NVarChar).Value = To_Date;
                objCommand.Parameters.Add("@RecipeTitle", SqlDbType.NVarChar).Value = txtRecipe;
                rst = objDataBase.FillDataSet("SP_GET_RECIPE_LIST_DATA", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result FillDataUpload()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();

            try
            {

                rst = objDataBase.FillDataSet("SP_GET_FILL_RECIPE_DROP_DOWN", objCommand);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }

        }

        public Result InsertRecord(ArrayList @params)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                object param = null;
                foreach (object param_loopVariable in @params)
                {
                    param = param_loopVariable;
                    objCommand.Parameters.Add(param);
                }
                rst = objDataBase.ExecuteScalar("SP_RECIPE_MASTER_INSERT_DATA", objCommand, false);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;

            }
            finally
            {
                objCommand = null;
            }

        }

        public Result UpdateRecord(ArrayList @params)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                object param = null;
                foreach (object param_loopVariable in @params)
                {
                    param = param_loopVariable;
                    objCommand.Parameters.Add(param);
                }
                rst = objDataBase.ExecuteScalar("SP_RECIPE_MASTER_UPDATE_DATA", objCommand, false);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;

            }
            finally
            {
                objCommand = null;
            }

        }
        #endregion
    }
}
