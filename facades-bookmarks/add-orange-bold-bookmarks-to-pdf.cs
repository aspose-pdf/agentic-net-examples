// Add Orange Bold Bookmarks to Each PDF Page
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating a bold orange bookmark for every
// page, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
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

        // Determine the number of pages (Aspose.Pdf uses 1‑based indexing)
        int pageCount;
        using (Document doc = new Document(inputPath))
        {
            pageCount = doc.Pages.Count;
        }

        // Bind the PDF and add orange bold bookmarks for each page
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            bookmarkEditor.BindPdf(inputPath);

            for (int i = 1; i <= pageCount; i++)
            {
                // Create a Bookmark instance, configure its appearance, then add it
                Bookmark bm = new Bookmark
                {
                    Title = $"Page {i}",
                    PageNumber = i,
                    // TitleColor expects System.Drawing.Color, not Aspose.Pdf.Color
                    TitleColor = System.Drawing.Color.FromArgb(255, 165, 0), // orange
                    BoldFlag = true
                };

                // CreateBookmarks adds a single Bookmark to the document
                bookmarkEditor.CreateBookmarks(bm);
            }

            // Save the updated PDF
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
