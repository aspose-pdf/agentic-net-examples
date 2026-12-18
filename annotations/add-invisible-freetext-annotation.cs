// Add Invisible FreeText Annotation to PDF
//
// Demonstrates how to create a FreeTextAnnotation with the Print and NoView flags so the annotation
// is printable but not visible, and then saves the modified PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // needed for System.Drawing.Color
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

        try
        {
            // Load the PDF inside a using block for deterministic disposal
            using (Document doc = new Document(inputPath))
            {
                // Choose the page to add the annotation (first page in this example)
                Page page = doc.Pages[1];

                // Define the annotation rectangle (llx, lly, urx, ury) – fully qualified to avoid ambiguity
                Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

                // FreeTextAnnotation requires a DefaultAppearance (font, size, colour)
                // DefaultAppearance expects a System.Drawing.Color, so we keep the System.Drawing namespace here
                DefaultAppearance appearance = new DefaultAppearance("Arial", 12, System.Drawing.Color.Black);

                // Create the FreeTextAnnotation with the rectangle and appearance
                FreeTextAnnotation freeText = new FreeTextAnnotation(page, rect, appearance)
                {
                    // Set the annotation's visible text (optional)
                    Contents = "Sample free text annotation",
                    // Make it printable but not viewable
                    Flags = AnnotationFlags.Print | AnnotationFlags.NoView,
                    // Background colour – Aspose.Pdf.Color is required for the annotation's Color property
                    Color = Aspose.Pdf.Color.LightGray
                };

                // Add the annotation to the page's annotation collection
                page.Annotations.Add(freeText);

                // Save the modified PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"FreeTextAnnotation added and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
