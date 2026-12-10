// Create a 250×250 Graph with Teal Dashed Line
//
// Shows how to add a 250×250 Graph to a PDF page, draw a teal line with a 13‑5 dash pattern, and
// save the document as a PDF.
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
        const string outputPath = "TealDashLine135.pdf";

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a page first – a freshly created Document has no pages.
            Page page = doc.Pages.Add();

            // Create a 250×250 graph positioned at (0,0) on the page.
            // Use the double‑precision constructor (the float overload is obsolete).
            Graph graph = new Graph(250.0, 250.0)
            {
                Left = 0,
                Top = 0
            };

            // Create a teal line with dash pattern 13 5.
            // Line constructor expects an array: {x1, y1, x2, y2}.
            Line line = new Line(new float[] { 0, 0, 250, 250 });
            line.GraphInfo.Color = Color.Teal;          // stroke colour
            line.GraphInfo.DashArray = new int[] { 13, 5 }; // dash pattern: 13 on, 5 off

            // Add the line to the graph's shape collection
            graph.Shapes.Add(line);

            // Add the graph to the page's content
            page.Paragraphs.Add(graph);

            // Save the PDF; Document.Save(string) writes PDF regardless of extension
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
