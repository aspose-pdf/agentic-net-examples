// Count Child Bookmarks Under a Specific Outline
//
// Loads a PDF, locates the bookmark titled "Chapter One", counts its child bookmarks, and writes
// the count to a text file without modifying the PDF.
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
        const string outputPath = "childcount.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF without modifying it
        using (Document doc = new Document(pdfPath))
        {
            // Locate the bookmark titled "Chapter One"
            OutlineItemCollection chapterOne = null;
            foreach (OutlineItemCollection item in doc.Outlines)
            {
                if (string.Equals(item.Title, "Chapter One", StringComparison.OrdinalIgnoreCase))
                {
                    chapterOne = item;
                    break;
                }
            }

            // Determine the number of child bookmarks
            int childCount = chapterOne?.Count ?? 0;

            // Write the count to a text file
            File.WriteAllText(outputPath, childCount.ToString());
        }

        Console.WriteLine($"Child bookmark count written to {outputPath}");
    }
}
