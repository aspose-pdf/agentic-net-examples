// Fill Arc with Green Color in PDF
//
// Shows how to create a Graph container, add an Arc shape, set its interior fill to green using
// GraphInfo.FillColor, and save the resulting PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing; // Graph, Arc, etc.

class Program
{
    static void Main()
    {
        const string outputPath = "arc_filled.pdf";

        // Ensure the output directory exists (use fully‑qualified System.IO.Path to avoid ambiguity)
        string outputDir = System.IO.Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document
        using (var doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a Graph container (size can be adjusted as needed)
            var graph = new Graph(300, 200)
            {
                Left = 50,
                Top = 50,
                Border = new BorderInfo(BorderSide.All, 0.5f, Color.Black)
            };

            // Define an Arc shape. Parameters: centerX, centerY, radius, startAngle, sweepAngle
            var arc = new Arc(150, 100, 50, 0, 270);
            // Fill the interior of the arc with green and outline it with black
            arc.GraphInfo.FillColor = Color.Green;
            arc.GraphInfo.Color = Color.Black; // stroke colour

            // Add the arc to the graph
            graph.Shapes.Add(arc);

            // Add the graph (which now contains the arc) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with green‑filled arc saved to '{outputPath}'.");
    }
}
