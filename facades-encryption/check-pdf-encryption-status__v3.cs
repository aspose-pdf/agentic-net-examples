// Check PDF Encryption Status and Generate Summary
//
// The example loads a PDF file, binds it to Aspose.Pdf.Facades.PdfFileInfo, checks whether the
// document is encrypted, and creates a plain‑text summary of the encryption status.
//
// Aspose.PDF for .NET 26.12.0 example (Facades encryption), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string summaryPath = "summary.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Bind the PDF file to PdfFileInfo to access its properties
        PdfFileInfo fileInfo = new PdfFileInfo();
        fileInfo.BindPdf(pdfPath);

        // Check encryption status
        bool isEncrypted = fileInfo.IsEncrypted;

        // Build a plain‑text summary
        string summary = $"File: {Path.GetFileName(pdfPath)}{Environment.NewLine}" +
                         $"Encrypted: {(isEncrypted ? "Yes" : "No")}";

        // Output summary to console
        Console.WriteLine(summary);

        // Optionally write the summary to a text file
        try
        {
            File.WriteAllText(summaryPath, summary);
            Console.WriteLine($"Summary written to {summaryPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write summary: {ex.Message}");
        }
    }
}