// Add Footer Image to PDF Using PdfFileStamp
//
// Shows how to bind a PDF, stamp a footer image from a FileStream with a 3‑point bottom margin, and
// save the result using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.12.0 example (Facades headers and footers), compile-tested before
// publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string signaturePath = "signature.png";

        // Verify required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(signaturePath))
        {
            Console.Error.WriteLine($"Signature image not found: {signaturePath}");
            return;
        }

        // Bind the source PDF
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdfPath);

            // Create a Stamp that will hold the footer image
            var stamp = new Aspose.Pdf.Facades.Stamp();

            // Bind the image from a FileStream
            using (FileStream imgStream = File.OpenRead(signaturePath))
            {
                stamp.BindImage(imgStream);
            }

            // Position the stamp 3 points above the bottom edge.
            // Origin (0,0) is the lower‑left corner of the page, so Y = 3.
            // For a centered footer you would need the page width and image width;
            // here we place it at the left edge as the requirement only mentions the bottom margin.
            stamp.SetOrigin(0f, 3f);

            // Apply the stamp to all pages (default behaviour). No need to set stamp.Pages.
            pdfStamp.AddStamp(stamp);

            // Save the stamped PDF
            pdfStamp.Save(outputPdfPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdfPath}'.");
    }
}
