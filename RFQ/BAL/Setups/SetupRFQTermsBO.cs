using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RFQ.DAL.Setups;
using Modules.Common;

namespace RFQ.BAL.Setups
{
    public class SetupRFQTermsBO
    {
        SetupRFQTermsDO SRDO = new SetupRFQTermsDO(Connections.SECURITY);

        public string InsertRecord(string _Terms_Conditions, Boolean _Is_Active, string _Created_By_ID, DateTime _Created_By_Date)
        {
            return SRDO.InsertRecord(_Terms_Conditions, _Is_Active, _Created_By_ID, _Created_By_Date);
        }
        public string UpdateRecord(int RFQ_Term_ID ,string _Terms_Conditions, Boolean _Is_Active, string _Modified_By_ID, DateTime _Modified_By_Date)
        {
            return SRDO.UpdateRecord(RFQ_Term_ID, _Terms_Conditions, _Is_Active, _Modified_By_ID, _Modified_By_Date);
        }
        public Result GetAllRecords()
        {
            return SRDO.GetAllRecords();
        }
    }
}
