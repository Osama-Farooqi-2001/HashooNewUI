using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FxIntegration.Models.DB
{
	internal class SETUP_MONTHLY_CLOSING_MASTER
	{
        public DateTime MonthDate { get; set; }
        public long PropertyId { get; set; }
        public DateTime MonthClosingDate { get; set; }
        public string IsPostedBy { get; set; }
        public int FXProductId { get; set; }
        public int FXPropertyCode { get; set; }
    }
}
