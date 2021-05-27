using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Procurement_Lib.DAL;
using Modules.Common;
using System.Collections;
using System.Data;
using System.Data.SqlClient;

namespace Procurement_Lib.BAL
{
    public class ContractBAL
    {
        #region Declartion
        ContractDAL CMD = new ContractDAL(Connections.PMS);
        //private SystemActivityBusinessObject saBO = new SystemActivityBusinessObject();
        private SqlDataAccessLayer objDataBase;


        private string _Transaction_ID;

        public string Transaction_ID
        {
            get { return _Transaction_ID; }
            set { _Transaction_ID = value; }
        }
        private DateTime _Transaction_Date;

        public DateTime Transaction_Date
        {
            get { return _Transaction_Date; }
            set { _Transaction_Date = value; }
        }
        private string _Source_Ref_No;

        public string Source_Ref_No
        {
            get { return _Source_Ref_No; }
            set { _Source_Ref_No = value; }
        }

        private string _Previous_Contract_ID;

        public string Previous_Contract_ID
        {
            get { return _Previous_Contract_ID; }
            set { _Previous_Contract_ID = value; }
        }
        private Int64 _Supplier_Name;

        public Int64 Supplier_Name
        {
            get { return _Supplier_Name; }
            set { _Supplier_Name = value; }
        }
        private string _Contact_Person;

        public string Contact_Person
        {
            get { return _Contact_Person; }
            set { _Contact_Person = value; }
        }
        private string _Contact_No;

        public string Contact_No
        {
            get { return _Contact_No; }
            set { _Contact_No = value; }
        }
        private string _Email;

        public string Email
        {
            get { return _Email; }
            set { _Email = value; }
        }
        private DateTime _Start_Date;

        public DateTime Start_Date
        {
            get { return _Start_Date; }
            set { _Start_Date = value; }
        }
        private DateTime _End_Date;

        public DateTime End_Date
        {
            get { return _End_Date; }
            set { _End_Date = value; }
        }
        private string _Description;

        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }
        private bool _Status;

        public bool Status
        {
            get { return _Status; }
            set { _Status = value; }
        }
        private Int64 _Prepared_By_ID;

        public Int64 Prepared_By_ID
        {
            get { return _Prepared_By_ID; }
            set { _Prepared_By_ID = value; }
        }
        private DateTime _Prepared_Date;

        public DateTime Prepared_Date
        {
            get { return _Prepared_Date; }
            set { _Prepared_Date = value; }
        }





        #endregion

        #region Procedure
        public Result GetStartUpData()
        {
            return CMD.GetStartUpData();
        }

        public Result GetPurchaseOrderData(string PO_ID)
        {
            return CMD.GetPurchaseOrderData(PO_ID);
        }

