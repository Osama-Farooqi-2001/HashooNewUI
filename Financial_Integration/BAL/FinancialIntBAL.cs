using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Modules.Common;
using System.Data;
using System.Collections;
using System.Data.SqlClient;
using Financial_Integration.DAL;
using System.IO;
using System.Globalization;
using System.Web;

namespace Financial_Integration.BAL
{
   public class FinancialIntBAL
    {
        #region Declaration
         
        FinancialIntDAL FID = new FinancialIntDAL(Connections.Procurement);
        private SqlDataAccessLayer objDataBase;
        #endregion
        
        #region FxFinanceLogs properties
        private long _Id;
        public long Id
        {
            get { return _Id; }
            set { _Id = value; }
        }
        private long _Logdate;
        public long Logdate
        {
            get { return _Logdate; }
            set { _Logdate = value; }
        }
        private long _Statuscode;
        public long Statuscode
        {
            get { return _Statuscode; }
            set { _Statuscode = value; }
        }
        private long _Requestbody;
        public long Requestbody
        {
            get { return _Requestbody; }
            set { _Requestbody = value; }
        }
        private long _Responsemessage;
        public long Responsemessage
        {
            get { return _Responsemessage; }
            set { _Responsemessage = value; }
        }
        private long _Lastprocess;
        public long Lastprocess
        {
            get { return _Lastprocess; }
            set { _Lastprocess = value; }
        }
        private long _Failureattempt;
        public long Failureattempt
        {
            get { return _Failureattempt; }
            set { _Failureattempt = value; }
        }
        private long _IsDirty;
        public long IsDirty
        {
            get { return _IsDirty; }
            set { _IsDirty = value; }
        }
        private long _PropertyId;
        public long PropertyId
        {
            get { return _PropertyId; }
            set { _PropertyId = value; }
        }
        #endregion

        #region Procedure

        #region Item Group
        public Result GetStartupData(string User_ID, int Companyid)
        {
            return FID.GetStartupData(User_ID, Companyid);
        }

        public Result GetReceiptConsumtionchcking(string User_ID, DateTime fromDate, DateTime toDate)
        {
            return FID.GetReceiptConsumtionchcking(User_ID, fromDate, toDate);
        }

        public Result GetCategoryData(Int64 Root_Category_ID)
        {
            return FID.GetCategoryData(Root_Category_ID);
        }

        public Result GetGridCategoryRootData(int Root_Category_ID, int Company_ID, int Property_ID)
        {
            return FID.GetGridCategoryRootData(Root_Category_ID, Company_ID, Property_ID);
        }
        public Result GetGridCategoryRootDataReport(int OverCategory_ID, int Branchid, int StartIndex)
        {
            return FID.GetGridCategoryRootDataReport(OverCategory_ID, Branchid, StartIndex);

        }

        public Result GetGridCategoryRootDataExcelReport(int OverCategory_ID, int Branchid)
        {
            return FID.GetGridCategoryRootDataExcelReport(OverCategory_ID, Branchid);

        }
        public Result DeleteItemGroupTableData(long OverCategoryID, int Branchid)
        {
            return FID.DeleteItemGroupTableData(OverCategoryID, Branchid);
        }
        public Result InsertItemGroupTableData(int Company_ID, int Branch_ID, int Over_Group_Category_ID, int Item_Group_Category_ID, string Inventory_COA_Code, string Inventory_COA_Title, string Expense_COA_Code, string Expense_COA_Title, string Capex_COA_Code, string Capex_COA_Title, int Prepared_By_ID, bool Is_Active)
        {
            return FID.InsertItemGroupTableData(Company_ID, Branch_ID, Over_Group_Category_ID, Item_Group_Category_ID, Inventory_COA_Code, Inventory_COA_Title, Expense_COA_Code, Expense_COA_Title, Capex_COA_Code, Capex_COA_Title, Prepared_By_ID, Is_Active);
            // Warning!!! Optional parameters not supported
        }
        #endregion

        #region Setup Department
        public Result GetGridDepartmentRootData(int Branchid, int Companyid)
        {
            return FID.GetGridDepartmentRootData(Branchid, Companyid);
        }
        public Result DeleteDepartmentTableData(int Branchid, int Companyid)
        {
            return FID.DeleteDepartmentTableData(Branchid, Companyid);
        }
        public Result GetGridDepartmentRootDataReport(int CompanyID, int Branchid, int StartIndex, string Departmentid)
        {
            return FID.GetGridDepartmentRootDataReport(CompanyID, Branchid, StartIndex, Departmentid);

        }

