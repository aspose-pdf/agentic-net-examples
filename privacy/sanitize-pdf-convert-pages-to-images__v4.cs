// Sanitize PDF by Converting Pages to Images (200 DPI)
//
// Loads a PDF, rasterizes each page to a 200 DPI JPEG image, inserts the images into a new PDF
// document, and saves the sanitized result.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.Collections.Generic;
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

        // Load the source PDF
        using (Document srcDoc = new Document(inputPath))
        {
            // Destination document will contain rasterized pages
            Document destDoc = new Document();

            // Keep image streams alive until the document is saved
            List<MemoryStream> imageStreams = new List<MemoryStream>();

            // Iterate over all pages (1‑based indexing)
            for (int i = 1; i <= srcDoc.Pages.Count; i++)
            {
                // Render the current page to an image with 200 DPI
                MemoryStream imgStream = new MemoryStream();
                Resolution resolution = new Resolution(200);
                JpegDevice jpegDevice = new JpegDevice(resolution);
                jpegDevice.Process(srcDoc.Pages[i], imgStream);
                imgStream.Position = 0;

                // Store the stream so it stays open for the lifetime of the document
                imageStreams.Add(imgStream);

                // Add a new page to the destination document
                Page newPage = destDoc.Pages.Add();

                // Create an Aspose.Pdf.Image and feed it the stream via ImageStream property
                Image pdfImage = new Image();
                pdfImage.ImageStream = imgStream;
                // Scale the image to fill the page (optional – adjust as needed)
                pdfImage.FixWidth = newPage.PageInfo.Width;
                pdfImage.FixHeight = newPage.PageInfo.Height;
                pdfImage.IsApplyResolution = true; // honour the DPI of the source image

                newPage.Paragraphs.Add(pdfImage);
            }

            // Save the rasterized (sanitized) PDF
            destDoc.Save(outputPath);
            Console.WriteLine($"Sanitized PDF saved to '{outputPath}'.");

            // Dispose the image streams after the document has been saved
            foreach (var ms in imageStreams)
                ms.Dispose();
        }
    }
}
