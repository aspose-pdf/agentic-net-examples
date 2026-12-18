// Create FreeText Callout Annotation in PDF
//
// Demonstrates how to add a FreeText annotation with a callout intent and arrow ending style to a
// PDF page using Aspose.Pdf, then saves the modified document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Select the page to annotate (first page)
            Page page = doc.Pages[1];

            // Define the annotation rectangle (lower‑left x, lower‑left y, upper‑right x, upper‑right y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Build the required DefaultAppearance (font, size, text colour)
            // DefaultAppearance expects a System.Drawing.Color, so fully qualify it.
            DefaultAppearance appearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);

            // Create the FreeTextAnnotation with the appearance
            FreeTextAnnotation freeText = new FreeTextAnnotation(page, rect, appearance)
            {
                Contents = "Callout annotation",
                // Background colour of the annotation box (Aspose.Pdf.Color)
                Color = Aspose.Pdf.Color.FromRgb(0, 0, 255), // blue background
                // Set the intent to a callout
                Intent = FreeTextIntent.FreeTextCallout,
                // Define the callout line ending style (arrow)
                EndingStyle = LineEnding.OpenArrow
            };

            // Add the annotation to the page
            page.Annotations.Add(freeText);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"FreeTextCallout annotation saved to '{outputPath}'.");
    }
}
