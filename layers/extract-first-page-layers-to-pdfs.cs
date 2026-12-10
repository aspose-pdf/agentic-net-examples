// Extract First Page Layers to Separate PDFs
//
// Loads a PDF, iterates through each layer on the first page, creates a new document containing
// only that layer, and saves each as an individual PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Layers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputFolder = "LayersOutput";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        // Load the source PDF
        using (Document sourceDoc = new Document(inputPath))
        {
            // Get the first page (1‑based indexing)
            Page firstPage = sourceDoc.Pages[1];

            // Iterate over each layer on the first page
            for (int layerIdx = 1; layerIdx <= firstPage.Layers.Count; layerIdx++)
            {
                // Create a new document and add a copy of the first page
                using (Document layerDoc = new Document())
                {
                    // Pages.Add returns the newly added page (a copy of the source page)
                    Page clonedPage = layerDoc.Pages.Add(firstPage);

                    // Remove all layers except the current one
                    // Iterate backwards to avoid index shifting when removing
                    for (int i = clonedPage.Layers.Count; i >= 1; i--)
                    {
                        if (i != layerIdx)
                        {
                            // Layer collection uses zero‑based index for RemoveAt
                            clonedPage.Layers.RemoveAt(i - 1);
                        }
                    }

                    // Save the document containing only this layer
                    string outputPath = Path.Combine(outputFolder, $"layer_{layerIdx}.pdf");
                    layerDoc.Save(outputPath);

                    Console.WriteLine($"Saved layer {layerIdx} to '{outputPath}'.");
                }
            }
        }
    }
}
