// Add Maroon Dashed Line to PDF Graph
//
// Demonstrates how to create a PDF, add a 400×250 graph, draw a maroon horizontal line with a dash
// pattern and phase offset, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        // Create a new PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document())
        {
            // Add a blank page to the document.
            Page page = doc.Pages.Add();

            // Create a graph with the required size: 400 (width) × 250 (height) points.
            // Use the double‑based constructor (the float overload is obsolete).
            Graph graph = new Graph(400.0, 250.0);

            // Define a horizontal line that spans the width of the graph.
            // The Line constructor expects a float array: {x1, y1, x2, y2}.
            Line line = new Line(new float[] { 0f, 125f, 400f, 125f });

            // Styling is applied via the shape's GraphInfo.
            line.GraphInfo.Color = Color.FromRgb(0.5, 0.0, 0.0); // Maroon (RGB 128,0,0)
            line.GraphInfo.LineWidth = 2f;                     // Thickness
            line.GraphInfo.DashArray = new int[] { 5, 5 };     // 5 points on, 5 points off
            line.GraphInfo.DashPhase = 19;                    // Phase offset

            // Add the line to the graph's shape collection.
            graph.Shapes.Add(line);

            // Insert the graph into the page's paragraph collection.
            page.Paragraphs.Add(graph);

            // Save the PDF to the specified file name.
            doc.Save("MaroonDashPhase19Line.pdf");
        }

        Console.WriteLine("PDF created: MaroonDashPhase19Line.pdf");
    }
}
