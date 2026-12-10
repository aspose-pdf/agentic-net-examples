// Remove Fill and Stroke Operators from PDF Pages
//
// Demonstrates how to open a PDF, iterate through each page's content operators, delete any Fill or
// Stroke operators, and save the cleaned document.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators; // Fill, Stroke, etc.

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

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                Page page = doc.Pages[pageIndex];
                OperatorCollection ops = page.Contents; // collection of drawing operators

                // Delete Fill and Stroke operators. OperatorCollection is 1‑based and provides Delete(index).
                for (int i = ops.Count; i >= 1; i--)
                {
                    var op = ops[i];
                    if (op is Fill || op is Stroke)
                    {
                        ops.Delete(i); // remove the operator at the current 1‑based index
                    }
                }
            }

            // Save the cleaned PDF; Document.Save writes PDF regardless of extension
            doc.Save(outputPath);
        }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}
