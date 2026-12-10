// Create PDF with Filled Cyan and Orange Curves
//
// Demonstrates how to generate a PDF, add a 400×300 graph, draw two closed Line shapes filled with
// cyan and orange colors, and save the document as a PDF file.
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
        const string outputPath = "CyanOrangeFilledCurves.pdf";

        using (var doc = new Document())
        {
            // Add a page
            Page page = doc.Pages.Add();

            // Create a graph (400 × 300 points) and position it on the page
            var graph = new Graph(400, 300)
            {
                Left = 50,               // lower‑left X coordinate
                Top = 400,               // lower‑left Y coordinate (upper‑right will be Top+Height)
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black)
            };

            // ----- First filled curve – cyan -----
            // A closed poly‑line (Line shape) is used to represent a filled curve.
            var cyanCurve = new Line(new float[]
            {
                0,   0,    // start point (bottom‑left of the graph)
                80, 120,
                160, 80,
                240,150,
                320, 30,
                400, 0,    // back to bottom‑right
                0,   0     // close the shape
            });
            cyanCurve.GraphInfo.FillColor = Color.Cyan;   // fill colour
            cyanCurve.GraphInfo.Color = Color.Cyan;       // optional stroke colour
            graph.Shapes.Add(cyanCurve);

            // ----- Second filled curve – orange -----
            var orangeCurve = new Line(new float[]
            {
                0,   300,   // start point (top‑left of the graph)
                80, 180,
                160,220,
                240,150,
                320,270,
                400,300,   // back to top‑right
                0,   300   // close the shape
            });
            orangeCurve.GraphInfo.FillColor = Color.Orange;
            orangeCurve.GraphInfo.Color = Color.Orange;
            graph.Shapes.Add(orangeCurve);

            // Add the graph to the page and save the document
            page.Paragraphs.Add(graph);
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
