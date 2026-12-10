// Create PDF with Gold Dashed Line in Graph
//
// Shows how to generate a PDF, add a 400×300 graph, draw a gold line with a dash pattern and a dash
// phase of 24, and save the document as a PDF file.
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
        const string outputPath = "GoldDashPhase24Line.pdf";

        using (Document doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a Graph container of size 400×300 and position it on the page
            Graph graph = new Graph(400, 300)
            {
                Left = 50,               // X‑coordinate of lower‑left corner
                Top = 400,               // Y‑coordinate of lower‑left corner (PDF origin is bottom‑left)
                Title = new TextFragment("Sample Graph")
            };

            // Create a gold line with dash pattern 5‑on/5‑off and dash phase 24
            Line goldLine = new Line(new float[] { 0f, 150f, 400f, 150f }); // horizontal line across the graph
            goldLine.GraphInfo.Color = Color.FromRgb(1.0, 0.843, 0.0); // gold color
            goldLine.GraphInfo.LineWidth = 2f;
            goldLine.GraphInfo.DashArray = new int[] { 5, 5 };
            goldLine.GraphInfo.DashPhase = 24;

            // Add the line to the graph and the graph to the page
            graph.Shapes.Add(goldLine);
            page.Paragraphs.Add(graph);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
