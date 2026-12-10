// Create PDF with a Red Rectangle Using Graph
//
// Demonstrates how to generate a PDF document, add a Graph as a drawing surface, and place a solid
// red rectangle inside it using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;
using DrawRect = Aspose.Pdf.Drawing.Rectangle;

class Program
{
    static void Main()
    {
        const string outputPath = "RedRectangle.pdf";

        using (var doc = new Document())
        {
            // Add a new page to the document
            Page page = doc.Pages.Add();

            // Create a Graph that defines the drawing surface (width, height)
            // Position the graph at the origin of the page (Left = 0, Top = 0)
            var graph = new Graph(500, 500)
            {
                Left = 0,
                Top = 0,
                // Optional: remove the graph border
                Border = new BorderInfo(BorderSide.All, 0f, Color.Transparent)
            };

            // Define a solid red rectangle inside the graph
            // Rectangle constructor: left, bottom, width, height (all float)
            var rect = new DrawRect(100, 100, 300, 200);
            rect.GraphInfo.FillColor = Color.Red;          // solid fill
            rect.GraphInfo.Color = Color.Transparent;      // no stroke (optional)

            // Add the rectangle shape to the graph
            graph.Shapes.Add(rect);

            // Add the graph (which now contains the rectangle) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to {outputPath}");
    }
}
