// Add Image and Text Stamps with Background/Foreground Layers
//
// Demonstrates loading a PDF, applying a foreground image stamp and a background rotated text
// stamp, and saving the resulting layered PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using System.Drawing;

class Program
{
    static void Main()
    {
        const string inputPdf   = "brochure.pdf";
        const string outputPdf  = "layered.pdf";
        const string imagePath  = "stampImage.png";   // image to be used as foreground stamp
        const string textStamp  = "Confidential";    // text to be used as background stamp

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image stamp not found: {imagePath}");
            return;
        }

        // ------------------------------------------------------------
        // 1. Initialise PdfFileStamp and bind the source PDF
        // ------------------------------------------------------------
        using (PdfFileStamp pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);

            // --------------------------------------------------------
            // 2. Add image stamp (foreground)
            // --------------------------------------------------------
            var imgStamp = new Stamp();
            imgStamp.BindImage(imagePath);
            // Size of the image stamp (points). Adjust as needed.
            imgStamp.SetImageSize(100f, 100f);
            // Position – top‑right corner (example coordinates). Adjust for your page size.
            imgStamp.SetOrigin(500f, 750f);
            imgStamp.IsBackground = false; // foreground
            pdfStamp.AddStamp(imgStamp);

            // --------------------------------------------------------
            // 3. Add text stamp (background)
            // --------------------------------------------------------
            // FormattedText is the facade way to describe a text stamp.
            var formatted = new FormattedText(
                textStamp,
                System.Drawing.Color.FromArgb(204, 204, 204),               // light gray (RGB 0.8,0.8,0.8)
                Aspose.Pdf.Facades.FontStyle.Helvetica,                     // fully‑qualified FontStyle
                EncodingType.Winansi,
                false,                                                    // not bold (style handled by FontStyle if needed)
                48);

            var txtStamp = new Stamp();
            txtStamp.BindLogo(formatted);
            // Position – centre of the page (example coordinates). Adjust as needed.
            txtStamp.SetOrigin(200f, 400f);
            txtStamp.IsBackground = true; // background
            txtStamp.Rotation = 45f;       // rotate 45 degrees
            pdfStamp.AddStamp(txtStamp);

            // --------------------------------------------------------
            // 4. Save the layered PDF
            // --------------------------------------------------------
            pdfStamp.Save(outputPdf);
        }

        Console.WriteLine($"Layered PDF saved to '{outputPdf}'.");
    }
}
