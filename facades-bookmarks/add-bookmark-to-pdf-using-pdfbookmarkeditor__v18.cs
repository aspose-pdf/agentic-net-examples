// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, adding a bookmark titled "Introduction" on
// page 5, and saving the updated document.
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
        const string outputPath = "output_bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfBookmarkEditor does NOT implement IDisposable, so we use a plain instance.
            PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

            // Bind the existing PDF document.
            bookmarkEditor.BindPdf(inputPath);

            // Create a bookmark titled "Introduction" that points to page 5 (1‑based indexing).
            // The facade provides CreateBookmarkOfPage for this purpose.
            bookmarkEditor.CreateBookmarkOfPage("Introduction", 5);

            // Save the modified PDF.
            bookmarkEditor.Save(outputPath);

            // Close the editor (optional but recommended).
            bookmarkEditor.Close();

            Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
