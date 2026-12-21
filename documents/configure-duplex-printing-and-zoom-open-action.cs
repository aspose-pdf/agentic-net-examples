// Set Duplex Printing Mode and Initial Zoom for PDF
//
// Demonstrates how to load a PDF, configure duplex printing to flip on the long edge, set an open
// action that opens the first page at 125% zoom, and save the result.
//
// Aspose.PDF for .NET 26.12.0 example (Documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "DuplexZoomed.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Set duplex printing mode to flip on the long edge
            doc.Duplex = PrintDuplex.DuplexFlipLongEdge;

            // Open the first page with a 125% zoom (1.25 factor)
            Page firstPage = doc.Pages[1]; // 1‑based indexing
            // XYZExplicitDestination: left = 0, top = page height, zoom = 1.25
            var destination = new XYZExplicitDestination(firstPage, 0, firstPage.PageInfo.Height, 1.25);
            doc.OpenAction = new GoToAction(destination);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved modified PDF to '{outputPath}'.");
    }
}
