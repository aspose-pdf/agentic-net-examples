// Add Hierarchical Bookmarks to PDF Using PdfBookmarkEditor
//
// Shows how to bind an existing PDF, create a parent bookmark on page 9 with a child bookmark on
// page 10, and save the updated file using Aspose.Pdf.Facades.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF file to the bookmark editor
        PdfBookmarkEditor editor = new PdfBookmarkEditor();
        editor.BindPdf(inputPath);

        // Create parent bookmark for page 9
        Bookmark parent = new Bookmark
        {
            Title = "Chapter 4",
            PageNumber = 9,
            Action = "GoTo" // required for facade bookmarks
        };

        // Create child bookmark for page 10
        Bookmark child = new Bookmark
        {
            Title = "Section 4.1",
            PageNumber = 10,
            Action = "GoTo"
        };

        // Attach child to parent
        parent.ChildItems.Add(child);

        // Add the bookmark hierarchy to the document (expects a single Bookmark)
        editor.CreateBookmarks(parent);

        // Save the updated PDF
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
