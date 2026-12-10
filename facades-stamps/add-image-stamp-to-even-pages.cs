// Add Image Stamp to Even Pages of a PDF
//
// Demonstrates using Aspose.Pdf.Facades to place an image stamp on all even-numbered pages of a
// PDF, setting its position and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "report.pdf";
        const string outputPath = "report_even.pdf";
        const string stampImagePath = "stamp.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        // Determine the total number of pages in the source PDF
        int totalPages;
        using (Document srcDoc = new Document(inputPath))
        {
            totalPages = srcDoc.Pages.Count;
        }

        // Build an array of even page numbers (2,4,6,...)
        int[] evenPages = Enumerable.Range(1, totalPages)
                                    .Where(p => p % 2 == 0)
                                    .ToArray();

        // Configure the image stamp (Facades Stamp)
        Aspose.Pdf.Facades.Stamp imgStamp = new Aspose.Pdf.Facades.Stamp();
        imgStamp.BindImage(stampImagePath);   // use the PNG as the stamp content
        imgStamp.SetOrigin(200, 150);         // lower‑left corner at (200,150)
        imgStamp.Pages = evenPages;           // apply only to even pages
        imgStamp.IsBackground = false;        // place stamp in front of existing content
        // Optional: keep original image size or set a custom size
        // imgStamp.SetImageSize(width, height);

        // Apply the stamp to the PDF
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPath);
            pdfStamp.AddStamp(imgStamp);      // single‑argument method
            pdfStamp.Save(outputPath);
        }

        Console.WriteLine($"Even‑page image stamp applied. Output saved to '{outputPath}'.");
    }
}
