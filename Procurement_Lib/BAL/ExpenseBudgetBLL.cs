using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Procurement.ProcurementBOL;
using Modules.Common;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace Procurement_Lib.BLL
{
    public class ExpenseBudgetBLL
    {
        #region Declaration
        ExpenseBudgetDLL EBDO = new ExpenseBudgetDLL(Connections.Procurement);
        private SystemActivityBusinessObject saBO = new SystemActivityBusinessObject();
        private SqlDataAccessLayer objDataBase;
        private long _Expense_Budget_ID;
        private string _Transaction_ID;
        private DateTime _TransactionDate;
        private long? _Department_ID;
        private long? _Branch_ID;
        private string _Project_ID;
        private DateTime _Start_Date;
        private DateTime _End_Date;
        private string _Description;
        private bool _IsActive;
        private string _PreparedBy;
        private DateTime _PreparedDate;
        private string _ModifiedBy;
        private DateTime _ModifiedDate;
        private string _Approved1By;
        private DateTime _Approved1Date;
        private bool _IsApproved1Approved;
        private string _CRC_Code;
        private long _Budget_type_ID;
        private string _Category_ID;
        //private string _Last_Description;
        //private decimal _OLD_Amount;
        //private long _Last_Modified_By_ID;
        //private DateTime _Last_Modified_Date;
        //private long _Last_Approved_By_ID;
        //private DateTime _Last_Approved_By_Date;



        #endregion

        #region Properties
        public long Expense_Budget_ID
        {
            get { return _Expense_Budget_ID; }
            set { _Expense_Budget_ID = value; }
        }
        public string Transaction_ID
        {
            get { return _Transaction_ID; }
            set { _Transaction_ID = value; }
        }
        public string CRCCode
        {
            get { return _CRC_Code; }
            set { _CRC_Code = value; }
        }
        public long BudgettypeID
        {
            get { return _Budget_type_ID; }
            set { _Budget_type_ID = value; }
        }
        public DateTime TransactionDate
        {
            get { return _TransactionDate; }
            set { _TransactionDate = value; }
        }
        public long? Department_ID
        {
            get { return _Department_ID; }
            set { _Department_ID = value; }
        }
        public long? Branch_ID
        {
            get { return _Branch_ID; }
            set { _Branch_ID = value; }
        }
        public string Project_ID
        {
            get { return _Project_ID; }
            set { _Project_ID = value; }
        }
        public DateTime Start_Date
        {
            get { return _Start_Date; }
            set { _Start_Date = value; }
        }
        public DateTime End_Date
        {
            get { return _End_Date; }
            set { _End_Date = value; }
        }
        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }
        public bool IsActive
        {
            get { return _IsActive; }
            set { _IsActive = value; }
        }
        public string PreparedBy
        {
            get { return _PreparedBy; }
            set { _PreparedBy = value; }
        }
        public DateTime PreparedDate
        {
            get { return _PreparedDate; }
            set { _PreparedDate = value; }
        }
        public string ModifiedBy
        {
            get { return _ModifiedBy; }
            set { _ModifiedBy = value; }
        }
        public DateTime ModifiedDate
        {
            get { return _ModifiedDate; }
            set { _ModifiedDate = value; }
        }
        public string Approved1By
        {
            get { return _Approved1By; }
            set { _Approved1By = value; }
        }
        public DateTime Approved1Date
        {
            get { return _Approved1Date; }
            set { _Approved1Date = value; }
        }
        public bool IsApproved1Approved
        {
            get { return _IsApproved1Approved; }
            set { _IsApproved1Approved = value; }
        }

        public string Category_ID
        {
            get { return _Category_ID; }
            set { _Category_ID = value; }
        }
        //public string Last_Description
        //{
        //    get { return _Last_Description; }
        //    set { _Last_Description = value; }
        //}

        //public decimal OLD_Amount
        //{
        //    get { return _OLD_Amount; }
        //    set { _OLD_Amount = value; }
        //}

        //public long Last_Modified_By_ID
        //{
        //    get { return _Last_Modified_By_ID; }
        //    set { _Last_Modified_By_ID = value; }
        //}

        //public DateTime Last_Modified_Date
        //{
        //    get { return _Last_Modified_Date; }
        //    set { _Last_Modified_Date = value; }
        //}

        //public long Last_Approved_By_ID
        //{
        //    get { return _Last_Approved_By_ID; }
        //    set { _Last_Approved_By_ID = value; }
        //}


        //public DateTime Last_Approved_By_Date
        //{
        //    get { return _Last_Approved_By_Date; }
        //    set { _Last_Approved_By_Date = value; }
        //}
        #endregion

        #region Procedure
        public Result GetStartUpData(int CompanyID)
        {
            return EBDO.GetStartUpData(CompanyID);
        }
        private ArrayList GetExpenseBudgetDetailParams(long EBID, DataRow dr)
        {
            ArrayList @params = new ArrayList();
            @params.Add(new SqlParameter("@Expense_Budget_ID", EBID));
            //@params.Add(new SqlParameter("@Expense_Budget_Type_ID", dr["Expense_Budget_Type_ID"]));
            @params.Add(new SqlParameter("@Amount", dr["Amount"]));
            @params.Add(new SqlParameter("@Description", dr["Description"]));
            @params.Add(new SqlParameter("@SL_Code", dr["SL_Code"]));
            @params.Add(new SqlParameter("@Last_Modified_By", dr["Last_Modified_By_ID"]));
            @params.Add(new SqlParameter("@last_Modified_Date", dr["last_Modified_Date"]));
            return @params;
        }

        private ArrayList GetExpenseBudgetHistoryDetailParams(long EBID, DataRow dr)
        {
            ArrayList @params = new ArrayList();
            @params.Add(new SqlParameter("@Expense_Budget_ID", EBID));
            @params.Add(new SqlParameter("@Description", dr["Description"]));
            @params.Add(new SqlParameter("@OLD_Amount", dr["OrignalAmount"]));
            @params.Add(new SqlParameter("@Modified_By_ID", dr["History_Last_Modified_By_ID"]));
            @params.Add(new SqlParameter("@Modified_Date", dr["History_last_Modified_Date"]));
            @params.Add(new SqlParameter("@Last_Approved_By_ID", dr["Last_Approved_By_ID"]));
            @params.Add(new SqlParameter("@Last_Approved_By_Date", dr["Last_Approved_By_Date"]));
            //@params.Add(new SqlParameter("@Expense_Budget_ID", EBID));
            ////@params.Add(new SqlParameter("@Expense_Budget_Type_ID", dr["Expense_Budget_Type_ID"]));
            //@params.Add(new SqlParameter("@Amount", dr["Amount"]));
            //@params.Add(new SqlParameter("@Description", dr["Description"]));
            //@params.Add(new SqlParameter("@SL_Code", dr["SL_Code"]));
            //@params.Add(new SqlParameter("@Last_Modified_By", dr["Last_Modified_By"]));
            //@params.Add(new SqlParameter("@last_Modified_Date", dr["last_Modified_Date"]));
            return @params;
        }

        public Result InsertRecord(DataTable dtExpenseBudgetDetail, string userID, int EmployeeID, int SOFormID, int sentTo, string sentComments)
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = EBDO.GetConnection();
            try
            {
                if (TransactionDate != null)
                {
                    Params.Add(new SqlParameter("@Transaction_Date", TransactionDate));
                }
                Params.Add(new SqlParameter("@Department_ID", Department_ID));
                Params.Add(new SqlParameter("@Branch_ID", Branch_ID));
                Params.Add(new SqlParameter("@Project_ID", Project_ID));

                Params.Add(new SqlParameter("@CRC_Code", CRCCode));


                if (BudgettypeID != null)
                {

                    Params.Add(new SqlParameter("@Budget_Type_ID", BudgettypeID));

                }


                if (Start_Date != null)
                {
                    Params.Add(new SqlParameter("@Start_Date", Start_Date));
                }
                if (End_Date != null)
                {
                    Params.Add(new SqlParameter("@End_Date", End_Date));
                }
                Params.Add(new SqlParameter("@Description", Description));

                if (IsActive != null)
                {
                    Params.Add(new SqlParameter("@Is_Active", IsActive));
                }
                if (EmployeeID != null)
                {
                    Params.Add(new SqlParameter("@Prepared_By_ID", EmployeeID));
                }
                if (PreparedDate != null)
                {
                    Params.Add(new SqlParameter("@Prepared_Date", PreparedDate));
                }
                Params.Add(new SqlParameter("@Category_ID", Category_ID));
                con.Open();
               
                Result rst = EBDO.InsertMasterRecord(Params);
                Result rst2 = default(Result);
                ArrayList detailParams = null;
                if ((bool)rst.IsSuccessful)
                {
                    foreach (DataRow dr in dtExpenseBudgetDetail.Rows)
                    {
                        if (dr[0] != DBNull.Value)
                        {
                            detailParams = GetExpenseBudgetDetailParams(Convert.ToInt64(rst.Identity), dr);
                            rst2 = EBDO.InsertExpenseBudgetDetailRecord(detailParams);
                            if (!(bool)rst2.IsSuccessful)
                            {
                                
                                con.Close();
                                return rst2;
                            }
                        }
                    }
                    Result rst1 = new Result();
                    rst1 = saBO.InsertRecord(userID, rst.Identity.ToString(), SOFormID, 1, sentTo, sentComments,"E");
                    if (!(bool)rst1.IsSuccessful)
                    {
                        
                        con.Close();
                        return rst1;
                    }
                    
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
        public Result GetExpenseBudgetData(string Transaction_ID)
        {
            return EBDO.GetExpenseBudgetData(Transaction_ID);
        }
        public Result GetExpenseBudgetData(long SOID)
        {
            return EBDO.GetExpenseBudgetData(SOID);
        }
        public Result InsertForwardRecord(string userID, string TransID, int FormID, int sentTo, string sentComments)
        {
            return saBO.InsertRecord(userID, TransID, FormID, 17, sentTo, sentComments, "E");
        }
        public Result UpdateRecord(DataTable dtExpenseBudgetDetail, string userID, int SOFormID, int sentTo, string sentComments, string hdnExpenseBudget)
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = EBDO.GetConnection();
            try
            {
                if (Expense_Budget_ID != null)
                {
                    Params.Add(new SqlParameter("@Expense_Budget_ID", Expense_Budget_ID));
                }
                if (TransactionDate != null)
                {
                    Params.Add(new SqlParameter("@Transaction_Date", TransactionDate));
                }
                Params.Add(new SqlParameter("@Department_ID", Department_ID));
                Params.Add(new SqlParameter("@Branch_ID", Branch_ID));
                Params.Add(new SqlParameter("@Project_ID", Project_ID));
                Params.Add(new SqlParameter("@CRC_Code", CRCCode));
                if (BudgettypeID != null)
                {
                    Params.Add(new SqlParameter("@Budget_Type_ID", BudgettypeID));
                }
                if (Start_Date != null)
                {
                    Params.Add(new SqlParameter("@Start_Date", Start_Date));
                }
                if (End_Date != null)
                {
                    Params.Add(new SqlParameter("@End_Date", End_Date));
                }
                Params.Add(new SqlParameter("@Description", Description));

                if (IsActive != null)
                {
                    Params.Add(new SqlParameter("@Is_Active", IsActive));
                }
                if (!(this.ModifiedBy == null) & !string.IsNullOrEmpty(ModifiedBy))
                {
                    Params.Add(new SqlParameter("@Modified_By_ID", ModifiedBy));
                    Params.Add(new SqlParameter("@Modified_Date", DateTime.Now));
                }
                if (IsApproved1Approved)
                {
                    Params.Add(new SqlParameter("@Approved1_By_ID", Approved1By));
                    Params.Add(new SqlParameter("@Approved1_Date", Approved1Date));
                }

                Params.Add(new SqlParameter("@Category_ID", Category_ID));

                con.Open();
                //SqlTransaction trans = con.BeginTransaction();

                Result rst = EBDO.UpdateMasterRecord(Params);

                if ((bool)rst.IsSuccessful)
                {
                    //if (this.IsApproved1Approved == false)
                    //{
                    Result rst2 = default(Result);
                    ArrayList detailParams = null;
                    ArrayList HistoryDetailParams = null;
                    if (hdnExpenseBudget == "1")
                    {
                        rst2 = EBDO.DeleteExpenseBudgetDetail(Expense_Budget_ID);
                        if (!(bool)rst2.IsSuccessful)
                        {                            
                            con.Close();
                            return rst2;
                        }
                        foreach (DataRow dr in dtExpenseBudgetDetail.Rows)
                        {
                            detailParams = this.GetExpenseBudgetDetailParams(Expense_Budget_ID, dr);
                            rst2 = EBDO.InsertExpenseBudgetDetailRecord(detailParams);
                            if (dr["History_Last_Modified_By_ID"].ToString() != string.Empty)
                            {
                                HistoryDetailParams = this.GetExpenseBudgetHistoryDetailParams(Expense_Budget_ID, dr);
                                rst2 = EBDO.InsertExpenseBudgetMappingDetailRecord(HistoryDetailParams);
                            }

                            if (!(bool)rst2.IsSuccessful)
                            {                                
                                con.Close();
                                return rst2;
                            }
                        }
                    }
                    //}
                    rst = ForwardByUserSelection(userID, Expense_Budget_ID, SOFormID, sentTo, sentComments);

                    if (!(bool)rst.IsSuccessful)
                    {                        
                        con.Close();
                        return rst;
                    }
                    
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
        private Result ForwardByUserSelection(string UserID, long SOID, int FormID, int sentTo, string sentComments)
        {
            if (this.IsApproved1Approved & Approved1By == UserID)
            {
                return saBO.InsertRecord(Approved1By, Convert.ToString(SOID), FormID, 2, sentTo, sentComments,"E");
            }
            return saBO.InsertRecord(UserID, Convert.ToString(SOID), FormID, 16, sentTo, sentComments, "E");
        }
        public Result GetListStartUpData()
        {
            return EBDO.GetListStartUpData();
        }
        //public Result GetEBList(int _strRecord, int _maxRecord, string _Status, string _EBTransactionID, string _FromDate, string _ToDate, string _UserID, long _Department_ID, long _Branch_ID, string Sorting, string SortingExpression ,string _ProjectName)
        public Result GetEBList(int _strRecord, int _maxRecord, string _Status, string _EBTransactionID, string _FromDate, string _ToDate, string _UserID, string _CRC_Code, string Sorting, string SortingExpression, string _ProjectName)
        {
            return EBDO.GetEBList(_strRecord, _maxRecord, _Status, _EBTransactionID, _FromDate, _ToDate, _UserID, _CRC_Code, Sorting, SortingExpression, _ProjectName);
        }
        public Result GetEBReport(string _FromDate, string _ToDate, string _CRC_Code, string _Designation)
        {
            return EBDO.GetEBReport(_FromDate, _ToDate, _CRC_Code, _Designation);
        }
        public Result REGIONGET(string RegionCode)
        {
            return EBDO.REGIONGET(RegionCode);
        }

        public Result DEPARTMENTGET(string BusinessUnitCode)
        {
            return EBDO.DEPARTMENTGET(BusinessUnitCode);
        }
        #endregion

    }
}
