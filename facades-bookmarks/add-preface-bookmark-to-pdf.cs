// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Demonstrates how to load an existing PDF with PdfBookmarkEditor, create a bookmark titled
// "Preface" on the first page, and save the updated document.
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
        const string outputPath = "output_with_bookmark.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfBookmarkEditor does NOT implement IDisposable, so we instantiate it directly.
            var bookmarkEditor = new PdfBookmarkEditor();

            // Bind the existing PDF.
            bookmarkEditor.BindPdf(inputPath);

            // Add a bookmark titled "Preface" that points to page 1.
            // The correct method is CreateBookmarkOfPage (title, pageNumber).
            bookmarkEditor.CreateBookmarkOfPage("Preface", 1);

            // Save the modified PDF.
            bookmarkEditor.Save(outputPath);

            // Optional: close the editor to release internal resources.
            bookmarkEditor.Close();

            Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
