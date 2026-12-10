// Add Maroon Dashed Line to PDF Graph
//
// Creates a PDF, adds a 350 × 250 graph, draws a maroon line with a dash pattern and a phase offset
// of 13, and saves it as MaroonDashPhase13Line.pdf.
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
        const string outputPath = "MaroonDashPhase13Line.pdf";

        using (var doc = new Document())
        {
            // Add a page
            var page = doc.Pages.Add();

            // -------------------------------------------------
            // Create a 350 × 250 graph (container for drawing)
            // -------------------------------------------------
            var graph = new Graph(350.0, 250.0)   // use double ctor (float ctor is obsolete)
            {
                Left = 50,                     // position on the page
                Top = 50,
                Border = new BorderInfo(BorderSide.All, 1f, Color.Gray),
                Title = new TextFragment("Sample Graph")
            };

            // (Optional) placeholder rectangle to visualise the graph area
            var placeholder = new Aspose.Pdf.Drawing.Rectangle(0f, 0f, 340f, 240f);
            placeholder.GraphInfo.Color = Color.LightGray;
            placeholder.GraphInfo.LineWidth = 0.5f;
            graph.Shapes.Add(placeholder);

            // -------------------------------------------------
            // Add a maroon line with dash phase 13
            // -------------------------------------------------
            // Line defined by start (x1,y1) and end (x2,y2) points
            var line = new Line(new float[] { 10f, 120f, 340f, 120f });
            line.GraphInfo.Color = Color.FromRgb(0.5, 0, 0); // maroon (RGB 128,0,0)
            line.GraphInfo.LineWidth = 2f;
            // Dash pattern: 5 points dash, 2 points gap, phase offset 13
            line.GraphInfo.DashArray = new int[] { 5, 2 };
            line.GraphInfo.DashPhase = 13;
            graph.Shapes.Add(line);

            // Add the graph (with its shapes) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
