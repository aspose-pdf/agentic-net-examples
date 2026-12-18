// Create FreeText Annotation with Callout
//
// Demonstrates how to add a FreeText annotation with a callout leader line to a PDF page using
// Aspose.Pdf, including setting appearance, intent, and callout points.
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
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        using (Document doc = new Document(inputPath))
        {
            // Get the first page (adjust as needed)
            Page page = doc.Pages[1];

            // Define the annotation rectangle (lower‑left x, lower‑left y, upper‑right x, upper‑right y)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 600);

            // FreeTextAnnotation requires a DefaultAppearance (font, size, colour)
            // DefaultAppearance expects a System.Drawing.Color, so fully qualify it.
            DefaultAppearance appearance = new DefaultAppearance("Arial", 12, System.Drawing.Color.Black);

            FreeTextAnnotation freeText = new FreeTextAnnotation(page, rect, appearance)
            {
                Title = "Note",
                Contents = "This is a free text annotation with a callout.",
                // Background colour of the annotation (Aspose.Pdf.Color)
                Color = Aspose.Pdf.Color.LightYellow,
                // Set the intent to a callout so the leader line/arrow is drawn
                Intent = FreeTextIntent.FreeTextCallout,
                // Callout needs three points: target, knee (optional bend), and the point on the annotation box edge
                Callout = new Aspose.Pdf.Point[]
                {
                    new Aspose.Pdf.Point(150, 550), // point attached to the annotation (target)
                    new Aspose.Pdf.Point(200, 650), // knee point (where the line bends)
                    new Aspose.Pdf.Point(250, 580)  // point on the annotation rectangle edge
                },
                // Arrow style for the leader line
                EndingStyle = LineEnding.OpenArrow
            };

            // Add the annotation to the page
            page.Annotations.Add(freeText);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"FreeTextAnnotation with callout saved to '{outputPath}'.");
    }
}
