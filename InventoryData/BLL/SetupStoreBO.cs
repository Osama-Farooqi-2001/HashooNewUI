using InventoryData.DAL;
using Modules.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace InventoryData.BLL
{
    public class SetupStoreBO
    {
        SetupStoreDO STDO = new SetupStoreDO(Connections.INVENTORY);
        private SqlDataAccessLayer objDataBase;

        private long _Warehouse_ID;
        public long Warehouse_ID
        {
            get { return _Warehouse_ID; }
            set { _Warehouse_ID = value; }
        }

        public string _Warehouse_Name;
        public string Warehouse_Name
        {
            get { return _Warehouse_Name; }
            set { _Warehouse_Name = value; }
        }

        private long _Make_Id;
        public long Make_Id
        {
            get { return _Make_Id; }
            set { _Make_Id = value; }
        }

        private DateTime _Make_Date;
        public DateTime Make_Date
        {
            get { return _Make_Date; }
            set { _Make_Date = value; }
        }

        private string _Edit_By;
        public string Edit_By
        {
            get { return _Edit_By; }
            set { _Edit_By = value; }
        }

        private DateTime _Edit_Date;
        public DateTime Edit_Date
        {
            get { return _Edit_Date; }
            set { _Edit_Date = value; }
        }

        private string _Address1;
        public string Address1
        {
            get { return _Address1; }
            set { _Address1 = value; }
        }

        private string _Address2;
        public string Address2
        {
            get { return _Address2; }
            set { _Address2 = value; }
        }

        private string _Address3;
        public string Address3
        {
            get { return _Address3; }
            set { _Address3 = value; }
        }

        private string _Phone_No;
        public string Phone_No
        {
            get { return _Phone_No; }
            set { _Phone_No = value; }
        }

        private string _Fax_no;
        public string Fax_no
        {
            get { return _Fax_no; }
            set { _Fax_no = value; }
        }

        private string _Category_ID;
        public string Category_ID
        {
            get { return _Category_ID; }
            set { _Category_ID = value; }
        }

        private bool _IsActive;
        public bool IsActive
        {
            get { return _IsActive; }
            set { _IsActive = value; }
        }

        private string _UserName;
        public string User_Name
        {
            get { return _UserName; }
            set { _UserName = value; }
        }

        private long _BranchId;
        public long BranchId
        {
            get { return _BranchId; }
            set { _BranchId = value; }
        }

        public Result GetALLListData(string Approving_Authorities)
        {
            return STDO.GetALLListData(Approving_Authorities);
        }

        public Result GetCategory1Data(int Mode, int Warehouse_Id)
        {
            return STDO.GetCategory1Data(Mode, Warehouse_Id);
        }

        public Result GetPropertyData(int CompanyId)
        {
            return STDO.GetPropertyData(CompanyId);
        }

        public Result InsertRecord()
        {
            ArrayList Array = new ArrayList();
            SqlConnection con = STDO.GetConnection();
            try
            {
                con.Open();
                Array.Add(new SqlParameter("@Warehouse_Name", Warehouse_Name));
                Array.Add(new SqlParameter("@Address1", Address1));
                Array.Add(new SqlParameter("@Address2", Address2));
                Array.Add(new SqlParameter("@Address3", Address3));
                Array.Add(new SqlParameter("@Phone_No", Phone_No));
                Array.Add(new SqlParameter("@Fax_no", Fax_no));
                Array.Add(new SqlParameter("@Category_ID", Category_ID));
                Array.Add(new SqlParameter("@User", User_Name));
                Array.Add(new SqlParameter("@BranchId", BranchId));
                Array.Add(new SqlParameter("@IsActive", IsActive));
                Result rst = STDO.InsertRecord(Array);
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
            SqlConnection con = STDO.GetConnection();
            try
            {
                con.Open();
                Array.Add(new SqlParameter("@Warehouse_Id", Warehouse_ID));
                Array.Add(new SqlParameter("@Warehouse_Name", Warehouse_Name));
                Array.Add(new SqlParameter("@Address1", Address1));
                Array.Add(new SqlParameter("@Address2", Address2));
                Array.Add(new SqlParameter("@Address3", Address3));
                Array.Add(new SqlParameter("@Phone_No", Phone_No));
                Array.Add(new SqlParameter("@Fax_no", Fax_no));
                Array.Add(new SqlParameter("@Category_ID", Category_ID));
                Array.Add(new SqlParameter("@User", User_Name));
                Array.Add(new SqlParameter("@BranchId", BranchId));
                Array.Add(new SqlParameter("@IsActive", IsActive));
                Result rst = STDO.UpdateRecord(Array);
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
    }
}
