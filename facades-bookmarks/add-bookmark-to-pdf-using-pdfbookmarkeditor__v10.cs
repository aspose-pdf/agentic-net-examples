// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Demonstrates how to load an existing PDF, create a bookmark titled "Acknowledgements" on page
// three, and save the updated document using Aspose.Pdf's PdfBookmarkEditor.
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

        // PdfBookmarkEditor does not implement IDisposable, so we instantiate it directly.
        var editor = new PdfBookmarkEditor();

        // Bind the existing PDF document.
        editor.BindPdf(inputPath);

        // Create a bookmark titled "Acknowledgements" that points to page 3 (1‑based indexing).
        editor.CreateBookmarkOfPage("Acknowledgements", 3);

        // Save the updated PDF.
        editor.Save(outputPath);

        // Release resources (optional but recommended).
        editor.Close();

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
