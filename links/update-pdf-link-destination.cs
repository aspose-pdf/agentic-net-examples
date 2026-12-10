// Update PDF Link Destination to Another Page
//
// Shows how to locate a LinkAnnotation in a PDF, replace its action with a GoToAction that points
// to a different page, and save the updated document.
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
        const string outputPath = "updated_links.pdf";
        const int newPage = 3; // target page number (1‑based)

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            bool linkUpdated = false;

            // Iterate through all pages (1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Look for LinkAnnotation objects on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    if (annotation is LinkAnnotation link)
                    {
                        // Create a GoToAction that points directly to the desired page
                        // Use the constructor that accepts a Page object (newPage is 1‑based)
                        GoToAction goTo = new GoToAction(doc.Pages[newPage]);

                        // Assign the new action to the link
                        link.Action = goTo;
                        linkUpdated = true;

                        // If you only need to update the first link, break out
                        break;
                    }
                }

                if (linkUpdated) break;
            }

            if (!linkUpdated)
                Console.WriteLine("No LinkAnnotation found to update.");

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with updated link destination to page {newPage}: {outputPath}");
    }
}
