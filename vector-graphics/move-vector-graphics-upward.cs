// Move Vector Graphics Upward on a PDF Page
//
// Shows how to shift vector‑graphic coordinates on page 42 of a PDF upward by 5 points using
// low‑level PDF operators with Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Vector graphics), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // Operators for low‑level PDF content manipulation

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output_moved.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 42 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 42)
            {
                Console.Error.WriteLine("The document does not contain page 42.");
                return;
            }

            // Get page 42
            Page page = doc.Pages[42];

            // Iterate over low‑level PDF operators and shift vector‑graphic coordinates upward by 5 points
            foreach (var op in page.Contents)
            {
                // MoveTo – single point
                if (op is MoveTo move)
                {
                    move.Y += 5; // shift upward
                }
                // LineTo – single point
                else if (op is LineTo line)
                {
                    line.Y += 5;
                }
                // CurveTo – three control points (X1,Y1), (X2,Y2), (X3,Y3)
                else if (op is CurveTo curve)
                {
                    curve.Y1 += 5;
                    curve.Y2 += 5;
                    curve.Y3 += 5;
                }
                // Other operators (e.g., ClosePath) have no coordinates and are ignored
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Vector graphics on page 42 moved upward and saved to '{outputPath}'.");
    }
}
