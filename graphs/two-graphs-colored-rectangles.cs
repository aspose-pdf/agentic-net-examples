// Create PDF with Two Graphs and Colored Rectangles Using Z-Order
//
// Demonstrates adding multiple Graph objects to a PDF page, drawing rectangles with different fill
// colors, and controlling their rendering order with ZIndex.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;

// Alias the drawing rectangle to avoid ambiguity with Aspose.Pdf.Rectangle (used for page bounds)
using DrawRect = Aspose.Pdf.Drawing.Rectangle;

class Program
{
    static void Main()
    {
        const string outputPath = "TwoGraphsRectangles.pdf";

        // Create a new PDF document
        using (var doc = new Document())
        {
            // Add a single page
            Page page = doc.Pages.Add();

            // ---------- First Graph ----------
            // Graph constructor requires width and height. Position is set via Left/Top.
            var graph1 = new Graph(250, 250)
            {
                Left = 50,          // X‑coordinate of lower‑left corner
                Top = 500,          // Y‑coordinate of lower‑left corner
                ZIndex = 1          // Lower Z‑order (drawn first)
            };

            // Red rectangle inside first graph (positioned relative to the graph origin)
            var rect1 = new DrawRect(0, 0, 200, 100);
            rect1.GraphInfo.FillColor = Color.FromRgb(1, 0, 0); // Red fill
            rect1.GraphInfo.Color = Color.Black;               // Optional border colour
            graph1.Shapes.Add(rect1);

            // ---------- Second Graph ----------
            var graph2 = new Graph(250, 250)
            {
                Left = 150,
                Top = 400,
                ZIndex = 2 // Higher Z‑order (drawn on top of graph1)
            };

            // Blue rectangle inside second graph
            var rect2 = new DrawRect(0, 0, 200, 100);
            rect2.GraphInfo.FillColor = Color.FromRgb(0, 0, 1); // Blue fill
            rect2.GraphInfo.Color = Color.Black;
            graph2.Shapes.Add(rect2);

            // Add both graphs to the page. ZIndex determines rendering order.
            page.Paragraphs.Add(graph1);
            page.Paragraphs.Add(graph2);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created: {outputPath}");
    }
}
