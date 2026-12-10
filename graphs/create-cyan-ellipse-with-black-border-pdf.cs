// Create PDF with Cyan Ellipse and Black Border
//
// Demonstrates how to generate a PDF containing a graph with an ellipse that has a cyan fill and a
// black border using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "CyanBorderEllipse.pdf";

        // Create a new PDF document
        using (var doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create a Graph of the desired size (width, height)
            // Graph only has constructors that accept width & height.
            var graph = new Graph(500, 500)
            {
                // Position the graph on the page (optional – defaults to 0,0)
                Left = 0,
                Top = 0,
                // Optional border around the graph area
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black)
            };

            // Define an ellipse that fits inside a 300x300 box starting at (100,100)
            // Ellipse constructor uses (left, bottom, width, height) and takes double values.
            var ellipse = new Ellipse(100.0, 100.0, 300.0, 300.0);
            // Styling is done via the shape's GraphInfo
            ellipse.GraphInfo.FillColor = Color.Cyan;   // cyan fill
            ellipse.GraphInfo.Color = Color.Black;     // black border (stroke)

            // Add the ellipse to the graph's shape collection
            graph.Shapes.Add(ellipse);

            // Add the graph to the page's paragraph collection
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to {outputPath}");
    }
}
