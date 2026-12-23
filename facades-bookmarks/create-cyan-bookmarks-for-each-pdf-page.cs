// Create Cyan Bookmarks for All PDF Pages
//
// Shows how to use PdfBookmarkEditor to add regular cyan‑colored bookmarks for each page of a PDF
// and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Determine the number of pages in the source PDF.
        int pageCount;
        using (Document doc = new Document(inputPath))
        {
            pageCount = doc.Pages.Count;
        }

        // Create cyan‑colored regular bookmarks for each page using PdfBookmarkEditor.
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            editor.BindPdf(inputPath);

            for (int i = 1; i <= pageCount; i++)
            {
                Bookmark bm = new Bookmark
                {
                    Title = $"Page {i}",
                    PageNumber = i,
                    TitleColor = System.Drawing.Color.Cyan, // System.Drawing.Color is required
                    BoldFlag = false,
                    ItalicFlag = false,
                    Open = true // optional – makes the bookmark expanded when opened
                };

                // Create a single bookmark (CreateBookmarks accepts a single Bookmark instance).
                editor.CreateBookmarks(bm);
            }

            editor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
