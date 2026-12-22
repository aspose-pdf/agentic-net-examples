// Delete Free Text Annotations from PDF
//
// Shows how to load a PDF with Aspose.Pdf, iterate through each page, remove all Free Text
// annotations, and save the cleaned document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF with the high‑level Document API (facades do not expose DeleteAnnotation).
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based.
            for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
            {
                Page page = doc.Pages[pageNum];
                if (page.Annotations == null || page.Annotations.Count == 0)
                    continue;

                // Iterate backwards so that removal does not affect the remaining indices.
                for (int i = page.Annotations.Count; i >= 1; i--)
                {
                    Annotation annotation = page.Annotations[i];
                    if (annotation is FreeTextAnnotation)
                    {
                        page.Annotations.Delete(i);
                    }
                }
            }

            // Save the cleaned document.
            doc.Save(outputPath);
        }

        Console.WriteLine($"All Free Text annotations removed. Cleaned file saved to '{outputPath}'.");
    }
}
