using Modules.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace InventoryData.DAL
{
    class ItemArticleDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public ItemArticleDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedure
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }

        public Result fillddlExpenditureType()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_GET_ITEMARTICLE_EXPENDITURE_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result fillddlAssetCode()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_GET_ITEMARTICLE_ASSETCODE_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result fillddlFinancialCapexHead()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_GET_ITEMARTICLE_FINANCIALCAPEXHEAD_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result fillddlMeasurment()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_GET_ITEMARTICLE_MEMBERSHIP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result fillddlWarehouseid()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_GET_ITEMARTICLE_WAREHOUSEID_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetCategoryCodeData(string Category_Code)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Category_Code", SqlDbType.VarChar).Value = Category_Code;
                rst = objDataBase.FillDataSet("SP_GET_ITEMARTICLE_GETCATEGORYCODE", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result fillddlCategory()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                rst = objDataBase.FillDataSet("SP_GET_FILLCATEGORY", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetRootCategoryData(string RootCategoryId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Root_Category_Id", SqlDbType.VarChar).Value = RootCategoryId;
                rst = objDataBase.FillDataSet("SP_GET_ITEMARTICLE_LASTLEVEL_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetCategoryRootData(Int64 Root_Category_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                param.Add("Root_Category_ID");
                paramValues.Add(Root_Category_ID);
                rst = FillResultDataSet("SP_CATEGORY_ROOT_DATA", param, paramValues);
                return rst;
            }
            catch (SqlException exs)
            {
                rst.IsSuccessful = false;
                rst.Message = exs.Message;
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

        public Result InsertFinancialRecord(ArrayList @params)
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
                rst = objDataBase.ExecuteScalar("SP_INS_ARTICLE_FINANCIAL_DATA", objCommand, false);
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
                rst = objDataBase.ExecuteScalar("SP_UPD_ARTICLE_DATA", objCommand, false);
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
                rst = objDataBase.ExecuteScalar("SP_INS_ARTICLE_DATA", objCommand, false);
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

        public Result GetCategoryData(Int64 Root_Category_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                param.Add("Root_Category_ID");
                paramValues.Add(Root_Category_ID);
                rst = FillResultDataSet("SP_SETUP_CATEGORY_MASTER_GET", param, paramValues);
                return rst;
            }
            catch (SqlException exs)
            {
                rst.IsSuccessful = false;
                rst.Message = exs.Message;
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

        public Result GetCategoryCode(Int64 Category_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                param.Add("@Category_ID");
                paramValues.Add(Category_ID);
                rst = FillResultDataSet("SP_GET_CATEGORY_CODE", param, paramValues);
                return rst;
            }
            catch (SqlException exs)
            {
                rst.IsSuccessful = false;
                rst.Message = exs.Message;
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

        public string Asset_Code_Insert(string Major, string MajorDesc, string Minor, string MinorDesc, string SubMinor, string SubMinorDesc)
        {
            string rst;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                ArrayList @params = new ArrayList();
                @params.Add(new SqlParameter("@Major", Major));
                @params.Add(new SqlParameter("@MajorDecs", MajorDesc));
                @params.Add(new SqlParameter("@Minor", Minor));
                @params.Add(new SqlParameter("@MinorDecs", MinorDesc));
                @params.Add(new SqlParameter("@SubMinor", SubMinor));
                @params.Add(new SqlParameter("@SubMinorDecs", SubMinorDesc));
                object param;
                foreach (var par in @params)
                {
                    objCommand.Parameters.Add(par);
                }

                rst = ExecuteNonQuery("SP_ASSET_CODE_INSERT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst = ex.Message;
                return rst;
            }
        }

        public Result FillResultDataSet(string _SpName, ArrayList @params, ArrayList paramValues)
        {
            Result rst = new Result();
            try
            {
                SqlCommand objSqlCommand = new SqlCommand();
                objSqlCommand.CommandType = CommandType.StoredProcedure;
                objSqlCommand.CommandText = _SpName;
                objSqlCommand.Connection = GetConnection();
                objSqlCommand.CommandTimeout = 200;
                PopulateSqlCommand(objSqlCommand, @params, paramValues);
                SqlDataAdapter da = new SqlDataAdapter(objSqlCommand);
                DataSet ds = new DataSet();
                da.Fill(ds);
                rst.IsSuccessful = true;
                rst.ResultSet = ds;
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
                if (GetConnection().State == ConnectionState.Open)
                {
                    GetConnection().Close();
                }
            }
        }

        public string ExecuteNonQuery(string _SpName, SqlCommand _objSqlCommand)
        {
            try
            {
                SqlCommand _myCmd;
                _myCmd = _objSqlCommand;
                _myCmd.CommandType = CommandType.StoredProcedure;
                _myCmd.CommandText = _SpName;
                _myCmd.Connection = GetConnection();
                if (GetConnection().State == ConnectionState.Closed)
                {
                    GetConnection().Open();
                }

                _myCmd.ExecuteNonQuery();
                return "1;The record has been saved successfully!";
            }
            catch (Exception ex)
            {
                return "0;" + ex.Message.ToString();
            }
        }

        private void PopulateSqlCommand(SqlCommand command, ArrayList @params, ArrayList paramsValues)
        {
            int index = 0;
            for (index = 0; index <= @params.Count - 1; index++)
            {
                command.Parameters.Add(new SqlParameter(@params[index].ToString(), paramsValues[index]));
            }
        }

        public Result GetGridViewData(string DropdownFilter, string TextFilter, int Form_Id, int Row_Index)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@ItemName", SqlDbType.VarChar).Value = TextFilter;
                objCommand.Parameters.Add("@Category_Id", SqlDbType.VarChar).Value = DropdownFilter;
                objCommand.Parameters.Add("@Form_Id", SqlDbType.Int).Value = Form_Id;
                objCommand.Parameters.Add("@Row_Index", SqlDbType.Int).Value = Row_Index;
                rst = objDataBase.FillDataSet("SP_GET_ITEMARTICLE_GRIDVIEW_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result IfExists(string ItemId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Item_Id", SqlDbType.VarChar).Value = ItemId;
                rst = objDataBase.FillDataSet("SP_GET_ITEMARTICLE_EXIST_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetData(string ItemId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@ItemId", SqlDbType.VarChar).Value = ItemId;
                rst = objDataBase.FillDataSet("SP_GET_ITEMARTICLE_GETDATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public bool ImportManualAging(DataTable ImportedData, ref string strMsg)
        {
            try
            {
                StringBuilder strSql = new StringBuilder("");
                int idx = 0;
                foreach (DataRow dr in ImportedData.Rows)
                {
                    strSql = new StringBuilder("");
                    strSql.Append("INSERT INTO SETUP_CATEGORY_MASTER(Make_ID,Make_Date,Root_Category_ID,Category_Code,Category_Name) VALUES(");
                    strSql.Append("'").Append(dr[0]).Append("',");
                    strSql.Append("'").Append(dr[1]).Append("',");
                    strSql.Append("'").Append(dr[2]).Append("',");
                    strSql.Append("'").Append(dr[3]).Append("',");
                    strSql.Append("'").Append(dr[4]).Append("')");
                    UpdateByQuery(strSql.ToString());
                    idx += 1;
                }

                strMsg = string.Format("{0} rows inserted successfully!", idx);
            }
            catch (SqlException exs)
            {
                strMsg = exs.Message;
                return false;
            }
            catch (Exception ex)
            {
                strMsg = ex.Message;
                return false;
            }
            return true;
        }

        public bool ImportManualItem(DataTable ImportedData, ref string strMsg)
        {
            try
            {
                StringBuilder strSql = new StringBuilder("");
                int idx = 0;
                foreach (DataRow dr in ImportedData.Rows)
                {
                    strSql = new StringBuilder("");
                    strSql.Append("INSERT INTO INVENTORY_setup_item_master(Make_ID,Make_Date,Is_Active,Item_ID,Name,Category_ID,Measurement_Type,Warehouse_ID,Minimum_Level,Maximum_Level,Reorder_Level,Standard_Price,Item_Type,Is_Serialized,Expenditure_Type_ID) VALUES(");
                    strSql.Append("'").Append(dr[0]).Append("',");
                    strSql.Append("'").Append(dr[1]).Append("',");
                    strSql.Append("'").Append(dr[2]).Append("',");
                    strSql.Append("'").Append(dr[3]).Append("',");
                    strSql.Append("'").Append(dr[4]).Append("',");
                    strSql.Append("'").Append(dr[5]).Append("',");
                    strSql.Append("'").Append(dr[6]).Append("',");
                    strSql.Append("'").Append(dr[7]).Append("',");
                    strSql.Append("'").Append(dr[8]).Append("',");
                    strSql.Append("'").Append(dr[9]).Append("',");
                    strSql.Append("'").Append(dr[10]).Append("',");
                    strSql.Append("'").Append(dr[11]).Append("',");
                    strSql.Append("'").Append(dr[12]).Append("',");
                    strSql.Append("'").Append(dr[13]).Append("',");
                    strSql.Append("'").Append(dr[14]).Append("')");
                    UpdateByQuery(strSql.ToString());
                    idx += 1;
                }

                strMsg = string.Format("{0} rows inserted successfully!", idx);
            }
            catch (SqlException exs)
            {
                strMsg = exs.Message;
                return false;
            }
            catch (Exception ex)
            {
                strMsg = ex.Message;
                return false;
            }

            return true;
        }

        public bool UpdateByQuery(string _sql)
        {
            SqlCommand _myCmd = new SqlCommand();
            _myCmd.CommandType = CommandType.Text;
            _myCmd.CommandText = _sql;
            _myCmd.Connection = GetConnection();
            try
            {
                if (GetConnection().State == ConnectionState.Closed)
                {
                    GetConnection().Open();
                }

                _myCmd.ExecuteNonQuery();
                GetConnection().Close();
                return true;
            }
            catch (Exception ex)
            {
                GetConnection().Close();
                return false;
            }
        }

        #endregion

    }
}
