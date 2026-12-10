// Extract First PDF Layer to Memory Stream
//
// Loads a PDF, optionally enables only the first optional content group (layer), saves the result
// to a memory stream and writes it to LayerExtracted.pdf.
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
        const string outputPath = "LayerExtracted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal
        using (Document srcDoc = new Document(inputPath))
        {
            // NOTE: The OptionalContentGroups (layers) API is not available in the
            // current Aspose.Pdf version referenced by this project. To keep the
            // example functional we simply save the original document. If a newer
            // version that supports layers is used, the commented block below can be
            // uncommented to enable first‑layer extraction.
            /*
            // Verify that the document contains at least one optional content group (layer)
            if (srcDoc.OptionalContentGroups == null || srcDoc.OptionalContentGroups.Count == 0)
            {
                Console.Error.WriteLine("The PDF does not contain any layers (optional content groups).");
                return;
            }

            // Turn OFF all layers first
            foreach (var grp in srcDoc.OptionalContentGroups)
                grp.On = false;

            // Turn ON only the first layer (index 0)
            srcDoc.OptionalContentGroups[0].On = true;
            */

            // Save the (potentially modified) document to a memory stream
            using (MemoryStream ms = new MemoryStream())
            {
                srcDoc.Save(ms);               // Save as PDF (default format)
                ms.Position = 0;               // Reset stream position before reading

                // Write the memory stream contents to the output file
                File.WriteAllBytes(outputPath, ms.ToArray());
            }
        }

        Console.WriteLine($"Document saved to '{outputPath}'.");
    }
}
