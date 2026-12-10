// Create a Graph with Dashed Lines in PDF
//
// Demonstrates how to add a sized graph with a border and two lines using custom dash patterns,
// then save the result as a PDF.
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
        const string outputPath = "TwoSimpleDashLines.pdf";

        // Ensure the output directory exists (disambiguate System.IO.Path)
        string outputDir = System.IO.Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph of size 350×400 points (use double ctor)
            Graph graph = new Graph(350.0, 400.0)
            {
                // Set a black border around the graph using BorderInfo
                Border = new BorderInfo(BorderSide.All, 1f, Aspose.Pdf.Color.Black)
            };

            // First line: dash pattern 1 1
            Line line1 = new Line(new float[] { 0, 0, 350, 0 });
            line1.GraphInfo.DashArray = new int[] { 1, 1 };
            line1.GraphInfo.DashPhase = 0;
            graph.Shapes.Add(line1);

            // Second line: dash pattern 2 2
            Line line2 = new Line(new float[] { 0, 20, 350, 20 });
            line2.GraphInfo.DashArray = new int[] { 2, 2 };
            line2.GraphInfo.DashPhase = 0;
            graph.Shapes.Add(line2);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