        public Result GetGridDepartmentRootDataExcelReport(int CompanyID, int Branchid, string Departmentid)
        {
            return FID.GetGridDepartmentRootDataExcelReport(CompanyID, Branchid, Departmentid);

        }
        public Result InsertDepartmentTableData(int Company_ID, int Branch_ID, int Departmentid, string Department_COA_Code, int Prepared_By_ID, bool Is_Active)
        {
            return FID.InsertDepartmentTableData(Company_ID, Branch_ID, Departmentid, Department_COA_Code, Prepared_By_ID, Is_Active);
            // Warning!!! Optional parameters not supported
        }
        #endregion

        #region Setup Supplier
        public Result GetGridSupplierRootData(int Branchid, int Company_ID)
        {
            return FID.GetGridSupplierRootData(Branchid, Company_ID);
        }
        public Result DeleteSupplierTableData(int Branchid)
        {
            return FID.DeleteSupplierTableData(Branchid);
        }

        public Result GetGridSupplierRootDataReport(int CompanyID, int Branchid, int StartIndex, string SupplierID)
        {
            return FID.GetGridSupplierRootDataReport(CompanyID, Branchid, StartIndex, SupplierID);

        }

        public Result GetGridSupplierRootDataExcelReport(int CompanyID, int Branchid, string SupplierID)
        {
            return FID.GetGridSupplierRootDataExcelReport(CompanyID, Branchid, SupplierID);

        }
        public Result InsertSupplierTableData(int Company_ID, int Branch_ID, int supplier_id, string supplier_coa_code, int Prepared_By_ID, bool Is_Active)
        {
            return FID.InsertSupplierTableData(Company_ID, Branch_ID, supplier_id, supplier_coa_code, Prepared_By_ID, Is_Active);
            // Warning!!! Optional parameters not supported
        }
        #endregion

        #region Setup GST
        public Result InsertTaxTableData(int Company_ID, int Branch_ID, string Tax_Name, decimal Tax_Rate, string Tax_COA_Code, string Tax_COA_Title, int Prepared_By_ID, bool Is_Active)
        {
            return FID.InsertTaxTableData(Company_ID, Branch_ID, Tax_Name, Tax_Rate, Tax_COA_Code, Tax_COA_Title, Prepared_By_ID, Is_Active);
            // Warning!!! Optional parameters not supported
        }
        public Result UpdateTaxTableData(int Company_ID, int Branch_ID, int TaxMappingid, string Tax_Name, decimal Tax_Rate, string Tax_COA_Code, string Tax_COA_Title, int ModifiedBy, bool Is_Active)
        {
            return FID.UpdateTaxTableData(Company_ID, Branch_ID, TaxMappingid, Tax_Name, Tax_Rate, Tax_COA_Code, Tax_COA_Title, ModifiedBy, Is_Active);
            // Warning!!! Optional parameters not supported
        }
        public Result GetGridTaxRootData(int Branchid)
        {
            return FID.GetGridTaxRootData(Branchid);
        }
        #endregion

        #region Setup JV Posting
        public Result GetGridPostingRootData(int Branchid, string frmdate, string todate)
        {
            return FID.GetGridPostingRootData(Branchid, frmdate, todate);

        }
        public Result GetGridPostingRootExcelData(int Userid, string TransactionID)
        {
            return FID.GetGridPostingRootExcelData(Userid, TransactionID);
        }
       

        #endregion

        #region Setup Consumption JV Posting

        public Result GetGridConsumtionPostingRootData(int Branchid, string frmdate, string todate)
        {
            return FID.GetGridConsumtionPostingRootData(Branchid, frmdate, todate);
        }
        //public Result GetGridConsumtionPPurchaseostingRootExcelData(int Userid, string TransactionID)
        //{
        //    return FID.GetGridConsumtionPPurchaseostingRootExcelData(Userid, TransactionID);
        //}
       
        #endregion


        #region Setup Purchase / Consumption JV Posting

