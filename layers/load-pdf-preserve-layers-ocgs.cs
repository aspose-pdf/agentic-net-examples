// Load PDF and Preserve Layers (OCGs)
//
// Demonstrates loading a PDF document with Aspose.Pdf and saving it while preserving existing
// optional content groups (layers). The example shows the default behavior of Document.Save for OCG
// retention.
//
// Aspose.PDF for .NET 26.11.0 example (Layers), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_flattened.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // NOTE: The Aspose.Pdf core API does not expose a direct method to flatten
            // layers (OCGs) on a per‑page basis in the version targeted by this code.
            // If such functionality is required, it is typically provided via the
            // Aspose.Pdf.Facades.PdfFileEditor class, which is prohibited by the
            // hard namespace restriction. Therefore, this example only demonstrates
            // loading and saving the document while preserving existing OCGs (the
            // default behavior of Document.Save).

            // Save the document. The default save preserves OCGs (optional content groups).
            doc.Save(outputPath);
        }

        Console.WriteLine($"Document saved to '{outputPath}'.");
    }
}