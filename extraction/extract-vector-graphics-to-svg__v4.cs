// Extract Vector Elements from PDF Page as SVG Files
//
// Demonstrates using GraphicsAbsorber to collect vector graphics from the first page of a PDF and
// save each element as an individual SVG file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Vector;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputDir = "Page1Elements";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF inside a using block for deterministic disposal
        using (var doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The document does not contain any pages.");
                return;
            }

            Page page = doc.Pages[1];

            // Vector graphics extraction lives in Aspose.Pdf.Vector
            using (var absorber = new GraphicsAbsorber())
            {
                // Page.Accept does not have an overload for GraphicsAbsorber – use Visit()
                absorber.Visit(page);

                int elementIndex = 1;
                foreach (GraphicElement element in absorber.Elements)
                {
                    string elementPath = Path.Combine(outputDir, $"element_{elementIndex}.svg");

                    // SVG export uses GDI and is only supported on Windows platforms
                    if (OperatingSystem.IsWindows())
                    {
                        element.SaveToSvg(elementPath);
                        Console.WriteLine($"Saved element {elementIndex} to '{elementPath}'");
                    }
                    else
                    {
                        Console.WriteLine($"Skipping element {elementIndex}: SVG export is only supported on Windows.");
                    }

                    elementIndex++;
                }
            }
        }

        Console.WriteLine("Processing completed.");
    }
}
