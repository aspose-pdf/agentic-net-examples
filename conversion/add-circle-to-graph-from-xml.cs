// Add Circle Shape to PDF from XML
//
// Loads a PDF document from an XML representation, finds or creates a Graph on the first page, adds
// a styled Circle shape, and saves the modified document as a PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Conversion), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string xmlPath = "input.xml";
        const string pdfPath = "output.pdf";

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Load the PDF content from the XML representation
        using (Document doc = new Document(xmlPath, new XmlLoadOptions()))
        {
            // Ensure there is at least one page
            if (doc.Pages.Count == 0)
                doc.Pages.Add();

            // Use the first page for simplicity
            Page page = doc.Pages[1];

            // Try to find an existing Graph on the page
            Graph graph = null;
            foreach (var paragraph in page.Paragraphs)
            {
                if (paragraph is Graph existingGraph)
                {
                    graph = existingGraph;
                    break;
                }
            }

            // If no Graph exists, create a new one and add it to the page
            if (graph == null)
            {
                // Create a Graph sized to the page (width, height)
                graph = new Graph(page.PageInfo.Width, page.PageInfo.Height)
                {
                    Left = 0,
                    Top = 0
                };
                page.Paragraphs.Add(graph);
            }

            // Define the bounding rectangle for the circle (left, bottom, width, height)
            // Here we use the same values as the original example (100,100)-(200,200)
            float left = 100f;
            float bottom = 100f;
            float width = 100f;   // 200 - 100
            float height = 100f;  // 200 - 100

            // Compute centre and radius for the Circle constructor
            float centerX = left + width / 2f;
            float centerY = bottom + height / 2f;
            float radius = Math.Min(width, height) / 2f;

            // Create the circle shape (posX, posY, radius)
            Circle circle = new Circle(centerX, centerY, radius);

            // Styling is done via GraphInfo on the shape
            circle.GraphInfo.FillColor = Color.FromRgb(0.2f, 0.6f, 0.9f);
            circle.GraphInfo.Color = Color.Black;          // stroke colour
            circle.GraphInfo.LineWidth = 2f;               // border width

            // Add the circle to the graph's shape collection
            graph.Shapes.Add(circle);

            // Save the modified document as PDF
            doc.Save(pdfPath);
        }

        Console.WriteLine($"PDF saved to '{pdfPath}'.");
    }
}
