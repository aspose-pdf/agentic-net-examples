// Create Graph with Colored Circles from XML and Save as PDF
//
// Loads a PDF document from an XML file, builds a Graph containing several colored Circle shapes,
// adds it to the first page, and saves the result as a PDF.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(xmlPath))
        {
            Console.Error.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        try
        {
            // Load the XML representation of a PDF document
            XmlLoadOptions xmlLoadOptions = new XmlLoadOptions();
            using (Document doc = new Document(xmlPath, xmlLoadOptions))
            {
                // Ensure the document has at least one page
                if (doc.Pages.Count == 0)
                    doc.Pages.Add();

                // Work with the first page
                Page page = doc.Pages[1];

                // Define the size of the graph (width, height) and its position on the page
                // Original rectangle: left=100, bottom=500, right=400, top=200
                // Width = right - left = 300, Height = bottom - top = 300
                Graph graph = new Graph(300f, 300f)   // width, height (float literals)
                {
                    Left = 100f,   // X position of the graph on the page
                    Top = 200f     // Y position of the graph on the page (from bottom)
                };

                // Create several circles and set their colors
                Circle circle1 = new Circle(150f, 450f, 30f); // centerX, centerY, radius
                circle1.GraphInfo.Color = Color.Blue;

                Circle circle2 = new Circle(250f, 450f, 40f);
                circle2.GraphInfo.Color = Color.Red;

                Circle circle3 = new Circle(350f, 450f, 50f);
                circle3.GraphInfo.Color = Color.Green;

                // Add circles to the graph
                graph.Shapes.Add(circle1);
                graph.Shapes.Add(circle2);
                graph.Shapes.Add(circle3);

                // Add the graph to the page's content
                page.Paragraphs.Add(graph);

                // Save the resulting PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
