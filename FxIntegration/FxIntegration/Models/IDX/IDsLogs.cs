using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FxIntegration.Models.DB;

namespace FxIntegration.Models.IDX
{
	internal class IDsLogs
	{
        public int Id { get; set; }
        public DateTime LogDate { get; set; }
        public int StatusCode { get; set; }
        public string RequestBody { get; set; }
        public string ResponseMessage { get; set; } 
        public DateTime LastProcess { get; set; } 
        public int FailureAttempt { get; set; }
        public bool IsDirty { get; set; }


    }
}
