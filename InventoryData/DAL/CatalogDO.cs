using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Modules.Common;
using System.Collections;


namespace InventoryData.DAL
{
    class CatalogDO
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public CatalogDO(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedure
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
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
                rst = objDataBase.ExecuteScalar("SP_CATALOG_MASTER_INSERT", objCommand, false);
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

        public string UpdateRecord(ArrayList data, DataTable AttachmentDetailTable, DataTable ItemDetails)
        {
            var Detail = new SqlParameter("@AttachmentDetail", AttachmentDetailTable);
            Detail.SqlDbType = SqlDbType.Structured;

            var ItemDetailGrid = new SqlParameter("@ItemDetails", ItemDetails);
            ItemDetailGrid.SqlDbType = SqlDbType.Structured;

            string _RetVal = null;
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Catalog_id", SqlDbType.VarChar).Value = data[0];
                objCommand.Parameters.Add("@Catalog_Title", SqlDbType.VarChar).Value = data[1];
                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = data[2];
                objCommand.Parameters.Add("@Quotation_ID", SqlDbType.VarChar).Value = data[3];

                objCommand.Parameters.Add("@Modified_By_ID", SqlDbType.BigInt).Value = data[4];
                objCommand.Parameters.Add("@Modified_Date", SqlDbType.DateTime).Value = data[5];
                objCommand.Parameters.Add("@Is_Active", SqlDbType.TinyInt).Value = data[6];
                objCommand.Parameters.Add("@Branches", SqlDbType.NVarChar).Value = data[7];
                objCommand.Parameters.Add("@Comments", SqlDbType.NVarChar).Value = data[8];
                objCommand.Parameters.Add("@ValidityDate", SqlDbType.DateTime).Value = data[9];
                objCommand.Parameters.Add("@Effective_Date", SqlDbType.DateTime).Value = data[10];
                objCommand.Parameters.Add(Detail);
                objCommand.Parameters.Add(ItemDetailGrid);
                _RetVal = objDataBase.UpdateBySpParameters("SP_CATALOG_MASTER_UPDATE", objCommand);

                return _RetVal;
            }
            catch (Exception ex)
            {
                ex.ToString();
                return ex.ToString();
            }

            finally
            {
                objCommand = null;
            }

        }

        public Result InsertItemCatalogDetailRecord(ArrayList @params)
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
                rst = objDataBase.ExecuteScalar("SP_CATALOG_ITEM_DETAIL_INSERT", objCommand, true);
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

        public Result DeleteCatalogItemDetailRecord(ArrayList @params)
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
                rst = objDataBase.ExecuteScalar("SP_CATALOG_ITEM_DETAIL_DELETE", objCommand, true);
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

