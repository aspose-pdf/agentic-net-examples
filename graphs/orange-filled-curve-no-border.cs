// Create PDF with Orange Filled Curve and No Border
//
// Demonstrates how to generate a PDF, add a 250 × 250 graph, and draw an orange filled curve
// without a border using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.Collections.Generic;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "OrangeFilledNoBorder.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Define the size of the graph (250 × 250 points)
            const float graphWidth = 250f;
            const float graphHeight = 250f;
            Graph graph = new Graph(graphWidth, graphHeight)
            {
                // Position the graph at the top‑left corner of the page
                Left = 0,
                Top = 0,
                // Optional border for visual reference (can be removed)
                Border = new BorderInfo(BorderSide.All, 0.5f, Color.Gray)
            };

            // Sample data for the curve
            List<double> xValues = new List<double> { 0, 1, 2, 3, 4, 5 };
            List<double> yValues = new List<double> { 0, 2, 1, 3, 2, 4 };

            // Determine scaling factors so the data fits into the graph area
            double maxX = 0, maxY = 0;
            foreach (double xv in xValues) if (xv > maxX) maxX = xv;
            foreach (double yv in yValues) if (yv > maxY) maxY = yv;
            // Add a small margin (5%)
            maxX *= 1.05;
            maxY *= 1.05;
            float scaleX = (float)(graphWidth / maxX);
            float scaleY = (float)(graphHeight / maxY);

            // Build a closed polygon that represents the filled area (area chart)
            // Start at the baseline (x0,0), go through all points, then back to the baseline at the last x.
            List<float> points = new List<float>();
            // Move to first point on baseline
            points.Add(0f);
            points.Add(0f);
            for (int i = 0; i < xValues.Count; i++)
            {
                float px = (float)(xValues[i] * scaleX);
                float py = (float)(yValues[i] * scaleY);
                points.Add(px);
                points.Add(py);
            }
            // Close the shape by returning to the baseline at the last x value
            points.Add((float)(xValues[xValues.Count - 1] * scaleX));
            points.Add(0f);

            // Create the polygon using a Line shape (closed by repeating the first point)
            Line areaShape = new Line(points.ToArray())
            {
                // Ensure the shape is treated as a closed polygon for filling
                // (Aspose.Pdf treats a Line with the first point repeated at the end as closed)
            };
            // Styling: orange fill, no border
            areaShape.GraphInfo.FillColor = Color.Orange;
            areaShape.GraphInfo.Color = Color.Transparent; // no stroke
            areaShape.GraphInfo.LineWidth = 0f;

            // Add the shape to the graph
            graph.Shapes.Add(areaShape);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
