// Draw Arc with Red Border and Blue Fill
//
// Demonstrates how to create a PDF, add a Graph container, draw an Arc with a red stroke and blue
// fill, and save the document using Aspose.Pdf.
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
        const string outputPath = "arc_output.pdf";

        // Ensure the output directory exists (use fully qualified System.IO.Path to avoid ambiguity)
        string outDir = System.IO.Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outDir) && !Directory.Exists(outDir))
            Directory.CreateDirectory(outDir);

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a Graph container – all drawing shapes must be added to a Graph
            Graph graph = new Graph(500, 500)   // width, height of the graph canvas
            {
                // Position the graph on the page (optional)
                Left = 0,
                Top = 0
            };

            // Define an arc that fits inside the rectangle (llx=100,lly=500,urx=300,ury=700)
            // Center = (200,600), radius = 100, start angle = 0°, sweep = 180°
            Arc arc = new Arc(200f, 600f, 100f, 0f, 180f);

            // Styling is done via GraphInfo, not Pen/FillColor properties
            arc.GraphInfo.Color = Color.Red;          // border (stroke) color
            arc.GraphInfo.LineWidth = 2f;             // border thickness
            arc.GraphInfo.FillColor = Color.Blue;     // fill color

            // Add the arc to the graph and the graph to the page
            graph.Shapes.Add(arc);
            page.Paragraphs.Add(graph);

            // Save the PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with arc saved to '{outputPath}'.");
    }
}
