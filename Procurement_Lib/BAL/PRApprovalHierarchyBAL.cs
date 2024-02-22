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
    public class PRApprovalHierarchyBAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        PRApprovalHierarchyDAL PRDAL = new PRApprovalHierarchyDAL(Connections.Procurement);
        #endregion

        #region Properties
        private string _SelectedCategories;
        public string SelectedCategories
        {
            get { return _SelectedCategories; }
            set { _SelectedCategories = value; }
        }
        private long _PRApproval_Id;
        public long PRApproval_Id
        {
            get { return _PRApproval_Id; }
            set { _PRApproval_Id = value; }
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

        private long _Expenditure_Type_ID;
        public long Expenditure_Type_ID
        {
            get { return _Expenditure_Type_ID; }
            set { _Expenditure_Type_ID = value; }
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

        private long _PR_Type_ID;
        public long PR_Type_ID
        {
            get { return _PR_Type_ID; }
            set { _PR_Type_ID = value; }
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

        private bool _IsLastApproved;
        public bool IsLastApproved
        {
            get { return _IsLastApproved; }
            set { _IsLastApproved = value; }
        }

        private bool _IsCatalogue;
        public bool IsCatalogue
        {
            get { return _IsCatalogue; }
            set { _IsCatalogue = value; }
        }

        private bool _IsBudgeted;
        public bool IsBudgeted
        {
            get { return _IsBudgeted; }
            set { _IsBudgeted = value; }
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
        private bool _IsEditable;
        public bool IsEditable
        {
            get { return _IsEditable; }
            set { _IsEditable = value; }
        }
        

        #endregion

        #region Methods

        public Result fillddlExpenditureType()
        {
            return PRDAL.fillddlExpenditureType();
        }

        public Result fillddlFunctionalCode(int Branch_Id, bool IsHOAuthority)
        {
            return PRDAL.fillddlFunctionalCode(Branch_Id, IsHOAuthority);
        }

        public Result Get2ndLevelMappingData(int PRCatgeoryApproval_Id)
        {
            return PRDAL.Get2ndLevelMappingData(PRCatgeoryApproval_Id);
        }
        public Result fillddlPRType()
        {
            return PRDAL.fillddlPRType();
        }
        public Result fillddlCategoryCode()
        {
            return PRDAL.fillddlCategoryCode();
        }
        public Result GetPropertyData(int CompanyId)
        {
            return PRDAL.GetPropertyData(CompanyId);
        }

        public Result GetData(string ExpenditureType, string POType, string SearchProperty, bool Catalogue, bool Budgeted, bool Active)
        {
            return PRDAL.GetData(ExpenditureType, POType, SearchProperty, Catalogue, Budgeted, Active);
        }

        public Result InsertRecord()
        {
            ArrayList Array = new ArrayList();
            SqlConnection con = PRDAL.GetConnection();
            try
            {
                con.Open();
                Array.Add(new SqlParameter("@Value_From", Value_From));
                Array.Add(new SqlParameter("@Value_To", Value_To));
                Array.Add(new SqlParameter("@Expenditure_Type_ID", Expenditure_Type_ID));
                Array.Add(new SqlParameter("@Approval_Sequence", Approval_Sequence));
                Array.Add(new SqlParameter("@Functional_Code", Functional_Code));
                Array.Add(new SqlParameter("@PR_Type_ID", PR_Type_ID));
                Array.Add(new SqlParameter("@Catalogue", IsCatalogue));
                Array.Add(new SqlParameter("@IsHod", IsHod));
                Array.Add(new SqlParameter("@Branch_Id", Branch_Id));
                Array.Add(new SqlParameter("@Branch_Type", Branch_Type));
                Array.Add(new SqlParameter("@IsLastApproved", IsLastApproved));
                Array.Add(new SqlParameter("@IsBudgeted", IsBudgeted));
                Array.Add(new SqlParameter("@Created_By", Created_By));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
                Array.Add(new SqlParameter("@IsHoAuthority", Is_HO_Authority));
                Array.Add(new SqlParameter("@IsEditable", IsEditable));
                Array.Add(new SqlParameter("@Category_ID", SelectedCategories));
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
                Array.Add(new SqlParameter("@PRApproval_Id", PRApproval_Id));
                Array.Add(new SqlParameter("@Value_From", Value_From));
                Array.Add(new SqlParameter("@Value_To", Value_To));
                Array.Add(new SqlParameter("@Expenditure_Type_ID", Expenditure_Type_ID));
                Array.Add(new SqlParameter("@Approval_Sequence", Approval_Sequence));
                Array.Add(new SqlParameter("@Functional_Code", Functional_Code));
                Array.Add(new SqlParameter("@PR_Type_ID", PR_Type_ID));
                Array.Add(new SqlParameter("@Catalogue", IsCatalogue));
                Array.Add(new SqlParameter("@IsHod", IsHod));
                Array.Add(new SqlParameter("@Branch_Id", Branch_Id));
                Array.Add(new SqlParameter("@Branch_Type", Branch_Type));
                Array.Add(new SqlParameter("@IsLastApproved", IsLastApproved));
                Array.Add(new SqlParameter("@IsBudgeted", IsBudgeted));
                Array.Add(new SqlParameter("@Modified_By", Modified_By));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
                Array.Add(new SqlParameter("@IsHoAuthority", Is_HO_Authority));
                Array.Add(new SqlParameter("@isEditable", IsEditable));
                Array.Add(new SqlParameter("@Category_Ids", SelectedCategories));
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
