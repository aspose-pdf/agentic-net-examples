// Rasterize PDF Pages and Save Sanitized PDF
//
// Loads a PDF, rasterizes each page to a JPEG image at 200 DPI, embeds the images into a new PDF,
// and saves the resulting sanitized document.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "sanitized_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the source PDF
        using (Document srcDoc = new Document(inputPath))
        {
            // Create a new PDF that will contain rasterized pages
            using (Document rasterizedDoc = new Document())
            {
                // Define the rasterization resolution (200 DPI)
                var resolution = new Resolution(200);

                // Iterate over each page, convert it to an image, and embed the image into a new page
                foreach (Page srcPage in srcDoc.Pages)
                {
                    // Render the current page to a JPEG image in memory
                    using (var imgStream = new MemoryStream())
                    {
                        // JpegDevice expects integer dimensions; cast from double.
                        var jpegDevice = new JpegDevice((int)srcPage.PageInfo.Width, (int)srcPage.PageInfo.Height, resolution);
                        jpegDevice.Process(srcPage, imgStream);
                        imgStream.Position = 0; // Reset stream for reading

                        // Add a new page to the output document and place the image on it
                        Page outPage = rasterizedDoc.Pages.Add();
                        var image = new Image { ImageStream = imgStream };
                        outPage.Paragraphs.Add(image);
                    }
                }

                // Save the rasterized (sanitized) PDF
                rasterizedDoc.Save(outputPath);
            }
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}
