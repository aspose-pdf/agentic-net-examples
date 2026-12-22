// Extract Sub‑paths from PDF Page to Separate SVG Files
//
// Demonstrates how to configure SvgExtractionOptions to enable ExtractEverySubPathToSvg and extract
// each sub‑path from page 2 of a PDF into individual SVG files.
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
        const string inputPdfPath = "input.pdf";
        const string outputSvgBase = "page2_subpath"; // base name; extractor will add numeric suffixes

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF does not contain a page 2.");
                return;
            }

            // Get page 2 (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[2];

            // Configure SVG extraction options to create a separate SVG for each sub‑path
            var extractionOptions = new SvgExtractionOptions
            {
                ExtractEverySubPathToSvg = true
            };

            // Create the extractor with the configured options
            var extractor = new SvgExtractor(extractionOptions);

            // Ensure the output directory exists (if a directory is part of the base path)
            string outputDir = Path.GetDirectoryName(outputSvgBase);
            if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
                Directory.CreateDirectory(outputDir);

            // Extract sub‑paths from page 2. Each sub‑path will be saved as
            // "page2_subpath_1.svg", "page2_subpath_2.svg", ...
            extractor.Extract(page, outputSvgBase);
        }

        Console.WriteLine("SVG sub‑path extraction completed.");
    }
}
