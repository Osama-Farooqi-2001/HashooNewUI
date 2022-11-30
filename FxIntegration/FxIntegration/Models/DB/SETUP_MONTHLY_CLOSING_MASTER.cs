using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FxIntegration.Models.DB
{
	internal class SETUP_MONTHLY_CLOSING_MASTER
	{

		
        public int MonthDay { get; set; }
        public DateTime MonthDate { get; set; }
        public long PropertyId { get; set; }
        public DateTime MonthClosingDate { get; set; }
    }
}
