// Create PDF with Dashed Line Graph
//
// Shows how to generate a PDF, add a 350×400 Graph, draw a line with dash pattern 3 2 inside it,
// and save the document as DashedLine.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "DashedLine.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // -------------------------------------------------
            // Create a Graph that will serve as the drawing canvas
            // Width = 350, Height = 400
            // Position it 50 points from the left and 50 points from the top of the page
            // -------------------------------------------------
            Graph graph = new Graph(350, 400)
            {
                Left = 50,
                Top = 50,
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black) // optional border for the graph area
            };

            // -------------------------------------------------
            // Add a dashed line (dash pattern 3 2) inside the graph
            // Line goes from (100, 200) to (300, 200) – coordinates are relative to the graph origin
            // -------------------------------------------------
            Line dashedLine = new Line(new float[] { 100, 200, 300, 200 });
            dashedLine.GraphInfo.Color = Color.Black;          // stroke color
            dashedLine.GraphInfo.LineWidth = 1f;                // line thickness
            dashedLine.GraphInfo.DashArray = new int[] { 3, 2 }; // dash pattern: 3 points dash, 2 points gap

            // Add the line to the graph's shape collection
            graph.Shapes.Add(dashedLine);

            // Add the graph (which now contains the line) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to {outputPath}");
    }
}
