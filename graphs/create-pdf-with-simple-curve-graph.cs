// Create PDF with Simple Curve Graph
//
// Shows how to generate a PDF, add a 400×300 graph containing a Bezier curve, and save it as
// GraphCurve1.pdf using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;
using IOPath = System.IO.Path;

class Program
{
    static void Main()
    {
        // Output file name
        const string outputPath = "GraphCurve1.pdf";

        // Ensure the output directory exists (disambiguated System.IO.Path)
        string outputDir = IOPath.GetDirectoryName(IOPath.GetFullPath(outputPath));
        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document
        using (var doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a graph of size 400×300. Graph is a BaseParagraph, so add it to page.Paragraphs.
            var graph = new Graph(400, 300)
            {
                Left = 20,               // position inside the page
                Top = 20,
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black),
                Title = new TextFragment("Simple Curve")
            };

            // Define a simple Bezier curve: (0,150) → (100,0) → (200,300) → (400,150)
            var curve = new Curve(new float[] { 0f, 150f, 100f, 0f, 200f, 300f, 400f, 150f });
            curve.GraphInfo.Color = Color.Blue;      // stroke color
            curve.GraphInfo.LineWidth = 2f;           // stroke thickness

            // Add the curve to the graph
            graph.Shapes.Add(curve);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with graph saved to '{outputPath}'.");
    }
}
