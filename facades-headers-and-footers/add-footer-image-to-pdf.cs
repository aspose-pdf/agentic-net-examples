// Add Footer Image to PDF Using PdfFileStamp
//
// Shows how to load a PDF with PdfFileStamp, create an image stamp positioned at the bottom as a
// footer, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string sealImage = "seal.jpg";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(sealImage))
        {
            Console.Error.WriteLine($"Seal image not found: {sealImage}");
            return;
        }

        // PdfFileStamp implements IDisposable, so wrap it in a using block
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            // Bind the existing PDF document
            pdfStamp.BindPdf(inputPdf);

            // Create a Facade Stamp for the footer image
            var footerStamp = new Aspose.Pdf.Facades.Stamp();
            footerStamp.BindImage(sealImage);
            // Position the stamp at the bottom of the page (origin is lower‑left corner)
            // X = 0 for left edge; Y = 0 for bottom edge. Adjust if you need a different offset.
            footerStamp.SetOrigin(0f, 0f);
            // Optional: set explicit size if you want to scale the image
            // footerStamp.SetImageSize(100f, 50f);
            footerStamp.IsBackground = false; // draw on top of page content

            // Add the stamp to all pages
            pdfStamp.AddStamp(footerStamp);

            // Save the modified PDF
            pdfStamp.Save(outputPdf);
        }

        Console.WriteLine($"Footer image added and saved to '{outputPdf}'.");
    }
}
