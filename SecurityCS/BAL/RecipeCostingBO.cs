using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SecurityCS.DAL;
using Modules.Common;
using System.Data;
using System.Collections;
using System.Data.SqlClient;

namespace SecurityCS.BAL
{
    public class RecipeCostingBO
    {
        private int _Recipe_ID;
        private int _Recipe_Category_ID;
        private int _Recipe_Cuisine_ID;
        private int _Department_ID;
        private int _Property_ID;
        private int _Restaurant_ID;
        private int _Category_ID;
        private string _Comment;
        private decimal _Recipe_Yield;
        private int _Units_of_Measurement;
        private decimal _Portion_Size;
        private decimal _Number_of_Portion;
        private decimal _Weight;
        private int _Weight_UoM;
        private string _Production_Item_ID;
        private decimal _Net_Weight;
        private decimal _Production_Loss;
        private decimal _Sale_Price;
        private int _Created_By_ID;
        private int _Modified_By_ID;
        private string _Recipe_Title;
        private Boolean _Active;
        private string _ItemPic_url;
        
 
        #region Declaration
        RecipeCostingDO RCDO = new RecipeCostingDO(Connections.SECURITY);

        public int Recipe_ID
        {
            get { return _Recipe_ID; }
            set { _Recipe_ID = value; }
        }
        public string ItemPic_url
        {
            get { return _ItemPic_url; }
            set { _ItemPic_url = value; }
        }
        
        public Boolean Active
        {
            get { return _Active; }
            set { _Active = value; }
        }
        
        public string Recipe_Title
        {
            get { return _Recipe_Title; }
            set { _Recipe_Title = value; }
        }
        public int Recipe_Category_ID
        {
            get { return _Recipe_Category_ID; }
            set { _Recipe_Category_ID = value; }
        }
        public int Recipe_Cuisine_ID
        {
            get { return _Recipe_Cuisine_ID; }
            set { _Recipe_Cuisine_ID = value; }
        }
        public int Department_ID
        {
            get { return _Department_ID; }
            set { _Department_ID = value; }
        }

        public int Property_ID
        {
            get { return _Property_ID; }
            set { _Property_ID = value; }
        }

        public int Restaurant_ID
        {
            get { return _Restaurant_ID; }
            set { _Restaurant_ID = value; }
        }

        public int Category_ID
        {
            get { return _Category_ID; }
            set { _Category_ID = value; }
        }

        public string Comment
        {
            get { return _Comment; }
            set { _Comment = value; }
        }

        public decimal Recipe_Yield
        {
            get { return _Recipe_Yield; }
            set { _Recipe_Yield = value; }
        }

        public int Units_of_Measurement
        {
            get { return _Units_of_Measurement; }
            set { _Units_of_Measurement = value; }
        }

        public decimal Portion_Size
        {
            get { return _Portion_Size; }
            set { _Portion_Size = value; }
        }

        public decimal Number_of_Portion
        {
            get { return _Number_of_Portion; }
            set { _Number_of_Portion = value; }
        }

        public decimal Weight
        {
            get { return _Weight; }
            set { _Weight = value; }
        }

        public int Weight_UoM
        {
            get { return _Weight_UoM; }
            set { _Weight_UoM = value; }
        }

        public string Production_Item_ID
        {
            get { return _Production_Item_ID; }
            set { _Production_Item_ID = value; }
        }

        public decimal Net_Weight
        {
            get { return _Net_Weight; }
            set { _Net_Weight = value; }
        }

        public decimal Production_Loss
        {
            get { return _Production_Loss; }
            set { _Production_Loss = value; }
        }

        public decimal Sale_Price
        {
            get { return _Sale_Price; }
            set { _Sale_Price = value; }
        }

        public int Created_By_ID
        {
            get { return _Created_By_ID; }
            set { _Created_By_ID = value; }
        }

        public int Modified_By_ID
        {
            get { return _Modified_By_ID; }
            set { _Modified_By_ID = value; }
        }
        #endregion

        #region Methods
        public Result GetStartUpData(int Employee_ID)
        {
            return RCDO.GetStartUpData(Employee_ID);
        }
        public Result GetItemIDbySupplier(int CategoryID)
        {
            return RCDO.GetItemIDbySupplier(CategoryID);
        }

        public Result GetRecipeData(int Recipe_ID)
        {
            return RCDO.GetRecipeData(Recipe_ID);
        }
        
        public Result GetRecipeListData(string txtRecipe ,int majorGroup, int Property, int RecipeCuisine, int RecipeGroup, string From_Date, string To_Date)
        {
            return RCDO.GetRecipeListData(txtRecipe,majorGroup, Property, RecipeCuisine, RecipeGroup, From_Date, To_Date);
        }
        public Result FillDataUpload()
        {
            return RCDO.FillDataUpload();
        }
        
