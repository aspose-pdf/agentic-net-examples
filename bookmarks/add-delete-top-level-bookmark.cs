// Add and Delete a Top-Level PDF Bookmark
//
// Loads a PDF, creates a top‑level bookmark named "Legal" on page 70 with the Open flag set, then
// removes the bookmark and saves the result as a new file.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "sample.pdf";
        const string outputPath = "legaltemp.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify that page 70 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 70)
            {
                Console.Error.WriteLine("Document contains fewer than 70 pages.");
                return;
            }

            // Create a top‑level bookmark titled "Legal"
            OutlineItemCollection bookmark = new OutlineItemCollection(doc.Outlines)
            {
                Title = "Legal",
                Open = true,
                Destination = new XYZExplicitDestination(doc.Pages[70], 0, 0, 1)
            };

            // Add the bookmark to the document's outline collection
            doc.Outlines.Add(bookmark);

            // Delete the bookmark we just added (Delete expects the bookmark title)
            doc.Outlines.Delete("Legal");

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved as '{outputPath}'.");
    }
}
