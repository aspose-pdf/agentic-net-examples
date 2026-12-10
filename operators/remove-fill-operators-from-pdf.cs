// Remove Fill Operators from PDF Content Streams
//
// Shows how to load a PDF, iterate through each page's content stream, delete fill‑related
// operators (f, f*, B) and save the cleaned document.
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
        const string inputPath = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate through all pages (1‑based index)
            foreach (Page page in doc.Pages)
            {
                // The page's content stream is exposed as an OperatorCollection
                OperatorCollection ops = page.Contents;

                // Iterate backwards because Delete shifts indices
                for (int i = ops.Count; i >= 1; i--)
                {
                    Operator op = ops[i];

                    // Remove all fill‑related operators: f, F, f*, B
                    // B* (fill‑and‑stroke with even‑odd rule) is not represented by a public class in the current Aspose.PDF version,
                    // so we simply ignore it here. If needed, it can be filtered by checking the operator name.
                    if (op is Fill ||               // "f"
                        op is EOFill ||            // "f*"
                        op is FillStroke)          // "B"
                    {
                        ops.Delete(i);
                    }
                }
            }

            // Save the cleaned PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}
