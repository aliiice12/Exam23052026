using System;
using System.IO;
namespace Exam23052026
{
    public class Logger
    {
        private readonly string path ="budget_log.txt";
        public void Log(string message)
        {
            string log =$"{DateTime.Now} : {message}\n";
            File.AppendAllText( path,log);
        }
    }
}
