// Update PDF Bookmark Destination to Specific Page
//
// Demonstrates loading a PDF, locating a bookmark by its index, changing its destination to page
// 10, and saving the updated document.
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
        const string outputPath = "updateddest.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify that the bookmark at index 2 exists (1‑based indexing)
            if (doc.Outlines.Count < 2)
            {
                Console.Error.WriteLine("Bookmark index 2 does not exist.");
                return;
            }

            // Access the bookmark (OutlineItemCollection) at index 2
            OutlineItemCollection bookmark = doc.Outlines[2];

            // Ensure the document has at least 10 pages
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("Document has fewer than 10 pages.");
                return;
            }

            // Set the bookmark's destination to page 10 (XYZExplicitDestination requires page, x, y, zoom)
            // Using (0,0) as the coordinates and a zoom factor of 1 (100%).
            bookmark.Destination = new XYZExplicitDestination(doc.Pages[10], 0, 0, 1);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Bookmark updated and saved to '{outputPath}'.");
    }
}
