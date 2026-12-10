// Create Red-to-Yellow Gradient Ellipse in PDF
//
// Demonstrates how to draw an ellipse with a red‑to‑yellow axial gradient fill using Aspose.Pdf's
// Graph API and save it as a PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        // Create a new PDF document
        using (var doc = new Document())
        {
            // Add a blank page to the document
            Page page = doc.Pages.Add();

            // Create a Graph object with double dimensions (width, height)
            var graph = new Graph(500.0, 500.0);

            // Define an ellipse shape within the graph (left, bottom, width, height)
            // The ellipse will occupy the rectangle from (50,50) to (450,450)
            var ellipse = new Ellipse(50.0f, 50.0f, 400.0f, 400.0f);

            // Create a linear gradient from red to yellow using GradientAxialShading
            var axialGradient = new GradientAxialShading(Color.Red, Color.Yellow)
            {
                Start = new Point(50, 50),   // gradient start point (matches ellipse top‑left)
                End   = new Point(450, 450)  // gradient end point (matches ellipse bottom‑right)
            };

            // Apply the gradient as the fill color of the ellipse via GraphInfo.FillColor
            ellipse.GraphInfo.FillColor = new Color { PatternColorSpace = axialGradient };
            // Optional: set a stroke color for the ellipse outline
            ellipse.GraphInfo.Color = Color.Black;

            // Add the ellipse to the graph's shape collection
            graph.Shapes.Add(ellipse);

            // Add the graph to the page's paragraph collection so it appears in the PDF
            page.Paragraphs.Add(graph);

            // Save the PDF document to a file named "GradientEllipse.pdf"
            doc.Save("GradientEllipse.pdf");
        }

        Console.WriteLine("PDF with gradient ellipse saved as 'GradientEllipse.pdf'.");
    }
}
