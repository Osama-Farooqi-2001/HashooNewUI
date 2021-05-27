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
    public class CreditTermBAL
    {



        CreditTermDAL tdl = new CreditTermDAL(Connections.Procurement);

        #region Procedure

        public Result GetALLCreditTermData()
        {
            return tdl.GetALLCreditTermData();
        }
        public Result SetupGeneralTermSaveRecord(string Term,string Description,string UserName)
        {
            return tdl.SetupGeneralTermSaveRecord( Term, Description , UserName);
        }
        public Result SetupGeneralTermUpdateRecord(int ID,string Term, string Description,  string UserName)
        {
            return tdl.SetupGeneralTermUpdateRecord(ID,Term, Description , UserName);
        }

        #endregion

    }
}
