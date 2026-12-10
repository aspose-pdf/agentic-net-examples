// Apply Image Stamp as Background to PDF Pages
//
// Demonstrates loading a PDF, creating an ImageStamp set as a background, applying it to pages 2
// through 4, and saving the modified document using Aspose.Pdf.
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
        const string inputPdf = "input.pdf";
        const string stampImg = "stamp.png";
        const string outputPdf = "output.pdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(stampImg))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImg}");
            return;
        }

        // Load the PDF document.
        Document pdfDocument = new Document(inputPdf);

        // Create the image stamp and configure it as a background stamp.
        ImageStamp imgStamp = new ImageStamp(stampImg)
        {
            // Place the stamp behind existing page content.
            Background = true,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            // Optional: adjust opacity, scaling, etc.
            // Opacity = 0.5f;
        };

        // Apply the stamp to pages 2 through 4 (if they exist).
        for (int pageNumber = 2; pageNumber <= 4; pageNumber++)
        {
            if (pageNumber <= pdfDocument.Pages.Count)
            {
                pdfDocument.Pages[pageNumber].AddStamp(imgStamp);
            }
        }

        // Save the modified PDF.
        pdfDocument.Save(outputPdf);

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
