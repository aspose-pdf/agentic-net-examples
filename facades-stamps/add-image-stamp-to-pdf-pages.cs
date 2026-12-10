// Add Image Stamp to PDF Pages
//
// The example loads a PDF document, creates an ImageStamp with alignment and opacity settings,
// applies the stamp to pages 1‑3, and saves the modified PDF.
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
        const string inputPdfPath   = "input.pdf";
        const string outputPdfPath  = "stamped_output.pdf";
        const string stampImagePath = "stamp.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        // Load the PDF document
        Document pdfDocument = new Document(inputPdfPath);

        // Create an image stamp and configure its appearance
        ImageStamp imgStamp = new ImageStamp(stampImagePath)
        {
            Background          = false, // place stamp on top of page content
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment   = VerticalAlignment.Center,
            Opacity             = 0.5f   // optional transparency (float suffix required)
        };

        // Apply the stamp to pages 1‑3 (if they exist)
        for (int pageNumber = 1; pageNumber <= 3 && pageNumber <= pdfDocument.Pages.Count; pageNumber++)
        {
            pdfDocument.Pages[pageNumber].AddStamp(imgStamp);
        }

        // Save the modified PDF
        pdfDocument.Save(outputPdfPath);
        Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
    }
}
