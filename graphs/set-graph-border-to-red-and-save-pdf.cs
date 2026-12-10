// Set Graph Border to Red and Save PDF
//
// Shows how to create a Graph object, apply a red border on all sides, add it to a PDF page, and
// save the modified document.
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

        // Load PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure at least one page exists
            if (doc.Pages.Count == 0)
                doc.Pages.Add();

            // 1‑based page indexing
            Page page = doc.Pages[1];

            // Define rectangle for the graph (example coordinates)
            // Aspose.Pdf.Rectangle constructor: (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 700);

            // Calculate width and height from the rectangle
            float graphWidth = (float)(rect.URX - rect.LLX);
            float graphHeight = (float)(rect.URY - rect.LLY);

            // Create a Graph object (only width/height ctor is available)
            Graph graph = new Graph(graphWidth, graphHeight)
            {
                // Position the graph on the page (Left is X, Top is distance from the top of the page)
                Left = (float)rect.LLX,
                Top = (float)rect.LLY
            };

            // Set BorderInfo (Border) to red on all sides
            graph.Border = new BorderInfo(BorderSide.All, 1f, Aspose.Pdf.Color.Red);

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
