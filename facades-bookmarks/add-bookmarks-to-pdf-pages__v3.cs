// Add Bookmarks to Specific PDF Pages
//
// Demonstrates using PdfBookmarkEditor to bind a PDF, create bookmarks on pages 15 and 20, and save
// the updated document.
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
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable in older versions, but it can be used in a using block for safety.
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Load the PDF document.
            bookmarkEditor.BindPdf(inputPath);

            // Create bookmarks for the specified pages (1‑based indexing).
            bookmarkEditor.CreateBookmarkOfPage("Summary", 15);
            bookmarkEditor.CreateBookmarkOfPage("Appendix", 20);

            // Save the PDF with the new bookmarks.
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
