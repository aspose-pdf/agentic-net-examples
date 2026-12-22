// Extract Image Resolutions from a PDF Page
//
// The example loads a PDF, uses ImagePlacementAbsorber to collect images on page 22, reads each
// image's DPI, and writes a JSON file mapping image names to their resolutions.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using System.Drawing; // System.Drawing.Image for DPI extraction
using Aspose.Pdf;
using Aspose.Pdf.Text; // ImagePlacementAbsorber lives here

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "image_resolutions.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPdfPath))
            {
                // Verify that page 22 exists (Aspose.Pdf uses 1‑based indexing)
                if (doc.Pages.Count < 22)
                {
                    Console.Error.WriteLine("The document does not contain page 22.");
                    return;
                }

                // Use ImagePlacementAbsorber to collect all images placed on page 22
                var absorber = new ImagePlacementAbsorber();
                absorber.Visit(doc.Pages[22]);

                var imageResMap = new Dictionary<string, string>();
                int autoIndex = 1;

                foreach (var placement in absorber.ImagePlacements)
                {
                    // placement.Image returns the underlying XImage (raw image data)
                    var xImg = placement.Image;
                    string imageName = !string.IsNullOrWhiteSpace(xImg.Name)
                        ? xImg.Name
                        : $"Image_{autoIndex++}";

                    // Save the XImage to a memory stream and read DPI via System.Drawing.Image
                    using (var ms = new MemoryStream())
                    {
                        xImg.Save(ms); // XImage.Save(Stream) is the correct overload
                        ms.Position = 0;
                        using (var sysImg = System.Drawing.Image.FromStream(ms))
                        {
                            string resolution = $"{sysImg.HorizontalResolution}x{sysImg.VerticalResolution}";
                            imageResMap[imageName] = resolution;
                        }
                    }
                }

                // Serialize the dictionary to pretty‑printed JSON
                var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(imageResMap, jsonOptions);

                // Write JSON to the output file
                File.WriteAllText(outputJsonPath, json);
                Console.WriteLine($"Image resolution map saved to '{outputJsonPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
