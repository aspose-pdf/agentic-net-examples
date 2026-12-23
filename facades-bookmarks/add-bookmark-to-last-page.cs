// Add Bookmark to Last Page of PDF
//
// Demonstrates loading a PDF, binding it to PdfBookmarkEditor, creating a bookmark named "End" on
// the last page, and saving the updated document.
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
        const string outputPath = "bookmarked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document to obtain the page count
        using (Document doc = new Document(inputPath))
        {
            int lastPage = doc.Pages.Count; // 1‑based indexing

            using (PdfBookmarkEditor bookmarkEditor = new PdfBookmarkEditor())
            {
                // Bind the loaded document to the editor
                bookmarkEditor.BindPdf(doc);

                // Create a bookmark titled "End" that points to the last page
                bookmarkEditor.CreateBookmarkOfPage("End", lastPage);

                // Save the modified PDF
                bookmarkEditor.Save(outputPath);
            }
        }

        Console.WriteLine($"Bookmark added and saved to '{outputPath}'.");
    }
}
