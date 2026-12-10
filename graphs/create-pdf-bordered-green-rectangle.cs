// Create PDF with Bordered Green Rectangle
//
// Demonstrates how to use Aspose.Pdf's Graph object to draw a rectangle with a green fill and black
// border, add it to a page, and save the document as a PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Create a Graph that covers the whole page (width, height constructor)
            Graph graph = new Graph(page.PageInfo.Width, page.PageInfo.Height);
            // Position the graph at the page origin (optional, defaults to 0,0)
            graph.Left = 0;
            graph.Top = 0;

            // Define a rectangle shape inside the graph
            // Constructor: Rectangle(left, bottom, width, height)
            Aspose.Pdf.Drawing.Rectangle shape = new Aspose.Pdf.Drawing.Rectangle(100, 200, 200, 200);
            // Set fill color to green and border (stroke) color to black
            shape.GraphInfo.FillColor = Aspose.Pdf.Color.Green;
            shape.GraphInfo.Color = Aspose.Pdf.Color.Black; // border color
            shape.GraphInfo.LineWidth = 1; // optional line width

            // Add the rectangle shape to the graph
            graph.Shapes.Add(shape);

            // Add the graph to the page's paragraph collection
            page.Paragraphs.Add(graph);

            // Save the PDF as BorderedGreenRect.pdf (PDF format by default)
            doc.Save("BorderedGreenRect.pdf");
        }

        Console.WriteLine("PDF created: BorderedGreenRect.pdf");
    }
}
