// Convert OFD to PDF using Aspose.Pdf
//
// Demonstrates loading an OFD file with OfdLoadOptions and saving it as a PDF using Aspose.Pdf's
// Document class.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core Aspose.Pdf namespace (contains Document, OfdLoadOptions)

class Program
{
    static void Main()
    {
        const string inputPath  = "input.ofd";
        const string outputPath = "output.pdf";

        // Verify the source OFD file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the OFD file with explicit OfdLoadOptions and ensure deterministic disposal
        using (Document doc = new Document(inputPath, new OfdLoadOptions()))
        {
            // Save the loaded document as PDF (default format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"OFD converted to PDF and saved as '{outputPath}'.");
    }
}