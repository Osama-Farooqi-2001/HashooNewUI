using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SecurityCS.DAL;
using Security.SecurityBOL;
using Modules.Common;
using System.Data;
using System.Data.SqlClient;
using System.Collections;

namespace SecurityCS.BAL
{
    public class SetupBudgetUtilityBO
    {
        #region Declaration
        SetupBudgetUtilityDO EBDO = new SetupBudgetUtilityDO(Connections.SECURITY);
        private SystemActivityBusinessObject saBO = new SystemActivityBusinessObject();
        private SqlDataAccessLayer objDataBase;
        private DateTime _TransactionDate;
        private string _Project_ID;
        private DateTime _Start_Date;
        private DateTime _End_Date;
        private bool _IsActive;
        private string _PreparedBy;
        private DateTime _PreparedDate;
        private string _Approved1By;
        private DateTime _Approved1Date;
        private bool _IsApproved1Approved;
        private string _CRC_Code;
        private long _Budget_type_ID;

        const int PROJECT_NAME_COLUMN = 6;
        const int CRC_COLUMN = 12;
        const int START_DATE_COLUMN = 14;
        const int DESCRIPTION_COLUMN = 2;
        const int SL_CODE_COLUMN = 5;
        const int AMOUNT_COLUMN = 13;


        #endregion

