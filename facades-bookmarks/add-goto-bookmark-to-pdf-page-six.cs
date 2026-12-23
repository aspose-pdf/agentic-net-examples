// Add GoTo Bookmark to PDF Page Six
//
// Shows how to load a PDF with PdfBookmarkEditor, create a GoTo bookmark that points to page 6, and
// save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf; // Bookmark class lives in the core namespace

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string title = "Page Six";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, instantiate directly.
        var editor = new PdfBookmarkEditor();

        // Bind the existing PDF document.
        editor.BindPdf(inputPath);

        // Create a single bookmark.  Action is a string, PageNumber is the target page.
        var bookmark = new Bookmark
        {
            Title = title,
            PageNumber = 6,
            Action = "GoTo"
        };

        // Add the bookmark to the document using the correct method.
        editor.CreateBookmarks(bookmark);

        // Save the modified PDF and release resources.
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
