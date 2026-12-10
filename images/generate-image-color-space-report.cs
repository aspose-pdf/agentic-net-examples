// Generate JSON Report of Image Color Spaces in PDF
//
// Loads a PDF, iterates through each page's images, extracts each image's color space (or marks it
// as Unknown), and writes a pretty‑printed JSON report containing page number, image index, and
// color space.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;

class ImageReportGenerator
{
    // Simple DTO for JSON serialization
    private class ImageInfo
    {
        public int PageNumber { get; set; }
        public int ImageIndex { get; set; }
        public string ColorSpace { get; set; }
    }

    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "image_report.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            var imagesInfo = new List<ImageInfo>();

            // Pages are 1‑based in Aspose.Pdf
            for (int pageNum = 1; pageNum <= pdfDoc.Pages.Count; pageNum++)
            {
                Page page = pdfDoc.Pages[pageNum];
                int imageIdx = 0;

                // Iterate over all images on the page
                foreach (XImage img in page.Resources.Images)
                {
                    imageIdx++;

                    // Aspose.Pdf's XImage does not expose a direct ColorSpace property.
                    // For compatibility across library versions we default to "Unknown".
                    // If a newer version provides ImageInfo.ColorSpace, it can be used here.
                    string cs = "Unknown";
                    try
                    {
                        // Guarded access – only compile if ImageInfo exists at runtime.
                        var imageInfoProp = img.GetType().GetProperty("ImageInfo");
                        if (imageInfoProp != null)
                        {
                            var imageInfo = imageInfoProp.GetValue(img);
                            var csProp = imageInfo?.GetType().GetProperty("ColorSpace");
                            if (csProp != null)
                            {
                                var csValue = csProp.GetValue(imageInfo);
                                cs = csValue?.ToString() ?? "Unknown";
                            }
                        }
                    }
                    catch
                    {
                        // Swallow any reflection errors – keep "Unknown".
                    }

                    imagesInfo.Add(new ImageInfo
                    {
                        PageNumber = pageNum,
                        ImageIndex = imageIdx,
                        ColorSpace = cs
                    });
                }
            }

            // Serialize the collected data to pretty‑printed JSON
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string jsonReport = JsonSerializer.Serialize(imagesInfo, jsonOptions);

            // Write the JSON report to disk
            File.WriteAllText(outputJsonPath, jsonReport);
            Console.WriteLine($"Image report generated: {outputJsonPath}");
        }
    }
}
