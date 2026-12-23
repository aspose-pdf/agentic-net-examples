// Add Hierarchical Bookmarks to PDF with PdfBookmarkEditor
//
// Shows how to load a PDF using PdfBookmarkEditor, create a parent bookmark on page 3 with a child
// bookmark on page 4, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Facades; // Bookmark resides in this namespace
using System.Drawing; // for Color if needed (not used here)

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

        try
        {
            // Initialise the bookmark editor and bind the source PDF
            using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
            {
                bookmarkEditor.BindPdf(inputPath);

                // Build the parent bookmark (page 3)
                Bookmark parentBookmark = new Bookmark
                {
                    Title = "Section X",
                    PageNumber = 3,
                    Action = "GoTo" // required for a page‑goto bookmark
                };

                // Build the child bookmark (page 4)
                Bookmark childBookmark = new Bookmark
                {
                    Title = "Section X – Subsection",
                    PageNumber = 4,
                    Action = "GoTo"
                };

                // Attach the child to the parent via the ChildItems collection
                parentBookmark.ChildItems.Add(childBookmark);

                // Add the whole hierarchy to the document – use CreateBookmarks, not AddBookmark
                bookmarkEditor.CreateBookmarks(parentBookmark);

                // Save the modified PDF
                bookmarkEditor.Save(outputPath);
            }

            Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
