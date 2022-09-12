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
    public class SupplierIDSCOAMappingBAL
    {
        #region Declaration
        private SqlDataAccessLayer objDataBase;
        SupplierIDSCOAMappingDAL PRDAL = new SupplierIDSCOAMappingDAL(Connections.Procurement);
        #endregion

        #region Methods

        public Result GetStartupData()
        {
            return PRDAL.GetStartupData();
        }

        public Result GetGridSupplierRootData(int Supplier_ID)
        {
            return PRDAL.GetGridSupplierRootData(Supplier_ID);
        }

        public Result GetExistingCOACode(int Supplier_ID, string supplier_coa_code)
        {
            return PRDAL.GetExistingCOACode(Supplier_ID, supplier_coa_code);
        }

        public Result InsertSupplierTableData(int supplier_id, string supplier_coa_code, string Prepared_By_ID)
        {
            return PRDAL.InsertSupplierTableData(supplier_id, supplier_coa_code, Prepared_By_ID);
        }

        #endregion
    }
}
