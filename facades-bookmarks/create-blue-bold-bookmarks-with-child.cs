// Create Blue Bold Bookmarks with Child on Page 6
//
// Shows how to load a PDF using PdfBookmarkEditor, add a blue bold bookmark for each page, insert a
// child bookmark under page 6, and save the updated document.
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

        // Determine the number of pages in the source PDF.
        int pageCount;
        using (Document doc = new Document(inputPath))
        {
            pageCount = doc.Pages.Count;
        }

        // Create the bookmark editor and bind the source PDF.
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            bookmarkEditor.BindPdf(inputPath);

            // Add a blue, bold bookmark for each page.
            for (int i = 1; i <= pageCount; i++)
            {
                // Create a bookmark for the current page.
                Bookmark pageBookmark = new Bookmark
                {
                    Title = $"Page {i}",
                    PageNumber = i,
                    TitleColor = System.Drawing.Color.Blue, // System.Drawing.Color is required
                    BoldFlag = true,
                    ItalicFlag = false
                };

                // If this is page six, add a child bookmark titled "Details".
                if (i == 6)
                {
                    Bookmark child = new Bookmark
                    {
                        Title = "Details",
                        PageNumber = 6,
                        TitleColor = System.Drawing.Color.Blue,
                        BoldFlag = true,
                        ItalicFlag = false
                    };
                    // Add the child to the parent’s collection.
                    pageBookmark.ChildItems.Add(child);
                }

                // Add the (possibly hierarchical) bookmark to the PDF.
                bookmarkEditor.CreateBookmarks(pageBookmark);
            }

            // Save the modified PDF with the new bookmark structure.
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarked PDF saved to '{outputPath}'.");
    }
}
