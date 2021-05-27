using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Modules.Common;
using RFQ.DAL.Transaction;

namespace RFQ.BAL.Transaction
{
    public class SetupRFQProjectBO
    {
        SetupRFQProjectDO SRPDO = new SetupRFQProjectDO(Connections.SECURITY);

        public string InsertRecord(string _ProjectTitle, string _ProjectDescription,  string _Created_By_ID, DateTime _Created_By_Date)
        {
            return SRPDO.InsertRecord(_ProjectTitle, _ProjectDescription, _Created_By_ID, _Created_By_Date);
        }
        public string UpdateRecord(int _Project_ID, string _ProjectTitle, string _ProjectDescription, string _Modified_By_ID, DateTime _Modified_By_Date,bool isactive)
        {
            return SRPDO.UpdateRecord(_Project_ID, _ProjectTitle, _ProjectDescription, _Modified_By_ID, _Modified_By_Date, isactive);
        }
        public Result GetAllListRecords(int _strRecord, int _maxRecord, string ProjectTitle)
        {
            return SRPDO.GetAllListRecords(_strRecord, _maxRecord,ProjectTitle);
        }
        public Result GetRFQProjectData(int _Project_ID)
        {
            return SRPDO.GetRFQProjectData(_Project_ID);
        }
    }
}
