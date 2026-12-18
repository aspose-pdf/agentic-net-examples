// Count PDF Bookmarks and Save Total
//
// Loads a PDF, recursively counts all bookmarks (outlines) and writes the total number to a text
// file while leaving the PDF unchanged.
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
        const string outputPath = "total_bookmarks.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(pdfPath))
        {
            // The document's root outlines are stored in the OutlineCollection.
            // Count them recursively because bookmarks can have child items.
            int totalBookmarks = CountBookmarks(doc.Outlines);
            
            // Write the count to a text file.
            File.WriteAllText(outputPath, totalBookmarks.ToString());
        }

        Console.WriteLine($"Total bookmarks written to '{outputPath}'.");
    }

    // Recursively counts all OutlineItemCollection objects in an OutlineCollection.
    private static int CountBookmarks(OutlineCollection outlines)
    {
        int count = 0;
        foreach (OutlineItemCollection item in outlines)
        {
            count++; // count the current bookmark
            count += CountBookmarks(item); // count its children
        }
        return count;
    }

    // Recursively counts all child OutlineItemCollection objects of a single bookmark.
    private static int CountBookmarks(OutlineItemCollection item)
    {
        int count = 0;
        foreach (OutlineItemCollection child in item)
        {
            count++; // count the child bookmark
            count += CountBookmarks(child); // deeper nesting
        }
        return count;
    }
}
