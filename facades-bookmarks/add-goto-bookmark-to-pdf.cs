// Add GoTo Bookmark to PDF Page 9
//
// Shows how to load a PDF with PdfBookmarkEditor, create a GoTo bookmark that points to page 9, and
// save the modified file.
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

        // PdfBookmarkEditor implements IDisposable, so wrap it in a using block.
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            // Bind the existing PDF file.
            editor.BindPdf(inputPath);

            // Create a bookmark that points to page 9 with a GoTo action.
            Bookmark bookmark = new Bookmark
            {
                Title      = "Page 9 Bookmark",
                PageNumber = 9,          // page number (1‑based)
                Action     = "GoTo"    // string action; "GoTo" is the correct value
            };

            // Add the bookmark to the document using the correct surface method.
            editor.CreateBookmarks(bookmark);

            // Save the updated PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
