namespace Examples.Core.Arj;

using System.IO;
using Aspose.Zip.Arj;

public class DecompressArjToFolder
{
    public static void Run()
    {
        string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

        //ExStart: DecompressArjArchive
        using (FileStream fs = File.OpenRead(dataDir + "archive.arj"))
        {
            using (var archive = new ArjArchive(fs))
            {
                archive.ExtractToDirectory(dataDir + "DecompressArj_out");
            }
        }
        //ExEnd: DecompressArjArchive
    }
}
