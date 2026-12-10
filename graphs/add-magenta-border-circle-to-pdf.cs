// Add a Magenta Border Circle to PDF
//
// Shows how to load an existing PDF, create a Graph, add a Circle shape with a magenta stroke and
// transparent fill, and save the modified document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the existing PDF and ensure deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Work with the first page (or any page you need)
            Page page = doc.Pages[1];

            // Create a Graph that spans the whole page – shapes must be added to a Graph
            Graph graph = new Graph(page.PageInfo.Width, page.PageInfo.Height);

            // Define a circle: (centerX, centerY, radius)
            // Example values – adjust as needed
            Circle circle = new Circle(200f, 200f, 100f);

            // Styling is done via GraphInfo
            circle.GraphInfo.Color = Color.Magenta;          // border (stroke) color
            circle.GraphInfo.FillColor = Color.Transparent; // no fill

            // Add the circle to the graph, then the graph to the page
            graph.Shapes.Add(circle);
            page.Paragraphs.Add(graph);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Circle added and saved to '{outputPath}'.");
    }
}
