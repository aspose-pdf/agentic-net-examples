// Apply Image Stamp to Middle Page of PDF
//
// Demonstrates loading a PDF, determining its middle page, and stamping an image onto that page
// using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "stamped_output.pdf";
        const string stampPath  = "stamp.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampPath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampPath}");
            return;
        }

        // Load the PDF with the core Document API (Facades PdfFileEditor does not support stamping)
        Document pdfDoc = new Document(inputPath);

        // Get the page count – either via Document or PdfFileInfo.NumberOfPages
        int pageCount = pdfDoc.Pages.Count; // 1‑based count
        if (pageCount == 0)
        {
            Console.Error.WriteLine("The PDF contains no pages.");
            return;
        }

        // Determine the middle page (1‑based indexing)
        int middlePage = (pageCount / 2) + 1;

        // Configure the image stamp (core ImageStamp, not Facades Stamp)
        ImageStamp imgStamp = new ImageStamp(stampPath)
        {
            Background          = false,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment   = VerticalAlignment.Center
        };

        // Apply the stamp to the calculated middle page
        pdfDoc.Pages[middlePage].AddStamp(imgStamp);

        // Save the stamped PDF
        pdfDoc.Save(outputPath);

        Console.WriteLine($"Image stamp applied to page {middlePage} and saved as '{outputPath}'.");
    }
}
