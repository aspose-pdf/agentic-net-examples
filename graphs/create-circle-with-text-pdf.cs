// Create a PDF with a Circle Shape and Centered Text
//
// Shows how to generate a PDF, add a Graph, draw a Circle shape with centered text, and save the
// document using Aspose.Pdf.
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
        const string outputPath = "drawing_circle.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a Graph of the desired size (width, height)
            // Position it on the page with Left and Top
            Graph graph = new Graph(200f, 200f)   // 200 x 200 points
            {
                Left = 100f,                     // X‑position on the page
                Top = 500f,                      // Y‑position on the page (from bottom)
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black) // optional border
            };

            // Create a circle shape (centerX, centerY, radius) – coordinates are relative to the graph
            Circle circle = new Circle(100f, 100f, 80f);
            circle.GraphInfo.Color = Color.Black;          // stroke colour
            circle.GraphInfo.FillColor = Color.LightGray;   // fill colour

            // Text that will appear inside the circle
            TextFragment tf = new TextFragment("Sample");
            tf.TextState.FontSize = 20;
            tf.TextState.ForegroundColor = Color.Black;
            tf.HorizontalAlignment = HorizontalAlignment.Center;
            tf.VerticalAlignment = VerticalAlignment.Center;
            circle.Text = tf; // attach the text to the shape

            // Add the circle to the graph
            graph.Shapes.Add(circle);

            // Add the graph (the only paragraph) to the page
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
