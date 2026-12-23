// Add Bookmark to PDF Page with PdfBookmarkEditor
//
// Demonstrates how to load a PDF, create a bookmark titled "Methodology" on page 20, and save the
// updated document using Aspose.Pdf.Facades.PdfBookmarkEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so we instantiate and close manually.
        var bookmarkEditor = new PdfBookmarkEditor();
        bookmarkEditor.BindPdf(inputPath);

        // Create a bookmark titled "Methodology" that points to page 20 (1‑based indexing).
        // The facade Bookmark uses the PageNumber property, and the editor creates it via CreateBookmarkOfPage.
        bookmarkEditor.CreateBookmarkOfPage("Methodology", 20);

        // Save the updated PDF and release resources.
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
