// Remove Line Annotations from PDF
//
// Demonstrates how to iterate through all pages of a PDF, identify line annotations, delete them,
// and save the updated document.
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

        // Load the PDF using the high‑level Document API.
        Document doc = new Document(inputPath);

        // Pages are 1‑based.
        for (int pageNum = 1; pageNum <= doc.Pages.Count; pageNum++)
        {
            Page page = doc.Pages[pageNum];

            // Iterate backwards so that removal does not affect the remaining indices.
            for (int annIdx = page.Annotations.Count; annIdx >= 1; annIdx--)
            {
                Annotation annotation = page.Annotations[annIdx];
                if (annotation is LineAnnotation)
                {
                    // Remove the line annotation.
                    page.Annotations.Delete(annIdx);
                }
            }
        }

        // Save the modified PDF.
        doc.Save(outputPath);
        Console.WriteLine($"All line annotations removed. Saved to '{outputPath}'.");
    }
}
