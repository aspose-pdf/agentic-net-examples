// Create PDF with Two Colored Curves
//
// Shows how to generate a PDF, insert a 200 × 200 graph, and draw two line curves in different
// colors using Aspose.Pdf.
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
        const string outputPath = "TwoCurves.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create a graph of size 200 × 200 points (use double ctor as the float ctor is obsolete)
            Graph graph = new Graph(200.0, 200.0)
            {
                // Position the graph on the page (optional)
                Left = 50,   // 50 points from the left edge of the page
                Top = 700    // 700 points from the bottom edge of the page
            };

            // ---------------------------------------------------------------------
            // Helper to build a point array for a polyline (interleaved X,Y) and scale it
            // to the graph size. The graph width (200) maps to X range 0‑10, height (200)
            // maps to Y range 0‑25.
            // ---------------------------------------------------------------------
            float[] BuildPoints(double[] xs, double[] ys, double xScale, double yScale)
            {
                float[] pts = new float[xs.Length * 2];
                for (int i = 0; i < xs.Length; i++)
                {
                    pts[2 * i] = (float)(xs[i] * xScale);
                    pts[2 * i + 1] = (float)(ys[i] * yScale);
                }
                return pts;
            }

            // First curve – red color
            double[] xVals = { 0, 2, 4, 6, 8, 10 };
            double[] yVals1 = { 0, 1, 4, 9, 16, 25 };
            // Scale X to fit 0‑10 into 200 points (20 pts per unit), Y to fit 0‑25 into 200 points (8 pts per unit)
            Line line1 = new Line(BuildPoints(xVals, yVals1, 20.0, 8.0))
            {
                GraphInfo = new GraphInfo
                {
                    Color = Color.FromRgb(1, 0, 0), // red stroke
                    LineWidth = 2
                }
            };

            // Second curve – blue color (mirrored Y values)
            double[] yVals2 = { 25, 16, 9, 4, 1, 0 };
            Line line2 = new Line(BuildPoints(xVals, yVals2, 20.0, 8.0))
            {
                GraphInfo = new GraphInfo
                {
                    Color = Color.FromRgb(0, 0, 1), // blue stroke
                    LineWidth = 2
                }
            };

            // Add both lines to the graph's Shapes collection
            graph.Shapes.Add(line1);
            graph.Shapes.Add(line2);

            // Place the graph on the page
            page.Paragraphs.Add(graph);

            // Save the PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
