using Modules.Common;
using Procurement_Lib.DAL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Procurement_Lib.BAL
{
    public class ApproverSubstitutionBAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        ApproverSubstitutionDAL PRDAL = new ApproverSubstitutionDAL(Connections.Procurement);
        #endregion

        #region Properties

        private long _Setup_Approver_Substitution_Id;
        public long Setup_Approver_Substitution_Id
        {
            get { return _Setup_Approver_Substitution_Id; }
            set { _Setup_Approver_Substitution_Id = value; }
        }

        private long _Branch_Id;
        public long Branch_Id
        {
            get { return _Branch_Id; }
            set { _Branch_Id = value; }
        }

        private DateTime? _Start_Date;
        public DateTime? Start_Date
        {
            get { return _Start_Date; }
            set { _Start_Date = value; }
        }

        private DateTime? _End_Date;
        public DateTime? End_Date
        {
            get { return _End_Date; }
            set { _End_Date = value; }
        }

        private bool _Is_Immediate;
        public bool Is_Immediate
        {
            get { return _Is_Immediate; }
            set { _Is_Immediate = value; }
        }


        private bool _Is_Resigned;
        public bool Is_Resigned
        {
            get { return _Is_Resigned; }
            set { _Is_Resigned = value; }
        }

        private long _User_Id_From;
        public long User_Id_From
        {
            get { return _User_Id_From; }
            set { _User_Id_From = value; }
        }


        private long _User_Id_To;
        public long User_Id_To
        {
            get { return _User_Id_To; }
            set { _User_Id_To = value; }
        }

        private bool _Is_Active;
        public bool Is_Active
        {
            get { return _Is_Active; }
            set { _Is_Active = value; }
        }

        private bool _Is_Closed;
        public bool Is_Closed
        {
            get { return _Is_Closed; }
            set { _Is_Closed = value; }
        }

        private bool _Is_Job_Run;
        public bool Is_Job_Run
        {
            get { return _Is_Job_Run; }
            set { _Is_Job_Run = value; }
        }

        private DateTime _Created_Date;
        public DateTime Created_Date
        {
            get { return _Created_Date; }
            set { _Created_Date = value; }
        }

        private string _Created_By;
        public string Created_By
        {
            get { return _Created_By; }
            set { _Created_By = value; }
        }

        private DateTime _Modified_Date;
        public DateTime Modified_Date
        {
            get { return _Modified_Date; }
            set { _Modified_Date = value; }
        }

        private string _Modified_By;
        public string Modified_By
        {
            get { return _Modified_By; }
            set { _Modified_By = value; }
        }


        #endregion

        #region Methods


        public Result GetStartUpData(string UserId)
        {
            return PRDAL.GetStartUpData(UserId);
        }

        public Result GetData(int BranchId = -1, string date = "", int userId = -1)
        {
            return PRDAL.GetData(BranchId,date,userId);
        }

        public Result InsertRecord()
        {
            ArrayList Array = new ArrayList();
            SqlConnection con = PRDAL.GetConnection();
            try
            {
                con.Open();
                Array.Add(new SqlParameter("@Branch_Id", Branch_Id));
                Array.Add(new SqlParameter("@Start_Date", Start_Date));
                Array.Add(new SqlParameter("@End_Date", End_Date));
                Array.Add(new SqlParameter("@Is_Immediate", Is_Immediate));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
                Array.Add(new SqlParameter("@Is_Closed", Is_Closed));
                Array.Add(new SqlParameter("@Is_Job_Run", Is_Job_Run));
                Array.Add(new SqlParameter("@User_Id_From", User_Id_From));
                Array.Add(new SqlParameter("@User_Id_To", User_Id_To));
                Array.Add(new SqlParameter("@Is_Resigned", Is_Resigned));
                Array.Add(new SqlParameter("@Created_By", Created_By));
                Array.Add(new SqlParameter("@Created_Date", Created_Date));
                
                Result rst = PRDAL.InsertRecord(Array);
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

        public Result UpdateRecord()
        {
            ArrayList Array = new ArrayList();
            SqlConnection con = PRDAL.GetConnection();
            try
            {
                con.Open();
                Array.Add(new SqlParameter("@Setup_Approver_Substitution_Id", Setup_Approver_Substitution_Id));
                Array.Add(new SqlParameter("@Start_Date", Start_Date));
                Array.Add(new SqlParameter("@End_Date", End_Date));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
                Array.Add(new SqlParameter("@Modified_By", Modified_By));
                Array.Add(new SqlParameter("@Modified_Date", Modified_Date));
                Result rst = PRDAL.UpdateRecord(Array);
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
    }
}
