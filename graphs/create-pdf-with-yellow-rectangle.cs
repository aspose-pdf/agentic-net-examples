// Create PDF with Yellow Filled Rectangle and Black Border
//
// Demonstrates how to generate a PDF, add a full‑page Graph, and draw a rectangle shape with a
// yellow fill and black border.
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
        // Output file name
        const string outputPath = "YellowBorderRect.pdf";

        // Ensure the output directory exists (use fully‑qualified System.IO.Path to avoid ambiguity)
        string outputDir = System.IO.Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Define a Graph that occupies the whole page (Graph ctor takes only width and height)
            double pageWidth = page.PageInfo.Width;
            double pageHeight = page.PageInfo.Height;
            Graph graph = new Graph(pageWidth, pageHeight);

            // Create a rectangle shape (left, bottom, width, height)
            Aspose.Pdf.Drawing.Rectangle rect = new Aspose.Pdf.Drawing.Rectangle(100, 100, 300, 200);
            // Styling is done via the shape's GraphInfo property
            rect.GraphInfo.FillColor = Color.Yellow;   // Yellow fill
            rect.GraphInfo.Color = Color.Black;       // Black border
            rect.GraphInfo.LineWidth = 1;              // Border thickness

            // Add the rectangle to the graph and the graph to the page
            graph.Shapes.Add(rect);
            page.Paragraphs.Add(graph);

            // Save the PDF to the specified path
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
