// Add StrikeOut Annotation to PDF
//
// Demonstrates loading a PDF, creating a strike‑out annotation with a custom author and 50%
// opacity, adding it to the first page, and saving the result.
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
        const string outputPath = "StruckConfidential.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Choose the page to annotate (first page in this example)
            Page page = doc.Pages[1];

            // Define the rectangle area for the strike‑out annotation
            // (llx, lly, urx, ury) – adjust coordinates as needed
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create the strike‑out annotation
            StrikeOutAnnotation strike = new StrikeOutAnnotation(page, rect)
            {
                // MarkupAnnotation does not expose an Author property; use Subject to store author information
                Subject = "John Doe",
                Opacity = 0.5f // 50% opacity
            };

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(strike);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Strike‑out annotation added and saved to '{outputPath}'.");
    }
}
