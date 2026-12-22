// Extract PDF Line Drawing Coordinates to JSON
//
// Demonstrates how to parse a PDF with Aspose.Pdf, collect MoveTo and LineTo operators, and
// serialize the line start/end coordinates to a JSON file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // for MoveTo, LineTo, ClosePath, etc.

class Program
{
    // Simple DTO for JSON serialization
    public class LineInfo
    {
        public int PageNumber { get; set; }
        public double X1 { get; set; }
        public double Y1 { get; set; }
        public double X2 { get; set; }
        public double Y2 { get; set; }
    }

    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string jsonPath = "lines.json";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Use a using block for deterministic disposal (document-disposal-with-using rule)
        using (Document doc = new Document(pdfPath))
        {
            var lines = new List<LineInfo>();

            // Pages are 1‑based (page-indexing-one-based rule)
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                Page page = doc.Pages[pageIndex];

                // Current point is needed to build line start/end pairs
                double currentX = 0;
                double currentY = 0;
                bool hasCurrent = false;

                // Each page may contain multiple content operators
                foreach (Operator op in page.Contents)
                {
                    switch (op)
                    {
                        case MoveTo move:
                            // Move sets the current point without drawing
                            currentX = move.X;
                            currentY = move.Y;
                            hasCurrent = true;
                            break;

                        case LineTo line:
                            // Line draws from the current point to the line's point
                            if (hasCurrent)
                            {
                                double x2 = line.X;
                                double y2 = line.Y;

                                lines.Add(new LineInfo
                                {
                                    PageNumber = pageIndex,
                                    X1 = currentX,
                                    Y1 = currentY,
                                    X2 = x2,
                                    Y2 = y2
                                });

                                // Update current point to the end of the line
                                currentX = x2;
                                currentY = y2;
                            }
                            break;

                        case ClosePath _:
                            // ClosePath does not affect current point for line extraction
                            hasCurrent = false;
                            break;

                        // Other operator types (CurveTo, etc.) are ignored for this task
                    }
                }
            }

            // Serialize the collected line information to JSON
            JsonSerializerOptions jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(lines, jsonOptions);
            File.WriteAllText(jsonPath, json);
            Console.WriteLine($"Extracted {lines.Count} line(s) to '{jsonPath}'.");
        }
    }
}
