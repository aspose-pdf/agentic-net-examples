// Add Child Bookmark and Expand It in PDF
//
// Loads a PDF, finds the "Introduction" bookmark, adds a child bookmark named "Note" with a GoTo
// action, sets it to be expanded on open, and saves the result.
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
        const string outputPath = "noteexpanded.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Locate the bookmark titled "Introduction"
            OutlineItemCollection introBookmark = FindBookmarkByTitle(doc.Outlines, "Introduction");

            if (introBookmark != null)
            {
                // Create a child bookmark named "Note"
                OutlineItemCollection noteBookmark = new OutlineItemCollection(doc.Outlines)
                {
                    Title = "Note",
                    Action = new GoToAction(doc.Pages[1]), // link to first page (1‑based index)
                    Open = true // Expanded when the PDF is opened
                };

                // Add the child to the "Introduction" bookmark
                introBookmark.Add(noteBookmark);
            }
            else
            {
                Console.Error.WriteLine("Bookmark 'Introduction' not found.");
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved expanded PDF to '{outputPath}'.");
    }

    // Recursive search for a bookmark with a specific title (root collection)
    static OutlineItemCollection FindBookmarkByTitle(OutlineCollection collection, string title)
    {
        foreach (OutlineItemCollection item in collection)
        {
            if (string.Equals(item.Title, title, StringComparison.OrdinalIgnoreCase))
                return item;

            // Search in the item's children
            OutlineItemCollection found = FindBookmarkByTitle(item, title);
            if (found != null)
                return found;
        }
        return null;
    }

    // Recursive search for a bookmark within a child outline (item acts as its own collection)
    static OutlineItemCollection FindBookmarkByTitle(OutlineItemCollection parent, string title)
    {
        foreach (OutlineItemCollection child in parent)
        {
            if (string.Equals(child.Title, title, StringComparison.OrdinalIgnoreCase))
                return child;

            OutlineItemCollection deeper = FindBookmarkByTitle(child, title);
            if (deeper != null)
                return deeper;
        }
        return null;
    }
}