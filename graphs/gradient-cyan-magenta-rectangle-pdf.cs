// Create Gradient Cyan‑to‑Magenta Rectangle in PDF Graph
//
// Demonstrates how to add a Graph to a PDF page and fill a rectangle shape with a horizontal
// cyan‑to‑magenta axial gradient using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;

// Aliases to avoid ambiguity between Aspose.Pdf.Drawing.Rectangle and System.Drawing.Rectangle, etc.
using DrawRect = Aspose.Pdf.Drawing.Rectangle;
using PdfColor = Aspose.Pdf.Color;
using PdfPoint = Aspose.Pdf.Point;

class Program
{
    static void Main()
    {
        const string outputPath = "GradientCyanMagentaRect.pdf";

        // Ensure the output directory exists (fully‑qualified System.IO.Path to avoid ambiguity)
        string outputDir = System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(outputPath));
        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page
            Page page = doc.Pages.Add();

            // Create a Graph of the required size (width, height). Position it with Left/Top.
            Graph graph = new Graph(300, 200)   // width = 300, height = 200
            {
                Left = 100,   // distance from the left edge of the page
                Top = 500     // distance from the top edge of the page
            };

            // Create a rectangle shape that fills the whole graph area
            DrawRect rectShape = new DrawRect(0, 0, 300, 200);

            // Apply a horizontal cyan‑to‑magenta gradient using GradientAxialShading
            rectShape.GraphInfo.FillColor = new PdfColor
            {
                PatternColorSpace = new GradientAxialShading(PdfColor.Cyan, PdfColor.Magenta)
                {
                    // Gradient runs from left (0,0) to right (300,0) inside the shape
                    Start = new PdfPoint(0, 0),
                    End   = new PdfPoint(300, 0)
                }
            };

            // Add the rectangle to the graph. Shapes are drawn in the order they are added,
            // so later shapes appear on top of earlier ones (Z‑order simulation).
            graph.Shapes.Add(rectShape);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
