using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MCExpiryService
{
    public class Logging
    {
        static string filePath = ConfigurationManager.AppSettings["LogFile"];
        
        public static void Log(string msg, string type)
        { 
            var line = Environment.NewLine + Environment.NewLine;

           
            string CreateFilePath = filePath + "Log" + DateTime.Today.ToString("dd-MM-yyyy") + ".txt";
            if (!File.Exists(CreateFilePath))
            {


                File.Create(CreateFilePath).Dispose();

            }
            using (StreamWriter sw = File.AppendText(CreateFilePath))
            {
                string error = "Log Date:" + " " + DateTime.Now.ToString() + line + "Message :" + " " + msg + line + " Type :" + " " + type + line;
                sw.WriteLine("-----------Log Details" + " " + DateTime.Now.ToString() + "-----------------");
                sw.WriteLine("--------------------***********------------------------");
                sw.WriteLine(line);
                sw.WriteLine(error);
                sw.WriteLine("---------------***********-----------------------------");
                sw.WriteLine(line);
                sw.Flush();
                sw.Close();

            }

        }

    }
}
