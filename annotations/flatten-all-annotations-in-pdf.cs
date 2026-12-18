// Flatten All Annotations in a PDF
//
// Loads a PDF, iterates through each page, flattens every annotation, and saves the result as a new
// PDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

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
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages using 1‑based indexing (Aspose.Pdf uses 1‑based page numbers)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Flatten each annotation on the current page
                foreach (Annotation annot in page.Annotations)
                {
                    annot.Flatten();
                }
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"All annotations flattened and saved to '{outputPath}'.");
    }
}