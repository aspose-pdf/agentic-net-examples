// Add Invisible FreeText Annotation with Custom Font Size
//
// Demonstrates how to create a FreeTextAnnotation with a custom font size, set it to invisible, and
// save the modified PDF using Aspose.Pdf.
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
            // Choose the page to host the annotation (first page in this example)
            Page page = doc.Pages[1];

            // Define the rectangle where the free‑text annotation will appear
            // (llx, lly, urx, ury) – lower‑left and upper‑right coordinates
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 600, 300, 650);

            // Build the DefaultAppearance required by FreeTextAnnotation
            // Parameters: font name, font size, text colour (System.Drawing.Color)
            DefaultAppearance appearance = new DefaultAppearance(
                "Helvetica",
                18,
                System.Drawing.Color.FromArgb(0, 0, 204) // dark blue text
            );

            // Create the FreeTextAnnotation with the appearance and rectangle
            FreeTextAnnotation freeText = new FreeTextAnnotation(page, rect, appearance)
            {
                // The visible text of the annotation
                Contents = "Sample free‑text annotation",

                // Background colour of the annotation (uses Aspose.Pdf.Color)
                Color = Aspose.Pdf.Color.FromRgb(0, 0, 204), // dark blue background

                // Make the annotation invisible in the viewer
                Flags = AnnotationFlags.Invisible
            };

            // Optional: remove the border (width = 0) – otherwise a thin default border appears
            freeText.Border = new Border(freeText) { Width = 0 };

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(freeText);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"FreeTextAnnotation added and saved to '{outputPath}'.");
    }
}
