using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FxIntegration.Models.DB;

namespace FxIntegration.Models.IDX
{
	internal class IdxRequest
	{
 
        public int PRODUCTID { get; set; }
        public int FXPROPERTYCODE { get; set; }
        public string USERID { get; set; }
         
		public List<SP_SETUP_PURCHASE_JV_POSTING_CONSUMPTION_DATA> MESSAGE { get; set; }

	}
}
