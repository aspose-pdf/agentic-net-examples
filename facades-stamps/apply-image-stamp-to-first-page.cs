// Apply Image Stamp to First Page of PDF
//
// Shows how to load a PDF with Aspose.Pdf, create an ImageStamp as a foreground stamp, add it to
// page 1, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputPdf = "stamped_output.pdf";
        const string stampImg  = "stamp.png";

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

        try
        {
            // Load the source PDF using the core Document class
            Document pdfDocument = new Document(inputPdf);

            // Create an ImageStamp (core API) and configure it as a foreground stamp
            ImageStamp imgStamp = new ImageStamp(stampImg)
            {
                Background = false,                     // place on top of page content
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Top,
                XIndent = 0,                            // horizontal offset from alignment
                YIndent = 0                             // vertical offset from alignment
            };

            // Apply the stamp to the first page (pages are 1‑based)
            pdfDocument.Pages[1].AddStamp(imgStamp);

            // Save the modified PDF
            pdfDocument.Save(outputPdf);

            Console.WriteLine($"Image stamp applied and saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
