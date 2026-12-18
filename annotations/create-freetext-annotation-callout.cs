// Create FreeText Callout Annotation in PDF
//
// Demonstrates how to add a FreeText annotation with a callout leader line to a PDF page using
// Aspose.Pdf, then save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // for DefaultAppearance color (System.Drawing.Color)
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "annotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the existing PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Define the rectangle that will contain the free‑text annotation
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 600);

            // FreeTextAnnotation requires a DefaultAppearance (font, size, text colour)
            // DefaultAppearance expects a System.Drawing.Color, so we keep the System.Drawing namespace.
            DefaultAppearance appearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);

            FreeTextAnnotation freeText = new FreeTextAnnotation(doc.Pages[1], rect, appearance)
            {
                Contents = "This is a free‑text annotation with a callout.",
                Title = "Note",
                // Background colour for the annotation – use Aspose.Pdf.Color to avoid ambiguity
                Color = Aspose.Pdf.Color.FromRgb(0.9, 0.9, 0.7),
                // To make it a callout we set the Intent and the three callout points
                Intent = FreeTextIntent.FreeTextCallout,
                Callout = new[]
                {
                    new Aspose.Pdf.Point(150, 550), // target (anchor) point
                    new Aspose.Pdf.Point(200, 580), // knee point
                    new Aspose.Pdf.Point(250, 620)  // tip point (where the text box points to)
                },
                // Optional: draw an arrow at the end of the callout leader line
                EndingStyle = LineEnding.OpenArrow
            };

            // Add the annotation to the first page
            doc.Pages[1].Annotations.Add(freeText);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"FreeTextAnnotation with callout saved to '{outputPath}'.");
    }
}
