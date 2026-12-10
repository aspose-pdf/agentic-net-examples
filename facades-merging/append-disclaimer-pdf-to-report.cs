// Append Disclaimer PDF to Report
//
// Shows how to load a report PDF and a disclaimer PDF with Aspose.Pdf, append the disclaimer pages
// to the end of the report, and save the merged document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // Document class for PDF manipulation

class Program
{
    static void Main()
    {
        const string reportPath = "report.pdf";
        const string disclaimerPath = "disclaimer.pdf";
        const string outputPath = "report_with_disclaimer.pdf";

        // Verify that the source PDFs exist
        if (!File.Exists(reportPath))
        {
            Console.Error.WriteLine($"Report file not found: {reportPath}");
            return;
        }
        if (!File.Exists(disclaimerPath))
        {
            Console.Error.WriteLine($"Disclaimer file not found: {disclaimerPath}");
            return;
        }

        try
        {
            // Load the main report PDF
            Document reportDoc = new Document(reportPath);
            // Load the disclaimer PDF whose pages will be appended
            Document disclaimerDoc = new Document(disclaimerPath);

            // Append all pages of the disclaimer to the end of the report.
            // Pages.Insert takes the position (1‑based) and a PageCollection to insert.
            // The position after the last page is reportDoc.Pages.Count + 1.
            reportDoc.Pages.Insert(reportDoc.Pages.Count + 1, disclaimerDoc.Pages);

            // Save the combined PDF
            reportDoc.Save(outputPath);

            Console.WriteLine($"Successfully created: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during append operation: {ex.Message}");
        }
    }
}
