// Read Layer Locked State from First PDF Page
//
// Loads a PDF, checks the Locked property of each layer on the first page, and writes the lock
// states to a text file.
//
// Aspose.PDF for .NET 26.11.0 example (Layers), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputPath = "layer_locked_states.txt";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(pdfPath))
            {
                // Ensure the document has at least one page
                if (doc.Pages.Count < 1)
                {
                    Console.Error.WriteLine("PDF contains no pages.");
                    return;
                }

                // First page (Aspose.Pdf uses 1‑based indexing)
                Page firstPage = doc.Pages[1];

                // Collect output lines
                List<string> lines = new List<string>();

                // Iterate over each layer on the first page
                int layerIndex = 1;
                foreach (Layer layer in firstPage.Layers)
                {
                    // Locked property indicates whether the layer is locked
                    string state = layer.Locked ? "Locked" : "Unlocked";
                    lines.Add($"Layer {layerIndex}: {state}");
                    layerIndex++;
                }

                // If no layers were found, note it
                if (layerIndex == 1)
                {
                    lines.Add("No layers found on the first page.");
                }

                // Write the collected states to a text file
                File.WriteAllLines(outputPath, lines);
                Console.WriteLine($"Layer lock states written to '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}