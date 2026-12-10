// Create PDF with Magenta Dashed Ellipse
//
// Demonstrates how to add a Graph to a PDF page and draw an ellipse with a magenta fill and a
// dashed border using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "MagentaDashedEllipse.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create a Graph container (width, height) and position it on the page
            Graph graph = new Graph(300, 200)   // width = 300, height = 200
            {
                Left = 100,   // X position on the page
                Top = 500     // Y position on the page (distance from the top edge)
            };

            // Create an ellipse shape inside the graph (left, bottom, width, height)
            Ellipse ellipse = new Ellipse(0, 0, 200, 100);

            // Styling is done via the shape's GraphInfo
            ellipse.GraphInfo.FillColor = Color.FromRgb(1f, 0f, 1f);   // magenta fill
            ellipse.GraphInfo.Color = Color.FromRgb(1f, 0f, 1f);       // magenta border
            ellipse.GraphInfo.LineWidth = 2f;                         // border thickness
            ellipse.GraphInfo.DashArray = new int[] { 3, 3 };         // dashed pattern

            // Add the ellipse to the graph
            graph.Shapes.Add(ellipse);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
