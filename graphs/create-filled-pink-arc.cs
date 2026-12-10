// Create a Filled Pink Arc in PDF
//
// Shows how to draw a full-circle arc, apply a pink fill color, and save the resulting PDF using
// Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "arc_filled_pink.pdf";

        // Ensure the output directory exists (use fully‑qualified System.IO.Path to avoid ambiguity)
        string outputDir = System.IO.Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document inside a using block for deterministic disposal
        using (var doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a Graph that spans the whole page – Graph is a BaseParagraph that can hold drawing shapes
            var graph = new Graph(page.PageInfo.Width, page.PageInfo.Height);

            // Define an Arc that represents a full circle (center at (200,400) with radius 100)
            // Constructor: Arc(float posX, float posY, float radius, float startAngleDeg, float sweepAngleDeg)
            var arc = new Arc(200f, 400f, 100f, 0f, 360f);

            // Styling is done via the shape's GraphInfo property
            arc.GraphInfo.FillColor = Color.FromArgb(255, 255, 192, 203); // pink fill (fully opaque)
            arc.GraphInfo.Color = Color.Black; // optional stroke colour

            // Add the arc to the graph, then add the graph to the page
            graph.Shapes.Add(arc);
            page.Paragraphs.Add(graph);

            // Save the PDF; Document.Save(string) writes a PDF regardless of extension
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with pink arc saved to '{outputPath}'.");
    }
}
