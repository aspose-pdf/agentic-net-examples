// Add a Top-Level Bookmark to a PDF using PdfBookmarkEditor
//
// Shows how to load a PDF with PdfBookmarkEditor, create a bookmark titled "Overview" on page 3,
// and save the modified PDF.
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

        // PdfBookmarkEditor implements IDisposable, so wrap it in a using block.
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            // Bind the existing PDF document.
            editor.BindPdf(inputPath);

            // Create a new top‑level bookmark titled "Overview" that points to page 3.
            Bookmark overview = new Bookmark
            {
                Title = "Overview",
                PageNumber = 3,          // Facade Bookmark uses PageNumber (1‑based)
                Action = "GoTo"        // Action is a string for the facade API
            };

            // Add the bookmark to the document using the correct method.
            editor.CreateBookmarks(overview);

            // Save the updated PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Bookmark added and PDF saved to '{outputPath}'.");
    }
}
