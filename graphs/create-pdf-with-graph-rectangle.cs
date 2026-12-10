// Create PDF with Graph and Rectangle
//
// Demonstrates how to create a PDF document, add a page, insert a 400x300 Graph, draw a rectangle
// inside it, and save the file as output.pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "output.pdf";

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a page to the document
            Page page = doc.Pages.Add();

            // Create a Graph of size 400x300 (width, height)
            Graph graph = new Graph(400f, 300f)
            {
                // Position the graph on the page: lower‑left corner at (50, 500)
                Left = 50f,
                Top  = 500f
            };

            // Add a rectangle shape that fills the whole graph area
            var rect = new Aspose.Pdf.Drawing.Rectangle(0f, 0f, 400f, 300f);
            rect.GraphInfo.Color = Aspose.Pdf.Color.Black;          // border colour
            rect.GraphInfo.FillColor = Aspose.Pdf.Color.LightGray;   // fill colour
            graph.Shapes.Add(rect);

            // Insert the graph into the page's content
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
