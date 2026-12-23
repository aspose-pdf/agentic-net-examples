// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Demonstrates loading an existing PDF, creating a bookmark titled "Appendix" on page 10 with
// PdfBookmarkEditor, and saving the modified document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so we use a plain instance.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the existing PDF document.
        bookmarkEditor.BindPdf(inputPath);

        // Create a facade Bookmark for page 10.
        Bookmark bm = new Bookmark
        {
            Title = "Appendix",
            PageNumber = 10,
            Action = "GoTo" // optional, indicates a navigation action
        };

        // Add the bookmark to the document.
        bookmarkEditor.CreateBookmarks(bm);

        // Save the modified PDF.
        bookmarkEditor.Save(outputPath);
        bookmarkEditor.Close();

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
