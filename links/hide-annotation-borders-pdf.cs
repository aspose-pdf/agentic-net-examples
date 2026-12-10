// Hide Borders of Link and FreeText Annotations
//
// Demonstrates how to load a PDF with Aspose.Pdf, iterate over its annotations, and hide the visual
// borders of LinkAnnotation and FreeTextAnnotation by setting the border width to zero before
// saving.
//
// Aspose.PDF for .NET 26.11.0 example (Links), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Pages are 1‑based in Aspose.Pdf
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate over all annotations on the page
                foreach (Annotation annot in page.Annotations)
                {
                    // Hide borders for LinkAnnotation and FreeTextAnnotation
                    if (annot is LinkAnnotation || annot is FreeTextAnnotation)
                    {
                        annot.Border.Width = 0; // set border width to zero
                    }
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF with hidden annotation borders to '{outputPath}'.");
    }
}