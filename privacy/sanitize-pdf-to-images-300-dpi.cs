// Sanitize PDF by Rendering Pages to 300 DPI Images
//
// Loads a PDF, converts each page to a 300‑DPI PNG image, stamps the image onto a new blank page to
// remove original content, and saves the sanitized PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Devices;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "sanitized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the original PDF
        using (Document srcDoc = new Document(inputPath))
        {
            // Create a new document that will contain one image per original page
            using (Document sanitizedDoc = new Document())
            {
                // Preserve the original page size for each new page
                var pageInfo = srcDoc.Pages[1].PageInfo;
                double pageWidth = pageInfo.Width;
                double pageHeight = pageInfo.Height;

                // Iterate through each page of the source document
                for (int i = 1; i <= srcDoc.Pages.Count; i++)
                {
                    // Render the source page to an image (PNG) at 300 DPI using PngDevice
                    using (MemoryStream imgStream = new MemoryStream())
                    {
                        var pngDevice = new PngDevice(300, 300);
                        pngDevice.Process(srcDoc.Pages[i], imgStream);
                        imgStream.Position = 0;

                        // Create an ImageStamp from the image stream
                        ImageStamp imgStamp = new ImageStamp(imgStream)
                        {
                            // Fit the image to the original page dimensions
                            Width = pageWidth,
                            Height = pageHeight,
                            // Align to the lower‑left corner (origin) of the page
                            HorizontalAlignment = HorizontalAlignment.Left,
                            VerticalAlignment = VerticalAlignment.Bottom,
                            // No margins – image should cover the whole page
                            BottomMargin = 0,
                            LeftMargin = 0
                        };

                        // Add a new blank page to the sanitized document and stamp the image onto it
                        Page newPage = sanitizedDoc.Pages.Add();
                        newPage.AddStamp(imgStamp);
                    }
                }

                // Save the sanitized PDF
                sanitizedDoc.Save(outputPath);
            }
        }

        Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
    }
}
