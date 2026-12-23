// Create Default Page Bookmarks and Add a Custom Bookmark
//
// Loads a PDF, generates default bookmarks for every page, adds an extra bookmark named "Extra" on
// page three, and saves the updated document.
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
        const string outputPath = "output_bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            // Bind the source PDF document
            bookmarkEditor.BindPdf(inputPath);

            // Generate default bookmarks for every page in the document
            // (PdfBookmarkEditor provides CreateBookmarks() for this purpose)
            bookmarkEditor.CreateBookmarks();

            // Add an additional bookmark named "Extra" that points to page 3
            // (use CreateBookmarkOfPage for a single bookmark)
            bookmarkEditor.CreateBookmarkOfPage("Extra", 3);

            // Save the updated PDF with the new bookmarks
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
