// Wrap Page Content with GSave/GRestore and Remove Stroke Operators
//
// Shows how to insert GSave and GRestore operators around each page's content stream and delete all
// Stroke operators using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Operators), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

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

        // Load the PDF document
        using (Aspose.Pdf.Document doc = new Aspose.Pdf.Document(inputPath))
        {
            // Iterate through all pages (Aspose.Pdf uses 1‑based indexing)
            for (int pageIndex = 1; pageIndex <= doc.Pages.Count; pageIndex++)
            {
                Aspose.Pdf.Page page = doc.Pages[pageIndex];
                Aspose.Pdf.OperatorCollection operators = page.Contents;

                // Insert a GSave operator at the beginning of the content stream
                operators.Insert(0, new Aspose.Pdf.Operators.GSave());

                // Append a GRestore operator at the end of the content stream
                operators.Add(new Aspose.Pdf.Operators.GRestore());

                // Remove all Stroke operators (operator that draws the path outline)
                // Iterate backwards to safely delete items while iterating
                for (int opIndex = operators.Count - 1; opIndex >= 0; opIndex--)
                {
                    Aspose.Pdf.Operator op = operators[opIndex];
                    if (op is Aspose.Pdf.Operators.Stroke)
                    {
                        operators.Delete(opIndex);
                    }
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Processed PDF saved to '{outputPath}'.");
    }
}