        public Result GetCostofSaleValue(int Employee_ID,string Item_ID)
        {
            return RCDO.GetCostofSaleValue(Employee_ID, Item_ID);
        }
        public Result GetConsistofasperitem(int Branch_ID, string Item_ID)
        {
            return RCDO.GetConsistofasperitem(Branch_ID, Item_ID);
        }

        public Result GetRecipeComConfigValue( string UOM)
        {
            return RCDO.GetRecipeComConfigValue(UOM);
        }
          
        public Result GetRecipeReport( string transactionID)
        {
            return RCDO.GetRecipeReport(transactionID);
        }
        public Result GetRecipeReportDetail(string transactionID)
        {
            return RCDO.GetRecipeReportDetail(transactionID);
        }
        
        public Result GetDetail(string transactionID)
        {
            return RCDO.GetDetail(transactionID);
        }
           
        public Result InsertRecord(DataTable RecipeDetailTable)
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = RCDO.GetConnection();
            try
            {
                var Detail = new SqlParameter("@Recipe_Item_Detail", RecipeDetailTable);
                Detail.SqlDbType = SqlDbType.Structured;
                Params.Add(new SqlParameter("@Recipe_Category_ID", Recipe_Category_ID));
                Params.Add(new SqlParameter("@Recipe_Cuisine_ID", Recipe_Cuisine_ID));
                Params.Add(new SqlParameter("@Department_ID", Department_ID));
                Params.Add(new SqlParameter("@Property_ID", Property_ID));
                Params.Add(new SqlParameter("@Restaurant_ID", Restaurant_ID));
                Params.Add(new SqlParameter("@Category_ID", Category_ID));
                Params.Add(new SqlParameter("@Comment", Comment));
                Params.Add(new SqlParameter("@Recipe_Yield", Recipe_Yield));
                Params.Add(new SqlParameter("@Units_of_Measurement", Units_of_Measurement));
                Params.Add(new SqlParameter("@Portion_Size", Portion_Size));
                Params.Add(new SqlParameter("@Number_of_Portion", Number_of_Portion));
                Params.Add(new SqlParameter("@Weight", Weight));
                Params.Add(new SqlParameter("@Weight_UoM", Weight_UoM));
                Params.Add(new SqlParameter("@Production_Item_ID", Production_Item_ID));
                Params.Add(new SqlParameter("@Net_Weight", Net_Weight));
                Params.Add(new SqlParameter("@Production_Loss", Production_Loss));
                Params.Add(new SqlParameter("@Sale_Price", Sale_Price));
                Params.Add(new SqlParameter("@Created_By_ID", Created_By_ID));
                Params.Add(new SqlParameter("@ImageURL", ItemPic_url));
                Params.Add(new SqlParameter("@Recipe_Title", Recipe_Title));
                Params.Add(Detail);
                con.Open();


                Result rst = RCDO.InsertRecord(Params);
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

        public Result UpdateRecord(DataTable RecipeDetailTable)
        {
            ArrayList Params = new ArrayList();
            SqlConnection con = RCDO.GetConnection();
            try
            {
                var Detail = new SqlParameter("@Recipe_Item_Detail", RecipeDetailTable);
                Detail.SqlDbType = SqlDbType.Structured;
                Params.Add(new SqlParameter("@Recipe_ID", Recipe_ID));
                Params.Add(new SqlParameter("@Recipe_Category_ID", Recipe_Category_ID));
                Params.Add(new SqlParameter("@Recipe_Cuisine_ID", Recipe_Cuisine_ID));
                Params.Add(new SqlParameter("@Department_ID", Department_ID));
                Params.Add(new SqlParameter("@Property_ID", Property_ID));
                Params.Add(new SqlParameter("@Restaurant_ID", Restaurant_ID));
                Params.Add(new SqlParameter("@Category_ID", Category_ID));
                Params.Add(new SqlParameter("@Comment", Comment));
                Params.Add(new SqlParameter("@Recipe_Yield", Recipe_Yield));
                Params.Add(new SqlParameter("@Units_of_Measurement", Units_of_Measurement));
                Params.Add(new SqlParameter("@Portion_Size", Portion_Size));
                Params.Add(new SqlParameter("@Number_of_Portion", Number_of_Portion));
                Params.Add(new SqlParameter("@Weight", Weight));
                Params.Add(new SqlParameter("@Weight_UoM", Weight_UoM));
                Params.Add(new SqlParameter("@Production_Item_ID", Production_Item_ID));
                Params.Add(new SqlParameter("@Net_Weight", Net_Weight));
                Params.Add(new SqlParameter("@Production_Loss", Production_Loss));
                Params.Add(new SqlParameter("@Sale_Price", Sale_Price));
                Params.Add(new SqlParameter("@Modified_By_ID", Modified_By_ID));
                Params.Add(new SqlParameter("@Recipe_Title", Recipe_Title));
                Params.Add(new SqlParameter("@ImageURL", ItemPic_url));
                Params.Add(new SqlParameter("@IsActive", Active));
                Params.Add(Detail);
                con.Open();

                Result rst = RCDO.UpdateRecord(Params);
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
