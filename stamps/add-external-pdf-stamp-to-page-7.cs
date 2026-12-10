// Add External PDF Stamp to Page 7
//
// Demonstrates loading a PDF, creating a PdfPageStamp from another PDF, setting it as a foreground
// stamp, and applying it to page 7 of the target document before saving.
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
        const string stampPdfPath = "stamp.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampPdfPath))
        {
            Console.Error.WriteLine($"Stamp PDF not found: {stampPdfPath}");
            return;
        }

        // Load the target PDF.
        using (Document doc = new Document(inputPath))
        {
            // Load the PDF that will be used as a stamp.
            using (Document stampDoc = new Document(stampPdfPath))
            {
                // Ensure the target document has at least 7 pages.
                if (doc.Pages.Count < 7)
                {
                    Console.Error.WriteLine("Target PDF does not contain page 7.");
                    return;
                }

                // Get the page to stamp (1‑based index).
                Page targetPage = doc.Pages[7];

                // Create a PdfPageStamp from the first page of the external PDF.
                PdfPageStamp pageStamp = new PdfPageStamp(stampDoc.Pages[1])
                {
                    Background = false // false = foreground (on top of existing content)
                };

                // Add the stamp to the target page.
                targetPage.AddStamp(pageStamp);
            }

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with stamp on page 7: {outputPath}");
    }
}
