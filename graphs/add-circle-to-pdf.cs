// Add Circle to PDF using Aspose.Pdf
//
// Demonstrates how to draw a circle with a specific center and radius on a PDF page using
// Aspose.Pdf's Graph and Circle classes, then saves the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "circle.pdf";

        // Create a new PDF document and ensure proper disposal
        using (var doc = new Document())
        {
            // Add a page (pages are 1‑based)
            Page page = doc.Pages.Add();

            // Create a Graph – the only object that can be added to page.Paragraphs
            var graph = new Graph(300, 300) // width, height of the drawing area
            {
                Left = 0,
                Top = 0
            };

            // Define a circle with center (150,150) and radius 75
            var circle = new Circle(150f, 150f, 75f)
            {
                GraphInfo = new GraphInfo
                {
                    Color = Color.Black,        // stroke color
                    FillColor = Color.LightGray // fill color
                }
            };

            // Add the circle to the graph's shape collection
            graph.Shapes.Add(circle);

            // Add the graph (which is a BaseParagraph) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with circle saved to '{outputPath}'.");
    }
}
