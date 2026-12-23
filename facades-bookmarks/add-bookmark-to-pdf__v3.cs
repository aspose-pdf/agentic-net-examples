// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Demonstrates how to bind an existing PDF, create a bookmark titled "Editor Reference" on page 14
// with PdfBookmarkEditor, and save the modified document.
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

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfContentEditor does not support bookmark creation. Use PdfBookmarkEditor instead.
        using (var bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the existing PDF document
            bookmarkEditor.BindPdf(inputPath);

            // Create a bookmark titled "Editor Reference" that points to page 14 (pages are 1‑based)
            bookmarkEditor.CreateBookmarkOfPage("Editor Reference", 14);

            // Save the modified PDF
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
