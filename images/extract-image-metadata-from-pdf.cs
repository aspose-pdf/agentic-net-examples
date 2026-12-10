// Extract Image Metadata from PDF using ImagePlacementAbsorber
//
// The example opens a PDF, uses ImagePlacementAbsorber to collect all image placements, extracts
// each image's name, size in points, DPI, and calculates pixel dimensions, then writes a detailed
// JSON report.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string jsonReportPath = "image_report.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Absorb image placement information from all pages
            ImagePlacementAbsorber imgAbsorber = new ImagePlacementAbsorber();
            // Accept works on the PageCollection, not on Document directly
            doc.Pages.Accept(imgAbsorber);

            // Prepare a list to hold image metadata
            var imagesInfo = new List<ImageInfo>();

            foreach (ImagePlacement placement in imgAbsorber.ImagePlacements)
            {
                // Image name – not all PDFs expose a name, so fallback to empty string
                string name = string.Empty;
                if (placement.Image != null)
                {
                    // Aspose.Pdf.Image may have a Name property; use it if available via reflection fallback
                    try
                    {
                        name = placement.Image.Name ?? string.Empty;
                    }
                    catch { /* ignore if property not present */ }
                }

                // Width and height are stored in the placement rectangle (points)
                Aspose.Pdf.Rectangle rect = placement.Rectangle;
                double widthPoints = rect.URX - rect.LLX; // or rect.Width if property exists
                double heightPoints = rect.URY - rect.LLY; // or rect.Height if property exists

                // DPI (resolution) – use the Resolution property (X and Y)
                double dpiX = placement.Resolution?.X ?? 0;
                double dpiY = placement.Resolution?.Y ?? 0;

                // If DPI is zero (unknown), default to 72 DPI to avoid division by zero
                if (dpiX <= 0) dpiX = 72;
                if (dpiY <= 0) dpiY = 72;

                // Calculate pixel dimensions (points are 1/72 inch)
                int widthPixels = (int)Math.Round(widthPoints * dpiX / 72.0);
                int heightPixels = (int)Math.Round(heightPoints * dpiY / 72.0);

                imagesInfo.Add(new ImageInfo
                {
                    Name = name,
                    WidthPoints = widthPoints,
                    HeightPoints = heightPoints,
                    WidthPixels = widthPixels,
                    HeightPixels = heightPixels,
                    DpiX = dpiX,
                    DpiY = dpiY,
                    PageNumber = placement.Page?.Number ?? 0
                });
            }

            // Serialize the list to formatted JSON
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(imagesInfo, jsonOptions);

            // Write the JSON report to disk
            File.WriteAllText(jsonReportPath, json);
            Console.WriteLine($"Image report saved to '{jsonReportPath}'.");
        }
    }

    // Helper class to hold image metadata for JSON serialization
    private class ImageInfo
    {
        public string Name { get; set; }
        public double WidthPoints { get; set; }
        public double HeightPoints { get; set; }
        public int WidthPixels { get; set; }
        public int HeightPixels { get; set; }
        public double DpiX { get; set; }
        public double DpiY { get; set; }
        public int PageNumber { get; set; }
    }
}
