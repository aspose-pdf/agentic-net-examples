// Extract Image Placement Rectangles and Compute Bounding Box from PDF
//
// Loads a PDF, uses ImagePlacementAbsorber to collect all image placement rectangles, calculates
// the overall bounding box, and outputs the data as JSON.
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
    // Simple DTO for JSON serialization
    private class RectDto
    {
        public double Llx { get; set; }
        public double Lly { get; set; }
        public double Urx { get; set; }
        public double Ury { get; set; }

        // Parameter‑less constructor ensures non‑nullable warning is cleared
        public RectDto() { }
    }

    private class ResultDto
    {
        public List<RectDto> ImagePlacements { get; set; }
        public RectDto TotalBoundingBox { get; set; }

        public ResultDto()
        {
            ImagePlacements = new List<RectDto>();
            TotalBoundingBox = new RectDto();
        }
    }

    static void Main()
    {
        const string inputPath = "input.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Absorb image placement information from all pages
            ImagePlacementAbsorber absorber = new ImagePlacementAbsorber();
            doc.Pages.Accept(absorber);

            var placements = new List<RectDto>();

            // Initialize bounding box extremes
            double minLlx = double.MaxValue;
            double minLly = double.MaxValue;
            double maxUrx = double.MinValue;
            double maxUry = double.MinValue;

            // Iterate over each detected image placement using type inference (var)
            foreach (var info in absorber.ImagePlacements)
            {
                // The rectangle is of type Aspose.Pdf.Rectangle
                Rectangle rect = info.Rectangle;

                // Store individual rectangle
                placements.Add(new RectDto
                {
                    Llx = rect.LLX,
                    Lly = rect.LLY,
                    Urx = rect.URX,
                    Ury = rect.URY
                });

                // Update total bounding box
                if (rect.LLX < minLlx) minLlx = rect.LLX;
                if (rect.LLY < minLly) minLly = rect.LLY;
                if (rect.URX > maxUrx) maxUrx = rect.URX;
                if (rect.URY > maxUry) maxUry = rect.URY;
            }

            // Prepare result object
            ResultDto result = new ResultDto
            {
                ImagePlacements = placements,
                TotalBoundingBox = new RectDto
                {
                    Llx = minLlx == double.MaxValue ? 0 : minLlx,
                    Lly = minLly == double.MaxValue ? 0 : minLly,
                    Urx = maxUrx == double.MinValue ? 0 : maxUrx,
                    Ury = maxUry == double.MinValue ? 0 : maxUry
                }
            };

            // Serialize to JSON with indentation
            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });

            // Output JSON to console (could be written to a file if needed)
            Console.WriteLine(json);
        }
    }
}
