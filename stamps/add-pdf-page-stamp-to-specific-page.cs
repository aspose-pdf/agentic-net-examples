// Add PDF Page Stamp to Specific Page
//
// Loads a PDF, creates a PdfPageStamp from the first page of another PDF, sets its height, and
// applies the stamp to page 4 of the target document before saving.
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

        // Verify that source files exist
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

        // Load the target document (the one to receive the stamp)
        using (Document targetDoc = new Document(inputPdfPath))
        {
            // Create a PdfPageStamp from the external PDF (first page of stamp PDF)
            PdfPageStamp pageStamp = new PdfPageStamp(stampPdfPath, 1)
            {
                Height = 150 // width scales proportionally
            };

            // Ensure the target document has at least 4 pages
            if (targetDoc.Pages.Count < 4)
            {
                Console.Error.WriteLine("Target PDF does not contain page 4.");
                return;
            }

            // Add the stamp to page 4 (pages are 1‑based)
            Page pageFour = targetDoc.Pages[4];
            pageFour.AddStamp(pageStamp);

            // Save the modified PDF
            targetDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
    }
}
