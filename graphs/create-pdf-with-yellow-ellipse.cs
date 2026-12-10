// Create PDF with Yellow Ellipse and Alert Text
//
// Shows how to use Aspose.Pdf to add a Graph, draw a yellow-filled ellipse, place centered "Alert"
// text inside it, and save the result as a PDF.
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
        const string outputPath = "AlertEllipse.pdf";

        using (var doc = new Document())
        {
            Page page = doc.Pages.Add();

            // Create a Graph that will act as a drawing canvas (width, height only)
            var graph = new Graph(500, 500);
            // Optional: set the graph position on the page
            graph.Left = 0;
            graph.Top = 0;

            // Define an ellipse (left, bottom, width, height)
            var ellipse = new Ellipse(100, 100, 300, 200);
            // Styling is done through GraphInfo
            ellipse.GraphInfo.FillColor = Color.Yellow;   // yellow fill
            ellipse.GraphInfo.Color = Color.Black;        // black border

            // Add the ellipse to the graph
            graph.Shapes.Add(ellipse);
            // Attach the graph to the page
            page.Paragraphs.Add(graph);

            // Add the text "Alert" centered inside the ellipse
            var tf = new TextFragment("Alert")
            {
                TextState = { FontSize = 24, ForegroundColor = Color.Black },
                Position = new Position(250, 200), // approximate centre of the ellipse
                HorizontalAlignment = HorizontalAlignment.Center
            };
            page.Paragraphs.Add(tf);

            // Save the PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
