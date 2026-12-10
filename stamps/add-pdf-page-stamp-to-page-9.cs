// Add PDF Page Stamp to Page 9
//
// Demonstrates loading a PDF, creating a PdfPageStamp from another PDF, setting its height, and
// applying it to the ninth page of the target document before saving.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";   // PDF to be stamped
        const string stampPdfPath   = "stamp.pdf";   // PDF containing the stamp page
        const string outputPdfPath  = "output.pdf";  // Resulting PDF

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

        // Load both documents inside using blocks for deterministic disposal
        using (Document targetDoc = new Document(inputPdfPath))
        using (Document stampDoc  = new Document(stampPdfPath))
        {
            // Create a PdfPageStamp from the first page of the stamp document
            // NOTE: PdfPageStamp expects a Page instance, not a Document.
            PdfPageStamp stamp = new PdfPageStamp(stampDoc.Pages[1]);

            // Set the desired height of the stamp (units are points; 1 inch = 72 points)
            stamp.Height = 100; // adjust as needed

            // Ensure the target PDF has at least 9 pages (Aspose.Pdf uses 1‑based indexing)
            if (targetDoc.Pages.Count >= 9)
            {
                // Retrieve page 9 and apply the stamp
                Page page9 = targetDoc.Pages[9];
                page9.AddStamp(stamp);
            }
            else
            {
                Console.Error.WriteLine("The target PDF contains fewer than 9 pages.");
                return;
            }

            // Save the modified PDF; Document.Save without SaveOptions writes PDF format
            targetDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
    }
}
