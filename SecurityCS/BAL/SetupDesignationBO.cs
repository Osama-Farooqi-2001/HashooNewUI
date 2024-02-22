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
    public class SetupDesignationBO
    {
        SetupDesignationDO SDDO = new SetupDesignationDO(Connections.SECURITY);

        public string InsertRecords(string Designation, string PreparedBy)
        {
            string _RetVal = null;
            _RetVal = SDDO.InsertRecords(Designation, PreparedBy);
            return _RetVal;
        }
        public string UpdateRecords(int F_Code, string Designation, string UpdatedBy)
        {
            string _RetVal = null;
            _RetVal = SDDO.UpdateRecords(F_Code, Designation, UpdatedBy);
            return _RetVal;
        }
        public Result GetAllRecords(string Designation = "")
        {
            return SDDO.GetAllRecords(Designation);
        }
    }
}
