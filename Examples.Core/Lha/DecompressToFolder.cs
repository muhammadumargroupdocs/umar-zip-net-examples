namespace Examples.Core.Lha;

using System.IO;
using Aspose.Zip.Lha;

public class DecompressLhaToFolder
{
    public static void Run()
    {
        string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

        //ExStart: DecompressLhaArchive
        using (FileStream fs = File.OpenRead(dataDir + "archive.lha"))
        {
            using (var archive = new LhaArchive(fs))
            {
                archive.ExtractToDirectory(dataDir + "DecompressLha_out");
            }
        }
        //ExEnd: DecompressLhaArchive
    }
}
