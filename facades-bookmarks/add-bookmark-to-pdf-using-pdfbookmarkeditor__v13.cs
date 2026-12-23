// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Shows how to load an existing PDF, bind it with PdfBookmarkEditor, create a bookmark titled
// "Editor Note" on page 8, and save the modified document.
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

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor is the correct facade for bookmark operations
        using (var bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the existing PDF document
            bookmarkEditor.BindPdf(inputPath);

            // Create a bookmark titled "Editor Note" on page 8 (1‑based indexing)
            bookmarkEditor.CreateBookmarkOfPage("Editor Note", 8);

            // Save the modified PDF
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
