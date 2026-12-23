// Add Bookmark to PDF Page Using PdfBookmarkEditor
//
// Demonstrates how to load a PDF with PdfBookmarkEditor, create a bookmark titled "Conclusion" on
// page 20, and save the updated document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Error: File not found – {inputPath}");
            return;
        }

        try
        {
            // PdfBookmarkEditor does not implement IDisposable, so we instantiate it directly.
            var bookmarkEditor = new PdfBookmarkEditor();

            // Load the PDF document.
            bookmarkEditor.BindPdf(inputPath);

            // Add a bookmark titled "Conclusion" that points to page 20.
            // The correct method is CreateBookmarkOfPage (not AddBookmark).
            bookmarkEditor.CreateBookmarkOfPage("Conclusion", 20);

            // Save the updated PDF.
            bookmarkEditor.Save(outputPath);
            bookmarkEditor.Close();

            Console.WriteLine($"Bookmark added and PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
