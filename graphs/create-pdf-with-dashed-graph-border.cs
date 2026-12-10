// Create PDF with Dashed Graph Border
//
// Shows how to generate a PDF, add a 450 × 300 graph, apply a dash array of 5 5 to its border, and
// save the file.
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
        const string outputPath = "DoubleDashLine.pdf";

        // Ensure the output directory exists (null‑safe)
        string outputDir = System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(outputPath));
        if (!string.IsNullOrEmpty(outputDir) && !Directory.Exists(outputDir))
            Directory.CreateDirectory(outputDir);

        // Create a new PDF document
        using (Document doc = new Document())
        {
            // Add a blank page
            Page page = doc.Pages.Add();

            // Create a graph with the required dimensions (450 × 300 points)
            Graph graph = new Graph(450.0, 300.0)
            {
                Left = 0,
                Top = 0,
                // Solid border (width 1, black)
                Border = new BorderInfo(BorderSide.All, 1f, Color.Black)
            };

            // Apply a dashed border – dash pattern 5 5
            graph.GraphInfo.DashArray = new int[] { 5, 5 };

            // Add the graph to the page
            page.Paragraphs.Add(graph);

            // Save the PDF document
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
