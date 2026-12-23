// Add Page Bookmarks with Orange Color and Bold Style
//
// Demonstrates using PdfBookmarkEditor to bind a PDF, create a bookmark for each page with orange
// color and bold formatting, and save the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "bookmarked_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor works as a facade; it does not require a Document instance.
        using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
        {
            // Bind the source PDF.
            editor.BindPdf(inputPath);

            // Create a bookmark for every page using the overload that accepts
            // a System.Drawing.Color and style flags. This generates one bookmark
            // per page, sets the title color to orange and makes the text bold.
            editor.CreateBookmarks(System.Drawing.Color.Orange, boldFlag: true, italicFlag: false);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
