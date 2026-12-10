// Crop Image and Add to PDF
//
// Shows how to load a PDF, crop a region from an image using System.Drawing, embed the cropped
// image into a PDF page, and save the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // For image cropping (System.Drawing)
using Aspose.Pdf; // Core Aspose.Pdf namespace

// Aliases to avoid ambiguous type names
using PdfImage = Aspose.Pdf.Image;
using SysImage = System.Drawing.Image;
using SysRectangle = System.Drawing.Rectangle;
using PdfRectangle = Aspose.Pdf.Rectangle;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string sourceImgPath = "source.jpg";
        const string outputPdfPath = "output.pdf";

        // Verify files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(sourceImgPath))
        {
            Console.Error.WriteLine($"Source image not found: {sourceImgPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Load the original image (System.Drawing.Image)
            using (SysImage originalImg = SysImage.FromFile(sourceImgPath))
            {
                // Define the crop rectangle (Aspose.Pdf.Rectangle – uses PDF coordinate system)
                PdfRectangle cropRect = new PdfRectangle(100, 100, 200, 150);

                // Perform the crop using GDI+ (System.Drawing)
                int cropWidth = (int)cropRect.Width;
                int cropHeight = (int)cropRect.Height;
                using (Bitmap croppedBmp = new Bitmap(cropWidth, cropHeight))
                {
                    using (Graphics g = Graphics.FromImage(croppedBmp))
                    {
                        // Destination rectangle (full bitmap)
                        SysRectangle destRect = new SysRectangle(0, 0, cropWidth, cropHeight);
                        // Source rectangle – convert PDF rectangle to System.Drawing.Rectangle
                        SysRectangle srcRect = new SysRectangle(
                            (int)cropRect.LLX,
                            (int)cropRect.LLY,
                            cropWidth,
                            cropHeight);
                        g.DrawImage(originalImg, destRect, srcRect, GraphicsUnit.Pixel);
                    }

                    // Save the cropped bitmap to a memory stream in a format Aspose.Pdf can read (PNG)
                    using (MemoryStream croppedStream = new MemoryStream())
                    {
                        croppedBmp.Save(croppedStream, System.Drawing.Imaging.ImageFormat.Png);
                        croppedStream.Position = 0; // Reset for reading

                        // Create an Aspose.Pdf Image object from the stream (use ImageStream property)
                        PdfImage pdfImg = new PdfImage();
                        pdfImg.ImageStream = croppedStream;
                        // Optional: set explicit dimensions (points). Adjust as needed.
                        pdfImg.FixWidth = cropRect.Width;   // 100 points in this example
                        pdfImg.FixHeight = cropRect.Height; // 50 points in this example

                        // Add the image to the first page (pages are 1‑based)
                        Page firstPage = pdfDoc.Pages[1];
                        firstPage.Paragraphs.Add(pdfImg);
                    }
                }
            }

            // Save the modified PDF
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Cropped image added and PDF saved to '{outputPdfPath}'.");
    }
}
