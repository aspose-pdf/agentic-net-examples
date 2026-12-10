// Extract PDF Title and Keywords with Aspose.Pdf
//
// Demonstrates how to load a PDF using Aspose.Pdf.Facades.PdfFileInfo, read the document's Title
// and Keywords metadata, and export them to a text report.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string reportPath   = "MetadataReport.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Error: File not found – {inputPdfPath}");
            return;
        }

        try
        {
            // Load PDF metadata using PdfFileInfo from Aspose.Pdf.Facades
            PdfFileInfo pdfInfo = new PdfFileInfo(inputPdfPath);

            // Read Title and Keywords from the document info
            string title    = pdfInfo.Title ?? string.Empty;
            string keywords = pdfInfo.Keywords ?? string.Empty;

            // Prepare report content
            string report = $"Title   : {title}{Environment.NewLine}" +
                            $"Keywords: {keywords}{Environment.NewLine}";

            // Write the report to a text file
            File.WriteAllText(reportPath, report);

            Console.WriteLine($"Metadata report generated at '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}