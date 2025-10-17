namespace Examples.Core.CancelWithToken;

using System;
using System.Threading;
using Aspose.Zip.Iso;

public class CancelIsoExtraction
{
    public static void Run()
    {
        string dataDir = Path.GetFullPath(@"..\..\..\..\Data", AppDomain.CurrentDomain.BaseDirectory);

        CancellationTokenSource cts = new CancellationTokenSource();
        cts.CancelAfter(500); // Cancel soon
        var loadOptions = new IsoLoadOptions() { CancellationToken = cts.Token };

        using (var archive = new IsoArchive(dataDir + "archive.iso", loadOptions))
        {
            try
            {
                archive.ExtractToDirectory(dataDir + "iso_out");
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Successfully cancelled ISO Archive extraction");
            }
        }
    }
}