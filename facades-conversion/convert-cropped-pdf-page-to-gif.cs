// Convert PDF Page 5 to GIF Using CropBox
//
// Demonstrates loading a PDF, setting a CropBox on page 5, and using PdfConverter to rasterize that
// page into a GIF image.
//
// Aspose.PDF for .NET 26.12.0 example (Facades conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Devices; // for Resolution and image devices
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputGif = "page5.gif";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Load the PDF document and set the CropBox for page 5
        Document pdfDocument = new Document(pdfPath);
        // lower‑left x, lower‑left y, upper‑right x, upper‑right y
        pdfDocument.Pages[5].CropBox = new Aspose.Pdf.Rectangle(100, 200, 500, 800);

        // Use PdfConverter to rasterize the page. The converter respects the CropBox by default,
        // so we do not need to set a CoordinateType (the property no longer exists in recent versions).
        using (PdfConverter converter = new PdfConverter())
        {
            converter.BindPdf(pdfDocument);
            //converter.CoordinateType = CoordinateType.CropBox; // <-- removed: not available in current API
            converter.StartPage = 5;
            converter.EndPage = 5;
            converter.Resolution = new Resolution(150);

            // Convert the selected page(s) to an intermediate TIFF file
            converter.DoConvert();
            string tempTiffPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".tiff");
            converter.SaveAsTIFF(tempTiffPath);

            // Re‑encode the TIFF as GIF using System.Drawing
            using (System.Drawing.Image tiffImage = System.Drawing.Image.FromFile(tempTiffPath))
            {
                tiffImage.Save(outputGif, ImageFormat.Gif);
            }

            // Clean up the temporary TIFF file
            File.Delete(tempTiffPath);
        }

        Console.WriteLine($"Page 5 exported to GIF: {outputGif}");
    }
}
