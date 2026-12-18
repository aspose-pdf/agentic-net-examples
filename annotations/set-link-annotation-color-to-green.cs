// Recolor Link Annotations to Green in a PDF
//
// Loads a PDF, iterates through its pages, finds all LinkAnnotation objects, changes their color to
// green, and saves the modified document.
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
        const string inputPath  = "input.pdf";
        const string outputPath = "updated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Iterate pages (1‑based indexing)
            for (int i = 1; i <= doc.Pages.Count; i++)
            {
                Page page = doc.Pages[i];

                // Iterate all annotations on the page
                foreach (Annotation annot in page.Annotations)
                {
                    // Process only LinkAnnotation instances
                    if (annot is LinkAnnotation link)
                    {
                        // Set the annotation color to green using Aspose.Pdf.Color (cross‑platform)
                        link.Color = Aspose.Pdf.Color.Green;
                    }
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Link annotations recolored and saved to '{outputPath}'.");
    }
}