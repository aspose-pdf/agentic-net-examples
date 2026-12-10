// Create PDF with Green and Red Curves Graph
//
// Shows how to generate a PDF, add a 350 × 300 graph, draw two line series colored green and red,
// and save the file as GreenRedCurves.pdf.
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
        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Define the size of the graph (350 × 300 points)
            const float graphWidth = 350f;
            const float graphHeight = 300f;

            // Create a Graph – this is the drawing canvas for our chart
            Graph graph = new Graph(graphWidth, graphHeight)
            {
                // Position the graph on the page (optional – default is (0,0))
                Left = 0,
                Top = 0,
                // Add a title
                Title = new TextFragment("Green and Red Curves")
            };

            // -----------------------------------------------------------------
            // Helper to convert a data value to a Y‑coordinate inside the graph.
            // The graph's origin is at the bottom‑left, so larger values are higher.
            // -----------------------------------------------------------------
            float MaxValue = 40f; // highest value among both series
            float ScaleY = graphHeight / MaxValue; // points per unit

            // X‑coordinates for four equally‑spaced points across the width
            float[] xPos = new float[] { 0f, graphWidth / 3f, 2f * graphWidth / 3f, graphWidth };

            // -------------------- Green series --------------------
            float[] greenY = new float[] { 10f * ScaleY, 30f * ScaleY, 20f * ScaleY, 40f * ScaleY };
            float[] greenPoints = new float[8];
            for (int i = 0; i < 4; i++)
            {
                greenPoints[i * 2] = xPos[i];
                greenPoints[i * 2 + 1] = greenY[i];
            }
            Line greenLine = new Line(greenPoints);
            greenLine.GraphInfo.Color = Color.Green;
            greenLine.GraphInfo.LineWidth = 2f;
            graph.Shapes.Add(greenLine);

            // -------------------- Red series --------------------
            float[] redY = new float[] { 15f * ScaleY, 25f * ScaleY, 5f * ScaleY, 35f * ScaleY };
            float[] redPoints = new float[8];
            for (int i = 0; i < 4; i++)
            {
                redPoints[i * 2] = xPos[i];
                redPoints[i * 2 + 1] = redY[i];
            }
            Line redLine = new Line(redPoints);
            redLine.GraphInfo.Color = Color.Red;
            redLine.GraphInfo.LineWidth = 2f;
            graph.Shapes.Add(redLine);

            // Add the graph (which contains the two curves) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save("GreenRedCurves.pdf");
        }
    }
}
