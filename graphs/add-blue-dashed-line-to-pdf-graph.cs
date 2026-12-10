// Add Blue Dashed Line to PDF Graph
//
// The example creates a PDF document, adds a 300×250 graph, draws a blue line with a dash pattern
// of 5 on / 25 off, and saves the file as BlueDashLine525.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // -------------------------------------------------
            // Add a 300 × 250 graph (container for drawing shapes)
            // -------------------------------------------------
            // Use the double‑based constructor to avoid the obsolete warning
            Graph graph = new Graph(300.0, 250.0)
            {
                // Position the graph on the page (optional)
                Left = 50,
                Top  = 50,
                // Optional border so the graph area is visible
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black)
            };

            // -------------------------------------------------
            // Add a blue line with dash pattern 5 25
            // -------------------------------------------------
            // Line constructor expects a float array: {x1, y1, x2, y2}
            Line line = new Line(new float[] { 0f, 125f, 300f, 125f })
            {
                // Styling is done via the shape's GraphInfo
                GraphInfo =
                {
                    Color = Color.Blue,          // Stroke colour
                    LineWidth = 2f,              // Thickness
                    DashArray = new int[] { 5, 25 } // 5 units on, 25 units off
                }
            };

            // Add the line to the graph's shape collection
            graph.Shapes.Add(line);

            // Add the graph (which now contains the line) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF to the specified file name
            doc.Save("BlueDashLine525.pdf");
        }

        Console.WriteLine("PDF created: BlueDashLine525.pdf");
    }
}
