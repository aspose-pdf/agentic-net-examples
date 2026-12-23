// Add Pink Bookmarks to Each PDF Page
//
// Shows how to load a PDF, bind it with PdfBookmarkEditor, create a regular pink‑colored bookmark
// for every page, and save the updated document.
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
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF to obtain page count
        using (Document doc = new Document(inputPath))
        {
            int pageCount = doc.Pages.Count;

            // Create bookmark editor and bind the document
            using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
            {
                bookmarkEditor.BindPdf(doc);

                // Define pink color for bookmarks (System.Drawing.Color)
                System.Drawing.Color pink = System.Drawing.Color.FromArgb(255, 255, 191, 204); // light pink

                // Add a regular bookmark for each page
                for (int i = 1; i <= pageCount; i++)
                {
                    Bookmark bm = new Bookmark
                    {
                        Title = $"Page {i}",
                        PageNumber = i,
                        TitleColor = pink,
                        BoldFlag = false,
                        ItalicFlag = false,
                        Open = false
                    };

                    // Create the bookmark in the PDF (single‑bookmark overload)
                    bookmarkEditor.CreateBookmarks(bm);
                }

                // Save the PDF with the new bookmarks
                bookmarkEditor.Save(outputPath);
            }
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
