// Add Circle with Border to PDF
//
// Demonstrates creating a PDF document, adding a Graph, drawing a Circle shape with a 120‑point
// radius and a dark gray border, and saving the file.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "circle.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a Graph that spans the whole page (or any size you need)
            var graph = new Graph(page.PageInfo.Width, page.PageInfo.Height)
            {
                Left = 0,
                Top = 0
            };

            // Circle parameters (float literals are required by the constructor)
            float centerX = 300f;   // X coordinate of the center
            float centerY = 500f;   // Y coordinate of the center
            float radius  = 120f;   // Desired radius

            // Create the circle shape
            var circle = new Circle(centerX, centerY, radius)
            {
                // Set only the border (stroke) color to dark gray
                GraphInfo = new GraphInfo { Color = Color.DarkGray }
            };

            // Add the circle to the graph's shape collection
            graph.Shapes.Add(circle);

            // Add the graph (which is a BaseParagraph) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with circle saved to '{outputPath}'.");
    }
}
