// Extract Graphic Element Positions from PDF Page
//
// Demonstrates how to apply Aspose.Pdf's GraphicsAbsorber to page 12 of a PDF, retrieve each
// graphic element's bounding rectangle, and output a JSON map of element identifiers to their
// positions.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Vector; // GraphicsAbsorber lives here

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "graphics_positions.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least 12 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("The document does not contain page 12.");
                return;
            }

            // Get page 12
            Page page12 = doc.Pages[12];

            // Apply GraphicsAbsorber to extract graphic objects (Vector API)
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page12); // Page.Accept does not support GraphicsAbsorber; use Visit

                // Prepare a dictionary to hold ID → position mapping
                var idToPosition = new Dictionary<string, PositionInfo>();

                // Iterate over each extracted graphic element
                foreach (GraphicElement element in absorber.Elements)
                {
                    // GraphicElement does not expose an Id property. Use a deterministic fallback identifier.
                    // Here we combine the element's type name with its hash code to get a reasonably unique key.
                    string id = $"{element.GetType().Name}_{element.GetHashCode()}";
                    Aspose.Pdf.Rectangle bounds = element.Rectangle;

                    idToPosition[id] = new PositionInfo
                    {
                        Llx = bounds.LLX,
                        Lly = bounds.LLY,
                        Urx = bounds.URX,
                        Ury = bounds.URY
                    };
                }

                // Serialize the dictionary to pretty‑printed JSON
                JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(idToPosition, jsonOptions);

                // Write JSON to the output file
                File.WriteAllText(outputJsonPath, json);
                Console.WriteLine($"Graphics positions saved to '{outputJsonPath}'.");
            }
        }
    }

    // Simple POCO representing rectangle coordinates
    private class PositionInfo
    {
        public double Llx { get; set; }
        public double Lly { get; set; }
        public double Urx { get; set; }
        public double Ury { get; set; }
    }
}
