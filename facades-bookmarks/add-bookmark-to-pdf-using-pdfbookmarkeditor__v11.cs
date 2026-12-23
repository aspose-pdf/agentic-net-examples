// Add a Bookmark to a PDF using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a bookmark titled "Overview" on page
// 4, and saving the updated document.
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

        // Create the bookmark editor (does not implement IDisposable)
        var editor = new PdfBookmarkEditor();

        // Bind the existing PDF file
        editor.BindPdf(inputPath);

        // Define a new bookmark titled "Overview" that points to page 4
        var overview = new Bookmark
        {
            Title = "Overview",
            PageNumber = 4,          // use PageNumber, not DestinationPageNumber
            Action = "GoTo"        // required action string for a page link
        };

        // Add the bookmark to the PDF – use CreateBookmarks which accepts a single Bookmark
        editor.CreateBookmarks(overview);

        // Save the modified PDF
        editor.Save(outputPath);

        // Close the editor (optional but good practice)
        editor.Close();

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
