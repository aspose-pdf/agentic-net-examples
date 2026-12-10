// Create PDF with Green Filled Curve Graph
//
// Demonstrates how to generate a PDF, add a 250×250 graph, draw a Bezier curve and fill it with
// solid green using Aspose.Pdf.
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
        const string outputPath = "GreenFilledCurve.pdf";

        using (var doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a graph of size 250 × 250 points (use double ctor as the float ctor is obsolete)
            var graph = new Graph(250.0, 250.0)
            {
                // Optional positioning – defaults to (0,0) on the page
                Left = 0,
                Top = 0,
                // No border is required for this example
                Border = new BorderInfo(BorderSide.All, 0f, Color.Transparent)
            };

            // Define the Bezier curve points (x1, y1, x2, y2, ...)
            float[] curvePoints = new float[]
            {
                20f, 230f,
                70f,  50f,
                130f,150f,
                210f, 30f
            };

            // Create the curve shape
            var curve = new Curve(curvePoints);
            // Fill the interior with solid green (values are normalized to 0..1)
            curve.GraphInfo.FillColor = Color.FromRgb(0.0, 1.0, 0.0);
            // Optional stroke (outline) colour and width (green with 50% intensity)
            curve.GraphInfo.Color = Color.FromRgb(0.0, 0.5, 0.0);
            curve.GraphInfo.LineWidth = 2f;

            // Add the curve to the graph's shape collection
            graph.Shapes.Add(curve);

            // Place the graph on the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
