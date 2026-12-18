// Apply Redaction Annotation to PDF
//
// Loads a PDF, adds a redaction annotation with overlay text, applies the redaction, and saves the
// resulting document.
//
// Aspose.PDF for .NET 26.12.0 example (Annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Text; // needed for FontStyles if used in other contexts

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "redacted_output.pdf";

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
                // Work with the first page (1‑based indexing)
                Page page = doc.Pages[1];

                // Define the area to be redacted (coordinates in points)
                // Rectangle(llx, lly, urx, ury)
                Aspose.Pdf.Rectangle redactionRect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

                // Create the redaction annotation
                RedactionAnnotation redaction = new RedactionAnnotation(page, redactionRect)
                {
                    // Set the fill color of the redaction box (red)
                    FillColor = Aspose.Pdf.Color.Red,
                    // Set the overlay text that will appear after redaction
                    OverlayText = "REDACTED"
                    // Note: In older Aspose.Pdf versions the OverlayTextState property does not exist.
                    // Styling of the overlay text can be omitted or handled via newer library versions.
                };

                // Add the annotation to the page
                page.Annotations.Add(redaction);

                // Apply the redaction. In versions where Document.Redact() is unavailable,
                // invoke the Redact method on the annotation itself.
                redaction.Redact();

                // Save the redacted PDF
                doc.Save(outputPath);
            }

            Console.WriteLine($"Redacted PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
