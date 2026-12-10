// Apply Image Stamp to Specific PDF Pages
//
// The example loads a PDF, creates an image stamp, applies it to pages 4, 5, and 6, and saves the
// stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string stampImagePath = "stamp.png";
        const string outputPath = "stamped_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        // Load the PDF document
        Document pdfDoc = new Document(inputPath);

        // Create an image stamp (core API, not the Facades one)
        ImageStamp imgStamp = new ImageStamp(stampImagePath)
        {
            Background = false,                     // place stamp above page content
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Opacity = 0.8f                         // optional transparency
        };

        // Pages to stamp – Aspose.Pdf pages are 1‑based
        int[] pagesToStamp = { 4, 5, 6 };
        foreach (int pageNumber in pagesToStamp)
        {
            if (pageNumber <= pdfDoc.Pages.Count)
            {
                pdfDoc.Pages[pageNumber].AddStamp(imgStamp);
            }
        }

        // Save the stamped PDF
        pdfDoc.Save(outputPath);
        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}