// Remove ClosePathStroke Operators from PDF Pages
//
// Shows how to load a PDF, iterate through each page's operator collection, delete all
// ClosePathStroke operators, and save the modified document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block (lifecycle rule)
        using (Document doc = new Document(inputPath))
        {
            // Iterate over all pages (1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Retrieve the operator collection for the page
                OperatorCollection ops = page.Contents;

                // Remove all ClosePathStroke operators (iterate backwards for safe removal)
                for (int j = ops.Count; j >= 1; j--)
                {
                    if (ops[j] is ClosePathStroke)
                    {
                        ops.Delete(j); // OperatorCollection is 1‑based and uses Delete(index)
                    }
                }
            }

            // Save the modified PDF (default PDF format)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
