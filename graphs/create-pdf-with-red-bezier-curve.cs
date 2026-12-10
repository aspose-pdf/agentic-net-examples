// Create PDF with Red Bezier Curve
//
// Demonstrates how to generate a PDF, add a 350×300 graph, draw a red Bezier curve, and save the
// document as RedLineCurve.pdf.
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
        // Create a new PDF document.
        using (Document doc = new Document())
        {
            // Add a blank page.
            Page page = doc.Pages.Add();

            // Create a graph of size 350 × 300.
            // Position it 50 points from the left and 100 points from the bottom of the page.
            Graph graph = new Graph(350, 300)
            {
                Left = 50,
                Top = 100,
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black),
                Title = new TextFragment("Red Curve")
            };

            // Define a red curve (Bezier) inside the graph.
            // The array contains pairs of X,Y coordinates for the Bezier control points.
            float[] bezierPoints = new float[] { 10, 10, 100, 150, 200, 50, 300, 200 };
            Curve redCurve = new Curve(bezierPoints)
            {
                GraphInfo =
                {
                    Color = Color.Red,
                    LineWidth = 2f
                }
            };

            // Add the curve to the graph.
            graph.Shapes.Add(redCurve);

            // Add the graph to the page.
            page.Paragraphs.Add(graph);

            // Save the PDF.
            doc.Save("RedLineCurve.pdf");
        }

        Console.WriteLine("PDF with red line curve saved as 'RedLineCurve.pdf'.");
    }
}
