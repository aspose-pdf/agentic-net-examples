// Add Custom ReviewDate Metadata to PDF and Generate Report
//
// Demonstrates how to load a PDF with PdfFileInfo, set a custom metadata entry (ReviewDate), save
// the updated PDF, and create a text report containing the stored date.
//
// Aspose.PDF for .NET 26.11.0 example (Facades metadata), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;   // PdfFileInfo is in this namespace
using Aspose.Pdf;          // for PdfFileInfo type (also accessible via Facades)

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string reportPath    = "ReviewDateReport.txt";
        const string metaKey       = "ReviewDate";
        const string metaValue     = "2023-12-01";

        // Verify input file exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load PDF metadata using PdfFileInfo
            PdfFileInfo pdfInfo = new PdfFileInfo(inputPdfPath);

            // Add or update custom metadata entry
            pdfInfo.SetMetaInfo(metaKey, metaValue);

            // Save the PDF with the new metadata
            pdfInfo.Save(outputPdfPath);

            // Retrieve the metadata to confirm and write the report
            string retrievedValue = pdfInfo.GetMetaInfo(metaKey) ?? string.Empty;
            File.WriteAllText(reportPath, $"ReviewDate: {retrievedValue}");

            Console.WriteLine($"Metadata '{metaKey}' set to '{retrievedValue}'.");
            Console.WriteLine($"Updated PDF saved to '{outputPdfPath}'.");
            Console.WriteLine($"Report written to '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}