using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using InventoryData.DAL;
using Modules.Common;
using System.Collections;
using System.Data.SqlClient;

namespace InventoryData.BLL
{
    public class SetupFinacialMatrixBO
    {
        SetupFinacialMatrixDO ACDO = new SetupFinacialMatrixDO(Connections.INVENTORY);

        #region Declaration
            //Declare Private variable's
            private long _Financial_Matrix_ID;
            private long _Financial_Head_ID;
            private String _F_Level;
            private decimal _Limit_Amount;
            private long _PreparedBy;
            private DateTime _PreparedDate;
            private long _ModifyBy;
            private DateTime _ModifyDate;

           
        #endregion

        #region Properties
            //Make property to set/get the value in Private variable's
            public long Financial_Matrix_ID
            {
            get { return _Financial_Matrix_ID; }
            set { _Financial_Matrix_ID = value; }
            }
            public long Financial_Head_ID
            {
            get { return _Financial_Head_ID; }
            set { _Financial_Head_ID = value; }
            }
            public String F_Level
            {
            get { return _F_Level; }
            set { _F_Level = value; }
            }
            public decimal Limit_Amount
            {
            get { return _Limit_Amount; }
            set { _Limit_Amount = value; }
            }
            public long PreparedBy
            {
                get { return _PreparedBy; }
                set { _PreparedBy = value; }
            }
            public DateTime PreparedDate
            {
                get { return _PreparedDate; }
                set { _PreparedDate = value; }
            }
            public long ModifyBy
            {
                get { return _ModifyBy; }
                set { _ModifyBy = value; }
            }


            public DateTime ModifyDate
            {
                get { return _ModifyDate; }
                set { _ModifyDate = value; }
            }
        #endregion

        #region Methods
            //this function get all page start up data  like fill drops and etc
            public Result GetStartUpData()
            {
                return ACDO.GetStartUpData();
            }
            //this function insert the values in database
            public Result InsertRecord()
            {
                ArrayList Params = new ArrayList();
                SqlConnection con = ACDO.GetConnection();
                try
                {
                    Params.Add(new SqlParameter("@Financial_Head_ID", Financial_Head_ID));
                    Params.Add(new SqlParameter("@F_Level", F_Level));
                    Params.Add(new SqlParameter("@Limit_Amount", Limit_Amount));
                    Params.Add(new SqlParameter("@PreparedBy", PreparedBy));
                    Params.Add(new SqlParameter("@PreparedDate", PreparedDate));
                    con.Open();
                    SqlTransaction trans = con.BeginTransaction();
                    Result rst = ACDO.InsertRecord(Params, trans);
                    if ((bool)rst.IsSuccessful)
                    {

                        trans.Commit();
                        con.Close();
                        return rst;
                    }
                    else
                    {
                        trans.Rollback();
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
            //this function Update the values in database
            public Result UpdateRecord()
            {
                ArrayList Params = new ArrayList();
                SqlConnection con = ACDO.GetConnection();

                try
                {
                    Params.Add(new SqlParameter("@Financial_Matrix_ID", Financial_Matrix_ID));
                    Params.Add(new SqlParameter("@Financial_Head_ID", Financial_Head_ID));
                    Params.Add(new SqlParameter("@F_Level", F_Level));
                    Params.Add(new SqlParameter("@Limit_Amount", Limit_Amount));
                    Params.Add(new SqlParameter("@ModifyBy", ModifyBy));
                    Params.Add(new SqlParameter("@ModifyDate", ModifyDate));

                    con.Open();
                    SqlTransaction trans = con.BeginTransaction();
                    Result rst = ACDO.Update(Params, trans);
                    if ((bool)rst.IsSuccessful)
                    {

                        trans.Commit();
                        con.Close();
                        return rst;
                    }
                    else
                    {
                        trans.Rollback();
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

            public Result GetMasterData() {
                return ACDO.GetMasterData();
            }
        #endregion

            
        

    }
}
