// Extract Vector Graphics from PDF Page and Export to SVG
//
// Loads a PDF, extracts only vector‑drawing operators from page 10, and saves the filtered content
// as an SVG file.
//
// Aspose.PDF for .NET 26.12.0 example (Extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";   // source PDF
        const string outputPath = "filtered_page10.svg"; // SVG output

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the source PDF inside a using block (deterministic disposal)
        using (Document srcDoc = new Document(inputPath))
        {
            // Ensure the document has at least 10 pages
            if (srcDoc.Pages.Count < 10)
            {
                Console.Error.WriteLine("Source PDF does not contain page 10.");
                return;
            }

            // Page indexing in Aspose.Pdf is 1‑based
            Page srcPage = srcDoc.Pages[10];

            // Create a new empty PDF document for the filtered graphics
            using (Document outDoc = new Document())
            {
                // Add a single blank page to the output document
                outDoc.Pages.Add();
                Page outPage = outDoc.Pages[1];

                // Iterate over the operators (vector drawing commands) on the source page
                foreach (Operator op in srcPage.Contents)
                {
                    if (IsVectorGraphicsOperator(op))
                    {
                        // Add the operator to the output page's content stream
                        outPage.Contents.Add(op);
                    }
                }

                // Save the result as SVG using explicit SvgSaveOptions
                outDoc.Save(outputPath, new SvgSaveOptions());
            }
        }

        Console.WriteLine($"Filtered vector graphics saved to '{outputPath}'.");
    }

    /// <summary>
    /// Determines whether the given operator represents a vector‑graphics drawing command
    /// such as fill, stroke, or fill‑and‑stroke path operators.
    /// The check is performed by inspecting the concrete operator type name, because the
    /// public API does not expose an OperatorName property.
    /// </summary>
    private static bool IsVectorGraphicsOperator(Operator op)
    {
        // The class names correspond to PDF operators (no "Operator" suffix).
        // We include the most common path‑construction operators used for vector graphics.
        string typeName = op.GetType().Name;
        return typeName == "FillPath"               // f, F
            || typeName == "FillPathEvenOdd"        // f*
            || typeName == "StrokePath"             // S
            || typeName == "FillAndStrokePath"      // B
            || typeName == "FillAndStrokePathEvenOdd" // B*
            || typeName == "CloseAndFillPath"       // h + f (implicit close)
            || typeName == "CloseAndFillAndStrokePath"; // h + B (implicit close)
    }
}
