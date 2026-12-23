// Add Bold and Italic Bookmarks to All PDF Pages
//
// Loads an existing PDF, creates a bookmark for each page with both bold and italic styling, and
// saves the updated document.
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
        const string outputPath = "bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Use PdfBookmarkEditor inside a using block so resources are released.
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            // Bind the existing PDF.
            editor.BindPdf(inputPath);

            // Determine the number of pages via Document (also disposed via using).
            using (Document doc = new Document(inputPath))
            {
                int pageCount = doc.Pages.Count; // 1‑based page count
                for (int i = 1; i <= pageCount; i++)
                {
                    // Build a Bookmark object with the required style flags.
                    Bookmark bm = new Bookmark
                    {
                        Title = $"Page {i}",
                        PageNumber = i,
                        BoldFlag = true,
                        ItalicFlag = true
                    };

                    // Add the bookmark to the PDF.
                    editor.CreateBookmarks(bm);
                }
            }

            // Save the PDF with the new bookmarks.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
