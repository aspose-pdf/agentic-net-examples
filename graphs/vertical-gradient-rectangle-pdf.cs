// Create PDF with Vertical Gradient Rectangle
//
// Demonstrates how to add a Graph to a PDF page, draw a rectangle with a vertical
// white‑to‑light‑gray axial gradient fill, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;
using DrawRect = Aspose.Pdf.Drawing.Rectangle;
using Point = Aspose.Pdf.Point;

class Program
{
    static void Main()
    {
        // Create a new PDF document
        using (var doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create a Graph that will contain the rectangle (size in points)
            // Graph has only a (width, height) constructor; position is set via Left/Top.
            var graph = new Graph(300, 200)
            {
                Left = 0,
                Top = 0
            };

            // Create a rectangle shape inside the graph
            var rect = new DrawRect(0, 0, 300, 200);

            // Set a vertical gradient fill from white (top) to light gray (bottom)
            rect.GraphInfo.FillColor = new Color
            {
                PatternColorSpace = new GradientAxialShading(Color.White, Color.LightGray)
                {
                    // Gradient direction: vertical (same X, Y from top to bottom)
                    Start = new Point(0, 0),   // top of the rectangle
                    End   = new Point(0, 200)  // bottom of the rectangle
                }
            };

            // Add the rectangle to the graph's shape collection
            graph.Shapes.Add(rect);

            // Add the graph to the page's paragraph collection
            page.Paragraphs.Add(graph);

            // Save the PDF to the specified file
            doc.Save("VerticalGradientRect.pdf");
        }

        Console.WriteLine("PDF with vertical gradient rectangle saved as 'VerticalGradientRect.pdf'.");
    }
}
