// Apply PDF Page Stamp as Background to a Specific Page
//
// Demonstrates loading a PDF, creating a PdfPageStamp from an external PDF, setting it as a
// background, and applying it to page 2 of the document before saving.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string stampPath = "stamp.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampPath))
        {
            Console.Error.WriteLine($"Stamp PDF not found: {stampPath}");
            return;
        }

        // Load the source document.
        using (Document doc = new Document(inputPath))
        {
            // Ensure the source document has at least two pages.
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a second page.");
                return;
            }

            // Create a PdfPageStamp from the external PDF (first page of stamp.pdf).
            // The constructor takes the file path (or a Stream) and the 1‑based page index.
            PdfPageStamp pageStamp = new PdfPageStamp(stampPath, 1)
            {
                Background = true // place the stamp behind existing content
            };

            // Apply the stamp to the target page (page 2).
            doc.Pages[2].AddStamp(pageStamp);

            // Save the modified document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with stamp to '{outputPath}'.");
    }
}
