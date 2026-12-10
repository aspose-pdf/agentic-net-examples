// Insert Gray Line into PDF
//
// Demonstrates loading a PDF, creating a Graph, adding a gray line shape to a page, and saving the
// modified document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Access the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Create a Graph that spans the whole page (or any size you need)
            var graph = new Graph(page.PageInfo.Width, page.PageInfo.Height);

            // Create a gray line from point (100,500) to point (300,500)
            var line = new Line(new float[] { 100, 500, 300, 500 })
            {
                // Styling is done via GraphInfo
                GraphInfo = new GraphInfo
                {
                    Color = Color.Gray,      // Stroke color
                    LineWidth = 1f           // Thickness
                }
            };

            // Add the line to the graph
            graph.Shapes.Add(line);

            // Add the graph to the page's content
            page.Paragraphs.Add(graph);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Line inserted and PDF saved to '{outputPath}'.");
    }
}
