// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a bookmark tree, adding a bookmark
// titled "Final Note" on page 12, and saving the updated document.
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
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does NOT implement IDisposable, so no using block.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the existing PDF document.
        bookmarkEditor.BindPdf(inputPath);

        // Create default bookmarks (if the PDF already contains a bookmark tree,
        // this call will preserve them; otherwise it creates an empty root).
        bookmarkEditor.CreateBookmarks();

        // Add a new bookmark titled "Final Note" that points to page 12.
        // Use the correct facade method CreateBookmarkOfPage.
        bookmarkEditor.CreateBookmarkOfPage("Final Note", 12);

        // Save the modified PDF with the new bookmark.
        bookmarkEditor.Save(outputPath);

        // Optional: close the editor to release resources.
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmarks updated and saved to '{outputPath}'.");
    }
}
