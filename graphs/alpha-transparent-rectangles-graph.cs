// Create Alpha Transparent Rectangles in PDF Graph
//
// Demonstrates how to add a Graph to a PDF page and draw three overlapping rectangles with
// different alpha transparency using Color.FromArgb.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "AlphaRectangles.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a Graph container (width, height) and position it on the page
            var graph = new Graph(300, 200)
            {
                Left = 50,
                Top = 500
            };

            // First rectangle – semi‑transparent red (alpha 128)
            var rect1 = new Aspose.Pdf.Drawing.Rectangle(0, 0, 120, 100);
            rect1.GraphInfo.FillColor = Color.FromArgb(128, 255, 0, 0);
            rect1.GraphInfo.Color = Color.Black; // border colour
            rect1.GraphInfo.LineWidth = 1;
            graph.Shapes.Add(rect1);

            // Second rectangle – more transparent green (alpha 80)
            var rect2 = new Aspose.Pdf.Drawing.Rectangle(60, 30, 120, 100);
            rect2.GraphInfo.FillColor = Color.FromArgb(80, 0, 255, 0);
            rect2.GraphInfo.Color = Color.Black;
            rect2.GraphInfo.LineWidth = 1;
            graph.Shapes.Add(rect2);

            // Third rectangle – almost opaque blue (alpha 200)
            var rect3 = new Aspose.Pdf.Drawing.Rectangle(120, 0, 120, 100);
            rect3.GraphInfo.FillColor = Color.FromArgb(200, 0, 0, 255);
            rect3.GraphInfo.Color = Color.Black;
            rect3.GraphInfo.LineWidth = 1;
            graph.Shapes.Add(rect3);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with alpha rectangles saved to '{outputPath}'.");
    }
}
