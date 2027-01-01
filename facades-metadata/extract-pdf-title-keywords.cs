// Read PDF Title and Keywords with PdfFileInfo
//
// Demonstrates how to load a PDF using Aspose.Pdf.Facades.PdfFileInfo, retrieve the Title and
// Keywords metadata, and write them to a text report.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string reportPath = "MetadataReport.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Load PDF metadata using PdfFileInfo (Facades API)
            using (PdfFileInfo info = new PdfFileInfo(pdfPath))
            {
                string title = info.Title ?? string.Empty;
                string keywords = info.Keywords ?? string.Empty;

                // Prepare report content
                string report = $"Title: {title}{Environment.NewLine}Keywords: {keywords}";

                // Write report to text file
                File.WriteAllText(reportPath, report);
                Console.WriteLine($"Metadata report saved to '{reportPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
        }
    }
}