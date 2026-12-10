// Flatten First Page Layers in PDF
//
// Demonstrates loading a PDF, flattening all layers on the first page without cleaning up the
// content stream, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Layers), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "flattened.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page
            if (doc.Pages.Count >= 1)
            {
                // Layers are attached to a page, not the document.
                // Get the first page (pages are 1‑based) and flatten each layer.
                Page firstPage = doc.Pages[1];
                List<Layer> layers = firstPage.Layers ?? new List<Layer>();
                foreach (Layer layer in layers)
                {
                    // cleanupContentStream = false as requested
                    layer.Flatten(false);
                }
            }

            // Save the modified PDF (PDF format by default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Flattened PDF saved to '{outputPath}'.");
    }
}
