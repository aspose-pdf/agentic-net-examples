// List Watermark Artifact Coordinates on PDF Page 2
//
// Loads a PDF, extracts the rectangle coordinates of all WatermarkArtifact objects on the second
// page, and writes them to a text file.
//
// Aspose.PDF for .NET 26.12.0 example (Artifacts), compile-tested before publishing.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Pdf;               // Document, Page, Artifact, WatermarkArtifact, Rectangle

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputTxt = "watermarks_page2.txt";

        // Verify input file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Load PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Ensure the PDF has at least two pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF contains fewer than 2 pages.");
                return;
            }

            // Get page 2
            Page page = doc.Pages[2];

            // Collect rectangle info of all WatermarkArtifact objects on this page
            List<string> lines = new List<string>();

            foreach (Artifact artifact in page.Artifacts)
            {
                if (artifact is WatermarkArtifact watermark)
                {
                    // Fully qualified Rectangle to avoid ambiguity with System.Drawing.Rectangle
                    Aspose.Pdf.Rectangle rect = watermark.Rectangle;

                    // Format: llx, lly, urx, ury
                    string line = $"WatermarkArtifact: llx={rect.LLX}, lly={rect.LLY}, urx={rect.URX}, ury={rect.URY}";
                    lines.Add(line);
                }
            }

            // Write the collected coordinates to a text file
            File.WriteAllLines(outputTxt, lines);
        }

        Console.WriteLine($"Watermark coordinates have been written to '{outputTxt}'.");
    }
}