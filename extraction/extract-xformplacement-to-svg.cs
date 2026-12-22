// Extract XFormPlacement from PDF Page and Save as SVG
//
// The example loads a PDF, uses GraphicsAbsorber to locate the first XFormPlacement on page 4,
// casts it, and saves its vector content as an SVG file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Vector; // contains GraphicElement, XFormPlacement, GraphicsAbsorber

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputSvgPath = "element.svg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least 4 pages (1‑based indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("Document contains fewer than 4 pages.");
                return;
            }

            // Retrieve page 4
            Page page = doc.Pages[4];

            // Use GraphicsAbsorber to collect vector graphic elements on the page
            using (var absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page);

                // Find the first XFormPlacement element
                XFormPlacement xForm = null;
                foreach (GraphicElement el in absorber.Elements)
                {
                    if (el is XFormPlacement placement)
                    {
                        xForm = placement;
                        break;
                    }
                }

                if (xForm == null)
                {
                    Console.Error.WriteLine("No XFormPlacement found on page 4.");
                    return;
                }

                // Save the XFormPlacement as SVG (only supported on Windows platforms)
                if (OperatingSystem.IsWindows())
                {
                    xForm.SaveToSvg(outputSvgPath);
                    Console.WriteLine($"SVG saved to '{outputSvgPath}'.");
                }
                else
                {
                    Console.Error.WriteLine("SaveToSvg is only supported on Windows platforms.");
                }
            }
        }
    }
}
