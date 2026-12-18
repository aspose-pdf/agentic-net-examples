// Extract Child Bookmarks of a Specific Parent Bookmark
//
// Loads a PDF, finds the bookmark titled "Introduction" and writes the titles of its direct child
// bookmarks to a text file without modifying the PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "sample.pdf";
        const string outputPath = "intro_children.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Load the PDF document; using ensures proper disposal
        using (Document doc = new Document(pdfPath))
        {
            // Locate the bookmark titled "Introduction"
            OutlineItemCollection introOutline = FindOutlineByTitle(doc.Outlines, "Introduction");

            // Write child bookmark titles to the output file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                if (introOutline == null)
                {
                    writer.WriteLine("Parent bookmark 'Introduction' not found.");
                }
                else
                {
                    // An OutlineItemCollection is its own collection of children.
                    foreach (OutlineItemCollection child in introOutline)
                    {
                        writer.WriteLine(child.Title);
                    }
                }
            }
        }

        Console.WriteLine($"Child bookmark titles written to '{outputPath}'.");
    }

    // Recursively searches an outline collection (root or any child) for a bookmark with the given title
    static OutlineItemCollection FindOutlineByTitle(IEnumerable<OutlineItemCollection> outlines, string title)
    {
        foreach (OutlineItemCollection item in outlines)
        {
            if (string.Equals(item.Title, title, StringComparison.OrdinalIgnoreCase))
                return item;

            // Recurse into the item's children (the item itself is enumerable)
            OutlineItemCollection found = FindOutlineByTitle(item, title);
            if (found != null)
                return found;
        }
        return null;
    }
}
