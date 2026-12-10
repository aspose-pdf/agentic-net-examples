// Extract Image Placement Information from PDF
//
// Opens a PDF, uses ImagePlacementAbsorber to collect each image's name and its placement
// rectangle, and writes the mapping to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Text; // ImagePlacementAbsorber lives here

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "image_placements.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Absorb image placement information from all pages
            ImagePlacementAbsorber absorber = new ImagePlacementAbsorber();
            doc.Pages.Accept(absorber); // Accept is on the PageCollection, not Document

            // Prepare a dictionary to hold image name -> rectangle mapping
            var imageMap = new Dictionary<string, object>();

            foreach (ImagePlacement placement in absorber.ImagePlacements)
            {
                // Image name (may be null for unnamed images). Use XImage.Name instead of the removed ImageInfo.
                string imageName = placement.Image?.Name ?? $"Unnamed_{Guid.NewGuid()}";

                // Rectangle coordinates (Aspose.Pdf.Rectangle)
                Aspose.Pdf.Rectangle rect = placement.Rectangle;

                // Store rectangle as an anonymous object for clear JSON structure
                var rectInfo = new
                {
                    LowerLeftX = rect.LLX,
                    LowerLeftY = rect.LLY,
                    UpperRightX = rect.URX,
                    UpperRightY = rect.URY
                };

                // If the same image appears multiple times, keep the last occurrence
                imageMap[imageName] = rectInfo;
            }

            // Serialize the dictionary to JSON with indentation
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(imageMap, jsonOptions);

            // Write JSON to the output file
            File.WriteAllText(outputJsonPath, json);
            Console.WriteLine($"Image placement data saved to '{outputJsonPath}'.");
        }
    }
}
