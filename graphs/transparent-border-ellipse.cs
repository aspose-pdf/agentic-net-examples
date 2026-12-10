// Create Transparent Border Ellipse in PDF
//
// Shows how to add a Graph to a PDF page and draw an ellipse whose fill and border are both set to
// transparent using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Graphs), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string outputPath = "TransparentBorderEllipse.pdf";

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add a new page to the document
            Page page = doc.Pages.Add();

            // Create a Graph canvas (size: 400x300 points) – use double constructor as the float overload is obsolete
            Graph graph = new Graph(400.0, 300.0);
            // Optional: position the graph on the page (left margin of 50 points)
            graph.Margin = new MarginInfo(50, 0, 0, 0);

            // Create an ellipse shape (lower‑left X, lower‑left Y, width, height)
            Ellipse ellipse = new Ellipse(100, 100, 200, 150);
            // Transparent fill
            ellipse.GraphInfo.FillColor = Color.Transparent;
            // Transparent border (stroke) – set color to Transparent and a line width (required for the stroke to exist)
            ellipse.GraphInfo.Color = Color.Transparent;
            ellipse.GraphInfo.LineWidth = 1f;

            // Add the ellipse to the graph's shape collection
            graph.Shapes.Add(ellipse);

            // Add the graph to the page's paragraph collection
            page.Paragraphs.Add(graph);

            // Save the PDF to the specified file
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to {outputPath}");
    }
}
