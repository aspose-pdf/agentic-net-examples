// Count Link Annotations in a PDF
//
// Loads a PDF, iterates through its pages, counts all LinkAnnotation objects, and writes the total
// to a text report.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string reportPath = "link_annotations_report.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        int totalLinks = 0;

        // Load PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate through all pages (1‑based indexing in Aspose.Pdf)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                // Count LinkAnnotation objects on the current page
                foreach (Annotation annot in page.Annotations)
                {
                    if (annot is LinkAnnotation)
                        totalLinks++;
                }
            }
        }

        // Write the count to a simple text report
        try
        {
            File.WriteAllText(reportPath, $"Total LinkAnnotations: {totalLinks}{Environment.NewLine}");
            Console.WriteLine($"Report written to '{reportPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write report: {ex.Message}");
        }
    }
}
