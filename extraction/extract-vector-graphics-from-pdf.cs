// Extract Vector Graphics from PDF Pages as SVG Files
//
// Loads a PDF document and extracts each vector graphic on every page into separate SVG files using
// Aspose.Pdf's SVG extraction capabilities.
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
        const string outputFolder = "ExtractedSVG";

        // Verify input file exists
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdfPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the PDF document
            using (Document pdfDoc = new Document(inputPdfPath))
            {
                // Options for SVG extraction – create a separate SVG for every sub‑path (vector element)
                var extractionOptions = new SvgExtractionOptions
                {
                    // Extract each sub‑path as its own SVG file
                    ExtractEverySubPathToSvg = true,
                    // Optional: include very thin strokes as vectors
                    MinStrokeWidth = 0.5
                };

                var extractor = new SvgExtractor(extractionOptions);

                // Iterate through all pages and extract vector graphics
                for (int pageNo = 1; pageNo <= pdfDoc.Pages.Count; pageNo++)
                {
                    Page page = pdfDoc.Pages[pageNo];

                    // The extractor writes files into a folder named after the supplied base path.
                    // We give a unique base path per page to keep files separated.
                    string pageBasePath = Path.Combine(outputFolder, $"page_{pageNo}");

                    // Extraction is performed only on Windows because it relies on GDI for bounds/SVG generation.
                    if (OperatingSystem.IsWindows())
                    {
                        extractor.Extract(page, pageBasePath);
                    }
                    else
                    {
                        Console.Error.WriteLine("SVG extraction requires Windows (GDI) and was skipped for this page.");
                    }
                }
            }

            Console.WriteLine("Vector graphics extracted to separate SVG files.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during extraction: {ex.Message}");
        }
    }
}
