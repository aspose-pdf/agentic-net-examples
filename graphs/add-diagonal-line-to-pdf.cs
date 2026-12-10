// Add a Diagonal Line to a PDF Page
//
// Shows how to open an existing PDF, draw a line from (50,50) to (350,350) using
// Aspose.Pdf.Drawing.Graph and Line, and save the modified document.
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

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing
            Page page = doc.Pages[1];

            // Use the double overload of Graph (the float overload is obsolete)
            double pageWidth = page.PageInfo.Width;
            double pageHeight = page.PageInfo.Height;
            Graph graph = new Graph(pageWidth, pageHeight);

            // Create the line – coordinates must be supplied as float values
            Line line = new Line(new float[] { 50f, 50f, 350f, 350f });
            line.GraphInfo.Color = Color.Black; // optional: set line colour
            line.GraphInfo.LineWidth = 2f;       // optional: set line width

            // Add the line to the graph and the graph to the page
            graph.Shapes.Add(line);
            page.Paragraphs.Add(graph);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Line added and saved to '{outputPath}'.");
    }
}
