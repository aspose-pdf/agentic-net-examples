// Add Hierarchical Bookmarks to PDF using PdfBookmarkEditor
//
// Demonstrates loading a PDF, creating a parent bookmark with child bookmarks on specific pages,
// and saving the updated document using Aspose.Pdf's PdfBookmarkEditor facade.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Use PdfBookmarkEditor (the correct facade for bookmark manipulation)
        using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
        {
            bookmarkEditor.BindPdf(doc);

            // Create the parent bookmark "Chapter 5" on page 11
            Bookmark parent = new Bookmark
            {
                Title = "Chapter 5",
                PageNumber = 11,
                Level = 1,
                Open = true
            };

            // Create child bookmark "Section 5.1" on page 12
            Bookmark child1 = new Bookmark
            {
                Title = "Section 5.1",
                PageNumber = 12,
                Level = 2,
                Open = true
            };

            // Create child bookmark "Section 5.2" on page 13
            Bookmark child2 = new Bookmark
            {
                Title = "Section 5.2",
                PageNumber = 13,
                Level = 2,
                Open = true
            };

            // Build the hierarchy
            parent.ChildItems.Add(child1);
            parent.ChildItems.Add(child2);

            // Add the hierarchy to the PDF
            bookmarkEditor.CreateBookmarks(parent);

            // Save the modified PDF
            bookmarkEditor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
