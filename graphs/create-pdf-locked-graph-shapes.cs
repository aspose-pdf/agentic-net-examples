// Create PDF with Locked Graph and Shapes
//
// Demonstrates how to create a Graph, lock its position using IsChangePosition, add rectangle and
// ellipse shapes, and save the result as a PDF file.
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
        const string outputPath = "LockedGraphShapes.pdf";

        // Create a new PDF document and ensure proper disposal
        using (var doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create a Graph with width and height (use double ctor) and lock its position
            var graph = new Graph(300.0, 200.0) // width, height as double
            {
                Left = 100,
                Top = 500,
                IsChangePosition = false // lock interactive moving
            };

            // ----- Add a rectangle shape -----
            // Use the drawing Rectangle (fully qualified to avoid ambiguity)
            Aspose.Pdf.Drawing.Rectangle rect = new Aspose.Pdf.Drawing.Rectangle(10f, 10f, 150f, 100f);
            rect.GraphInfo.FillColor = Color.LightGray; // fill colour
            rect.GraphInfo.Color = Color.Black;          // stroke colour (optional)
            graph.Shapes.Add(rect);

            // ----- Add an ellipse shape -----
            // Use the drawing Ellipse (fully qualified)
            Aspose.Pdf.Drawing.Ellipse ellipse = new Aspose.Pdf.Drawing.Ellipse(160.0, 10.0, 130.0, 90.0);
            ellipse.GraphInfo.FillColor = Color.Yellow; // fill colour
            ellipse.GraphInfo.Color = Color.Blue;       // stroke colour
            graph.Shapes.Add(ellipse);

            // Attach the graph to the page (Graph is a BaseParagraph)
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
