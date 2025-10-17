namespace Examples.Core.CompressToTarXX;

using Aspose.Zip.Tar;

public class CompressToTarZstd
{
    public static void Run()
    {
        string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

        //ExStart: CompressFile
        using (TarArchive archive = new TarArchive())
        {
            archive.CreateEntry("alice29.txt", dataDir + "alice29.txt");
            archive.CreateEntry("lcet10.txt", dataDir + "lcet10.txt");
            archive.SaveZstandard(dataDir + "archive.tar.zstd");
        }
        //ExEnd: CompressFile

    }

}