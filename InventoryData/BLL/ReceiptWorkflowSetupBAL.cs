using Modules.Common;
using InventoryData.DAL;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace InventoryData.BAL
{
    public class ReceiptWorkflowSetupBAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        ReceiptWorkflowSetupDAL PRDAL = new ReceiptWorkflowSetupDAL(Connections.INVENTORY);
        #endregion

        #region Properties

        private long _ReceiptWorkflow_Id;
        public long ReceiptWorkflow_Id
        {
            get { return _ReceiptWorkflow_Id; }
            set { _ReceiptWorkflow_Id = value; }
        }

        private long _Form_ID;
        public long Form_ID
        {
            get { return _Form_ID; }
            set { _Form_ID = value; }
        }

        private string _Approval_Sequence;
        public string Approval_Sequence
        {
            get { return _Approval_Sequence; }
            set { _Approval_Sequence = value; }
        }

        private string _Functional_Code;
        public string Functional_Code
        {
            get { return _Functional_Code; }
            set { _Functional_Code = value; }
        }

        private bool _IsHod;
        public bool IsHod
        {
            get { return _IsHod; }
            set { _IsHod = value; }
        }

        private long _Branch_Id;
        public long Branch_Id
        {
            get { return _Branch_Id; }
            set { _Branch_Id = value; }
        }

        private string _Branch_Type;
        public string Branch_Type
        {
            get { return _Branch_Type; }
            set { _Branch_Type = value; }
        }

        private long _Store_Id;
        public long Store_Id
        {
            get { return _Store_Id; }
            set { _Store_Id = value; }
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

        #endregion

        #region Methods

        public Result fillddlEmployeeId(int Branch_Id, bool IsHOD)
        {
            return PRDAL.fillddlEmployeeId(Branch_Id, IsHOD);
        }
        public Result fillddlStore(int Branch_Id)
        {
            return PRDAL.fillddlStore(Branch_Id);
        }

        public Result GetPropertyData(int CompanyId)
        {
            return PRDAL.GetPropertyData(CompanyId);
        }

        public Result GetData(string FormID, string StoreID, string PropertyID,bool Active)
        {
            return PRDAL.GetData(FormID, StoreID, PropertyID,Active);
        }

        public Result InsertRecord()
        {
            ArrayList Array = new ArrayList();
            SqlConnection con = PRDAL.GetConnection();
            try
            {
                con.Open();
                Array.Add(new SqlParameter("@Form_Id", Form_ID));
                Array.Add(new SqlParameter("@Approval_Sequence", Approval_Sequence));
                Array.Add(new SqlParameter("@Functional_Code", Functional_Code));
                Array.Add(new SqlParameter("@IsHod", IsHod));
                Array.Add(new SqlParameter("@Branch_Id", Branch_Id));
                Array.Add(new SqlParameter("@IsLastApproved", IsLastApproved));
                Array.Add(new SqlParameter("@Store_Id", Store_Id));
                Array.Add(new SqlParameter("@Created_By", Created_By));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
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
                Array.Add(new SqlParameter("@Receipt_Workflow_Id", ReceiptWorkflow_Id));
                Array.Add(new SqlParameter("@Form_Id", Form_ID));
                Array.Add(new SqlParameter("@Approval_Sequence", Approval_Sequence));
                Array.Add(new SqlParameter("@Functional_Code", Functional_Code));
                Array.Add(new SqlParameter("@IsHod", IsHod));
                Array.Add(new SqlParameter("@Branch_Id", Branch_Id));
                Array.Add(new SqlParameter("@IsLastApproved", IsLastApproved));
                Array.Add(new SqlParameter("@Store_Id", Store_Id));
                Array.Add(new SqlParameter("@Modified_By", Modified_By));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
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
