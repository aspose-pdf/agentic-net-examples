// Create Graph with Cyan Curve and Border in PDF
//
// Shows how to add a 250×350 Graph with a black border and a cyan cubic Bezier curve to a PDF
// document using Aspose.Pdf, then save the file.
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
        const string outputPath = "CyanCurveBorder.pdf";

        // Ensure the output directory exists
        string outputDir = System.IO.Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a single page
            Page page = doc.Pages.Add();

            // Create a graph of size 250x350 points
            Graph graph = new Graph(250.0, 350.0)
            {
                // Set a black border around the graph
                Border = new BorderInfo(BorderSide.All, 1f, Aspose.Pdf.Color.Black)
            };

            // Create a cyan cubic Bezier curve (requires 8 coordinates)
            // Points: start (20,300), control1 (120,50), control2 (150,50), end (230,300)
            Curve cyanCurve = new Curve(new float[] { 20f, 300f, 120f, 50f, 150f, 50f, 230f, 300f })
            {
                GraphInfo = new GraphInfo
                {
                    Color = Aspose.Pdf.Color.Cyan,
                    LineWidth = 2f
                }
            };

            // Add the curve to the graph's shape collection
            graph.Shapes.Add(cyanCurve);

            // Add the graph to the page's content
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
