using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace FxIntegration
{
	internal static class Program
	{
		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		static void Main()
		{

			FxIntegrateService fxIntegrateService = new FxIntegrateService();
			fxIntegrateService.ProcessMonthEndClosing(Enum.Company.PSL).GetAwaiter().GetResult();
           
            //ServiceBase[] ServicesToRun;
            //ServicesToRun = new ServiceBase[]
            //{
            //	new FxIntegrateService()
            //};
            //ServiceBase.Run(ServicesToRun);
        }
	}
}
