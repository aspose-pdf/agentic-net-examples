// Add Square Annotation with Title and Subject to PDF Page
//
// Demonstrates loading a PDF, verifying page 12, creating a navy‑colored square annotation with a
// title and subject, adding it to the page, and saving the result.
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
        const string outputPath = "SquareLabeled.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 12 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("The document does not contain page 12.");
                return;
            }

            // Retrieve page 12
            Page page = doc.Pages[12];

            // Define the annotation rectangle (lower‑left x/y, upper‑right x/y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 200, 600);

            // Create a square annotation with title, subject and navy color
            SquareAnnotation square = new SquareAnnotation(page, rect)
            {
                Title   = "Important",
                Subject = "Review",
                // Navy color (RGB 0,0,128) – normalized to 0‑1 range
                Color   = Aspose.Pdf.Color.FromRgb(0, 0, 0.502)
            };

            // Add the annotation to the page
            page.Annotations.Add(square);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotated PDF saved to '{outputPath}'.");
    }
}