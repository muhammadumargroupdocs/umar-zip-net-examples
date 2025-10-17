using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System;

await Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration((ctx, cfg) => cfg.AddJsonFile("appsettings.json", optional:true, reloadOnChange:true))
    .ConfigureServices((ctx, services) =>
    {
        // Register the demo runner as a hosted service
        services.AddHostedService<DemoRunner>();
    })
    .ConfigureLogging(logging =>
    {
        logging.ClearProviders();
        logging.AddConsole();
        logging.SetMinimumLevel(LogLevel.Information);
    })
    .RunConsoleAsync();

/// <summary>
/// Simple IHostedService that parses the first command‑line argument
/// (e.g. "Conversion", "Chart", "Formula", "Style") and invokes the
/// corresponding static Run method in the Core library.
/// </summary>
public sealed class DemoRunner : IHostedService
{
    private readonly ILogger<DemoRunner> _log;
    private readonly IHostApplicationLifetime _appLifetime;

    public DemoRunner(ILogger<DemoRunner> log, IHostApplicationLifetime appLifetime)
    {
        _log = log;
        _appLifetime = appLifetime;
    }

    public Task StartAsync(CancellationToken ct)
    {
        // Run on a background thread so the host can start first
        Task.Run(RunDemoAsync, ct);
        return Task.CompletedTask;
    }

