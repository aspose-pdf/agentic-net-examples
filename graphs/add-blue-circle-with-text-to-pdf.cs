using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string outputPath = "circle.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a graph that will host the circle. Width/height must cover the shape.
            var graph = new Graph(500f, 800f)
            {
                Left = 0f,
                Top = 0f
            };

            // Circle parameters: center (200,600) with radius 50 (float literals required).
            float centerX = 200f;
            float centerY = 600f;
            float radius = 50f;

            // Create the circle shape and set its fill colour to blue.
            var circle = new Circle(centerX, centerY, radius);
            circle.GraphInfo.FillColor = Color.Blue;          // fill colour
            circle.GraphInfo.Color = Color.Transparent;      // optional: no stroke

            // Add the circle to the graph's shape collection.
            graph.Shapes.Add(circle);

            // Add the graph (a BaseParagraph) to the page.
            page.Paragraphs.Add(graph);

            // Create a text fragment to place inside the circle.
            var tf = new TextFragment("Hello World")
            {
                Position = new Position(centerX - 30f, centerY - 5f),
                TextState = { FontSize = 12, ForegroundColor = Color.White }
            };

            // Add the text fragment to the page.
            page.Paragraphs.Add(tf);

            // Save the PDF document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
