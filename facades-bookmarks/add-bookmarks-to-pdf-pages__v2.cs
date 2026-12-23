// Add Bookmarks to Specific PDF Pages
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating bookmarks for pages 9‑11 with custom
// titles, and saving the updated document.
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

        // PdfBookmarkEditor implements IDisposable, so wrap it in a using block.
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Load the PDF document.
            bookmarkEditor.BindPdf(inputPath);

            // Create bookmarks for pages 9, 10, and 11 with the specified titles.
            bookmarkEditor.CreateBookmarkOfPage("Chapter I",   9);
            bookmarkEditor.CreateBookmarkOfPage("Chapter II", 10);
            bookmarkEditor.CreateBookmarkOfPage("Chapter III",11);

            // Save the modified PDF with the new bookmarks.
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
