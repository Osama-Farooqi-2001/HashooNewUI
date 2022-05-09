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
    public class SetupsBO
    {
        SetupsDO SDDO = new SetupsDO(Connections.SECURITY);

        public string InsertRecords(string Designation_Name)
        {
            string _RetVal = null;
            _RetVal = SDDO.InsertRecords(Designation_Name);
            return _RetVal;
        }
        public string UpdateRecords(int Designation_ID, string Designation_Name)
        {
            string _RetVal = null;
            _RetVal = SDDO.UpdateRecords(Designation_ID, Designation_Name);
            return _RetVal;
        }
        public Result GetAllRecords(int _startRowIndex, string Designation_Name)
        {
            return SDDO.GetAllRecords(_startRowIndex, Designation_Name);
        }
    }
}
