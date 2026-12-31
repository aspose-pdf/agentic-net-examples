// Decrypt Encrypted PDF and Save to Folder
//
// Shows how to detect if a PDF is encrypted, decrypt it using the owner password with
// Aspose.Pdf.Facades, and write the decrypted file to a new directory.
//
// Aspose.PDF for .NET 26.12.0 example (Facades decryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "encrypted.pdf";
        const string password = "user123"; // owner password
        const string outputDir = "Decrypted";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, Path.GetFileName(inputPath));

        // Determine encryption status via PdfFileInfo
        var fileInfo = new PdfFileInfo(inputPath);
        if (fileInfo.IsEncrypted)
        {
            // Decrypt using PdfFileSecurity (owner password only)
            using var security = new PdfFileSecurity();
            security.BindPdf(inputPath);
            security.DecryptFile(password);
            security.Save(outputPath);
            Console.WriteLine($"Decrypted PDF saved to '{outputPath}'.");
        }
        else
        {
            // Not encrypted – just copy the file
            File.Copy(inputPath, outputPath, true);
            Console.WriteLine($"File was not encrypted. Copied to '{outputPath}'.");
        }
    }
}