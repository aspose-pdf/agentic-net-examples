// Load a PDF, set document.CenterWindow true, set document.Duplex to DuplexFlipLongEdge, and save
// as CenteredDuplex.pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "CenteredDuplex.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Center the PDF viewer window when opened
            doc.CenterWindow = true;

            // Set duplex printing mode to flip on the long edge (use PrintDuplex enum)
            doc.Duplex = PrintDuplex.DuplexFlipLongEdge;

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved as '{outputPath}'.");
    }
}
