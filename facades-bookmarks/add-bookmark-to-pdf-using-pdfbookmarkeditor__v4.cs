// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a "Summary" bookmark on page 8, and
// saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using System.Drawing;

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

        // PdfBookmarkEditor implements IDisposable, so wrap it in a using block.
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            // Bind the existing PDF document.
            editor.BindPdf(inputPath);

            // Create a new bookmark titled "Summary" that points to page 8.
            // The facade Bookmark has a parameter‑less constructor; set its properties manually.
            Bookmark summary = new Bookmark
            {
                Title = "Summary",
                PageNumber = 8,
                // For a simple page link the Action must be the string "GoTo".
                Action = "GoTo"
            };

            // Add the bookmark to the document using the correct method.
            editor.CreateBookmarks(summary);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
