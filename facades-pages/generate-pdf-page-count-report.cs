// Generate PDF Page Count Report
//
// The example opens a PDF file using Aspose.Pdf.Facades.PdfPageEditor, retrieves the total number
// of pages, and writes the count to a plain‑text report file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string reportPath   = "page_count_report.txt";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        try
        {
            // PdfPageEditor does NOT implement IDisposable, so no using block.
            PdfPageEditor pageEditor = new PdfPageEditor();

            // Load the PDF document.
            pageEditor.BindPdf(inputPdfPath);

            // Get the total page count directly – GetPages returns an int (the count).
            int totalPages = pageEditor.GetPages();

            // Write the count to a plain‑text report.
            File.WriteAllText(reportPath, $"Total pages: {totalPages}");

            Console.WriteLine($"Report saved to '{reportPath}'. Total pages: {totalPages}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
