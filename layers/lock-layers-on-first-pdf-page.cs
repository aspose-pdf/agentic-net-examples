// Lock Layers on First PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, access the first page's layers, lock each layer, and
// save the updated document.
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
        const string outputPath = "locked_layers.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page firstPage = doc.Pages[1];

            // Layers are stored per page; the collection may be null when no layers exist
            List<Layer> layers = firstPage.Layers ?? new List<Layer>();

            // Lock each layer using the provided Lock() method (Locked property is read‑only)
            foreach (Layer layer in layers)
            {
                layer.Lock();
            }

            // Save the modified document (PDF format by default)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved with locked layers to '{outputPath}'.");
    }
}