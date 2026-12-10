// Flatten All Annotations in a PDF
//
// Loads a PDF, iterates through each page, flattens every annotation using Annotation.Flatten(),
// and saves the result as a new PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "FullyFlattenedAnnotations.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Flatten each annotation on the current page
                foreach (Annotation annot in page.Annotations)
                {
                    annot.Flatten();
                }
            }

            // Save the result
            doc.Save(outputPath);
        }

        Console.WriteLine($"Flattened PDF saved to '{outputPath}'.");
    }
}