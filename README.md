# Aspose.Zip for .NET Examples

This repository contains comprehensive examples demonstrating the capabilities of Aspose.Zip for .NET, a powerful library for archive creation, extraction, and compression.

## 🏗️ Project Structure

```
umar-zip-net-examples/
├── AsposeZipExamples.sln
├── Data
├── Examples.Console
│   ├── Examples.Console.csproj
│   ├── Program.cs 
├── Examples.Core
│   ├── Arj
│   │   └── DecompressToFolder.cs
│   ├── Bzip2
│   │   ├── CompressBzip2File.cs
│   │   └── DecompressBzip2File.cs
│   ├── Cab
│   │   └── DecompressToFolder.cs
│   ├── CancelWithToken
│   │   ├── CancelArjExtraction.cs
│   │   ├── CancelArjExtractionTask.cs
│   │   ├── CancelBzip2Extraction.cs
│   │   ├── CancelBzip2ExtractionTask.cs
│   │   ├── CancelCabExtraction.cs
│   │   ├── CancelCabExtractionTask.cs
│   │   ├── CancelGzipExtraction.cs
│   │   ├── CancelGzipExtractionTask.cs
│   │   ├── CancelIsoExtraction.cs
│   │   ├── CancelIsoExtractionTask.cs
│   │   ├── CancelLhaExtraction.cs
│   │   ├── CancelLhaExtractionTask.cs
│   │   ├── CancelLz4Extraction.cs
│   │   ├── CancelLz4ExtractionTask.cs
│   │   ├── CancelLzipExtracton.cs
│   │   ├── CancelRarExtraction.cs
│   │   ├── CancelRarExtractionTask.cs
│   │   ├── CancelSevenZipExtraction.cs
│   │   ├── CancelSevenZipExtractionTask.cs
│   │   ├── CancelWimExtraction.cs
│   │   ├── CancelWimExtractionTask.cs
│   │   ├── CancelXarExtraction.cs
│   │   ├── CancelXarExtractionTask.cs
│   │   ├── CancelXzExtraction.cs
│   │   ├── CancelXzExtractionTask.cs
│   │   ├── CancelZStandardExtraction.cs
│   │   ├── CancelZStandardExtractionTask.cs
│   │   ├── CancelZipExtraction.cs
│   │   └── CancelZipExtractionTask.cs
│   ├── CompressToTarXX
│   │   ├── CompressToTarBz2.cs
│   │   ├── CompressToTarGz.cs
│   │   ├── CompressToTarLz.cs
│   │   ├── CompressToTarLz4.cs
│   │   ├── CompressToTarXz.cs
│   │   ├── CompressToTarZ.cs
│   │   └── CompressToTarZstd.cs
│   ├── CompressingAndDecompressingFiles
│   │   ├── CompressFilesByFileInfo.cs
│   │   ├── CompressMultipleFiles.cs
│   │   ├── CompressSingleFile.cs
│   │   ├── CompressionSettings.cs
│   │   ├── DecompressMultipleFiles.cs
│   │   ├── DecompressSingleFile.cs
│   │   ├── DecompressStoredFile.cs
│   │   ├── ModifyingZipFile.cs
│   │   ├── StoreMultipleFilesWithoutCompression.cs
│   │   └── UsingParallelismToCompressFiles.cs
│   ├── CompressingAndDecompressingFolders
│   │   ├── CompressDirectory.cs
│   │   ├── DecompressFolder.cs
│   │   └── ExtractArchiveWithEntriesHavingDifferentPasswords.cs
│   ├── Cpio
│   │   ├── CompressFile.cs
│   │   ├── CompressToCpioBz2.cs
│   │   ├── CompressToCpioGz.cs
│   │   ├── CompressToCpioLz.cs
│   │   ├── CompressToCpioXz.cs
│   │   └── CompressToCpioZ.cs
│   ├── EventHandling
│   │   ├── CompressionProgressReport.cs
│   │   └── ExtractionProgressReport.cs
│   ├── Examples.Core.csproj
│   ├── FormatDetection
│   │   ├── DetectFormat.cs
│   │   └── ExtractDetecting.cs
│   ├── GZip
│   │   ├── CompressFile.cs
│   │   ├── ExtractToMemoryStream.cs
│   │   ├── OpenGZipArchive.cs
│   │   └── SaveToStream.cs
│   ├── Iso
│   │   ├── CompressToIso.cs
│   │   └── DecompressToFolder.cs
│   ├── Lha
│   │   └── DecompressToFolder.cs
│   ├── Lz4
│   │   ├── CompressToLz4.cs
│   │   └── DecompressFromLz4.cs
│   ├── LzArchives
│   │   ├── CompressFile.cs
│   │   └── DecompressFile.cs
│   ├── Lzip
│   │   ├── CompressLzipFile.cs
│   │   └── DecompressLzipFile.cs
│   ├── Lzma
│   │   ├── CompressToLzma.cs
│   │   └── DecompressFromLzma.cs
│   ├── PasswordProtectedArchives
│   │   ├── CompressFilesWithIndividualPasswords.cs
│   │   ├── CompressMultipleFilesWithTraditionalEncryption.cs
│   │   ├── DecompressAESEncryptedFile.cs
│   │   ├── DecompressAESEncryptedStoredFile.cs
│   │   ├── DecompressCompressedFolderToDirectory.cs
│   │   ├── DecompressTraditionallyPasswordProtectedFile.cs
│   │   ├── PasswordProtectDirectory.cs
│   │   ├── PasswordProtectWithAES.cs
│   │   ├── PasswordPrtoectArchiveWithTraditionalPassword.cs
│   │   └── StoreMutlipleFilesWithoutCompressionWithPassword.cs
│   ├── Properties
│   │   └── AssemblyInfo.cs
│   ├── RarExtraction
│   │   ├── DecompressRarArchive.cs
│   │   ├── DecompressRarEntry.cs
│   │   └── DecryptRarArchive.cs
│   ├── SevenZip
│   │   ├── AESEncryptionSettings.cs
│   │   ├── ArchiveWithEncryptedEntry.cs
│   │   ├── CreateSevenZipEntries.cs
│   │   ├── CreateSevenZipEntry.cs
│   │   ├── EntriesWithDifferentPasswords.cs
│   │   └── SevenZipWithVariousCompressionMethods.cs
│   ├── Wim
│   │   └── DecompressWimToFolder.cs
│   ├── WorkingWithSevenZip
│   │   ├── AESEncryptionSettings.cs
│   │   ├── ArchiveWithEncryptedEntry.cs
│   │   ├── CreateSevenZipEntries.cs
│   │   ├── CreateSevenZipEntry.cs
│   │   ├── EntriesWithDifferentPasswords.cs
│   │   └── SevenZipWithVariousCompressionMethods.cs
│   ├── WorkingWithWim
│   │   └── DecompressWimToFolder.cs
│   ├── WorkingWithXar
│   │   └── DecompressXarToFolder.cs
│   ├── WorkingWithXzArchives
│   │   ├── CompressFile.cs
│   │   └── DecompressFile.cs
│   ├── WorkingWithZArchives
│   │   ├── CompressFile.cs
│   │   └── DecompressFile.cs
│   ├── WorkingWithZstandard
│   │   ├── CompressZstandardFile.cs
│   │   └── DecompressZstandardFile.cs
│   ├── Xar
│   │   └── DecompressXarToFolder.cs
│   ├── XzArchives
│   │   ├── CompressFile.cs
│   │   └── DecompressFile.cs
│   ├── ZArchives
│   │   ├── CompressFile.cs
│   │   └── DecompressFile.cs
│   ├── Zstandard
│   │   ├── CompressZstandardFile.cs
│   │   └── DecompressZstandardFile.cs
└── Examples.Tests
    ├── AESEncryptionSettingsTests.cs
    ├── ArchiveWithEncryptedEntryTests.cs
    ├── AssemblyInfoTests.cs
    ├── CancelArjExtractionTaskTests.cs
    ├── CancelArjExtractionTests.cs
    ├── CancelBzip2ExtractionTaskTests.cs
    ├── CancelBzip2ExtractionTests.cs
    ├── CancelCabExtractionTaskTests.cs
    ├── CancelCabExtractionTests.cs
    ├── CancelGzipExtractionTaskTests.cs
    ├── CancelGzipExtractionTests.cs
    ├── CancelIsoExtractionTaskTests.cs
    ├── CancelIsoExtractionTests.cs
    ├── CancelLhaExtractionTaskTests.cs
    ├── CancelLhaExtractionTests.cs
    ├── CancelLz4ExtractionTaskTests.cs
    ├── CancelLz4ExtractionTests.cs
    ├── CancelLzipExtractonTests.cs
    ├── CancelRarExtractionTaskTests.cs
    ├── CancelRarExtractionTests.cs
    ├── CancelSevenZipExtractionTaskTests.cs
    ├── CancelSevenZipExtractionTests.cs
    ├── CancelWimExtractionTaskTests.cs
    ├── CancelWimExtractionTests.cs
    ├── CancelXarExtractionTaskTests.cs
    ├── CancelXzExtractionTaskTests.cs
    ├── CancelXzExtractionTests.cs
    ├── CancelZStandardExtractionTaskTests.cs
    ├── CancelZStandardExtractionTests.cs
    ├── CancelZipExtractionTaskTests.cs
    ├── CancelZipExtractionTests.cs
    ├── CompressBzip2FileTests.cs
    ├── CompressDirectoryTests.cs
    ├── CompressFileTests.cs
    ├── CompressFilesByFileInfoTests.cs
    ├── CompressFilesWithIndividualPasswordsTests.cs
    ├── CompressLzipFileTests.cs
    ├── CompressMultipleFilesTests.cs
    ├── CompressMultipleFilesWithTraditionalEncryptionTests.cs
    ├── CompressSingleFileTests.cs
    ├── CompressToCpioBz2Tests.cs
    ├── CompressToCpioGzTests.cs
    ├── CompressToCpioLzTests.cs
    ├── CompressToCpioXzTests.cs
    ├── CompressToCpioZTests.cs
    ├── CompressToIsoTests.cs
    ├── CompressToLz4Tests.cs
    ├── CompressToLzmaTests.cs
    ├── CompressToTarBz2Tests.cs
    ├── CompressToTarGzTests.cs
    ├── CompressToTarLz4Tests.cs
    ├── CompressToTarLzTests.cs
    ├── CompressToTarXzTests.cs
    ├── CompressToTarZTests.cs
    ├── CompressToTarZstdTests.cs
    ├── CompressZstandardFileTests.cs
    ├── CompressionProgressReportTests.cs
    ├── CompressionSettingsTests.cs
    ├── CreateSevenZipEntriesTests.cs
    ├── CreateSevenZipEntryTests.cs
    ├── DecompressAESEncryptedFileTests.cs
    ├── DecompressAESEncryptedStoredFileTests.cs
    ├── DecompressCompressedFolderToDirectoryTests.cs
    ├── DecompressFileTests.cs
    ├── DecompressFolderTests.cs
    ├── DecompressFromLz4Tests.cs
    ├── DecompressFromLzmaTests.cs
    ├── DecompressLzipFileTests.cs
    ├── DecompressMultipleFilesTests.cs
    ├── DecompressRarArchiveTests.cs
    ├── DecompressRarEntryTests.cs
    ├── DecompressSingleFileTests.cs
    ├── DecompressStoredFileTests.cs
    ├── DecompressToFolderTests.cs
    ├── DecompressTraditionallyPasswordProtectedFileTests.cs
    ├── DecompressWimToFolderTests.cs
    ├── DecompressXarToFolderTests.cs
    ├── DecompressZstandardFileTests.cs
    ├── DecryptRarArchiveTests.cs
    ├── DetectFormatTests.cs
    ├── EntriesWithDifferentPasswordsTests.cs
    ├── Examples.Core.AssemblyInfoTests.cs
    ├── Examples.Core.GlobalUsings.gTests.cs
    ├── Examples.Tests.csproj
    ├── ExtractArchiveWithEntriesHavingDifferentPasswordsTests.cs
    ├── ExtractDetectingTests.cs
    ├── ExtractToMemoryStreamTests.cs
    ├── ExtractionProgressReportTests.cs
    ├── ModifyingZipFileTests.cs
    ├── OpenGZipArchiveTests.cs
    ├── PasswordProtectDirectoryTests.cs
    ├── PasswordProtectWithAESTests.cs
    ├── PasswordPrtoectArchiveWithTraditionalPasswordTests.cs
    ├── SevenZipWithVariousCompressionMethodsTests.cs
    ├── StoreMultipleFilesWithoutCompressionTests.cs
    ├── StoreMutlipleFilesWithoutCompressionWithPasswordTests.cs
    └── UsingParallelismToCompressFilesTests.cs
```


