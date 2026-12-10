// Load PDF and Save Using Aspose.Pdf
//
// Shows how to load an existing PDF file with Aspose.Pdf, verify its presence, and save it to a new
// location.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "reflowed.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // NOTE: The core Aspose.Pdf API does not expose a ReflowOptions class.
            // Reflow functionality is provided via the Facades library, which is
            // prohibited by the hard‑namespace rule. Therefore we simply save the
            // document as‑is. If reflow is required, it must be performed with the
            // Facades API in an environment where the restriction does not apply.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
