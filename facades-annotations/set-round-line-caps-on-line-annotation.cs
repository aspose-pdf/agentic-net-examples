// Set Rounded Line Caps for Line Annotations
//
// Demonstrates how to iterate through PDF pages, locate LineAnnotation objects, and change their
// start and end caps to a round (circle) style using Aspose.Pdf. The modified document is then
// saved.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // Annotation types and LineEnding

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output_rounded_line.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF with the high‑level Document API to access and modify annotations.
        Document doc = new Document(inputPath);

        // Iterate through all pages.
        for (int pageNumber = 1; pageNumber <= doc.Pages.Count; pageNumber++)
        {
            // Retrieve annotations from the current page.
            Annotation[] annotations = doc.Pages[pageNumber].Annotations.ToArray();

            foreach (Annotation annotation in annotations)
            {
                // Process only LineAnnotation instances.
                if (annotation is LineAnnotation lineAnno)
                {
                    // Set both start and end line caps to round (circle).
                    lineAnno.StartingStyle = LineEnding.Circle;
                    lineAnno.EndingStyle   = LineEnding.Circle;
                    // No extra call is required – the annotation is already part of the document.
                }
            }
        }

        // Save the modified PDF.
        doc.Save(outputPath);

        Console.WriteLine($"Saved PDF with rounded line caps to '{outputPath}'.");
    }
}
