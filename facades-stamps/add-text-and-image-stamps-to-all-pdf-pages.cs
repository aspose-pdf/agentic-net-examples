// Add Text and Image Stamps to All PDF Pages
//
// Demonstrates loading a PDF with PdfFileStamp, applying a text watermark and an image stamp to
// every page, configuring stamp quality, and saving the stamped document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf.Facades;
using System.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath = "brochure.pdf";
        const string outputPath = "brochure_all.pdf";
        const string imagePath = "stamp_image.png"; // replace with your image file
        const string stampText = "Confidential";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        try
        {
            // Bind the PDF to the facade
            var pdfStamp = new PdfFileStamp();
            pdfStamp.BindPdf(inputPath);

            // ----- Text stamp (applied to all pages) -----
            var formatted = new FormattedText(
                stampText,
                Color.Red,                     // fully‑qualified System.Drawing.Color
                "Helvetica",
                EncodingType.Winansi,
                false,
                12);

            var txtStamp = new Stamp();
            txtStamp.BindLogo(formatted);
            // Position the stamp – use SetOrigin (X, Y) for Facades Stamp
            txtStamp.SetOrigin(50, 50);
            // Apply to every page
            pdfStamp.AddStamp(txtStamp);

            // ----- Image stamp (applied to all pages) -----
            var imgStamp = new Stamp();
            imgStamp.BindImage(imagePath);
            imgStamp.Quality = 0;    // lowest quality as requested
            imgStamp.SetOrigin(100, 100);
            pdfStamp.AddStamp(imgStamp);

            // Save the stamped PDF
            pdfStamp.Save(outputPath);
            pdfStamp.Close();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
