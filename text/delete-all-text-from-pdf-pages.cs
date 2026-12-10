// Delete All Text from PDF Pages
//
// The example loads a PDF, iterates through each page's content operators, removes every ShowText
// operator, and saves the resulting PDF without any visible text.
//
// Aspose.PDF for .NET 26.11.0 example (Text), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Operators;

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];
                OperatorCollection ops = page.Contents;

                // Iterate backwards because Delete changes the collection indexing
                for (int j = ops.Count; j >= 1; j--)
                {
                    if (ops[j] is ShowText)
                    {
                        ops.Delete(j);
                    }
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"All text removed. Saved to '{outputPath}'.");
    }
}
