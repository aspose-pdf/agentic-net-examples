// Merge First Page Layers into a Custom OCG
//
// Loads a PDF, collects all optional content groups (layers) on the first page, merges them into a
// new custom OCG with a specified ID, and saves the result.
//
// Aspose.PDF for .NET 26.11.0 example (Layers), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "merged_layers.pdf";
        const string newOcgId = "customOCG";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            if (doc.Pages.Count < 1)
                throw new InvalidOperationException("The PDF contains no pages.");

            Page firstPage = doc.Pages[1];

            // Collect the names of all existing layers (optional content groups) on the first page
            string[] existingLayerNames = firstPage.Layers?
                .Select(l => l.Name)
                .ToArray() ?? Array.Empty<string>();

            // Merge each existing layer into the new custom OCG.
            // The MergeLayers method will create the target OCG if it does not already exist.
            foreach (string layerName in existingLayerNames)
            {
                firstPage.MergeLayers(layerName, newOcgId);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with merged layers to '{outputPath}'.");
    }
}
