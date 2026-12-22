// Extract Vector Elements from PDF Page and Combine into SVG
//
// Loads a PDF, uses GraphicsAbsorber to collect vector graphic elements on page 3, exports each
// element to an individual SVG file, and merges them into a single combined SVG document.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Vector;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string outputSvg = "page3_combined.svg";
        const string tempFolder = "svg_temp";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Ensure a clean temporary folder for per‑element SVG files
        if (Directory.Exists(tempFolder))
            Directory.Delete(tempFolder, true);
        Directory.CreateDirectory(tempFolder);

        // Load the PDF document
        using (Document pdfDoc = new Document(pdfPath))
        {
            // Validate that page 3 exists
            if (pdfDoc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document does not contain a page 3.");
                return;
            }

            Page page = pdfDoc.Pages[3];

            // GraphicsAbsorber (core API) collects all vector graphic elements on the page
            using (GraphicsAbsorber absorber = new GraphicsAbsorber())
            {
                absorber.Visit(page);
                Console.WriteLine($"Page 3 contains {absorber.Elements.Count} vector elements.");

                // Export each element to an individual SVG file (only works on Windows because it uses GDI)
                if (!OperatingSystem.IsWindows())
                {
                    Console.Error.WriteLine("SVG export via SaveToSvg is only supported on Windows platforms.");
                    return;
                }

                int index = 0;
                foreach (GraphicElement element in absorber.Elements)
                {
                    string elementPath = Path.Combine(tempFolder, $"el_{index}.svg");
                    element.SaveToSvg(elementPath);
                    index++;
                }
            }
        }

        // Combine the individual SVG files into a single SVG document
        var combinedBuilder = new StringBuilder();
        combinedBuilder.AppendLine("<svg xmlns=\"http://www.w3.org/2000/svg\" version=\"1.1\">");

        foreach (string file in Directory.GetFiles(tempFolder, "*.svg"))
        {
            string content = File.ReadAllText(file);
            // Extract the inner markup (remove the outer <svg> tags)
            int start = content.IndexOf('>'); // first closing '>' of the opening tag
            int end = content.LastIndexOf("</svg>", StringComparison.Ordinal);
            if (start >= 0 && end > start)
            {
                string inner = content.Substring(start + 1, end - start - 1).Trim();
                combinedBuilder.AppendLine(inner);
            }
        }

        combinedBuilder.AppendLine("</svg>");
        File.WriteAllText(outputSvg, combinedBuilder.ToString());

        // Clean up temporary files
        Directory.Delete(tempFolder, true);

        Console.WriteLine($"Combined SVG saved to '{outputSvg}'.");
    }
}
