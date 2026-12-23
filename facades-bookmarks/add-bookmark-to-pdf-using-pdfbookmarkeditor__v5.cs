// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Shows how to load an existing PDF, create a bookmark titled "Details" on page 15 with
// PdfBookmarkEditor, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // PdfBookmarkEditor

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

        // PdfBookmarkEditor does NOT implement IDisposable in the referenced version.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the existing PDF document.
        bookmarkEditor.BindPdf(inputPath);

        // Create a bookmark titled "Details" that points to page 15.
        // Use the facade method CreateBookmarkOfPage (title, pageNumber).
        bookmarkEditor.CreateBookmarkOfPage("Details", 15);

        // Save the modified PDF.
        bookmarkEditor.Save(outputPath);

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
