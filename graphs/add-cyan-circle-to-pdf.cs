// Add a Cyan Circle to a PDF
//
// Demonstrates how to create a PDF, draw a filled cyan circle using Aspose.Pdf.Drawing, and save
// the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "circle_output.pdf";

        // Create a new PDF document and ensure it is disposed properly
        using (var doc = new Document())
        {
            // Add a blank page (Pages are 1‑based)
            Page page = doc.Pages.Add();

            // Create a Graph that will host drawing shapes. Use the page size so the shape can be placed anywhere on the page.
            var graph = new Graph(page.PageInfo.Width, page.PageInfo.Height)
            {
                Left = 0,
                Top = 0,
                // No border for the graph itself (optional)
                Border = new BorderInfo(BorderSide.All, 0f, Color.Transparent)
            };

            // Create a circle with centre at (200, 500) and radius 50
            var circle = new Circle(200f, 500f, 50f);
            // Styling is done via GraphInfo – set fill colour (cyan) and optional stroke colour
            circle.GraphInfo.FillColor = Color.Cyan;
            circle.GraphInfo.Color = Color.Black; // stroke colour (optional)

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
