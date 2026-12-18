// Add and Update Top-Level Bookmark in PDF
//
// Demonstrates loading a PDF, creating a top‑level bookmark that points to page 1, updating its
// title, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // for destination types if needed (XYZExplicitDestination is in Aspose.Pdf)

class Program
{
    static void Main()
    {
        const string inputPath = "sample.pdf";
        const string outputPath = "dedicationupd.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a top‑level bookmark (OutlineItemCollection) pointing to page 1
            OutlineItemCollection bookmark = new OutlineItemCollection(doc.Outlines)
            {
                Title = "Dedication",
                // Use an explicit XYZ destination (page, left, top, zoom). 0,0 means default position.
                Destination = new XYZExplicitDestination(doc.Pages[1], 0, 0, 1)
            };

            // Add the bookmark to the document's outline collection (root)
            doc.Outlines.Add(bookmark);

            // Update the bookmark's title
            bookmark.Title = "Dedication Updated";

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved updated PDF to '{outputPath}'.");
    }
}
