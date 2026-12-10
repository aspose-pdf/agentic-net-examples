// Update PDF Link Destination to a Different Page
//
// Loads a PDF, finds all link annotations, replaces their action with a GoToAction that points to a
// specified page, and saves the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // GoToAction, LinkAnnotation, etc.

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "updated_links.pdf";
        const int newPageNumber = 5; // target page number (1‑based)

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Validate the requested page number
            if (newPageNumber < 1 || newPageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Invalid target page number: {newPageNumber}");
                return;
            }

            // Iterate through all pages (1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Examine each annotation on the page
                foreach (Annotation annotation in page.Annotations)
                {
                    // We're interested only in LinkAnnotation objects
                    if (annotation is LinkAnnotation link)
                    {
                        // Create a GoToAction that points to the desired page.
                        // The GoToAction constructor that accepts a Page object is the
                        // recommended way to navigate to a specific page.
                        GoToAction goTo = new GoToAction(doc.Pages[newPageNumber]);
                        link.Action = goTo;

                        // If you need to update only the first link, uncomment the line below:
                        // return;
                    }
                }
            }

            // Save the modified PDF (no special SaveOptions needed for PDF output)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
