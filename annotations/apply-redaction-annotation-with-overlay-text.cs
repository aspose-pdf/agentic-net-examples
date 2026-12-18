// Add Redaction Annotation with Overlay Text to PDF
//
// Shows how to load a PDF, create a RedactionAnnotation with overlay text "Confidential" set to
// repeat, add it to a page, and save the modified document.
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
        const string outputPath = "redacted_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Get the first page (adjust if needed)
            Page page = doc.Pages[1];

            // Define the rectangle area to be redacted (llx, lly, urx, ury)
            Aspose.Pdf.Rectangle redactionRect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create a RedactionAnnotation with the page and rectangle, then configure its properties
            RedactionAnnotation redaction = new RedactionAnnotation(page, redactionRect)
            {
                OverlayText = "Confidential", // Text displayed over the redacted area
                Repeat = true                  // Repeat the overlay text to fill the area
            };

            // Add the annotation to the page
            page.Annotations.Add(redaction);

            // NOTE: In recent Aspose.PDF versions the ApplyRedaction method is not part of the core API.
            // The visual overlay (OverlayText) is saved with the document without an explicit call.
            // If content removal is required, it can be performed via the Facades API, which is disallowed by the hard rule.

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Redacted PDF saved to '{outputPath}'.");
    }
}
