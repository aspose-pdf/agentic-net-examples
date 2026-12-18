// Add Custom FreeText Annotation to Page 7
//
// Demonstrates loading a PDF, creating a FreeText annotation with custom appearance and border,
// attaching it to page 7, and saving the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for System.Drawing.Color used in DefaultAppearance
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 7 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 7)
            {
                Console.Error.WriteLine("The document has fewer than 7 pages.");
                return;
            }

            // Define the annotation rectangle (lower‑left x/y, upper‑right x/y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Build the default appearance (font name, size, text colour)
            DefaultAppearance appearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);

            // Create a FreeTextAnnotation with the page, rectangle and appearance
            FreeTextAnnotation annotation = new FreeTextAnnotation(doc.Pages[7], rect, appearance)
            {
                Contents = "Custom annotation added on page 7.",
                // Background colour of the annotation
                Color = Aspose.Pdf.Color.Yellow
            };

            // Optional border styling – Border requires the parent annotation in its ctor
            annotation.Border = new Border(annotation)
            {
                Width = 1,
                Style = BorderStyle.Solid
            };

            // Attach the annotation to page 7
            doc.Pages[7].Annotations.Add(annotation);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotation added and saved to '{outputPath}'.");
    }
}
