// Add Logo Header to PDF Using PdfFileStamp
//
// Shows how to bind a PDF, create an image stamp from a logo file stream, position it as a top‑left
// header with a 15‑point margin, and save the stamped document.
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
        const string logoPath = "logo.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }

        if (!File.Exists(logoPath))
        {
            Console.Error.WriteLine($"Logo image not found: {logoPath}");
            return;
        }

        // Bind the source PDF
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);

            // Create a stamp that contains the logo image
            var logoStamp = new Aspose.Pdf.Facades.Stamp();

            // Bind the image – you can pass a stream or a file path
            using (FileStream imgStream = File.OpenRead(logoPath))
            {
                logoStamp.BindImage(imgStream);
            }

            // Optional: set a fixed size for the logo (width, height) in points
            const float logoWidth = 100f;   // adjust as needed
            const float logoHeight = 50f;   // adjust as needed
            logoStamp.SetImageSize(logoWidth, logoHeight);

            // Position the logo at the top‑left corner with a 15‑point top margin.
            // SetOrigin uses the lower‑left corner of the stamp, therefore we
            // subtract the logo height and the top margin from the page height.
            float originX = 0f;
            float originY = pdfStamp.PageHeight - logoHeight - 15f;
            logoStamp.SetOrigin(originX, originY);

            // Apply the stamp to every page (default behaviour)
            pdfStamp.AddStamp(logoStamp);

            // Save the result
            pdfStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
