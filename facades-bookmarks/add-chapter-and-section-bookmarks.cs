// Add Hierarchical Bookmarks to PDF Using PdfBookmarkEditor
//
// Shows how to load a PDF, create a parent bookmark with child section bookmarks, and save the
// updated file using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Drawing;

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

        // Bind the PDF to the bookmark editor (facade API)
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            editor.BindPdf(inputPath);

            // Parent bookmark – Chapter 7 on page 15
            Bookmark parent = new Bookmark
            {
                Title      = "Chapter 7",
                PageNumber = 15,
                Action     = "GoTo",   // facade expects a string action name
                Level      = 0
            };

            // Child bookmark – Section 7.1 on page 16
            Bookmark child1 = new Bookmark
            {
                Title      = "Section 7.1",
                PageNumber = 16,
                Action     = "GoTo",
                Level      = 1
            };

            // Child bookmark – Section 7.2 on page 17
            Bookmark child2 = new Bookmark
            {
                Title      = "Section 7.2",
                PageNumber = 17,
                Action     = "GoTo",
                Level      = 1
            };

            // Attach children to the parent (facade uses ChildItems collection)
            parent.ChildItems.Add(child1);
            parent.ChildItems.Add(child2);

            // Create the bookmark hierarchy in the PDF
            editor.CreateBookmarks(parent);

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
