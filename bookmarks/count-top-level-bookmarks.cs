// Count Top-Level Bookmarks in a PDF
//
// Loads a PDF file, retrieves the number of top‑level bookmarks (outlines), and writes the count to
// a text file while leaving the PDF unchanged.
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
        const string countPath = "count.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(pdfPath))
        {
            // The Outlines collection holds the top‑level bookmarks
            int topLevelBookmarkCount = doc.Outlines.Count;

            // Write the count to a text file
            File.WriteAllText(countPath, topLevelBookmarkCount.ToString());
        }

        Console.WriteLine($"Top‑level bookmark count written to '{countPath}'.");
    }
}