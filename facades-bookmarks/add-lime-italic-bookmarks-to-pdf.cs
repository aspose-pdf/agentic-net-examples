// Add Lime Colored Italic Bookmarks to All PDF Pages
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a lime‑colored italic bookmark for
// each page, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.Drawing;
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

        // Get the total number of pages – PdfBookmarkEditor does not expose this, use PdfFileInfo
        int pageCount;
        using (var info = new PdfFileInfo(inputPath))
        {
            pageCount = info.NumberOfPages;
        }

        // PdfBookmarkEditor implements IDisposable – wrap it in a using block
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            // Bind the existing PDF file
            editor.BindPdf(inputPath);

            // Create a lime‑colored italic bookmark for each page
            for (int i = 1; i <= pageCount; i++)
            {
                var bm = new Bookmark
                {
                    Title = $"Page {i}",
                    PageNumber = i,
                    TitleColor = Color.Lime,
                    ItalicFlag = true,
                    BoldFlag = false
                };

                // CreateBookmarks accepts a single Bookmark instance
                editor.CreateBookmarks(bm);
            }

            // Save the PDF with the new bookmarks
            editor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
