using System;
using System.IO;
using System.Text;

namespace FakeLogOutput;

public class FileWriter
{
    private static StreamWriter writer;

    public static void Init(string folderName)
    {
        writer = new StreamWriter(folderName, append:true,Encoding.UTF8);
    }

    public static void Log(string message)
    {
        if (writer == null) { return; }
        
        writer.WriteLine(message);
        writer.Flush();
    }

    public static void Close()
    {
        if (writer != null)
        {
            writer.Close();
        }
    }
}