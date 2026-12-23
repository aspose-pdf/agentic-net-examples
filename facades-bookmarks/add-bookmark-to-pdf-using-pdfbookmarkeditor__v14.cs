// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Shows how to load a PDF, bind it with PdfBookmarkEditor, create a bookmark titled "Editor
// Reference" on page 13, and save the modified document.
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

        // Use PdfBookmarkEditor (the correct facade for bookmark operations).
        using (var bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the source PDF.
            bookmarkEditor.BindPdf(inputPath);

            // Add a bookmark titled "Editor Reference" on page 13 (1‑based indexing).
            bookmarkEditor.CreateBookmarkOfPage("Editor Reference", 13);

            // Save the modified PDF.
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
