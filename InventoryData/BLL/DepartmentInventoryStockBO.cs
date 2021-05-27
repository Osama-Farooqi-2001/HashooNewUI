using InventoryData.DAL;
using Modules.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace InventoryData.BLL
{

    public class DepartmentInventoryStockBO
    {
        DepartmentInventoryStockDO DPDO = new DepartmentInventoryStockDO(Connections.INVENTORY);
        private SqlDataAccessLayer objDataBase;

        public Result GetStartUpData(string User_Name)
        {
            return DPDO.GetStartUpData(User_Name);
        }

        public Result GetDetailData(int Department_ID, int Category_ID, DateTime Balance_Date, int Property_ID, int Stock_ID, string Session_ID)
        {
            return DPDO.GetDetailData(Department_ID, Category_ID, Balance_Date, Property_ID, Stock_ID, Session_ID);
        }

        public Result GetDepartmentInventoryListData(int StartRow_Index, int Page_Size, int Form_ID, string From_Date, string To_Date, string User_ID, string Item_ID, string PreparedBy_ID, string Department_ID, string Is_Closed)
        {
            return DPDO.GetDepartmentInventoryListData(StartRow_Index, Page_Size, Form_ID, From_Date, To_Date, User_ID, Item_ID, PreparedBy_ID, Department_ID, Is_Closed);
        }

        public Result GetDepartmentStockFillData(long Stock_ID)
        {
            return DPDO.GetDepartmentStockFillData(Stock_ID);
        }

        public Result GetDepartmentUnstockAddItems(double Issued_Qty, double Opening_Balance, string Item_ID, double Stock_Quantity, double Unit_Price, string Session_ID, double Total_Amount, int Stock_ID)
        {
            return DPDO.GetDepartmentUnstockAddItems(Issued_Qty, Opening_Balance, Item_ID, Stock_Quantity, Unit_Price, Session_ID, Total_Amount, Stock_ID);
        }

        public Result InsertDepartmentStockFillDetailTempData(long Stock_ID, string Session_ID, bool Checked)
        {
            return DPDO.InsertDepartmentStockFillDetailTempData(Stock_ID, Session_ID, Checked);
        }

        public Result GetItemDetailData(string Transaction_ID)
        {
            return DPDO.GetItemDetailData(Transaction_ID);
        }

        public Result GetOriginType(string OriginType)
        {
            return DPDO.GetOriginType(OriginType);
        }

        public Result GetTransactionIDWebMethod(string OriginType)
        {
            return DPDO.GetTransactionIDWebMethod(OriginType);
        }

        public Result InsertMasterRecord(long Department_ID, DateTime Stock_Date, long Property_ID, bool Is_Closed, long Employee_ID, string Session_ID, string Comments)
        {
            return DPDO.InsertMasterRecord(Department_ID, Stock_Date, Property_ID, Is_Closed, Employee_ID, Session_ID, Comments);
        }

        public Result GetListStartupData(string User_Name)
        {
            return DPDO.GetListStartupData(User_Name);
        }

        public Result GetApprovalSequence(int Form_ID, int Branch_ID, int Approval_Sequence, bool IsLatsApproval)
        {
            return DPDO.GetApprovalSequence(Form_ID, Branch_ID, Approval_Sequence, IsLatsApproval);
        }

        public Result GetSupervisor(string Emp_ID)
        {
            return DPDO.GetSupervisor(Emp_ID);
        }

        public Result GetIRTransactionID(int AMRID, string Prefix)
        {
            return DPDO.GetIRTransactionID(AMRID, Prefix);
        }

        public Result UpdateMasterRecord(long Stock_ID, long Department_ID, DateTime Stock_Date, long Property_ID, bool Is_Closed, long Employee_ID, string Comments, string Session_ID)
        {
            return DPDO.UpdateMasterRecord(Stock_ID, Department_ID, Stock_Date, Property_ID, Is_Closed, Employee_ID, Comments, Session_ID);
        }

        public Result UpdateStatusForCancel(int GatePass_ID, string User_To)
        {
            return DPDO.UpdateStatusForCancel(GatePass_ID, User_To);
        }

    }
}
