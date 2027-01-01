// Update PDF Keywords and Log Encryption Status
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileInfo to set the Keywords metadata of a PDF,
// check its encryption status, and write the information to a text report.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string reportFile = "KeywordsEncryptionReport.txt";
        const string newKeywords = "Sample, Aspose, PDF";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF information using PdfFileInfo (Facades API)
        using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf))
        {
            // Set the Keywords metadata
            pdfInfo.Keywords = newKeywords;

            // Save the updated metadata back to the PDF (overwrites original)
            pdfInfo.Save(inputPdf);

            // Check whether the PDF is encrypted
            bool isEncrypted = pdfInfo.IsEncrypted;

            // Build report content
            string reportContent = $"Keywords: {pdfInfo.Keywords}{Environment.NewLine}IsEncrypted: {isEncrypted}";

            // Write the status report to a text file
            File.WriteAllText(reportFile, reportContent);
        }

        Console.WriteLine("Keywords updated and encryption status recorded.");
    }
}