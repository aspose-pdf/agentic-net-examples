using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "presentation.pdf";
        const string outputPdf = "pres_q30.pdf";
        const string stampImage = "stamp.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }
        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        // Configure the image stamp via Aspose.Pdf.Facades.Stamp
        var stamp = new Aspose.Pdf.Facades.Stamp();
        stamp.BindImage(stampImage);               // source image
        // Note: ImageQuality is not supported on Aspose.Pdf.Facades.Stamp.
        // If JPEG quality control is required, use a device class (e.g., JpegDevice).
        stamp.SetOrigin(50, 50);                    // lower‑left corner (X, Y)
        stamp.SetImageSize(100, 100);               // width & height in points
        stamp.Pages = new[] { 2, 3, 4 };            // target pages
        stamp.IsBackground = false;                // place stamp in front of content
        stamp.Opacity = 1.0f;                       // fully opaque (default)

        // Apply the stamp to the PDF
        using (var pdfStamp = new PdfFileStamp())
        {
            pdfStamp.BindPdf(inputPdf);
            pdfStamp.AddStamp(stamp);               // single‑argument overload
            pdfStamp.Save(outputPdf);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
    }
}
