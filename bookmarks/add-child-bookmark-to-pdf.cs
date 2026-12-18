// Add Child Bookmark to PDF Outline
//
// Demonstrates loading a PDF, locating an existing bookmark, and adding a new child bookmark that
// points to a specific page, then saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // for GoToAction

class Program
{
    static void Main()
    {
        const string inputPath = "sample.pdf";
        const string outputPath = "child1.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Locate the existing bookmark titled "Chapter One"
            OutlineItemCollection chapterOne = FindBookmark(doc.Outlines, "Chapter One");
            if (chapterOne == null)
            {
                Console.Error.WriteLine("Bookmark 'Chapter One' not found.");
                return;
            }

            // Create a new child bookmark under "Chapter One"
            OutlineItemCollection section = new OutlineItemCollection(doc.Outlines)
            {
                Title = "Section 1.1",
                // Destination set to page 6 (Aspose.Pdf uses 1‑based indexing)
                Action = new GoToAction(doc.Pages[6])
            };

            // Attach the child bookmark to the parent
            chapterOne.Add(section);

            // Save the updated PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }

    // Recursively searches an outline collection for a bookmark with the specified title
    static OutlineItemCollection FindBookmark(IEnumerable<OutlineItemCollection> outlines, string title)
    {
        foreach (var item in outlines)
        {
            if (item.Title == title)
                return item;

            var found = FindBookmark(item, title);
            if (found != null)
                return found;
        }
        return null;
    }
}
