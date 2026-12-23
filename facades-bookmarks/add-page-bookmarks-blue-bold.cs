// Add Blue Bold Bookmarks to All PDF Pages
//
// Shows how to load a PDF with PdfBookmarkEditor, create a blue bold bookmark for every page, and
// save the modified file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Color
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfBookmarkEditor does not implement IDisposable, instantiate directly.
        PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor();

        // Bind the existing PDF document.
        bookmarkEditor.BindPdf(inputPath);

        // Create a bookmark for every page, using blue colour and bold style.
        // Fully qualify the colour to avoid ambiguity with Aspose.Pdf.Color.
        bookmarkEditor.CreateBookmarks(System.Drawing.Color.Blue, boldFlag: true, italicFlag: false);

        // Save the PDF with the newly added bookmarks.
        bookmarkEditor.Save(outputPath);

        Console.WriteLine($"Bookmarks added and saved to '{outputPath}'.");
    }
}
