// Expand All PDF Bookmarks
//
// Loads a PDF file, sets the Open property of every bookmark (outline item) to true, and saves the
// modified document as a new PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "sample.pdf";
        const string outputPath = "expanded.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set the Open property of every bookmark (outline item) to true
            SetBookmarksOpen(doc.Outlines);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"All bookmarks expanded and saved to '{outputPath}'.");
    }

    // Recursively traverse any outline collection (root or child) and set Open = true
    static void SetBookmarksOpen(IEnumerable<OutlineItemCollection> collection)
    {
        foreach (OutlineItemCollection item in collection)
        {
            item.Open = true;
            // The item itself is also an IEnumerable of its child outlines
            if (item.Count > 0)
            {
                SetBookmarksOpen(item);
            }
        }
    }
}
