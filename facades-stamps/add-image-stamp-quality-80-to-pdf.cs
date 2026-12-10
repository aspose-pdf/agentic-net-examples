// Add Image Stamp with Quality 80 to PDF
//
// Demonstrates loading a PDF with PdfFileStamp, re‑encoding an image to JPEG at quality 80,
// applying the image stamp to all pages, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "contract.pdf";
        const string stampImage = "stamp.png"; // path to the image to be used as stamp
        const string outputPdf = "contract_q80.pdf";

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

        // Re‑encode the source image to JPEG with the required quality (80).
        // PdfFileStamp.Stamp does not expose an ImageQuality property, so we
        // pre‑process the image and bind the resulting JPEG.
        string tempJpeg = Path.GetTempFileName();
        try
        {
            using (Image src = Image.FromFile(stampImage))
            using (Bitmap bmp = new Bitmap(src))
            {
                ImageCodecInfo jpegEncoder = GetEncoder(ImageFormat.Jpeg);
                EncoderParameters encParams = new EncoderParameters(1);
                encParams.Param[0] = new EncoderParameter(Encoder.Quality, 80L);
                bmp.Save(tempJpeg, jpegEncoder, encParams);
            }

            using (PdfFileStamp stamper = new PdfFileStamp())
            {
                // Load the source PDF
                stamper.BindPdf(inputPdf);

                // Configure the image stamp
                Stamp stamp = new Stamp();
                stamp.BindImage(tempJpeg);
                // Optional: position, size, opacity, etc.
                // stamp.SetOrigin(50, 50);
                // stamp.SetImageSize(200, 100);
                // stamp.Opacity = 0.8f;

                // Apply the stamp to all pages (default behaviour)
                stamper.AddStamp(stamp);

                // Save the resulting PDF
                stamper.Save(outputPdf);
            }

            Console.WriteLine($"Stamped PDF saved to '{outputPdf}'.");
        }
        finally
        {
            // Clean up the temporary JPEG file
            if (File.Exists(tempJpeg))
                File.Delete(tempJpeg);
        }
    }

    private static ImageCodecInfo GetEncoder(ImageFormat format)
    {
        foreach (var codec in ImageCodecInfo.GetImageDecoders())
        {
            if (codec.FormatID == format.Guid)
                return codec;
        }
        return null;
    }
}