        #region Property
        public DateTime TransactionDate
        {
            get { return _TransactionDate; }
            set { _TransactionDate = value; }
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
        public string CRC_Code
        {
            get { return _CRC_Code; }
            set { _CRC_Code = value; }
        }
        public long Budget_type_ID
        {
            get { return _Budget_type_ID; }
            set { _Budget_type_ID = value; }
        }
        #endregion

        #region Procedures
        public Result checkRecord(DataTable dt)
        {
            Result rst = new Result();

            DataSet checkrecord = new DataSet();

            string[] strDistinctColumns = new string[2];
            strDistinctColumns[0] = dt.Columns[CRC_COLUMN].ColumnName;
            strDistinctColumns[1] = dt.Columns[PROJECT_NAME_COLUMN].ColumnName;


            DataView view = new DataView(dt);
            DataTable boundDetailTable = null;
            DataTable distinctValues = view.ToTable(true, strDistinctColumns);
            //DataTable distinctValues = view.ToTable(true, strDistinctColumns[CRC_COLUMN]);
            rst.Message = "";
            foreach (DataRow dr in distinctValues.Rows)
            {
                DataTable dtallsqrecord = new DataTable();
                string CRC = dr[0].ToString();
                string ProjectName = dr[1].ToString();
                if (!string.IsNullOrEmpty(CRC) && !string.IsNullOrEmpty(ProjectName))
                {
                    IEnumerable<DataRow> query = from dt1 in dt.AsEnumerable()
                                                 where dt1.Field<string>(dt.Columns[CRC_COLUMN].ColumnName) == CRC
                                                   && dt1.Field<string>(dt.Columns[PROJECT_NAME_COLUMN].ColumnName) == ProjectName
                                                 select dt1;
                    boundDetailTable = query.CopyToDataTable<DataRow>();
                    CRC_Code = boundDetailTable.Rows[0][CRC_COLUMN].ToString();
                    Project_ID = boundDetailTable.Rows[0][PROJECT_NAME_COLUMN].ToString();

                    //Project_ID = boundDetailTable.Rows[0][PROJECT_NAME_COLUMN].ToString();
                    DateTime startdate, enddate;
                    if (!DateTime.TryParse(boundDetailTable.Rows[0][START_DATE_COLUMN].ToString(), out startdate))
                    {
                        rst.Message = "One of the start date column entry is empty or incorrect format";
                        break;
                    }
                    //Below is written by ahmer. Because if user insert buget in same month twice against same
                    //CRC then how we can evaluate and validate us

                    Start_Date = startdate;
                    string year = Start_Date.ToString().Split('/')[2];
                    End_Date = Convert.ToDateTime(String.Format("12/31/{0}", year));
                    //Start_Date = Convert.ToDateTime(boundDetailTable.Rows[0][START_DATE_COLUMN].ToString());
                    checkrecord = EBDO.getalldata(CRC_Code, Start_Date, End_Date, Project_ID);
                    if (checkrecord != null && checkrecord.Tables[0].Rows.Count > 0)
                    {
                        //Result return1 = new Result();
                        rst.Message = "Records already exist in Database!";
                        break;
                    }
                }
                else
                {
                    rst.Message = "One of the CRC or Project Name column entry is empty";
                    break;
                }
            }
            return rst;

        }
        public Result InsertRecord(DataTable dt, string userID, int EmployeeID, int SOFormID, int sentTo, string sentComments)
        {
            Result rst;
            SqlConnection con;
            SqlTransaction trans;

            con = EBDO.GetConnection();
            con.Open();
            trans = con.BeginTransaction();

            try
            {
                string[] strDistinctColumns = new string[2];
                strDistinctColumns[0] = dt.Columns[CRC_COLUMN].ColumnName;
                strDistinctColumns[1] = dt.Columns[PROJECT_NAME_COLUMN].ColumnName;

                DataView view = new DataView(dt);
                DataTable boundDetailTable = null;
                DataTable distinctValues = view.ToTable(true, strDistinctColumns);
                foreach (DataRow dr in distinctValues.Rows)
                {

                    if (dr[0].ToString() != string.Empty)
                    {
                        DataTable dtallsqrecord = new DataTable();
                        string CRC = dr[0].ToString();
                        string ProjectName = dr[1].ToString();

                        if (!string.IsNullOrEmpty(CRC) && !string.IsNullOrEmpty(ProjectName))
                        {
                            IEnumerable<DataRow> query = from dt1 in dt.AsEnumerable()
                                                         where dt1.Field<string>(dt.Columns[CRC_COLUMN].ColumnName) == CRC
                                                               && dt1.Field<string>(dt.Columns[PROJECT_NAME_COLUMN].ColumnName) == ProjectName
                                                         select dt1;
                            boundDetailTable = query.CopyToDataTable<DataRow>();

                            CRC_Code = boundDetailTable.Rows[0][CRC_COLUMN].ToString();
                            Project_ID = boundDetailTable.Rows[0][PROJECT_NAME_COLUMN].ToString();
                            DateTime startdate;
                            if (!DateTime.TryParse(boundDetailTable.Rows[0][START_DATE_COLUMN].ToString(), out startdate))
                            {
                                rst = new Result();
                                rst.IsSuccessful = false;
                                rst.Message = "One of the start date column entry is empty or incorrect format";
                                trans.Rollback();
                                con.Close();
                                break;
                                //return rst;

                            }

                            Start_Date = startdate;

                            //string[] year = new string[3];
                            string year = Start_Date.ToString().Split('/')[2];

                            End_Date = Convert.ToDateTime(String.Format("12/31/{0}", year));
                            IsActive = true;
                            PreparedBy = EmployeeID.ToString();
                            PreparedDate = DateTime.Now;
                            Approved1By = EmployeeID.ToString();
                            Approved1Date = DateTime.Now;
                            IsApproved1Approved = true;
                            TransactionDate = DateTime.Now;
                            Budget_type_ID = 1;
                        }
                        else
                        {
                            rst = new Result();
                            rst.IsSuccessful = false;
                            rst.Message = "One of the row in Excel file is empty, please correct the data and try again!";
                            //rst.Message = "One of the CRC or Project Name column entry is empty";
                            trans.Rollback();
                            con.Close();
                            break;
                            //return rst;
                        }


                        // Result rst = EBDO.InsertMasterRecord(Params, trans);
                        // Result rst2 = default(Result);
                        //  ArrayList detailParams = null;


                        ///////////////////////////////////////////////////
                        //DataSet checkrecord = new DataSet();

                        //checkrecord = EBDO.getalldata(CRC_Code, Start_Date);
                        //if ( checkrecord != null && checkrecord.Tables[0].Rows.Count > 0)
                        //{
                        //    trans.Rollback();
                        //   // rst.IsSuccessful = false;

                        //    //rst.Message = "dta aslkhdfaskdgf";
                        //    con.Close();
                        //    Result return1 = new Result();
                        //    return1.Message = "not successfull!";
                        //    return return1;

                        //}

                        /////////////////////////////////////////////////////////

                        ArrayList Params = new ArrayList();

                        if (TransactionDate != null)
                        {
                            Params.Add(new SqlParameter("@Transaction_Date", TransactionDate));
                        }
                        Params.Add(new SqlParameter("@Project_ID", Project_ID));

                        Params.Add(new SqlParameter("@CRC_Code", CRC_Code));

                        if (Start_Date != null)
                        {
                            Params.Add(new SqlParameter("@Start_Date", Start_Date));
                        }
                        if (End_Date != null)
                        {
                            Params.Add(new SqlParameter("@End_Date", End_Date));
                        }
                        if (Budget_type_ID != null)
                        {
                            Params.Add(new SqlParameter("@Budget_Type_ID", Budget_type_ID));
                        }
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

                        if (IsApproved1Approved)
                        {
                            Params.Add(new SqlParameter("@Approved1_By_ID", Approved1By));
                            Params.Add(new SqlParameter("@Approved1_Date", Approved1Date));
                        }

                        //con.Open();
                        //SqlTransaction trans = con.BeginTransaction();

                        rst = EBDO.InsertMasterRecord(Params, trans);
                        // Params = null;
                        Result rst2 = default(Result);
                        ArrayList detailParams = null;
                        if ((bool)rst.IsSuccessful)
                        {
                            foreach (DataRow dr1 in boundDetailTable.Rows)
                            {
                                if (dr1[0] != DBNull.Value)
                                {
                                    detailParams = GetExpenseBudgetDetailParams(Convert.ToInt64(rst.Identity), dr1);
                                    rst2 = EBDO.InsertExpenseBudgetDetailRecord(detailParams, trans);

                                    if (!(bool)rst2.IsSuccessful)
                                    {
                                        trans.Rollback();
                                        con.Close();
                                        return rst2;
                                    }
                                }
                            }
                            Result rst1 = new Result();
                            rst1 = saBO.InsertRecord(userID, rst.Identity.ToString(), SOFormID, 1, sentTo, sentComments);
                            if (!(bool)rst1.IsSuccessful)
                            {
                                trans.Rollback();
                                con.Close();
                                return rst1;
                            }
                            /////   trans.Commit();

                            //Zubaid
                            //con.Close();
                            //return rst;
                        }
                        else
                        {
                            trans.Rollback();
                            con.Close();
                            return rst;
                        }
                    }
                } //// master loop end
                trans.Commit();
                con.Close();


                Result return2 = new Result();
                return2.Message = "Budget data imported successfully!";
                return return2;
                //////////////////////////////
            }
            catch (Exception ex)
            {
                rst = new Result();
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
        private ArrayList GetExpenseBudgetDetailParams(long EBID, DataRow dr)
        {
            ArrayList @params = new ArrayList();
            @params.Add(new SqlParameter("@Expense_Budget_ID", EBID));
            @params.Add(new SqlParameter("@Amount", dr[AMOUNT_COLUMN]));
            @params.Add(new SqlParameter("@Description", dr[DESCRIPTION_COLUMN]));
            @params.Add(new SqlParameter("@SL_Code", dr[SL_CODE_COLUMN]));
            @params.Add(new SqlParameter("@Last_Modified_By", null));
            @params.Add(new SqlParameter("@last_Modified_Date", null));
            return @params;
        }
        #endregion
    }
}   
