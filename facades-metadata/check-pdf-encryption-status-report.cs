// Check PDF Encryption and Generate Report
//
// Demonstrates using Aspose.Pdf.Facades.PdfFileInfo to determine if a PDF is encrypted and writing
// the result to a text file.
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
        const string reportPath = "EncryptionReport.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        try
        {
            // PdfFileInfo implements IDisposable, so wrap it in a using block
            using (PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf))
            {
                // Check whether the PDF is encrypted
                bool isEncrypted = pdfInfo.IsEncrypted;

                // Prepare the report content
                string reportContent = isEncrypted
                    ? "The PDF is encrypted."
                    : "The PDF is not encrypted.";

                // Write the report to a text file
                File.WriteAllText(reportPath, reportContent);

                Console.WriteLine($"Encryption report saved to '{reportPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}