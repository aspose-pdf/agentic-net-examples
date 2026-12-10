// Create an Arc Shape in a PDF Document
//
// Demonstrates how to generate a PDF, add a Graph, draw an Arc with a start angle of 45° and a
// sweep of 90°, and save the document using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;

// Alias drawing types that clash with System.IO types
using DrawRect = Aspose.Pdf.Drawing.Rectangle;
using DrawPath = Aspose.Pdf.Drawing.Path;

class Program
{
    static void Main()
    {
        const string outputPath = "arc_output.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page (first page will be at index 1)
            Page page = doc.Pages.Add();

            // Define the bounding rectangle for the arc (x, y, width, height)
            // Here we start at (100, 500) with a width and height of 200 units
            float x = 100f;
            float y = 500f;
            float width = 200f;
            float height = 200f;

            // Calculate centre and radius (width == height for a perfect circle)
            float centreX = x + width / 2f;
            float centreY = y + height / 2f;
            float radius = width / 2f;

            // Create a Graph that will host the drawing shapes.
            // Use the double‑based constructor to avoid the obsolete warning.
            Graph graph = new Graph(400.0, 400.0)
            {
                Left = 0,
                Top = 0
            };

            // Create the Arc shape with start angle 45° and sweep angle 90°
            Arc arc = new Arc(centreX, centreY, radius, 45f, 90f);
            arc.GraphInfo.Color = Color.FromRgb(0, 0, 1); // blue stroke
            arc.GraphInfo.LineWidth = 2f;

            // Add the arc to the graph's shape collection
            graph.Shapes.Add(arc);

            // Add the graph to the page's paragraphs collection
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with arc saved to '{outputPath}'.");
    }
}
