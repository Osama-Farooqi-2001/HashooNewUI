using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using Modules.Common;
using System.Collections;
 
namespace Financial_Integration.DAL
{
    class FinancialIntDAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        public FinancialIntDAL(string connectionString)
        {
            objDataBase = new SqlDataAccessLayer(connectionString);
        }
        #endregion

        #region Procedure

        #region Item Group
        public SqlConnection GetConnection()
        {
            return objDataBase.Connection;
        }
        public Result GetStartupData(string User_ID, int Companyid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Userid", User_ID);
                objCommand.Parameters.AddWithValue("@companyid", Companyid);
                rst = objDataBase.FillDataSet("SP_ITEM_GROUP_MAPPING_STARTUP_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetReceiptConsumtionchcking(string User_ID, DateTime fromDate, DateTime toDate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Userid", User_ID);
                objCommand.Parameters.AddWithValue("@fromDate", fromDate);
                objCommand.Parameters.AddWithValue("@toDate", toDate);
                rst = objDataBase.FillDataSet("SP_SETUP_VALIDATE_RECEIPT_AND_ISSUE_CONTROL", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        
        public Result GetCategoryData(Int64 Root_Category_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Root_Category_ID", SqlDbType.BigInt).Value = Root_Category_ID;
                rst = objDataBase.FillDataSet("SP_SETUP_CATEGORY_MASTER_GET", objCommand);
                return rst;
            }
            catch (SqlException exs)
            {
                rst.IsSuccessful = false;
                rst.Message = exs.Message;
                return rst;
            }
            finally
            {
                objCommand = null/* TODO Change to default(_) if this is not a reference type */;
            }
        }
        public Result GetGridCategoryRootData(int Root_Category_ID, int Company_ID, int Property_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Root_Category_ID", Root_Category_ID);
                objCommand.Parameters.AddWithValue("@Company_ID", Company_ID);
                objCommand.Parameters.AddWithValue("@Property_ID", Property_ID);
                rst = objDataBase.FillDataSet("SP_SETUP_ITEM_CATEGORY_COA_MAPPING_GET", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetGridCategoryRootDataReport(int OverCategory_ID, int Branchid, int StartIndex)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@OverCategory_ID", OverCategory_ID);
                objCommand.Parameters.AddWithValue("@Branchid", Branchid);
                objCommand.Parameters.AddWithValue("@StartRecord", StartIndex);
                rst = objDataBase.FillDataSet("SP_SETUP_ITEM_CATEGORY_COA_MAPPING_REPORT_GET", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetGridCategoryRootDataExcelReport(int OverCategory_ID, int Branchid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@OverCategory_ID", OverCategory_ID);
                objCommand.Parameters.AddWithValue("@Branchid", Branchid);

                rst = objDataBase.FillDataSet("SP_SETUP_ITEM_CATEGORY_COA_MAPPING_REPORT_GET_EXCEL", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result DeleteItemGroupTableData(long OverCategoryID, int Branchid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.AddWithValue("@OverCategoryID", OverCategoryID);
                objCommand.Parameters.AddWithValue("@BranchID", Branchid);

                rst = objDataBase.ExecuteScalar("SP_ITEM_GROUP_MAPPING_DELETE_DATA_REPORT", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result InsertItemGroupTableData(int Company_ID, int Branch_ID, int Over_Group_Category_ID, int Item_Group_Category_ID, string Inventory_COA_Code, string Inventory_COA_Title, string Expense_COA_Code, string Expense_COA_Title, string Capex_COA_Code, string Capex_COA_Title, int Prepared_By_ID, bool Is_Active)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.AddWithValue("@Company_ID", Company_ID);
                objCommand.Parameters.AddWithValue("@Branch_ID", Branch_ID);
                objCommand.Parameters.AddWithValue("@Over_Group_Category_ID", Over_Group_Category_ID);
                objCommand.Parameters.AddWithValue("@Item_Group_Category_ID", Item_Group_Category_ID);
                objCommand.Parameters.AddWithValue("@Inventory_COA_Code", Inventory_COA_Code);
                objCommand.Parameters.AddWithValue("@Inventory_COA_Title", Inventory_COA_Title);
                objCommand.Parameters.AddWithValue("@Expense_COA_Code", Expense_COA_Code);
                objCommand.Parameters.AddWithValue("@Expense_COA_Title", Expense_COA_Title);
                objCommand.Parameters.AddWithValue("@Capex_COA_Code", Capex_COA_Code);
                objCommand.Parameters.AddWithValue("@Capex_COA_Title", Capex_COA_Title);
                objCommand.Parameters.AddWithValue("@Prepared_By_ID", Prepared_By_ID);
                objCommand.Parameters.AddWithValue("@Is_Active", Is_Active);

                rst = objDataBase.ExecuteScalar("SP_ITEM_GROUP_MAPPING_INSERT_DATA", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        #endregion
        #region Setup Department
        public Result GetGridDepartmentRootData(int Branchid, int Companyid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Branchid", Branchid);
                objCommand.Parameters.AddWithValue("@Companyid", Companyid);

                rst = objDataBase.FillDataSet("SETUP_DEPARTMENT_MAPPING_WITH_COA_GET", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetGridDepartmentRootDataReport(int CompanyID, int Branchid, int StartIndex, string Departmentid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Companyid", CompanyID);
                objCommand.Parameters.AddWithValue("@Branchid", Branchid);
                objCommand.Parameters.AddWithValue("@Departmentid", Departmentid);
                objCommand.Parameters.AddWithValue("@StartRecord", StartIndex);

                rst = objDataBase.FillDataSet("SP_SETUP_DEPARTMENT_COA_MAPPING_REPORT_GET", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetGridDepartmentRootDataExcelReport(int CompanyID, int Branchid, string Departmentid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Companyid", CompanyID);
                objCommand.Parameters.AddWithValue("@Branchid", Branchid);
                objCommand.Parameters.AddWithValue("@Departmentid", Departmentid);


                rst = objDataBase.FillDataSet("SP_SETUP_DEPARTMENT_COA_MAPPING_REPORT_GET_EXCEL", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result DeleteDepartmentTableData(int Branchid, int Companyid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {


                objCommand.Parameters.AddWithValue("@BranchID", Branchid);
                objCommand.Parameters.AddWithValue("@CompanyID", Companyid);

                rst = objDataBase.ExecuteScalar("SP_SETUP_DEPARTMENT_COA_MAPPING_DELETE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result InsertDepartmentTableData(int Company_ID, int Branch_ID, int Departmentid, string Department_COA_Code, int Prepared_By_ID, bool Is_Active)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.AddWithValue("@Company_ID", Company_ID);
                objCommand.Parameters.AddWithValue("@Branch_ID", Branch_ID);
                objCommand.Parameters.AddWithValue("@Department_id", Departmentid);
                objCommand.Parameters.AddWithValue("@Department_COA_Code", Department_COA_Code);

                objCommand.Parameters.AddWithValue("@Prepared_By_ID", Prepared_By_ID);
                objCommand.Parameters.AddWithValue("@Is_Active", Is_Active);

                rst = objDataBase.ExecuteScalar("SP_SETUP_DEPARTMENT_COA_MAPPING_INSERT_DATA", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        #endregion
        #region Setup Supplier
        public Result GetGridSupplierRootData(int Branchid, int Company_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Branchid", Branchid);
                objCommand.Parameters.AddWithValue("@Company_ID", Company_ID);

                rst = objDataBase.FillDataSet("SETUP_SUPPLIER_MAPPING_WITH_COA_GET", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetGridSupplierRootDataReport(int CompanyID, int Branchid, int StartIndex, string SupplierID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Companyid", CompanyID);
                objCommand.Parameters.AddWithValue("@Branchid", Branchid);
                objCommand.Parameters.AddWithValue("@Supplierid", SupplierID);
                objCommand.Parameters.AddWithValue("@StartRecord", StartIndex);

                rst = objDataBase.FillDataSet("SP_SETUP_SUPPLIER_COA_MAPPING_REPORT_GET", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetGridSupplierRootDataExcelReport(int CompanyID, int Branchid, string SupplierID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Companyid", CompanyID);
                objCommand.Parameters.AddWithValue("@Branchid", Branchid);
                objCommand.Parameters.AddWithValue("@Supplierid", SupplierID);


                rst = objDataBase.FillDataSet("SP_SETUP_SUPPLIER_COA_MAPPING_REPORT_GET_EXCEL", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result DeleteSupplierTableData(int Branchid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {


                objCommand.Parameters.AddWithValue("@BranchID", Branchid);


                rst = objDataBase.ExecuteScalar("SP_SETUP_SUPPLIER_COA_MAPPING_DELETE", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result InsertSupplierTableData(int Company_ID, int Branch_ID, int supplier_id, string supplier_coa_code, int Prepared_By_ID, bool Is_Active)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.AddWithValue("@Company_ID", Company_ID);
                objCommand.Parameters.AddWithValue("@Branch_ID", Branch_ID);
                objCommand.Parameters.AddWithValue("@Supplier_ID", supplier_id);
                objCommand.Parameters.AddWithValue("@Supplier_COA_Code", supplier_coa_code);

                objCommand.Parameters.AddWithValue("@Prepared_By_ID", Prepared_By_ID);
                objCommand.Parameters.AddWithValue("@Is_Active", Is_Active);

                rst = objDataBase.ExecuteScalar("SP_SETUP_SUPPLIER_COA_MAPPING_INSERT_DATA", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        #endregion
        #region Setup Tax
        public Result InsertTaxTableData(int Company_ID, int Branch_ID, string Tax_Name, decimal Tax_Rate, string Tax_COA_Code, string Tax_COA_Title, int Prepared_By_ID, bool Is_Active)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.AddWithValue("@Company_ID", Company_ID);
                objCommand.Parameters.AddWithValue("@Branch_ID", Branch_ID);
                objCommand.Parameters.AddWithValue("@Tax_Name", Tax_Name);
                objCommand.Parameters.AddWithValue("@Tax_Rate", Tax_Rate);
                objCommand.Parameters.AddWithValue("@Tax_COA_Code", Tax_COA_Code);

                objCommand.Parameters.AddWithValue("@Tax_COA_Title", Tax_COA_Title);

                objCommand.Parameters.AddWithValue("@Prepared_By_ID", Prepared_By_ID);
                objCommand.Parameters.AddWithValue("@Is_Active", Is_Active);

                rst = objDataBase.ExecuteScalar("SP_SETUP_TAX_COA_MAPPING_INSERT_DATA", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result UpdateTaxTableData(int Company_ID, int Branch_ID, int TaxMappingid, string Tax_Name, decimal Tax_Rate, string Tax_COA_Code, string Tax_COA_Title, int ModifiedBy, bool Is_Active)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {

                objCommand.Parameters.AddWithValue("@Company_ID", Company_ID);
                objCommand.Parameters.AddWithValue("@Branch_ID", Branch_ID);
                objCommand.Parameters.AddWithValue("@Tax_Name", Tax_Name);
                objCommand.Parameters.AddWithValue("@Tax_Rate", Tax_Rate);
                objCommand.Parameters.AddWithValue("@Tax_COA_Code", Tax_COA_Code);

                objCommand.Parameters.AddWithValue("@Tax_COA_Title", Tax_COA_Title);
                objCommand.Parameters.AddWithValue("@Tax_Mapping_ID", TaxMappingid);
                objCommand.Parameters.AddWithValue("@Modified_By_ID", ModifiedBy);
                objCommand.Parameters.AddWithValue("@Is_Active", Is_Active);

                rst = objDataBase.ExecuteScalar("SP_SETUP_TAX_COA_MAPPING_UPDATE_DATA", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }
        public Result GetGridTaxRootData(int Branchid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Branchid", Branchid);


                rst = objDataBase.FillDataSet("SETUP_TAX_MAPPING_WITH_COA_GET", objCommand);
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
        #region Setup JV Posting
        public Result GetGridPostingRootData(int Branchid, string frmdate, string todate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Branchid", Branchid);
                objCommand.Parameters.AddWithValue("@Fromdate", frmdate);
                objCommand.Parameters.AddWithValue("@Todate", todate);
                rst = objDataBase.FillDataSet("SETUP_PURCHASE_JV_POSTING_GET", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetGridPostingRootExcelData(int Userid, string TransactionID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Employee_ID", Userid);
                objCommand.Parameters.AddWithValue("@Transaction_ID", TransactionID);

                rst = objDataBase.FillDataSet("SETUP_PURCHASE_JV_POSTING_DATA", objCommand);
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
        #region Setup Consumption JV Posting
        public Result GetGridConsumtionPostingRootData(int Branchid, string frmdate, string todate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Branchid", Branchid);
                objCommand.Parameters.AddWithValue("@Fromdate", frmdate);
                objCommand.Parameters.AddWithValue("@Todate", todate);
                rst = objDataBase.FillDataSet("SETUP_CONSUMPTION_JV_POSTING_GET", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetGridConsumtionPostingRootExcelData(int Userid, string TransactionID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Employee_ID", Userid);
                objCommand.Parameters.AddWithValue("@Transaction_ID", TransactionID);

                rst = objDataBase.FillDataSet("SETUP_CONSUMPTION_JV_POSTING_DATA", objCommand);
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


        #region Setup Purchase Consumption JV Posting
        public Result GetGridPurchaseConsumtionPostingRootData(int Branchid, string frmdate, string todate, int Supplier_ID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Branchid", Branchid);
                objCommand.Parameters.AddWithValue("@Fromdate", frmdate);
                objCommand.Parameters.AddWithValue("@Todate", todate);
                objCommand.Parameters.AddWithValue("@Supplier_ID", Supplier_ID);
                rst = objDataBase.FillDataSet("SETUP_PURCHASE_CONSUMPTION_JV_POSTING_GET", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result UnpostData(int Employee_ID, string TransactionID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Employee_ID", Employee_ID);
                objCommand.Parameters.AddWithValue("@Transaction_ID", TransactionID);

                rst = objDataBase.FillDataSet("SETUP_CONSUMPTION_JV_UNPOSTING_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result CheckCOACodes(string TransactionID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Transaction_ID", TransactionID);

                rst = objDataBase.FillDataSet("GET_SUPPLIER_ITEMGROUP_CODES_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }


        public Result GetGridPostingPurchaseConsumptionRootExcelData(int Userid, string TransactionID)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Employee_ID", Userid);
                objCommand.Parameters.AddWithValue("@Transaction_ID", TransactionID);

                rst = objDataBase.FillDataSet("SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA", objCommand);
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

        #endregion

        #region FxFinanceLogs procedures
        public Result GetFxFinanceLogsStartupData(string User_ID, int Companyid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Userid", User_ID);
                objCommand.Parameters.AddWithValue("@companyid", Companyid);
                rst = objDataBase.FillDataSet("SP_Fx_Finance_Logs_STARTUP_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result GetFxFinanceLogsReportData(long Property, string StartDate, string EndDate, int StartRecord, int IsExcelDownload, int FormID, int JVType)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property", SqlDbType.BigInt).Value = Property;
                objCommand.Parameters.Add("@FromDate", SqlDbType.NVarChar).Value = StartDate;
                objCommand.Parameters.Add("@ToDate", SqlDbType.NVarChar).Value = EndDate;
                objCommand.Parameters.Add("@StartRecord", SqlDbType.Int).Value = StartRecord;
                objCommand.Parameters.Add("@IsExcelDownload", SqlDbType.Int).Value = IsExcelDownload;
                objCommand.Parameters.Add("@Form_ID", SqlDbType.Int).Value = FormID;
                objCommand.Parameters.Add("@JVType", SqlDbType.Int).Value = JVType;
                rst = objDataBase.FillDataSet("SP_GET_Fx_Finance_Logs_REPORT_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetFxFinanceLogsReportData(long Property, string EndDate, int DownloadJson)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property", SqlDbType.BigInt).Value = Property;
                objCommand.Parameters.Add("@ToDate", SqlDbType.NVarChar).Value = EndDate;
                objCommand.Parameters.Add("@JsonDownload", SqlDbType.Int).Value = DownloadJson;
                rst = objDataBase.FillDataSet("SP_GET_FX_FINANCE_LOGS_REPUSH_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetFxFinanceLogsReportDataWithNullParentId(long Property, string EndDate)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.Add("@Property", SqlDbType.BigInt).Value = Property;
                objCommand.Parameters.Add("@ToDate", SqlDbType.NVarChar).Value = EndDate;
                rst = objDataBase.FillDataSet("SP_GET_FX_FINANCE_LOGS_REPUSH_DATA_WITH_NULL_PARENTID", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }

        public Result GetPostFxFinanceStartupData(string User_ID, int Companyid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Userid", User_ID);
                objCommand.Parameters.AddWithValue("@companyid", Companyid);
                rst = objDataBase.FillDataSet("SP_Post_Fx_Finance_STARTUP_DATA_REPORT", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }
        public Result PostFxFinanceDATA(int PropertyID, string UserId)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@PropertyID", PropertyID);
                objCommand.Parameters.AddWithValue("@UserId", UserId);
                rst = objDataBase.FillDataSet("SP_Post_Fx_Finance_DATA", objCommand);
                return rst;
            }
            catch (SqlException ex)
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
                rst = objDataBase.ExecuteScalar("SP_FX_LOGS_INSERT", objCommand, false);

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

        //public Result UnPostFxFinanceDATA(int PropertyID)
        //{
        //    Result rst = new Result();
        //    SqlCommand objCommand = new SqlCommand();
        //    try
        //    {
        //        objCommand.Parameters.AddWithValue("@PropertyID", PropertyID);
        //        rst = objDataBase.FillDataSet("SP_UnPost_Fx_Finance_DATA_JOB", objCommand);
        //        return rst;
        //    }
        //    catch (SqlException ex)
        //    {
        //        rst.IsSuccessful = false;
        //        rst.Message = ex.Message;
        //        return rst;
        //    }
        //}
        #endregion

        #region One Time Supplier

        public Result GetOneTimeSupplierData(int Branchid)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {
                objCommand.Parameters.AddWithValue("@Branchid", Branchid);


                rst = objDataBase.FillDataSet("Get_One_Time_Supplier", objCommand);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                return rst;
            }
        }


        public Result InsertOneTimeSupplierTableData(int Branch_ID, int supplier_id, string supplier_coa_code, int Prepared_By_ID, bool Is_Active)
        {
            Result rst = new Result();
            SqlCommand objCommand = new SqlCommand();
            try
            {


                objCommand.Parameters.AddWithValue("@Branch_ID", Branch_ID);
                objCommand.Parameters.AddWithValue("@Supplier_ID", supplier_id);
                objCommand.Parameters.AddWithValue("@Supplier_COA_Code", supplier_coa_code);

                objCommand.Parameters.AddWithValue("@Prepared_By_ID", Prepared_By_ID);
                objCommand.Parameters.AddWithValue("@Is_Active", Is_Active);

                rst = objDataBase.ExecuteScalar("SP_SETUP_ONE_TIME_SUPPLIER_COA_INSERT_DATA", objCommand, false);
                return rst;
            }
            catch (SqlException ex)
            {
                rst.IsSuccessful = false;
                rst.Message = ex.Message.ToString();
                return rst;
            }
        }

        #endregion
    
    }
}
