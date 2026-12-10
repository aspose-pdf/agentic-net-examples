// Create PDF with Dashed Magenta Rectangle
//
// Demonstrates how to generate a PDF, add a Graph, and draw a rectangle with a magenta fill and a
// black dashed border using Aspose.Pdf.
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
        // Path for the output PDF
        const string outputPath = "DashedBorderRect.pdf";

        // Ensure the output directory exists (optional)
        string outputDir = System.IO.Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Create a Graph object that defines the drawing area (width, height)
            // Use the double‑based constructor (the float one is obsolete).
            Graph graph = new Graph(200.0, 100.0)   // width = 200, height = 100
            {
                Left = 100.0,   // X‑position on the page
                Top = 500.0     // Y‑position on the page (distance from top edge)
            };

            // Create a rectangle shape inside the graph.
            // The rectangle's coordinates are relative to the graph's origin (0,0).
            Aspose.Pdf.Drawing.Rectangle rect = new Aspose.Pdf.Drawing.Rectangle(0.0f, 0.0f, 200.0f, 100.0f);

            // Set magenta fill color (RGB values are 0‑1 range)
            rect.GraphInfo.FillColor = Color.FromRgb(1.0, 0.0, 1.0); // magenta

            // Configure the border (stroke): black color, 2‑point width, dashed pattern
            rect.GraphInfo.Color = Color.Black;          // stroke color
            rect.GraphInfo.LineWidth = 2.0f;             // stroke width
            rect.GraphInfo.DashArray = new int[] { 3, 3 }; // dash length 3, gap length 3 (int[] required)

            // Add the rectangle to the graph's shape collection
            graph.Shapes.Add(rect);

            // Add the graph to the page's paragraph collection so it gets rendered
            page.Paragraphs.Add(graph);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF with dashed magenta rectangle saved to '{outputPath}'.");
    }
}
