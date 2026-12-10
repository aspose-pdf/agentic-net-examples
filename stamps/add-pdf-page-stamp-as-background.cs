// Add PDF Page Stamp as Background to a Specific Page
//
// Demonstrates loading a PDF, creating a PdfPageStamp from another PDF, setting it as a background,
// applying it to page 5, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";   // PDF to be stamped
        const string stampPdfPath = "stamp.pdf";   // PDF containing the stamp page
        const string outputPdfPath = "output.pdf"; // Resulting PDF

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(stampPdfPath))
        {
            Console.Error.WriteLine($"Stamp PDF not found: {stampPdfPath}");
            return;
        }

        // Load the target document
        using (Document targetDoc = new Document(inputPdfPath))
        {
            // Load the stamp document (use its first page as the stamp source)
            using (Document stampDoc = new Document(stampPdfPath))
            {
                Page sourceStampPage = stampDoc.Pages[1];

                // Create a PdfPageStamp from the source page – core API replacement for the missing PageStamp
                PdfPageStamp pdfPageStamp = new PdfPageStamp(sourceStampPage)
                {
                    Background = true // place the stamp behind existing page content
                };

                // Apply the stamp to page 5 (pages are 1‑based)
                Page targetPage = targetDoc.Pages[5];
                pdfPageStamp.Put(targetPage);
            }

            // Save the modified document
            targetDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
    }
}
