// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, adding a bookmark titled "Postscript" on page
// 20, and saving the updated document.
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

        // PdfBookmarkEditor does not implement IDisposable, a plain instance is sufficient.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the existing PDF document.
        bookmarkEditor.BindPdf(inputPath);

        // Add a bookmark titled "Postscript" that points to page 20.
        // The correct method on PdfBookmarkEditor is CreateBookmarkOfPage.
        bookmarkEditor.CreateBookmarkOfPage("Postscript", 20);

        // Save the modified PDF with the new bookmark.
        bookmarkEditor.Save(outputPath);

        // Optional: release resources held by the editor.
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
