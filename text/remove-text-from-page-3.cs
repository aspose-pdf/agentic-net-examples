// Remove All Text from Page 3 of a PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, iterating the content stream of page 3, deleting all
// ShowText operators to strip visible text, and saving the modified document.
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
        const string outputPath = "output_no_text_page3.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            using (Document doc = new Document(inputPath))
            {
                // Verify that page 3 exists
                if (doc.Pages.Count < 3)
                {
                    Console.Error.WriteLine("The document has fewer than 3 pages.");
                    return;
                }

                Page page = doc.Pages[3];

                // Remove all text‑showing operators (ShowText) from the page's content stream
                OperatorCollection ops = page.Contents;
                for (int i = ops.Count; i >= 1; i--)
                {
                    if (ops[i] is ShowText)
                    {
                        ops.Delete(i);
                    }
                }

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"PDF saved without text on page 3: '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
