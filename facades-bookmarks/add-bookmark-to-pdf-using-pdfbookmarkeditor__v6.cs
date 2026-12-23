// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Demonstrates loading an existing PDF, creating a bookmark titled "Editor Bookmark" on page 7, and
// saving the updated document using Aspose.Pdf's PdfBookmarkEditor facade.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor is the correct facade for bookmark operations.
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the existing PDF document.
            bookmarkEditor.BindPdf(inputPath);

            // Add a bookmark titled "Editor Bookmark" on page 7 (1‑based indexing).
            bookmarkEditor.CreateBookmarkOfPage("Editor Bookmark", 7);

            // Save the modified PDF.
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
