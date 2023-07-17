using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using FxIntegration.Models.IDX;

namespace FxIntegration
{
	internal static class Program
	{
		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		static void Main()
		{
			//string content = "{\"status\":-1,\"message\":\"PJV Integration is in process for the date 2023-05-05 by user rabia.ashkar Please try again after some time\",\"response\":{},\"number\":0,\"billNumber\":null,\"outPutData\":null,\"listRecords\":null}";
			//var json = System.Text.Json.JsonSerializer.Deserialize<IdxResponse>(content);
			//Console.WriteLine(json);

			//         FxIntegrateService fxIntegrateService = new FxIntegrateService();
			//fxIntegrateService.ProcessMonthEndClosing(Enum.Company.PSL).GetAwaiter().GetResult();

			ServiceBase[] ServicesToRun;
			ServicesToRun = new ServiceBase[]
			{
				new FxIntegrateService()
			};
			ServiceBase.Run(ServicesToRun);
		}
	}
}
