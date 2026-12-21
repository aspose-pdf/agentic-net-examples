// Convert PNG to PDF with Matching Page Size
//
// Shows how to load a PNG, compute its size and DPI, set the PDF page dimensions to match, and
// embed the image while preserving resolution using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for reading PNG dimensions
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string pngPath = "image.png";
        const string pdfPath = "output.pdf";

        if (!File.Exists(pngPath))
        {
            Console.Error.WriteLine($"Input file not found: {pngPath}");
            return;
        }

        // Load the PNG with System.Drawing to obtain its pixel size and DPI.
        using (var bitmap = new Bitmap(pngPath))
        {
            // Convert pixel dimensions to points (1 point = 1/72 inch).
            double imgWidthPoints  = bitmap.Width  * 72.0 / bitmap.HorizontalResolution;
            double imgHeightPoints = bitmap.Height * 72.0 / bitmap.VerticalResolution;

            // Create a new PDF document.
            using (Document pdfDoc = new Document())
            {
                // Add a blank page.
                Page page = pdfDoc.Pages.Add();

                // Set the page size to match the image size (in points).
                page.PageInfo.Width  = imgWidthPoints;
                page.PageInfo.Height = imgHeightPoints;

                // Add the image to the page.  FixWidth/FixHeight are also expressed in points.
                Aspose.Pdf.Image img = new Aspose.Pdf.Image
                {
                    File      = pngPath,
                    FixWidth  = imgWidthPoints,
                    FixHeight = imgHeightPoints,
                    // Preserve the original DPI when rendering.
                    IsApplyResolution = true
                };
                page.Paragraphs.Add(img);

                // Save the PDF.
                pdfDoc.Save(pdfPath);
            }
        }

        Console.WriteLine($"PNG converted to PDF: {pdfPath}");
    }
}
