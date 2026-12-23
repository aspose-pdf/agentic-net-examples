// Add Blue Bold Bookmarks to All PDF Pages
//
// Demonstrates loading a PDF, binding a PdfBookmarkEditor, creating blue bold bookmarks for every
// page, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades bookmarks), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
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

        try
        {
            // Load the PDF document and work with PdfBookmarkEditor inside using blocks for deterministic disposal
            using (Document doc = new Document(inputPath))
            using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
            {
                // Bind the editor to the loaded document
                editor.BindPdf(doc);

                // Create a blue, bold bookmark for every page in the document
                // Fully qualify the Color to avoid ambiguity between System.Drawing.Color and Aspose.Pdf.Color
                editor.CreateBookmarks(System.Drawing.Color.Blue, true, false);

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
