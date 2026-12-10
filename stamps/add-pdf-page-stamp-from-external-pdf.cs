// Add PDF Page Stamp from External PDF
//
// Demonstrates loading a target PDF, creating a PdfPageStamp from a page of another PDF,
// configuring its height and background, applying it to a specific page, and saving the modified
// document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string targetPdfPath = "target.pdf";   // PDF to be stamped
        const string stampPdfPath  = "stamp.pdf";    // PDF containing the page to use as stamp
        const string outputPdfPath = "output.pdf";

        if (!File.Exists(targetPdfPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPdfPath}");
            return;
        }
        if (!File.Exists(stampPdfPath))
        {
            Console.Error.WriteLine($"Stamp file not found: {stampPdfPath}");
            return;
        }

        // Load the documents inside using blocks for deterministic disposal
        using (Document targetDoc = new Document(targetPdfPath))
        using (Document stampDoc = new Document(stampPdfPath))
        {
            // Create a PdfPageStamp from the first page of the stamp PDF
            // PdfPageStamp is the core API class for stamping a PDF page.
            PdfPageStamp pageStamp = new PdfPageStamp(stampDoc.Pages[1]);

            // Configure the stamp
            pageStamp.Height = 100;          // example height; adjust as needed
            pageStamp.Background = false;   // place stamp in foreground

            // Add the stamp to page 3 of the target PDF (pages are 1‑based)
            targetDoc.Pages[3].AddStamp(pageStamp);

            // Save the modified PDF
            targetDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
    }
}
