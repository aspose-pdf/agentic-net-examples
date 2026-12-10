// Create a Purple Filled Circle in PDF
//
// Demonstrates how to draw a circle shape, set its fill color using GraphInfo.FillColor, add it to
// a Graph container, and save the PDF document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;

// Alias to disambiguate System.IO.Path from Aspose.Pdf.Drawing.Path
using IOPath = System.IO.Path;

class Program
{
    static void Main()
    {
        const string outputPath = "filled_circle.pdf";

        // Ensure the output directory exists (use the IOPath alias to avoid ambiguity)
        string outputDir = IOPath.GetDirectoryName(IOPath.GetFullPath(outputPath));
        if (!Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Create a Graph container – this is the paragraph that can be added to the page
            // Width and height define the drawing canvas; values can be larger than the shape itself.
            Graph graph = new Graph(400, 400)
            {
                // Position the graph on the page (optional). Here we place it near the bottom‑left.
                Left = 0,
                Top = 0
            };

            // Define a circle shape (center at (200,400), radius 100)
            Circle circle = new Circle(200, 400, 100);
            // Apply fill color via the shape's GraphInfo (style object)
            circle.GraphInfo.FillColor = Color.FromRgb(0.5, 0.0, 0.5); // Purple

            // Add the circle to the graph's shape collection
            graph.Shapes.Add(circle);

            // Add the graph (which now contains the filled circle) to the page's paragraphs collection
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with a purple filled circle saved to '{outputPath}'.");
    }
}
