// Extract Sub‑Paths from PDF Page 13 to SVG Files
//
// Demonstrates how to use Aspose.Pdf's SvgExtractor with sub‑path extraction enabled to pull every
// sub‑path from page 13 of a PDF and save each as a sequentially named SVG file.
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
        const string inputPdf = "input.pdf";
        const string outputDir = "Subpaths";

        // Verify input file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the PDF document
        using var doc = new Document(inputPdf);

        // Validate that page 13 exists
        if (doc.Pages.Count < 13)
        {
            Console.Error.WriteLine("The document does not contain page 13.");
            return;
        }

        // Prepare SVG extraction options – enable sub‑path extraction
        var options = new SvgExtractionOptions { ExtractEverySubPathToSvg = true };
        var extractor = new SvgExtractor(options);

        // Base file name for the generated SVG files. The extractor will append an index
        // for each sub‑path (e.g., page13_subpath_1.svg, page13_subpath_2.svg, …)
        string baseOutputPath = Path.Combine(outputDir, "page13_subpath");

        // Extract all sub‑paths from page 13
        extractor.Extract(doc.Pages[13], baseOutputPath);

        Console.WriteLine($"All sub‑paths from page 13 have been saved to '{outputDir}'.");
    }
}
