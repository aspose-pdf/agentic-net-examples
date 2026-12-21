// Load a PDF, set document.Duplex to DuplexFlipLongEdge, and save as DuplexLongEdgeModified.pdf.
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
        const string outputPath = "DuplexLongEdgeModified.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document
            using (Document doc = new Document(inputPath))
            {
                // Set duplex printing option to flip long edge using the correct enum
                doc.Duplex = PrintDuplex.DuplexFlipLongEdge;

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}