        public Result GetCatalogMasterData(string _CatalogTitle, int Employee_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            try
            {
                param.Add("Catalog_Title");
                paramValues.Add(_CatalogTitle);
                param.Add("@p_Employee_ID");
                paramValues.Add(Employee_ID);
                rst = objDataBase.FillDataSet("SP_CATALOG_MASTER_GET_DATA", param, paramValues);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetCatalogItemDetailData(long Catalog_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            try
            {
                param.Add("Catalog_ID");
                paramValues.Add(Catalog_ID);
                rst = objDataBase.FillDataSet("SP_CATALOG_ITEM_DETAIL_DATA", param, paramValues);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetValidDateValue(DateTime EffectiveDate, string ItemID, DateTime ValidityDate, string Branch_Id, int Supplier_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@VALIDITYDATE", SqlDbType.DateTime).Value = ValidityDate;
                objCommand.Parameters.Add("@ItemID", SqlDbType.NVarChar).Value = ItemID;
                objCommand.Parameters.Add("@EffectiveDate", SqlDbType.DateTime).Value = EffectiveDate;
                objCommand.Parameters.Add("@Branch_Id", SqlDbType.NVarChar).Value = Branch_Id;
                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = Supplier_ID;
                rst = objDataBase.FillDataSet("SP_GET_VALIDITEMS", objCommand, false);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetCatalogMappingData(int Catalog_ID, int Company_ID)
        {
            Result rst = new Result();
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            try
            {
                param.Add("@p_CatalogID");
                paramValues.Add(Catalog_ID);

                param.Add("@CompanyID");
                paramValues.Add(Company_ID);

                rst = objDataBase.FillDataSet("SP_CATALOG_GET_DATA_MAPPING", param, paramValues);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetStartUpData()
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                //objCommand.Parameters.Add("@EmployeeID", SqlDbType.BigInt).Value = EmployeeID;
                rst = objDataBase.FillDataSet("SP_CATALOG_MASTER_STARTUP_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetddlBranches(int CompanyId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@CompanyId", SqlDbType.Int).Value = CompanyId;
                rst = objDataBase.FillDataSet("SP_GET_BRANCHES", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetItemMasterData(string Status)
        {
            Result rst = null;
            ArrayList param = new ArrayList();
            ArrayList paramValues = new ArrayList();
            try
            {
                param.Add("Status");
                paramValues.Add(Status);
                rst = objDataBase.FillDataSet("SP_GET_ITEM_ALL_DATA", param, paramValues);
                return rst;

            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetStartUpReportData(int Employee_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@EmployeeID", SqlDbType.BigInt).Value = Employee_ID;
                rst = objDataBase.FillDataSet("SP_CATALOG_MASTER_STARTUP_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetCatalogByBranch(string Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property_ID", SqlDbType.NVarChar).Value = Property_ID;
                rst = objDataBase.FillDataSet("SP_CATALOG_GET_DATA_BY_BRANCH", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetCBReport(string _Catalog, long _SupplierID, int Employee_ID, int Property_ID, string EffectiveDate_From, string EffectiveDate_To, string Validity_From, string Validity_To, string quoute_ref, string BPO_ID, string CatalogueActive, string Item_ID, string ExpiredValid, string ValidityDate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Supplier_ID", SqlDbType.BigInt).Value = (_SupplierID == 0 ? 0 : _SupplierID);
                //objCommand.Parameters.Add("@Catalog", SqlDbType.VarChar).Value = (string.IsNullOrEmpty(_Catalog) ? null : _Catalog);
                objCommand.Parameters.Add("@Catalog", SqlDbType.VarChar).Value = (_Catalog);
                objCommand.Parameters.Add("@p_Employee_ID", SqlDbType.VarChar).Value = Employee_ID;
                objCommand.Parameters.Add("@Property_ID", SqlDbType.Int).Value = Property_ID;
                objCommand.Parameters.Add("@Quotation_Ref", SqlDbType.NVarChar).Value = quoute_ref;
                objCommand.Parameters.Add("@EffectiveDate_From", SqlDbType.VarChar).Value = EffectiveDate_From;
                objCommand.Parameters.Add("@EffectiveDate_To", SqlDbType.VarChar).Value = EffectiveDate_To;
                objCommand.Parameters.Add("@ValidityDate_From", SqlDbType.VarChar).Value = Validity_From;
                objCommand.Parameters.Add("@ValidityDate_To", SqlDbType.VarChar).Value = Validity_To;
                objCommand.Parameters.Add("@BPO_ID", SqlDbType.VarChar).Value = BPO_ID;
                objCommand.Parameters.Add("@CatalogueActive", SqlDbType.NVarChar).Value = CatalogueActive;
                objCommand.Parameters.Add("@Item_ID", SqlDbType.NVarChar).Value = Item_ID;
                objCommand.Parameters.Add("@ExpiredValid", SqlDbType.NVarChar).Value = ExpiredValid;
                objCommand.Parameters.Add("@ValidityDate_Only_To", SqlDbType.VarChar).Value = ValidityDate;
                rst = objDataBase.FillDataSet("SP_CATALOG_REPORT", objCommand);
                return rst;
            }
            catch (Exception ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result UpdateCatalogItemDetailRecord(ArrayList @params)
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
                rst = objDataBase.ExecuteScalar("SP_CATALOG_ITEM_DETAIL_UPDATE", objCommand, true);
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
