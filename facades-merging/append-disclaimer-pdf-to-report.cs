// Append Disclaimer PDF to Report
//
// Shows how to load a report PDF and a disclaimer PDF with Aspose.Pdf, append the disclaimer pages
// to the end of the report, and save the combined document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string reportPath      = "report.pdf";
        const string disclaimerPath  = "disclaimer.pdf";
        const string outputPath      = "report_with_disclaimer.pdf";

        // Verify that both source PDFs exist
        if (!File.Exists(reportPath))
        {
            Console.Error.WriteLine($"File not found: {reportPath}");
            return;
        }
        if (!File.Exists(disclaimerPath))
        {
            Console.Error.WriteLine($"File not found: {disclaimerPath}");
            return;
        }

        try
        {
            // Load the main report and the disclaimer PDFs
            using (Document reportDoc = new Document(reportPath))
            using (Document disclaimerDoc = new Document(disclaimerPath))
            {
                // Append the disclaimer pages after the last page of the report.
                // Pages are 1‑based; inserting at Count+1 adds to the end.
                reportDoc.Pages.Insert(reportDoc.Pages.Count + 1, disclaimerDoc.Pages);

                // Save the combined document
                reportDoc.Save(outputPath);
            }

            Console.WriteLine($"Combined PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}