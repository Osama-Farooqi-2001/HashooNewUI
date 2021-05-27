using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using InventoryData.DAL;
using Modules.Common;
using System.Collections;
using System.Data.SqlClient;
using System.Data;

namespace InventoryData.BLL
{
    public class SetupTechnicalAssessmentRequiredBO
    {
        SetupTechnicalAssessmentRequiredDO ACDO = new SetupTechnicalAssessmentRequiredDO(Connections.INVENTORY);

        #region Declaration
        //Declare Private variable's
        private long _Technical_Assessment_Parameter_ID;
        private string _Item_ID;
        private bool _Is_Active;
        private long _Prepared_By_ID;
        private DateTime _Prepared_Date;
        private long _Modified_By_ID;
        private DateTime _Modified_Date;
        
        
        #endregion

        #region Properties
        //Make property to set/get the value in Private variable's
        public long Technical_Assessment_Parameter_ID
        {
            get { return _Technical_Assessment_Parameter_ID; }
            set { _Technical_Assessment_Parameter_ID = value; }
        }
        public string Item_ID
        {
            get { return _Item_ID; }
            set { _Item_ID = value; }
        }
       
       
        public bool Is_Active
        {
            get { return _Is_Active; }
            set { _Is_Active = value; }
        }
        public long Prepared_By_ID
        {
            get { return _Prepared_By_ID; }
            set { _Prepared_By_ID = value; }
        }
        public DateTime Prepared_Date
        {
            get { return _Prepared_Date; }
            set { _Prepared_Date = value; }
        }
        public long Modified_By_ID
        {
            get { return _Modified_By_ID; }
            set { _Modified_By_ID = value; }
        }
        public DateTime Modified_Date
        {
            get { return _Modified_Date; }
            set { _Modified_Date = value; }
        }


        #endregion

        #region Methods
        public Result GetStartUpData()
        {
            return ACDO.GetStartUpData();
        }
        public Result GetALLData(string Item_ID)
        {
            return ACDO.GetALLData(Item_ID);
        }
        public Result GetALLDataByItemID(string Item_ID)
        {
            return ACDO.GetALLDataByItemID(Item_ID);
        }
        private ArrayList GetDetailParams(DataRow dr)
        {
            ArrayList @params = new ArrayList();
            @params.Add(new SqlParameter("@Item_ID", Item_ID));
            @params.Add(new SqlParameter("@Parameter", dr["Parameter"]));
            @params.Add(new SqlParameter("@Power_Load", dr["Power_Load"]));
            @params.Add(new SqlParameter("@Is_Active", Is_Active));
            @params.Add(new SqlParameter("@Prepared_By_ID", Prepared_By_ID));
            @params.Add(new SqlParameter("@Prepared_Date", Prepared_Date));
            return @params;
        }
        public Result InsertRecord(DataTable dtDetail )
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = ACDO.GetConnection();
            try
            {

                Result rst2 = default(Result);
                SqlTransaction trans;
                ArrayList detailParams = null;
                con.Open();
                trans= con.BeginTransaction();
                foreach (DataRow dr1 in dtDetail.Rows)
                {
                    if (dr1[0] != DBNull.Value)
                    {
                        detailParams = GetDetailParams(dr1);
                        rst2 = ACDO.InsertRecord(detailParams, trans);

                        if (!(bool)rst2.IsSuccessful)
                        {
                            trans.Rollback();
                            con.Close();
                            return rst2;
                        }
                        
                    }
                }
                trans.Commit();
                    con.Close();
                    return rst2;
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
         public Result updateRecord(DataTable dtDetail )
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = ACDO.GetConnection();
            try
            {

                Result rst2 = default(Result);
                SqlTransaction trans;
                ArrayList detailParams = null;
                con.Open();
                trans= con.BeginTransaction();
                rst2 = ACDO.DeleteRecord(Item_ID, trans);
                if (!(bool)rst2.IsSuccessful)
                {
                    trans.Rollback();
                    con.Close();
                    return rst2;
                }
                foreach (DataRow dr1 in dtDetail.Rows)
                {
                    if (dr1[0] != DBNull.Value)
                    {
                        detailParams = GetDetailParams(dr1);
                        rst2 = ACDO.InsertRecord(detailParams, trans);
                        if (!(bool)rst2.IsSuccessful)
                        {
                            trans.Rollback();
                            con.Close();
                            return rst2;
                        }
                    }
                }
                trans.Commit();
                    con.Close();
                    return rst2;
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
