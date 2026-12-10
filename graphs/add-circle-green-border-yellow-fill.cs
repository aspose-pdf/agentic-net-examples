// Add Circle with Green Border and Yellow Fill to PDF
//
// Loads an existing PDF, creates a Graph container, draws a circle with a green stroke and yellow
// fill, adds it to the first page, and saves the modified document.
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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page
            if (doc.Pages.Count == 0)
                doc.Pages.Add();

            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // Create a Graph container – a Graph is a BaseParagraph that can be added to the page
            // Width and Height should be large enough to contain the shape
            Graph graph = new Graph(600, 800)
            {
                Left = 0,
                Top = 0
            };

            // Create a circle with center (200,600) and radius 50 (float literals required)
            Circle circle = new Circle(200f, 600f, 50f);

            // Set the border (stroke) to green and the fill to yellow via GraphInfo
            circle.GraphInfo.Color = Color.Green;      // border color
            circle.GraphInfo.FillColor = Color.Yellow; // fill color
            circle.GraphInfo.LineWidth = 2f;           // optional line width

            // Add the circle to the graph's shape collection
            graph.Shapes.Add(circle);

            // Add the graph (which now contains the circle) to the page's paragraphs
            page.Paragraphs.Add(graph);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Circle added and saved to '{outputPath}'.");
    }
}
