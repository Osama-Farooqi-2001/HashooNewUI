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
    public class PRApproval2ndLevelCategoryBAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        PRApproval2ndLevelCategoryDAL PRDAL = new PRApproval2ndLevelCategoryDAL(Connections.Procurement);
        #endregion

        #region Properties

        private Boolean _Is_Budgeted;
        public Boolean Is_Budgeted
        {
            get { return _Is_Budgeted; }
            set { _Is_Budgeted = value; }
        }

        private long _PRCatgeoryApproval_Id;
        public long PRCatgeoryApproval_Id
        {
            get { return _PRCatgeoryApproval_Id; }
            set { _PRCatgeoryApproval_Id = value; }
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

        private long _Employee_ID;
        public long Employee_ID
        {
            get { return _Employee_ID; }
            set { _Employee_ID = value; }
        }

        private long _Category_ID;
        public long Category_ID
        {
            get { return _Category_ID; }
            set { _Category_ID = value; }
        }

        private string _SelectedCategories;
        public string SelectedCategories
        {
            get { return _SelectedCategories; }
            set { _SelectedCategories = value; }
        }

        private long _PR_Type_ID;
        public long PR_Type_ID
        {
            get { return _PR_Type_ID; }
            set { _PR_Type_ID = value; }
        }

        private long _Branch_Id;
        public long Branch_Id
        {
            get { return _Branch_Id; }
            set { _Branch_Id = value; }
        }

        private bool _IsHOAuthority;
        public bool IsHOAuthority
        {
            get { return _IsHOAuthority; }
            set { _IsHOAuthority = value; }
        }

        private bool _IsCatalogue;
        public bool IsCatalogue
        {
            get { return _IsCatalogue; }
            set { _IsCatalogue = value; }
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

        public Result fillddlExpenditureType()
        {
            return PRDAL.fillddlExpenditureType();
        }

        public Result fillddlCategoryCode()
        {
            return PRDAL.fillddlCategoryCode();
        }
        public Result fillddlPRType()
        {
            return PRDAL.fillddlPRType();
        }

        public Result GetPropertyData(int CompanyId)
        {
            return PRDAL.GetPropertyData(CompanyId);
        }

        public Result Get2ndLevelMappingData(int PRCatgeoryApproval_Id)
        {
            return PRDAL.Get2ndLevelMappingData(PRCatgeoryApproval_Id);
        }

        public Result GetData()
        {
            return PRDAL.GetData();
        }

        public Result GetSearchData(string PropertyID, string EmployeeID, string PRType, string ExpenseType, bool IsCatalogue, string Category_IDS, bool ActiveStatus)
        {
            return PRDAL.GetSearchData(PropertyID, EmployeeID, PRType, ExpenseType, IsCatalogue, Category_IDS, ActiveStatus);
        }

        public Result fillEmployees(int Branch_Id, bool IsHOAuthority)
        {
            return PRDAL.fillEmployees(Branch_Id, IsHOAuthority);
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
                Array.Add(new SqlParameter("@Employee_ID", Employee_ID));
                Array.Add(new SqlParameter("@Category_ID", SelectedCategories));
                Array.Add(new SqlParameter("@PR_Type_ID", PR_Type_ID));
                Array.Add(new SqlParameter("@Catalogue", IsCatalogue));                
                Array.Add(new SqlParameter("@Branch_Id", Branch_Id));                               
                Array.Add(new SqlParameter("@Created_By", Created_By));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
                Array.Add(new SqlParameter("@Is_Budgeted", Is_Budgeted));
                Array.Add(new SqlParameter("@IsHoAuthority", IsHOAuthority)); 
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
                Array.Add(new SqlParameter("@PRCatgeoryApproval_Id", PRCatgeoryApproval_Id));
                Array.Add(new SqlParameter("@Value_From", Value_From));
                Array.Add(new SqlParameter("@Value_To", Value_To));
                Array.Add(new SqlParameter("@Expenditure_Type_ID", Expenditure_Type_ID));
                Array.Add(new SqlParameter("@Employee_ID", Employee_ID));
                Array.Add(new SqlParameter("@Category_ID", SelectedCategories));
                Array.Add(new SqlParameter("@PR_Type_ID", PR_Type_ID));
                Array.Add(new SqlParameter("@Catalogue", IsCatalogue));                
                Array.Add(new SqlParameter("@Branch_Id", Branch_Id));
                Array.Add(new SqlParameter("@Modified_By", Modified_By));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
                Array.Add(new SqlParameter("@Is_Budgeted", Is_Budgeted));
                Array.Add(new SqlParameter("@IsHoAuthority", IsHOAuthority)); 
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
