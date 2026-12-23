// Add Blue Bold Bookmarks to Each PDF Page
//
// Demonstrates loading a PDF, using PdfBookmarkEditor to create a blue, bold bookmark for every
// page, and saving the updated document.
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

        // Load the PDF to obtain the page count (Document must be disposed via using)
        using (Document doc = new Document(inputPath))
        {
            int pageCount = doc.Pages.Count;

            // PdfBookmarkEditor is a Facade; it implements IDisposable, so wrap it in using
            using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
            {
                // Bind the existing PDF file (can bind by path or by Document instance)
                bookmarkEditor.BindPdf(inputPath);

                // Create a blue, bold bookmark for each page with a custom title
                for (int i = 1; i <= pageCount; i++)
                {
                    Bookmark bm = new Bookmark();
                    bm.Title = $"Page {i}";
                    bm.PageNumber = i;
                    // TitleColor expects System.Drawing.Color, not Aspose.Pdf.Color
                    bm.TitleColor = System.Drawing.Color.Blue;
                    bm.BoldFlag = true; // make the title bold
                    // Add the bookmark to the PDF via the facade
                    bookmarkEditor.CreateBookmarks(bm);
                }

                // Save the PDF with the new bookmarks
                bookmarkEditor.Save(outputPath);
                // Optional: close the editor explicitly (Dispose will also close)
                bookmarkEditor.Close();
            }
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
