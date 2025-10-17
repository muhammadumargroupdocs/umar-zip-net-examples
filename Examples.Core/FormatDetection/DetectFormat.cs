namespace Examples.Core.FormatDetection;

using System;
using System.IO;
using Aspose.Zip.ArchiveInfo;

public class DetectFormat
{
    public static void Run()
    {
        string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);
        
        string[] files = Directory.GetFiles(dataDir, "archive.*");
        foreach (string file in files)
        {
            ArchiveInstanceInfo info = ArchiveInstanceInfo.GetArchiveInstanceInfo(file);
            Console.WriteLine($"File {Path.GetFileName(file)}: detected format {info.FormatInfo.Format.ToString()}, class {info.FormatInfo.Class.FullName}" );
        }
    }
}