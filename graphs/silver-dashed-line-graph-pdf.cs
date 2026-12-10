// Add Silver Dashed Line and Chart Graph to PDF
//
// Demonstrates creating a PDF, inserting a 250 × 250 graph with a simple bar shape, and drawing a
// silver dashed line (dash pattern 8 2) inside the graph, then saving as SilverDashLine82.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "SilverDashLine82.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // -------------------------------------------------
            // Add a 250 × 250 graph (chart) to the page
            // -------------------------------------------------
            // Graph is the container for drawing primitives. It is added to the page as a paragraph.
            Graph chartGraph = new Graph(250.0, 250.0) // use double as recommended
            {
                Left = 50,   // X‑coordinate of the lower‑left corner
                Top = 500    // Y‑coordinate of the lower‑left corner
            };

            // Simple bar to illustrate a chart – a rectangle shape
            Aspose.Pdf.Drawing.Rectangle bar = new Aspose.Pdf.Drawing.Rectangle(20, 0, 40, 120); // left, bottom, width, height (relative to graph)
            bar.GraphInfo.FillColor = Color.SteelBlue;
            bar.GraphInfo.LineWidth = 1f;
            chartGraph.Shapes.Add(bar);

            // Add the graph (chart) to the page
            page.Paragraphs.Add(chartGraph);

            // -------------------------------------------------
            // Add a silver dashed line (dash pattern 8 2)
            // -------------------------------------------------
            // The line must also be placed inside a Graph container.
            Graph lineGraph = new Graph(250.0, 250.0) // use double as recommended
            {
                Left = 50,
                Top = 500
            };

            // Line constructor expects a float array: [x1, y1, x2, y2]
            Line line = new Line(new float[] { 0, 250, 250, 250 }); // horizontal line across the graph
            line.GraphInfo.Color = Color.Silver;          // stroke colour
            line.GraphInfo.LineWidth = 1f;                // thickness
            line.GraphInfo.DashArray = new int[] { 8, 2 }; // dash pattern: 8 on, 2 off

            lineGraph.Shapes.Add(line);
            page.Paragraphs.Add(lineGraph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
