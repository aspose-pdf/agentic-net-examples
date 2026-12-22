// Set Opacity of Line Annotations in PDF
//
// Loads a PDF, iterates through its pages, finds line annotations and sets their opacity to 30%,
// then saves the modified document.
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

        // Load the PDF document using the core Document API (not PdfContentEditor)
        Document doc = new Document(inputPath);

        // Iterate through all pages and adjust opacity of Line annotations
        foreach (Page page in doc.Pages)
        {
            // Annotations collection is 0‑based
            for (int i = 0; i < page.Annotations.Count; i++)
            {
                Annotation annot = page.Annotations[i];
                if (annot is LineAnnotation lineAnnot)
                {
                    // Set opacity to 30% (0.3)
                    lineAnnot.Opacity = 0.3;
                }
            }
        }

        // Save the modified PDF
        doc.Save(outputPath);

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
