// Update PDF Link Annotation to GoTo Page 8
//
// Demonstrates locating a LinkAnnotation in a PDF, assigning a GoToAction that navigates to page 8,
// and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Actions and annotations live here

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "updated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate through all pages (1‑based indexing) to find the first LinkAnnotation
            bool linkUpdated = false;
            for (int pageNum = 1; pageNum <= doc.Pages.Count && !linkUpdated; pageNum++)
            {
                Page page = doc.Pages[pageNum];
                foreach (Annotation annot in page.Annotations)
                {
                    // Identify LinkAnnotation instances
                    if (annot is LinkAnnotation link)
                    {
                        // Create a GoToAction that points to page 8 (1‑based)
                        // The GoToAction constructor accepts a Page object directly.
                        link.Action = new GoToAction(doc.Pages[8]);

                        linkUpdated = true;
                        break; // exit inner foreach
                    }
                }
            }

            if (!linkUpdated)
            {
                Console.WriteLine("No LinkAnnotation found to update.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated link to page 8: {outputPath}");
    }
}
