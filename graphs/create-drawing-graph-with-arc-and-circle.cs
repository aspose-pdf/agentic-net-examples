// Create Drawing Graph with Arc and Circle
//
// Shows how to create a drawing graph, add an Arc and a Circle shape, and save the PDF using
// Aspose.Pdf.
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
        const string outputPath = "drawing_graph.pdf";

        // Ensure the output directory exists
        string outputDir = System.IO.Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Create a Graph object that defines the drawing area (width, height)
            // Position it at (0,0) on the page
            Graph graph = new Graph(500, 500)
            {
                Left = 0,
                Top = 0,
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black)
            };

            // ----- Add an Arc -----
            // Arc(posX, posY, radius, startAngle, sweepAngle)
            // The original half‑circle (200x200) centered at (150,150) with radius 100
            Arc arc = new Arc(150f, 150f, 100f, 0f, 180f);
            arc.GraphInfo.Color = Color.Blue;          // stroke color
            arc.GraphInfo.LineWidth = 2f;               // stroke width
            graph.Shapes.Add(arc);

            // ----- Add a Circle -----
            // Circle(posX, posY, radius)
            Circle circle = new Circle(300f, 300f, 75f);
            // Semi‑transparent green fill (alpha 128 ≈ 50% opacity)
            circle.GraphInfo.FillColor = Color.FromArgb(128, 0, 255, 0);
            // Red outline
            circle.GraphInfo.Color = Color.Red;
            circle.GraphInfo.LineWidth = 1.5f;
            graph.Shapes.Add(circle);

            // Add the graph to the page's paragraph collection
            page.Paragraphs.Add(graph);

            // Save the PDF; Document.Save(string) writes PDF regardless of extension
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with Arc and Circle saved to '{outputPath}'.");
    }
}
