// Add FreeText Callout Annotation to PDF Page 3
//
// Loads an existing PDF, creates a FreeText annotation with a callout line, sets its font and
// colors, places it on the third page, and saves the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text;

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

        using (Document doc = new Document(inputPath))
        {
            // Ensure at least three pages exist
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document must contain at least three pages.");
                return;
            }

            // Page 3 (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[3];

            // Rectangle that will contain the free‑text annotation (fully qualified)
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // DefaultAppearance defines the font, size and the *text* colour (System.Drawing.Color required)
            var appearance = new DefaultAppearance("Arial", 12, System.Drawing.Color.Blue);

            // Create the FreeTextAnnotation – note the constructor requires the page, rectangle and DefaultAppearance
            var freeText = new FreeTextAnnotation(page, rect, appearance)
            {
                Contents = "This is a FreeText annotation with a callout line."
            };

            // Optional background colour of the annotation box
            freeText.Color = Aspose.Pdf.Color.Yellow;

            // Configure the callout line
            freeText.Intent = FreeTextIntent.FreeTextCallout;
            freeText.Callout = new[]
            {
                new Aspose.Pdf.Point(150, 500), // target point (where the line points to)
                new Aspose.Pdf.Point(200, 470), // knee point (break of the line)
                new Aspose.Pdf.Point(250, 470)  // point on the annotation rectangle edge
            };
            freeText.EndingStyle = LineEnding.OpenArrow; // arrow head at the end of the callout line

            // Add the annotation to the page
            page.Annotations.Add(freeText);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"FreeText annotation added and saved to '{outputPath}'.");
    }
}