        public Result InsertRecord(string userID, int EmployeeID, int SOFormID, string sentTo, string sentComments)
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = CMD.GetConnection();
            try
            {
                if (Transaction_Date != null)
                {
                    Params.Add(new SqlParameter("@Transaction_Date", Transaction_Date));
                }

                if (Source_Ref_No != null)
                {
                    Params.Add(new SqlParameter("@Source_Ref_No", Source_Ref_No));
                }
                if (Previous_Contract_ID != null)
                {
                    Params.Add(new SqlParameter("@Previous_Contract_ID", Previous_Contract_ID));
                }
                if (Supplier_Name != null)
                {
                    Params.Add(new SqlParameter("@Supplier_Name", Supplier_Name));
                }
                if (Contact_Person != null)
                {
                    Params.Add(new SqlParameter("@Contact_Person", Contact_Person));
                }


                if (Contact_No != null)
                {
                    Params.Add(new SqlParameter("@Contact_No", Contact_No));
                }

                if (Email != null)
                {
                    Params.Add(new SqlParameter("@Email", Email));
                }

                if (Start_Date != null)
                {
                    Params.Add(new SqlParameter("@Start_Date", Start_Date));
                }

                if (End_Date != null)
                {
                    Params.Add(new SqlParameter("@End_Date", End_Date));
                }

                if (Description != null)
                {
                    Params.Add(new SqlParameter("@Description", Description));
                }

                if (Status != null)
                {
                    Params.Add(new SqlParameter("@Status", Status));
                }


                if (Prepared_By_ID != null)
                {
                    Params.Add(new SqlParameter("@Prepared_By_ID", Prepared_By_ID));
                }

                if (Prepared_Date != null)
                {
                    Params.Add(new SqlParameter("@Prepared_Date", Prepared_Date));
                }


                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                Result rst = CMD.InsertMasterRecord(Params, trans);
                //// Result rst2 = default(Result);
                //Result rst3 = default(Result);
                //Result rst4 = default(Result);
                //Result rst5 = default(Result);
                //    ArrayList detailParamsVisit = null;
                //    ArrayList detailParamsService = null;
                //    ArrayList detailParamsLabour = null;
                //    ArrayList detailParamsTravel = null;
                if ((bool)rst.IsSuccessful)
                {
                    //        foreach (DataRow dr in dtSOCompletionVisitDetail.Rows)
                    //        {
                    //            if (dr[0] != DBNull.Value)
                    //            {
                    //                detailParamsVisit = GetVisitDetailParams(Convert.ToInt64(rst.Identity), dr);
                    //                rst2 = SCDO.InsertVisitDetailRecord(detailParamsVisit, trans);
                    //                if (!(bool)rst2.IsSuccessful)
                    //                {
                    //                    trans.Rollback();
                    //                    con.Close();
                    //                    return rst2;
                    //                }
                    //            }
                    //        }
                    //        foreach (DataRow dr in dtSOCompletionServiceDetail.Rows)
                    //        {
                    //            if (dr[0] != DBNull.Value)
                    //            {
                    //                detailParamsService = GetServiceDetailParams(Convert.ToInt64(rst.Identity), dr);
                    //                rst2 = SCDO.InsertServiceDetailRecord(detailParamsService, trans);
                    //                if (!(bool)rst2.IsSuccessful)
                    //                {
                    //                    trans.Rollback();
                    //                    con.Close();
                    //                    return rst2;
                    //                }
                    //            }
                    //        }
                    //        foreach (DataRow dr in dtSOCompletionLabourDetail.Rows)
                    //        {
                    //            if (dr[0] != DBNull.Value)
                    //            {
                    //                detailParamsLabour = GetLabourDetailParams(Convert.ToInt64(rst.Identity), dr);
                    //                rst2 = SCDO.InsertLabourDetailRecord(detailParamsLabour, trans);
                    //                if (!(bool)rst2.IsSuccessful)
                    //                {
                    //                    trans.Rollback();
                    //                    con.Close();
                    //                    return rst2;
                    //                }
                    //            }
                    //        }
                    //        foreach (DataRow dr in dtSOCompletionTravelDetail.Rows)
                    //        {
                    //            if (dr[0] != DBNull.Value)
                    //            {
                    //                detailParamsTravel = GetTravelDetailParams(Convert.ToInt64(rst.Identity), dr);
                    //                rst2 = SCDO.InsertTravelDetailRecord(detailParamsTravel, trans);
                    //                if (!(bool)rst2.IsSuccessful)
                    //                {
                    //                    trans.Rollback();
                    //                    con.Close();
                    //                    return rst2;
                    //                }
                    //            }
                    //        }
                    //        Result rst1 = new Result();
                    //        rst1 = saBO.InsertRecord(userID, rst.Identity.ToString(), SOFormID, ActivityTypes.PREPARED, sentTo, sentComments);
                    //        if (!(bool)rst1.IsSuccessful)
                    //        {
                    //            trans.Rollback();
                    //            con.Close();
                    //            return rst1;
                    //  }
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




        #endregion

    }
}
