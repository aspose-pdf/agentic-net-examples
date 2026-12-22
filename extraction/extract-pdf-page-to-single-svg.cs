// Extract PDF Page to Single SVG
//
// Shows how to extract page 24 of a PDF into one SVG file using Aspose.Pdf's SvgExtractor with
// sub‑path splitting disabled.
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
        const string outputSvg = "page24.svg";
        const int pageNumber = 24;

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load the PDF document
        using (var doc = new Document(inputPdf))
        {
            // Verify that the requested page exists (1‑based indexing)
            if (pageNumber < 1 || pageNumber > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {pageNumber} is out of range. Document has {doc.Pages.Count} pages.");
                return;
            }

            // Get the target page
            Page page = doc.Pages[pageNumber];

            // Configure SVG extraction – single file, no sub‑path splitting
            var options = new SvgExtractionOptions { ExtractEverySubPathToSvg = false };
            var extractor = new SvgExtractor(options);

            // SVG extraction uses GDI internally, so it only works on Windows platforms
            if (OperatingSystem.IsWindows())
            {
                extractor.Extract(page, outputSvg);
                Console.WriteLine($"SVG extracted to '{outputSvg}'.");
            }
            else
            {
                Console.Error.WriteLine("SVG extraction is only supported on Windows platforms.");
            }
        }
    }
}
