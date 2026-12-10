// Create Graph with Orange Curve and Border in PDF
//
// Shows how to add a 250×300 Graph to a PDF page, draw an orange Bezier curve with a colored line
// and optional border, and save the document as a PDF.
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
        const string outputPath = "OrangeCurveBorder.pdf";

        using (var doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a Graph container of size 250×300
            var graph = new Graph(250, 300)
            {
                // Position the graph on the page (lower‑left corner at (50, 500))
                Left = 50,
                Top = 500,
                // Optional border around the graph
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black),
                // Optional title
                Title = new TextFragment("Orange Curve")
            };

            // Define an orange curve using a Bezier curve shape
            var curve = new Curve(new float[]
            {
                10, 150,   // start point
                60,  50,   // first control point
                190, 250,  // second control point
                240, 150   // end point
            });
            // Set the line color to orange and a visible line width
            curve.GraphInfo.Color = Color.FromRgb(1.0, 0.5, 0.0); // Orange
            curve.GraphInfo.LineWidth = 2f;

            // Add the curve to the graph
            graph.Shapes.Add(curve);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
