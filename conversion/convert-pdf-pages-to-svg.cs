// Convert PDF Pages to SVG Images
//
// Shows how to load a PDF with Aspose.Pdf, extract each page into a single‑page document, and save
// each page as an SVG file using SvgSaveOptions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Document, Page, SvgSaveOptions are all in this namespace

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputDir = "SvgPages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the source PDF inside a using block for deterministic disposal
        using (Document srcDoc = new Document(inputPdf))
        {
            // Iterate using 1‑based page indexing (Aspose.Pdf uses 1‑based indexes)
            for (int pageNum = 1; pageNum <= srcDoc.Pages.Count; pageNum++)
            {
                // Create a temporary document that contains only the current page
                using (Document singlePageDoc = new Document())
                {
                    // Add the page from the source document (pages are reference‑copied)
                    singlePageDoc.Pages.Add(srcDoc.Pages[pageNum]);

                    // Configure SVG save options (no additional settings required for basic conversion)
                    SvgSaveOptions svgOptions = new SvgSaveOptions();

                    // Build the output file name, e.g., "page_1.svg"
                    string outputPath = Path.Combine(outputDir, $"page_{pageNum}.svg");

                    // Save the single‑page document as SVG using the explicit options
                    singlePageDoc.Save(outputPath, svgOptions);

                    Console.WriteLine($"Saved page {pageNum} as SVG → {outputPath}");
                }
            }
        }

        Console.WriteLine("PDF to SVG conversion completed.");
    }
}