## 🚀 Quick Start Guide

### Prerequisites

- **.NET 9.0 SDK** (or .NET 8.0+)
- **Visual Studio 2022** (recommended) or **VS Code**
- **Aspose.Zip for .NET license** (see license setup below)

### Clone Repository

```bash
git clone <repository-url>
cd umar-zip-net-examples
```

### License Setup (IMPORTANT)

**The examples require a valid Aspose.Zip license to work properly.** Without a license, you'll run in evaluation mode with limitations.

#### Option A: Simple Setup (Recommended)
```bash
cp /path/to/your/Aspose.Zip.NET.lic .
```

#### Option B: Organized Setup
```bash
cp /path/to/your/license.lic licenses/
```

#### Option C: Configuration File
Update `Examples.Console/appsettings.json`:
```json
{
  "Aspose": {
    "LicensePath": "/full/path/to/your/license.lic"
  }
}
```

#### Option D: Environment Variable
```bash
export ASPOSE_LICENSE_PATH="/path/to/your/license.lic"
```

### Build and Run

```bash
dotnet build aspose-zip-net-examples.sln
cd Examples.Console
dotnet run

# Or run specific examples
dotnet run compression
dotnet run advanced
dotnet run formats
```

## 🔑 License Configuration Details

Automatically detected license file names:
- `Aspose.Zip.NET.lic`
- `Aspose.Zip.lic`
- `Aspose.Total.Product.Family.lic`
- `AsposeZipNet.lic`
- `aspose-zip.lic`
- `license.lic`
- Any `.lic` file

