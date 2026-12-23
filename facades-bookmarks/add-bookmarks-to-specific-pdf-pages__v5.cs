// Add Bookmarks to Specific PDF Pages
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating bookmarks for pages 10‑12, and saving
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
        const string inputPath  = "input.pdf";
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor implements IDisposable; wrap it in a using block.
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Load the PDF document.
            bookmarkEditor.BindPdf(inputPath);

            // Create bookmarks for pages 10, 11, and 12.
            // The correct method is CreateBookmarkOfPage (title, pageNumber).
            bookmarkEditor.CreateBookmarkOfPage("Module I",   10);
            bookmarkEditor.CreateBookmarkOfPage("Module II",  11);
            bookmarkEditor.CreateBookmarkOfPage("Module III", 12);

            // Save the PDF with the new bookmarks.
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
