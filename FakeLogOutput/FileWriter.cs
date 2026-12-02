using System;
using System.IO;
using System.Text;

namespace FakeLogOutput;

public class FileWriter
{
    private static StreamWriter? _writer;

    public static void Init(string folderName)
    {
        _writer = new StreamWriter(folderName, append:true,new UTF8Encoding(false));
    }

    public static void Log(string message)
    {
        if (_writer == null) { return; }
        
        _writer.WriteLine(message);
        _writer.Flush();
    }

    public static void Close()
    {
        if (_writer != null)
        {
            _writer.Close();
        }
    }
}