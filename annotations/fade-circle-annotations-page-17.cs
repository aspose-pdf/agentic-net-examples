// Fade Circle Annotations on Page 17
//
// Loads a PDF, finds all CircleAnnotation objects on page 17, sets their opacity to 30 % and saves
// the result as a new file.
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
        const string outputPath = "CirclesFaded.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 17 exists (pages are 1‑based)
            if (doc.Pages.Count < 17)
            {
                Console.Error.WriteLine("The document has fewer than 17 pages.");
                return;
            }

            // Access page 17
            Page page = doc.Pages[17];

            // Find all CircleAnnotation objects on the page and set their opacity
            foreach (Annotation annot in page.Annotations)
            {
                if (annot is CircleAnnotation circle)
                {
                    circle.Opacity = 0.3f; // 30% opacity
                }
            }

            // Save the modified document
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved faded circles to '{outputPath}'.");
    }
}