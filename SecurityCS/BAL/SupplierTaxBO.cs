using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SecurityCS.DAL;
using Modules.Common;
using System.Data;
using System.Data.SqlClient;
using System.Collections;


namespace SecurityCS.BAL
{
    public class SupplierTaxBO
    {
        SupplierTaxDO STDO = new SupplierTaxDO(Connections.SECURITY);
        public Result GetStartUpData()
        {
            return STDO.GetStartUpData();
        }


        public Result InsertMasterRecord(int RegistrationStatus, int Vendortype, int VendorCategory, decimal SalesTaxPerc, decimal SalesTaxWHPerc, decimal IncomeTaxWHPerc, int PreparedByID, DateTime PreparedByDate)
        {
            return STDO.InsertMasterRecord(RegistrationStatus, Vendortype, VendorCategory, SalesTaxPerc, SalesTaxWHPerc, IncomeTaxWHPerc, PreparedByID, PreparedByDate);
        }

        public Result GetALLData()
        {
            return STDO.GetALLData();
        }
        public Result UpdateMasterRecord(int Tax_ID, int RegistrationStatus, int Vendortype, int VendorCategory, decimal SalesTaxPerc, decimal SalesTaxWHPerc, decimal IncomeTaxWHPerc, int PreparedByID, DateTime PreparedByDate)
        {
            return STDO.UpdateMasterRecord(Tax_ID, RegistrationStatus, Vendortype, VendorCategory, SalesTaxPerc, SalesTaxWHPerc, IncomeTaxWHPerc, PreparedByID, PreparedByDate);
        }
      
    }
}
