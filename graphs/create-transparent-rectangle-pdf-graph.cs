// Create PDF with a Semi-Transparent Rectangle using Graph
//
// Demonstrates how to add a semi‑transparent red rectangle to a PDF page by using the Aspose.Pdf
// Graph object and Color.FromArgb for alpha blending.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;
using DrawRect = Aspose.Pdf.Drawing.Rectangle; // alias to avoid conflict with Aspose.Pdf.Rectangle

class Program
{
    static void Main()
    {
        const string outputPath = "TransparentRectangle.pdf";

        // Create a new PDF document and ensure it is disposed properly
        using (var doc = new Document())
        {
            // Add a single page to the document
            Page page = doc.Pages.Add();

            // Create a graph that covers the whole page. Graph constructor takes only width and height.
            var graph = new Graph(page.PageInfo.Width, page.PageInfo.Height)
            {
                Left = 0,
                Top = 0
            };

            // Define a semi‑transparent red color (alpha = 128)
            var semiTransparentRed = Color.FromArgb(128, 255, 0, 0);

            // Define rectangle bounds: left, bottom, width, height (all float)
            var rect = new DrawRect(100f, 200f, 300f, 100f)
            {
                // No stroke (border)
                GraphInfo = { Color = Color.Transparent, FillColor = semiTransparentRed }
            };

            // Add the rectangle shape to the graph
            graph.Shapes.Add(rect);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
