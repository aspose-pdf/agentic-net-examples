// Count Watermark Artifacts per PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, use LINQ to count WatermarkArtifact objects on each
// page, and write a summary report to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string reportPath = "watermark_report.txt";

        // Verify the input PDF exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF with deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // For each page, count WatermarkArtifact objects using LINQ
            var reportLines = doc.Pages
                .Cast<Page>()
                .Select((page, idx) => new
                {
                    PageNumber = idx + 1, // PDF pages are 1‑based
                    WatermarkCount = page.Artifacts
                        .OfType<WatermarkArtifact>()
                        .Count()
                })
                .Select(p => $"Page {p.PageNumber}: {p.WatermarkCount} watermark artifact(s)");

            // Write the summary to a text file
            File.WriteAllLines(reportPath, reportLines);
        }

        Console.WriteLine($"Watermark summary written to '{reportPath}'.");
    }
}
