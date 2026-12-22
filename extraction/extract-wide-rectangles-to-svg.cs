// Extract Wide Graphic Elements from PDF Page to SVG
//
// Shows how to use GraphicsAbsorber to collect vector graphics from page 16 of a PDF, filter
// elements whose bounding rectangle width exceeds 100 points, and export the filtered graphics as a
// combined SVG file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using System.Text;
using Aspose.Pdf;
using Aspose.Pdf.Vector;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "filtered_output.svg";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the source PDF
        using (Document srcDoc = new Document(inputPath))
        {
            // Verify that page 16 exists (Aspose.Pdf uses 1‑based indexing)
            if (srcDoc.Pages.Count < 16)
            {
                Console.Error.WriteLine("The document contains fewer than 16 pages.");
                return;
            }

            Page srcPage = srcDoc.Pages[16];

            // Absorb all vector graphics objects from page 16
            using (var absorber = new GraphicsAbsorber())
            {
                absorber.Visit(srcPage);

                // Filter elements whose bounding rectangle width exceeds 100 points
                var wideElements = absorber.Elements
                    .Where(el => el.Rectangle != null && (el.Rectangle.URX - el.Rectangle.LLX) > 100)
                    .ToList();

                if (!wideElements.Any())
                {
                    Console.WriteLine("No graphic elements with width > 100 points were found on page 16.");
                    return;
                }

                // Export each filtered element to an individual SVG file (Windows only – SaveToSvg uses GDI)
                string tempDir = Path.Combine(Path.GetTempPath(), "AsposeGraphicsSvg");
                Directory.CreateDirectory(tempDir);
                var svgFiles = new System.Collections.Generic.List<string>();

                if (OperatingSystem.IsWindows())
                {
                    int idx = 0;
                    foreach (GraphicElement el in wideElements)
                    {
                        string tempSvg = Path.Combine(tempDir, $"element_{idx}.svg");
                        el.SaveToSvg(tempSvg);
                        svgFiles.Add(tempSvg);
                        idx++;
                    }
                }
                else
                {
                    Console.Error.WriteLine("SVG export via GraphicElement.SaveToSvg is only supported on Windows platforms.");
                    return;
                }

                // Combine the individual SVG files into a single SVG document
                var combinedBuilder = new StringBuilder();
                combinedBuilder.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
                combinedBuilder.AppendLine("<svg xmlns=\"http://www.w3.org/2000/svg\" version=\"1.1\">");

                foreach (var file in svgFiles)
                {
                    string content = File.ReadAllText(file);
                    // Strip the XML declaration and outer <svg> tags
                    int start = content.IndexOf("<svg");
                    if (start >= 0)
                    {
                        int end = content.LastIndexOf("</svg>");
                        if (end > start)
                        {
                            // Find the closing '>' of the opening <svg ...> tag
                            int openTagEnd = content.IndexOf('>', start);
                            if (openTagEnd >= 0 && openTagEnd + 1 < end)
                            {
                                string inner = content.Substring(openTagEnd + 1, end - (openTagEnd + 1));
                                combinedBuilder.AppendLine(inner);
                            }
                        }
                    }
                }

                combinedBuilder.AppendLine("</svg>");
                File.WriteAllText(outputPath, combinedBuilder.ToString());
                Console.WriteLine($"Filtered SVG saved to '{outputPath}'.");
            }
        }
    }
}
