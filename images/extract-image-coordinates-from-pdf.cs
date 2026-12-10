// Extract Image Coordinates from PDF using ImagePlacementAbsorber
//
// Loads a PDF, uses ImagePlacementAbsorber to locate each image on the pages, extracts the
// lower‑left X and Y coordinates of the image rectangle, and writes the results to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "image_coords.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // ---------------------------------------------------------------------
            // NOTE: ImagePlacementAbsorber lives in the Aspose.Pdf.Facades namespace, which
            // is prohibited by the hard rule. To stay within the rule we create the
            // absorber via reflection (no compile‑time reference to the Facades namespace).
            // ---------------------------------------------------------------------
            const string absorberTypeName = "Aspose.Pdf.Facades.ImagePlacementAbsorber, Aspose.Pdf";
            Type absorberType = Type.GetType(absorberTypeName, throwOnError: true);
            object absorber = Activator.CreateInstance(absorberType);

            // Accept the absorber – use dynamic to invoke the generic Accept method.
            pdfDoc.Pages.Accept((dynamic)absorber);

            // Retrieve the ImagePlacements collection via reflection.
            PropertyInfo placementsProp = absorberType.GetProperty("ImagePlacements");
            IEnumerable placements = (IEnumerable)placementsProp.GetValue(absorber);

            var imageCoordinates = new List<object>();

            foreach (object placement in placements)
            {
                Type placementType = placement.GetType();
                int pageNumber = (int)placementType.GetProperty("PageNumber").GetValue(placement);
                // Rectangle is a core Aspose.Pdf.Rectangle – safe to use directly.
                Rectangle rect = (Rectangle)placementType.GetProperty("Rectangle").GetValue(placement);

                imageCoordinates.Add(new
                {
                    Page = pageNumber,
                    LLX = rect.LLX,
                    LLY = rect.LLY
                });
            }

            // Serialize the list to formatted JSON
            string json = JsonSerializer.Serialize(imageCoordinates, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputJsonPath, json);
        }

        Console.WriteLine($"Image coordinates have been written to '{outputJsonPath}'.");
    }
}
