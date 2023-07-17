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
    public class SetupGPOtherDetailBO
    {
        SetupGPOtherDetailDO STDO = new SetupGPOtherDetailDO(Connections.INVENTORY);
        private SqlDataAccessLayer objDataBase;

        private long _Gatepass_Other_Detail_ID;
        public long Gatepass_Other_Detail_ID
        {
            get { return _Gatepass_Other_Detail_ID; }
            set { _Gatepass_Other_Detail_ID = value; }
        }

        public string _Gatepass_Other_Detail;
        public string Gatepass_Other_Detail
        {
            get { return _Gatepass_Other_Detail; }
            set { _Gatepass_Other_Detail = value; }
        }

        private int _Property_ID;
        public int Property_ID
        {
            get { return _Property_ID; }
            set { _Property_ID = value; }
        }

        private string _Created_By_ID;
        public string Created_By_ID
        {
            get { return _Created_By_ID; }
            set { _Created_By_ID = value; }
        }

        private DateTime _Created_Date;
        public DateTime Created_Date
        {
            get { return _Created_Date; }
            set { _Created_Date = value; }
        }

        private string _Modified_By_ID;
        public string Modified_By_ID
        {
            get { return _Modified_By_ID; }
            set { _Modified_By_ID = value; }
        }

        private DateTime _Modified_Date;
        public DateTime Modified_Date
        {
            get { return _Modified_Date; }
            set { _Modified_Date = value; }
        }
        private bool _Is_Active;
        public bool Is_Active
        {
            get { return _Is_Active; }
            set { _Is_Active = value; }
        }

        public Result GetGPOtherDetailData(int Property_ID, string Gatepass_Other_Detail)
        {
            return STDO.GetGPOtherDetailData(Property_ID,Gatepass_Other_Detail);
        }
        public Result GetPropertyData(string UserId)
        {
            return STDO.GetPropertyData(UserId);
        }
        public Result InsertRecord()
        {
            ArrayList Array = new ArrayList();
            SqlConnection con = STDO.GetConnection();
            try
            {
                con.Open();
                Array.Add(new SqlParameter("@Gatepass_Other_Detail", Gatepass_Other_Detail));
                Array.Add(new SqlParameter("@Property_ID", Property_ID));
                Array.Add(new SqlParameter("@Created_By_ID", Created_By_ID));
                Array.Add(new SqlParameter("@Created_Date", Created_Date));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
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
                Array.Add(new SqlParameter("@Gatepass_Other_Detail_ID", Gatepass_Other_Detail_ID));
                Array.Add(new SqlParameter("@Gatepass_Other_Detail", Gatepass_Other_Detail));
                Array.Add(new SqlParameter("@Property_ID", Property_ID));
                Array.Add(new SqlParameter("@Modified_By_ID", Modified_By_ID));
                Array.Add(new SqlParameter("@Modified_Date", Modified_Date));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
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
