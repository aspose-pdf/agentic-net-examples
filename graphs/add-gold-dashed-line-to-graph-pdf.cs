using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "GoldDashLine279.pdf";

        // Create a new PDF document
        using (var doc = new Document())
        {
            // Add a page
            Page page = doc.Pages.Add();

            // -------------------------------------------------
            // Add a 300 × 300 graph (Graph) to the page
            // -------------------------------------------------
            var graph = new Graph(300, 300)
            {
                // Position the graph on the page (optional)
                Left = 50,
                Top = 500,
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black),
                Title = new TextFragment("Demo Graph")
            };

            // -------------------------------------------------
            // Draw a gold dashed line inside the graph
            // -------------------------------------------------
            // A line shape is defined by a flat array of points (x1, y1, x2, y2, ...)
            var goldLine = new Line(new float[] { 0f, 150f, 300f, 150f })
            {
                // Styling is done via GraphInfo
                GraphInfo =
                {
                    Color = Color.Gold,
                    LineWidth = 2f,
                    // DashArray defines the on/off pattern (27 on, 9 off)
                    DashArray = new[] { 27, 9 }
                }
            };

            // Add the line to the graph's shape collection
            graph.Shapes.Add(goldLine);

            // Add the graph (which is a BaseParagraph) to the page
            page.Paragraphs.Add(graph);

            // Save the document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
