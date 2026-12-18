// Add FreeText Annotation with Default Appearance to PDF
//
// Demonstrates how to create a FreeText annotation, set its DefaultAppearance using Arial font,
// size 12, red color, and save the modified PDF.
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
        const string outputPath = "output.pdf";

        // Create a simple one‑page PDF if the source does not exist.
        if (!File.Exists(inputPath))
        {
            using (Document tmp = new Document())
            {
                tmp.Pages.Add();
                tmp.Save(inputPath);
            }
        }

        // Open the PDF for editing.
        using (Document doc = new Document(inputPath))
        {
            // Ensure at least one page exists.
            if (doc.Pages.Count == 0)
                doc.Pages.Add();

            Page page = doc.Pages[1];

            // Annotation rectangle (lower‑left x/y, upper‑right x/y).
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 400, 600);

            // Build the required DefaultAppearance (font, size, colour).
            // DefaultAppearance expects a System.Drawing.Color, so we use the fully‑qualified type.
            DefaultAppearance appearance = new DefaultAppearance("Arial", 12, System.Drawing.Color.Red);

            // Create the FreeTextAnnotation with the appearance.
            FreeTextAnnotation freeText = new FreeTextAnnotation(page, rect, appearance)
            {
                Contents = "Sample free text"
            };

            // Add the annotation to the page.
            page.Annotations.Add(freeText);

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"FreeText annotation added and saved to '{outputPath}'.");
    }
}
