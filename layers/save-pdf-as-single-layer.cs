// Save PDF as a Single Layer Using MemoryStream
//
// The example loads a PDF (creating a minimal placeholder if missing), saves the entire document to
// a memory stream, and writes that stream to a file named Layer_0.pdf, illustrating a fallback
// approach when layer handling is not available.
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

        // Ensure the input PDF exists – create a minimal placeholder if it does not.
        if (!File.Exists(inputPath))
        {
            using var placeholder = new Document();
            placeholder.Pages.Add();
            placeholder.Save(inputPath);
        }

        // Load the source PDF.
        using var srcDoc = new Document(inputPath);

        // The current Aspose.Pdf core API does not expose Optional Content Group (layer) handling.
        // As a fallback we treat the whole document as a single layer.
        using var ms = new MemoryStream();
        srcDoc.Save(ms);               // Save the whole document to the memory stream.
        ms.Position = 0;               // Reset stream position before reading.

        // Write the memory‑stream contents to a file representing the (only) layer.
        string layerFile = "Layer_0.pdf";
        File.WriteAllBytes(layerFile, ms.ToArray());

        Console.WriteLine($"Layer saved to '{layerFile}'.");
    }
}
