// Add Image Stamp to Specific PDF Pages
//
// Shows how to load a PDF, create an image stamp positioned at (20,30), apply it to pages 1‑3, and
// save the modified document.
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
        const string inputPdf  = "catalog.pdf";
        const string stampImg  = "stamp.png";
        const string outputPdf = "catalog_partial.pdf";

        // Verify required files exist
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

        // Load the PDF document
        using (Document pdfDocument = new Document(inputPdf))
        {
            // Create an image stamp
            ImageStamp imgStamp = new ImageStamp(stampImg)
            {
                // Position: lower‑left corner at (20,30) points
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment   = VerticalAlignment.Bottom,
                XIndent = 20,
                YIndent = 30,
                // Draw over existing content (foreground)
                Background = false
            };

            // Apply the stamp to pages 1 through 3
            for (int pageNumber = 1; pageNumber <= 3 && pageNumber <= pdfDocument.Pages.Count; pageNumber++)
            {
                pdfDocument.Pages[pageNumber].AddStamp(imgStamp);
            }

            // Save the modified PDF
            pdfDocument.Save(outputPdf);
        }

        Console.WriteLine($"Image stamp applied to pages 1‑3 and saved as '{outputPdf}'.");
    }
}
