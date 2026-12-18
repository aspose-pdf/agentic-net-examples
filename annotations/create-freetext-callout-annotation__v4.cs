// Create FreeText Callout Annotation with Arrow Ending
//
// Demonstrates how to add a FreeText annotation of type Callout to a PDF page, set its intent,
// define an open‑arrow ending style, and specify callout points before saving the document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using System.Drawing; // for System.Drawing.Color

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

        // Open the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Choose the page to place the annotation (first page in this example)
            Page page = doc.Pages[1];

            // Define the annotation rectangle (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Default appearance required by FreeTextAnnotation constructor
            var appearance = new DefaultAppearance("Helvetica", 12, System.Drawing.Color.Black);

            // Create a FreeTextAnnotation with the rectangle and appearance
            FreeTextAnnotation freeText = new FreeTextAnnotation(page, rect, appearance)
            {
                // Set the intent to a callout type
                Intent = FreeTextIntent.FreeTextCallout,

                // Define the ending style of the callout line
                EndingStyle = LineEnding.OpenArrow,

                // Optional: set some visible text for the annotation
                Contents = "Callout annotation"
            };

            // Optional: define callout points (target, knee, box edge)
            freeText.Callout = new[]
            {
                new Aspose.Pdf.Point(120, 480),
                new Aspose.Pdf.Point(150, 490),
                new Aspose.Pdf.Point(200, 500)
            };

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(freeText);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"FreeTextAnnotation saved to '{outputPath}'.");
    }
}
