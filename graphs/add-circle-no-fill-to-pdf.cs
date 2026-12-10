// Add Circle Shape with No Fill to PDF
//
// Demonstrates how to create a PDF, add a Graph container, draw a circle with a dark green border
// and transparent fill, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

// Alias to disambiguate System.IO.Path from Aspose.Pdf.Drawing.Path
using IOPath = System.IO.Path;

class Program
{
    static void Main()
    {
        const string outputPath = "circle.pdf";

        // Ensure the output directory exists (use the alias to avoid ambiguity)
        string outDir = IOPath.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
            Directory.CreateDirectory(outDir);

        // Document lifecycle must be wrapped in a using block
        using (Document doc = new Document())
        {
            // Add a new page to the document
            Page page = doc.Pages.Add();

            // Create a Graph container – a Graph is a BaseParagraph that can hold shapes
            // Width and Height define the drawing canvas; choose a size that fits the circle.
            var graph = new Graph(500, 800)
            {
                // Position the graph on the page (optional). Here we place it at the origin.
                Left = 0,
                Top = 0
            };

            // Create a circle: center at (200, 600) with radius 40
            var circle = new Circle(200, 600, 40);
            // Set the border (stroke) color to dark green
            circle.GraphInfo.Color = Color.DarkGreen;
            // No fill – use transparent fill color
            circle.GraphInfo.FillColor = Color.Transparent;

            // Add the circle to the graph's shape collection
            graph.Shapes.Add(circle);

            // Add the graph (which now contains the circle) to the page's paragraphs collection
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with circle saved to '{outputPath}'.");
    }
}
