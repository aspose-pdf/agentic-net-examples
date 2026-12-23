// Create Magenta Page Bookmarks with PdfBookmarkEditor
//
// Demonstrates loading a PDF, creating a level‑1 magenta colored bookmark for each page using
// PdfBookmarkEditor, and saving the updated PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.Drawing;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Get page count
        int pageCount;
        using (Document doc = new Document(inputPath))
        {
            pageCount = doc.Pages.Count; // 1‑based count
        }

        // Bind the PDF to the bookmark editor
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            editor.BindPdf(inputPath);

            // Create a magenta coloured level‑1 bookmark for each page
            for (int i = 1; i <= pageCount; i++)
            {
                Bookmark bm = new Bookmark
                {
                    Title = $"Page {i}",
                    PageNumber = i,
                    Level = 1,
                    // Fully qualify the colour to avoid ambiguity with Aspose.Pdf.Color
                    TitleColor = System.Drawing.Color.Magenta
                };

                // Add the single bookmark to the document
                editor.CreateBookmarks(bm);
            }

            // Save the updated PDF
            editor.Save(outputPath);
            // editor.Close() is optional because the using statement disposes it
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
