// Create PDF with Multiple Gradient-Filled Ellipses
//
// Demonstrates how to add a Graph to a PDF page and draw three ellipses with axial gradient fills
// at different positions, then save the document.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "MultiEllipses.pdf";

        // Create a new PDF document
        using (var doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create a Graph that covers the whole page (width, height)
            var graph = new Graph((float)page.PageInfo.Width, (float)page.PageInfo.Height)
            {
                Left = 0,
                Top = 0,
                Border = new BorderInfo(BorderSide.All, 0f, Color.Transparent) // optional border
            };

            // ---------- First ellipse (blue → green) ----------
            // Rectangle coordinates: left=100, bottom=600, right=300, top=800
            var ellipse1 = new Ellipse(100f, 600f, 200f, 200f);
            ellipse1.GraphInfo.FillColor = new Color
            {
                PatternColorSpace = new GradientAxialShading(Color.FromRgb(0, 0, 1), Color.FromRgb(0, 1, 0))
                {
                    Start = new Point(100f, 600f),
                    End   = new Point(300f, 800f)
                }
            };
            graph.Shapes.Add(ellipse1);

            // ---------- Second ellipse (red → yellow) ----------
            // Rectangle coordinates: left=350, bottom=500, right=550, top=700
            var ellipse2 = new Ellipse(350f, 500f, 200f, 200f);
            ellipse2.GraphInfo.FillColor = new Color
            {
                PatternColorSpace = new GradientAxialShading(Color.FromRgb(1, 0, 0), Color.FromRgb(1, 1, 0))
                {
                    Start = new Point(350f, 500f),
                    End   = new Point(550f, 700f)
                }
            };
            graph.Shapes.Add(ellipse2);

            // ---------- Third ellipse (purple → pink) ----------
            // Rectangle coordinates: left=200, bottom=300, right=400, top=500
            var ellipse3 = new Ellipse(200f, 300f, 200f, 200f);
            ellipse3.GraphInfo.FillColor = new Color
            {
                PatternColorSpace = new GradientAxialShading(Color.FromRgb(0.5, 0, 0.5), Color.FromRgb(1, 0.75, 0.8))
                {
                    Start = new Point(200f, 300f),
                    End   = new Point(400f, 500f)
                }
            };
            graph.Shapes.Add(ellipse3);

            // Add the graph (which now contains the three ellipses) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
