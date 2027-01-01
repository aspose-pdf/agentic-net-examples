// Add Custom Metadata to PDF and Generate Report
//
// Loads a PDF with PdfFileInfo, sets a custom metadata entry, saves the updated PDF, and writes the
// metadata value to a text report file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";
        const string outputPdfPath  = "output_with_metadata.pdf";
        const string reportPath     = "ReviewReport.txt";
        const string metaKey        = "ReviewedBy";
        const string metaValue      = "Alice";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        // Load PDF file information using PdfFileInfo (Facades API)
        PdfFileInfo pdfInfo = new PdfFileInfo();
        pdfInfo.BindPdf(inputPdfPath);                     // associate with the source PDF

        // Set custom metadata entry
        pdfInfo.SetMetaInfo(metaKey, metaValue);

        // Save the PDF with the new metadata (creates a new file)
        pdfInfo.Save(outputPdfPath);

        // Retrieve the metadata value to verify and write to a report file
        string retrievedValue = pdfInfo.GetMetaInfo(metaKey) ?? string.Empty;

        try
        {
            File.WriteAllText(reportPath, $"{metaKey}: {retrievedValue}");
            Console.WriteLine($"Metadata '{metaKey}' set to '{retrievedValue}'.");
            Console.WriteLine($"Report written to '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write report: {ex.Message}");
        }
    }
}