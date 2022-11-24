using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FxIntegration.Models.IDX
{
	internal class IdxResponse
    {
		public string Echotoken { get; set; }
		public string TimeStap { get; set; }
		public string ParameterName { get; set; }
		public string PMSCODE { get; set; }
		public string FromDate { get; set; }
		public string ToDate { get; set; }
	}
}
