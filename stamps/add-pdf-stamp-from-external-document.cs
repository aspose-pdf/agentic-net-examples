// Add PDF Stamp from External Document to a Specific Page
//
// Demonstrates loading a PDF and an external PDF stamp, creating a PdfPageStamp, configuring its
// size and background, and applying it to page 8 of the source document before saving.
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
        const string stampPdfPath = "stamp.pdf";   // External PDF used as stamp
        const string outputPdfPath = "output.pdf"; // Resulting PDF

        // Verify files exist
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

        // Load the source document and the stamp document
        using (Document doc = new Document(inputPdfPath))
        using (Document stampDoc = new Document(stampPdfPath))
        {
            // Create a PdfPageStamp from the first page of the stamp PDF (core API)
            PdfPageStamp pdfPageStamp = new PdfPageStamp(stampDoc.Pages[1]);
            // Configure the stamp
            pdfPageStamp.Height = 100;          // Example height; adjust as needed
            pdfPageStamp.Background = true;    // Render stamp behind existing page content

            // Ensure the target page exists (pages are 1‑based)
            if (doc.Pages.Count < 8)
            {
                Console.Error.WriteLine("The document has fewer than 8 pages.");
                return;
            }

            // Apply the stamp to page 8
            doc.Pages[8].AddStamp(pdfPageStamp);

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
    }
}
