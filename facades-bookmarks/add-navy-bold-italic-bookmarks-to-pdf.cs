// Add Navy Bold Italic Bookmarks to All PDF Pages
//
// Demonstrates loading a PDF with PdfBookmarkEditor, automatically generating a navy‑colored bold
// and italic bookmark for each page, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for Color
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // Bind the PDF to the bookmark editor
            using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
            {
                editor.BindPdf(inputPath);

                // Create a navy‑colored, bold and italic bookmark for each page.
                // The overload CreateBookmarks(Color, bool boldFlag, bool italicFlag)
                // automatically generates a bookmark per page.
                editor.CreateBookmarks(System.Drawing.Color.Navy, true, true);

                // Save the modified PDF
                editor.Save(outputPath);
            }

            Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
