// Update PDF Bookmark Title
//
// Loads a PDF file, retrieves the first bookmark, changes its title to "Preface", and saves the
// updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "sample.pdf";
        const string outputPath = "updatedtitle.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure there is at least one bookmark (outline) in the document
            if (doc.Outlines.Count > 0)
            {
                // Retrieve the first bookmark (Aspose.Pdf collections are 1‑based)
                OutlineItemCollection firstBookmark = doc.Outlines[1];
                // Change its title
                firstBookmark.Title = "Preface";
            }
            else
            {
                Console.WriteLine("No bookmarks found in the document.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved as '{outputPath}'.");
    }
}
