// Extract Vector Operators from PDF Page
//
// Demonstrates how to load a PDF, access page 15, and write the sequence of vector drawing
// operators (MoveTo, LineTo, CurveTo, etc.) to a plain‑text file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // Operator classes like MoveTo, LineTo, CurveTo, ClosePath, etc.

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "vector_operators.txt";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Wrap Document in a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 15 exists (pages are 1‑based)
            if (doc.Pages.Count < 15)
            {
                Console.Error.WriteLine("The document contains fewer than 15 pages.");
                return;
            }

            // Access page 15
            Page page = doc.Pages[15];

            // Prepare the output text file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                // The page's content stream is exposed via OperatorCollection
                OperatorCollection operators = page.Contents;

                // Iterate over each operator in the content stream
                foreach (var op in operators)
                {
                    // Write the operator class name (e.g., MoveTo, LineTo, CurveTo, ClosePath, etc.)
                    writer.WriteLine(op.GetType().Name);
                }
            }

            Console.WriteLine($"Vector operators from page 15 have been written to '{outputPath}'.");
        }
    }
}
