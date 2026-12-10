// Add PDF Stamp as Background to Page 10
//
// Loads a main PDF and an external PDF, creates a PdfPageStamp from the external document, sets it
// as a background, and applies it to page 10 of the main PDF before saving.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string stampPdf = "stamp.pdf";
        const string outputPdf = "output.pdf";

        // Verify source files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampPdf))
        {
            Console.Error.WriteLine($"Stamp PDF not found: {stampPdf}");
            return;
        }

        // Load the main PDF document and the stamp PDF document
        using (Document doc = new Document(inputPdf))
        using (Document stampDoc = new Document(stampPdf))
        {
            // Create a page stamp from the first page of the external PDF
            PdfPageStamp pageStamp = new PdfPageStamp(stampDoc.Pages[1]);
            pageStamp.Background = true; // place stamp behind existing page content

            // Ensure the document has at least 10 pages (1‑based indexing)
            if (doc.Pages.Count >= 10)
            {
                // Add the stamp to page 10
                doc.Pages[10].AddStamp(pageStamp);
            }
            else
            {
                Console.Error.WriteLine($"Document contains only {doc.Pages.Count} pages; cannot add stamp to page 10.");
            }

            // Save the modified PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPdf}'.");
    }
}
