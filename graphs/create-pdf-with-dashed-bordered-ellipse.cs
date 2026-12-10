// Create PDF with Dashed Bordered Ellipse
//
// The example creates a PDF document, adds a Graph positioned on the page, draws an ellipse with a
// cyan fill and a black dashed border, and saves the file as BorderedEllipse.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "BorderedEllipse.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create a Graph with the desired size (width = 200, height = 200)
            // and position it on the page (Left = 100, Top = 500)
            Graph graph = new Graph(200, 200)
            {
                Left = 100,
                Top = 500
            };

            // Define an ellipse inside the graph (left, bottom, width, height)
            Ellipse ellipse = new Ellipse(0, 0, 200, 200);

            // Style the ellipse: cyan fill, black dashed border
            ellipse.GraphInfo.FillColor = Color.Cyan;               // Fill color
            ellipse.GraphInfo.Color = Color.Black;                 // Border (stroke) color
            ellipse.GraphInfo.LineWidth = 1f;                      // Border width
            ellipse.GraphInfo.DashArray = new int[] { 5, 3 };      // 5 units on, 3 units off

            // Add the ellipse to the graph
            graph.Shapes.Add(ellipse);

            // Add the graph (which now contains the ellipse) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
