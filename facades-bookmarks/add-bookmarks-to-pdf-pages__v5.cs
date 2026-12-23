// Add Bookmarks to Specific PDF Pages
//
// Shows how to load a PDF with PdfBookmarkEditor, create bookmarks for pages 16 and 21, and save
// the modified file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf; // for the Bookmark class

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Error: file not found – {inputPath}");
            return;
        }

        try
        {
            // PdfBookmarkEditor does NOT implement IDisposable, so we instantiate it directly.
            PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

            // Load the PDF to be edited.
            bookmarkEditor.BindPdf(inputPath);

            // Create a bookmark for page 16 titled "Overview".
            // The correct method is CreateBookmarkOfPage(string title, int pageNumber).
            bookmarkEditor.CreateBookmarkOfPage("Overview", 16);

            // Create a bookmark for page 21 titled "Summary".
            bookmarkEditor.CreateBookmarkOfPage("Summary", 21);

            // Save the modified PDF.
            bookmarkEditor.Save(outputPath);

            Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
