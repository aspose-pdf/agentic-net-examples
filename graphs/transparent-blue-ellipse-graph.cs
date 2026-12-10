// Create Transparent Blue Ellipse in PDF Graph
//
// Demonstrates how to add a graph to a PDF page and draw an ellipse with a semi‑transparent blue
// fill using Color.FromArgb. The example saves the result as TransparentBlueEllipse.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

// Alias the System.IO.Path class to avoid conflict with Aspose.Pdf.Drawing.Path
using IOPath = System.IO.Path;

class Program
{
    static void Main()
    {
        const string outputPath = "TransparentBlueEllipse.pdf";

        // Ensure the output directory exists
        string outputDir = IOPath.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Define graph dimensions (width and height in points)
            double graphWidth = 400;
            double graphHeight = 300;

            // Create a graph (only width/height ctor exists). Position it at (0,0).
            Graph graph = new Graph(graphWidth, graphHeight)
            {
                Left = 0,
                Top = 0
            };

            // Define ellipse bounds using Aspose.Pdf.Drawing.Rectangle (left, bottom, width, height)
            // Original coordinates were (50,50) lower‑left and (350,250) upper‑right, so width = 300, height = 200.
            float ellipseLeft = 50f;
            float ellipseBottom = 50f;
            float ellipseWidth = 300f;   // 350 - 50
            float ellipseHeight = 200f;  // 250 - 50

            // Create the ellipse shape (constructor: Ellipse(left, bottom, width, height))
            Ellipse ellipse = new Ellipse(ellipseLeft, ellipseBottom, ellipseWidth, ellipseHeight);

            // Set a transparent blue fill (alpha 128 out of 255) via GraphInfo
            ellipse.GraphInfo.FillColor = Color.FromArgb(128, 0, 0, 255);

            // Optionally set a visible border (stroke) and line width
            ellipse.GraphInfo.Color = Color.Black; // Stroke color
            ellipse.GraphInfo.LineWidth = 1f;

            // Add the ellipse to the graph
            graph.Shapes.Add(ellipse);

            // Add the graph to the page's paragraph collection
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
