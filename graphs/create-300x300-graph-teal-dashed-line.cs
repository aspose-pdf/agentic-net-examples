// Create 300×300 Graph with Teal Dashed Line in PDF
//
// Demonstrates how to add a 300×300 graph to a PDF, draw a horizontal teal line with a dash pattern
// of 18‑6, and save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "TealDashLine186.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a 300×300 graph and position it on the page
            Graph graph = new Graph(300.0, 300.0)   // use double constructor as the float overload is obsolete
            {
                Left = 50,   // X‑position of the graph on the page
                Top = 500    // Y‑position of the graph on the page
            };

            // Create a horizontal line 300 units long
            Line line = new Line(new float[] { 0, 0, 300, 0 });
            // Use FromArgb (0‑255 range) to avoid the 0..1 range restriction of FromRgb
            line.GraphInfo.Color = Color.FromArgb(0, 128, 128); // teal
            line.GraphInfo.LineWidth = 1;
            line.GraphInfo.DashArray = new int[] { 18, 6 };

            // Add the line to the graph and the graph to the page
            graph.Shapes.Add(line);
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF to '{outputPath}'.");
    }
}
