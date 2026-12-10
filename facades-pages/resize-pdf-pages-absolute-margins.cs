// Resize PDF Pages with Absolute Margins
//
// Shows how to load a PDF, expand each page's MediaBox and CropBox by a fixed 12‑point margin, and
// save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // kept for consistency, not required for this task

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output7.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Absolute margin (points) to add on each side of every page
        double margin = 12.0;
        bool changeMediaBox = true; // requirement flag – we will modify MediaBox when true

        // Load the PDF with the Document class (PdfFileEditor does not expose ResizePage)
        Document pdfDoc = new Document(inputPath);

        // Iterate over all pages and enlarge the page boxes by the requested margin
        foreach (Page page in pdfDoc.Pages)
        {
            if (changeMediaBox)
            {
                // Expand MediaBox by the absolute margin on each side
                double llx = page.MediaBox.LLX - margin;
                double lly = page.MediaBox.LLY - margin;
                double urx = page.MediaBox.URX + margin;
                double ury = page.MediaBox.URY + margin;
                page.MediaBox = new Rectangle(llx, lly, urx, ury);
            }

            // It is usually desirable to keep the CropBox in sync with the MediaBox so the
            // visible area also reflects the new margins.
            double cllx = page.CropBox.LLX - margin;
            double clly = page.CropBox.LLY - margin;
            double curx = page.CropBox.URX + margin;
            double cury = page.CropBox.URY + margin;
            page.CropBox = new Rectangle(cllx, clly, curx, cury);
        }

        // Save the modified PDF
        pdfDoc.Save(outputPath);
        Console.WriteLine($"Resized PDF saved to '{outputPath}'.");
    }
}
