// Unlock First Page Layer in PDF
//
// Shows how to load a PDF with Aspose.Pdf, retrieve the first page's layers, unlock a locked layer,
// and save the modified document.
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
        const string outputPath = "unlocked.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Layers are stored per page. Get the first page.
            Page firstPage = doc.Pages[1];

            // Retrieve the list of layers on the page (null when there are none).
            List<Layer> layers = firstPage.Layers ?? new List<Layer>();

            if (layers.Count > 0)
            {
                Layer firstLayer = layers[0];

                // Unlock the layer if it is currently locked.
                // The Locked property is read‑only; use Unlock() to change the state.
                if (firstLayer.Locked)
                {
                    firstLayer.Unlock();
                    Console.WriteLine($"Layer '{firstLayer.Name}' unlocked.");
                }
                else
                {
                    Console.WriteLine($"Layer '{firstLayer.Name}' is already unlocked.");
                }
            }
            else
            {
                Console.WriteLine("The first page does not contain any layers.");
            }

            // Save the modified PDF; Document.Save(string) writes PDF regardless of extension
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
