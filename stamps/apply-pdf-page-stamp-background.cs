// Apply PDF Page Stamp as Background to a Specific Page
//
// Demonstrates loading a PDF, creating a PdfPageStamp from another PDF, setting it as a background,
// and applying it to a chosen page before saving the document.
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
        const int targetPageNumber = 14;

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

        // Load the target PDF.
        using (Document doc = new Document(inputPdf))
        {
            // Validate the requested page number (1‑based).
            if (targetPageNumber < 1 || targetPageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {targetPageNumber} is out of range. Document has {doc.Pages.Count} pages.");
                return;
            }

            // Load the PDF that provides the stamp page.
            using (Document stampDoc = new Document(stampPdf))
            {
                // Use the first page of the stamp document as the stamp source.
                Page stampSourcePage = stampDoc.Pages[1];

                // Create a PdfPageStamp from the source page and set it to be drawn in the background.
                PdfPageStamp pageStamp = new PdfPageStamp(stampSourcePage)
                {
                    Background = true
                };

                // Apply the stamp to the specified page of the target document.
                doc.Pages[targetPageNumber].AddStamp(pageStamp);
            }

            // Save the modified PDF.
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
