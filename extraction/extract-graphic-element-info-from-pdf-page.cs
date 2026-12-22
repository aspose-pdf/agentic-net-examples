// Extract Graphic Elements from PDF Page to JSON
//
// Demonstrates how to use Aspose.Pdf to collect vector graphic elements from page 5 of a PDF,
// retrieve their operators, bounding rectangle and position, and serialize the data to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // operator types used by GraphicElement
using Aspose.Pdf.Vector;   // GraphicsAbsorber and GraphicElement live here

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 5 pages (Aspose.Pdf pages are 1‑based)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document has fewer than 5 pages.");
                return;
            }

            Page page = doc.Pages[5];

            // Use GraphicsAbsorber (in Aspose.Pdf.Vector) to collect vector graphic elements
            var graphicInfoList = new List<object>();
            using (var absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page); // extracts all GraphicElement objects on the page

                foreach (GraphicElement element in absorber.Elements)
                {
                    // Extract operator type names
                    var operatorNames = new List<string>();
                    foreach (var op in element.Operators)
                    {
                        operatorNames.Add(op.GetType().Name);
                    }

                    // Rectangle and Position are part of the core Aspose.Pdf model
                    Aspose.Pdf.Rectangle rect = element.Rectangle;
                    Aspose.Pdf.Point pos = element.Position;

                    var graphicInfo = new
                    {
                        Operators = operatorNames,
                        Rectangle = new
                        {
                            LLX = rect.LLX,
                            LLY = rect.LLY,
                            URX = rect.URX,
                            URY = rect.URY
                        },
                        Position = new
                        {
                            X = pos.X,
                            Y = pos.Y
                        }
                    };

                    graphicInfoList.Add(graphicInfo);
                }
            }

            // Serialize the collected data to indented JSON
            string json = JsonSerializer.Serialize(graphicInfoList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(outputPath, json);
            Console.WriteLine($"Graphic element data saved to '{outputPath}'.");
        }
    }
}
