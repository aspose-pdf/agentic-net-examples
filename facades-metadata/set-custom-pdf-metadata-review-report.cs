// Set Custom PDF Metadata and Generate Review Report
//
// Demonstrates how to load a PDF with PdfFileInfo, add a custom metadata entry, retrieve it, and
// write the value to a text report.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string reportPath = "ReviewReport.txt";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF file information (no full Document load required)
        PdfFileInfo pdfInfo = new PdfFileInfo(inputPdf);

        // Set custom metadata entry
        pdfInfo.SetMetaInfo("ReviewedBy", "Alice");

        // Retrieve the metadata value we just set
        string reviewer = pdfInfo.GetMetaInfo("ReviewedBy") ?? string.Empty;

        // Write the review information to a text report
        string reportContent = $"ReviewedBy: {reviewer}";
        File.WriteAllText(reportPath, reportContent);

        Console.WriteLine($"Review report generated at '{reportPath}'.");
    }
}