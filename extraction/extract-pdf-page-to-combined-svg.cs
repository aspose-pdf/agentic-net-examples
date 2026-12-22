// Extract Combined SVG from PDF Page
//
// Loads a PDF, validates the requested page, and uses Aspose.Pdf.Vector.SvgExtractor with default
// options to generate a combined SVG file for that page, saving it to an output folder.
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
        const string outputFolder = "output";
        const int pageNumber = 17;

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        // The SvgExtractor overload that writes a *combined* SVG expects a file path *without* the .svg extension.
        // It will automatically add the .svg suffix.  This matches the behaviour shown in the official examples.
        string outputSvgBase = Path.Combine(outputFolder, $"page{pageNumber}");

        try
        {
            // Load the PDF using the core Document API (no Facades).
            using (var doc = new Document(inputPdf))
            {
                if (pageNumber < 1 || pageNumber > doc.Pages.Count)
                {
                    Console.Error.WriteLine($"Page {pageNumber} is out of range. Document has {doc.Pages.Count} pages.");
                    return;
                }

                Page page = doc.Pages[pageNumber];

                // SvgExtractor lives in Aspose.Pdf.Vector and works on a Page object.
                // Default options are used by invoking the parameter‑less constructor.
                var extractor = new SvgExtractor();

                // The extraction uses GDI internally, so it is only supported on Windows.
                // Guard the call to avoid runtime errors on other OSes.
                if (OperatingSystem.IsWindows())
                {
                    extractor.Extract(page, outputSvgBase);
                    Console.WriteLine($"Combined SVG extracted to: {outputSvgBase}.svg");
                }
                else
                {
                    Console.Error.WriteLine("SVG extraction via SvgExtractor is only supported on Windows platforms.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
