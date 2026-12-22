// Remove All Text Annotations from a PDF
//
// Shows how to load a PDF with Aspose.Pdf, iterate through each page, delete any TextAnnotation
// objects, and save the resulting document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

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

        // Load the PDF with the high‑level Document API
        using (Document doc = new Document(inputPath))
        {
            bool anyRemoved = false;

            // Pages are 1‑based in Aspose.Pdf
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];

                // Delete annotations while iterating backwards to keep indices valid
                for (int i = page.Annotations.Count - 1; i >= 0; i--)
                {
                    if (page.Annotations[i] is TextAnnotation)
                    {
                        page.Annotations.Delete(i);
                        anyRemoved = true;
                    }
                }
            }

            // If nothing was removed we can still save the original content (or just copy the file)
            doc.Save(outputPath);
            Console.WriteLine(anyRemoved
                ? $"All text annotations removed. Result saved to '{outputPath}'."
                : "No text annotations found. File saved unchanged.");
        }
    }
}
