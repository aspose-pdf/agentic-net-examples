// Add Default and Custom Bookmarks to PDF
//
// Demonstrates loading a PDF with PdfBookmarkEditor, creating default page bookmarks, adding a
// custom bookmark on a specific page, and saving the modified document.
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
            // PdfBookmarkEditor implements IDisposable, so wrap it in a using block
            using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
            {
                // Load the PDF document
                editor.BindPdf(inputPath);

                // Create default bookmarks for all pages
                editor.CreateBookmarks();

                // Add a custom bookmark titled "Additional Info" on page 5
                editor.CreateBookmarkOfPage("Additional Info", 5);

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
