// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a "Details" bookmark on page 9, and
// saving the updated file.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfBookmarkEditor does NOT implement IDisposable, so we instantiate it directly.
            PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

            // Bind the existing PDF file.
            bookmarkEditor.BindPdf(inputPath);

            // Create a new bookmark titled "Details" that points to page 9.
            // The Bookmark class in Aspose.Pdf.Facades uses Title, PageNumber, and Action (string).
            Bookmark bookmark = new Bookmark
            {
                Title  = "Details",
                PageNumber = 9,
                Action = "GoTo" // string value, not an enum.
            };

            // Add the bookmark to the document using the correct API surface.
            bookmarkEditor.CreateBookmarks(bookmark);

            // Save the modified PDF.
            bookmarkEditor.Save(outputPath);

            Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
