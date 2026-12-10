// Check PDF Encryption Status and Save Result
//
// Demonstrates how to load a PDF with Aspose.Pdf.Facades.PdfFileInfo, determine whether it is
// encrypted, and write the boolean result to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "EncryptionFlag.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        bool isEncrypted;
        // PdfFileInfo implements IDisposable; wrap in using for deterministic disposal
        using (PdfFileInfo fileInfo = new PdfFileInfo(pdfPath))
        {
            isEncrypted = fileInfo.IsEncrypted;
        }

        // Write the boolean result to a text file
        File.WriteAllText(outputPath, isEncrypted.ToString());

        Console.WriteLine($"Encryption status ({isEncrypted}) written to '{outputPath}'.");
    }
}