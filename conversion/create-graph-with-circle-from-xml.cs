// Create Graph with Circle from XML and Save PDF
//
// Loads a PDF document from an XML representation, creates a Graph containing a Circle shape, adds
// axis labels, and saves the result as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;
using Aspose.Pdf.Text;

class Program
{
    static void Main()
    {
        const string xmlPath = "input.xml";
        const string outputPdf = "output.pdf";

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Load the XML representation of a PDF document
        XmlLoadOptions loadOptions = new XmlLoadOptions();
        using (Document doc = new Document(xmlPath, loadOptions))
        {
            // Ensure there is at least one page to place the graph on
            Page page = doc.Pages.Count > 0 ? doc.Pages[1] : doc.Pages.Add();

            // ------------------------------------------------------------
            // Create a Graph – the only constructors are Graph(width, height)
            // or Graph(float width, float height). Position is set via Left/Top.
            // ------------------------------------------------------------
            float graphWidth = 300f;   // 400 - 100
            float graphHeight = 300f;  // 500 - 200 (chosen positive for demo)
            Graph graph = new Graph(graphWidth, graphHeight)
            {
                Left = 100f,
                Top = 200f,
                // Optional border around the graph
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black)
            };

            // Title of the graph (GraphInfo does NOT contain Title – use Graph.Title)
            graph.Title = new TextFragment("Sample Graph");

            // ------------------------------------------------------------
            // Add a Circle shape. All styling is done through the shape's GraphInfo.
            // ------------------------------------------------------------
            Circle circle = new Circle(250f, 350f, 50f);
            circle.GraphInfo.FillColor = Color.LightGray;   // interior fill
            circle.GraphInfo.Color = Color.Black;          // stroke color
            circle.GraphInfo.LineWidth = 1f;               // stroke width
            graph.Shapes.Add(circle);

            // ------------------------------------------------------------
            // (Optional) Add X‑ and Y‑axis titles as separate TextFragments.
            // The Graph class does not have built‑in axis titles.
            // ------------------------------------------------------------
            TextFragment xAxis = new TextFragment("X Axis")
            {
                // Position the fragment manually – here we place it below the graph.
                // The fragment is added directly to the page, not to the graph.
                TextState = { FontSize = 12, Font = FontRepository.FindFont("Helvetica"), ForegroundColor = Color.Black }
            };
            // Approximate placement (centered under the graph)
            xAxis.Position = new Position(graph.Left + graphWidth / 2, graph.Top - 20);
            page.Paragraphs.Add(xAxis);

            TextFragment yAxis = new TextFragment("Y Axis")
            {
                TextState = { FontSize = 12, Font = FontRepository.FindFont("Helvetica"), ForegroundColor = Color.Black }
            };
            // Rotate the Y‑axis label 90° and place it to the left of the graph.
            yAxis.TextState.Rotation = 90;
            yAxis.Position = new Position(graph.Left - 30, graph.Top + graphHeight / 2);
            page.Paragraphs.Add(yAxis);

            // Add the graph (which now contains the circle) to the page.
            page.Paragraphs.Add(graph);

            // Save the resulting PDF.
            doc.Save(outputPdf);
        }

        Console.WriteLine($"PDF saved to '{outputPdf}'.");
    }
}
