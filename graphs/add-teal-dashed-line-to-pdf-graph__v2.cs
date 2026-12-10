// Add Teal Dashed Line to PDF Graph
//
// The example creates a PDF document, adds a 400×250 graph, draws a teal line with a dash pattern
// and a dash phase of 21, and saves the file as TealDashPhase21Line.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "TealDashPhase21Line.pdf";

        // Create a new PDF document
        using (var doc = new Document())
        {
            // Add a page
            Page page = doc.Pages.Add();

            // -------------------------------------------------
            // Add a 400 × 250 graph (acts as a placeholder for a chart)
            // -------------------------------------------------
            var graph = new Graph(400, 250)   // width, height
            {
                Left = 50,   // lower‑left X position on the page
                Top  = 500   // lower‑left Y position on the page (origin is bottom‑left)
            };

            // -------------------------------------------------
            // Add a teal line with dash phase 21
            // -------------------------------------------------
            var line = new Line(new float[] { 100f, 400f, 500f, 400f });
            line.GraphInfo.Color = Color.FromRgb(0f, 0.5f, 0.5f); // teal
            line.GraphInfo.LineWidth = 2f;
            line.GraphInfo.DashArray = new int[] { 10, 5 }; // 10 units dash, 5 units gap
            line.GraphInfo.DashPhase = 21;                // dash offset (phase)

            // Add the line to the graph
            graph.Shapes.Add(line);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF successfully saved to '{outputPath}'.");
    }
}
