// Scale PDF Pages with GSave, ConcatenateMatrix, and GRestore
//
// Loads a PDF, wraps each page's content stream with GSave and GRestore operators, inserts a
// ConcatenateMatrix operator to uniformly scale the page content, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "scaled_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Insert GSave at the beginning of the content stream
                page.Contents.Insert(0, new GSave());

                // Apply a scaling matrix (e.g., 50% scaling on both axes)
                // ConcatenateMatrix(a, b, c, d, e, f) corresponds to:
                // [ a b 0 ]
                // [ c d 0 ]
                // [ e f 1 ]
                // For uniform scaling: a = scaleX, d = scaleY, others = 0
                double scaleX = 0.5;
                double scaleY = 0.5;
                page.Contents.Insert(1, new ConcatenateMatrix(scaleX, 0, 0, scaleY, 0, 0));

                // Append GRestore at the end of the content stream
                page.Contents.Add(new GRestore());
            }

            // Save the modified PDF; Document.Save(string) writes PDF regardless of extension
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with scaling to '{outputPath}'.");
    }
}