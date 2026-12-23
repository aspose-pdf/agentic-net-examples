// Add Bookmarks to Specific PDF Pages
//
// Shows how to load a PDF with PdfBookmarkEditor, create bookmarks for page 1 and page 10, and save
// the modified file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf; // for the Bookmark class

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "bookmarked_output.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, so we manage its lifetime manually
        var bookmarkEditor = new PdfBookmarkEditor();
        try
        {
            // Bind the existing PDF file to the editor
            bookmarkEditor.BindPdf(inputPath);

            // Create a bookmark for page 1 with title "Intro"
            // Using the facade method CreateBookmarkOfPage (preferred) or CreateBookmarks(Bookmark)
            bookmarkEditor.CreateBookmarkOfPage("Intro", 1);

            // Create a bookmark for page 10 with title "Conclusion"
            bookmarkEditor.CreateBookmarkOfPage("Conclusion", 10);

            // Save the modified PDF with the new bookmarks
            bookmarkEditor.Save(outputPath);
        }
        finally
        {
            // Ensure resources are released
            bookmarkEditor.Close();
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
