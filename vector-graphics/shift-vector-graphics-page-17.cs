// Shift Vector Graphics on Page 17
//
// Loads a PDF, extracts all vector graphics (Graph objects) from page 17, moves each graphic 20
// units to the right, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.Collections.Generic;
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 17 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 17)
            {
                Console.Error.WriteLine("The document does not contain page 17.");
                return;
            }

            // Get page 17
            Page page = doc.Pages[17];

            // Collect all Graph objects (vector graphics) on the page
            List<Graph> graphs = new List<Graph>();
            foreach (var paragraph in page.Paragraphs)
            {
                if (paragraph is Graph g)
                {
                    graphs.Add(g);
                }
            }

            // Shift each graphic 20 units to the right
            foreach (Graph graph in graphs)
            {
                graph.Left += 20;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
