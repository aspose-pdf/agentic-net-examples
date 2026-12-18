// Remove All Annotations and Add a FreeText Annotation
//
// The example loads a PDF, clears every annotation on the first page, creates a new
// FreeTextAnnotation with custom appearance, adds it to the page, and saves the result.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text; // for FontRepository, DefaultAppearance, Color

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
            // Get the first page (pages are 1‑based)
            Page firstPage = doc.Pages[1];

            // Remove all existing annotations from the first page
            firstPage.Annotations.Clear();

            // Define the rectangle for the new FreeTextAnnotation
            // (lower‑left X/Y, upper‑right X/Y) in points
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Build the required DefaultAppearance (font name, size, color)
            // Note: the colour here is a System.Drawing.Color, not Aspose.Pdf.Color
            DefaultAppearance appearance = new DefaultAppearance("Arial", 12, System.Drawing.Color.Black);

            // Create the FreeTextAnnotation with the page, rectangle and appearance
            FreeTextAnnotation freeText = new FreeTextAnnotation(firstPage, rect, appearance)
            {
                Title    = "Note",
                Contents = "This is a new free‑text annotation.",
                // Background colour of the annotation
                Color    = Color.Yellow
            };

            // Optional: further customise the text style (font size only – font is set via DefaultAppearance)
            freeText.TextStyle.FontSize = 12;

            // Add the annotation to the page
            firstPage.Annotations.Add(freeText);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Annotations updated and saved to '{outputPath}'.");
    }
}
