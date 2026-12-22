// Extract PDF Images and Save as GIF
//
// Loads a PDF with Aspose.Pdf, iterates through each page's images, converts each image to a
// System.Drawing.Bitmap, and saves it as a GIF file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using System.Drawing;                 // System.Drawing.Bitmap is required for GIF conversion
using System.Drawing.Imaging;        // ImageFormat.Gif

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputFolder  = "TableBorderGifs";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            int imageCounter = 1;

            // Pages are 1‑based in Aspose.Pdf
            for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
            {
                Page page = pdfDoc.Pages[pageNum];

                // Iterate over all images on the page (XImageCollection is not a dictionary)
                foreach (XImage xImg in page.Resources.Images)
                {
                    // Save the XImage to a memory stream
                    using (MemoryStream imgStream = new MemoryStream())
                    {
                        xImg.Save(imgStream);
                        imgStream.Position = 0; // Reset stream position before reading

                        // Load the image into a System.Drawing.Bitmap
                        using (Bitmap bmp = new Bitmap(imgStream))
                        {
                            // Construct a unique file name for each image
                            string gifPath = Path.Combine(
                                outputFolder,
                                $"page{pageNum}_img{imageCounter}.gif");

                            // Save the bitmap as a GIF file
                            bmp.Save(gifPath, ImageFormat.Gif);
                            Console.WriteLine($"Saved GIF: {gifPath}");
                        }
                    }

                    imageCounter++;
                }
            }
        }

        Console.WriteLine("All table border images have been saved as GIF files.");
    }
}