// Remove Specific Bookmark from PDF using PdfBookmarkEditor
//
// Demonstrates how to bind a PDF, delete the bookmark titled "Appendix", and save the updated
// document using Aspose.Pdf's PdfBookmarkEditor.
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

        try
        {
            // Use PdfBookmarkEditor to bind, delete the specific bookmark, and save.
            using (PdfBookmarkEditor editor = new PdfBookmarkEditor())
            {
                editor.BindPdf(inputPath);

                // Delete the bookmark whose title is "Appendix".
                // PdfBookmarkEditor provides DeleteBookmarks(string title) for this purpose.
                editor.DeleteBookmarks("Appendix");

                // Save the modified PDF.
                editor.Save(outputPath);
            }

            Console.WriteLine($"Bookmark removed and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
