// Add Free Text Annotation and Export to XFDF
//
// Shows how to insert a Free Text annotation into a PDF with Aspose.Pdf and then export all
// annotations to an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using System.Drawing; // needed for System.Drawing.Color used by DefaultAppearance
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        // Input PDF (must exist)
        const string inputPdf = "input.pdf";
        // PDF after adding the Free Text annotation
        const string annotatedPdf = "annotated_output.pdf";
        // XFDF file that will contain all annotations from the PDF
        const string xfdfOutput = "annotations.xfdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        try
        {
            // ---------------------------------------------------------------
            // 1. Add a Free Text annotation using the high‑level Document API
            // ---------------------------------------------------------------
            // Load the PDF document
            Document doc = new Document(inputPdf);

            // Define the rectangle where the annotation will appear (coordinates in points)
            // Aspose.Pdf.Rectangle: lower‑left X, lower‑left Y, upper‑right X, upper‑right Y
            Aspose.Pdf.Rectangle rect = new Aspose.Pdf.Rectangle(100, 700, 300, 750);

            // Annotation properties
            int pageNumber = 1;                     // 1‑based page index
            string contents = "Sample Free Text"; // Text displayed inside the annotation
            string fontName = "Helvetica";        // Font name
            int fontSize = 12;                      // Font size
            System.Drawing.Color textColor = System.Drawing.Color.Blue;   // Text colour (DefaultAppearance expects System.Drawing.Color)
            Aspose.Pdf.Color borderColor = Aspose.Pdf.Color.Black;        // Border colour (annotation's Color property expects Aspose.Pdf.Color)
            int borderWidth = 1;                    // Border width in points

            // Create the default appearance (font, size, colour) required by FreeTextAnnotation
            DefaultAppearance da = new DefaultAppearance(fontName, fontSize, textColor);

            // Get the target page (pages collection is 1‑based)
            Page page = doc.Pages[pageNumber];

            // Create the FreeText annotation
            FreeTextAnnotation freeText = new FreeTextAnnotation(page, rect, da)
            {
                Contents = contents,
                // Optional: set the annotation's background colour (here we keep it transparent)
                // Color = Aspose.Pdf.Color.Yellow,
            };

            // Set the border colour via the annotation's Color property (Border has no Color member)
            freeText.Color = borderColor;

            // Configure the border (Border has no Color property, only Width/Style etc.)
            freeText.Border = new Border(freeText)
            {
                Width = borderWidth,
                Style = BorderStyle.Solid
            };

            // Add the annotation to the page
            page.Annotations.Add(freeText);

            // Save the PDF with the new annotation
            doc.Save(annotatedPdf);

            // ---------------------------------------------------------------
            // 2. Export all annotations from the newly created PDF to XFDF
            // ---------------------------------------------------------------
            using (FileStream xfdfStream = new FileStream(xfdfOutput, FileMode.Create, FileAccess.Write))
            {
                // The Document API provides ExportAnnotationsToXfdf which writes XFDF to a stream
                doc.ExportAnnotationsToXfdf(xfdfStream);
            }

            Console.WriteLine($"Annotated PDF saved to '{annotatedPdf}'.");
            Console.WriteLine($"XFDF export saved to '{xfdfOutput}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
