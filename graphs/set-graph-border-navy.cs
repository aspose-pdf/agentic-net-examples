// Set Graph Border to Navy and Save PDF
//
// Creates a PDF document, adds a graph with a navy-colored border on all sides, and saves the file.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "graph_border.pdf";

        // Create a PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a new page (pages are 1‑based)
            Page page = doc.Pages.Add();

            // Define the size of the graph (width = 300‑100 = 200, height = 600‑500 = 100)
            double graphWidth = 200;
            double graphHeight = 100;

            // Graph has only (width, height) constructors. Position is set via Left/Top properties.
            Graph graph = new Graph(graphWidth, graphHeight)
            {
                Left = 100,   // lower‑left X coordinate
                Top = 500     // lower‑left Y coordinate (Aspose uses Top as distance from the bottom of the page)
            };

            // Set a navy border on all sides. Use FromArgb (0‑255 range) because FromRgb expects 0‑1 range.
            // Navy RGB = (0, 0, 128)
            graph.Border = new BorderInfo(BorderSide.All, 1f, Color.FromArgb(255, 0, 0, 128));

            // Add the graph to the page's content.
            page.Paragraphs.Add(graph);

            // Save the document as PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
