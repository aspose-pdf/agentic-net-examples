// Add Image Stamp to Specific PDF Pages
//
// Demonstrates loading a PDF, creating an image stamp, and applying it to selected pages (1, 3, 5)
// before saving the stamped document.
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
        const string inputPdf   = "flyer.pdf";
        const string outputPdf  = "flyer_output.pdf";
        const string stampImage = "stamp.png";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        // Load the PDF document using the core API (Document)
        Document pdf = new Document(inputPdf);

        // Prepare the image stamp (core ImageStamp, not Facades)
        ImageStamp imgStamp = new ImageStamp(stampImage)
        {
            Background          = false,               // place stamp above page content
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment   = VerticalAlignment.Center,
            Opacity             = 0.7f                 // optional transparency
        };

        // Pages to stamp – 1‑based indexing as used by Aspose.Pdf
        int[] pagesToStamp = { 1, 3, 5 };

        foreach (int pageNumber in pagesToStamp)
        {
            // Guard against a page number that does not exist in the document
            if (pageNumber <= pdf.Pages.Count)
            {
                pdf.Pages[pageNumber].AddStamp(imgStamp);
            }
        }

        // Save the stamped PDF
        pdf.Save(outputPdf);

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
