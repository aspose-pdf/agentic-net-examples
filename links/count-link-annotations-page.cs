// Count Link Annotations on a Specific PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, select page 2, count the LinkAnnotation objects on that
// page, and write a summary file with the total count.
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
        const string summaryPath = "link_summary.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Wrap Document in a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Ensure the document has at least two pages (page indexing is 1‑based)
                if (doc.Pages.Count < 2)
                {
                    Console.Error.WriteLine("Document contains fewer than 2 pages.");
                    return;
                }

                // Select page 2
                Page page2 = doc.Pages[2];

                // Count LinkAnnotation objects on page 2
                int linkCount = 0;
                foreach (Annotation annot in page2.Annotations)
                {
                    if (annot is LinkAnnotation)
                        linkCount++;
                }

                // Generate a summary text file with the total link count
                string summary = $"Total LinkAnnotations on page 2: {linkCount}";
                File.WriteAllText(summaryPath, summary);
                Console.WriteLine($"Summary written to '{summaryPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}