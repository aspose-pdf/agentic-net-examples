// Rasterize PDF Pages to Images and Sanitize PDF
//
// Loads a PDF, converts each page to a 72‑DPI JPEG image, rebuilds a new PDF with those images,
// removes annotations and private metadata, and saves the sanitized document.
//
// Aspose.PDF for .NET 26.11.0 example (Privacy), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Devices;
using Aspose.Pdf.Optimization;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the source PDF
        Document srcDoc = new Document(inputPath);

        // Create a new PDF that will contain rasterized pages
        Document resultDoc = new Document();

        // Iterate over each page, rasterize it to an image (72 DPI) and place the image on a new page
        foreach (Page srcPage in srcDoc.Pages)
        {
            // Render the source page to a JPEG image at 72 DPI
            using (MemoryStream imgStream = new MemoryStream())
            {
                var jpegDevice = new JpegDevice(new Resolution(72, 72));
                jpegDevice.Process(srcPage, imgStream);
                imgStream.Position = 0;

                // Add a new blank page to the result document with the same size as the source page
                Page newPage = resultDoc.Pages.Add();
                newPage.PageInfo.Width = srcPage.PageInfo.Width;
                newPage.PageInfo.Height = srcPage.PageInfo.Height;

                // Stamp the rendered image onto the new page, scaling it to fill the page
                ImageStamp imgStamp = new ImageStamp(imgStream)
                {
                    Width = newPage.PageInfo.Width,
                    Height = newPage.PageInfo.Height,
                    // Position at the lower‑left corner (default) using XIndent/YIndent
                    XIndent = 0,
                    YIndent = 0
                };
                newPage.AddStamp(imgStamp);
            }
        }

        // ---------- Sanitization (remove annotations and private metadata) ----------
        // Remove all annotations from each page
        foreach (Page page in resultDoc.Pages)
        {
            page.Annotations.Clear();
        }

        // Remove metadata and private information using OptimizationOptions
        var opt = new OptimizationOptions
        {
            RemovePrivateInfo = true,
            RemoveUnusedObjects = true,
            RemoveUnusedStreams = true
        };
        resultDoc.OptimizeResources(opt);

        // Save the processed PDF
        resultDoc.Save(outputPath);

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}