    private async Task RunDemoAsync()
    {
        // ------------------------------------------------------------------
        // 1️⃣  Determine which example the user wants to execute
        // ------------------------------------------------------------------
        var args = Environment.GetCommandLineArgs();
        // args[0] = path to dotnet, args[1] = path to dll, args[2] = our argument
        var feature = args.Length > 2 ? args[2] : string.Empty;

        if (string.IsNullOrWhiteSpace(feature))
        {
            Console.WriteLine("🔎  Available demos: ${FEATURES[*]}");
            Console.WriteLine("   Usage: dotnet run --project Examples.Console -- <FeatureName>");
            _appLifetime.StopApplication();
            return;
        }

        // ------------------------------------------------------------------
        // 2️⃣  Dispatch to the correct static class in the Core library
        // ------------------------------------------------------------------
        try
        {
            switch (feature.Trim().ToLowerInvariant())
            {
                case "cancelwithtoken":
                    Examples.Core.CancelWithToken.CancelArjExtraction.Run();
                    Examples.Core.CancelWithToken.CancelArjExtractionTask.Run();
                    Examples.Core.CancelWithToken.CancelBzip2Extraction.Run();
                    Examples.Core.CancelWithToken.CancelBzip2ExtractionTask.Run();
                    Examples.Core.CancelWithToken.CancelCabExtraction.Run();
                    Examples.Core.CancelWithToken.CancelCabExtractionTask.Run();
                    Examples.Core.CancelWithToken.CancelGzipExtraction.Run();
                    Examples.Core.CancelWithToken.CancelGzipExtractionTask.Run();
                    Examples.Core.CancelWithToken.CancelIsoExtraction.Run();
                    Examples.Core.CancelWithToken.CancelIsoExtractionTask.Run();
                    Examples.Core.CancelWithToken.CancelLhaExtraction.Run();
                    Examples.Core.CancelWithToken.CancelLhaExtractionTask.Run();
                    Examples.Core.CancelWithToken.CancelLz4Extraction.Run();
                    Examples.Core.CancelWithToken.CancelLz4ExtractionTask.Run();
                    Examples.Core.CancelWithToken.CancelLzipExtracton.Run();
                    Examples.Core.CancelWithToken.CancelRarExtraction.Run();
                    Examples.Core.CancelWithToken.CancelRarExtractionTask.Run();
                    Examples.Core.CancelWithToken.CancelSevenZipExtraction.Run();
                    Examples.Core.CancelWithToken.CancelSevenZipExtractionTask.Run();
                    Examples.Core.CancelWithToken.CancelWimExtraction.Run();
                    Examples.Core.CancelWithToken.CancelWimExtractionTask.Run();
                    Examples.Core.CancelWithToken.CancelXarExtraction.Run();
                    Examples.Core.CancelWithToken.CancelXarExtractionTask.Run();
                    Examples.Core.CancelWithToken.CancelXzExtraction.Run();
                    Examples.Core.CancelWithToken.CancelXzExtractionTask.Run();
                    Examples.Core.CancelWithToken.CancelZipExtraction.Run();
                    Examples.Core.CancelWithToken.CancelZipExtractionTask.Run();
                    Examples.Core.CancelWithToken.CancelZStandardExtraction.Run();
                    Examples.Core.CancelWithToken.CancelZStandardExtractionTask.Run();
                    break;

                case "compressinganddecompressingfiles":
                    Examples.Core.CompressingAndDecompressingFiles.CompressFilesByFileInfo.Run();
                    Examples.Core.CompressingAndDecompressingFiles.CompressionSettings.Run();
                    Examples.Core.CompressingAndDecompressingFiles.CompressMultipleFiles.Run();
                    Examples.Core.CompressingAndDecompressingFiles.CompressSingleFile.Run();
                    Examples.Core.CompressingAndDecompressingFiles.DecompressMultipleFiles.Run();
                    Examples.Core.CompressingAndDecompressingFiles.DecompressSingleFile.Run();
                    Examples.Core.CompressingAndDecompressingFiles.DecompressStoredFile.Run();
                    Examples.Core.CompressingAndDecompressingFiles.ModifyingZipFile.Run();
                    Examples.Core.CompressingAndDecompressingFiles.StoreMultipleFilesWithoutCompression.Run();
                    Examples.Core.CompressingAndDecompressingFiles.UsingParallelismToCompressFiles.Run();
                    break;

                case "compressinganddecompressingfolders":
                    Examples.Core.CompressingAndDecompressingFolders.CompressDirectory.Run();
                    Examples.Core.CompressingAndDecompressingFolders.DecompressFolder.Run();
                    Examples.Core.CompressingAndDecompressingFolders.ExtractArchiveWithEntriesHavingDifferentPasswords.Run();
                    break;

                case "compresstotarxx":
                    Examples.Core.CompressToTarXX.CompressToTarBz2.Run();
                    Examples.Core.CompressToTarXX.CompressToTarGz.Run();
                    Examples.Core.CompressToTarXX.CompressToTarLz.Run();
                    Examples.Core.CompressToTarXX.CompressToTarLz4.Run();
                    Examples.Core.CompressToTarXX.CompressToTarXz.Run();
                    Examples.Core.CompressToTarXX.CompressToTarZ.Run();
                    Examples.Core.CompressToTarXX.CompressToTarZstd.Run();
                    break;

                case "eventhandling":
                    Examples.Core.EventHandling.CompressionProgressReport.Run();
                    Examples.Core.EventHandling.ExtractionProgressReport.Run();
                    break;

                case "formatdetection":
                    Examples.Core.FormatDetection.DetectFormat.Run();
                    Examples.Core.FormatDetection.ExtractDetecting.Run();
                    break;

                case "rarextraction":
                    Examples.Core.RarExtraction.DecompressRarArchive.Run();
                    Examples.Core.RarExtraction.DecompressRarEntry.Run();
                    Examples.Core.RarExtraction.DecryptRarArchive.Run();
                    break;

                case "workingwitharj":
                    Examples.Core.Arj.DecompressArjToFolder.Run();
                    break;

                case "workingwithbzip2":
                    Examples.Core.Bzip2.CompressBzip2File.Run();
                    Examples.Core.Bzip2.DecompressBzip2File.Run();
                    break;

                case "workingwithcab":
                    Examples.Core.Cab.DecompressCabToFolder.Run();
                    break;

                case "workingwithcpio":
                    Examples.Core.Cpio.CompressCpioFile.Run();
                    Examples.Core.CompressToTarXX.CompressToCpioBz2.Run();
                    Examples.Core.CompressToTarXX.CompressToCpioGz.Run();
                    Examples.Core.CompressToTarXX.CompressToCpioLz.Run();
                    Examples.Core.CompressToTarXX.CompressToCpioXz.Run();
                    Examples.Core.CompressToTarXX.CompressToCpioZ.Run();
                    break;

                case "workingwithgzip":
                    Examples.Core.GZip.CompressFile.Run();
                    Examples.Core.GZip.ExtractToMemoryStream.Run();
                    Examples.Core.GZip.OpenGZipArchive.Run();
                    Examples.Core.GZip.SaveToStream.Run();
                    break;

                case "workingwithiso":
                    Examples.Core.Iso.CompressToIso.Run();
                    Examples.Core.Iso.DecompressIsoToFolder.Run();
                    break;

                case "workingwithlha":
                    Examples.Core.Lha.DecompressLhaToFolder.Run();
                    break;

                case "workingwithlz4":
                    Examples.Core.Lzma.CompressToLz4.Run();
                    Examples.Core.Lzma.DecompressFromLz4.Run();
                    break;

                case "workingwithlzarchives":
                    Examples.Core.LzArchives.CompressLzFile.Run();
                    Examples.Core.LzArchives.DecompressLzFile.Run();
                    break;

                case "workingwithlzip":
                    Examples.Core.Lzip.CompressLzipFile.Run();
                    Examples.Core.Lzip.DecompressLzipFile.Run();
                    break;

                case "workingwithlzma":
                    Examples.Core.Lzma.CompressToLzma.Run();
                    Examples.Core.Lzma.DecompressFromLzma.Run();
                    break;

                case "workingwithpasswordprotectedarchives":
                    Examples.Core.PasswordProtectedArchives.CompressFilesWithIndividualPasswords.Run();
                    Examples.Core.PasswordProtectedArchives.CompressMultipleFilesWithTraditionalEncryption.Run();
                    Examples.Core.PasswordProtectedArchives.DecompressAESEncryptedFile.Run();
                    Examples.Core.PasswordProtectedArchives.DecompressAESEncryptedStoredFile.Run();
                    Examples.Core.PasswordProtectedArchives.DecompressCompressedFolderToDirectory.Run();
                    Examples.Core.PasswordProtectedArchives.DecompressTraditionallyPasswordProtectedFile.Run();
                    Examples.Core.PasswordProtectedArchives.PasswordProtectDirectory.Run();
                    Examples.Core.PasswordProtectedArchives.PasswordProtectWithAES.Run();
                    Examples.Core.PasswordProtectedArchives.PasswordPrtoectArchiveWithTraditionalPassword.Run();
                    Examples.Core.PasswordProtectedArchives.StoreMutlipleFilesWithoutCompressionWithPassword.Run();
                    break;

                case "workingwithsevenzip":
                    Examples.Core.SevenZip.AESEncryptionSettings.Run();
                    Examples.Core.SevenZip.ArchiveWithEncryptedEntry.Run();
                    Examples.Core.SevenZip.CreateSevenZipEntries.Run();
                    Examples.Core.SevenZip.CreateSevenZipEntry.Run();
                    Examples.Core.SevenZip.EntriesWithDifferentPasswords.Run();
                    Examples.Core.SevenZip.SevenZipWithVariousCompressionMethods.Run();
                    break;

                case "workingwithwim":
                    Examples.Core.Wim.DecompressWimToFolder.Run();
                    break;

                case "workingwithxar":
                    Examples.Core.Xar.DecompressXarToFolder.Run();
                    break;

                case "workingwithxzarchives":
                    Examples.Core.XzArchives.CompressXzFile.Run();
                    Examples.Core.XzArchives.DecompressXzFile.Run();
                    break;

                case "workingwithzarchives":
                    Examples.Core.ZArchives.CompressZFile.Run();
                    Examples.Core.ZArchives.DecompressZFile.Run();
                    break;

                case "workingwithzstandard":
                    Examples.Core.Zstandard.CompressZStandardFile.Run();
                    Examples.Core.Zstandard.DecompressZStandardFile.Run();
                    break;

                default:
                    Console.WriteLine($"❓ Unknown demo");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"🚨  Demo failed: {ex.Message}");
        }
        finally
        {
            // Give the console a moment to flush before the host stops
            await Task.Delay(500);
            _appLifetime.StopApplication();
        }
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
}
