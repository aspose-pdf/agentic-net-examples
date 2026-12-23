// Add Hierarchical Bookmarks to PDF with PdfBookmarkEditor
//
// Shows how to load a PDF, create a parent bookmark with child section bookmarks, and save the
// updated file using Aspose.Pdf's PdfBookmarkEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf; // Bookmark class lives in this namespace

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Create the bookmark editor and bind the source PDF
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            bookmarkEditor.BindPdf(inputPath);

            // ----- Build bookmark hierarchy -----
            // Parent bookmark "Chapter 9" on page 6 (bold, opened)
            Bookmark parent = new Bookmark
            {
                Title = "Chapter 9",
                PageNumber = 6,
                BoldFlag = true,
                Open = true,
                Level = 0
            };

            // Child bookmark "Section 9.1" on page 7
            Bookmark child1 = new Bookmark
            {
                Title = "Section 9.1",
                PageNumber = 7,
                Level = 1,
                Open = true
            };

            // Child bookmark "Section 9.2" on page 8
            Bookmark child2 = new Bookmark
            {
                Title = "Section 9.2",
                PageNumber = 8,
                Level = 1,
                Open = true
            };

            // Attach children to the parent
            parent.ChildItems.Add(child1);
            parent.ChildItems.Add(child2);

            // Add the whole hierarchy to the PDF
            bookmarkEditor.CreateBookmarks(parent);

            // Save the updated PDF
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
