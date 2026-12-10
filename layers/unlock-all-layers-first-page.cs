// Unlock All Layers on First PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, iterate over the layers on the first page, unlock any
// locked layers, and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Layers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core Aspose.Pdf namespace

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "unlocked_layers.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (Aspose.Pdf uses 1‑based indexing)
            Aspose.Pdf.Page firstPage = doc.Pages[1];

            // Iterate over all layers on the first page and unlock them
            foreach (Aspose.Pdf.Layer layer in firstPage.Layers)
            {
                // The Locked property is read‑only; use the Unlock() method to change it
                if (layer.Locked)
                {
                    layer.Unlock();   // Unlock the layer
                }
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved with all layers unlocked: {outputPath}");
    }
}