        public Result GetGridPurchaseConsumtionPostingRootData(int Branchid, string frmdate, string todate, int Supplier_ID)
        {
            return FID.GetGridPurchaseConsumtionPostingRootData(Branchid, frmdate, todate, Supplier_ID);
        }


        public Result GetGridPostingPurchaseConsumptionRootExcelData(int Employee_ID, string Transaction_ID)
        {
            return FID.GetGridPostingPurchaseConsumptionRootExcelData(Employee_ID, Transaction_ID);
        }

        public Result UnpostData(int Employee_ID, string Transaction_ID)
        {
            return FID.UnpostData(Employee_ID, Transaction_ID);
        }

        public Result CheckCOACodes(string Transaction_ID)
        {
            return FID.CheckCOACodes(Transaction_ID);
        }

        public Result GetGridConsumtionPostingRootExcelData(int Userid, string TransactionID)
        {
            return FID.GetGridConsumtionPostingRootExcelData(Userid, TransactionID);
        }

        #endregion

        #endregion

        #region FxFinanceLogs procedures

        public Result GetFxFinanceLogsStartupData(string User_ID, int Companyid)
        {
            return FID.GetFxFinanceLogsStartupData(User_ID, Companyid);
        }
        public Result GetFxFinanceLogsReportData(long Property, string StartDate, string EndDate, int StartRecord, int IsExcelDownload, int FormID, int JvType)
        {
            return FID.GetFxFinanceLogsReportData(Property, StartDate, EndDate, StartRecord, IsExcelDownload, FormID, JvType);
        }

        public Result GetFxFinanceLogsReportData(long Property, string EndDate, int JsonDownload)
        {
            return FID.GetFxFinanceLogsReportData(Property, EndDate, JsonDownload);
        }

        public Result GetFxFinanceLogsReportDataWithNullParentId(long Property, string EndDate)
        {
            return FID.GetFxFinanceLogsReportDataWithNullParentId(Property, EndDate);
        }
        public Result GetPostFxFinanceStartupData(string User_ID, int Companyid)
        {
            return FID.GetPostFxFinanceStartupData(User_ID, Companyid);
        }
        public Result PostFxFinanceDATA(int PropertyID, string UserId)
        {
            return FID.PostFxFinanceDATA(PropertyID, UserId);
        }
        //public Result UnPostFxFinanceDATA(int PropertyID)
        //{
        //    return FID.UnPostFxFinanceDATA(PropertyID);
        //}

        //public FinancialIntBAL(string connectionString)
        //{
        //    objDataBase = new SqlDataAccessLayer(connectionString);
        //}

        public Result InsertRecord(long LogId, string MonthDate, string JsonRequest, string ResponseMessage,string UserId, string StatusCode, long PropertyId)
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = FID.GetConnection();
            try
            {

                Params.Add(new SqlParameter("@LogId", LogId));
                Params.Add(new SqlParameter("@MonthDate", MonthDate));
                Params.Add(new SqlParameter("@JsonRequest", JsonRequest));
                Params.Add(new SqlParameter("@CreatedBy", UserId));
                Params.Add(new SqlParameter("@StatusCode", StatusCode));
                Params.Add(new SqlParameter("@PropertyId", PropertyId));
                Params.Add(new SqlParameter("@ResponseMessage", ResponseMessage));
                con.Open();

                Result rst = FID.InsertRecord(Params);
                if ((bool)rst.IsSuccessful)
                {
                    con.Close();
                    return rst;
                }
                else
                {
                    con.Close();
                    return rst;
                }
            }
            catch (Exception ex)
            {
                Result rst = new Result();
                rst.IsSuccessful = false;
                rst.Message = ex.Message;
                con.Close();
                return rst;
            }
            finally
            {
                con.Close();
            }
        }


        #endregion
        #region One Time Supplier

        public Result GetOneTimeSupplierData(int Branchid)
        {
            return FID.GetOneTimeSupplierData(Branchid);
        }


        public Result InsertOneTimeSupplierTableData(int Branch_ID, int supplier_id, string supplier_coa_code, int Prepared_By_ID, bool Is_Active)
        {
            return FID.InsertOneTimeSupplierTableData(Branch_ID, supplier_id, supplier_coa_code, Prepared_By_ID, Is_Active);
            // Warning!!! Optional parameters not supported
        }
        #endregion
    }

}
