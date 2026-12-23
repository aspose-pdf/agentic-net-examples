// Add Green Italic Bookmarks to All PDF Pages
//
// Demonstrates using PdfBookmarkEditor to bind a PDF, create a green italic bookmark for each page,
// and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for Color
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

        // Load the PDF to obtain the page count
        using (Document doc = new Document(inputPath))
        {
            int pageCount = doc.Pages.Count;

            // Create a bookmark editor and bind the document
            using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
            {
                bookmarkEditor.BindPdf(doc);

                // Add a green italic bookmark for each page
                for (int i = 1; i <= pageCount; i++)
                {
                    Bookmark bm = new Bookmark
                    {
                        Title = $"Page {i}",
                        PageNumber = i,
                        TitleColor = System.Drawing.Color.Green, // System.Drawing.Color required
                        ItalicFlag = true,
                        BoldFlag = false,
                        Open = true // optional – makes the bookmark visible in the outline pane
                    };

                    // Create the bookmark in the PDF
                    bookmarkEditor.CreateBookmarks(bm);
                }

                // Save the modified PDF
                bookmarkEditor.Save(outputPath);
            }
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