Automatic license search order:
1. Custom path (from config)
2. Environment variable (`ASPOSE_LICENSE_PATH`)
3. Root directory
4. `licenses/` folder
5. Parent directories (`../`, `../../`)
6. User home directory
7. Embedded resources

## 🎯 Example Categories

### 🗜️ Compression Examples
- **CreateZipArchiveExample**: Create a ZIP file from multiple files/folders
- **ExtractZipArchiveExample**: Extract existing ZIP archives safely

### 🔐 Advanced Examples
- **EncryptArchiveExample**: Apply AES encryption or password protection
- **SplitArchiveExample**: Split large ZIPs into multiple smaller parts

### 📦 Format-Specific Examples
- **TarArchiveExample**: Work with TAR and TAR.GZ archives
- **SevenZipExample**: Demonstrate 7z compression/decompression

## 📁 Generated Output Files

After running examples successfully, check `data/outputs/` for generated archives or extracted content.

## 🧪 Running Tests

```bash
dotnet test
cd Examples.Tests
dotnet test --verbosity normal
dotnet test --filter "CompressionTests"
```

## ⚡ Features Demonstrated

- Create, extract, and update ZIP archives
- Password-protected and AES-encrypted archives
- Multi-volume (split) archives
- TAR, 7Z, and GZIP format support
- Add/remove files within archives
- Stream-based operations
- Metadata and comment management
- Advanced compression options



