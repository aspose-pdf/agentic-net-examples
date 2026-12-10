// Extract Image Information from PDF using ImagePlacementAbsorber
//
// Loads a PDF, uses ImagePlacementAbsorber to collect all image placements, and extracts each
// image's name, size, DPI, and page number into a JSON report.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Text;

class Program
{
    // DTO for JSON serialization
    public class ImageInfo
    {
        public string? ImageName { get; set; }
        public double Width { get; set; }          // points
        public double Height { get; set; }         // points
        public double DpiX { get; set; }
        public double DpiY { get; set; }
        public int PageNumber { get; set; }
    }

    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string jsonReport = "image_report.json";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        var images = new List<ImageInfo>();

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf rule)
            for (int pageIdx = 1; pageIdx <= doc.Pages.Count; pageIdx++)
            {
                Page page = doc.Pages[pageIdx];

                // Absorb image placements on the current page
                ImagePlacementAbsorber absorber = new ImagePlacementAbsorber();
                page.Accept(absorber);

                foreach (ImagePlacement placement in absorber.ImagePlacements)
                {
                    // Image name (may be null for some PDFs)
                    string? name = placement.Image?.Name;

                    // Dimensions are stored in the placement rectangle (points)
                    double width = placement.Rectangle?.Width ?? 0;
                    double height = placement.Rectangle?.Height ?? 0;

                    // DPI information is in the Resolution object
                    double dpiX = placement.Resolution?.X ?? 0;
                    double dpiY = placement.Resolution?.Y ?? 0;

                    // Page number can be taken from the placement itself or the loop index
                    int pageNumber = placement.Page?.Number ?? pageIdx;

                    ImageInfo info = new ImageInfo
                    {
                        ImageName = name,
                        Width = width,
                        Height = height,
                        DpiX = dpiX,
                        DpiY = dpiY,
                        PageNumber = pageNumber
                    };
                    images.Add(info);
                }
            }
        }

        // Serialize the list to formatted JSON
        JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(images, jsonOptions);

        // Write JSON report to file
        File.WriteAllText(jsonReport, json);
        Console.WriteLine($"Image report generated: {jsonReport}");
    }
}
