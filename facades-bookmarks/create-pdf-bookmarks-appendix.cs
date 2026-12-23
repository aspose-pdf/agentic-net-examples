// Add Bookmarks to PDF Pages Using PdfBookmarkEditor
//
// Demonstrates how to load a PDF with PdfBookmarkEditor, create bookmarks that point to specific
// pages, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF and add bookmarks using the correct PdfBookmarkEditor API
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            editor.BindPdf(inputPath);

            // Create a bookmark titled "Appendix" that points to page 22
            editor.CreateBookmarkOfPage("Appendix", 22);

            // Create a bookmark titled "Appendix B" that points to page 24
            editor.CreateBookmarkOfPage("Appendix B", 24);

            // Save the PDF with the new bookmarks
            editor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
