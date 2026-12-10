// Create PDF with Graph ZIndex Set to 5
//
// Demonstrates creating a PDF, adding a Graph with ZIndex=5 to bring it to the front, drawing
// overlapping rectangle and ellipse shapes, and saving the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using DrawingRect = Aspose.Pdf.Drawing.Rectangle;

class Program
{
    static void Main()
    {
        // Create a new PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document())
        {
            // Add a blank page to the document.
            Page page = doc.Pages.Add();

            // Create a Graph with the required width and height (double constructor).
            // Position it at (0,0) on the page and set ZIndex to 5 so it appears above lower‑ZIndex objects.
            Graph graph = new Graph(500.0, 500.0)
            {
                Left = 0,
                Top = 0,
                ZIndex = 5
            };

            // First shape: a semi‑transparent blue rectangle.
            // Use the drawing Rectangle (fully qualified via alias) to avoid ambiguity.
            DrawingRect rectShape = new DrawingRect(100f, 100f, 200f, 200f);
            rectShape.GraphInfo.FillColor = Color.FromRgb(0.2f, 0.4f, 0.8f);
            rectShape.GraphInfo.Color = Color.Black;          // stroke color
            rectShape.GraphInfo.LineWidth = 1f;

            // Second shape: a red ellipse that overlaps the rectangle.
            // Ellipse lives in Aspose.Pdf.Drawing, no ambiguity.
            Ellipse ellipseShape = new Ellipse(200.0, 200.0, 200.0, 200.0);
            ellipseShape.GraphInfo.FillColor = Color.FromRgb(0.8f, 0.2f, 0.2f);
            ellipseShape.GraphInfo.Color = Color.Black;
            ellipseShape.GraphInfo.LineWidth = 1f;

            // Add shapes to the Graph.
            graph.Shapes.Add(rectShape);
            graph.Shapes.Add(ellipseShape);

            // Add the Graph to the page.
            page.Paragraphs.Add(graph);

            // Save the PDF.
            doc.Save("TopZIndex.pdf");
        }

        Console.WriteLine("PDF with Graph ZIndex=5 saved as 'TopZIndex.pdf'.");
    }
}
