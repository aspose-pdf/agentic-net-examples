// Add Bookmark to PDF Using PdfBookmarkEditor
//
// Demonstrates loading a PDF, binding it to PdfBookmarkEditor, creating a bookmark titled "Editor
// Section" on page 12, and saving the modified document.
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
        const string bookmarkTitle = "Editor Section";
        const int bookmarkPage = 12; // 1‑based page index

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document; using ensures deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // PdfBookmarkEditor provides bookmark manipulation in the Facades API
            using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
            {
                // Bind the loaded document to the editor
                editor.BindPdf(doc);

                // Create a bookmark that points to the specified page
                editor.CreateBookmarkOfPage(bookmarkTitle, bookmarkPage);

                // Save the modified PDF
                editor.Save(outputPath);
            }
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
