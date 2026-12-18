// Remove Link Annotations from a Specific PDF Page
//
// Demonstrates how to load a PDF with Aspose.Pdf, locate all LinkAnnotation objects on page 4,
// delete them, and save the cleaned document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 4 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count >= 4)
            {
                Page page = doc.Pages[4];

                // Find all LinkAnnotation objects on page 4
                var linkAnnotations = page.Annotations
                                          .OfType<LinkAnnotation>()
                                          .ToList();

                // Remove each link annotation from the page
                foreach (var link in linkAnnotations)
                {
                    page.Annotations.Delete(link);
                }
            }
            else
            {
                Console.WriteLine("Document has fewer than 4 pages; no annotations removed.");
            }

            // Save the modified PDF (extension determines format; PDF is default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}