// Stamp External PDF Page onto Specific Page with Height Scaling
//
// Demonstrates loading a PDF, using a page from another PDF as a stamp, scaling it to a desired
// height, and applying it to page 12 of the target document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";   // PDF to be stamped
        const string stampPath = "stamp.pdf";   // External PDF used as stamp (single‑page PDF)
        const string outputPath = "output.pdf"; // Resulting PDF

        // Verify files exist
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

        // Load the target PDF
        using (Document doc = new Document(inputPath))
        {
            // Load the external PDF that will be used as a stamp (assumed to contain at least one page)
            using (Document stampDoc = new Document(stampPath))
            {
                // First page of the stamp PDF
                Page stampPage = stampDoc.Pages[1];

                // Ensure the target document has at least 12 pages
                if (doc.Pages.Count < 12)
                {
                    Console.Error.WriteLine($"Target document has only {doc.Pages.Count} pages; page 12 does not exist.");
                    return;
                }
                Page targetPage = doc.Pages[12];

                // Create a PdfPageStamp from the external page
                PdfPageStamp pdfStamp = new PdfPageStamp(stampPage);

                // Desired height for the stamp (in points). 72 points = 1 inch.
                const float desiredHeight = 100f;

                // Compute scaling factor to achieve the desired height while preserving aspect ratio
                float scale = desiredHeight / (float)stampPage.PageInfo.Height;
                pdfStamp.Zoom = scale; // Zoom applies uniformly to width and height

                // Apply the stamp to the target page
                pdfStamp.Put(targetPage);
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}
