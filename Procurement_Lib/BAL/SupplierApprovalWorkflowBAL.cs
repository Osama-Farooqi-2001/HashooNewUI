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
    public class SupplierApprovalWorkflowBAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        SupplierApprovalWorkflowDAL PRDAL = new SupplierApprovalWorkflowDAL(Connections.Procurement);
        #endregion

        #region Properties

        private long _SupplierApproval_Id;
        public long SupplierApproval_Id
        {
            get { return _SupplierApproval_Id; }
            set { _SupplierApproval_Id = value; }
        }

        private int _User_Level;
        public int User_Level
        {
            get { return _User_Level; }
            set { _User_Level = value; }
        }

        private string _Approval_Sequence;
        public string Approval_Sequence
        {
            get { return _Approval_Sequence; }
            set { _Approval_Sequence = value; }
        }

        private long _Functional_Code;
        public long Functional_Code
        {
            get { return _Functional_Code; }
            set { _Functional_Code = value; }
        }

        private long _Branch_Id;
        public long Branch_Id
        {
            get { return _Branch_Id; }
            set { _Branch_Id = value; }
        }

        private bool _IsLastApproved;
        public bool IsLastApproved
        {
            get { return _IsLastApproved; }
            set { _IsLastApproved = value; }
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

        private bool _Is_Active;
        public bool Is_Active
        {
            get { return _Is_Active; }
            set { _Is_Active = value; }
        }

        private bool _Is_Ho_Athority;
        public bool Is_HO_Authority
        {
            get { return _Is_Ho_Athority; }
            set { _Is_Ho_Athority = value; }
        }


        private int _Company_ID;
        public int Company_ID
        {
            get { return _Company_ID; }
            set { _Company_ID = value; }
        }
        #endregion

        #region Methods


        public Result fillddlFunctionalCode(int Branch_Id, bool IsHOAuthority)
        {
            return PRDAL.fillddlFunctionalCode(Branch_Id, IsHOAuthority);
        }

        public Result GetPropertyData(int CompanyId)
        {
            return PRDAL.GetPropertyData(CompanyId);
        }

        public Result GetData(string SearchProperty, int SearchCompany,bool Active)
        {
            return PRDAL.GetData(SearchProperty, SearchCompany,Active);
        }

        public Result InsertRecord()
        {
            ArrayList Array = new ArrayList();
            SqlConnection con = PRDAL.GetConnection();
            try
            {
                con.Open();
                Array.Add(new SqlParameter("@User_Level", User_Level));
                Array.Add(new SqlParameter("@Approval_Sequence", Approval_Sequence));
                Array.Add(new SqlParameter("@Functional_Code", Functional_Code));
                Array.Add(new SqlParameter("@Property_Id", Branch_Id));
                Array.Add(new SqlParameter("@Created_By", Created_By));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
                Array.Add(new SqlParameter("@IsHoAuthority", Is_HO_Authority));
                Array.Add(new SqlParameter("@IsLastApproved", IsLastApproved));
                Array.Add(new SqlParameter("@Company_ID", Company_ID));
                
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
                Array.Add(new SqlParameter("@SupplierWorkflowApproval_Id", SupplierApproval_Id));
                Array.Add(new SqlParameter("@User_Level", User_Level));
                Array.Add(new SqlParameter("@Approval_Sequence", Approval_Sequence));
                Array.Add(new SqlParameter("@Functional_Code", Functional_Code));
                Array.Add(new SqlParameter("@Property_Id", Branch_Id));
                Array.Add(new SqlParameter("@IsLastApproved", IsLastApproved));
                Array.Add(new SqlParameter("@Modified_By", Modified_By));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
                Array.Add(new SqlParameter("@IsHoAuthority", Is_HO_Authority));
                Array.Add(new SqlParameter("@Company_ID", Company_ID));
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
