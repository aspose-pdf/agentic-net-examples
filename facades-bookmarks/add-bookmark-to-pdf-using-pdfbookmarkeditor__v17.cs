// Add a Bookmark to a PDF using PdfBookmarkEditor
//
// Shows how to load a PDF, create a "Dedication" bookmark on page 1, and save the file using
// Aspose.Pdf.Facades.PdfBookmarkEditor.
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

        // PdfBookmarkEditor implements IDisposable, so wrap it in a using block
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Load (bind) the existing PDF document
            bookmarkEditor.BindPdf(inputPath);

            // Add a bookmark titled "Dedication" that points to page 1 (1‑based indexing)
            // PdfBookmarkEditor does not have AddBookmark; use CreateBookmarkOfPage instead.
            bookmarkEditor.CreateBookmarkOfPage("Dedication", 1);

            // Save the updated PDF with the new bookmark
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
