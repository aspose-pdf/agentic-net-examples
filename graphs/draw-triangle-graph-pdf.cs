// Draw Triangle with Graph in PDF
//
// Shows how to create a PDF document, add a Graph object, draw three Line shapes to form a
// triangle, and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "triangle.pdf";

        // Ensure the Document is disposed properly
        using (Document doc = new Document())
        {
            // Add a new page to the document
            Page page = doc.Pages.Add();

            // Create a Graph that will hold the drawing objects (size 500x500 points)
            // Graph has only (width, height) constructors – we set position via Left/Top.
            Graph graph = new Graph(500, 500)
            {
                Left = 0,
                Top = 0
            };

            // Common line style
            Aspose.Pdf.Color lineColor = Aspose.Pdf.Color.Black;
            float lineWidth = 2f; // GraphInfo.LineWidth expects a float

            // Line 1: bottom side of the triangle
            Line line1 = new Line(new float[] { 100f, 100f, 400f, 100f });
            line1.GraphInfo.Color = lineColor;
            line1.GraphInfo.LineWidth = lineWidth;
            graph.Shapes.Add(line1);

            // Line 2: right side of the triangle
            Line line2 = new Line(new float[] { 400f, 100f, 250f, 300f });
            line2.GraphInfo.Color = lineColor;
            line2.GraphInfo.LineWidth = lineWidth;
            graph.Shapes.Add(line2);

            // Line 3: left side of the triangle
            Line line3 = new Line(new float[] { 250f, 300f, 100f, 100f });
            line3.GraphInfo.Color = lineColor;
            line3.GraphInfo.LineWidth = lineWidth;
            graph.Shapes.Add(line3);

            // Attach the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
