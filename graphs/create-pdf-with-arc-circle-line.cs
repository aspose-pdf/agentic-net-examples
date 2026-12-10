// Create PDF with Arc, Circle, and Line using Graph
//
// Shows how to combine an Arc, a Circle, and a Line in a Graph object and save the result as a PDF
// with Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "shapes.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a Graph that covers the whole page (width, height)
            // Graph has only two constructors: Graph(width, height) or Graph(float, float)
            Graph graph = new Graph(page.PageInfo.Width, page.PageInfo.Height)
            {
                Left = 0,
                Top = 0
            };

            // ----- Arc (blue, 2pt) -----
            // Bounding box (100,500) size 100x100 => center (150,550), radius 50
            Arc arc = new Arc(150f, 550f, 50f, 0f, 180f);
            arc.GraphInfo.Color = Color.Blue;
            arc.GraphInfo.LineWidth = 2f;
            graph.Shapes.Add(arc);

            // ----- Circle (red, 2pt) -----
            // Bounding rectangle (250,450) to (350,550) => center (300,500), radius 50
            Circle circle = new Circle(300f, 500f, 50f);
            circle.GraphInfo.Color = Color.Red;
            circle.GraphInfo.LineWidth = 2f;
            graph.Shapes.Add(circle);

            // ----- Line (green, 2pt) -----
            Line line = new Line(new float[] { 100f, 100f, 400f, 200f });
            line.GraphInfo.Color = Color.Green;
            line.GraphInfo.LineWidth = 2f;
            graph.Shapes.Add(line);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with Arc, Circle, and Line saved to '{outputPath}'.");
    }
}
