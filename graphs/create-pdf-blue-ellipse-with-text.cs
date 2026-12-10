// Create PDF with Blue Ellipse and Text
//
// Demonstrates how to generate a PDF, add a Graph canvas, draw a blue ellipse and place a 'Hello
// World' text fragment inside it using Aspose.Pdf.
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
        const string outputPath = "TextEllipse.pdf";

        // Create a new PDF document and ensure proper disposal
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a graph canvas (width, height) – use double overload as the float overload is obsolete
            Graph graph = new Graph(500.0, 500.0);
            page.Paragraphs.Add(graph);

            // Define a blue ellipse (left, bottom, width, height)
            Ellipse ellipse = new Ellipse(100f, 100f, 200f, 100f);
            // Styling is done via GraphInfo
            ellipse.GraphInfo.FillColor = Color.Blue;          // fill colour
            ellipse.GraphInfo.Color = Color.Black;            // border colour (optional)

            // Add the text "Hello World" inside the ellipse
            TextFragment tf = new TextFragment("Hello World");
            tf.TextState.FontSize = 24;
            tf.TextState.ForegroundColor = Color.White;
            // Position is relative to the page; adjust as needed
            tf.Position = new Position(150, 150);
            // Attach the text fragment to the shape
            ellipse.Text = tf;

            // Add the ellipse (with its text) to the graph
            graph.Shapes.Add(ellipse);

            // Save the document as PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
