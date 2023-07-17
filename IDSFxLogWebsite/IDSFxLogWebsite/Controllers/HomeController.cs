using System.Diagnostics;
using System.Text;
using IDSFxLogWebsite.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IDSFxLogWebsite.Controllers
{

    [Authorize(Roles ="Admin,Developer")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        
        public IActionResult Index()
        {
            StringBuilder log = new StringBuilder();
            foreach (var filepath in System.IO.Directory.GetFiles("D:\\Logs"))
            {
                var file = System.IO.File.ReadAllText(filepath);
                file = file.Replace("\n","<br>");
                log.AppendLine(file);


            }
            ViewBag.ServiceLog = log.ToString();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}