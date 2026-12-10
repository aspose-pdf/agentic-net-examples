// Sanitize PDF by Converting Pages to Images
//
// Loads a PDF, renders each page to a PNG image at 150 DPI, and rebuilds a new PDF containing only
// those images, effectively sanitizing the document.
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
        const string outputPath = "sanitized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF
            using (Document srcDoc = new Document(inputPath))
            {
                // Create a new empty document that will contain the image‑only pages
                using (Document sanitizedDoc = new Document())
                {
                    // Iterate over each page of the source PDF
                    foreach (Page srcPage in srcDoc.Pages)
                    {
                        // Render the current page to an image (PNG) at 150 DPI
                        using (MemoryStream imgStream = new MemoryStream())
                        {
                            var resolution = new Resolution(150);
                            var pngDevice = new PngDevice(resolution);
                            pngDevice.Process(srcPage, imgStream);
                            imgStream.Position = 0; // reset for reading

                            // Add a new page to the sanitized document
                            Page newPage = sanitizedDoc.Pages.Add();

                            // Preserve the original page dimensions
                            newPage.PageInfo.Width = srcPage.PageInfo.Width;
                            newPage.PageInfo.Height = srcPage.PageInfo.Height;

                            // Insert the rendered image and stretch it to fill the page
                            var image = new Image
                            {
                                ImageStream = imgStream,
                                FixWidth = newPage.PageInfo.Width,
                                FixHeight = newPage.PageInfo.Height,
                                IsApplyResolution = true
                            };
                            newPage.Paragraphs.Add(image);
                        }
                    }

                    // Save the resulting PDF that now contains only images
                    sanitizedDoc.Save(outputPath);
                }
            }

            Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
