using System;
using System.IO;
using System.Text.RegularExpressions;

namespace FakeLogOutput
{
    class Program
    {
        static void Main(string[] args)
        {
            string folderName = "output_log";
            if (!Directory.Exists(folderName))
            {
                Directory.CreateDirectory(folderName);
            }
            string fullPath = Path.GetFullPath(folderName);
            Console.WriteLine("LogOutput Path:"+fullPath);
            
            Console.WriteLine("log line:");
            var input=Console.ReadLine();
            bool isTrue = int.TryParse(input, out int line);
            if (!isTrue)
            {
                Console.WriteLine("日志行数输入错误，请输入整数行数！");
            }
            
            //file Number name file
            int fileNumber = 0;
            string[] logFiles = Directory.GetFileSystemEntries(folderName, "*.log");
            
            foreach (string logPath in logFiles)
            {
                string fileName = Path.GetFileName(logPath);
                Match match = LogSuffixRegex.Match(fileName);
                if (match.Success)
                {
                    string suffix = match.Groups[1].Value;

                    if (string.IsNullOrEmpty(suffix))
                    {
                        fileNumber = Math.Max(fileNumber, 1);
                    }
                    else
                    {
                        string numberString = suffix.Substring(1);
                        fileNumber = Math.Max(fileNumber, int.Parse(numberString));
                    }
                }
            }
            
            string filePath;
            if (fileNumber == 0)
            {
                filePath = Path.Combine(folderName, "output.log");
            }
            else
            {
                filePath = folderName + $"/output_{fileNumber + 1}.log";
            }
            FileWriter.Init(filePath);
            
            DateTime now = DateTime.Now;
            string information = $"#{now:yyyy-MM-dd HH:mm:ss} from:FakeLogOutput, no real meaning.";
            FileWriter.Log(information);
            
            string[] level = {"INFO","WARNING","ERROR"};
            string[] path = {"login","register","blog"};
            int[] status = {100,200,300,400,500};
            for (int i = 0; i < line; i++)
            {
                int randomNumber = Random.Shared.Next(0,3);
                int randomNumber2 = Random.Shared.Next(0,3);
                int randomNumber3 = Random.Shared.Next(0,3);
                int latency = Random.Shared.Next(6,501);
                string ip = $"192.168.1.{Random.Shared.Next(0, 256)}";
                int statusNumber;
                if (randomNumber == 0)
                {
                    statusNumber = randomNumber2;
                }else if (randomNumber == 1)
                {
                    statusNumber = 3;
                }
                else
                {
                    statusNumber = 4;
                }
                
                string message = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "|" + level[randomNumber] + "|" + "/api/v1/" + path[randomNumber3] + "|" + status[statusNumber] + "|" + latency + "|" + ip;
                FileWriter.Log(message);
            }
            
            
            string fullFilePath = Path.GetFullPath(filePath);
            FileWriter.Close();
            Console.WriteLine("output log path: "+fullFilePath);
        }
        private static readonly Regex LogSuffixRegex = new Regex(@"^output(_\d+)?\.log$",RegexOptions.Compiled);
    }
}
//log temple = date:2026-11-29 + time 14:39:43 + level INFO + path "/api/v1/login" + status 200 + latency "45ms" + ip "192.168.1.1"
