// Extract Image Placement Coordinates from PDF
//
// Opens a PDF, uses Aspose.Pdf's ImagePlacementAbsorber to retrieve the lower‑left X (LLX) and Y
// (LLY) coordinates of each image on every page, and saves the results as a JSON array.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;

// Model for JSON output
public class ImagePlacementInfo
{
    public double Llx { get; set; }
    public double Lly { get; set; }
}

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputJson = "image_placements.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Collect image placement coordinates from all pages
        List<ImagePlacementInfo> placements = new List<ImagePlacementInfo>();

        // Document must be disposed deterministically
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                // Absorb image placement information for the current page
                ImagePlacementAbsorber absorber = new ImagePlacementAbsorber();
                doc.Pages[pageIndex].Accept(absorber);

                // Each ImagePlacement provides a Rectangle with LLX/LLY
                foreach (ImagePlacement placement in absorber.ImagePlacements)
                {
                    Aspose.Pdf.Rectangle rect = placement.Rectangle;
                    placements.Add(new ImagePlacementInfo
                    {
                        Llx = rect.LLX,
                        Lly = rect.LLY
                    });
                }
            }
        }

        // Serialize the list to a formatted JSON array
        string json = JsonSerializer.Serialize(
            placements,
            new JsonSerializerOptions { WriteIndented = true });

        // Write JSON to file
        File.WriteAllText(outputJson, json);
        Console.WriteLine($"Image placement data saved to '{outputJson}'.");
    }
}