// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Demonstrates how to load a PDF, bind it with PdfBookmarkEditor, create a bookmark titled
// "Introduction" on page two, and save the updated document.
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
            // Use a using block to ensure the editor is disposed properly
            using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
            {
                // Bind the source PDF
                editor.BindPdf(inputPath);

                // Create a bookmark titled "Introduction" that points to page 2
                editor.CreateBookmarkOfPage("Introduction", 2);

                // Save the modified PDF with the new bookmark
                editor.Save(outputPath);
            }

            Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
