// Create Transparent Red Ellipse in PDF
//
// Demonstrates adding a Graph to a PDF page and drawing an ellipse with a 50% transparent red fill
// using Color.FromArgb.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "TransparentRedEllipse.pdf";

        using (var doc = new Document())
        {
            // Add a new page
            Page page = doc.Pages.Add();

            // Create a Graph container (size: 500 x 500 points)
            // Use the double‑based constructor as the float overload is obsolete.
            var graph = new Graph(500.0, 500.0)
            {
                // Position the graph on the page (optional)
                Left = 0,
                Top = 0
            };

            // Create an ellipse shape.
            // Constructor: Ellipse(left, bottom, width, height)
            var ellipse = new Ellipse(100f, 200f, 300f, 200f);

            // Apply a transparent red fill (alpha = 128 => 50% opacity)
            ellipse.GraphInfo.FillColor = Color.FromArgb(128, 255, 0, 0);
            // Optional stroke (border) settings
            ellipse.GraphInfo.Color = Color.Black;
            ellipse.GraphInfo.LineWidth = 1f;

            // Add the ellipse to the graph
            graph.Shapes.Add(ellipse);

            // Add the graph to the page's paragraph collection
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to {outputPath}");
    }
}
