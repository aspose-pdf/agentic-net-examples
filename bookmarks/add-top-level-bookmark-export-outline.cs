// Add Bookmark to PDF and Export Outline Hierarchy
//
// The example loads a PDF, creates a top‑level bookmark titled "Abstract" on page 2, saves the
// modified document, and writes the bookmark hierarchy to a text file.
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
        const string outputPdfPath = "sample_bookmarked.pdf";
        const string hierarchyPath = "hierarchy_abstract.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create a top‑level bookmark (outline) pointing to page 2
            // Aspose.Pdf uses 1‑based page indexing
            OutlineItemCollection abstractBookmark = new OutlineItemCollection(doc.Outlines)
            {
                Title = "Abstract",
                // Destination that fits the whole page
                Destination = new FitExplicitDestination(doc.Pages[2]),
                Open = true
            };
            // Add the bookmark to the document's root outline collection
            doc.Outlines.Add(abstractBookmark);

            // Save the modified PDF
            doc.Save(outputPdfPath);

            // Export the bookmark hierarchy to a text file
            using (StreamWriter writer = new StreamWriter(hierarchyPath))
            {
                WriteOutline(writer, doc.Outlines, 0);
            }
        }

        Console.WriteLine($"Bookmark added and hierarchy exported to '{hierarchyPath}'.");
    }

    // Recursive helper to write outline hierarchy with indentation
    static void WriteOutline(StreamWriter writer, IEnumerable<OutlineItemCollection> outlines, int level)
    {
        string indent = new string(' ', level * 2);
        foreach (var item in outlines)
        {
            writer.WriteLine($"{indent}{item.Title}");
            // If the item has child outlines, recurse
            if (item.Count > 0)
            {
                WriteOutline(writer, item, level + 1);
            }
        }
    }
}
