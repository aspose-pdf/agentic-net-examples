// Create a Blue-to-Green Gradient Rectangle in PDF
//
// Demonstrates how to generate a PDF document containing a Graph with a rectangle filled using a
// blue‑to‑green axial gradient with Aspose.Pdf for .NET.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "GradientRectangle.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a Graph container (width, height) using the double constructor.
            var graph = new Graph(500.0, 300.0)
            {
                Left = 50,   // X position on the page
                Top  = 500   // Y position on the page (from bottom)
            };

            // Define a rectangle shape inside the graph.
            var rect = new Aspose.Pdf.Drawing.Rectangle(0f, 0f, 400f, 200f);

            // Apply a blue‑to‑green axial gradient as the fill color.
            rect.GraphInfo.FillColor = new Color
            {
                PatternColorSpace = new GradientAxialShading(Color.Blue, Color.Green)
                {
                    Start = new Point(0f, 0f),
                    End   = new Point(400f, 200f)
                }
            };

            // Optional stroke settings.
            rect.GraphInfo.Color = Color.Black;
            rect.GraphInfo.LineWidth = 1f;

            // Add the rectangle to the graph and the graph to the page.
            graph.Shapes.Add(rect);
            page.Paragraphs.Add(graph);

            // Save the PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with gradient rectangle saved to '{outputPath}'.");
    }
}