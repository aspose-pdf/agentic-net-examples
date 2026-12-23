// Add Hierarchical Bookmarks to PDF with PdfBookmarkEditor
//
// Demonstrates loading a PDF, creating a parent bookmark with child bookmarks, and saving the
// updated document using Aspose.Pdf's PdfBookmarkEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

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
            // PdfBookmarkEditor does not implement IDisposable, so we instantiate it directly.
            PdfBookmarkEditor editor = new PdfBookmarkEditor();
            editor.BindPdf(inputPath);

            // Build the bookmark hierarchy.
            Bookmark parent = new Bookmark
            {
                Title = "Section 2",
                PageNumber = 5,
                ChildItems = new Bookmarks()
            };

            Bookmark child1 = new Bookmark
            {
                Title = "Subsection 2.1",
                PageNumber = 6
            };

            Bookmark child2 = new Bookmark
            {
                Title = "Subsection 2.2",
                PageNumber = 7
            };

            // Attach children to the parent.
            parent.ChildItems.Add(child1);
            parent.ChildItems.Add(child2);

            // Create the bookmarks in the PDF (the whole hierarchy is passed as a single Bookmark).
            editor.CreateBookmarks(parent);

            // Save the updated PDF.
            editor.Save(outputPath);
            editor.Close();

            Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
