// Check PDF Encryption Status and Create Report
//
// Loads a PDF using Aspose.Pdf.Facades.PdfFileInfo, determines if it is encrypted, and writes the
// result to an EncryptionReport.txt file.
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
        const string reportPath = "EncryptionReport.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load PDF file information using the PdfFileInfo facade
        PdfFileInfo fileInfo = new PdfFileInfo(pdfPath);

        // Check whether the PDF is encrypted
        bool isEncrypted = fileInfo.IsEncrypted;

        // Prepare the report content
        string report = $"File: {Path.GetFileName(pdfPath)}{Environment.NewLine}" +
                        $"Encrypted: {isEncrypted}{Environment.NewLine}";

        // Write the report to a text file
        File.WriteAllText(reportPath, report);

        Console.WriteLine($"Encryption report saved to '{reportPath}'.");
    }
}