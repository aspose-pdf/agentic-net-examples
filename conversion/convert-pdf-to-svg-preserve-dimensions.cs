// Convert PDF to SVG Images Preserving Page Size
//
// Demonstrates how to load a PDF with Aspose.Pdf and save each page as an SVG file while keeping
// the original page dimensions.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPattern = "page_{0}.svg"; // {0} will be replaced by page number

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the PDF document inside a using block for deterministic disposal.
            using (Document doc = new Document(inputPath))
            {
                // Create SVG save options. No special page‑size settings are required;
                // Aspose.Pdf preserves the original page dimensions by default.
                SvgSaveOptions svgOptions = new SvgSaveOptions();

                // Save each page as an individual SVG file while keeping its size.
                // The placeholder {0} in the file name is replaced with the page number.
                doc.Save(outputPattern, svgOptions);
            }

            Console.WriteLine("PDF successfully converted to SVG images.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}