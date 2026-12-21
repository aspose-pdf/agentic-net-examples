// Convert Multi‑frame TIFF to Multi‑page PDF
//
// Shows how to iterate through each frame of a multi‑page TIFF, encode each frame to a memory
// stream, add it as an Aspose.Pdf.Image to a new PDF page, and save the resulting multi‑page PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Image
using System.Drawing.Imaging;
using Aspose.Pdf;

// Alias ambiguous types to avoid CS0104 errors
using SysImage = System.Drawing.Image;
using PdfImage = Aspose.Pdf.Image;

class Program
{
    static void Main()
    {
        const string tiffPath = "input.tif";
        const string pdfPath  = "output.pdf";

        if (!File.Exists(tiffPath))
        {
            Console.Error.WriteLine($"File not found: {tiffPath}");
            return;
        }

        // Load the multi‑frame TIFF using the System.Drawing.Image alias
        using (SysImage tiffImage = SysImage.FromFile(tiffPath))
        {
            // Determine the frame dimension (usually Page)
            FrameDimension dimension = new FrameDimension(tiffImage.FrameDimensionsList[0]);
            int frameCount = tiffImage.GetFrameCount(dimension);

            // Create a new PDF document
            using (Document pdfDoc = new Document())
            {
                for (int i = 0; i < frameCount; i++)
                {
                    // Select the current frame
                    tiffImage.SelectActiveFrame(dimension, i);

                    // Encode the frame to a memory stream (PNG keeps lossless quality)
                    using (MemoryStream ms = new MemoryStream())
                    {
                        tiffImage.Save(ms, ImageFormat.Png);
                        ms.Position = 0; // Reset stream position for reading

                        // Add a new page for this frame
                        Page page = pdfDoc.Pages.Add();

                        // Create an Aspose.Pdf.Image (aliased as PdfImage) and attach the stream
                        PdfImage pdfImg = new PdfImage
                        {
                            ImageStream = ms,
                            // Scale the image to fill the page (optional)
                            FixWidth    = page.PageInfo.Width,
                            FixHeight   = page.PageInfo.Height
                        };

                        // Add the image to the page content
                        page.Paragraphs.Add(pdfImg);
                    }
                }

                // Save the assembled PDF
                pdfDoc.Save(pdfPath);
            }
        }

        Console.WriteLine($"TIFF successfully converted to PDF: {pdfPath}");
    }
}
