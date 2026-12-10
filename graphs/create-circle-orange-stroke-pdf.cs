// Create Circle with Orange Stroke in PDF
//
// Shows how to add a Graph to a PDF page, draw a Circle shape, set its stroke color to orange, and
// save the resulting document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";

        // Create a new PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document())
        {
            // Add a page to the document.
            Page page = doc.Pages.Add();

            // Create a Graph that covers the whole page. A Graph is a BaseParagraph, so it can be added to page.Paragraphs.
            Graph graph = new Graph(page.PageInfo.Width, page.PageInfo.Height);
            // Position the graph at the lower‑left corner of the page.
            graph.Left = 0;
            graph.Top = 0;

            // Create a Circle shape.
            // Circle constructor: Circle(posX, posY, radius).
            // Choose a centre point and a radius that fit inside the page.
            Circle circle = new Circle(150f, 550f, 50f);

            // Set the circle's stroke colour to orange.
            circle.GraphInfo.Color = Color.Orange;

            // Add the circle to the graph's shape collection.
            graph.Shapes.Add(circle);

            // Add the graph (which now contains the circle) to the page.
            page.Paragraphs.Add(graph);

            // Save the PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
