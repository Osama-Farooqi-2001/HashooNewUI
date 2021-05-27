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
    public class ItemArticleBO
    {
        private SqlDataAccessLayer objDataBase;
        ItemArticleDO IADO = new ItemArticleDO(Connections.INVENTORY);

        private string _Category_ID;
        public string Category_ID
        {
            get { return _Category_ID; }
            set { _Category_ID = value; }
        }

        private string _Item_ID;
        public string Item_ID
        {
            get { return _Item_ID; }
            set { _Item_ID = value; }
        }

        private string _Name;
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        private string _Description;
        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }

        private string _Part_No;
        public string Part_No
        {
            get { return _Part_No; }
            set { _Part_No = value; }
        }

        private string _Make_ID;
        public string Make_ID
        {
            get { return _Make_ID; }
            set { _Make_ID = value; }
        }

        private string _Edit_By;
        public string Edit_By
        {
            get { return _Edit_By; }
            set { _Edit_By = value; }
        }

        private string _Item_Type;
        public string Item_Type
        {
            get { return _Item_Type; }
            set { _Item_Type = value; }
        }

        private DateTime _Expiry_Date;
        public DateTime Expiry_Date
        {
            get { return _Expiry_Date; }
            set { _Expiry_Date = value; }
        }

        private string _Warehouse_ID;
        public string Warehouse_ID
        {
            get { return _Warehouse_ID; }
            set { _Warehouse_ID = value; }
        }

        public int _UnitPrice;
        public int UnitPrice
        {
            get { return _UnitPrice; }
            set { _UnitPrice = value; }
        }

        public int _Status;
        public int Status
        {
            get { return _Status; }
            set { _Status = value; }
        }

        public int _Item_Nature_ID;
        public int Item_Nature_ID
        {
            get { return _Item_Nature_ID; }
            set { _Item_Nature_ID = value; }
        }

        public int _CurrentBalanceID;
        public int CurrentBalanceID
        {
            get { return _CurrentBalanceID; }
            set { _CurrentBalanceID = value; }
        }

        public int _BalanceQuantity;
        public int BalanceQuantity
        {
            get { return _BalanceQuantity; }
            set { _BalanceQuantity = value; }
        }

        private long _Minimum_Level;
        public long Minimum_Level
        {
            get { return _Minimum_Level; }
            set { _Minimum_Level = value; }
        }

        private long _Maximum_Level;
        public long Maximum_Level
        {
            get { return _Maximum_Level; }
            set { _Maximum_Level = value; }
        }

        private long _Reorder_Level;
        public long Reorder_Level
        {
            get { return _Reorder_Level; }
            set { _Reorder_Level = value; }
        }

        private string _Measurement_Type;
        public string Measurement_Type
        {
            get { return _Measurement_Type; }
            set { _Measurement_Type = value; }
        }

        private int _Last_Price;
        public int Last_Price
        {
            get { return _Last_Price; }
            set { _Last_Price = value; }
        }

        private int _Standard_Price;
        public int Standard_Price
        {
            get { return _Standard_Price; }
            set { _Standard_Price = value; }
        }

        private string _Item_Mode;
        public string Item_Mode
        {
            get { return _Item_Mode; }
            set { _Item_Mode = value; }
        }

        private bool _Is_Active;
        public bool Is_Active
        {
            get { return _Is_Active; }
            set { _Is_Active = value; }
        }

        private string _Item_Location;
        public string Item_Location
        {
            get { return _Item_Location; }
            set { _Item_Location = value; }
        }

        private bool _Is_Serialized;
        public bool Is_Serialized
        {
            get { return _Is_Serialized; }
            set { _Is_Serialized = value; }
        }

        private string _Ungerer_Name;
        public string Ungerer_Name
        {
            get { return _Ungerer_Name; }
            set { _Ungerer_Name = value; }
        }

        private string _Expenditure_Type_ID;
        public string Expenditure_Type_ID
        {
            get { return _Expenditure_Type_ID; }
            set { _Expenditure_Type_ID = value; }
        }

        private string _ItemPic_url;
        public string ItemPic_url
        {
            get { return _ItemPic_url; }
            set { _ItemPic_url = value; }
        }

        private string _COA_Code;
        public string COA_Code
        {
            get { return _COA_Code; }
            set { _COA_Code = value; }
        }

        private string _Asset_Code;
        public string Asset_Code
        {
            get { return _Asset_Code; }
            set { _Asset_Code = value; }
        }

        private bool _Employee_Tagging;
        public bool Employee_Tagging
        {
            get { return _Employee_Tagging; }
            set { _Employee_Tagging = value; }
        }

        private int _Financial_Head_ID;
        public int Financial_Head_ID
        {
            get { return _Financial_Head_ID; }
            set { _Financial_Head_ID = value; }
        }

        private bool _Technical_Assessment_Required;
        public bool Technical_Assessment_Required
        {
            get { return _Technical_Assessment_Required; }
            set { _Technical_Assessment_Required = value; }
        }

        private bool _IsPerishable;
        public bool IsPerishable
        {
            get { return _IsPerishable; }
            set { _IsPerishable = value; }
        }

        private bool _MostFrequentItems;
        public bool MostFrequentItems
        {
            get { return _MostFrequentItems; }
            set { _MostFrequentItems = value; }
        }

        private string _FixAssets;
        public string FixAssets
        {
            get { return _FixAssets; }
            set { _FixAssets = value; }
        }

        private bool _StoreItem;

        public bool StoreItem
        {
            get { return _StoreItem; }
            set { _StoreItem = value; }
        }

        public Result fillddlExpenditureType()
        {
            return IADO.fillddlExpenditureType();
        }

        public Result fillddlAssetCode()
        {
            return IADO.fillddlAssetCode();
        }

        public Result fillddlFinancialCapexHead()
        {
            return IADO.fillddlFinancialCapexHead();
        }

        public Result fillddlMeasurment()
        {
            return IADO.fillddlMeasurment();
        }

        public Result fillddlWarehouseid()
        {
            return IADO.fillddlWarehouseid();
        }

        public Result GetCategoryCode(Int64 Category_ID)
        {
            return IADO.GetCategoryCode(Category_ID);
        }

        public Result GetCategoryData(Int64 Category_ID)
        {
            return IADO.GetCategoryData(Category_ID);
        }

        public Result FillddlCategoryData()
        {
            return IADO.fillddlCategory();
        }

        public Result GetCategoryCodeData(string Category_Code)
        {
            return IADO.GetCategoryCodeData(Category_Code);
        }

        public Result GetCategoryRootData(Int64 Category_ID)
        {
            return IADO.GetCategoryRootData(Category_ID);
        }

        public Result GetGridViewData(string TextFilter, string DropdownFilter, int Form_Id, int Row_Index)
        {
            return IADO.GetGridViewData(DropdownFilter, TextFilter, Form_Id, Row_Index);
        }

        public Result GetData(string ItemId)
        {
            return IADO.GetData(ItemId);
        }

        public Result GetRootCategoryData(string RootCategoryId)
        {
            return IADO.GetRootCategoryData(RootCategoryId);
        }

        public Result IfExists(string ItemId)
        {
            return IADO.IfExists(ItemId);
        }

        public string Asset_Code_Insert(string Major, string MajorDesc, string Minor, string MinorDesc, string SubMinor, string SubMinorDesc)
        {
            return IADO.Asset_Code_Insert(Major, MajorDesc, Minor, MinorDesc, SubMinor, SubMinorDesc);
        }

        public Result InsertRecord()
        {
            ArrayList Array = new ArrayList();
            SqlConnection con = IADO.GetConnection();
            try
            {
                con.Open();
                Array.Add(new SqlParameter("@Category_ID", Category_ID));
                Array.Add(new SqlParameter("@Name", Name));
                Array.Add(new SqlParameter("@Description", Description));
                Array.Add(new SqlParameter("@Part_No", Part_No));
                Array.Add(new SqlParameter("@Make_ID", Make_ID));
                Array.Add(new SqlParameter("@Item_Id", Item_ID));
                Array.Add(new SqlParameter("@Item_Type", Item_Type));
                Array.Add(new SqlParameter("@Minimum_Level", Minimum_Level));
                Array.Add(new SqlParameter("@Maximum_Level", Maximum_Level));
                Array.Add(new SqlParameter("@Reorder_Level", Reorder_Level));
                Array.Add(new SqlParameter("@Measurement_Type", Measurement_Type));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
                Array.Add(new SqlParameter("@Item_Location", Item_Location));
                Array.Add(new SqlParameter("@Is_Serialized", Is_Serialized));
                Array.Add(new SqlParameter("@Expenditure_Type_ID", Expenditure_Type_ID));
                Array.Add(new SqlParameter("@ItemPic_url", ItemPic_url));
                Array.Add(new SqlParameter("@COA_Code", COA_Code));
                Array.Add(new SqlParameter("@Asset_Code", Asset_Code));
                Array.Add(new SqlParameter("@Employee_Tagging", Employee_Tagging));
                Array.Add(new SqlParameter("@Technical_Assessment_Required", Technical_Assessment_Required));                
                Array.Add(new SqlParameter("@IsPerishable", IsPerishable));
                Array.Add(new SqlParameter("@MostFrequentItems", MostFrequentItems));
                Array.Add(new SqlParameter("@StoreItem", _StoreItem));              

                Result rst = IADO.InsertRecord(Array);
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

        public Result InsertFinancialRecord()
        {
            ArrayList Array = new ArrayList();
            SqlConnection con = IADO.GetConnection();
            try
            {
                con.Open();
                Array.Add(new SqlParameter("@Warehouse_ID", Warehouse_ID));
                Array.Add(new SqlParameter("@ItemId", Item_ID));
                Array.Add(new SqlParameter("@Make_ID", Make_ID));
                Array.Add(new SqlParameter("@UnitPrice", UnitPrice));
                Array.Add(new SqlParameter("@Status", Status));
                Array.Add(new SqlParameter("@Item_Nature_ID", Item_Nature_ID));
                Array.Add(new SqlParameter("@CurrentBalanceID", CurrentBalanceID));
                Array.Add(new SqlParameter("@BalanceQuantity", BalanceQuantity));
                
                Result rst = IADO.InsertFinancialRecord(Array);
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
            SqlConnection con = IADO.GetConnection();
            try
            {
                con.Open();
                Array.Add(new SqlParameter("@Category_ID", Category_ID));
                Array.Add(new SqlParameter("@Name", Name));
                Array.Add(new SqlParameter("@Description", Description));
                Array.Add(new SqlParameter("@Part_No", Part_No));
                Array.Add(new SqlParameter("@Make_ID", Make_ID));
                Array.Add(new SqlParameter("@Item_Type", Item_Type));
                Array.Add(new SqlParameter("@Item_Id", Item_ID));
                Array.Add(new SqlParameter("@Minimum_Level", Minimum_Level));
                Array.Add(new SqlParameter("@Maximum_Level", Maximum_Level));
                Array.Add(new SqlParameter("@Reorder_Level", Reorder_Level));
                Array.Add(new SqlParameter("@Measurement_Type", Measurement_Type));
                Array.Add(new SqlParameter("@Is_Active", Is_Active));
                Array.Add(new SqlParameter("@Item_Location", Item_Location));
                Array.Add(new SqlParameter("@Is_Serialized", Is_Serialized));
                Array.Add(new SqlParameter("@Expenditure_Type_ID", Expenditure_Type_ID));
                Array.Add(new SqlParameter("@ItemPic_url", ItemPic_url));
                Array.Add(new SqlParameter("@COA_Code", COA_Code));
                Array.Add(new SqlParameter("@Asset_Code", Asset_Code));
                Array.Add(new SqlParameter("@Employee_Tagging", Employee_Tagging));
                Array.Add(new SqlParameter("@Technical_Assessment_Required", Technical_Assessment_Required));
                Array.Add(new SqlParameter("@IsPerishable", IsPerishable));
                Array.Add(new SqlParameter("@MostFrequentItems", MostFrequentItems));
                Array.Add(new SqlParameter("@StoreItem", _StoreItem));
                Result rst = IADO.UpdateRecord(Array);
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
