// Create Gradient Filled Ellipse with Border in PDF
//
// Demonstrates how to generate a PDF, add a Graph, draw an ellipse with a blue‑to‑white axial
// gradient fill and a 2‑point black border, and save the document.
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
        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create a Graph that covers the whole page
            // Graph has only (width, height) constructors; position is set via Left/Top
            Graph graph = new Graph(page.PageInfo.Width, page.PageInfo.Height)
            {
                Left = 0,
                Top = 0
            };

            // Define an ellipse shape (left, bottom, width, height)
            Ellipse ellipse = new Ellipse(100, 100, 300, 200);

            // Set border (stroke) width to 2 points and color to black (default)
            ellipse.GraphInfo.LineWidth = 2;
            ellipse.GraphInfo.Color = Color.Black;

            // Apply a blue‑to‑white linear gradient fill using GradientAxialShading
            ellipse.GraphInfo.FillColor = new Color
            {
                PatternColorSpace = new GradientAxialShading(Color.Blue, Color.White)
                {
                    Start = new Point(100, 100),               // gradient start at ellipse lower‑left
                    End   = new Point(100 + 300, 100 + 200)    // gradient end at ellipse upper‑right
                }
            };

            // Add the ellipse to the graph
            graph.Shapes.Add(ellipse);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF to a file
            doc.Save("GradientBorderEllipse.pdf");
        }

        Console.WriteLine("PDF with gradient ellipse saved as 'GradientBorderEllipse.pdf'.");
    }
}