### Dependencies
- **Examples.Core**: Aspose.Zip for .NET (v24.9.0)
- **Examples.Console**: Microsoft.Extensions.Hosting + Configuration
- **Examples.Tests**: xUnit + Moq

### Environment
- .NET 9.0 or .NET 8.0+
- Aspose.Zip for .NET license
- Visual Studio 2022 / VS Code

## 🧭 Troubleshooting

### ❌ No license found
Check:
- License file name and path
- `ASPOSE_LICENSE_PATH` variable
- `appsettings.json` configuration

### ❌ Evaluation mode
Get valid Aspose.Zip license to unlock all features.

### ❌ Build errors
```bash
dotnet restore
dotnet clean
dotnet build
```

### ❌ Wrong directory
Make sure you run from the project directory:
```bash
cd Examples.Console
dotnet run
```

## 📄 License & Distribution

This project demonstrates **Aspose.Zip for .NET** capabilities.

- Valid Aspose.Zip license required for full functionality
- Evaluation mode works with limitations
- Follows Aspose licensing terms

Get License:
- **Trial**: [Free trial](https://www.aspose.com/zip/net/)
- **Purchase**: [Pricing](https://purchase.aspose.com/zip/net)
- **Aspose.Total Suite**: Works with total license

## 🤝 Contributing

1. Fork repository
2. Create feature branch: `git checkout -b feature/new-example`
3. Follow naming conventions
4. Add tests
5. Submit pull request

## 📚 Additional Resources

- [Aspose.Zip for .NET Documentation](https://docs.aspose.com/zip/net/)
- [API Reference](https://reference.aspose.com/zip/net/)
- [Aspose.Zip Forum](https://forum.aspose.com/c/zip)
- [Technical Support](https://helpdesk.aspose.com/)

---

**Built with ❤️ using Aspose.Zip for .NET**

*Last updated: October 2025*
