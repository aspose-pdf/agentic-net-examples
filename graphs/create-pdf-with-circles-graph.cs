// Create PDF with Circles Using Aspose.Pdf Graph
//
// Demonstrates how to create a PDF document, add a Graph that spans the page, draw two circles with
// different styles, and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "circles.pdf";

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Retrieve page dimensions (width & height)
            double pageWidth = page.PageInfo.Width;
            double pageHeight = page.PageInfo.Height;

            // Create a Graph that covers the entire page
            Graph graph = new Graph(pageWidth, pageHeight);
            graph.Margin = new MarginInfo(0, 0, 0, 0); // no margin

            // First circle: radius 50, centered at (100, 200)
            Circle circle1 = new Circle(100, 200, 50);
            circle1.GraphInfo.Color = Aspose.Pdf.Color.Blue;          // stroke color
            circle1.GraphInfo.LineWidth = 2;
            circle1.GraphInfo.FillColor = Aspose.Pdf.Color.LightBlue; // fill color

            // Second circle: radius 80, centered at (300, 400)
            Circle circle2 = new Circle(300, 400, 80);
            circle2.GraphInfo.Color = Aspose.Pdf.Color.Red;
            circle2.GraphInfo.LineWidth = 3;
            circle2.GraphInfo.FillColor = Aspose.Pdf.Color.Pink;

            // Add circles to the graph
            graph.Shapes.Add(circle1);
            graph.Shapes.Add(circle2);

            // Place the graph on the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with circles saved to '{outputPath}'.");
    }
}
