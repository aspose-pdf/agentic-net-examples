// Add Orange Bold Bookmarks to All PDF Pages
//
// Demonstrates loading a PDF, creating an orange-colored bold bookmark for each page using
// PdfBookmarkEditor, and saving the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Color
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

        // Load the document first to obtain the page count.
        Document doc = new Document(inputPath);
        int pageCount = doc.Pages.Count;

        // PdfBookmarkEditor implements IDisposable, so wrap it in a using block.
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            // Bind the PDF document (can bind by path or by Document instance).
            editor.BindPdf(inputPath);

            // Create a bookmark for each page.
            for (int i = 1; i <= pageCount; i++)
            {
                // Build a Bookmark object with the required visual style.
                Bookmark bm = new Bookmark
                {
                    Title = $"Page {i}",
                    PageNumber = i,
                    // Fully qualify System.Drawing.Color to avoid ambiguity with Aspose.Pdf.Color.
                    TitleColor = System.Drawing.Color.Orange,
                    // BoldFlag makes the bookmark text bold.
                    BoldFlag = true
                };

                // Add the bookmark to the document. The overload that accepts a single Bookmark
                // appends it as a top‑level entry.
                editor.CreateBookmarks(bm);
            }

            // Save the PDF with the newly added bookmarks.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
