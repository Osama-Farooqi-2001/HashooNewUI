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
    public class GeneralTermBAL
    {



        GeneralTermDAL tdl = new GeneralTermDAL(Connections.Procurement);

        #region Procedure

        public Result GetALLGeneralTermData()
        {
            return tdl.GetALLGeneralTermData();
        }
        public Result SetupGeneralTermSaveRecord(string Term,string Description,bool active,string UserName, bool Is_Default)
        {
            return tdl.SetupGeneralTermSaveRecord(Term, Description, active, UserName, Is_Default);
        }
        public Result SetupGeneralTermUpdateRecord(int ID, string Term, string Description, bool active, string UserName, bool Is_Default)
        {
            return tdl.SetupGeneralTermUpdateRecord(ID, Term, Description, active, UserName, Is_Default);
        }

        #endregion

    }
}
