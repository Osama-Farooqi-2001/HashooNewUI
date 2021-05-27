using Modules.Common;

using RFQ.DAL.Setups;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace RFQ.BAL.Setups
{
  public  class RFQApprovalHierarchyBAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        RFQApprovalHierarchyDAL RFQDAL = new RFQApprovalHierarchyDAL(Connections.Procurement);
        #endregion
        #region Properties

        private int _RFQApproval_Id;
        public int RFQApproval_Id
        {
            get { return _RFQApproval_Id; }
            set { _RFQApproval_Id = value; }
        }

        private long _Value_From;
        public long Value_From
        {
            get { return _Value_From; }
            set { _Value_From = value; }
        }

        private long _Value_To;
        public long Value_To
        {
            get { return _Value_To; }
            set { _Value_To = value; }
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



        private bool _Is_Hod;
        public bool Is_Hod
        {
            get { return _Is_Hod; }
            set { _Is_Hod = value; }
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

        private bool _Is_Last_Approved;
        public bool Is_Last_Approved
        {
            get { return _Is_Last_Approved; }
            set { _Is_Last_Approved = value; }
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

        #endregion

        #region Methods

      

        public Result fillddlFunctionalCode(int Branch_Id, bool IsHOAuthority)
        {
            return RFQDAL.fillddlFunctionalCode(Branch_Id, IsHOAuthority);
        }
   

        public Result GetPropertyData(int CompanyId)
        {
            return RFQDAL.GetPropertyData(CompanyId);
        }

        public Result GetData(string SearchProperty)
        {
            return RFQDAL.GetData( SearchProperty);
        }

        public Result InsertRecord()
        {
            ArrayList Array = new ArrayList();
            SqlConnection con = RFQDAL.GetConnection();
            try
            {
                con.Open();
                //Array.Add(new SqlParameter("@Value_From", Value_From));
                //Array.Add(new SqlParameter("@Value_To", Value_To));
            
                Array.Add(new SqlParameter("@Approval_Sequence", Approval_Sequence));
                Array.Add(new SqlParameter("@Functional_Code", Functional_Code));

                Array.Add(new SqlParameter("@IsHod", Is_Hod));
                Array.Add(new SqlParameter("@Branch_Id", Branch_Id));
                Array.Add(new SqlParameter("@Branch_Type", Branch_Type));
                Array.Add(new SqlParameter("@IsLastApproved", Is_Last_Approved));
                
                Array.Add(new SqlParameter("@Created_By", Created_By));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
                Array.Add(new SqlParameter("@IsHoAuthority", Is_HO_Authority));
                Result rst = RFQDAL.InsertRecord(Array);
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
            SqlConnection con = RFQDAL.GetConnection();
            try
            {
                con.Open();
                Array.Add(new SqlParameter("@RFQApproval_Id", RFQApproval_Id));
              

                Array.Add(new SqlParameter("@Approval_Sequence", Approval_Sequence));
                Array.Add(new SqlParameter("@Functional_Code", Functional_Code));

                Array.Add(new SqlParameter("@IsHod", Is_Hod));
                Array.Add(new SqlParameter("@Branch_Id", Branch_Id));
                Array.Add(new SqlParameter("@Branch_Type", Branch_Type));
                Array.Add(new SqlParameter("@IsLastApproved", Is_Last_Approved));
                Array.Add(new SqlParameter("@Modified_By", Modified_By));
            //    Array.Add(new SqlParameter("@Created_By", Created_By));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
                Array.Add(new SqlParameter("@IsHoAuthority", Is_HO_Authority));
     


            
         
      
 
       
               
         




                Result rst = RFQDAL.UpdateRecord(Array);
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
