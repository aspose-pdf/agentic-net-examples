// Add Bookmarks to PDF Pages with PdfBookmarkEditor
//
// Demonstrates loading a PDF, creating bookmarks for pages 2‑4 with custom titles, and saving the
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
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfBookmarkEditor does not implement IDisposable, so we instantiate it directly.
            var bookmarkEditor = new PdfBookmarkEditor();

            // Bind the source PDF.
            bookmarkEditor.BindPdf(inputPath);

            // Create bookmarks for pages 2, 3, and 4 with the required titles.
            bookmarkEditor.CreateBookmarkOfPage("Section A", 2);
            bookmarkEditor.CreateBookmarkOfPage("Section B", 3);
            bookmarkEditor.CreateBookmarkOfPage("Section C", 4);

            // Save the modified PDF with the new bookmarks.
            bookmarkEditor.Save(outputPath);
            bookmarkEditor.Close();

            Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
